using System.Data;
using ManilaTMO.WinForms.Data;
using ManilaTMO.WinForms.Infrastructure;
using ManilaTMO.WinForms.Models;
using ManilaTMO.WinForms.Services;
using Microsoft.Data.SqlClient;
using static ManilaTMO.SmokeTests.AuthenticationTests;
using static ManilaTMO.SmokeTests.AuthenticationSqlTests;
using static ManilaTMO.SmokeTests.DriverSqlTests;

namespace ManilaTMO.SmokeTests;

internal static class VehicleSqlTests
{
    internal static async Task RunAsync(Suite suite, string root)
    {
        await using var app = await OpenAsync("ManilaTMO");
        await using var scratch = await OpenAsync("ManilaTMO_P1A_Verification");
        await VerifySchemaAsync(app, root); await VerifySchemaAsync(scratch, root);
        var keys = new Dictionary<string, int>();
        foreach (var (table, key) in Tables)
        { await using var c = new SqlCommand($"SELECT COALESCE(MAX({key}),0) FROM dbo.{table}", scratch); keys[table] = Convert.ToInt32(await c.ExecuteScalarAsync()); }
        var appBefore = await FingerprintAllAsync(app); var before = await FingerprintAllAsync(scratch);
        try
        {
            await suite.Check("Application vehicles support both exact searches, owner details and combined filters", async () =>
            {
                var repo = new SqlVehicleRepository(new()); var all = await repo.SearchAsync(new(Status: VehicleStatusFilter.All), default); Require(all.Count > 0);
                foreach (var row in all)
                {
                    Require((await repo.ReadAsync(row.VehicleID, default)) == row);
                    Require((await repo.SearchAsync(new(row.PlateNumber, row.OwnerLicenseNumber, VehicleStatusFilter.All), default)).Single() == row);
                    Require((await repo.SearchAsync(new(OwnerLicenseNumber: row.OwnerLicenseNumber, Status: VehicleStatusFilter.All), default)).Any(x => x.VehicleID == row.VehicleID));
                }
            });
            await AssertDatabaseAsync(scratch, "ManilaTMO_P1A_Verification");
            await using (var tx = (SqlTransaction)await scratch.BeginTransactionAsync())
            {
                try { await FixtureChecksAsync(suite, scratch, tx, keys, before); }
                finally { if (tx.Connection is not null) await tx.RollbackAsync(); }
            }
            await suite.Check("Unavailable SQL endpoint returns safe feedback and diagnostics", async () =>
            {
                string path = Path.Combine(suite.Directory, "unavailable.json");
                WriteSettings(path, "Server=tcp:127.0.0.1,1;Database=ManilaTMO;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;Connect Timeout=1;ConnectRetryCount=0");
                using var service = new VehicleService(new SqlVehicleRepository(new(path)), PersonnelTests.Session(), new FileExceptionLogger(Path.Combine(suite.Directory, "logs")));
                var result = await service.SearchAsync(new()); Require(!result.Success && !result.Message.Contains("SqlException"));
            });
        }
        finally
        {
            await suite.Check("Scratch rollback preserves all values in all ten tables", async () => Require(before.SequenceEqual(await FingerprintAllAsync(scratch))));
            await suite.Check("Application data in all ten tables remains unchanged", async () => Require(appBefore.SequenceEqual(await FingerprintAllAsync(app))));
        }
    }
    private static async Task FixtureChecksAsync(Suite suite, SqlConnection connection, SqlTransaction tx, Dictionary<string, int> keys, byte[] before)
    {
        var (actor, driverEdit) = await SeedContextAsync(connection, tx, "P3B");
        var driverRepo = new SqlDriverRepository(connection, tx); var repo = new SqlVehicleRepository(connection, tx);
        int owner = (await driverRepo.CreateAsync(actor, driverEdit, default))!.Value;
        int otherDriver = (await driverRepo.CreateAsync(actor, driverEdit with { LicenseTypeID = 3, LicenseNumber = "P3B-" + Guid.NewGuid().ToString("N")[..16] }, default))!.Value;
        var session = PersonnelTests.Session(actor.PersonnelID, actor.UserAccountID);
        VehicleService Service() => new(repo, session, new FileExceptionLogger(Path.Combine(suite.Directory, "logs")));
        var edit = VehicleTests.Edit with { PlateNumber = "P3B-" + Guid.NewGuid().ToString("N")[..12].ToUpperInvariant(), OwnerLicenseNumber = driverEdit.LicenseNumber };
        int id = 0, ticket = 0;
        await suite.Check("SQL registers all vehicle fields and database timestamps", async () =>
        {
            using var service = Service(); var result = await service.CreateAsync(edit); Require(result.Success); id = result.Value;
            var row = (await service.LoadAsync(id)).Value!;
            Require(row.Details == edit && row.IsActive && row.OwnerIsActive && !row.HasTickets && row.UpdatedAt is null && row.CreatedAt.Year >= 2026);
        });
        if (id == 0) throw new InvalidOperationException("Required vehicle fixture creation failed");
        await suite.Check("SQL duplicate plates including different casing return field feedback", async () =>
        {
            using var service = Service(); var result = await service.CreateAsync(edit with { PlateNumber = edit.PlateNumber.ToLowerInvariant() });
            Require(!result.Success && result.Errors!.ContainsKey("PlateNumber") && result.Message.Contains("already exists"));
        });
        await suite.Check("Missing owner cannot be registered", async () =>
        {
            using var service = Service(); var result = await service.CreateAsync(edit with { PlateNumber = "P3B-UNKNOWN", OwnerLicenseNumber = "NO-SUCH-P3B-OWNER" });
            Require(!result.Success && result.RequiresReload);
        });
        await suite.Check("SQL exact searches treat wildcard and injection-shaped values literally", async () =>
        {
            using var service = Service(); Require((await service.SearchAsync(new(edit.PlateNumber.ToLowerInvariant(), edit.OwnerLicenseNumber))).Value!.Single().VehicleID == id);
            Require((await service.SearchAsync(new(edit.PlateNumber[..5]))).Value!.Count == 0);
            Require((await service.SearchAsync(new(edit.PlateNumber, "NO-SUCH-OWNER"))).Value!.Count == 0);
            Require((await service.SearchAsync(new("' OR 1=1 --"))).Value!.Count == 0);
            Require((await service.SearchAsync(new(OwnerLicenseNumber: "' OR 1=1 --"))).Value!.Count == 0);
            var special = edit with { PlateNumber = "P3B%_'" + Guid.NewGuid().ToString("N")[..10].ToUpperInvariant() };
            int specialId = (await service.CreateAsync(special)).Value;
            Require((await service.SearchAsync(new(special.PlateNumber))).Value!.Single().VehicleID == specialId);
        });
        await suite.Check("SQL permits unreferenced plate correction and descriptive edits", async () =>
        {
            using var service = Service(); await service.LoadAsync(id); edit = edit with { PlateNumber = edit.PlateNumber + ".1", VehicleColor = "Red", VehicleMake = "Honda" };
            Require((await service.UpdateAsync(edit)).Success); var row = (await service.LoadAsync(id)).Value!;
            Require(row.Details == edit && row.UpdatedAt is not null);
        });
        await suite.Check("Repository rejects owner replacement including case-only changes", async () =>
        {
            var row = (await repo.ReadAsync(id, default))!;
            var other = (await driverRepo.ReadAsync(otherDriver, DriverTests.Today, default))!;
            Require(!await repo.UpdateAsync(actor, row, edit with { OwnerLicenseNumber = other.LicenseNumber }, default));
            Require(!await repo.UpdateAsync(actor, row, edit with { OwnerLicenseNumber = edit.OwnerLicenseNumber.ToLowerInvariant() }, default));
            Require((await repo.ReadAsync(id, default))!.Details == edit);
        });
        await suite.Check("Case-only changes are detected even with same timestamp", async () =>
        {
            using var service = Service(); var original = (await service.LoadAsync(id)).Value!;
            await using var change = new SqlCommand("UPDATE dbo.Vehicles SET VehicleColor=UPPER(VehicleColor) WHERE VehicleID=@id", connection, tx);
            change.Parameters.AddWithValue("@id", id); await change.ExecuteNonQueryAsync();
            Require((await repo.ReadAsync(id, default))!.UpdatedAt == original.UpdatedAt);
            Require((await service.UpdateAsync(edit)).RequiresReload);
            Require(!await repo.DeactivateAsync(actor, original, default)); edit = edit with { VehicleColor = "RED" };
        });
        await suite.Check("Inactive or mismatched actor cannot write", async () =>
        {
            var row = (await repo.ReadAsync(id, default))!;
            Require(!await repo.UpdateAsync(actor with { PersonnelID = int.MaxValue }, row, edit, default));
            await using var c = new SqlCommand("UPDATE dbo.UserAccounts SET IsActive=0 WHERE UserAccountID=@id", connection, tx); c.Parameters.AddWithValue("@id", actor.UserAccountID); await c.ExecuteNonQueryAsync();
            Require(!await repo.DeactivateAsync(actor, row, default)); Require(await repo.CreateAsync(actor, edit with { PlateNumber = "P3B-ACTOR" }, default) is null);
            c.CommandText = "UPDATE dbo.UserAccounts SET IsActive=1 WHERE UserAccountID=@id"; await c.ExecuteNonQueryAsync();
        });
        await suite.Check("Owner deactivated after selection blocks registration but preserves existing vehicle edits", async () =>
        {
            var selectedOwner = (await driverRepo.ReadAsync(owner, DriverTests.Today, default))!; Require(selectedOwner.IsActive);
            Require(await driverRepo.DeactivateAsync(actor, selectedOwner, default));
            using var service = Service(); Require(!(await service.CreateAsync(edit with { PlateNumber = "P3B-INACTIVE" })).Success);
            var row = (await service.LoadAsync(id)).Value!; Require(!row.OwnerIsActive && row.IsActive && row.OwnerName.Length > 0);
            edit = edit with { VehicleType = "Updated sedan" }; Require((await service.UpdateAsync(edit)).Success);
        });
        await suite.Check("Late ticket by a different driver blocks plate correction at save", async () =>
        {
            using var service = Service(); var old = (await service.LoadAsync(id)).Value!; Require(!old.HasTickets);
            await using var c = new SqlCommand("""
                INSERT dbo.Tickets(TicketNumber,DriverID,VehicleID,TrafficEnforcerID,EncodedByPersonnelID,ViolationDateTime,GeographicLocationID,StreetLandmark)
                SELECT @number,@driver,@vehicle,MIN(TrafficEnforcerID),@personnel,'2026-01-01',@geo,N'Rollback only' FROM dbo.TrafficEnforcers;
                DECLARE @ticket int=CONVERT(int,SCOPE_IDENTITY());
                INSERT dbo.TicketViolations(TicketID,ViolationID,ViolationNameAtRecording,FineAmountAtRecording)
                SELECT TOP(1) @ticket,ViolationID,N'P3B historical fixture',12.34 FROM dbo.Violations ORDER BY ViolationID;
                SELECT @ticket;
                """, connection, tx);
            c.Parameters.AddWithValue("@number", "P3B" + Guid.NewGuid().ToString("N")); c.Parameters.AddWithValue("@driver", otherDriver);
            c.Parameters.AddWithValue("@vehicle", id); c.Parameters.AddWithValue("@personnel", actor.PersonnelID); c.Parameters.AddWithValue("@geo", driverEdit.Contact.GeographicLocationID);
            ticket = (int)(await c.ExecuteScalarAsync())!;
            Require((await service.UpdateAsync(edit with { PlateNumber = "P3B-CORRECTION" })).RequiresReload);
            Require((await repo.ReadAsync(id, default))!.PlateNumber == edit.PlateNumber);
        });
        await suite.Check("Deleted tickets still protect plates while descriptive edits remain permitted", async () =>
        {
            await using var c = new SqlCommand("UPDATE dbo.Tickets SET IsDeleted=1,DeletedAt=EncodedAt,DeletedByPersonnelID=@person WHERE TicketID=@id", connection, tx);
            c.Parameters.AddWithValue("@id", ticket); c.Parameters.AddWithValue("@person", actor.PersonnelID); await c.ExecuteNonQueryAsync();
            var row = (await repo.ReadAsync(id, default))!; Require(row.HasTickets);
            Require(!await repo.UpdateAsync(actor, row, edit with { PlateNumber = "P3B-DELETED" }, default));
            using var service = Service(); await service.LoadAsync(id); edit = edit with { VehicleMake = "Descriptive correction" };
            Require((await service.UpdateAsync(edit)).Success);
        });
        await suite.Check("Deactivation retains owner, different violating driver and historical charges", async () =>
        {
            using var service = Service(); var row = (await service.LoadAsync(id)).Value!; Require((await service.DeactivateAsync(row)).Success);
            var inactive = (await service.LoadAsync(id)).Value!; Require(!inactive.IsActive && inactive.Details == edit && inactive.HasTickets);
            Require(!(await service.UpdateAsync(edit)).Success);
            Require((await service.SearchAsync(new(edit.PlateNumber))).Value!.Count == 0);
            Require((await service.SearchAsync(new(edit.PlateNumber, Status: VehicleStatusFilter.Inactive))).Value!.Single().VehicleID == id);
            await using var c = new SqlCommand("SELECT COUNT(*) FROM dbo.Tickets t JOIN dbo.Vehicles v ON v.VehicleID=t.VehicleID JOIN dbo.Drivers o ON o.LicenseNumber=v.OwnerLicenseNumber JOIN dbo.TicketViolations tv ON tv.TicketID=t.TicketID WHERE t.TicketID=@id AND t.DriverID<>o.DriverID AND t.IsDeleted=1 AND v.IsActive=0 AND tv.ViolationNameAtRecording=N'P3B historical fixture' AND tv.FineAmountAtRecording=12.34", connection, tx);
            c.Parameters.AddWithValue("@id", ticket); Require((int)(await c.ExecuteScalarAsync())! == 1);
        });
        await suite.Check("Inactive plate remains unique when a different active owner registers it", async () =>
        {
            var other = (await driverRepo.ReadAsync(otherDriver, DriverTests.Today, default))!; using var service = Service();
            var result = await service.CreateAsync(edit with { OwnerLicenseNumber = other.LicenseNumber }); Require(!result.Success && result.Message.Contains("already exists"));
        });
        await suite.Check("Database owner FK and required-field constraints reject invalid fixture values", async () =>
        {
            foreach (string assignment in new[] { "OwnerLicenseNumber='P3B-NO-SUCH-OWNER'", "VehicleType=N''" })
            {
                await using var c = new SqlCommand("UPDATE dbo.Vehicles SET " + assignment + " WHERE VehicleID=@id", connection, tx); c.Parameters.AddWithValue("@id", id);
                try { await c.ExecuteNonQueryAsync(); throw new InvalidOperationException("Expected SQL constraint rejection"); }
                catch (SqlException e) when (e.Number == 547) { }
            }
        });
        await suite.Check("Registered owner lock prevents competing exclusive access until rollback", async () =>
        {
            // Use an existing owner for lock observation only; no existing row is changed.
            await using var get = new SqlCommand("SELECT TOP(1) LicenseNumber FROM dbo.Drivers WHERE DriverID<=@max AND IsActive=1 ORDER BY DriverID", connection, tx);
            get.Parameters.AddWithValue("@max", keys["Drivers"]); string existingOwner = (string)(await get.ExecuteScalarAsync())!;
            Require(await repo.CreateAsync(actor, edit with { PlateNumber = "LOCK-" + Guid.NewGuid().ToString("N")[..10], OwnerLicenseNumber = existingOwner }, default) is not null);
            await using var other = await OpenAsync("ManilaTMO_P1A_Verification"); await AssertDatabaseAsync(other, "ManilaTMO_P1A_Verification");
            await using var otherTx = (SqlTransaction)await other.BeginTransactionAsync();
            try
            {
                await using var lockProbe = new SqlCommand("SET LOCK_TIMEOUT 300; SELECT DriverID FROM dbo.Drivers WITH(XLOCK,HOLDLOCK) WHERE LicenseNumber=@owner;", other, otherTx);
                lockProbe.Parameters.Add("@owner", SqlDbType.VarChar, 25).Value = existingOwner;
                try { await lockProbe.ExecuteScalarAsync(); throw new InvalidOperationException("Expected owner lock contention"); }
                catch (SqlException e) when (e.Number == 1222) { }
            }
            finally { await otherTx.RollbackAsync(); }
        });
        await suite.Check("Existing values in all ten tables unchanged before fixture rollback", async () => Require(before.SequenceEqual(await FingerprintAllAsync(connection, tx, keys))));
    }
}

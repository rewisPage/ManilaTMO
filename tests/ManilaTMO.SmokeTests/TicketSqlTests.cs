using System.Data;
using ManilaTMO.WinForms.Configuration;
using ManilaTMO.WinForms.Data;
using ManilaTMO.WinForms.Infrastructure;
using ManilaTMO.WinForms.Models;
using ManilaTMO.WinForms.Services;
using Microsoft.Data.SqlClient;
using static ManilaTMO.SmokeTests.AuthenticationTests;
using static ManilaTMO.SmokeTests.AuthenticationSqlTests;
using static ManilaTMO.SmokeTests.DriverSqlTests;

namespace ManilaTMO.SmokeTests;

internal static class TicketSqlTests
{
    internal sealed record Fixture(AuthenticatedSession Actor, TicketCreateRequest Request, int OwnerID);
    internal static async Task<Fixture> SeedAsync(SqlConnection c, SqlTransaction tx)
    {
        var (actor, edit) = await SeedContextAsync(c, tx, "P4A");
        string tag = "P4A" + Guid.NewGuid().ToString("N")[..12].ToUpperInvariant();
        var drivers = new SqlDriverRepository(c, tx);
        int owner = (await drivers.CreateAsync(actor, edit with { LicenseTypeID = 3, LicenseNumber = tag + "O" }, default))!.Value;
        int driver = (await drivers.CreateAsync(actor, edit with { LicenseTypeID = 3, LicenseNumber = tag + "D" }, default))!.Value;
        int vehicle = (await new SqlVehicleRepository(c, tx).CreateAsync(actor,
            new(tag, "Fictional sedan", "Blue", "Fictional", tag + "O"), default))!.Value;
        int enforcer = (await new SqlTrafficEnforcerRepository(c, tx).CreateAsync(actor,
            new(tag, "Fictional", null, "Enforcer", null), default))!.Value;
        var violations = new SqlViolationRepository(c, tx);
        int first = (await violations.CreateAsync(actor, new(tag + "1", "Fictional first charge", "Rollback fixture", "Driving Behavior", 12.34m), default))!.Value;
        int second = (await violations.CreateAsync(actor, new(tag + "2", "Fictional second charge", "Rollback fixture", "Driving Behavior", 56.78m), default))!.Value;
        return new(actor, new(tag, driver, vehicle, enforcer, new(2026, 1, 1, 10, 30, 0), edit.Contact.GeographicLocationID,
            "Fictional test street", true, false, true, "Two\r\nlines", [new(first, "Fictional first charge", 12.34m), new(second, "Fictional second charge", 56.78m)]), owner);
    }
    private static TicketService Service(SqlConnection c, SqlTransaction tx, Fixture f, TicketRepositoryHooks? hooks = null, SessionContext? session = null)
        => new(new SqlTicketRepository(c, tx, hooks), session ?? PersonnelTests.Session(f.Actor.PersonnelID, f.Actor.UserAccountID),
            new FileExceptionLogger(Path.GetTempPath()));
    internal static async Task<int> ScalarAsync(SqlConnection c, SqlTransaction tx, string sql, int id = 0, string? number = null)
    {
        await using var command = new SqlCommand(sql, c, tx) { CommandTimeout = 5 };
        command.Parameters.Add("@id", SqlDbType.Int).Value = id;
        command.Parameters.Add("@number", SqlDbType.VarChar, 40).Value = (object?)number ?? DBNull.Value;
        return Convert.ToInt32(await command.ExecuteScalarAsync());
    }
    private static Task<int> TicketCount(SqlConnection c, SqlTransaction tx, string number)
        => ScalarAsync(c, tx, "SELECT COUNT(*) FROM dbo.Tickets WHERE TicketNumber=@number;", number: number);
    internal static async Task RunAsync(Suite suite, string root)
    {
        await using var app = await OpenAsync("ManilaTMO");
        await using var scratch = await OpenAsync("ManilaTMO_P1A_Verification");
        await VerifySchemaAsync(app, root); await VerifySchemaAsync(scratch, root);
        var applicationBefore = await FingerprintAllAsync(app); var scratchBefore = await FingerprintAllAsync(scratch);
        var keys = new Dictionary<string, int>();
        foreach (var (table, key) in Tables)
        {
            await using var command = new SqlCommand($"SELECT COALESCE(MAX({key}),0) FROM dbo.{table};", scratch);
            keys[table] = Convert.ToInt32(await command.ExecuteScalarAsync());
        }
        async Task Case(string name, Func<SqlConnection, SqlTransaction, Fixture, Task> action)
        {
            await suite.Check(name, async () =>
            {
                await AssertDatabaseAsync(scratch, "ManilaTMO_P1A_Verification");
                await using var tx = (SqlTransaction)await scratch.BeginTransactionAsync();
                try
                {
                    var fixture = await SeedAsync(scratch, tx);
                    await action(scratch, tx, fixture);
                    Require(scratchBefore.SequenceEqual(await FingerprintAllAsync(scratch, tx, keys)));
                }
                finally { if (tx.Connection is not null) await tx.RollbackAsync(); }
            });
        }
        try
        {
            await Case("Two charges: exact header/details/decimal snapshots, timestamps, flags, null photo and total", async (c, tx, f) =>
            {
                using var service = Service(c, tx, f); var result = await service.CreateAsync(f.Request);
                Require(result.Status == TicketSaveStatus.StagedForVerification && !result.Success && result.Receipt!.TotalFine == 69.12m);
                Require(result.Receipt!.EncodedByPersonnelID == f.Actor.PersonnelID && result.Receipt.EncodedAt > result.Receipt.ViolationDateTime);
                Require(await TicketCount(c, tx, f.Request.TicketNumber) == 1);
                Require(await ScalarAsync(c, tx, "SELECT COUNT(*) FROM dbo.TicketViolations WHERE TicketID=@id;", result.Receipt.TicketID) == 2);
                Require(await ScalarAsync(c, tx, "SELECT COUNT(*) FROM dbo.Tickets WHERE TicketID=@id AND PhotoRelativePath IS NULL AND UpdatedAt IS NULL AND IsDeleted=0 AND DeletedAt IS NULL AND DeletedByPersonnelID IS NULL AND PlateConfiscated=1 AND Towed=0 AND Impounded=1;", result.Receipt.TicketID) == 1);
                Require((await service.ReconcileAsync(f.Request)).Status == TicketReconciliationStatus.Matching);
            });
            await Case("Duplicate normalized number, including a soft-deleted ticket, is rejected", async (c, tx, f) =>
            {
                using var service = Service(c, tx, f); var saved = await service.CreateAsync(f.Request);
                Require(saved.Status == TicketSaveStatus.StagedForVerification);
                var duplicate = await service.CreateAsync(f.Request with { TicketNumber = " " + f.Request.TicketNumber.ToLowerInvariant() + " " });
                Require(duplicate.Status == TicketSaveStatus.Conflict && duplicate.Errors!.ContainsKey("TicketNumber"));
                await ScalarAsync(c, tx, "UPDATE dbo.Tickets SET IsDeleted=1,DeletedAt=EncodedAt,DeletedByPersonnelID=EncodedByPersonnelID WHERE TicketID=@id; SELECT 1;", saved.Receipt!.TicketID);
                Require((await service.CreateAsync(f.Request)).Status == TicketSaveStatus.Conflict && await TicketCount(c, tx, f.Request.TicketNumber) == 1);
                var reconciled = await service.ReconcileAsync(f.Request);
                Require(reconciled.Status == TicketReconciliationStatus.Matching && reconciled.IsDeleted);
            });
            await Case("Zero and duplicate charges do not insert headers", async (c, tx, f) =>
            {
                using var service = Service(c, tx, f);
                foreach (var charges in new IReadOnlyList<TicketChargeSelection>[] { [], [f.Request.Charges[0], f.Request.Charges[0]] })
                    Require((await service.CreateAsync(f.Request with { Charges = charges })).Status == TicketSaveStatus.ValidationFailure);
                Require(await TicketCount(c, tx, f.Request.TicketNumber) == 0);
            });
            foreach (string field in new[] { "DriverID", "VehicleID", "TrafficEnforcerID", "ViolationID", "GeographicLocationID" })
                await Case("Missing " + field + " rejected", async (c, tx, f) =>
                {
                    var r = field switch {
                        "DriverID" => f.Request with { DriverID = int.MaxValue }, "VehicleID" => f.Request with { VehicleID = int.MaxValue },
                        "TrafficEnforcerID" => f.Request with { TrafficEnforcerID = int.MaxValue },
                        "GeographicLocationID" => f.Request with { GeographicLocationID = int.MaxValue },
                        _ => f.Request with { Charges = [new(int.MaxValue, "Missing", 1)] } };
                    using var service = Service(c, tx, f);
                    Require((await service.CreateAsync(r)).Status == TicketSaveStatus.Conflict && await TicketCount(c, tx, r.TicketNumber) == 0);
                });
            foreach (string table in new[] { "Drivers", "Vehicles", "TrafficEnforcers", "Violations", "UserAccounts", "AgencyPersonnel" })
                await Case("Inactive " + table + " rejected", async (c, tx, f) =>
                {
                    var (key, id) = table switch { "Drivers" => ("DriverID", f.Request.DriverID), "Vehicles" => ("VehicleID", f.Request.VehicleID),
                        "TrafficEnforcers" => ("TrafficEnforcerID", f.Request.TrafficEnforcerID), "Violations" => ("ViolationID", f.Request.Charges[0].ViolationID),
                        "UserAccounts" => ("UserAccountID", f.Actor.UserAccountID), _ => ("PersonnelID", f.Actor.PersonnelID) };
                    await ScalarAsync(c, tx, $"UPDATE dbo.{table} SET IsActive=0 WHERE {key}=@id; SELECT 1;", id);
                    using var service = Service(c, tx, f); var result = await service.CreateAsync(f.Request);
                    Require(result.Status == (table is "UserAccounts" or "AgencyPersonnel" ? TicketSaveStatus.SessionEnded : TicketSaveStatus.Conflict));
                    Require(await TicketCount(c, tx, f.Request.TicketNumber) == 0);
                });
            await Case("Driver differs from owner; active vehicle with inactive registered owner is accepted", async (c, tx, f) =>
            {
                Require(f.Request.DriverID != f.OwnerID);
                await ScalarAsync(c, tx, "UPDATE dbo.Drivers SET IsActive=0 WHERE DriverID=@id; SELECT 1;", f.OwnerID);
                using var service = Service(c, tx, f); Require((await service.CreateAsync(f.Request)).Status == TicketSaveStatus.StagedForVerification);
            });
            await Case("Outside Manila and SQL-server future time rejected", async (c, tx, f) =>
            {
                int outside = await ScalarAsync(c, tx, "SELECT MIN(GeographicLocationID) FROM dbo.GeographicLocations WHERE CityMunicipalityCode<>'1380600000';");
                using var service = Service(c, tx, f); Require((await service.CreateAsync(f.Request with { GeographicLocationID = outside })).Status == TicketSaveStatus.Conflict);
                // Direct repository call bypasses the service clock to prove the server-side recheck.
                var repo = new SqlTicketRepository(c, tx);
                var future = await repo.CreateAsync(f.Actor, f.Request with { ViolationDateTime = new(9999, 1, 1) }, () => true, default);
                Require(future.Status == TicketSaveStatus.Conflict && future.Errors!.ContainsKey("ViolationDateTime"));
                Require(await TicketCount(c, tx, f.Request.TicketNumber) == 0);
            });
            await Case("Mismatched authenticated account/personnel link rejected", async (c, tx, f) =>
            {
                using var service = Service(c, tx, f, session: PersonnelTests.Session(int.MaxValue, f.Actor.UserAccountID));
                Require((await service.CreateAsync(f.Request)).Status == TicketSaveStatus.SessionEnded && await TicketCount(c, tx, f.Request.TicketNumber) == 0);
            });
            await Case("Changed current fine/name requires review, never trusts caller snapshots", async (c, tx, f) =>
            {
                using var service = Service(c, tx, f);
                Require((await service.CreateAsync(f.Request with { Charges = [f.Request.Charges[0] with { ExpectedFine = 0 }] })).Status == TicketSaveStatus.Conflict);
                Require((await service.CreateAsync(f.Request with { Charges = [f.Request.Charges[0] with { ExpectedName = "Invented" }] })).Status == TicketSaveStatus.Conflict);
                Require(await TicketCount(c, tx, f.Request.TicketNumber) == 0);
            });
            await Case("Catalog edits/deactivation preserve fixture historical name/fine snapshots", async (c, tx, f) =>
            {
                using var service = Service(c, tx, f); var result = await service.CreateAsync(f.Request);
                Require(result.Status == TicketSaveStatus.StagedForVerification);
                await ScalarAsync(c, tx, "UPDATE dbo.Violations SET ViolationName=N'Changed fictional name',FineAmount=999,IsActive=0 WHERE ViolationID=@id; SELECT 1;", f.Request.Charges[0].ViolationID);
                Require((await service.ReconcileAsync(f.Request)).Status == TicketReconciliationStatus.Matching);
                Require((await service.CreateAsync(f.Request with { TicketNumber = f.Request.TicketNumber + "B" })).Status == TicketSaveStatus.Conflict);
            });
            foreach (var stage in new[] { TicketWriteStage.AfterHeader, TicketWriteStage.AfterCharge })
                await Case("Injected failure at " + stage + " rolls back header and every detail", async (c, tx, f) =>
                {
                    using var service = Service(c, tx, f, new() { AtStage = (point, _, _, _) => point == stage ? throw new IOException("Injected failure") : Task.CompletedTask });
                    Require((await service.CreateAsync(f.Request)).Status == TicketSaveStatus.TechnicalFailure);
                    Require(await TicketCount(c, tx, f.Request.TicketNumber) == 0);
                });
            await Case("Actual charge unique-constraint failure after first insert rolls back the whole ticket", async (c, tx, f) =>
            {
                using var service = Service(c, tx, f, new() { AtStage = async (stage, connection, transaction, _) =>
                {
                    if (stage == TicketWriteStage.AfterCharge)
                        await ScalarAsync(connection, transaction, "INSERT dbo.TicketViolations(TicketID,ViolationID,ViolationNameAtRecording,FineAmountAtRecording) SELECT tv.TicketID,tv.ViolationID,tv.ViolationNameAtRecording,tv.FineAmountAtRecording FROM dbo.TicketViolations tv JOIN dbo.Tickets t ON t.TicketID=tv.TicketID WHERE t.TicketNumber=@number; SELECT 1;", number: f.Request.TicketNumber);
                }});
                var result = await service.CreateAsync(f.Request);
                Require(result.Status == TicketSaveStatus.Conflict && result.Errors is null && await TicketCount(c, tx, f.Request.TicketNumber) == 0);
            });
            await Case("Record becomes ineligible after inserts: final check rolls back the whole ticket", async (c, tx, f) =>
            {
                using var service = Service(c, tx, f, new() { AtStage = async (stage, connection, transaction, _) =>
                { if (stage == TicketWriteStage.BeforeCommit) await ScalarAsync(connection, transaction, "UPDATE dbo.Vehicles SET IsActive=0 WHERE VehicleID=@id; SELECT 1;", f.Request.VehicleID); }});
                Require((await service.CreateAsync(f.Request)).Status == TicketSaveStatus.Conflict && await TicketCount(c, tx, f.Request.TicketNumber) == 0);
                Require(await ScalarAsync(c, tx, "SELECT CONVERT(int,IsActive) FROM dbo.Vehicles WHERE VehicleID=@id;", f.Request.VehicleID) == 1);
            });
            foreach (var stage in new[] { TicketWriteStage.AfterHeader, TicketWriteStage.AfterCharge, TicketWriteStage.BeforeCommit })
                await Case("Cancellation at " + stage + " uses uncancelled rollback cleanup", async (c, tx, f) =>
                {
                    using var cancel = new CancellationTokenSource();
                    using var service = Service(c, tx, f, new() { AtStage = (point, _, _, _) => { if (point == stage) cancel.Cancel(); return Task.CompletedTask; } });
                    Require((await service.CreateAsync(f.Request, cancel.Token)).Status == TicketSaveStatus.Cancelled && await TicketCount(c, tx, f.Request.TicketNumber) == 0);
                });
            await Case("Logout while save is pending prevents commit admission", async (c, tx, f) =>
            {
                var session = PersonnelTests.Session(f.Actor.PersonnelID, f.Actor.UserAccountID);
                using var service = Service(c, tx, f, new() { AtStage = (point, _, _, _) => { if (point == TicketWriteStage.BeforeCommit) session.Clear(); return Task.CompletedTask; } }, session);
                var result = await service.CreateAsync(f.Request);
                Require(result.Status is TicketSaveStatus.Cancelled or TicketSaveStatus.SessionEnded && await TicketCount(c, tx, f.Request.TicketNumber) == 0);
            });
            await Case("Actual SQL command timeout after header is safely rolled back", async (c, tx, f) =>
            {
                using var service = Service(c, tx, f, new() { AtStage = async (stage, connection, transaction, token) =>
                {
                    if (stage != TicketWriteStage.AfterHeader) return;
                    await using var command = new SqlCommand("WAITFOR DELAY '00:00:03';", connection, transaction) { CommandTimeout = 1 };
                    await command.ExecuteNonQueryAsync(token);
                }});
                Require((await service.CreateAsync(f.Request)).Status == TicketSaveStatus.TechnicalFailure && await TicketCount(c, tx, f.Request.TicketNumber) == 0);
            });
            await Case("Failed rollback reports uncertain; harness finally still rolls everything back", async (c, tx, f) =>
            {
                using var service = Service(c, tx, f, new() {
                    AtStage = (point, _, _, _) => point == TicketWriteStage.AfterHeader ? throw new IOException("Failure") : Task.CompletedTask,
                    Rollback = (_, _, _) => throw new IOException("Cleanup failed") });
                Require((await service.CreateAsync(f.Request)).Status == TicketSaveStatus.Uncertain && service.RequiresReconciliation);
            });
            await Case("Reconciliation: absent, matching, differing detail/actor and incomplete charge set", async (c, tx, f) =>
            {
                using var service = Service(c, tx, f);
                Require((await service.ReconcileAsync(f.Request)).Status == TicketReconciliationStatus.Absent);
                Require((await service.CreateAsync(f.Request)).Status == TicketSaveStatus.StagedForVerification);
                Require((await service.ReconcileAsync(f.Request with { Remarks = "Different" })).Status == TicketReconciliationStatus.Conflict);
                Require((await service.ReconcileAsync(f.Request with { Charges = [f.Request.Charges[0]] })).Status == TicketReconciliationStatus.Conflict);
                Require((await service.ReconcileAsync(f.Request)).Status == TicketReconciliationStatus.Matching);
            });
            await Case("Catalog paging reaches all 105 synthetic matches and an explicit second-page charge", async (c, tx, f) =>
            {
                string prefix = "P4PG" + Guid.NewGuid().ToString("N")[..7];
                await using (var insert = new SqlCommand("""
                    ;WITH n AS (SELECT 1 AS i UNION ALL SELECT i+1 FROM n WHERE i<105)
                    INSERT dbo.Violations(ViolationCode,ViolationName,ViolationDescription,Category,FineAmount)
                    SELECT @prefix+RIGHT('000'+CONVERT(varchar(3),i),3),N'Fictional paging '+CONVERT(nvarchar(3),i),N'Rollback only',N'Driving Behavior',i FROM n OPTION(MAXRECURSION 110);
                    """, c, tx))
                { insert.Parameters.Add("@prefix", SqlDbType.VarChar, 12).Value = prefix; await insert.ExecuteNonQueryAsync(); }
                var repo = new SqlViolationRepository(c, tx); var rows = new List<ViolationRecord>();
                for (int page = 1; page <= 3; page++)
                {
                    var found = await repo.SearchAsync(new(prefix, Page: page), default);
                    Require(found.Total == 105 && found.Rows.Count == (page == 3 ? 5 : 50)); rows.AddRange(found.Rows);
                }
                Require(rows.Select(x => x.ViolationID).Distinct().Count() == 105);
                var selected = rows[75]; using var service = Service(c, tx, f);
                Require((await service.CreateAsync(f.Request with { Charges = [new(selected.ViolationID, selected.ViolationName, selected.FineAmount)] })).Status == TicketSaveStatus.StagedForVerification);
            });
        }
        finally
        {
            await suite.Check("Scratch rollback preserved every existing value across ten tables", async () => Require(scratchBefore.SequenceEqual(await FingerprintAllAsync(scratch))));
            await suite.Check("Application catalog, tickets and every existing value remained unchanged", async () => Require(applicationBefore.SequenceEqual(await FingerprintAllAsync(app))));
        }
    }

    internal static async Task ReadOnlyAsync(Suite suite, string root)
    {
        await using var app = await OpenAsync("ManilaTMO"); await VerifySchemaAsync(app, root);
        var before = await FingerprintAllAsync(app);
        try
        {
            // Identity is read only for lookup tests; no password/hash or login write is involved.
            int person, account;
            await using (var command = new SqlCommand("SELECT TOP(1) u.PersonnelID,u.UserAccountID FROM dbo.UserAccounts u JOIN dbo.AgencyPersonnel p ON p.PersonnelID=u.PersonnelID WHERE u.IsActive=1 AND p.IsActive=1 ORDER BY u.UserAccountID;", app))
            { await using var reader = await command.ExecuteReaderAsync(); Require(await reader.ReadAsync()); person = reader.GetInt32(0); account = reader.GetInt32(1); }
            var session = PersonnelTests.Session(person, account);
            using var service = new TicketService(new ConnectionSettingsProvider(), session, new FileExceptionLogger(Path.Combine(suite.Directory, "logs")));
            await suite.Check("Ticket selector reaches all 52 active definitions over 50+2 rows; no inactive demos", async () =>
            {
                var page1 = await service.FindViolationsAsync(""); var page2 = await service.FindViolationsAsync("", 2);
                Require(page1.Success && page2.Success && page1.Value!.Total == 52 && page1.Value.Rows.Count == 50 && page2.Value!.Rows.Count == 2);
                var rows = page1.Value!.Rows.Concat(page2.Value!.Rows).ToList();
                Require(rows.Select(x => x.ViolationID).Distinct().Count() == 52 && rows.All(x => x.IsActive && x.ViolationCode.StartsWith("MTMO-REF-")));
                foreach (var row in page2.Value.Rows)
                { var found = await service.FindViolationsAsync(row.ViolationCode); Require(found.Success && found.Value!.Rows.Single().Details == row.Details); }
                Require((await service.FindViolationsAsync("DEMO-V")).Value!.Total == 0);
            });
            await suite.Check("Ticket geography returns all 897 local Manila barangays", async () =>
            {
                var result = await service.ManilaBarangaysAsync(); Require(result.Success && result.Value!.Count == 897);
            });
            await suite.Check("Existing driver, vehicle, enforcer lookups return active rows and owner detail", async () =>
            {
                var drivers = await service.FindDriversAsync(""); var vehicles = await service.FindVehiclesAsync(""); var enforcers = await service.FindEnforcersAsync("", "");
                Require(drivers.Success && vehicles.Success && enforcers.Success);
                Require(drivers.Value!.All(x => x.IsActive) && vehicles.Value!.All(x => x.IsActive && x.OwnerName.Length > 0) && enforcers.Value!.All(x => x.IsActive));
                foreach (var row in drivers.Value!) Require((await service.FindDriversAsync(row.LicenseNumber)).Value!.Single().DriverID == row.DriverID);
                foreach (var row in vehicles.Value!) Require((await service.FindVehiclesAsync(row.PlateNumber)).Value!.Single().VehicleID == row.VehicleID);
                foreach (var row in enforcers.Value!) Require((await service.FindEnforcersAsync(row.BadgeNumber, "")).Value!.Single().TrafficEnforcerID == row.TrafficEnforcerID);
            });
            await suite.Check("Unavailable endpoint is a known pre-save failure and unresolved reconciliation", async () =>
            {
                string path = Path.Combine(suite.Directory, "unavailable.json");
                WriteSettings(path, "Server=tcp:127.0.0.1,1;Database=ManilaTMO;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;Connect Timeout=1;ConnectRetryCount=0");
                using var unavailable = new TicketService(new ConnectionSettingsProvider(path), session, new FileExceptionLogger(Path.Combine(suite.Directory, "logs")));
                Require((await unavailable.CreateAsync(TicketTests.Request)).Status == TicketSaveStatus.TechnicalFailure);
                Require((await unavailable.ReconcileAsync(TicketTests.Request)).Status == TicketReconciliationStatus.Unresolved);
            });
            await suite.Check("Logged-out ticket lookups are rejected", async () =>
            { session.Clear(); Require(!(await service.FindViolationsAsync("")).Success && !(await service.ManilaBarangaysAsync()).Success); });
        }
        finally { await suite.Check("Read-only ticket checks preserve all ten application tables", async () => Require(before.SequenceEqual(await FingerprintAllAsync(app)))); }
    }
}

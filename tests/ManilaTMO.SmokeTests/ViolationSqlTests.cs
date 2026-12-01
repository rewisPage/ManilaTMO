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

internal static class ViolationSqlTests
{
    internal static async Task RunAsync(Suite suite, string root)
    {
        await using var app = await OpenAsync("ManilaTMO"); await using var scratch = await OpenAsync("ManilaTMO_P1A_Verification");
        await VerifySchemaAsync(app, root); await VerifySchemaAsync(scratch, root); await AssertDatabaseAsync(scratch, "ManilaTMO_P1A_Verification");
        var keys = new Dictionary<string, int>();
        foreach (var (table, key) in Tables) { await using var c = new SqlCommand($"SELECT COALESCE(MAX({key}),0) FROM dbo.{table}", scratch); keys[table] = Convert.ToInt32(await c.ExecuteScalarAsync()); }
        byte[] before = await FingerprintAllAsync(scratch), appBefore = await FingerprintAllAsync(app);
        try
        {
            await suite.Check("Existing fictional demo catalog reads with exact decimal amounts and legacy categories", async () =>
            {
                var repo = new SqlViolationRepository(new()); var page = await repo.SearchAsync(new("DEMO-V", Status: ViolationStatusFilter.All), default);
                Require(page.Total == 3 && page.Rows.All(r => r.Category == "Fictional sample" && r.ViolationName.StartsWith("FICTIONAL")));
                foreach (var row in page.Rows) Require((await repo.FindCodeAsync(row.ViolationCode, default)) == row && (await repo.ReadAsync(row.ViolationID, default)) == row);
                Require((await repo.CategoriesAsync(default)).Contains("Fictional sample"));
            });
            await using var tx = (SqlTransaction)await scratch.BeginTransactionAsync();
            try { await Fixtures(suite, scratch, tx, before, keys); }
            finally { if (tx.Connection is not null) await tx.RollbackAsync(); }
            await suite.Check("Unavailable SQL endpoint returns safe retry feedback", async () =>
            {
                string path = Path.Combine(suite.Directory, "unavailable.json");
                WriteSettings(path, "Server=tcp:127.0.0.1,1;Database=ManilaTMO;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;Connect Timeout=1;ConnectRetryCount=0");
                using var service = new ViolationService(new SqlViolationRepository(new(path)), PersonnelTests.Session(), new FileExceptionLogger(Path.Combine(suite.Directory, "logs")));
                var result = await service.SearchAsync(new()); Require(!result.Success && !result.Message.Contains("SqlException"));
            });
        }
        finally
        {
            await suite.Check("Scratch rollback preserves every existing value in all ten tables", async () => Require(before.SequenceEqual(await FingerprintAllAsync(scratch))));
            await suite.Check("Application definitions and historical charges remain unchanged", async () => Require(appBefore.SequenceEqual(await FingerprintAllAsync(app))));
        }
    }
    private static async Task Fixtures(Suite suite, SqlConnection c, SqlTransaction tx, byte[] before, Dictionary<string, int> keys)
    {
        var (actor, driver) = await SeedContextAsync(c, tx, "P3C"); var repo = new SqlViolationRepository(c, tx);
        ViolationService Service() => new(repo, PersonnelTests.Session(actor.PersonnelID, actor.UserAccountID), new FileExceptionLogger(Path.Combine(suite.Directory, "logs")));
        string prefix = "P3C" + Guid.NewGuid().ToString("N")[..8].ToUpperInvariant();
        var edit = ViolationTests.Edit with { ViolationCode = prefix + "-1" }; int id = 0, ticket = 0;
        await suite.Check("SQL creates all definition fields with decimal precision and timestamps", async () =>
        {
            using var service = Service(); var result = await service.CreateAsync(edit); Require(result.Success); id = result.Value;
            var row = (await service.LoadAsync(id)).Value!; Require(row.Details == edit && row.IsActive && !row.HasCharges && row.UpdatedAt is null);
        });
        if (id == 0) throw new InvalidOperationException("Required fictional fixture missing");
        await suite.Check("Duplicate code including case variants returns field feedback", async () =>
        {
            using var service = Service(); var result = await service.CreateAsync(edit with { ViolationCode = edit.ViolationCode.ToLowerInvariant() }); Require(!result.Success && result.Errors!.ContainsKey("ViolationCode"));
        });
        await suite.Check("Unreferenced code, name, description, category and zero fine can change", async () =>
        {
            using var service = Service(); await service.LoadAsync(id); edit = edit with { ViolationCode = prefix + "-2", ViolationName = "Changed fictional name", FineAmount = 0, Category = ViolationService.Categories[2] };
            Require((await service.UpdateAsync(edit)).Success); var row = (await service.LoadAsync(id)).Value!; Require(row.Details == edit && row.UpdatedAt is not null);
        });
        await suite.Check("Same-timestamp case-only concurrent edits demand reload", async () =>
        {
            using var service = Service(); var row = (await service.LoadAsync(id)).Value!;
            await using var change = new SqlCommand("UPDATE dbo.Violations SET ViolationName=UPPER(ViolationName) WHERE ViolationID=@id", c, tx); change.Parameters.AddWithValue("@id", id); await change.ExecuteNonQueryAsync();
            Require((await repo.ReadAsync(id, default))!.UpdatedAt == row.UpdatedAt && (await service.UpdateAsync(edit)).RequiresReload);
            Require(!await repo.DeactivateAsync(actor, row, default)); edit = edit with { ViolationName = edit.ViolationName.ToUpperInvariant() };
        });
        await suite.Check("Late ticket reference blocks code correction at save", async () =>
        {
            using var service = Service(); await service.LoadAsync(id);
            await using var create = new SqlCommand("""
                INSERT dbo.Tickets(TicketNumber,DriverID,VehicleID,TrafficEnforcerID,EncodedByPersonnelID,ViolationDateTime,GeographicLocationID,StreetLandmark)
                SELECT @number,MIN(d.DriverID),(SELECT MIN(VehicleID) FROM dbo.Vehicles),(SELECT MIN(TrafficEnforcerID) FROM dbo.TrafficEnforcers),@person,'2026-01-01',@geo,N'Fictional rollback test' FROM dbo.Drivers d;
                DECLARE @ticket int=CONVERT(int,SCOPE_IDENTITY());
                INSERT dbo.TicketViolations(TicketID,ViolationID,ViolationNameAtRecording,FineAmountAtRecording) VALUES(@ticket,@id,N'Original fictional charge',12.34);
                SELECT @ticket;
                """, c, tx);
            create.Parameters.AddWithValue("@number", "P3C" + Guid.NewGuid().ToString("N")); create.Parameters.AddWithValue("@person", actor.PersonnelID); create.Parameters.AddWithValue("@geo", driver.Contact.GeographicLocationID); create.Parameters.AddWithValue("@id", id);
            ticket = (int)(await create.ExecuteScalarAsync())!;
            Require((await service.UpdateAsync(edit with { ViolationCode = prefix + "-3" })).RequiresReload);
        });
        await suite.Check("Referenced code rejects case-only changes and survives soft-deleted ticket", async () =>
        {
            await using var command = new SqlCommand("UPDATE dbo.Tickets SET IsDeleted=1,DeletedAt=EncodedAt,DeletedByPersonnelID=@person WHERE TicketID=@ticket", c, tx);
            command.Parameters.AddWithValue("@person", actor.PersonnelID); command.Parameters.AddWithValue("@ticket", ticket); await command.ExecuteNonQueryAsync();
            var row = (await repo.ReadAsync(id, default))!; Require(row.HasCharges);
            Require(!await repo.UpdateAsync(actor, row, edit with { ViolationCode = edit.ViolationCode.ToLowerInvariant() }, default));
        });
        await suite.Check("Current fine/name changes preserve historical fine/name and snapshot total", async () =>
        {
            using var service = Service(); await service.LoadAsync(id); edit = edit with { FineAmount = ViolationService.MaximumFine, ViolationName = "New current fictional name" }; Require((await service.UpdateAsync(edit)).Success);
            Require((await service.LoadAsync(id)).Value!.FineAmount == ViolationService.MaximumFine);
            await using var check = new SqlCommand("SELECT COUNT(*) FROM dbo.TicketViolations WHERE TicketID=@ticket AND ViolationNameAtRecording=N'Original fictional charge' AND FineAmountAtRecording=12.34; SELECT SUM(FineAmountAtRecording) FROM dbo.TicketViolations WHERE TicketID=@ticket;", c, tx); check.Parameters.AddWithValue("@ticket", ticket);
            await using var r = await check.ExecuteReaderAsync(); await r.ReadAsync(); Require(r.GetInt32(0) == 1); await r.NextResultAsync(); await r.ReadAsync(); Require(r.GetDecimal(0) == 12.34m);
        });
        await suite.Check("Legacy category is retained without reclassifying existing samples", async () =>
        {
            await using var legacy = new SqlCommand("UPDATE dbo.Violations SET Category=N'Fictional sample' WHERE ViolationID=@id", c, tx); legacy.Parameters.AddWithValue("@id", id); await legacy.ExecuteNonQueryAsync();
            using var service = Service(); var row = (await service.LoadAsync(id)).Value!; edit = row.Details with { FineAmount = 250 }; Require((await service.UpdateAsync(edit)).Success && (await service.LoadAsync(id)).Value!.Category == "Fictional sample");
        });
        await suite.Check("Inactive or mismatched actors cannot create/update/deactivate", async () =>
        {
            var row = (await repo.ReadAsync(id, default))!; Require(!await repo.UpdateAsync(actor with { PersonnelID = int.MaxValue }, row, edit, default));
            await using var command = new SqlCommand("UPDATE dbo.UserAccounts SET IsActive=0 WHERE UserAccountID=@id", c, tx); command.Parameters.AddWithValue("@id", actor.UserAccountID); await command.ExecuteNonQueryAsync();
            Require(await repo.CreateAsync(actor, edit with { ViolationCode = prefix + "-DENY" }, default) is null && !await repo.DeactivateAsync(actor, row, default));
            command.CommandText = "UPDATE dbo.UserAccounts SET IsActive=1 WHERE UserAccountID=@id"; await command.ExecuteNonQueryAsync();
        });
        await suite.Check("Deactivation preserves charges, hides active lookup and retains uniqueness", async () =>
        {
            using var service = Service(); var row = (await service.LoadAsync(id)).Value!; Require((await service.DeactivateAsync(row)).Success);
            Require((await service.ActiveViolationsAsync(edit.ViolationCode)).Value!.Total == 0 && (await service.FindCodeAsync(edit.ViolationCode)).Value is { IsActive: false, HasCharges: true });
            Require(!(await service.CreateAsync(edit with { Category = ViolationService.Categories[0] })).Success);
            await using var check = new SqlCommand("SELECT COUNT(*) FROM dbo.TicketViolations WHERE TicketID=@ticket AND ViolationNameAtRecording=N'Original fictional charge' AND FineAmountAtRecording=12.34", c, tx); check.Parameters.AddWithValue("@ticket", ticket); Require((int)(await check.ExecuteScalarAsync())! == 1);
        });
        await suite.Check("SQL literal wildcard search and combined filters do not interpolate input", async () =>
        {
            using var service = Service(); var special = ViolationTests.Edit with { ViolationCode = prefix + "%_[~", ViolationName = "Fictional punctuation" }; Require((await service.CreateAsync(special)).Success);
            Require((await service.SearchAsync(new("%_[~", special.Category))).Value!.Total == 1);
            Require((await service.SearchAsync(new("' OR 1=1 --"))).Value!.Total == 0);
            Require((await service.SearchAsync(new("%_[~", special.Category, ViolationStatusFilter.Inactive))).Value!.Total == 0);
        });
        await suite.Check("Thousand fictional scratch entries page completely without loading all rows", async () =>
        {
            await using var create = new SqlCommand("""
                ;WITH n AS (SELECT 1 AS i UNION ALL SELECT i+1 FROM n WHERE i<1000)
                INSERT dbo.Violations(ViolationCode,ViolationName,ViolationDescription,Category,FineAmount)
                SELECT @prefix+RIGHT('0000'+CONVERT(varchar(4),i),4),N'Fictional scale test',REPLICATE(N'x',500),N'Parking and Road Use',0.01 FROM n OPTION(MAXRECURSION 1000);
                """, c, tx); create.Parameters.AddWithValue("@prefix", prefix + "S"); await create.ExecuteNonQueryAsync();
            using var service = Service(); var ids = new HashSet<int>();
            for (int page = 1; page <= 20; page++)
            {
                var result = (await service.SearchAsync(new(prefix + "S", "Parking and Road Use", Page: page))).Value!;
                Require(result.Total == 1000 && result.Rows.Count == 50 && result.Rows.All(r => r.ViolationDescription.Length == 500)); foreach (var row in result.Rows) Require(ids.Add(row.ViolationID));
            }
            Require(ids.Count == 1000 && (await service.SearchAsync(new(prefix + "S", Page: 21))).Value!.Page == 20);
            Require((await service.SearchAsync(new(prefix + "S", Status: ViolationStatusFilter.Inactive))).Value!.Total == 0);
        });
        await suite.Check("Existing values unchanged even before scratch rollback", async () => Require(before.SequenceEqual(await FingerprintAllAsync(c, tx, keys))));
    }
}

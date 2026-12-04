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

// Durable mode is never included in the regression runner; it needs separate approval.
internal static class PhotoSqlTests
{
    private const string Target = "ManilaTMO_P4A_CommitVerification";
    private const string Connection = "Server=.\\SQLEXPRESS;Database=" + Target + ";Integrated Security=True;Encrypt=True;TrustServerCertificate=True;Connect Timeout=5;ConnectRetryCount=0;Pooling=False";
    internal static async Task RunAsync(Suite suite, string root, bool commit)
    {
        await using var app = await OpenAsync("ManilaTMO"); await using var scratch = await OpenAsync("ManilaTMO_P1A_Verification");
        await VerifySchemaAsync(app, root); await VerifySchemaAsync(scratch, root);
        var appBefore = await FingerprintAllAsync(app); var scratchBefore = await FingerprintAllAsync(scratch);
        try
        {
            if (commit) await DurableAsync(suite, root);
            else
            {
                foreach (string kind in new[] { "none", "jpeg", "png", "charge-failure", "deleted" })
                    await suite.Check("Rollback SQL photo lifecycle: " + kind, async () =>
                    {
                        await AssertDatabaseAsync(scratch, "ManilaTMO_P1A_Verification");
                        await using var tx = (SqlTransaction)await scratch.BeginTransactionAsync();
                        try
                        {
                            var f = await TicketSqlTests.SeedAsync(scratch, tx);
                            string photoRoot = Path.Combine(suite.Directory, kind);
                            var store = PhotoTests.Store(photoRoot);
                            var request = f.Request with { Photo = kind == "none" ? null : await PhotoTests.Selection(suite.Directory, kind == "jpeg" ? "scratch.jpg" : "scratch-" + kind + ".png") };
                            var hooks = kind == "charge-failure" ? new TicketRepositoryHooks { AtStage = (stage, _, _, _) => stage == TicketWriteStage.AfterCharge ? throw new IOException("Injected first-charge failure") : Task.CompletedTask } : null;
                            using var service = PhotoTests.Service(new SqlTicketRepository(scratch, tx, hooks), store, PersonnelTests.Session(f.Actor.PersonnelID, f.Actor.UserAccountID));
                            var result = await service.CreateAsync(request);
                            if (kind == "charge-failure")
                            {
                                Require(result.Status == TicketSaveStatus.TechnicalFailure);
                                Require(await TicketSqlTests.ScalarAsync(scratch, tx, "SELECT COUNT(*) FROM dbo.Tickets WHERE TicketNumber=@number", number: request.TicketNumber) == 0);
                                Require(Directory.GetFiles(Path.Combine(photoRoot, ".staging")).Length == 0); return;
                            }
                            Require(result.Status == TicketSaveStatus.StagedForVerification && !result.Success && result.Receipt!.TotalFine == 69.12m && result.Receipt.Charges.Count == 2);
                            Require(result.Receipt!.EncodedByPersonnelID == f.Actor.PersonnelID);
                            if (kind == "none") Require(result.Receipt.PhotoRelativePath is null && !Directory.Exists(photoRoot));
                            else
                            {
                                Require(TicketPhotoStore.IsRelativePhotoPath(result.Receipt.PhotoRelativePath));
                                Require(!File.Exists(Path.Combine(photoRoot, result.Receipt.PhotoRelativePath!)));
                                await using var command = new SqlCommand("SELECT PhotoRelativePath FROM dbo.Tickets WHERE TicketID=@id", scratch, tx);
                                command.Parameters.Add("@id", SqlDbType.Int).Value = result.Receipt.TicketID;
                                Require((string)(await command.ExecuteScalarAsync())! == result.Receipt.PhotoRelativePath);
                                var exact = request with { PhotoRelativePath = result.Receipt.PhotoRelativePath };
                                Require((await new SqlTicketRepository(scratch, tx).ReconcileAsync(f.Actor, exact, default)).Status == TicketReconciliationStatus.Matching);
                                Require((await new SqlTicketRepository(scratch, tx).ReconcileAsync(f.Actor, exact with { PhotoRelativePath = null }, default)).Status == TicketReconciliationStatus.Conflict);
                            }
                            if (kind == "deleted") await TicketSqlTests.ScalarAsync(scratch, tx, "UPDATE dbo.Tickets SET IsDeleted=1,DeletedAt=SYSDATETIME(),DeletedByPersonnelID=EncodedByPersonnelID WHERE TicketID=@id; SELECT 1;", result.Receipt.TicketID);
                            var recovered = await service.ReconcileAsync(request with { Photo = null });
                            Require(recovered.Status == TicketReconciliationStatus.Matching && recovered.IsDeleted == (kind == "deleted"));
                            if (kind != "none") Require(recovered.Photo?.Availability == TicketPhotoAvailability.Pending && !File.Exists(Path.Combine(photoRoot, result.Receipt.PhotoRelativePath!)));
                        }
                        finally { if (tx.Connection is not null) await tx.RollbackAsync(); }
                    });
            }
        }
        finally
        {
            await suite.Check("All original application and scratch values preserved across ten tables", async () =>
                Require(appBefore.SequenceEqual(await FingerprintAllAsync(app)) && scratchBefore.SequenceEqual(await FingerprintAllAsync(scratch))));
        }
    }
    private static async Task<SqlConnection> OpenIsolated()
    {
        var c = new SqlConnection(Connection);
        try { await c.OpenAsync(); await AssertDatabaseAsync(c, Target); return c; }
        catch { await c.DisposeAsync(); throw; }
    }
    private static async Task DurableAsync(Suite suite, string root)
    {
        await using var control = await OpenIsolated();
        string sql = string.Join("\n", new[] { "expected_schema.sql", "expected_indexes_and_guards.sql", "assert_schema.sql" }
            .Select(name => File.ReadAllText(Path.Combine(root, "database", "verification", name))));
        const string allowed = "N'ManilaTMO', N'ManilaTMO_P1A_Verification'"; Require(sql.Contains(allowed));
        await using (var schema = new SqlCommand(sql.Replace(allowed, "N'" + Target + "'").Replace("$(SchemaStage)", "COMPLETE"), control) { CommandTimeout = 60 }) await schema.ExecuteNonQueryAsync();
        var keys = new Dictionary<string, int>();
        foreach (var (table, key) in Tables)
        { await using var command = new SqlCommand($"SELECT COALESCE(MAX({key}),0) FROM dbo.{table}", control); keys[table] = Convert.ToInt32(await command.ExecuteScalarAsync()); }
        var before = await FingerprintAllAsync(control); var counts = new Dictionary<string, int>();
        foreach (var (table, _) in Tables)
        { await using var command = new SqlCommand($"SELECT COUNT(*) FROM dbo.{table}", control); counts[table] = Convert.ToInt32(await command.ExecuteScalarAsync()); }
        string settingsPath = Path.Combine(suite.Directory, "isolated.json"); WriteSettings(settingsPath, Connection);
        var settings = new ConnectionSettingsProvider(settingsPath); var logger = new FileExceptionLogger(Path.Combine(suite.Directory, "logs"));
        string photoRoot = Path.Combine(suite.Directory, "photos");
        TicketSqlTests.Fixture f;
        // Exactly one set: one personnel/account, two drivers, one vehicle/enforcer, two violations (8 rows).
        await using (var tx = (SqlTransaction)await control.BeginTransactionAsync())
        {
            try { f = await TicketSqlTests.SeedAsync(control, tx); await tx.CommitAsync(); }
            catch { if (tx.Connection is not null) await tx.RollbackAsync(); throw; }
        }
        var receipts = new List<TicketSaveReceipt>();
        var png = await PhotoTests.Selection(suite.Directory, "durable-source.png"); var jpeg = await PhotoTests.Selection(suite.Directory, "durable-source.jpg");
        TicketService Service(TicketPhotoStore store, TicketRepositoryHooks? hooks = null)
            => new(hooks is null ? new SqlTicketRepository(settings, logger) : new SqlTicketRepository(settings, hooks),
                PersonnelTests.Session(f.Actor.PersonnelID, f.Actor.UserAccountID), logger, photos: store);
        try
        {
            foreach (string kind in new[] { "none", "jpeg", "png", "promotion", "acknowledgement" })
                await suite.Check("Durable isolated photo save and restart: " + kind, async () =>
                {
                    var request = f.Request with { TicketNumber = f.Request.TicketNumber + "-" + kind[..Math.Min(4, kind.Length)].ToUpperInvariant(), Photo = kind == "none" ? null : kind == "jpeg" ? jpeg : png };
                    var store = PhotoTests.Store(photoRoot, point => { if (kind == "promotion" && point == PhotoStoreStage.BeforePromote) throw new IOException("Injected postcommit promotion failure"); }, Target);
                    var hooks = kind == "acknowledgement" ? new TicketRepositoryHooks { Commit = async (tx, token) => { await tx.CommitAsync(token); throw new IOException("Injected lost acknowledgement after COMMIT"); } } : null;
                    using var service = Service(store, hooks); var result = await service.CreateAsync(request);
                    if (kind == "acknowledgement") Require(result.RequiresReconciliation && (await service.CreateAsync(request)).RequiresReconciliation);
                    else Require(result.Success);
                    if (kind == "promotion") Require(result.Photo?.Availability == TicketPhotoAvailability.Pending);
                    using var fresh = Service(PhotoTests.Store(photoRoot, database: Target));
                    var found = await fresh.ReconcileAsync(request with { Photo = null });
                    Require(found.Status == TicketReconciliationStatus.Matching && found.Receipt!.TotalFine == 69.12m && found.Receipt.Charges.Count == 2 && found.Receipt.EncodedByPersonnelID == f.Actor.PersonnelID);
                    receipts.Add(found.Receipt!);
                    Require(found.Photo?.Availability == (kind == "none" ? TicketPhotoAvailability.None : TicketPhotoAvailability.Available));
                    if (kind != "none")
                    {
                        string relative = found.Receipt!.PhotoRelativePath!;
                        Require(File.ReadAllBytes(Path.Combine(photoRoot, relative)).SequenceEqual(request.Photo!.CopyContent())); await PhotoTests.RestartProbe(photoRoot, relative);
                    }
                    await using var c = await OpenIsolated();
                    await using var command = new SqlCommand("SELECT COUNT(*) FROM dbo.Tickets t WHERE t.TicketNumber=@number AND (SELECT COUNT(*) FROM dbo.TicketViolations v WHERE v.TicketID=t.TicketID)=2", c);
                    command.Parameters.Add("@number", SqlDbType.VarChar, 40).Value = request.TicketNumber; Require((int)(await command.ExecuteScalarAsync())! == 1);
                });
        }
        finally
        {
            File.WriteAllText(Path.Combine(suite.Directory, "retained-receipts.json"), System.Text.Json.JsonSerializer.Serialize(receipts, new System.Text.Json.JsonSerializerOptions { WriteIndented = true }));
            await suite.Check("Existing isolated rows preserved; exact 23 new rows and four retained photos", async () =>
            {
                Require(before.SequenceEqual(await FingerprintAllAsync(control, maxKeys: keys)));
                var expected = new Dictionary<string, int> { ["AgencyPersonnel"] = 1, ["UserAccounts"] = 1, ["Drivers"] = 2, ["Vehicles"] = 1, ["TrafficEnforcers"] = 1, ["Violations"] = 2, ["Tickets"] = 5, ["TicketViolations"] = 10 };
                foreach (var (table, _) in Tables)
                { await using var command = new SqlCommand($"SELECT COUNT(*) FROM dbo.{table}", control); Require(Convert.ToInt32(await command.ExecuteScalarAsync()) - counts[table] == expected.GetValueOrDefault(table)); }
                Require(Directory.GetFiles(photoRoot, "*.jpg").Length == 1 && Directory.GetFiles(photoRoot, "*.png").Length == 3);
                Require(Directory.GetFiles(Path.Combine(photoRoot, ".staging")).Length == 0 && Directory.GetFiles(Path.Combine(photoRoot, ".pending")).Length == 0);
            });
        }
    }
}

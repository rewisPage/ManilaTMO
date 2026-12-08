using System.Diagnostics;
using System.Text.Json;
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

// Durable execution/continuation requires explicit approval; never invoked by the regression runner.
internal static class TicketUpdateCommitTests
{
    internal const string Target = "ManilaTMO_P4A_CommitVerification";
    private const string Identity = ".\\SQLEXPRESS|MANILATMO_P4A_COMMITVERIFICATION";
    private const string Connection = "Server=.\\SQLEXPRESS;Database=" + Target + ";Integrated Security=True;Encrypt=True;TrustServerCertificate=True;Connect Timeout=5;ConnectRetryCount=0;Pooling=False";
    private static async Task<SqlConnection> Open()
    {
        var c = new SqlConnection(Connection);
        try { await c.OpenAsync(); await AssertDatabaseAsync(c, Target); return c; }
        catch { await c.DisposeAsync(); throw; }
    }
    internal static async Task RunAsync(Suite suite, string root)
    {
        await using var app = await OpenAsync("ManilaTMO"); await using var scratch = await OpenAsync("ManilaTMO_P1A_Verification");
        var appBefore = await FingerprintAllAsync(app); var scratchBefore = await FingerprintAllAsync(scratch);
        await using var control = await Open();
        string schemaSql = string.Join("\n", new[] { "expected_schema.sql", "expected_indexes_and_guards.sql", "assert_schema.sql" }
            .Select(n => File.ReadAllText(Path.Combine(root, "database", "verification", n))));
        const string allowed = "N'ManilaTMO', N'ManilaTMO_P1A_Verification'"; Require(schemaSql.Contains(allowed));
        await using (var schema = new SqlCommand(schemaSql.Replace(allowed, "N'" + Target + "'").Replace("$(SchemaStage)", "COMPLETE"), control) { CommandTimeout = 60 })
            await schema.ExecuteNonQueryAsync();
        var before = await FingerprintAllAsync(control); var keys = new Dictionary<string, int>(); var counts = new Dictionary<string, int>();
        foreach (var (table, key) in Tables)
        {
            await using var cmd = new SqlCommand($"SELECT COALESCE(MAX({key}),0),COUNT(*) FROM dbo.{table};", control);
            await using var r = await cmd.ExecuteReaderAsync(); Require(await r.ReadAsync()); keys[table] = r.GetInt32(0); counts[table] = r.GetInt32(1);
        }
        string settingsPath = Path.Combine(suite.Directory, "isolated.json"); WriteSettings(settingsPath, Connection);
        var settings = new ConnectionSettingsProvider(settingsPath); var logger = new FileExceptionLogger(Path.Combine(suite.Directory, "logs"));
        string photoRoot = Path.Combine(suite.Directory, "photos"); TicketEditSnapshot? current = null; bool complete = false;
        async Task Case(string name, Func<Task> action)
        {
            bool passed = false;
            await suite.Check(name, async () => { await action(); passed = true; });
            if (!passed) throw new InvalidOperationException("Stop the durable package after a failed case; retain all evidence.");
        }
        try
        {
            TicketSqlTests.Fixture fixture; AuthenticatedSession editor;
            // Exactly ten NEW dependencies; no existing fixture is updated.
            await using (var tx = (SqlTransaction)await control.BeginTransactionAsync())
            {
                try
                {
                    fixture = await TicketSqlTests.SeedAsync(control, tx);
                    editor = (await SeedContextAsync(control, tx, "P5BE")).Actor;
                    await tx.CommitAsync();
                }
                catch { if (tx.Connection is not null) await tx.RollbackAsync(); throw; }
            }
            var png = await PhotoTests.Selection(suite.Directory, "source.png");
            var jpeg = await PhotoTests.Selection(suite.Directory, "source.jpg");
            TicketUpdateService Service(TicketUpdateHooks? hooks = null, Action<PhotoStoreStage>? photoHook = null)
                => new(hooks is null ? new SqlTicketUpdateRepository(settings, logger) : new SqlTicketUpdateRepository(settings, hooks),
                    PersonnelTests.Session(editor.PersonnelID, editor.UserAccountID), logger, PhotoTests.Store(photoRoot, photoHook, Identity));
            async Task<TicketEditSnapshot> Load()
            {
                var r = await new SqlTicketUpdateRepository(settings, logger).LoadAsync(editor, current!.Header.TicketID, default);
                Require(r.Status == TicketUpdateStatus.Success); return r.Snapshot!;
            }
            await Case("Create exactly one new two-charge photo fixture with original encoder", async () =>
            {
                using var create = new TicketService(new SqlTicketRepository(settings, logger),
                    PersonnelTests.Session(fixture.Actor.PersonnelID, fixture.Actor.UserAccountID), logger,
                    photos: PhotoTests.Store(photoRoot, database: Identity));
                var result = await create.CreateAsync(fixture.Request with { TicketNumber = "P5B-" + Guid.NewGuid().ToString("N"), Photo = png });
                Require(result.Success && result.Photo!.Availability == TicketPhotoAvailability.Available);
                var loaded = await new SqlTicketUpdateRepository(settings).LoadAsync(editor, result.Receipt!.TicketID, default);
                Require(loaded.Status == TicketUpdateStatus.Success); current = loaded.Snapshot!;
                Require(current.Header.EncodedByPersonnelID == fixture.Actor.PersonnelID && editor.PersonnelID != fixture.Actor.PersonnelID);
            });
            await Case("Different editing account commits remarks and deliberate re-add without changing original encoding", async () =>
            {
                using var service = Service(); await service.LoadAsync(current!.Header.TicketID);
                var original = current; var r = TicketUpdateRequest.From(original);
                r = r with { Fields = r.Fields with { Remarks = "Durable edit" }, Charges = [r.Charges[0] with { RetainedRowID = null }, r.Charges[1]] };
                var saved = await service.SaveAsync(r); Require(saved.Confirmed); current = await Load();
                Require(r.Matches(original, current) && current.Header.EncodedAt == original.Header.EncodedAt
                    && current.Header.EncodedByPersonnelID == fixture.Actor.PersonnelID);
            });
            await Case("Two real connections serialize competing edits and reject the stale writer", async () =>
            {
                var original = current!;
                var reached = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
                var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
                var secondStarted = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
                var firstRepo = new SqlTicketUpdateRepository(settings, new TicketUpdateHooks { AtStage = async (at, _, _, token) =>
                { if (at == TicketUpdateStage.AfterHeader) { reached.TrySetResult(); await release.Task.WaitAsync(TimeSpan.FromSeconds(4), token); } } });
                var secondRepo = new SqlTicketUpdateRepository(settings, new TicketUpdateHooks { AtStage = (at, _, _, _) =>
                { if (at == TicketUpdateStage.BeforeEligibility) secondStarted.TrySetResult(); return Task.CompletedTask; } });
                var r = TicketUpdateRequest.From(original);
                var first = firstRepo.UpdateAsync(editor, original, r with { Fields = r.Fields with { Remarks = "Concurrent winner" } }, () => true, default);
                Task<TicketUpdateResult>? second = null;
                try
                {
                    await reached.Task.WaitAsync(TimeSpan.FromSeconds(4));
                    second = secondRepo.UpdateAsync(editor, original, r with { Fields = r.Fields with { Remarks = "Stale loser" } }, () => true, default);
                    await secondStarted.Task.WaitAsync(TimeSpan.FromSeconds(2));
                    await Task.Delay(150); Require(!second.IsCompleted);
                }
                finally { release.TrySetResult(); }
                Require((await first).Status == TicketUpdateStatus.Success && (await second!).Status == TicketUpdateStatus.Conflict);
                current = await Load(); Require(current.Header.Fields.Remarks == "Concurrent winner");
            });
            await Case("Real transaction failure restores complete header/charge state", async () =>
            {
                using var service = Service(new TicketUpdateHooks { AtStage = (at, _, _, _) => at == TicketUpdateStage.AfterRemoval ? throw new IOException("Injected failure") : Task.CompletedTask });
                await service.LoadAsync(current!.Header.TicketID); var r = TicketUpdateRequest.From(current);
                r = r with { Charges = r.Charges.Select(c => c with { RetainedRowID = null }).ToArray() };
                Require((await service.SaveAsync(r)).Status == TicketUpdateStatus.TechnicalFailure);
                Require(current.SameState(await Load()));
            });
            foreach (bool lostAck in new[] { false, true })
                await Case(lostAck ? "Lost SQL acknowledgement is reconciled; new process recovers exact photo" : "Committed JPEG replacement survives promotion failure and new-process recovery", async () =>
                {
                    var hooks = lostAck ? new TicketUpdateHooks { Commit = async (tx, token) => { await tx.CommitAsync(token); throw new IOException("Injected acknowledgement loss"); } } : null;
                    using var service = Service(hooks, stage => { if (!lostAck && stage == PhotoStoreStage.BeforePromote) throw new IOException("Injected promotion failure"); });
                    await service.LoadAsync(current!.Header.TicketID);
                    var request = TicketUpdateRequest.From(current) with { PhotoAction = TicketPhotoAction.Replace, Photo = lostAck ? png : jpeg };
                    string oldPath = current.Header.PhotoRelativePath!; byte[] oldBytes = File.ReadAllBytes(Path.Combine(photoRoot, oldPath));
                    var result = await service.SaveAsync(request);
                    Require(lostAck ? result.Status == TicketUpdateStatus.Uncertain : result.Confirmed && result.Photo!.Availability == TicketPhotoAvailability.Pending);
                    if (lostAck) Require((await service.SaveAsync(request)).Status == TicketUpdateStatus.Busy);
                    await RecoveryProbe(settingsPath, photoRoot, current.Header.TicketID, editor);
                    var found = await service.CheckAsync();
                    Require(lostAck ? found.Status == TicketUpdateStatus.Matching : found.Status == TicketUpdateStatus.NoChanges);
                    Require(found.Photo!.Availability == TicketPhotoAvailability.Available);
                    current = await Load();
                    Require(current.Header.PhotoRelativePath != oldPath && oldBytes.SequenceEqual(File.ReadAllBytes(Path.Combine(photoRoot, oldPath))));
                    await FinalPhotoProbe(photoRoot, current.Header.PhotoRelativePath!);
                });
            await Case("Committed association removal retains all three finalized files", async () =>
            {
                using var service = Service(); await service.LoadAsync(current!.Header.TicketID);
                Require((await service.SaveAsync(TicketUpdateRequest.From(current) with { PhotoAction = TicketPhotoAction.Remove })).Confirmed);
                current = await Load(); Require(current.Header.PhotoRelativePath is null && current.TotalFine == 69.12m);
                Require(Directory.GetFiles(photoRoot, "*.png").Length == 2 && Directory.GetFiles(photoRoot, "*.jpg").Length == 1);
                foreach (string folder in new[] { ".updates", ".pending", ".staging" })
                    Require(Directory.GetFiles(Path.Combine(photoRoot, folder)).Length == 0);
            });
            complete = true;
        }
        finally
        {
            File.WriteAllText(Path.Combine(suite.Directory, "retained-ticket.json"), JsonSerializer.Serialize(current, new JsonSerializerOptions { WriteIndented = true }));
            await suite.Check("All original isolated/application/scratch rows remain unchanged", async () =>
            {
                Require(before.SequenceEqual(await FingerprintAllAsync(control, maxKeys: keys)));
                Require(appBefore.SequenceEqual(await FingerprintAllAsync(app)) && scratchBefore.SequenceEqual(await FingerprintAllAsync(scratch)));
            });
            if (complete) await suite.Check("Exactly thirteen new retained rows; no old fixture modified", async () =>
            {
                var expected = new Dictionary<string, int> { ["AgencyPersonnel"] = 2, ["UserAccounts"] = 2, ["Drivers"] = 2,
                    ["Vehicles"] = 1, ["TrafficEnforcers"] = 1, ["Violations"] = 2, ["Tickets"] = 1, ["TicketViolations"] = 2 };
                foreach (var (table, _) in Tables)
                { await using var cmd = new SqlCommand($"SELECT COUNT(*) FROM dbo.{table};", control); Require(Convert.ToInt32(await cmd.ExecuteScalarAsync()) - counts[table] == expected.GetValueOrDefault(table)); }
            });
        }
    }
    private static async Task RecoveryProbe(string settings, string photos, int id, AuthenticatedSession actor)
    {
        var info = new ProcessStartInfo(Environment.ProcessPath!) { UseShellExecute = false, CreateNoWindow = true };
        if (string.Equals(Path.GetFileNameWithoutExtension(Environment.ProcessPath), "dotnet", StringComparison.OrdinalIgnoreCase))
            info.ArgumentList.Add(typeof(TicketUpdateCommitTests).Assembly.Location);
        foreach (string arg in new[] { "--ticket-update-recover-probe", settings, photos, id.ToString(), actor.PersonnelID.ToString(),
            actor.UserAccountID.ToString(), "--allow-isolated-photo-recovery" }) info.ArgumentList.Add(arg);
        using var child = Process.Start(info)!;
        try { await child.WaitForExitAsync().WaitAsync(TimeSpan.FromSeconds(20)); Require(child.ExitCode == 0); }
        finally { if (!child.HasExited) child.Kill(true); }
    }
    internal static async Task<int> ProbeAsync(string[] args, string root)
    {
        if (args.Length != 7 || args[6] != "--allow-isolated-photo-recovery") return 1;
        try
        {
            string allowedRoot = Path.GetFullPath(Path.Combine(root, "tmp", "p5-b")) + Path.DirectorySeparatorChar;
            string settingsPath = Path.GetFullPath(args[1]), photoRoot = Path.GetFullPath(args[2]);
            Require(settingsPath.StartsWith(allowedRoot, StringComparison.OrdinalIgnoreCase) && photoRoot.StartsWith(allowedRoot, StringComparison.OrdinalIgnoreCase));
            var settings = new ConnectionSettingsProvider(settingsPath);
            var parsed = new SqlConnectionStringBuilder(settings.ReadConnectionString());
            Require(parsed.DataSource == ".\\SQLEXPRESS" && parsed.InitialCatalog == Target && parsed.IntegratedSecurity);
            using var service = new TicketUpdateService(new SqlTicketUpdateRepository(settings),
                PersonnelTests.Session(int.Parse(args[4]), int.Parse(args[5])), new FileExceptionLogger(Path.Combine(photoRoot, "logs")),
                PhotoTests.Store(photoRoot, database: Identity));
            Require((await service.LoadAsync(int.Parse(args[3]))).Status == TicketUpdateStatus.Success);
            var result = await service.CheckAsync(); Require(result.Photo?.Availability == TicketPhotoAvailability.Available);
            Console.WriteLine("PASS separate-process isolated update photo recovery"); return 0;
        }
        catch (Exception e) { Console.WriteLine("FAIL isolated update photo recovery: " + e.GetType().Name); return 1; }
    }
    internal static async Task FinalPhotoProbe(string photoRoot, string relative)
    {
        var info = new ProcessStartInfo(Environment.ProcessPath!) { UseShellExecute = false, CreateNoWindow = true };
        if (string.Equals(Path.GetFileNameWithoutExtension(Environment.ProcessPath), "dotnet", StringComparison.OrdinalIgnoreCase))
            info.ArgumentList.Add(typeof(TicketUpdateCommitTests).Assembly.Location);
        info.ArgumentList.Add("--ticket-update-photo-probe"); info.ArgumentList.Add(photoRoot); info.ArgumentList.Add(relative);
        using var child = Process.Start(info)!;
        try { await child.WaitForExitAsync().WaitAsync(TimeSpan.FromSeconds(15)); Require(child.ExitCode == 0); }
        finally { if (!child.HasExited) child.Kill(true); }
    }
    internal static async Task ResumeAsync(Suite suite, string root)
    {
        // Only the retained fixture from the stopped approved run; never seed another set.
        const int ticketID = 18, editorID = 15;
        const string ticketNumber = "P5B-E9869ADF4FFF47F38F92B0B55AFE6A3C";
        string previous = Path.Combine(root, "tmp", "p5-b", "ab6475f99fb94c32b658c947ea45fcb1");
        string photoRoot = Path.Combine(previous, "photos"), settingsPath = Path.Combine(previous, "isolated.json");
        var settings = new ConnectionSettingsProvider(settingsPath);
        var connection = new SqlConnectionStringBuilder(settings.ReadConnectionString());
        Require(connection.DataSource == ".\\SQLEXPRESS" && connection.InitialCatalog == Target && connection.IntegratedSecurity);
        var expected = JsonSerializer.Deserialize<TicketEditSnapshot>(File.ReadAllText(Path.Combine(previous, "retained-ticket.json")))!;
        Require(expected.Header.TicketID == ticketID && expected.Header.TicketNumber == ticketNumber && expected.Header.EncodedByPersonnelID == 14);
        await using var app = await OpenAsync("ManilaTMO"); await using var scratch = await OpenAsync("ManilaTMO_P1A_Verification");
        await using var control = await Open();
        var appBefore = await FingerprintAllAsync(app); var scratchBefore = await FingerprintAllAsync(scratch);
        async Task<byte[]> ProtectedRows()
        {
            using var hash = System.Security.Cryptography.IncrementalHash.CreateHash(System.Security.Cryptography.HashAlgorithmName.SHA256);
            foreach (var (table, key) in Tables)
            {
                await using var cmd = new SqlCommand($"SELECT * FROM dbo.{table}" + (table == "Tickets" ? " WHERE TicketID<>18" : "")
                    + $" ORDER BY {key} FOR JSON PATH, INCLUDE_NULL_VALUES;", control) { CommandTimeout = 60 };
                await using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync()) hash.AppendData(System.Text.Encoding.UTF8.GetBytes(reader.GetString(0)));
            }
            return hash.GetHashAndReset();
        }
        var protectedBefore = await ProtectedRows();
        var files = Directory.GetFiles(previous, "*.png").Concat(Directory.GetFiles(previous, "*.jpg"))
            .Concat(Directory.GetFiles(photoRoot, "*.png")).Concat(Directory.GetFiles(photoRoot, "*.jpg"))
            .ToDictionary(p => p, p => System.Security.Cryptography.SHA256.HashData(File.ReadAllBytes(p)));
        Require(files.Count == 4 && Directory.GetFiles(Path.Combine(photoRoot, ".updates")).Length == 0);
        var actor = PersonnelTests.Session(editorID, editorID).Current!;
        var logger = new FileExceptionLogger(Path.Combine(suite.Directory, "logs"));
        var repo = new SqlTicketUpdateRepository(settings, logger);
        TicketEditSnapshot? current = null;
        async Task Case(string name, Func<Task> action)
        {
            bool passed = false;
            await suite.Check(name, async () => { await action(); passed = true; });
            if (!passed) throw new InvalidOperationException("Stop continuation after failure; retain the same fixture and evidence.");
        }
        try
        {
            await Case("Exact retained ticket/JPEG precondition and corrected read-only child probe", async () =>
            {
                var loaded = await repo.LoadAsync(actor, ticketID, default); Require(loaded.Status == TicketUpdateStatus.Success);
                current = loaded.Snapshot!; Require(expected.SameState(current));
                await FinalPhotoProbe(photoRoot, current.Header.PhotoRelativePath!);
            });
            await Case("Remaining lost-acknowledgement replacement and separate-process recovery", async () =>
            {
                var captured = await PhotoTests.Store(photoRoot, database: Identity).CaptureAsync(Path.Combine(previous, "source.png"), default);
                Require(captured.Success);
                using var service = new TicketUpdateService(new SqlTicketUpdateRepository(settings,
                    new TicketUpdateHooks { Commit = async (tx, token) => { await tx.CommitAsync(token); throw new IOException("Injected lost acknowledgement"); } }),
                    PersonnelTests.Session(editorID, editorID), logger, PhotoTests.Store(photoRoot, database: Identity));
                Require((await service.LoadAsync(ticketID)).Status == TicketUpdateStatus.Success);
                var request = TicketUpdateRequest.From(current!) with { PhotoAction = TicketPhotoAction.Replace, Photo = captured.Selection };
                Require((await service.SaveAsync(request)).Status == TicketUpdateStatus.Uncertain);
                Require((await service.SaveAsync(request)).Status == TicketUpdateStatus.Busy);
                await RecoveryProbe(settingsPath, photoRoot, ticketID, actor);
                var found = await service.CheckAsync(); Require(found.Status == TicketUpdateStatus.Matching && found.Photo!.Availability == TicketPhotoAvailability.Available);
                current = found.Snapshot!; await FinalPhotoProbe(photoRoot, current.Header.PhotoRelativePath!);
            });
            await Case("Remaining association removal preserves three final photos and exact original fields/charges", async () =>
            {
                using var service = new TicketUpdateService(repo, PersonnelTests.Session(editorID, editorID), logger, PhotoTests.Store(photoRoot, database: Identity));
                Require((await service.LoadAsync(ticketID)).Status == TicketUpdateStatus.Success);
                var removed = await service.SaveAsync(TicketUpdateRequest.From(current!) with { PhotoAction = TicketPhotoAction.Remove });
                Require(removed.Confirmed); current = (await repo.LoadAsync(actor, ticketID, default)).Snapshot!;
                Require(current.Header == expected.Header with { PhotoRelativePath = null, UpdatedAt = current.Header.UpdatedAt }
                    && current.Charges.SequenceEqual(expected.Charges) && current.TotalFine == 69.12m);
                Require(Directory.GetFiles(photoRoot, "*.png").Length == 2 && Directory.GetFiles(photoRoot, "*.jpg").Length == 1);
                foreach (string folder in new[] { ".updates", ".pending", ".staging" }) Require(Directory.GetFiles(Path.Combine(photoRoot, folder)).Length == 0);
            });
        }
        finally
        {
            File.WriteAllText(Path.Combine(suite.Directory, "retained-ticket.json"), JsonSerializer.Serialize(current, new JsonSerializerOptions { WriteIndented = true }));
            await suite.Check("Every other isolated row, all charges, app/scratch data and four pre-existing images preserved", async () =>
            {
                Require(protectedBefore.SequenceEqual(await ProtectedRows()));
                Require(appBefore.SequenceEqual(await FingerprintAllAsync(app)) && scratchBefore.SequenceEqual(await FingerprintAllAsync(scratch)));
                foreach (var (path, hash) in files) Require(hash.SequenceEqual(System.Security.Cryptography.SHA256.HashData(File.ReadAllBytes(path))));
            });
        }
    }
    internal static async Task<int> PhotoProbeAsync(string[] args, string root)
    {
        if (args.Length != 3) return 1;
        try
        {
            string photoRoot = Path.GetFullPath(args[1]);
            Require(photoRoot.StartsWith(Path.GetFullPath(Path.Combine(root, "tmp", "p5-b")) + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase));
            var result = await PhotoTests.Store(photoRoot).LoadStoredAsync(args[2], default);
            Require(result.Availability == TicketPhotoAvailability.Available);
            Console.WriteLine("PASS separate-process read-only P5-B finalized photo"); return 0;
        }
        catch (Exception e) { Console.WriteLine("FAIL P5-B finalized photo: " + e.GetType().Name); return 1; }
    }
}

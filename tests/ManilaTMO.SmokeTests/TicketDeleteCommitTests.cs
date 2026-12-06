using System.Data;
using System.Diagnostics;
using System.Text.Json;
using ManilaTMO.DatabaseSetup;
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

// One separately approved fixture set. Never called by the normal regression gate.
internal static class TicketDeleteCommitTests
{
    private const string Target = "ManilaTMO_P4A_CommitVerification";
    private const string Identity = ".\\SQLEXPRESS|MANILATMO_P4A_COMMITVERIFICATION";
    private const string Connection = "Server=.\\SQLEXPRESS;Database=" + Target +
        ";Integrated Security=True;Encrypt=True;TrustServerCertificate=True;Connect Timeout=5;ConnectRetryCount=0;Pooling=False";
    private static async Task<SqlConnection> Open()
    {
        var c = new SqlConnection(Connection);
        try { await c.OpenAsync(); await AssertDatabaseAsync(c, Target); return c; }
        catch { await c.DisposeAsync(); throw; }
    }
    private static async Task<int> Spid(SqlConnection c, SqlTransaction tx)
    {
        await using var cmd = new SqlCommand("SELECT @@SPID;", c, tx);
        return Convert.ToInt32(await cmd.ExecuteScalarAsync());
    }
    private static async Task ProveBlocked(SqlConnection observer, int waiter, int holder)
    {
        Require(waiter > 0 && holder > 0 && waiter != holder);
        var watch = Stopwatch.StartNew();
        while (watch.Elapsed < TimeSpan.FromSeconds(2))
        {
            await using var cmd = new SqlCommand("SELECT COUNT(*) FROM sys.dm_exec_requests WHERE session_id=@waiter AND blocking_session_id=@holder AND wait_type LIKE N'LCK%';", observer);
            cmd.Parameters.Add("@waiter", SqlDbType.Int).Value = waiter;
            cmd.Parameters.Add("@holder", SqlDbType.Int).Value = holder;
            if (Convert.ToInt32(await cmd.ExecuteScalarAsync()) == 1) return;
            await Task.Delay(20);
        }
        throw new InvalidOperationException("The expected SQL lock wait was not observed.");
    }
    private static Dictionary<string, string> PriorImages(string root)
    {
        var files = new List<string>();
        string application = new TicketPhotoOptions().Root;
        if (Directory.Exists(application)) files.AddRange(Directory.GetFiles(application, "*", SearchOption.AllDirectories));
        foreach (string phase in new[] { "p4-a", "p4-b", "p4-c", "p5-a", "p5-b", "p5-c" })
        {
            string path = Path.Combine(root, "tmp", phase);
            if (Directory.Exists(path)) files.AddRange(Directory.GetFiles(path, "*", SearchOption.AllDirectories)
                .Where(p => Path.GetExtension(p).Equals(".png", StringComparison.OrdinalIgnoreCase)
                    || Path.GetExtension(p).Equals(".jpg", StringComparison.OrdinalIgnoreCase)));
        }
        return files.Distinct(StringComparer.OrdinalIgnoreCase).ToDictionary(p => p,
            p => Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(File.ReadAllBytes(p))));
    }
    internal static async Task RunAsync(Suite suite, string root)
    {
        // Fixed approval marker prevents an accidental second fixture set, including after failure.
        using (var marker = new FileStream(Path.Combine(root, "tmp", "p5-c", "durable-20261206.started"), FileMode.CreateNew))
        using (var writer = new StreamWriter(marker)) writer.WriteLine(suite.Directory);
        await using var app = await OpenAsync("ManilaTMO"); await using var scratch = await OpenAsync("ManilaTMO_P1A_Verification");
        await using var control = await Open();
        string schemaSql = string.Join("\n", new[] { "expected_schema.sql", "expected_indexes_and_guards.sql", "assert_schema.sql" }
            .Select(n => File.ReadAllText(Path.Combine(root, "database", "verification", n))));
        const string allowed = "N'ManilaTMO', N'ManilaTMO_P1A_Verification'";
        Require(schemaSql.Contains(allowed));
        await using (var schema = new SqlCommand(schemaSql.Replace(allowed, "N'" + Target + "'").Replace("$(SchemaStage)", "COMPLETE"), control) { CommandTimeout = 60 })
            await schema.ExecuteNonQueryAsync();
        // Ensure the read-only lock observer is permitted before creating any fixture.
        await using (var probe = new SqlCommand("SELECT COUNT(*) FROM sys.dm_exec_requests;", control)) await probe.ExecuteScalarAsync();
        var appBefore = await FingerprintAllAsync(app); var scratchBefore = await FingerprintAllAsync(scratch);
        var before = await FingerprintAllAsync(control); var images = PriorImages(root);
        var applicationImages = Directory.Exists(new TicketPhotoOptions().Root) ? TicketReadTests.Manifest(new TicketPhotoOptions().Root) : [];
        var keys = new Dictionary<string, int>(); var counts = new Dictionary<string, int>();
        foreach (var (table, key) in Tables)
        {
            await using var cmd = new SqlCommand($"SELECT COALESCE(MAX({key}),0),COUNT(*) FROM dbo.{table};", control);
            await using var r = await cmd.ExecuteReaderAsync(); Require(await r.ReadAsync());
            keys[table] = r.GetInt32(0); counts[table] = r.GetInt32(1);
        }
        File.WriteAllText(Path.Combine(suite.Directory, "baseline-counts.json"), JsonSerializer.Serialize(counts));
        File.WriteAllText(Path.Combine(suite.Directory, "prior-images.json"), JsonSerializer.Serialize(images));
        string settingsPath = Path.Combine(suite.Directory, "isolated.json"); WriteSettings(settingsPath, Connection);
        var settings = new ConnectionSettingsProvider(settingsPath);
        var logger = new FileExceptionLogger(Path.Combine(suite.Directory, "logs"));
        var originals = new List<TicketEditSnapshot>(); var finals = new List<TicketEditSnapshot>();
        string photoRoot = Path.Combine(suite.Directory, "photos");
        char[] encoderSecret = NewSecret(), deletingSecret = NewSecret();
        TicketSqlTests.Fixture? fixture = null; AuthenticatedSession? deleting = null;
        bool complete = false;
        async Task Case(string name, Func<Task> action)
        {
            bool passed = false;
            await suite.Check(name, async () => { await action(); passed = true; });
            if (!passed) throw new InvalidOperationException("Stopped durable package at first failed operation; retain all evidence.");
        }
        async Task<TicketEditSnapshot> Read(int id)
        {
            var result = await new SqlTicketDeleteRepository(settings, logger).LoadAsync(deleting!, id, default);
            Require(result.Status == TicketDeleteStatus.Loaded); return result.Snapshot!;
        }
        async Task<TicketPasswordConfirmationService.Permit> Confirm(TicketPasswordConfirmationService confirmation,
            AuthenticatedSession actor, TicketEditSnapshot original, char[] secret)
        {
            var verified = await confirmation.VerifyAsync(actor, original, secret, default);
            Require(verified.Permit is not null); return verified.Permit!;
        }
        try
        {
            await Case("Create exactly three two-charge tickets with new encoder/deleting accounts and two retained photos", async () =>
            {
                await using (var tx = (SqlTransaction)await control.BeginTransactionAsync())
                {
                    try
                    {
                        fixture = await TicketSqlTests.SeedAsync(control, tx);
                        deleting = (await SeedContextAsync(control, tx, "P5CD")).Actor;
                        foreach (var pair in new[] { (fixture.Actor.UserAccountID, encoderSecret), (deleting.UserAccountID, deletingSecret) })
                        {
                            await using var cmd = new SqlCommand("UPDATE dbo.UserAccounts SET PasswordHash=@hash WHERE UserAccountID=@id;", control, tx);
                            cmd.Parameters.Add("@id", SqlDbType.Int).Value = pair.UserAccountID;
                            cmd.Parameters.Add("@hash", SqlDbType.NVarChar, 255).Value = PasswordHash.Create(pair.Item2);
                            Require(await cmd.ExecuteNonQueryAsync() == 1);
                        }
                        await tx.CommitAsync();
                    }
                    catch { if (tx.Connection is not null) await tx.RollbackAsync(); throw; }
                }
                var png = await PhotoTests.Selection(suite.Directory, "source.png");
                var jpeg = await PhotoTests.Selection(suite.Directory, "source.jpg");
                foreach (var photo in new TicketPhotoSelection?[] { png, jpeg, null })
                {
                    using var create = new TicketService(new SqlTicketRepository(settings, logger),
                        PersonnelTests.Session(fixture!.Actor.PersonnelID, fixture.Actor.UserAccountID), logger,
                        photos: PhotoTests.Store(photoRoot, database: Identity));
                    var result = await create.CreateAsync(fixture.Request with { TicketNumber = "P5C-" + Guid.NewGuid().ToString("N"), Photo = photo });
                    Require(result.Success);
                    if (photo is not null) Require(result.Photo?.Availability == TicketPhotoAvailability.Available);
                    var original = await Read(result.Receipt!.TicketID);
                    Require(original.Charges.Count == 2 && original.TotalFine == 69.12m
                        && original.Header.EncodedByPersonnelID == fixture.Actor.PersonnelID && fixture.Actor.PersonnelID != deleting!.PersonnelID);
                    originals.Add(original);
                    File.WriteAllText(Path.Combine(suite.Directory, "original-tickets.json"), JsonSerializer.Serialize(originals));
                }
            });
            var session = PersonnelTests.Session(deleting!.PersonnelID, deleting.UserAccountID);
            var actor = session.Current!;
            using var confirmation = new TicketPasswordConfirmationService(new SqlAuthenticationRepository(settings), new(), session);
            await Case("Real edit-first lock wait rejects stale deletion; fresh confirmation deletes the reviewed edited ticket", async () =>
            {
                var original = originals[0];
                using var permit = await Confirm(confirmation, actor, original, deletingSecret);
                var reached = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
                var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
                var secondStarted = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
                int holder = 0, waiter = 0;
                var updater = new SqlTicketUpdateRepository(settings, new TicketUpdateHooks { AtStage = async (at, c, tx, token) =>
                {
                    if (at == TicketUpdateStage.AfterHeader)
                    { holder = await Spid(c, tx); reached.TrySetResult(); await release.Task.WaitAsync(TimeSpan.FromSeconds(4), token); }
                } });
                var deleter = new SqlTicketDeleteRepository(settings, logger, new TicketDeleteHooks { AtStage = async (at, c, tx, _) =>
                { if (at == TicketDeleteStage.BeforeEligibility) { waiter = await Spid(c, tx); secondStarted.TrySetResult(); } } });
                var request = TicketUpdateRequest.From(original);
                request = request with { Fields = request.Fields with { Remarks = "P5-C concurrent edit winner" } };
                var first = updater.UpdateAsync(actor, original, request, () => session.TryAuthorizeTicketCommit(actor, default), default);
                Task<TicketDeleteResult>? second = null;
                try
                {
                    await reached.Task.WaitAsync(TimeSpan.FromSeconds(4));
                    second = deleter.DeleteAsync(actor, original, permit, () => session.TryAuthorizeTicketCommit(actor, default), default);
                    await secondStarted.Task.WaitAsync(TimeSpan.FromSeconds(2));
                    await ProveBlocked(control, waiter, holder); Require(!second.IsCompleted);
                }
                finally
                {
                    release.TrySetResult();
                    await Task.WhenAll(second is null ? new Task[] { first } : new Task[] { first, second }).WaitAsync(TimeSpan.FromSeconds(8));
                }
                Require((await first).Status == TicketUpdateStatus.Success && (await second!).Status == TicketDeleteStatus.Conflict);
                var edited = await Read(original.Header.TicketID);
                Require(request.Matches(original, edited) && edited.Charges.SequenceEqual(original.Charges));
                originals[0] = edited; // This reviewed edited state is the preservation baseline for deletion.
                using var service = new TicketDeleteService(new SqlTicketDeleteRepository(settings, logger), confirmation, session, logger);
                Require((await service.LoadAsync(edited.Header.TicketID)).Status == TicketDeleteStatus.Loaded);
                Require((await service.VerifyAndDeleteAsync(deletingSecret)).Status == TicketDeleteStatus.Committed);
                var saved = await Read(edited.Header.TicketID); Require(TicketDeletionState.Preserved(edited, saved)); finals.Add(saved);
            });
            await Case("Real delete-first lock wait rejects stale edit; second actor cannot overwrite deletion attribution", async () =>
            {
                var original = originals[1];
                using var permit = await Confirm(confirmation, actor, original, deletingSecret);
                var reached = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
                var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
                var secondStarted = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
                int holder = 0, waiter = 0;
                var deleter = new SqlTicketDeleteRepository(settings, logger, new TicketDeleteHooks { AtStage = async (at, c, tx, token) =>
                {
                    if (at == TicketDeleteStage.AfterMetadata)
                    { holder = await Spid(c, tx); reached.TrySetResult(); await release.Task.WaitAsync(TimeSpan.FromSeconds(4), token); }
                } });
                var updater = new SqlTicketUpdateRepository(settings, new TicketUpdateHooks { AtStage = async (at, c, tx, _) =>
                { if (at == TicketUpdateStage.BeforeEligibility) { waiter = await Spid(c, tx); secondStarted.TrySetResult(); } } });
                var request = TicketUpdateRequest.From(original);
                request = request with { Fields = request.Fields with { Remarks = "Stale edit must not save" } };
                var first = deleter.DeleteAsync(actor, original, permit, () => session.TryAuthorizeTicketCommit(actor, default), default);
                Task<TicketUpdateResult>? second = null;
                try
                {
                    await reached.Task.WaitAsync(TimeSpan.FromSeconds(4));
                    second = updater.UpdateAsync(actor, original, request, () => session.TryAuthorizeTicketCommit(actor, default), default);
                    await secondStarted.Task.WaitAsync(TimeSpan.FromSeconds(2));
                    await ProveBlocked(control, waiter, holder); Require(!second.IsCompleted);
                }
                finally
                {
                    release.TrySetResult();
                    await Task.WhenAll(second is null ? new Task[] { first } : new Task[] { first, second }).WaitAsync(TimeSpan.FromSeconds(8));
                }
                Require((await first).Status == TicketDeleteStatus.Committed && (await second!).Status == TicketUpdateStatus.Conflict);
                var saved = await Read(original.Header.TicketID); Require(TicketDeletionState.Preserved(original, saved));
                var otherSession = PersonnelTests.Session(fixture!.Actor.PersonnelID, fixture.Actor.UserAccountID);
                using var otherConfirmation = new TicketPasswordConfirmationService(new SqlAuthenticationRepository(settings), new(), otherSession);
                using var otherPermit = await Confirm(otherConfirmation, otherSession.Current!, original, encoderSecret);
                var repeat = await new SqlTicketDeleteRepository(settings, logger).DeleteAsync(otherSession.Current!, original, otherPermit,
                    () => otherSession.TryAuthorizeTicketCommit(otherSession.Current!, default), default);
                Require(repeat.Status == TicketDeleteStatus.AlreadyDeleted && saved.SameState(await Read(original.Header.TicketID)));
                finals.Add(saved);
            });
            await Case("Real rollback restores ticket; lost COMMIT acknowledgement freezes repeat then reconciles", async () =>
            {
                var original = originals[2];
                using (var failing = new TicketDeleteService(new SqlTicketDeleteRepository(settings, logger,
                    new TicketDeleteHooks { AtStage = (at, _, _, _) => at == TicketDeleteStage.AfterMetadata ? throw new IOException("Injected precommit fault") : Task.CompletedTask }),
                    confirmation, session, logger))
                {
                    await failing.LoadAsync(original.Header.TicketID);
                    Require((await failing.VerifyAndDeleteAsync(deletingSecret)).Status == TicketDeleteStatus.TechnicalFailure);
                    Require(original.SameState(await Read(original.Header.TicketID)));
                }
                using var uncertain = new TicketDeleteService(new SqlTicketDeleteRepository(settings, logger,
                    new TicketDeleteHooks { Commit = async (tx, token) => { await tx.CommitAsync(token); throw new IOException("Injected lost acknowledgement"); } }),
                    confirmation, session, logger);
                await uncertain.LoadAsync(original.Header.TicketID);
                Require((await uncertain.VerifyAndDeleteAsync(deletingSecret)).Status == TicketDeleteStatus.Uncertain && uncertain.RequiresReconciliation);
                Require((await uncertain.VerifyAndDeleteAsync(deletingSecret)).Status == TicketDeleteStatus.Busy);
                var checkedResult = await uncertain.CheckAsync();
                Require(checkedResult.Status == TicketDeleteStatus.ConfirmedDeleted && !uncertain.RequiresReconciliation);
                var saved = await Read(original.Header.TicketID);
                Require(checkedResult.Snapshot!.SameState(saved) && TicketDeletionState.Preserved(original, saved)); finals.Add(saved);
            });
            string receiptsPath = Path.Combine(suite.Directory, "retained-tickets.json");
            File.WriteAllText(receiptsPath, JsonSerializer.Serialize(finals, new JsonSerializerOptions { WriteIndented = true }));
            await Case("Separate read-only process confirms all three committed deletion receipts", async () =>
                await ChildProbe(settingsPath, receiptsPath, actor));
            await Case("Deleted tickets disappear from searches; numbers remain reserved; history and photos remain exact", async () =>
            {
                var read = new SqlTicketReadRepository(settings);
                for (int i = 0; i < originals.Count; i++)
                {
                    var original = originals[i]; var saved = await Read(original.Header.TicketID);
                    Require(finals[i].SameState(saved) && TicketDeletionState.Preserved(original, saved)
                        && saved.Header.DeletedByPersonnelID == actor.PersonnelID && saved.TotalFine == 69.12m);
                    foreach (var search in new[] { new TicketSearch(TicketNumber: saved.Header.TicketNumber),
                        new TicketSearch(ViolationID: saved.Charges[0].ViolationID), new TicketSearch(IncidentDate: saved.Header.Fields.ViolationDateTime.Date),
                        new TicketSearch(Location: "Fictional") })
                    {
                        var found = await read.SearchAsync(actor, search, default);
                        Require(found.Success && found.Value!.Rows.All(t => t.TicketID != saved.Header.TicketID));
                    }
                    Require((await read.GetDetailsAsync(actor, saved.Header.TicketID, default)).Status == TicketReadStatus.NotFound);
                    var duplicate = await new SqlTicketRepository(settings, logger).CreateAsync(fixture!.Actor,
                        fixture.Request with { TicketNumber = saved.Header.TicketNumber }, () => true, default);
                    Require(duplicate.Status == TicketSaveStatus.Conflict && duplicate.Errors?.ContainsKey("TicketNumber") == true);
                    if (i < 2)
                    {
                        string source = Path.Combine(suite.Directory, i == 0 ? "source.png" : "source.jpg");
                        string photo = Path.Combine(photoRoot, saved.Header.PhotoRelativePath!);
                        Require(File.ReadAllBytes(source).SequenceEqual(File.ReadAllBytes(photo)));
                    }
                    else Require(saved.Header.PhotoRelativePath is null);
                }
                Require(Directory.GetFiles(photoRoot, "*.png").Length == 1 && Directory.GetFiles(photoRoot, "*.jpg").Length == 1);
                foreach (string folder in new[] { ".pending", ".staging" })
                    Require(!Directory.Exists(Path.Combine(photoRoot, folder)) || Directory.GetFiles(Path.Combine(photoRoot, folder)).Length == 0);
                Require(!Directory.Exists(Path.Combine(photoRoot, ".updates")) || Directory.GetFiles(Path.Combine(photoRoot, ".updates")).Length == 0);
            });
            complete = true;
        }
        finally
        {
            Array.Clear(encoderSecret); Array.Clear(deletingSecret);
            File.WriteAllText(Path.Combine(suite.Directory, "retained-tickets.json"), JsonSerializer.Serialize(finals, new JsonSerializerOptions { WriteIndented = true }));
            await suite.Check("All original isolated/application/scratch rows and pre-existing photo bytes are preserved", async () =>
            {
                Require(before.SequenceEqual(await FingerprintAllAsync(control, maxKeys: keys)));
                Require(appBefore.SequenceEqual(await FingerprintAllAsync(app)) && scratchBefore.SequenceEqual(await FingerprintAllAsync(scratch)));
                foreach (var (path, hash) in images)
                    Require(File.Exists(path) && hash == Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(File.ReadAllBytes(path))));
                Require(applicationImages.SequenceEqual(Directory.Exists(new TicketPhotoOptions().Root) ? TicketReadTests.Manifest(new TicketPhotoOptions().Root) : []));
            });
            if (complete) await suite.Check("Exactly nineteen new retained rows with three soft-deleted tickets and six preserved charges", async () =>
            {
                var expected = new Dictionary<string, int> { ["AgencyPersonnel"] = 2, ["UserAccounts"] = 2, ["Drivers"] = 2,
                    ["Vehicles"] = 1, ["TrafficEnforcers"] = 1, ["Violations"] = 2, ["Tickets"] = 3, ["TicketViolations"] = 6 };
                foreach (var (table, _) in Tables)
                {
                    await using var cmd = new SqlCommand($"SELECT COUNT(*) FROM dbo.{table};", control);
                    Require(Convert.ToInt32(await cmd.ExecuteScalarAsync()) - counts[table] == expected.GetValueOrDefault(table));
                }
            });
        }
    }
    private static async Task ChildProbe(string settings, string receipts, AuthenticatedSession actor)
    {
        var info = new ProcessStartInfo(Environment.ProcessPath!) { UseShellExecute = false, CreateNoWindow = true };
        if (string.Equals(Path.GetFileNameWithoutExtension(Environment.ProcessPath), "dotnet", StringComparison.OrdinalIgnoreCase))
            info.ArgumentList.Add(typeof(TicketDeleteCommitTests).Assembly.Location);
        foreach (string arg in new[] { "--ticket-delete-commit-probe", settings, receipts, actor.PersonnelID.ToString(), actor.UserAccountID.ToString() })
            info.ArgumentList.Add(arg);
        using var child = Process.Start(info)!;
        try { await child.WaitForExitAsync().WaitAsync(TimeSpan.FromSeconds(20)); Require(child.ExitCode == 0); }
        finally { if (!child.HasExited) child.Kill(true); }
    }
    internal static async Task<int> ProbeAsync(string[] args, string root)
    {
        if (args.Length != 5) return 1;
        try
        {
            string allowed = Path.GetFullPath(Path.Combine(root, "tmp", "p5-c")) + Path.DirectorySeparatorChar;
            string settingsPath = Path.GetFullPath(args[1]), receipts = Path.GetFullPath(args[2]);
            Require(settingsPath.StartsWith(allowed, StringComparison.OrdinalIgnoreCase) && receipts.StartsWith(allowed, StringComparison.OrdinalIgnoreCase));
            var settings = new ConnectionSettingsProvider(settingsPath);
            var parsed = new SqlConnectionStringBuilder(settings.ReadConnectionString());
            Require(parsed.DataSource == ".\\SQLEXPRESS" && parsed.InitialCatalog == Target && parsed.IntegratedSecurity);
            var actor = PersonnelTests.Session(int.Parse(args[3]), int.Parse(args[4])).Current!;
            var expected = JsonSerializer.Deserialize<TicketEditSnapshot[]>(File.ReadAllText(receipts))!;
            Require(expected.Length == 3);
            var repository = new SqlTicketDeleteRepository(settings);
            foreach (var receipt in expected)
            {
                var loaded = await repository.LoadAsync(actor, receipt.Header.TicketID, default);
                Require(loaded.Status == TicketDeleteStatus.Loaded && receipt.Header.IsDeleted && receipt.SameState(loaded.Snapshot!));
            }
            Console.WriteLine("PASS separate-process read-only P5-C deletion receipts"); return 0;
        }
        catch (Exception e) { Console.WriteLine("FAIL isolated deletion receipt probe: " + e.GetType().Name); return 1; }
    }
}

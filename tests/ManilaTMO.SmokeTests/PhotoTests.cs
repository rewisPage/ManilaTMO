using System.Diagnostics;
using System.Drawing.Imaging;
using System.Text.Json;
using ManilaTMO.WinForms.Configuration;
using ManilaTMO.WinForms.Data;
using ManilaTMO.WinForms.Forms;
using ManilaTMO.WinForms.Infrastructure;
using ManilaTMO.WinForms.Models;
using ManilaTMO.WinForms.Services;
using static ManilaTMO.SmokeTests.AuthenticationTests;
using static ManilaTMO.SmokeTests.TicketUiTests;

namespace ManilaTMO.SmokeTests;

internal static class PhotoTests
{
    internal static async Task<int> RunAsync(string[] args, string root)
    {
        if (args.Length == 3 && args[0] == "--photos-restart-probe")
        {
            try
            {
                string run = Path.GetFullPath(args[1]);
                Require(run.StartsWith(Path.Combine(root, "tmp", "p4-c") + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase));
                var store = Store(run); var request = TicketTests.Request;
                var receipt = TicketTests.Receipt(request) with { PhotoRelativePath = args[2] };
                Require((await store.RecoverAsync(PersonnelTests.Session().Current!, request, receipt, default)).Availability == TicketPhotoAvailability.Available);
                return 0;
            }
            catch { return 1; }
        }
        bool files = args.SequenceEqual(new[] { "--photos" });
        bool ui = args.SequenceEqual(new[] { "--photos-ui" });
        bool sql = args.SequenceEqual(new[] { "--photos-sql", "--allow-scratch-writes" });
        bool commit = args.SequenceEqual(new[] { "--photos-commit-sql", "--allow-isolated-writes" });
        if (!files && !ui && !sql && !commit) { Console.WriteLine("FAIL: explicit photo mode and approved write flag required."); return 1; }
        string directory = Path.Combine(root, "tmp", "p4-c", Guid.NewGuid().ToString("N")); Directory.CreateDirectory(directory);
        var suite = new Suite(directory, "photo");
        try
        {
            if (files) await FilesAsync(suite);
            else if (ui) await InUiAsync(() => UiAsync(suite));
            else await PhotoSqlTests.RunAsync(suite, root, commit);
        }
        catch (Exception e) { suite.Fail("Photo infrastructure", e); }
        return suite.Finish();
    }
    internal static TicketPhotoStore Store(string root, Action<PhotoStoreStage>? hook = null, string database = "TEST|PHOTOS")
        => new(new() { Root = root }, () => database, new FileExceptionLogger(Path.Combine(root, "logs"))) { Hook = hook };
    internal static TicketService Service(ITicketRepository repository, TicketPhotoStore store, SessionContext? session = null)
        => new(repository, session ?? PersonnelTests.Session(), new FileExceptionLogger(Path.GetTempPath()), () => TicketTests.Now, store);
    internal static string FixtureImage(string directory, string name = "source.png")
    {
        Directory.CreateDirectory(directory); string path = Path.Combine(directory, name);
        using var bitmap = new Bitmap(320, 180);
        using (var g = Graphics.FromImage(bitmap)) { g.Clear(Color.LightSkyBlue); g.FillRectangle(Brushes.DarkBlue, 30, 30, 140, 90); }
        bitmap.Save(path, Path.GetExtension(name) == ".png" ? ImageFormat.Png : ImageFormat.Jpeg); return path;
    }
    internal static async Task<TicketPhotoSelection> Selection(string directory, string name = "source.png")
    {
        var capture = await Store(Path.Combine(directory, "unused")).CaptureAsync(FixtureImage(directory, name), default);
        Require(capture.Success); return capture.Selection!;
    }
    internal static async Task RestartProbe(string root, string relative)
    {
        var info = new ProcessStartInfo(Environment.ProcessPath!) { UseShellExecute = false, CreateNoWindow = true };
        if (string.Equals(Path.GetFileNameWithoutExtension(Environment.ProcessPath), "dotnet", StringComparison.OrdinalIgnoreCase)) info.ArgumentList.Add(typeof(PhotoTests).Assembly.Location);
        info.ArgumentList.Add("--photos-restart-probe"); info.ArgumentList.Add(root); info.ArgumentList.Add(relative);
        using var process = Process.Start(info)!;
        try { await process.WaitForExitAsync().WaitAsync(TimeSpan.FromSeconds(15)); Require(process.ExitCode == 0); }
        finally { if (!process.HasExited) process.Kill(true); }
    }
    internal sealed class Repository : ITicketRepository
    {
        internal TicketSaveStatus Outcome = TicketSaveStatus.Success;
        internal TicketReconciliationStatus Reconciliation = TicketReconciliationStatus.Matching;
        internal TicketCreateRequest? Saved;
        internal int Calls;
        internal Func<Task>? Wait;
        public async Task<TicketSaveResult> CreateAsync(AuthenticatedSession actor, TicketCreateRequest request, Func<bool> admit, CancellationToken token)
        {
            Calls++; Saved = request; if (Wait is not null) await Wait();
            if (!admit()) return new(TicketSaveStatus.SessionEnded, "Session ended");
            return new(Outcome, "Synthetic SQL outcome", Outcome == TicketSaveStatus.Success ? TicketTests.Receipt(request, actor.PersonnelID) : null);
        }
        public Task<TicketReconciliationResult> ReconcileAsync(AuthenticatedSession actor, TicketCreateRequest request, CancellationToken token)
            => Task.FromResult(new TicketReconciliationResult(Reconciliation, "Synthetic reconciliation",
                Reconciliation == TicketReconciliationStatus.Matching ? TicketTests.Receipt(Saved ?? request, actor.PersonnelID) : null));
    }
    private static async Task FilesAsync(Suite suite)
    {
        string NewRoot() => Path.Combine(suite.Directory, Guid.NewGuid().ToString("N"));
        var photo = await Selection(suite.Directory);
        await suite.Check("JPEG/PNG capture is immutable and releases source handles", async () =>
        {
            foreach (string name in new[] { "valid.png", "valid.jpeg" })
            {
                string source = FixtureImage(suite.Directory, name); var bytes = File.ReadAllBytes(source);
                var result = await Store(NewRoot()).CaptureAsync(source, default); Require(result.Success);
                using (new FileStream(source, FileMode.Open, FileAccess.ReadWrite, FileShare.None)) { }
                File.Move(source, source + ".moved");
                var copy = result.Selection!.CopyContent(); copy[0] = 0;
                Require(result.Selection.CopyContent().SequenceEqual(bytes));
            }
        });
        await suite.Check("Unsupported, mismatched, empty, truncated, header-only and inaccessible files rejected", async () =>
        {
            var store = Store(NewRoot()); byte[] png = photo.CopyContent();
            foreach (var (name, content) in new[] { ("bad.jpg", png), ("bad.gif", png), ("empty.png", Array.Empty<byte>()), ("truncated.png", png[..^10]), ("header.png", png[..24]) })
            { string path = Path.Combine(suite.Directory, name); File.WriteAllBytes(path, content); Require(!(await store.CaptureAsync(path, default)).Success); }
            Require(!(await store.CaptureAsync(Path.Combine(suite.Directory, "missing.png"), default)).Success);
            string locked = FixtureImage(suite.Directory, "locked.png"); using var handle = new FileStream(locked, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
            Require(!(await store.CaptureAsync(locked, default)).Success);
        });
        await suite.Check("Exact 5 MiB inclusive boundary, boundary+1, pixel and dimension limits", async () =>
        {
            byte[] bytes = PadPng(photo.CopyContent(), 5 * 1024 * 1024);
            string path = Path.Combine(suite.Directory, "boundary.png"); File.WriteAllBytes(path, bytes);
            Require((await Store(NewRoot()).CaptureAsync(path, default)).Success);
            File.WriteAllBytes(path + ".png", bytes.Concat(new byte[] { 0 }).ToArray());
            Require(!(await Store(NewRoot()).CaptureAsync(path + ".png", default)).Success);
            foreach (var options in new[] { new TicketPhotoOptions { Root = NewRoot(), MaximumPixels = 320 * 180 - 1 }, new TicketPhotoOptions { Root = NewRoot(), MaximumDimension = 319 } })
                Require(!(await new TicketPhotoStore(options, () => "TEST", new FileExceptionLogger(suite.Directory)).CaptureAsync(FixtureImage(suite.Directory, Guid.NewGuid() + ".png"), default)).Success);
        });
        await suite.Check("No-photo save never accesses blocked storage and cannot inject a SQL path", async () =>
        {
            string blocked = Path.Combine(suite.Directory, "root-is-file"); File.WriteAllText(blocked, "retained"); var repo = new Repository();
            using var service = Service(repo, Store(blocked));
            Require((await service.CreateAsync(TicketTests.Request with { PhotoRelativePath = "evil.png" })).Success);
            Require(repo.Saved!.PhotoRelativePath is null && File.ReadAllText(blocked) == "retained");
        });
        foreach (var stage in new[] { PhotoStoreStage.BeforeCopy, PhotoStoreStage.AfterCopy, PhotoStoreStage.BeforeMarker })
            await suite.Check("Preparation failure at " + stage + " prevents SQL and cleans owned files", async () =>
            {
                string root = NewRoot(); var repo = new Repository();
                using var service = Service(repo, Store(root, point => { if (point == stage) throw new IOException(); }));
                Require((await service.CreateAsync(TicketTests.Request with { Photo = photo })).Status == TicketSaveStatus.TechnicalFailure && repo.Calls == 0);
                Require(!Directory.GetFiles(root, "*", SearchOption.AllDirectories).Any(x => x.EndsWith(".tmp") || x.EndsWith(".json") || x.EndsWith(".writing")));
            });
        await suite.Check("Known rollback cleans its attempt; denied cleanup retains and reports it", async () =>
        {
            foreach (bool denied in new[] { false, true })
            {
                string root = NewRoot(); var repo = new Repository { Outcome = TicketSaveStatus.TechnicalFailure };
                using var service = Service(repo, Store(root, point => { if (denied && point == PhotoStoreStage.BeforeCleanup) throw new IOException(); }));
                var result = await service.CreateAsync(TicketTests.Request with { Photo = photo });
                Require(result.Status == TicketSaveStatus.TechnicalFailure && Directory.GetFiles(Path.Combine(root, ".staging")).Length == (denied ? 1 : 0));
                Require(!denied || result.Photo?.Availability == TicketPhotoAvailability.Pending);
            }
        });
        await suite.Check("Unique generated paths, original bytes, successful promotion and new process loading", async () =>
        {
            string root = NewRoot(); var repo = new Repository(); using var service = Service(repo, Store(root)); var paths = new HashSet<string>();
            for (int i = 0; i < 2; i++)
            {
                var result = await service.CreateAsync(TicketTests.Request with { Photo = photo, TicketNumber = "PHOTO-" + i });
                Require(result.Success && result.Photo?.Availability == TicketPhotoAvailability.Available);
                string relative = result.Receipt!.PhotoRelativePath!; Require(TicketPhotoStore.IsRelativePhotoPath(relative) && paths.Add(relative));
                Require(File.ReadAllBytes(Path.Combine(root, relative)).SequenceEqual(photo.CopyContent())); await RestartProbe(root, relative);
            }
            Require(Directory.GetFiles(Path.Combine(root, ".pending")).Length == 0);
        });
        await suite.Check("Postcommit promotion failure stays Success; fresh service recovers without insert", async () =>
        {
            string root = NewRoot(); var repo = new Repository();
            using (var service = Service(repo, Store(root, point => { if (point == PhotoStoreStage.BeforePromote) throw new IOException(); })))
            { var result = await service.CreateAsync(TicketTests.Request with { Photo = photo }); Require(result.Success && result.Photo?.Availability == TicketPhotoAvailability.Pending); }
            using var fresh = Service(repo, Store(root)); var found = await fresh.ReconcileAsync(TicketTests.Request);
            Require(found.Status == TicketReconciliationStatus.Matching && found.Photo?.Availability == TicketPhotoAvailability.Available && repo.Calls == 1);
        });
        await suite.Check("Lost acknowledgement freezes saves; absence/conflict/unresolved preserve uncertain bytes", async () =>
        {
            foreach (var outcome in new[] { TicketReconciliationStatus.Absent, TicketReconciliationStatus.Conflict, TicketReconciliationStatus.Unresolved, TicketReconciliationStatus.Matching })
            {
                string root = NewRoot(); var repo = new Repository { Outcome = TicketSaveStatus.Uncertain, Reconciliation = outcome };
                using var service = Service(repo, Store(root)); Require((await service.CreateAsync(TicketTests.Request with { Photo = photo })).RequiresReconciliation);
                Require((await service.CreateAsync(TicketTests.Request)).RequiresReconciliation && repo.Calls == 1);
                var found = await service.ReconcileAsync(TicketTests.Request);
                if (outcome == TicketReconciliationStatus.Matching) Require(found.Photo?.Availability == TicketPhotoAvailability.Available);
                else Require(Directory.GetFiles(Path.Combine(root, ".staging")).Length == 1 && Directory.GetFiles(Path.Combine(root, ".pending"), "*.json").Length == 1);
            }
        });
        await suite.Check("Malformed paths, wrong database/digest/actor, malformed marker and active lease cannot recover", async () =>
        {
            foreach (string path in new[] { "../x.jpg", "C:\\x.jpg", "\\\\server\\x.png", "\\\\?\\C:\\x.png", "x:stream.png", new string('a', 32) + "/x.jpg", new string('a', 32) + ".gif" }) Require(!TicketPhotoStore.IsRelativePhotoPath(path));
            string root = NewRoot(); var store = Store(root); var actor = PersonnelTests.Session().Current!;
            var prepared = await store.PrepareAsync(photo, actor, TicketTests.Request, default);
            var receipt = TicketTests.Receipt(TicketTests.Request) with { PhotoRelativePath = prepared.RelativePath };
            Require((await Store(root).RecoverAsync(actor, TicketTests.Request, receipt, default)).Availability == TicketPhotoAvailability.Unavailable);
            prepared.Dispose();
            Require((await Store(root, database: "OTHER").RecoverAsync(actor, TicketTests.Request, receipt, default)).Availability == TicketPhotoAvailability.Unavailable);
            Require((await store.RecoverAsync(actor, TicketTests.Request with { StreetLandmark = "changed" }, receipt, default)).Availability == TicketPhotoAvailability.Unavailable);
            Require((await store.RecoverAsync(PersonnelTests.Session(9, 9).Current!, TicketTests.Request, receipt, default)).Availability == TicketPhotoAvailability.Unavailable);
            File.WriteAllText(Path.Combine(root, ".pending", prepared.ID + ".json"), "{malformed");
            Require((await store.RecoverAsync(actor, TicketTests.Request, receipt, default)).Availability == TicketPhotoAvailability.Unavailable);
            Require(File.Exists(Path.Combine(root, ".staging", prepared.ID + ".tmp")));
        });
        await suite.Check("Destination collision never overwrites; missing/corrupt final keeps SQL success", async () =>
        {
            string root = NewRoot(); var repo = new Repository();
            var store = Store(root, stage => { if (stage == PhotoStoreStage.BeforePromote) File.WriteAllText(Path.Combine(root, repo.Saved!.PhotoRelativePath!), "collision sentinel"); });
            using var service = Service(repo, store); var result = await service.CreateAsync(TicketTests.Request with { Photo = photo });
            Require(result.Success && result.Photo?.Availability == TicketPhotoAvailability.Pending);
            Require(File.ReadAllText(Path.Combine(root, repo.Saved!.PhotoRelativePath!)) == "collision sentinel");
            Require((await service.CheckPhotoAsync()).Availability == TicketPhotoAvailability.Unavailable);
            string cleanRoot = NewRoot(); var cleanRepo = new Repository(); using var cleanService = Service(cleanRepo, Store(cleanRoot));
            var saved = await cleanService.CreateAsync(TicketTests.Request with { Photo = photo }); string final = Path.Combine(cleanRoot, saved.Receipt!.PhotoRelativePath!);
            File.Move(final, final + ".retained"); Require((await cleanService.CheckPhotoAsync()).Availability == TicketPhotoAvailability.Unavailable);
            File.WriteAllText(final, "corrupt new fixture"); Require((await cleanService.CheckPhotoAsync()).Availability == TicketPhotoAvailability.Unavailable);
        });
        await suite.Check("Concurrent save and logout cannot publish an uncommitted attachment", async () =>
        {
            string root = NewRoot(); var release = new TaskCompletionSource(); var repo = new Repository { Wait = () => release.Task }; var session = PersonnelTests.Session();
            using var service = Service(repo, Store(root), session); var save = service.CreateAsync(TicketTests.Request with { Photo = photo });
            await Until(() => repo.Calls == 1); Require((await service.CreateAsync(TicketTests.Request)).Status == TicketSaveStatus.Busy);
            session.Clear(); release.SetResult(); Require((await save).Status == TicketSaveStatus.SessionEnded);
            Require(Directory.GetFiles(root, "*.png").Length == 0 && Directory.GetFiles(Path.Combine(root, ".staging")).Length == 0);
        });
        await suite.Check("Junction storage is rejected without writes outside the configured boundary", async () =>
        {
            string outside = NewRoot(), link = NewRoot(); Directory.CreateDirectory(outside);
            var info = new ProcessStartInfo("cmd.exe") { UseShellExecute = false, CreateNoWindow = true, RedirectStandardOutput = true, RedirectStandardError = true };
            info.Arguments = "/c mklink /J \"" + link + "\" \"" + outside + "\"";
            using var process = Process.Start(info)!; await process.WaitForExitAsync(); Require(process.ExitCode == 0);
            var repo = new Repository(); using var service = Service(repo, Store(link));
            Require((await service.CreateAsync(TicketTests.Request with { Photo = photo })).Status == TicketSaveStatus.TechnicalFailure && repo.Calls == 0);
            Require(!Directory.Exists(Path.Combine(outside, ".staging")));
        });
    }
    private static byte[] PadPng(byte[] png, int length)
    {
        int payload = length - png.Length - 12; byte[] chunk = new byte[payload + 12];
        System.Buffers.Binary.BinaryPrimitives.WriteInt32BigEndian(chunk, payload);
        "tEXt"u8.CopyTo(chunk.AsSpan(4)); "padding\0"u8.CopyTo(chunk.AsSpan(8)); chunk.AsSpan(16, payload - 8).Fill((byte)'x');
        uint crc = uint.MaxValue;
        foreach (byte b in chunk.AsSpan(4, payload + 4)) { crc ^= b; for (int i = 0; i < 8; i++) crc = (crc & 1) != 0 ? (crc >> 1) ^ 0xedb88320 : crc >> 1; }
        System.Buffers.Binary.BinaryPrimitives.WriteUInt32BigEndian(chunk.AsSpan(payload + 8), ~crc);
        return png[..^12].Concat(chunk).Concat(png[^12..]).ToArray();
    }
    private static async Task UiAsync(Suite suite)
    {
        await suite.Check("Photo selection, cancel, invalid replacement, review invalidation and removal", async () =>
        {
            var store = Store(Path.Combine(suite.Directory, "ui-store")); var fake = new FakeService { CapturePhoto = store.CaptureAsync };
            using var form = new TicketEditForm(fake); form.Show(); await Fill(form); AddRow(form, 0); AddRow(form, 1); Tab(form, 4);
            Require(C<Button>(form, "saveButton").Enabled);
            string path = FixtureImage(suite.Directory); Tab(form, 3); await form.SelectPhotoAsync(path);
            var preview = C<PictureBox>(form, "photoPictureBox").Image; Require(preview is not null && !C<Button>(form, "saveButton").Enabled);
            await form.SelectPhotoAsync(null); await form.SelectPhotoAsync(Path.Combine(suite.Directory, "missing.png"));
            Require(ReferenceEquals(preview, C<PictureBox>(form, "photoPictureBox").Image));
            using (new FileStream(path, FileMode.Open, FileAccess.ReadWrite, FileShare.None)) { }
            Capture(form, suite.Directory, "photo-tab"); Tab(form, 4);
            Require(C<TextBox>(form, "reviewTextBox").Text.Contains("source.png") && C<PictureBox>(form, "reviewPhotoPictureBox").Image is not null);
            Capture(form, suite.Directory, "photo-review"); Tab(form, 3); Click(form, "removePhotoButton");
            Require(C<PictureBox>(form, "photoPictureBox").Image is null); bool disposed = false;
            try { _ = preview!.Width; } catch (ArgumentException) { disposed = true; } Require(disposed);
            Tab(form, 4); Require(C<TextBox>(form, "reviewTextBox").Text.Contains("None (optional)"));
        });
        await suite.Check("Committed photo warning freezes Save and exposes Check photo without reinsertion", async () =>
        {
            var store = Store(Path.Combine(suite.Directory, "warning-store"));
            var fake = new FakeService { CapturePhoto = store.CaptureAsync, Save = r => Task.FromResult(new TicketSaveResult(TicketSaveStatus.Success, "Saved", TicketTests.Receipt(r) with { PhotoRelativePath = new string('a', 32) + ".png" }) { Photo = new(TicketPhotoAvailability.Pending, "Ticket saved. Check photo to retry finalization.") }) };
            using var form = new TicketEditForm(fake); form.Show(); await Fill(form); AddRow(form, 0); AddRow(form, 1);
            Tab(form, 3); await form.SelectPhotoAsync(FixtureImage(suite.Directory, "warning.png")); Tab(form, 4); Click(form, "saveButton");
            await Until(() => C<Button>(form, "cancelButton").Text.Contains("Close"));
            Require(!C<Button>(form, "saveButton").Enabled && !C<Button>(form, "choosePhotoButton").Enabled && !C<Button>(form, "removePhotoButton").Enabled);
            Tab(form, 3); Require(C<Button>(form, "checkPhotoButton").Enabled); Click(form, "checkPhotoButton");
            await Until(() => C<Label>(form, "photoStatusLabel").Text.Contains("unavailable"));
            Require(fake.Writes == 1 && C<PictureBox>(form, "photoPictureBox").Image is null);
            Capture(form, suite.Directory, "photo-unavailable");
        });
        await suite.Check("Photo capture freezes edits and ignores late results after logout", async () =>
        {
            var release = new TaskCompletionSource<TicketPhotoCaptureResult>(); var fake = new FakeService { CapturePhoto = (_, _) => release.Task };
            using var form = new TicketEditForm(fake); form.Show(); await Ready(form); Tab(form, 3);
            var selecting = form.SelectPhotoAsync("synthetic.png"); Require(!C<Button>(form, "choosePhotoButton").Enabled && !C<Button>(form, "removePhotoButton").Enabled);
            fake.Session.Clear(); release.SetResult(new(true, "late", await Selection(suite.Directory, "late.png"))); await selecting;
            Require(form.IsDisposed || C<PictureBox>(form, "photoPictureBox").Image is null);
        });
    }
}

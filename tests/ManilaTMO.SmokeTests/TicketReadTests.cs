using System.Security.Cryptography;
using ManilaTMO.WinForms.Data;
using ManilaTMO.WinForms.Infrastructure;
using ManilaTMO.WinForms.Models;
using ManilaTMO.WinForms.Services;
using static ManilaTMO.SmokeTests.AuthenticationTests;

namespace ManilaTMO.SmokeTests;

internal static class TicketReadTests
{
    internal static readonly TicketListRow Row = new(71, "READ-71", new(2026, 1, 2, 23, 59, 59),
        "Violating Driver", "D-71", "PLATE-71", "Fictional Enforcer", "Barangay 1 - Literal%_[~ Street, Manila", 2, 25m, "Original Encoder", new(2026, 1, 3));
    internal static readonly TicketDetails Details = new(Row, 91, "PERSON-91", "Sedan / Make / Blue", "Different Owner", "OWNER-92", "BADGE-93",
        true, false, true, "Long remarks\r\nSecond line", [new(501, 401, "CODE-1", "Recorded first name", 12.5m, false), new(502, 402, "CODE-2", "Recorded second name", 12.5m, true)]);
    internal static TicketReadService Service(FakeRepository repo, SessionContext? session = null, ITicketPhotoReader? photos = null)
        => new(repo, photos ?? new FakePhotos(), session ?? PersonnelTests.Session(), new FileExceptionLogger(Path.GetTempPath()));
    internal static async Task<int> RunAsync(string[] args, string root)
    {
        bool offline = args.SequenceEqual(new[] { "--ticket-read" });
        bool ui = args.SequenceEqual(new[] { "--ticket-read-ui" });
        bool readOnly = args.SequenceEqual(new[] { "--ticket-read-readonly-sql" });
        bool scratch = args.SequenceEqual(new[] { "--ticket-read-sql", "--allow-scratch-writes" });
        if (!offline && !ui && !readOnly && !scratch) { Console.WriteLine("FAIL: select an explicit ticket-read mode and approved scratch flag."); return 1; }
        string directory = Path.Combine(root, "tmp", "p5-a", Guid.NewGuid().ToString("N")); Directory.CreateDirectory(directory);
        var suite = new Suite(directory, "ticket-read");
        try
        {
            if (offline) await Checks(suite);
            else if (ui) await TicketUiTests.InUiAsync(() => TicketReadUiTests.RunAsync(suite));
            else await TicketReadSqlTests.RunAsync(suite, root, readOnly);
        }
        catch (Exception e) { suite.Fail("Ticket retrieval infrastructure", e); }
        return suite.Finish();
    }
    private static async Task Checks(Suite suite)
    {
        await suite.Check("Normalize filters without changing Manila calendar day or truncating IDs", async () =>
        {
            var repo = new FakeRepository(); using var service = Service(repo);
            Require((await service.SearchAsync(new(" READ-71 ", 401, new DateTime(2026, 1, 2, 15, 0, 0, DateTimeKind.Utc), " Street ", 2))).Success);
            Require(repo.LastSearch == new TicketSearch("READ-71", 401, new(2026, 1, 2), "Street", 2));
            Require(repo.LastSearch!.IncidentDate!.Value.Kind == DateTimeKind.Unspecified);
        });
        await suite.Check("Invalid filter bounds never query SQL", async () =>
        {
            var repo = new FakeRepository(); using var service = Service(repo);
            foreach (var search in new[] { new TicketSearch(new string('x', 41)), new(ViolationID: 0), new(ViolationID: -1), new(Location: new string('x', 201)), new(Page: 0) })
                Require((await service.SearchAsync(search)).Status == TicketReadStatus.ValidationFailure);
            Require(repo.SearchCalls == 0);
            Require((await service.SearchAsync(new(IncidentDate: DateTime.MaxValue, Page: long.MaxValue))).Success);
        });
        await suite.Check("Logged-out and replaced sessions cannot retrieve", async () =>
        {
            var repo = new FakeRepository(); var session = PersonnelTests.Session(); using var service = Service(repo, session);
            session.Clear(); Require((await service.SearchAsync(new())).Status == TicketReadStatus.SessionEnded && repo.SearchCalls == 0);
            Require((await service.GetDetailsAsync(71)).Status == TicketReadStatus.SessionEnded);
            Require((await service.GetPhotoAsync(71)).Status == TicketReadStatus.SessionEnded);
        });
        await suite.Check("Logout discards late results from a provider ignoring cancellation", async () =>
        {
            var done = new TaskCompletionSource<TicketReadResult<TicketPage>>();
            var repo = new FakeRepository { Search = _ => done.Task }; var session = PersonnelTests.Session(); using var service = Service(repo, session);
            var pending = service.SearchAsync(new()); session.Clear(); done.SetResult(new(TicketReadStatus.Success, new([Row], 1, 1)));
            Require((await pending).Status == TicketReadStatus.SessionEnded);
        });
        await suite.Check("Actor deactivation invalidates session rather than reporting empty results", async () =>
        {
            var repo = new FakeRepository { Search = _ => Task.FromResult(new TicketReadResult<TicketPage>(TicketReadStatus.SessionEnded)) };
            var session = PersonnelTests.Session(); using var service = Service(repo, session);
            Require((await service.SearchAsync(new())).Status == TicketReadStatus.SessionEnded && !session.IsAuthenticated);
        });
        await suite.Check("Cancelled and failed reads have distinct safe outcomes", async () =>
        {
            var repo = new FakeRepository(); using var service = Service(repo);
            using var cts = new CancellationTokenSource(); cts.Cancel();
            Require((await service.SearchAsync(new(), cts.Token)).Status == TicketReadStatus.Cancelled);
            repo.Search = _ => throw new IOException("sensitive-path"); var result = await service.SearchAsync(new());
            Require(result.Status == TicketReadStatus.TechnicalFailure && !result.Message.Contains("sensitive"));
        });
        await suite.Check("Stored photo uses ticket lookup, accepts another encoder and rechecks reference", async () =>
        {
            var repo = new FakeRepository(); var photos = new FakePhotos(); using var service = Service(repo, photos: photos);
            Require((await service.GetPhotoAsync(71)).Success && repo.PhotoCalls == 2 && photos.Calls == 1);
            repo.PhotoCalls = 0;
            repo.Photo = _ => Task.FromResult(new TicketReadResult<TicketPhotoReference>(TicketReadStatus.Success, new(71, repo.PhotoCalls == 1 ? "first" : "changed")));
            Require((await service.GetPhotoAsync(71)).Status == TicketReadStatus.NotFound);
            repo.Photo = _ => Task.FromResult(new TicketReadResult<TicketPhotoReference>(TicketReadStatus.NotFound));
            int calls = photos.Calls; Require((await service.GetPhotoAsync(71)).Status == TicketReadStatus.NotFound && photos.Calls == calls);
        });
        await suite.Check("Logout during image decoding suppresses returned bytes", async () =>
        {
            var done = new TaskCompletionSource<TicketPhotoResult>(); var repo = new FakeRepository(); var session = PersonnelTests.Session();
            using var service = Service(repo, session, new FakePhotos { Load = _ => done.Task });
            var pending = service.GetPhotoAsync(71); session.Clear(); done.SetResult(new(TicketPhotoAvailability.None, "None"));
            Require((await pending).Status == TicketReadStatus.SessionEnded && repo.PhotoCalls == 1);
        });
        await MediaChecks(suite);
    }
    private static async Task MediaChecks(Suite suite)
    {
        string root = Path.Combine(suite.Directory, "photos"); Directory.CreateDirectory(root);
        var store = PhotoTests.Store(root);
        foreach (string ext in new[] { ".jpg", ".png" })
            await suite.Check("Finalized " + ext + " reads without modifying final or pending marker", async () =>
            {
                string relative = Guid.NewGuid().ToString("N") + ext;
                string file = PhotoTests.FixtureImage(root, relative);
                Directory.CreateDirectory(Path.Combine(root, ".pending"));
                string marker = Path.Combine(root, ".pending", relative[..32] + ".json"); File.WriteAllText(marker, "Retain this marker");
                var before = Manifest(root);
                var result = await store.LoadStoredAsync(relative, default);
                Require(result.Availability == TicketPhotoAvailability.Available && result.Selection!.Width == 320);
                Require(before.SequenceEqual(Manifest(root)));
                using var unlocked = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.None);
            });
        await suite.Check("Null photo does not create a missing root", async () =>
        {
            string absent = Path.Combine(suite.Directory, "absent");
            Require((await PhotoTests.Store(absent).LoadStoredAsync(null, default)).Availability == TicketPhotoAvailability.None && !Directory.Exists(absent));
        });
        await suite.Check("Arbitrary, traversal, absolute, stream and missing paths are unavailable", async () =>
        {
            foreach (string path in new[] { "../escape.jpg", "C:\\escape.jpg", "\\\\host\\photo.jpg", "bad.jpg", Guid.NewGuid().ToString("N") + ".jpg:stream", Guid.NewGuid().ToString("N") + ".png" })
                Require((await store.LoadStoredAsync(path, default)).Availability == TicketPhotoAvailability.Unavailable);
        });
        await suite.Check("Corrupt, oversized, exclusively locked and staging-only media remain untouched", async () =>
        {
            string corrupt = Guid.NewGuid().ToString("N") + ".jpg", large = Guid.NewGuid().ToString("N") + ".png";
            File.WriteAllText(Path.Combine(root, corrupt), "not an image"); File.WriteAllBytes(Path.Combine(root, large), new byte[5 * 1024 * 1024 + 1]);
            string locked = Guid.NewGuid().ToString("N") + ".png"; PhotoTests.FixtureImage(root, locked);
            string staged = Guid.NewGuid().ToString("N") + ".png"; Directory.CreateDirectory(Path.Combine(root, ".staging"));
            File.WriteAllText(Path.Combine(root, ".staging", staged[..32] + ".tmp"), "retained");
            var before = Manifest(root);
            using (var file = new FileStream(Path.Combine(root, locked), FileMode.Open, FileAccess.Read, FileShare.None))
                foreach (string path in new[] { corrupt, large, locked, staged })
                    Require((await store.LoadStoredAsync(path, default)).Availability == TicketPhotoAvailability.Unavailable);
            Require(before.SequenceEqual(Manifest(root)));
        });
        await suite.Check("Finalized-photo reader rejects a junction root without touching the target", async () =>
        {
            string target = Path.Combine(suite.Directory, "junction-target"), link = Path.Combine(suite.Directory, "junction-link");
            string relative = Guid.NewGuid().ToString("N") + ".png"; PhotoTests.FixtureImage(target, relative);
            var info = new System.Diagnostics.ProcessStartInfo("cmd.exe") { UseShellExecute = false, CreateNoWindow = true, RedirectStandardOutput = true, RedirectStandardError = true };
            info.Arguments = "/c mklink /J \"" + link + "\" \"" + target + "\"";
            using var process = System.Diagnostics.Process.Start(info)!; await process.WaitForExitAsync(); Require(process.ExitCode == 0);
            var before = Manifest(target);
            Require((await PhotoTests.Store(link).LoadStoredAsync(relative, default)).Availability == TicketPhotoAvailability.Unavailable);
            Require(before.SequenceEqual(Manifest(target)));
        });
    }
    internal static string[] Manifest(string root) => Directory.GetFiles(root, "*", SearchOption.AllDirectories)
        .Where(p => !p.Contains(Path.DirectorySeparatorChar + "logs" + Path.DirectorySeparatorChar)).OrderBy(p => p)
        .Select(p => p + "|" + Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(p)))).ToArray();
    internal sealed class FakePhotos : ITicketPhotoReader
    {
        internal int Calls;
        internal Func<string?, Task<TicketPhotoResult>>? Load;
        public Task<TicketPhotoResult> LoadStoredAsync(string? relativePath, CancellationToken token)
        { Calls++; return Load?.Invoke(relativePath) ?? Task.FromResult(new TicketPhotoResult(TicketPhotoAvailability.None, "No photograph attached.")); }
    }
    internal sealed class FakeRepository : ITicketReadRepository
    {
        internal TicketSearch? LastSearch;
        internal int SearchCalls, PhotoCalls;
        internal Func<TicketSearch, Task<TicketReadResult<TicketPage>>>? Search;
        internal Func<int, Task<TicketReadResult<TicketDetails>>>? Detail;
        internal Func<int, Task<TicketReadResult<TicketPhotoReference>>>? Photo;
        public Task<TicketReadResult<TicketPage>> SearchAsync(AuthenticatedSession actor, TicketSearch search, CancellationToken token)
        {
            SearchCalls++; LastSearch = search;
            return Search?.Invoke(search) ?? Task.FromResult(new TicketReadResult<TicketPage>(TicketReadStatus.Success, new([Row], 1, 1)));
        }
        public Task<TicketReadResult<TicketDetails>> GetDetailsAsync(AuthenticatedSession actor, int ticketID, CancellationToken token)
            => Detail?.Invoke(ticketID) ?? Task.FromResult(new TicketReadResult<TicketDetails>(TicketReadStatus.Success, Details));
        public Task<TicketReadResult<TicketPhotoReference>> GetPhotoReferenceAsync(AuthenticatedSession actor, int ticketID, CancellationToken token)
        {
            PhotoCalls++; return Photo?.Invoke(ticketID) ?? Task.FromResult(new TicketReadResult<TicketPhotoReference>(TicketReadStatus.Success, new(ticketID, null)));
        }
    }
}

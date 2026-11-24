using ManilaTMO.WinForms.Data;
using ManilaTMO.WinForms.Infrastructure;
using ManilaTMO.WinForms.Models;
using ManilaTMO.WinForms.Services;
using static ManilaTMO.SmokeTests.AuthenticationTests;

namespace ManilaTMO.SmokeTests;

internal static class PersonnelTests
{
    internal static async Task<int> RunAsync(string[] args, string root)
    {
        bool offline = args.SequenceEqual(new[] { "--personnel" });
        bool sql = args.SequenceEqual(new[] { "--personnel-sql", "--allow-scratch-writes" });
        bool ui = args.SequenceEqual(new[] { "--personnel-ui" });
        if (!offline && !sql && !ui) { Console.WriteLine("FAIL: use --personnel, --personnel-ui, or --personnel-sql --allow-scratch-writes."); return 1; }
        string directory = Path.Combine(root, "tmp", "p2-c", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        var suite = new Suite(directory, "personnel");
        try
        {
            if (offline) await OfflineAsync(suite);
            else if (sql) await PersonnelSqlTests.RunAsync(suite, root);
            else await PersonnelUiTests.RunAsync(suite);
        }
        catch (Exception exception) { suite.Fail("Personnel test infrastructure", exception); }
        return suite.Finish();
    }

    internal static SessionContext Session(int person = 1, int account = 11)
    {
        var session = new SessionContext();
        Establish(session, person, account);
        return session;
    }
    internal static void Establish(SessionContext session, int person, int account)
    {
        Require(session.TryBeginAttempt(out long generation));
        Require(session.TryEstablish(generation, new(account, person, "TEST-" + person, "test." + person, "Test Person " + person), default));
        session.EndAttempt();
    }
    internal static readonly ProfileEdit Contact = new(null, "Test Street", 101, "0100", null, null, null);
    internal static PersonnelRecord Record(int id = 1) => new(id, "TEST-" + id, "Ana", null, "Demo", null, true,
        Contact, "R1", "C1", "Region One", null, "Test City", "Test Barangay");
    internal static PersonnelService Service(FakeRepository repository, SessionContext session, string directory)
        => new(repository, repository, session, new FileExceptionLogger(Path.Combine(directory, "logs")));

    private static async Task OfflineAsync(Suite suite)
    {
        await suite.Check("Unauthenticated access never reaches repository", async () =>
        {
            var repository = new FakeRepository();
            using var service = Service(repository, new(), suite.Directory);
            Require(!(await service.SearchAsync(PersonnelSearch.LastName, "")).Success);
            Require(!(await service.LoadOwnAsync()).Success);
            Require(!(await service.SaveOwnAsync(Contact)).Success && repository.Calls == 0);
        });
        await suite.Check("Search trims input, supports both criteria and blank show-all", async () =>
        {
            var repository = new FakeRepository(); using var service = Service(repository, Session(), suite.Directory);
            Require((await service.SearchAsync(PersonnelSearch.PersonnelNumber, " TEST-1 ")).Value!.Count == 1);
            Require(repository.SearchText == "TEST-1" && repository.SearchField == PersonnelSearch.PersonnelNumber);
            Require((await service.SearchAsync(PersonnelSearch.LastName, " Demo ")).Success && repository.SearchText == "Demo");
            Require((await service.SearchAsync(PersonnelSearch.LastName, " ")).Success && repository.SearchText == "");
        });
        await suite.Check("Invalid search lengths and field do not query", async () =>
        {
            var repository = new FakeRepository(); using var service = Service(repository, Session(), suite.Directory);
            Require(!(await service.SearchAsync(PersonnelSearch.PersonnelNumber, new('a', 21))).Success);
            Require(!(await service.SearchAsync(PersonnelSearch.LastName, new('a', 61))).Success);
            Require(!(await service.SearchAsync((PersonnelSearch)99, "")).Success && repository.Calls == 0);
        });
        await suite.Check("Profile identity and save target come from session", async () =>
        {
            var repository = new FakeRepository(); using var service = Service(repository, Session(), suite.Directory);
            Require((await service.LoadOwnAsync()).Value!.PersonnelID == 1);
            Require((await service.SaveOwnAsync(Contact with { Email = " me@example.test " })).Success);
            Require(repository.LastIdentity?.PersonnelID == 1 && repository.LastIdentity.UserAccountID == 11);
            Require(repository.Row.Contact.Email == "me@example.test");
            Require(typeof(ProfileEdit).GetProperties().All(p => p.Name is not ("PersonnelID" or "UserAccountID" or "PersonnelNumber")));
            Require(typeof(PersonnelService).GetMethod("SaveOwnAsync")!.GetParameters().All(p => p.ParameterType != typeof(int)));
        });
        await suite.Check("Save requires a loaded snapshot", async () =>
        {
            var repository = new FakeRepository(); using var service = Service(repository, Session(), suite.Directory);
            Require(!(await service.SaveOwnAsync(Contact)).Success && repository.Calls == 0);
        });
        await suite.Check("Validation rejects malformed fields and accepts normalized optional values", () =>
        {
            foreach (var invalid in new[] { Contact with { StreetSubdivision = " " }, Contact with { StreetSubdivision = new('a',151) },
                Contact with { HouseNumber = new('a',31) }, Contact with { ZipCode = "123" }, Contact with { ZipCode = "１２３４" },
                Contact with { GeographicLocationID = 0 }, Contact with { MobileNumber = "letters" }, Contact with { LandlineNumber = new('1',26) },
                Contact with { Email = "Name <name@example.test>" }, Contact with { Email = "bad email" }, Contact with { StreetSubdivision = "a\nb" } })
                Require(!PersonnelService.Validate(invalid).Success);
            var valid = PersonnelService.Validate(Contact with { HouseNumber = "  ", MobileNumber = "+63 (2) 123-4567", Email = " a@example.test " });
            Require(valid.Success && valid.Value!.HouseNumber is null && valid.Value.Email == "a@example.test" && valid.Value.ZipCode == "0100");
        });
        await suite.Check("Validation prevents SQL writes", async () =>
        {
            var repository = new FakeRepository(); using var service = Service(repository, Session(), suite.Directory);
            await service.LoadOwnAsync(); int before = repository.Calls;
            Require(!(await service.SaveOwnAsync(Contact with { Email = "invalid value" })).Success && repository.Calls == before);
        });
        await suite.Check("Concurrent edit conflicts require reload", async () =>
        {
            var repository = new FakeRepository(); using var service = Service(repository, Session(), suite.Directory);
            await service.LoadOwnAsync(); repository.Row = repository.Row with { Contact = Contact with { StreetSubdivision = "Changed" } };
            Require(!(await service.SaveOwnAsync(Contact)).Success);
            Require(!(await service.SaveOwnAsync(Contact)).Success);
            Require((await service.LoadOwnAsync()).Success && (await service.SaveOwnAsync(Contact)).Success);
        });
        await suite.Check("Old profile service cannot target a second login", async () =>
        {
            var repository = new FakeRepository(); var session = Session(); using var service = Service(repository, session, suite.Directory);
            await service.LoadOwnAsync(); session.Clear(); Establish(session, 2, 22); int calls = repository.Calls;
            Require(!(await service.SaveOwnAsync(Contact)).Success && repository.Calls == calls);
            Require(!(await service.LoadOwnAsync()).Success);
        });
        await suite.Check("Pending results are suppressed after logout", async () =>
        {
            var repository = new FakeRepository { PendingRead = new(TaskCreationOptions.RunContinuationsAsynchronously) };
            var session = Session(); using var service = Service(repository, session, suite.Directory);
            var pending = service.LoadOwnAsync(); session.Clear(); repository.PendingRead.SetResult(Record());
            Require(!(await pending).Success);
        });
        await suite.Check("Overlapping operations rejected and cancelled read recovers", async () =>
        {
            var repository = new FakeRepository { PendingRead = new(TaskCreationOptions.RunContinuationsAsynchronously) };
            using var service = Service(repository, Session(), suite.Directory);
            using var cancellation = new CancellationTokenSource();
            var pending = service.LoadOwnAsync(cancellation.Token);
            Require(!(await service.LoadOwnAsync()).Success && repository.Calls == 1);
            cancellation.Cancel(); repository.PendingRead.SetResult(Record());
            Require(!(await pending).Success);
            repository.PendingRead = null;
            Require((await service.LoadOwnAsync()).Success);
        });
        await suite.Check("Unavailable repository produces safe feedback and logs", async () =>
        {
            var repository = new FakeRepository { Throw = true }; using var service = Service(repository, Session(), suite.Directory);
            var result = await service.LoadOwnAsync();
            Require(!result.Success && !result.Message.Contains("PRIVATE"));
            Require(Directory.GetFiles(Path.Combine(suite.Directory,"logs")).All(p => !File.ReadAllText(p).Contains("PRIVATE")));
        });
        await suite.Check("Save failure requires reload and retains original stored values", async () =>
        {
            var repository = new FakeRepository(); using var service = Service(repository, Session(), suite.Directory);
            await service.LoadOwnAsync(); repository.Throw = true;
            var result = await service.SaveOwnAsync(Contact with { Email = "a@example.test" });
            Require(!result.Success && result.Message.Contains("Reload") && repository.Row.Contact == Contact);
            repository.Throw = false;
            Require(!(await service.SaveOwnAsync(Contact)).Success);
        });
        await suite.Check("Logout cancels pending save and never redirects its identity", async () =>
        {
            var repository = new FakeRepository { PendingSave = new(TaskCreationOptions.RunContinuationsAsynchronously) };
            var session = Session(); using var service = Service(repository, session, suite.Directory);
            await service.LoadOwnAsync(); var save = service.SaveOwnAsync(Contact);
            session.Clear(); Establish(session, 2, 22); repository.PendingSave.SetResult(true);
            Require(!(await save).Success && repository.LastIdentity?.PersonnelID == 1);
        });
        await suite.Check("Geography loads and disposed service denies operations", async () =>
        {
            var repository = new FakeRepository(); var service = Service(repository, Session(), suite.Directory);
            Require((await service.RegionsAsync()).Value!.Count == 2);
            Require((await service.CitiesAsync("R1")).Value!.Single().Code == "C1");
            Require((await service.BarangaysAsync("R1", "C1")).Value!.Single().Code == "101");
            service.Dispose(); service.Dispose(); int before = repository.Calls;
            Require(!(await service.RegionsAsync()).Success && repository.Calls == before);
        });
    }

    internal sealed class FakeRepository : IPersonnelRepository, IGeographyRepository
    {
        internal PersonnelRecord Row = Record();
        internal int Calls;
        internal bool Throw;
        internal string SearchText = "";
        internal PersonnelSearch SearchField;
        internal AuthenticatedSession? LastIdentity;
        internal TaskCompletionSource<PersonnelRecord?>? PendingRead;
        internal TaskCompletionSource<bool>? PendingSave;
        private void Call() { Calls++; if (Throw) throw new IOException("PRIVATE profile values"); }
        public Task<IReadOnlyList<PersonnelRecord>> SearchAsync(PersonnelSearch field, string text, CancellationToken token)
        {
            Call(); SearchText = text; SearchField = field;
            return Task.FromResult<IReadOnlyList<PersonnelRecord>>(text.Length == 0 || (field == PersonnelSearch.PersonnelNumber
                ? Row.PersonnelNumber.Equals(text, StringComparison.OrdinalIgnoreCase) : Row.LastName.Contains(text, StringComparison.OrdinalIgnoreCase)) ? [Row] : []);
        }
        public Task<PersonnelRecord?> ReadOwnAsync(AuthenticatedSession identity, CancellationToken token)
        { Call(); LastIdentity = identity; return PendingRead?.Task ?? Task.FromResult<PersonnelRecord?>(Row with { PersonnelID = identity.PersonnelID }); }
        public Task<bool> SaveOwnAsync(AuthenticatedSession identity, ProfileEdit original, ProfileEdit edit, CancellationToken token)
        {
            Call(); LastIdentity = identity;
            if (PendingSave is not null) return PendingSave.Task;
            if (Row.Contact != original) return Task.FromResult(false);
            Row = Row with { Contact = edit }; return Task.FromResult(true);
        }
        public Task<IReadOnlyList<GeographicOption>> RegionsAsync(CancellationToken token)
        { Call(); return Task.FromResult<IReadOnlyList<GeographicOption>>([new("R1", "Region One"), new("R2", "Region Two")]); }
        public Task<IReadOnlyList<GeographicOption>> CitiesAsync(string region, CancellationToken token)
        { Call(); return Task.FromResult<IReadOnlyList<GeographicOption>>([new(region == "R1" ? "C1" : "C2", "Test City")]); }
        public Task<IReadOnlyList<GeographicOption>> BarangaysAsync(string region, string city, CancellationToken token)
        { Call(); return Task.FromResult<IReadOnlyList<GeographicOption>>([new(city == "C1" ? "101" : "102", "Test Barangay")]); }
        public Task<IReadOnlyList<GeographicOption>> ProvincesAsync(string region, CancellationToken token)
            => Task.FromResult<IReadOnlyList<GeographicOption>>([new("", "No province")]);
        public Task<IReadOnlyList<GeographicOption>> CitiesAsync(string region, string? province, CancellationToken token)
            => CitiesAsync(region, token);
        public Task<bool> MatchesAsync(int location, string region, string? province, string city, CancellationToken token)
            => Task.FromResult(location > 0);
    }
}

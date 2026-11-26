using ManilaTMO.WinForms.Data;
using ManilaTMO.WinForms.Infrastructure;
using ManilaTMO.WinForms.Models;
using ManilaTMO.WinForms.Services;
using static ManilaTMO.SmokeTests.AuthenticationTests;

namespace ManilaTMO.SmokeTests;

internal static class DriverTests
{
    internal static readonly DateOnly Today = new(2026, 11, 23);
    internal static DriverEdit Edit => new() { LicenseNumber = "A12-34-567890", LicenseTypeID = 1,
        FirstName = "Ana", LastName = "Dela Peña", DateOfBirth = new(2000, 11, 24), Gender = "Female", CivilStatus = "Single",
        RegionCode = "1300000000", CityCode = "1380600000", Contact = new(null, "Test street", 101, "1000", null, null, null) };
    internal static DriverRecord Record(DriverEdit? edit = null, bool active = true) => new(1, edit ?? Edit, active,
        new(2026, 1, 1), null, "Professional", "NCR", null, "Manila", "Test barangay", DriverService.CalculateAge((edit ?? Edit).DateOfBirth!.Value, Today));
    internal static DriverService Service(FakeRepository repo, SessionContext? session = null, string? path = null)
        => new(repo, repo, session ?? PersonnelTests.Session(), new FileExceptionLogger(path ?? Path.GetTempPath()), () => Today);

    internal static async Task<int> RunAsync(string[] args, string root)
    {
        bool offline = args.SequenceEqual(new[] { "--drivers" });
        bool sql = args.SequenceEqual(new[] { "--drivers-sql", "--allow-scratch-writes" });
        bool ui = args.SequenceEqual(new[] { "--drivers-ui" });
        bool uiSql = args.SequenceEqual(new[] { "--drivers-ui-sql" });
        if (!offline && !sql && !ui && !uiSql) { Console.WriteLine("FAIL: use --drivers, --drivers-ui, --drivers-ui-sql (read only), or --drivers-sql --allow-scratch-writes."); return 1; }
        string directory = Path.Combine(root, "tmp", "p3-a", Guid.NewGuid().ToString("N")); Directory.CreateDirectory(directory);
        var suite = new Suite(directory, "driver");
        try { if (offline) await OfflineAsync(suite); else if (sql) await DriverSqlTests.RunAsync(suite, root); else await DriverUiTests.RunAsync(suite, uiSql); }
        catch (Exception e) { suite.Fail("Driver infrastructure", e); }
        return suite.Finish();
    }
    private static async Task OfflineAsync(Suite suite)
    {
        await suite.Check("Regular credentials normalize and all four type rules are distinct", () =>
        {
            Require(DriverService.Validate(Edit with { LicenseNumber = " a12-34-567890 ", FirstName = " Ana ", MiddleName = " " }, Today).Value is { LicenseNumber: "A12-34-567890", FirstName: "Ana", MiddleName: null });
            foreach (byte type in new byte[] { 1, 2 })
            { Require(DriverService.Validate(Edit with { LicenseTypeID = type }, Today).Success); Require(!DriverService.Validate(Edit with { LicenseTypeID = type, LicenseNumber = "PERMIT 123" }, Today).Success); }
            foreach (byte type in new byte[] { 3, 4 })
            { Require(DriverService.Validate(Edit with { LicenseTypeID = type, LicenseNumber = " permit-123 " }, Today).Success);
                foreach (var license in new[] { "---", "", "X/123", "É123", new string('a', 26), "X\n123" }) Require(!DriverService.Validate(Edit with { LicenseTypeID = type, LicenseNumber = license }, Today).Success); }
        });
        await suite.Check("Required, length, DOB, contact and address validation", () =>
        {
            foreach (var e in new[] { Edit with { FirstName = " " }, Edit with { LastName = "" }, Edit with { FirstName = new('a',61) },
                Edit with { MiddleName = new('a',61) }, Edit with { Suffix = new('a',16) }, Edit with { Gender = "" }, Edit with { CivilStatus = new('a',31) },
                Edit with { LicenseTypeID = 9 }, Edit with { DateOfBirth = null }, Edit with { DateOfBirth = Today.AddDays(1) },
                Edit with { RegionCode = "wrong" }, Edit with { ProvinceCode = "wrong" }, Edit with { Contact = Edit.Contact with { GeographicLocationID = 0 } },
                Edit with { Contact = Edit.Contact with { ZipCode = "１２３４" } }, Edit with { Contact = Edit.Contact with { StreetSubdivision = "" } },
                Edit with { Contact = Edit.Contact with { MobileNumber = "abc" } }, Edit with { Contact = Edit.Contact with { Email = "Name <x@example.test>" } } })
                Require(!DriverService.Validate(e, Today).Success);
            Require(DriverService.Validate(Edit with { Contact = Edit.Contact with { MobileNumber = "+63 (2) 123-4567", Email = "a@example.test" } }, Today).Success);
        });
        await suite.Check("Birthday and leap-day ages use month/day boundaries", () =>
        {
            Require(DriverService.CalculateAge(new(2000,11,24), Today) == 25);
            Require(DriverService.CalculateAge(new(2000,11,23), Today) == 26);
            Require(DriverService.CalculateAge(new(2000,11,22), Today) == 26);
            Require(DriverService.CalculateAge(new(2000,2,29), new(2025,2,28)) == 24);
            Require(DriverService.CalculateAge(new(2000,2,29), new(2025,3,1)) == 25);
            Require(DriverService.CalculateAge(new(2000,2,29), new(2024,2,29)) == 24);
            Require(DriverService.CalculateAge(Today, Today) == 0);
        });
        await suite.Check("Contact errors identify their corresponding editor fields", () =>
        {
            var result=DriverService.Validate(Edit with {Contact=Edit.Contact with {ZipCode="bad",Email="bad",MobileNumber="letters"}},Today);
            Require(!result.Success && result.Errors!.ContainsKey("ZipCode") && result.Errors.ContainsKey("Email") && result.Errors.ContainsKey("MobileNumber"));
        });
        await suite.Check("Create normalizes optional fields and saves once", async () =>
        {
            var repo = new FakeRepository(); using var service = Service(repo);
            var result = await service.CreateAsync(Edit with { LicenseNumber = " a12-34-567890 ", MiddleName = " " });
            Require(result.Success && repo.Writes == 1 && repo.Row.Details.MiddleName is null);
        });
        await suite.Check("Invalid input never reaches the repository", async () =>
        {
            var repo = new FakeRepository(); using var service = Service(repo);
            Require(!(await service.CreateAsync(Edit with { FirstName = "" })).Success && repo.Calls == 0);
            Require(!(await service.SearchAsync(new(Age: -1))).Success && repo.Calls == 0);
        });
        await suite.Check("Geographic mismatch and inactive type prevent writes", async () =>
        {
            var repo = new FakeRepository { GeographyValid = false }; using var service = Service(repo);
            Require(!(await service.CreateAsync(Edit)).Success && repo.Writes == 0);
            repo.GeographyValid = true; repo.TypeActive = false;
            Require(!(await service.CreateAsync(Edit)).Success && repo.Writes == 0);
        });
        await suite.Check("Loaded snapshot required; license including case is immutable", async () =>
        {
            var repo = new FakeRepository(); using var service = Service(repo);
            Require(!(await service.UpdateAsync(Edit)).Success);
            await service.LoadAsync(1);
            Require(!(await service.UpdateAsync(Edit with { LicenseNumber = Edit.LicenseNumber.ToLowerInvariant() })).Success && repo.Writes == 0);
            Require((await service.UpdateAsync(Edit with { FirstName = "Updated" })).Success && repo.Row.Details.FirstName == "Updated");
        });
        await suite.Check("Concurrent edit conflict requires reload without overwriting", async () =>
        {
            var repo = new FakeRepository(); using var service = Service(repo); await service.LoadAsync(1);
            repo.Row = repo.Row with { Details = Edit with { LastName = "Changed" } };
            Require((await service.UpdateAsync(Edit)).RequiresReload && repo.Row.Details.LastName == "Changed");
            Require(!(await service.UpdateAsync(Edit)).Success);
        });
        await suite.Check("Deactivation preserves record and excludes active-only lookup", async () =>
        {
            var repo = new FakeRepository(); using var service = Service(repo);
            Require((await service.DeactivateAsync(repo.Row)).Success && !repo.Row.IsActive);
            Require((await service.ActiveDriversAsync(Edit.LicenseNumber)).Value!.Count == 0);
            Require((await service.SearchAsync(new(Status: DriverStatusFilter.All))).Value!.Count == 1);
            await service.LoadAsync(1); Require(!(await service.UpdateAsync(Edit)).Success);
        });
        await suite.Check("Combined searches normalize identifiers and carry one as-of date", async () =>
        {
            var repo = new FakeRepository(); using var service = Service(repo);
            Require((await service.SearchAsync(new(" a12-34-567890 ", "Peña", 25))).Value!.Count == 1);
            Require(repo.LastAsOf == Today && repo.LastSearch!.LicenseNumber == Edit.LicenseNumber);
        });
        await suite.Check("Unauthenticated and old services cannot query or save", async () =>
        {
            var repo = new FakeRepository(); var session = new SessionContext(); using var service = Service(repo,session);
            Require(!(await service.CreateAsync(Edit)).Success && !(await service.SearchAsync(new())).Success && repo.Calls == 0);
            PersonnelTests.Establish(session, 1, 11); Require(!(await service.LicenseTypesAsync()).Success && repo.Calls == 0);
        });
        await suite.Check("Pending read and overlapping operation suppressed at logout", async () =>
        {
            var repo = new FakeRepository { PendingRead = new(TaskCreationOptions.RunContinuationsAsynchronously) };
            var session = PersonnelTests.Session(); using var service = Service(repo,session);
            var pending = service.LoadAsync(1); Require(!(await service.LoadAsync(1)).Success);
            session.Clear(); PersonnelTests.Establish(session, 2, 22); repo.PendingRead.SetResult(repo.Row);
            Require(!(await pending).Success && !(await service.CreateAsync(Edit)).Success);
        });
        await suite.Check("SQL-like operational failure is safe and diagnostics omit values", async () =>
        {
            var repo = new FakeRepository { Throw = true }; using var service = Service(repo,path: Path.Combine(suite.Directory,"logs"));
            var result = await service.SearchAsync(new()); Require(!result.Success && !result.Message.Contains("PRIVATE"));
            Require(Directory.GetFiles(Path.Combine(suite.Directory,"logs")).All(p => !File.ReadAllText(p).Contains("PRIVATE")));
        });
        await suite.Check("Cancelled write and stale save completion cannot report success", async () =>
        {
            var repo = new FakeRepository { PendingCreate = new(TaskCreationOptions.RunContinuationsAsynchronously) };
            var session = PersonnelTests.Session(); using var service = Service(repo,session);
            var pending = service.CreateAsync(Edit); session.Clear(); repo.PendingCreate.SetResult(1);
            var result = await pending; Require(!result.Success && result.RequiresReload);
        });
        await suite.Check("Disposed services reject operations and cancel safely", async () =>
        {
            var repo = new FakeRepository(); var service = Service(repo); service.Dispose(); service.Dispose();
            Require(!(await service.SearchAsync(new())).Success && repo.Calls == 0);
        });
    }
    internal sealed class FakeRepository : IDriverRepository, IGeographyRepository
    {
        internal DriverRecord Row = Record();
        internal bool GeographyValid = true, TypeActive = true, Throw;
        internal int Calls, Writes;
        internal DriverSearch? LastSearch;
        internal DateOnly LastAsOf;
        internal TaskCompletionSource<DriverRecord?>? PendingRead;
        internal TaskCompletionSource<int?>? PendingCreate;
        private void Call() { Calls++; if (Throw) throw new IOException("PRIVATE driver data"); }
        public Task<IReadOnlyList<DriverRecord>> SearchAsync(DriverSearch s, DateOnly date, CancellationToken token)
        { Call(); LastSearch = s; LastAsOf = date; bool match = (s.Status == DriverStatusFilter.All || Row.IsActive == (s.Status == DriverStatusFilter.Active))
            && (s.LicenseNumber == "" || s.LicenseNumber == Row.LicenseNumber) && Row.Details.LastName.Contains(s.LastName,StringComparison.OrdinalIgnoreCase)
            && (s.Age is null || s.Age == Row.CurrentAge); return Task.FromResult<IReadOnlyList<DriverRecord>>(match ? [Row] : []); }
        public Task<DriverRecord?> ReadAsync(int id, DateOnly date, CancellationToken token) { Call(); return PendingRead?.Task ?? Task.FromResult<DriverRecord?>(Row); }
        public Task<IReadOnlyList<LicenseTypeOption>> LicenseTypesAsync(CancellationToken token)
        { Call(); return Task.FromResult<IReadOnlyList<LicenseTypeOption>>([new(1,"Professional",TypeActive),new(2,"Non-Professional",true),new(3,"Student Permit",true),new(4,"Conductor's License",true)]); }
        public Task<int?> CreateAsync(AuthenticatedSession actor, DriverEdit edit, CancellationToken token)
        { Call(); Writes++; if (PendingCreate is not null) return PendingCreate.Task; Row = Record(edit); return Task.FromResult<int?>(1); }
        public Task<bool> UpdateAsync(AuthenticatedSession actor, DriverRecord original, DriverEdit edit, CancellationToken token)
        { Call(); if (original != Row) return Task.FromResult(false); Writes++; Row = Record(edit); return Task.FromResult(true); }
        public Task<bool> DeactivateAsync(AuthenticatedSession actor, DriverRecord original, CancellationToken token)
        { Call(); if (original != Row || !Row.IsActive) return Task.FromResult(false); Writes++; Row = Row with { IsActive = false }; return Task.FromResult(true); }
        public Task<IReadOnlyList<GeographicOption>> RegionsAsync(CancellationToken token)
        { Call(); return Task.FromResult<IReadOnlyList<GeographicOption>>([new("1300000000","NCR"),new("0400000000","Region IV-A")]); }
        public Task<IReadOnlyList<GeographicOption>> ProvincesAsync(string region, CancellationToken token)
        { Call(); return Task.FromResult<IReadOnlyList<GeographicOption>>(region == "1300000000" ? [new("","No province")] : [new("0410000000","Batangas"),new("","No province")]); }
        public Task<IReadOnlyList<GeographicOption>> CitiesAsync(string region, CancellationToken token) => CitiesAsync(region,null,token);
        public Task<IReadOnlyList<GeographicOption>> CitiesAsync(string region, string? province, CancellationToken token)
        { Call(); return Task.FromResult<IReadOnlyList<GeographicOption>>([new(region == "1300000000" ? "1380600000" : "0410010000","Test city")]); }
        public Task<IReadOnlyList<GeographicOption>> BarangaysAsync(string region, string city, CancellationToken token)
        { Call(); return Task.FromResult<IReadOnlyList<GeographicOption>>([new("101","Test barangay")]); }
        public Task<bool> MatchesAsync(int location, string region, string? province, string city, CancellationToken token)
        { Call(); return Task.FromResult(GeographyValid && location == 101); }
    }
}

using ManilaTMO.WinForms.Data;
using ManilaTMO.WinForms.Infrastructure;
using ManilaTMO.WinForms.Models;
using ManilaTMO.WinForms.Services;
using static ManilaTMO.SmokeTests.AuthenticationTests;

namespace ManilaTMO.SmokeTests;

internal static class VehicleTests
{
    internal static VehicleEdit Edit => new("ABC 1234", "Sedan", "Blue", "Toyota", DriverTests.Edit.LicenseNumber);
    internal static VehicleRecord Record(bool active = true, bool tickets = false) => new(1, Edit, active, new(2026, 1, 1), null, "Ana Dela Peña", true, tickets);
    internal static VehicleService Service(FakeRepository repo, SessionContext? session = null, string? path = null)
        => new(repo, session ?? PersonnelTests.Session(), new FileExceptionLogger(path ?? Path.GetTempPath()));
    internal static async Task<int> RunAsync(string[] args, string root)
    {
        bool offline = args.SequenceEqual(new[] { "--vehicles" });
        bool sql = args.SequenceEqual(new[] { "--vehicles-sql", "--allow-scratch-writes" });
        bool ui = args.SequenceEqual(new[] { "--vehicles-ui" });
        bool uiSql = args.SequenceEqual(new[] { "--vehicles-ui-sql" });
        if (!offline && !sql && !ui && !uiSql) { Console.WriteLine("FAIL: use --vehicles, --vehicles-ui, --vehicles-ui-sql, or --vehicles-sql --allow-scratch-writes."); return 1; }
        string directory = Path.Combine(root, "tmp", "p3-b", Guid.NewGuid().ToString("N")); Directory.CreateDirectory(directory);
        var suite = new Suite(directory, "vehicle");
        try { if (offline) await OfflineAsync(suite); else if (sql) await VehicleSqlTests.RunAsync(suite, root); else await VehicleUiTests.RunAsync(suite, uiSql); }
        catch (Exception e) { suite.Fail("Vehicle infrastructure", e); }
        return suite.Finish();
    }
    private static async Task OfflineAsync(Suite suite)
    {
        await suite.Check("Plate normalization preserves spaces and punctuation without a universal mask", () =>
        {
            foreach (var plate in new[] { " abc  123 ", "mc-12/345", "SPECIAL.7", "A'1%_", new string('a', 20) })
                Require(VehicleService.Validate(Edit with { PlateNumber = plate }).Value?.PlateNumber == plate.Trim().ToUpperInvariant());
            foreach (var plate in new[] { "", "   ", "--/", "É123", "ABC\n", "A\t123", new string('a', 21), "A\u007f" })
                Require(!VehicleService.Validate(Edit with { PlateNumber = plate }).Success);
        });
        await suite.Check("Required text, limits and control characters produce field errors", () =>
        {
            foreach (var edit in new[] { Edit with { VehicleType = "" }, Edit with { VehicleColor = " " }, Edit with { VehicleMake = "" },
                Edit with { VehicleType = new('a', 51) }, Edit with { VehicleColor = new('a', 51) }, Edit with { VehicleMake = new('a', 81) },
                Edit with { OwnerLicenseNumber = new('a', 26) }, Edit with { OwnerLicenseNumber = "" }, Edit with { VehicleMake = "A\nB" } })
                Require(VehicleService.Validate(edit).Errors?.Count > 0);
            Require(VehicleService.Validate(Edit with { VehicleMake = " 日本製 ", OwnerLicenseNumber = " permit-123 " }).Value is { VehicleMake: "日本製", OwnerLicenseNumber: "PERMIT-123" });
        });
        await suite.Check("Invalid input never reaches repository", async () =>
        {
            var repo = new FakeRepository(); using var service = Service(repo);
            Require(!(await service.CreateAsync(Edit with { PlateNumber = "%%%" })).Success);
            Require(!(await service.SearchAsync(new("É123"))).Success);
            Require(!(await service.SearchAsync(new(Status: (VehicleStatusFilter)99))).Success && repo.Calls == 0);
        });
        await suite.Check("Create trims descriptions and normalizes identifiers once", async () =>
        {
            var repo = new FakeRepository(); using var service = Service(repo);
            Require((await service.CreateAsync(Edit with { PlateNumber = " abc 1234 ", VehicleColor = " Blue " })).Success);
            Require(repo.Writes == 1 && repo.Row.Details == Edit);
        });
        await suite.Check("Owner and ticket-referenced plate cannot change; descriptions can", async () =>
        {
            var repo = new FakeRepository { Row = Record(tickets: true) }; using var service = Service(repo);
            Require(!(await service.UpdateAsync(Edit)).Success); await service.LoadAsync(1);
            Require(!(await service.UpdateAsync(Edit with { OwnerLicenseNumber = Edit.OwnerLicenseNumber.ToLowerInvariant() })).Success);
            Require(!(await service.UpdateAsync(Edit with { PlateNumber = "NEW-1" })).Success && repo.Writes == 0);
            Require((await service.UpdateAsync(Edit with { VehicleColor = "Red" })).Success);
        });
        await suite.Check("Unreferenced active plate can be corrected", async () =>
        {
            var repo = new FakeRepository(); using var service = Service(repo); await service.LoadAsync(1);
            Require((await service.UpdateAsync(Edit with { PlateNumber = " new.1 " })).Success && repo.Row.PlateNumber == "NEW.1");
        });
        await suite.Check("Descriptive edits preserve legacy casing of a protected plate", async () =>
        {
            var repo = new FakeRepository { Row = Record(tickets: true) with { Details = Edit with { PlateNumber = "abc 1234" } } };
            using var service = Service(repo); await service.LoadAsync(1);
            Require((await service.UpdateAsync(repo.Row.Details with { VehicleColor = "Red" })).Success);
            Require(repo.Row.PlateNumber == "abc 1234");
        });
        await suite.Check("Inactive owner permits existing vehicle edits and deactivation; inactive vehicle is read only", async () =>
        {
            var repo = new FakeRepository { Row = Record() with { OwnerIsActive = false } }; using var service = Service(repo);
            await service.LoadAsync(1); Require((await service.UpdateAsync(Edit with { VehicleMake = "Honda" })).Success);
            Require((await service.DeactivateAsync(repo.Row)).Success && !repo.Row.IsActive);
            await service.LoadAsync(1); Require(!(await service.UpdateAsync(repo.Row.Details)).Success);
        });
        await suite.Check("Exact plate and owner searches combine with independent status filter", async () =>
        {
            var repo = new FakeRepository(); using var service = Service(repo);
            Require((await service.SearchAsync(new(" abc 1234 ", " a12-34-567890 "))).Value!.Count == 1);
            Require((await service.SearchAsync(new("ABC"))).Value!.Count == 0);
            Require((await service.SearchAsync(new(Edit.PlateNumber, "OTHER"))).Value!.Count == 0);
            await service.DeactivateAsync(repo.Row); Require((await service.SearchAsync(new())).Value!.Count == 0);
            Require((await service.SearchAsync(new(Status: VehicleStatusFilter.Inactive))).Value!.Count == 1);
            Require((await service.SearchAsync(new(Status: VehicleStatusFilter.All))).Value!.Count == 1);
        });
        await suite.Check("Stale snapshot and rejected registration require reload", async () =>
        {
            var repo = new FakeRepository(); using var service = Service(repo); await service.LoadAsync(1);
            repo.Row = repo.Row with { Details = Edit with { VehicleColor = "RED" } };
            Require((await service.UpdateAsync(Edit)).RequiresReload && repo.Writes == 0);
            Require((await service.UpdateAsync(Edit)).RequiresReload);
            repo.RejectCreate = true; Require((await service.CreateAsync(Edit)).RequiresReload);
        });
        await suite.Check("Unauthenticated and replaced sessions cannot query or save", async () =>
        {
            var repo = new FakeRepository(); var session = new SessionContext(); using var service = Service(repo, session);
            Require(!(await service.SearchAsync(new())).Success); PersonnelTests.Establish(session, 1, 11);
            Require(!(await service.CreateAsync(Edit)).Success && repo.Calls == 0);
        });
        await suite.Check("Overlapping reads and late completion after logout are suppressed", async () =>
        {
            var repo = new FakeRepository { PendingRead = new(TaskCreationOptions.RunContinuationsAsynchronously) };
            var session = PersonnelTests.Session(); using var service = Service(repo, session);
            var pending = service.LoadAsync(1); Require(!(await service.SearchAsync(new())).Success);
            session.Clear(); PersonnelTests.Establish(session, 2, 22); repo.PendingRead.SetResult(repo.Row);
            Require(!(await pending).Success && !(await service.CreateAsync(Edit)).Success);
        });
        await suite.Check("Cancelled write cannot report success and requires reload", async () =>
        {
            var repo = new FakeRepository { PendingCreate = new(TaskCreationOptions.RunContinuationsAsynchronously) };
            using var service = Service(repo); using var cancel = new CancellationTokenSource(); var pending = service.CreateAsync(Edit, cancel.Token);
            cancel.Cancel(); repo.PendingCreate.SetResult(1); var result = await pending;
            Require(!result.Success && result.RequiresReload);
        });
        await suite.Check("Operational failure and logs omit entered values", async () =>
        {
            string path = Path.Combine(suite.Directory, "logs"); var repo = new FakeRepository { Throw = true }; using var service = Service(repo, path: path);
            var result = await service.CreateAsync(Edit); Require(!result.Success && result.RequiresReload && !result.Message.Contains("PRIVATE"));
            Require(Directory.GetFiles(path).All(p => !File.ReadAllText(p).Contains("PRIVATE")));
        });
        await suite.Check("Disposed service rejects operations and repeated disposal is safe", async () =>
        {
            var repo = new FakeRepository(); var service = Service(repo); service.Dispose(); service.Dispose();
            Require(!(await service.SearchAsync(new())).Success && repo.Calls == 0);
        });
    }
    internal sealed class FakeRepository : IVehicleRepository
    {
        internal VehicleRecord Row = Record();
        internal bool Throw, RejectCreate, Empty;
        internal int Calls, Writes;
        internal VehicleSearch? LastSearch;
        internal TaskCompletionSource<VehicleRecord?>? PendingRead;
        internal TaskCompletionSource<int?>? PendingCreate;
        private void Call() { Calls++; if (Throw) throw new IOException("PRIVATE vehicle data"); }
        public Task<IReadOnlyList<VehicleRecord>> SearchAsync(VehicleSearch s, CancellationToken token)
        {
            Call(); LastSearch = s;
            bool match = !Empty && (s.Status == VehicleStatusFilter.All || Row.IsActive == (s.Status == VehicleStatusFilter.Active))
                && (s.PlateNumber == "" || s.PlateNumber == Row.PlateNumber) && (s.OwnerLicenseNumber == "" || s.OwnerLicenseNumber == Row.OwnerLicenseNumber);
            return Task.FromResult<IReadOnlyList<VehicleRecord>>(match ? [Row] : []);
        }
        public Task<VehicleRecord?> ReadAsync(int id, CancellationToken token)
        { Call(); return PendingRead?.Task ?? Task.FromResult<VehicleRecord?>(Empty ? null : Row); }
        public Task<int?> CreateAsync(AuthenticatedSession actor, VehicleEdit edit, CancellationToken token)
        {
            Call(); if (RejectCreate) return Task.FromResult<int?>(null); Writes++;
            Row = Record() with { Details = edit }; Empty = false; return PendingCreate?.Task ?? Task.FromResult<int?>(1);
        }
        public Task<bool> UpdateAsync(AuthenticatedSession actor, VehicleRecord original, VehicleEdit edit, CancellationToken token)
        {
            Call(); if (original != Row || !Row.IsActive) return Task.FromResult(false);
            Writes++; Row = Row with { Details = edit }; return Task.FromResult(true);
        }
        public Task<bool> DeactivateAsync(AuthenticatedSession actor, VehicleRecord original, CancellationToken token)
        { Call(); if (original != Row || !Row.IsActive) return Task.FromResult(false); Writes++; Row = Row with { IsActive = false }; return Task.FromResult(true); }
    }
}

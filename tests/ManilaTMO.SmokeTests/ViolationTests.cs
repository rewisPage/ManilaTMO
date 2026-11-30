using ManilaTMO.WinForms.Data;
using ManilaTMO.WinForms.Infrastructure;
using ManilaTMO.WinForms.Models;
using ManilaTMO.WinForms.Services;
using static ManilaTMO.SmokeTests.AuthenticationTests;

namespace ManilaTMO.SmokeTests;

internal static class ViolationTests
{
    internal static ViolationEdit Edit => new("TEST-1", "Fictional test", "Fictional description\nSecond line", ViolationService.Categories[0], 100.25m);
    internal static ViolationRecord Row => new(1, Edit, true, new(2026, 1, 1), null, false);
    internal static ViolationService Service(FakeRepository repo, SessionContext? session = null) => new(repo, session ?? PersonnelTests.Session(), new FileExceptionLogger(Path.GetTempPath()));
    internal static async Task<int> RunAsync(string[] args, string root)
    {
        bool offline = args.SequenceEqual(new[] { "--violations" }), ui = args.SequenceEqual(new[] { "--violations-ui" });
        bool sql = args.SequenceEqual(new[] { "--violations-sql", "--allow-scratch-writes" });
        if (!offline && !ui && !sql) { Console.WriteLine("FAIL: use --violations, --violations-ui, or --violations-sql --allow-scratch-writes."); return 1; }
        string directory = Path.Combine(root, "tmp", "p3-c", Guid.NewGuid().ToString("N")); Directory.CreateDirectory(directory);
        var suite = new Suite(directory, "violation");
        try { if (offline) await OfflineAsync(suite); else if (ui) await ViolationUiTests.RunAsync(suite); else await ViolationSqlTests.RunAsync(suite, root); }
        catch (Exception e) { suite.Fail("Violation infrastructure", e); }
        return suite.Finish();
    }
    private static async Task OfflineAsync(Suite suite)
    {
        await suite.Check("Code normalization preserves punctuation and rejects invalid identifiers", () =>
        {
            Require(ViolationService.Validate(Edit with { ViolationCode = " ab-%_1 " }).Value!.ViolationCode == "AB-%_1");
            foreach (string code in new[] { "", "---", "É123", "A\t1", new string('A', 21) }) Require(!ViolationService.Validate(Edit with { ViolationCode = code }).Success);
        });
        await suite.Check("Required fields and Unicode lengths, multiline descriptions", () =>
        {
            foreach (var edit in new[] { Edit with { ViolationName = " " }, Edit with { ViolationName = new('a', 151) }, Edit with { ViolationDescription = "" }, Edit with { ViolationDescription = new('a', 501) }, Edit with { ViolationDescription = "A\tB" }, Edit with { Category = "" } }) Require(!ViolationService.Validate(edit).Success);
            Require(ViolationService.Validate(Edit with { ViolationName = " 日本語 ", ViolationDescription = "第一行\r\n第二行" }).Success);
        });
        await suite.Check("Fine bounds and precision reject rounding and currency ambiguity", () =>
        {
            foreach (decimal amount in new[] { 0m, 0.01m, ViolationService.MaximumFine }) Require(ViolationService.Validate(Edit with { FineAmount = amount }).Success);
            foreach (decimal amount in new[] { -1m, 0.001m, 10000000000m }) Require(!ViolationService.Validate(Edit with { FineAmount = amount }).Success);
            foreach (string value in new[] { "-1", "1,000", "1.001", "PHP 1", "1e2", "", "10000000000" }) Require(!ViolationService.TryParseFine(value, out _));
            Require(ViolationService.TryParseFine("9999999999.99", out decimal fine) && fine == ViolationService.MaximumFine);
        });
        await suite.Check("Legacy category retained only for the loaded record", () =>
        {
            var legacy = Row with { Details = Edit with { Category = "Fictional sample" } };
            Require(ViolationService.Validate(legacy.Details, legacy).Success && !ViolationService.Validate(legacy.Details).Success);
            Require(ViolationService.Validate(legacy.Details with { Category = ViolationService.Categories[2] }, legacy).Success);
            Require(!ViolationService.Validate(Edit with { Category = "Unapproved" }, legacy).Success);
        });
        await suite.Check("Referenced codes preserve exact legacy casing", () =>
        {
            var row = Row with { Details = Edit with { ViolationCode = "legacy-1" }, HasCharges = true };
            Require(ViolationService.Validate(row.Details, row).Value!.ViolationCode == "legacy-1");
            Require(!ViolationService.Validate(row.Details with { ViolationCode = "LEGACY-1" }, row).Success);
        });
        await suite.Check("Validation blocks repository calls; new record normalized once", async () =>
        {
            var repo = new FakeRepository(); using var service = Service(repo);
            Require(!(await service.CreateAsync(Edit with { FineAmount = -1 })).Success && repo.Calls == 0);
            Require((await service.CreateAsync(Edit with { ViolationCode = " new-1 " })).Success && repo.Rows.Last().ViolationCode == "NEW-1");
        });
        await suite.Check("Loaded snapshots required and stale updates demand reload", async () =>
        {
            var repo = new FakeRepository(); using var service = Service(repo);
            Require((await service.UpdateAsync(Edit)).RequiresReload); await service.LoadAsync(1);
            repo.Rows[0] = Row with { Details = Edit with { FineAmount = 200 } };
            Require((await service.UpdateAsync(Edit)).RequiresReload && repo.Writes == 0);
        });
        await suite.Check("Descriptive updates and deactivation retain inactive view", async () =>
        {
            var repo = new FakeRepository(); using var service = Service(repo); await service.LoadAsync(1);
            Require((await service.UpdateAsync(Edit with { FineAmount = 0 })).Success);
            var row = (await service.LoadAsync(1)).Value!; Require((await service.DeactivateAsync(row)).Success);
            Require(!(await service.UpdateAsync(Edit)).Success && (await service.ActiveViolationsAsync("")).Value!.Total == 0);
            Require((await service.SearchAsync(new(Status: ViolationStatusFilter.All))).Value!.Total == 1);
        });
        await suite.Check("Thousand-row paging is bounded, complete and clamps last page", async () =>
        {
            var repo = LargeRepository(); using var service = Service(repo); var ids = new HashSet<int>();
            for (int page = 1; page <= 20; page++)
            { var result = (await service.SearchAsync(new(Page: page))).Value!; Require(result.Rows.Count == 50 && result.Total == 1000); foreach (var row in result.Rows) Require(ids.Add(row.ViolationID)); }
            Require(ids.Count == 1000); Require((await service.SearchAsync(new(Page: 99))).Value!.Page == 20);
            Require((await service.SearchAsync(new("absent", Page: 20))).Value!.Page == 1);
        });
        await suite.Check("Search validation, category/status combinations and literal punctuation", async () =>
        {
            var repo = new FakeRepository(); using var service = Service(repo);
            Require(!(await service.SearchAsync(new(Page: 0))).Success && !(await service.SearchAsync(new(Status: (ViolationStatusFilter)9))).Success && repo.Calls == 0);
            Require((await service.SearchAsync(new("TEST", Edit.Category))).Value!.Total == 1);
            Require((await service.SearchAsync(new("%", Edit.Category))).Value!.Total == 0);
            Require(SqlViolationRepository.LikePattern("%_[~") == "%~%~_~[~~%");
        });
        await suite.Check("Unauthenticated or replaced sessions cannot operate", async () =>
        {
            var repo = new FakeRepository(); var session = new SessionContext(); using var denied = Service(repo, session);
            Require(!(await denied.SearchAsync(new())).Success); using var service = Service(repo, session = PersonnelTests.Session()); session.Clear();
            Require(!(await service.CreateAsync(Edit)).Success && repo.Calls == 0);
        });
        await suite.Check("Pending reads suppress overlap and completion after logout", async () =>
        {
            var repo = new FakeRepository { Pending = new(TaskCreationOptions.RunContinuationsAsynchronously) }; var session = PersonnelTests.Session(); using var service = Service(repo, session);
            var first = service.SearchAsync(new()); Require(!(await service.SearchAsync(new())).Success); session.Clear(); repo.Pending.SetResult(true); Require(!(await first).Success);
        });
        await suite.Check("Cancelled and uncertain writes require reconciliation", async () =>
        {
            var repo = new FakeRepository { Throw = true }; using var service = Service(repo);
            Require((await service.CreateAsync(Edit)).RequiresReload);
            using var cancel = new CancellationTokenSource(); cancel.Cancel(); Require((await service.CreateAsync(Edit, cancel.Token)).RequiresReload);
        });
        await suite.Check("Safe read failure and disposed services", async () =>
        {
            var repo = new FakeRepository { Throw = true }; var service = Service(repo);
            var failure = await service.SearchAsync(new()); Require(!failure.Success && !failure.Message.Contains("SECRET"));
            service.Dispose(); service.Dispose(); Require(!(await service.SearchAsync(new())).Success);
        });
    }
    internal static FakeRepository LargeRepository() => new() { Rows = Enumerable.Range(1, 1000).Select(i => Row with { ViolationID = i, Details = Edit with { ViolationCode = $"TEST-{i:D4}" } }).ToList() };
    internal sealed class FakeRepository : IViolationRepository
    {
        internal List<ViolationRecord> Rows = new() { Row };
        internal bool Throw, RejectWrite;
        internal int Calls, Writes;
        internal TaskCompletionSource<bool>? Pending;
        private async Task Call() { Calls++; if (Pending is not null) await Pending.Task; if (Throw) throw new InvalidOperationException("SECRET fictional failure"); }
        public async Task<ViolationPage> SearchAsync(ViolationSearch query, CancellationToken token)
        {
            await Call(); var all = Rows.Where(r => (query.Status == ViolationStatusFilter.All || r.IsActive == (query.Status == ViolationStatusFilter.Active)) &&
                (query.Category == "" || r.Category == query.Category) && (r.ViolationCode.Contains(query.Text, StringComparison.OrdinalIgnoreCase) || r.ViolationName.Contains(query.Text, StringComparison.OrdinalIgnoreCase))).OrderBy(r => r.ViolationCode).ThenBy(r => r.ViolationID).ToList();
            return new(all.Skip((query.Page - 1) * 50).Take(50).ToList(), all.Count, query.Page);
        }
        public async Task<IReadOnlyList<string>> CategoriesAsync(CancellationToken token) { await Call(); return Rows.Select(r => r.Category).Distinct().ToArray(); }
        public async Task<ViolationRecord?> ReadAsync(int id, CancellationToken token) { await Call(); return Rows.SingleOrDefault(r => r.ViolationID == id); }
        public async Task<ViolationRecord?> FindCodeAsync(string code, CancellationToken token) { await Call(); return Rows.SingleOrDefault(r => r.ViolationCode.Equals(code, StringComparison.OrdinalIgnoreCase)); }
        public async Task<int?> CreateAsync(AuthenticatedSession actor, ViolationEdit edit, CancellationToken token) { await Call(); if (RejectWrite) return null; int id = Rows.Count + 1; Rows.Add(Row with { ViolationID = id, Details = edit }); Writes++; return id; }
        public async Task<bool> UpdateAsync(AuthenticatedSession actor, ViolationRecord original, ViolationEdit edit, CancellationToken token)
        { await Call(); int i = Rows.FindIndex(r => r == original); if (RejectWrite || i < 0 || !original.IsActive) return false; Rows[i] = original with { Details = edit }; Writes++; return true; }
        public async Task<bool> DeactivateAsync(AuthenticatedSession actor, ViolationRecord original, CancellationToken token)
        { await Call(); int i = Rows.FindIndex(r => r == original); if (i < 0 || !original.IsActive) return false; Rows[i] = original with { IsActive = false }; Writes++; return true; }
    }
}

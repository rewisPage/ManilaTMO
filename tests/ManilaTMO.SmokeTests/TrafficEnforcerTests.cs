using ManilaTMO.WinForms.Data;
using ManilaTMO.WinForms.Infrastructure;
using ManilaTMO.WinForms.Models;
using ManilaTMO.WinForms.Services;
using static ManilaTMO.SmokeTests.AuthenticationTests;

namespace ManilaTMO.SmokeTests;

internal static class TrafficEnforcerTests
{
    internal static TrafficEnforcerEdit Edit => new("TEST-1", "Fictional", "Demo", "Enforcer", "Jr.");
    internal static TrafficEnforcerRecord Row => new(1, Edit, true, new(2026, 1, 1), null);
    internal static TrafficEnforcerService Service(FakeRepository repo, SessionContext? session = null) => new(repo, session ?? PersonnelTests.Session(), new FileExceptionLogger(Path.GetTempPath()));
    internal static async Task<int> RunAsync(string[] args, string root)
    {
        bool offline = args.SequenceEqual(new[] { "--enforcers" }), ui = args.SequenceEqual(new[] { "--enforcers-ui" });
        bool sql = args.SequenceEqual(new[] { "--enforcers-sql", "--allow-scratch-writes" });
        if (!offline && !ui && !sql) { Console.WriteLine("FAIL: use --enforcers, --enforcers-ui, or --enforcers-sql --allow-scratch-writes."); return 1; }
        string directory = Path.Combine(root, "tmp", "p3-d", Guid.NewGuid().ToString("N")); Directory.CreateDirectory(directory);
        var suite = new Suite(directory, "enforcer");
        try { if (offline) await OfflineAsync(suite); else if (ui) await TrafficEnforcerUiTests.RunAsync(suite); else await TrafficEnforcerSqlTests.RunAsync(suite, root); }
        catch (Exception e) { suite.Fail("TrafficEnforcer infrastructure", e); }
        return suite.Finish();
    }
    private static async Task OfflineAsync(Suite suite)
    {
        await suite.Check("Code normalization preserves punctuation and rejects invalid identifiers", () =>
        {
            Require(TrafficEnforcerService.Validate(Edit with { BadgeNumber = " ab-%_1 " }).Value!.BadgeNumber == "AB-%_1");
            foreach (string code in new[] { "", "---", "É123", "A\t1", new string('A', 31) }) Require(!TrafficEnforcerService.Validate(Edit with { BadgeNumber = code }).Success);
        });
        await suite.Check("Required/optional names, Unicode and lengths", () =>
        {
            foreach (var edit in new[] { Edit with { FirstName = " " }, Edit with { LastName = "" }, Edit with { FirstName = new('a',61) }, Edit with { MiddleName = new('a',61) }, Edit with { Suffix = new('a',16) }, Edit with { LastName = "A\tB" } }) Require(!TrafficEnforcerService.Validate(edit).Success);
            var valid=TrafficEnforcerService.Validate(Edit with { FirstName=" José ", LastName="O'Neil-李", MiddleName=" ", Suffix=null });
            Require(valid.Success && valid.Value!.MiddleName is null && valid.Value.FirstName=="José");
        });
        await suite.Check("Unchanged legacy badge casing retained, corrections normalized", () =>
        {
            var row=Row with {Details=Edit with {BadgeNumber="legacy-1"}};
            Require(TrafficEnforcerService.Validate(row.Details,row).Value!.BadgeNumber=="legacy-1");
            Require(TrafficEnforcerService.Validate(row.Details with {BadgeNumber=" new-2 "},row).Value!.BadgeNumber=="NEW-2");
        });
        await suite.Check("Validation blocks repository calls; new record normalized once", async () =>
        {
            var repo = new FakeRepository(); using var service = Service(repo);
            Require(!(await service.CreateAsync(Edit with { FirstName = "" })).Success && repo.Calls == 0);
            Require((await service.CreateAsync(Edit with { BadgeNumber = " new-1 " })).Success && repo.Rows.Last().BadgeNumber == "NEW-1");
        });
        await suite.Check("Loaded snapshots required and stale updates demand reload", async () =>
        {
            var repo = new FakeRepository(); using var service = Service(repo);
            Require((await service.UpdateAsync(Edit)).RequiresReload); await service.LoadAsync(1);
            repo.Rows[0] = Row with { Details = Edit with { FirstName = "Changed" } };
            Require((await service.UpdateAsync(Edit)).RequiresReload && repo.Writes == 0);
        });
        await suite.Check("Descriptive updates and deactivation retain inactive view", async () =>
        {
            var repo = new FakeRepository(); using var service = Service(repo); await service.LoadAsync(1);
            Require((await service.UpdateAsync(Edit with { FirstName = "Updated" })).Success);
            var row = (await service.LoadAsync(1)).Value!; Require((await service.DeactivateAsync(row)).Success);
            Require(!(await service.UpdateAsync(Edit)).Success && (await service.ActiveEnforcersAsync("")).Value!.Count == 0);
            Require((await service.SearchAsync(new(Status: TrafficEnforcerStatusFilter.All))).Value!.Count == 1);
        });
        await suite.Check("Search validation, combined filters and literal punctuation", async () =>
        {
            var repo=new FakeRepository(); using var service=Service(repo);
            Require(!(await service.SearchAsync(new(Badge:new('a',31)))).Success && !(await service.SearchAsync(new(Status:(TrafficEnforcerStatusFilter)9))).Success && repo.Calls==0);
            Require((await service.SearchAsync(new("TEST-1","Fictional Demo"))).Value!.Count==1);
            Require((await service.SearchAsync(new("TEST","Fictional"))).Value!.Count==0);
            Require((await service.SearchAsync(new(Name:"%"))).Value!.Count==0);
            Require(SqlTrafficEnforcerRepository.LikePattern("%_[~")=="%~%~_~[~~%");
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
    internal sealed class FakeRepository : ITrafficEnforcerRepository
    {
        internal List<TrafficEnforcerRecord> Rows = new() { Row };
        internal bool Throw, RejectWrite;
        internal int Calls, Writes;
        internal TaskCompletionSource<bool>? Pending;
        private async Task Call() { Calls++; if (Pending is not null) await Pending.Task; if (Throw) throw new InvalidOperationException("SECRET fictional failure"); }
        public async Task<IReadOnlyList<TrafficEnforcerRecord>> SearchAsync(TrafficEnforcerSearch query,CancellationToken token)
        {
            await Call(); return Rows.Where(r=>(query.Status==TrafficEnforcerStatusFilter.All || r.IsActive==(query.Status==TrafficEnforcerStatusFilter.Active)) &&
                (query.Badge=="" || r.BadgeNumber.Equals(query.Badge,StringComparison.OrdinalIgnoreCase)) && r.FullName.Contains(query.Name,StringComparison.OrdinalIgnoreCase)).OrderBy(r=>r.LastName).ThenBy(r=>r.FirstName).ThenBy(r=>r.TrafficEnforcerID).ToList();
        }
        public async Task<TrafficEnforcerRecord?> ReadAsync(int id, CancellationToken token) { await Call(); return Rows.SingleOrDefault(r => r.TrafficEnforcerID == id); }
        public async Task<TrafficEnforcerRecord?> FindBadgeAsync(string code, CancellationToken token) { await Call(); return Rows.SingleOrDefault(r => r.BadgeNumber.Equals(code, StringComparison.OrdinalIgnoreCase)); }
        public async Task<int?> CreateAsync(AuthenticatedSession actor, TrafficEnforcerEdit edit, CancellationToken token) { await Call(); if (RejectWrite) return null; int id = Rows.Count + 1; Rows.Add(Row with { TrafficEnforcerID = id, Details = edit }); Writes++; return id; }
        public async Task<bool> UpdateAsync(AuthenticatedSession actor, TrafficEnforcerRecord original, TrafficEnforcerEdit edit, CancellationToken token)
        { await Call(); int i = Rows.FindIndex(r => r == original); if (RejectWrite || i < 0 || !original.IsActive) return false; Rows[i] = original with { Details = edit }; Writes++; return true; }
        public async Task<bool> DeactivateAsync(AuthenticatedSession actor, TrafficEnforcerRecord original, CancellationToken token)
        { await Call(); int i = Rows.FindIndex(r => r == original); if (i < 0 || !original.IsActive) return false; Rows[i] = original with { IsActive = false }; Writes++; return true; }
    }
}

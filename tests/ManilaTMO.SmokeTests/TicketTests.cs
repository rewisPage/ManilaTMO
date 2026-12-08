using ManilaTMO.WinForms.Data;
using ManilaTMO.WinForms.Infrastructure;
using ManilaTMO.WinForms.Models;
using ManilaTMO.WinForms.Services;
using static ManilaTMO.SmokeTests.AuthenticationTests;

namespace ManilaTMO.SmokeTests;

internal static class TicketTests
{
    internal static readonly DateTimeOffset Now = new(2026, 12, 3, 4, 0, 0, TimeSpan.Zero);
    internal static TicketCreateRequest Request => new("P4A-TEST", 1, 2, 3, new(2026, 1, 1, 10, 30, 0), 101,
        "Fictional street", true, false, true, "Fictional remarks", [new(1, "First charge", 12.34m), new(2, "Second charge", 56.78m)]);
    internal static TicketService Service(ITicketRepository repo, SessionContext? session = null, string? directory = null)
        => new(repo, session ?? PersonnelTests.Session(), new FileExceptionLogger(directory ?? Path.GetTempPath()), () => Now);
    internal static TicketSaveReceipt Receipt(TicketCreateRequest request, int person = 1) => new(1, request.TicketNumber,
        person, request.ViolationDateTime, Now.ToOffset(TimeSpan.FromHours(8)).DateTime,
        Array.AsReadOnly(request.Charges.Select(x => new TicketChargeSnapshot(x.ViolationID, x.ExpectedName, x.ExpectedFine)).ToArray()), request.PhotoRelativePath);

    internal static async Task<int> RunAsync(string[] args, string root)
    {
        bool offline = args.SequenceEqual(new[] { "--tickets" });
        bool readOnly = args.SequenceEqual(new[] { "--tickets-readonly-sql" });
        bool sql = args.SequenceEqual(new[] { "--tickets-sql", "--allow-scratch-writes" });
        bool isolated = args.SequenceEqual(new[] { "--tickets-commit-sql", "--allow-isolated-writes" });
        if (!offline && !readOnly && !sql && !isolated)
        { Console.WriteLine("FAIL: use --tickets, --tickets-readonly-sql, --tickets-sql --allow-scratch-writes, or separately approved --tickets-commit-sql --allow-isolated-writes."); return 1; }
        string directory = Path.Combine(root, "tmp", "p4-a", Guid.NewGuid().ToString("N")); Directory.CreateDirectory(directory);
        var suite = new Suite(directory, "ticket");
        try
        {
            if (offline) await OfflineAsync(suite);
            else if (readOnly) await TicketSqlTests.ReadOnlyAsync(suite, root);
            else if (sql) await TicketSqlTests.RunAsync(suite, root);
            else await TicketCommitSqlTests.RunAsync(suite, root);
        }
        catch (Exception e) { suite.Fail("Ticket infrastructure", e); }
        return suite.Finish();
    }
    private static async Task OfflineAsync(Suite suite)
    {
        await suite.Check("Number normalization and identifier boundaries", () =>
        {
            var clean = TicketService.Validate(Request with { TicketNumber = " p4a-%_ 1 " }, Now, out _);
            Require(clean!.TicketNumber == "P4A-%_ 1");
            foreach (string n in new[] { "", "---", "é12", "A\t1", new string('x', 41) })
                Require(TicketService.Validate(Request with { TicketNumber = n }, Now, out var e) is null && e.ContainsKey("TicketNumber"));
            Require(TicketService.Validate(Request with { TicketNumber = new('A', 40) }, Now, out _) is not null);
        });
        await suite.Check("All positive references and required street/optional remarks bounds", () =>
        {
            foreach (var r in new[] { Request with { DriverID = 0 }, Request with { VehicleID = -1 }, Request with { TrafficEnforcerID = 0 },
                Request with { GeographicLocationID = 0 }, Request with { StreetLandmark = " " }, Request with { StreetLandmark = new('a', 201) },
                Request with { Remarks = new('a', 501) }, Request with { Remarks = "bad\0value" } })
                Require(TicketService.Validate(r, Now, out _) is null);
            var clean = TicketService.Validate(Request with { StreetLandmark = " José 李 ", Remarks = " " }, Now, out _);
            Require(clean!.StreetLandmark == "José 李" && clean.Remarks is null);
            Require(TicketService.Validate(Request with { Remarks = "line 1\r\nline 2", StreetLandmark = new('a', 200) }, Now, out _) is not null);
        });
        await suite.Check("Empty, duplicate and invalid charge selections rejected", () =>
        {
            foreach (var charges in new IReadOnlyList<TicketChargeSelection>[] { [], [Request.Charges[0], Request.Charges[0]],
                [new(0, "name", 1)], [new(1, "", 1)], [new(1, "name", -1)], [new(1, "name", 1.001m)],
                [new(1, "name", 10000000000m)], [null!] })
                Require(TicketService.Validate(Request with { Charges = charges }, Now, out _) is null);
            Require(TicketService.Validate(Request with { Charges = [new(1, "No fine", 0)] }, Now, out _) is not null);
        });
        await suite.Check("Manila wall time, future/subsecond boundary and DateTime kinds", () =>
        {
            DateTime noon = Now.ToOffset(TimeSpan.FromHours(8)).DateTime;
            Require(TicketService.Validate(Request with { ViolationDateTime = noon }, Now, out _) is not null);
            Require(TicketService.Validate(Request with { ViolationDateTime = noon.AddTicks(1) }, Now, out _) is null);
            foreach (var kind in new[] { DateTimeKind.Utc, DateTimeKind.Local })
                Require(TicketService.Validate(Request with { ViolationDateTime = DateTime.SpecifyKind(noon, kind) }, Now, out _) is null);
            Require(TicketService.Validate(Request with { ViolationDateTime = noon.AddMilliseconds(-100) }, Now, out _)!.ViolationDateTime == noon.AddSeconds(-1));
            Require(TicketService.Validate(Request with { ViolationDateTime = noon }, Now.ToOffset(TimeSpan.FromHours(-7)), out _) is not null);
        });
        await suite.Check("Validation prevents repository dispatch and decimal total uses snapshots", async () =>
        {
            var repo = new FakeRepository(); using var service = Service(repo);
            Require((await service.CreateAsync(Request with { Charges = [] })).Status == TicketSaveStatus.ValidationFailure && repo.Calls == 0);
            var result = await service.CreateAsync(Request);
            Require(result.Success && result.Receipt!.TotalFine == 69.12m && result.Receipt.EncodedAt != result.Receipt.ViolationDateTime);
        });
        await suite.Check("Charge collection copied before asynchronous dispatch", async () =>
        {
            var charges = Request.Charges.ToList(); var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            var repo = new FakeRepository { Before = async () => await release.Task }; using var service = Service(repo);
            var pending = service.CreateAsync(Request with { Charges = charges }); charges.Clear(); release.SetResult();
            Require((await pending).Receipt!.Charges.Count == 2 && repo.Last!.Charges.Count == 2);
        });
        await suite.Check("Unauthenticated/replaced session cannot dispatch", async () =>
        {
            var repo = new FakeRepository(); var session = new SessionContext(); using var absent = Service(repo, session);
            Require((await absent.CreateAsync(Request)).Status == TicketSaveStatus.SessionEnded);
            PersonnelTests.Establish(session, 1, 11); using var old = Service(repo, session);
            session.Clear(); PersonnelTests.Establish(session, 1, 11);
            Require((await old.CreateAsync(Request)).Status == TicketSaveStatus.SessionEnded && repo.Calls == 0);
        });
        await suite.Check("Pending saves reject overlap and retain original personnel after logout", async () =>
        {
            var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            var repo = new FakeRepository { Before = async () => await release.Task }; var session = PersonnelTests.Session();
            using var service = Service(repo, session); var pending = service.CreateAsync(Request);
            Require((await service.CreateAsync(Request)).Status == TicketSaveStatus.Busy);
            session.Clear(); PersonnelTests.Establish(session, 2, 22); release.SetResult();
            Require((await pending).Status == TicketSaveStatus.SessionEnded && repo.Actor!.PersonnelID == 1 && repo.Commits == 0);
        });
        await suite.Check("Acknowledged commit is not changed to cancellation by a late logout", async () =>
        {
            var session = PersonnelTests.Session(); var repo = new FakeRepository { AfterAdmission = () => session.Clear() };
            using var service = Service(repo, session); var result = await service.CreateAsync(Request);
            Require(result.Success && result.Receipt!.EncodedByPersonnelID == 1 && !service.IsCurrent);
        });
        await suite.Check("Cancellation before dispatch is a confirmed no-save", async () =>
        {
            var repo = new FakeRepository(); using var service = Service(repo); using var cancel = new CancellationTokenSource(); cancel.Cancel();
            Require((await service.CreateAsync(Request, cancel.Token)).Status == TicketSaveStatus.Cancelled && repo.Calls == 0 && !service.RequiresReconciliation);
        });
        await suite.Check("Uncertain save blocks all blind retries until original number is reconciled", async () =>
        {
            var repo = new FakeRepository { SaveStatus = TicketSaveStatus.Uncertain }; using var service = Service(repo);
            Require((await service.CreateAsync(Request)).RequiresReconciliation);
            Require((await service.CreateAsync(Request with { TicketNumber = "OTHER" })).RequiresReconciliation && repo.Calls == 1);
            repo.ReconciliationStatus = TicketReconciliationStatus.Unresolved;
            Require((await service.ReconcileAsync(Request)).Status == TicketReconciliationStatus.Unresolved && service.RequiresReconciliation);
            repo.ReconciliationStatus = TicketReconciliationStatus.Absent;
            Require((await service.ReconcileAsync(Request with { TicketNumber = "OTHER" })).Status == TicketReconciliationStatus.Absent
                && repo.LastReconciled!.TicketNumber == Request.TicketNumber && !service.RequiresReconciliation);
            repo.SaveStatus = TicketSaveStatus.Success; Require((await service.CreateAsync(Request)).Success && repo.Calls == 2);
        });
        await suite.Check("Matching/conflicting/deleted reconciliation does not mutate stored records", async () =>
        {
            foreach (var status in new[] { TicketReconciliationStatus.Matching, TicketReconciliationStatus.Conflict })
            {
                var repo = new FakeRepository { SaveStatus = TicketSaveStatus.Uncertain, ReconciliationStatus = status };
                using var service = Service(repo); await service.CreateAsync(Request);
                Require((await service.ReconcileAsync(Request)).Status == status && repo.Calls == 1 && !service.RequiresReconciliation);
            }
        });
        await suite.Check("Unresolved recovery after restart blocks a new save until reconciliation succeeds", async () =>
        {
            var repo = new FakeRepository { ReconciliationStatus = TicketReconciliationStatus.Unresolved };
            using var service = Service(repo);
            Require((await service.ReconcileAsync(Request)).Status == TicketReconciliationStatus.Unresolved);
            Require((await service.CreateAsync(Request)).Status == TicketSaveStatus.Uncertain && repo.Calls == 0);
            repo.ReconciliationStatus = TicketReconciliationStatus.Matching;
            Require((await service.ReconcileAsync(Request)).Status == TicketReconciliationStatus.Matching && !service.RequiresReconciliation);
        });
        await suite.Check("Unexpected dispatched failure stays uncertain and raw errors do not leak", async () =>
        {
            var repo = new FakeRepository { Before = () => throw new IOException("PRIVATE-DO-NOT-LOG") };
            using var service = Service(repo, directory: Path.Combine(suite.Directory, "logs"));
            var result = await service.CreateAsync(Request);
            Require(result.Status == TicketSaveStatus.Uncertain && !result.Message.Contains("PRIVATE"));
            Require(!string.Join("", Directory.GetFiles(Path.Combine(suite.Directory, "logs")).Select(File.ReadAllText)).Contains("PRIVATE"));
        });
        await suite.Check("Known rollback errors allow deliberate retry, disposal prevents dispatch", async () =>
        {
            foreach (var status in new[] { TicketSaveStatus.Cancelled, TicketSaveStatus.TechnicalFailure, TicketSaveStatus.Conflict })
            {
                var repo = new FakeRepository { SaveStatus = status }; var service = Service(repo);
                Require((await service.CreateAsync(Request)).Status == status && !service.RequiresReconciliation);
                repo.SaveStatus = TicketSaveStatus.Success; Require((await service.CreateAsync(Request)).Success);
                service.Dispose(); service.Dispose(); Require((await service.CreateAsync(Request)).Status == TicketSaveStatus.SessionEnded);
            }
        });
        await suite.Check("Reconciliation completion after logout is suppressed", async () =>
        {
            var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously); var session = PersonnelTests.Session();
            var repo = new FakeRepository { BeforeReconcile = async () => await release.Task }; using var service = Service(repo, session);
            var pending = service.ReconcileAsync(Request); session.Clear(); release.SetResult();
            Require((await pending).Status == TicketReconciliationStatus.SessionEnded);
        });
    }

    internal sealed class FakeRepository : ITicketRepository
    {
        internal int Calls, Commits;
        internal AuthenticatedSession? Actor;
        internal TicketCreateRequest? Last, LastReconciled;
        internal Func<Task>? Before, BeforeReconcile;
        internal Action? AfterAdmission;
        internal TicketSaveStatus SaveStatus = TicketSaveStatus.Success;
        internal TicketReconciliationStatus ReconciliationStatus = TicketReconciliationStatus.Matching;
        public async Task<TicketSaveResult> CreateAsync(AuthenticatedSession actor, TicketCreateRequest r, Func<bool> commit, CancellationToken token)
        {
            Calls++; Actor = actor; Last = r;
            if (Before is not null) await Before();
            if (!commit()) return new(TicketSaveStatus.SessionEnded, "Session ended.");
            AfterAdmission?.Invoke();
            if (SaveStatus == TicketSaveStatus.Success) Commits++;
            return new(SaveStatus, "Test outcome", SaveStatus == TicketSaveStatus.Success ? Receipt(r, actor.PersonnelID) : null);
        }
        public async Task<TicketReconciliationResult> ReconcileAsync(AuthenticatedSession actor, TicketCreateRequest r, CancellationToken token)
        {
            LastReconciled = r; if (BeforeReconcile is not null) await BeforeReconcile();
            return new(ReconciliationStatus, "Test reconciliation");
        }
    }
}

using System.Data;
using ManilaTMO.WinForms.Data;
using ManilaTMO.WinForms.Infrastructure;
using ManilaTMO.WinForms.Models;
using ManilaTMO.WinForms.Services;
using static ManilaTMO.SmokeTests.AuthenticationTests;

namespace ManilaTMO.SmokeTests;

internal static class ReportTests
{
    internal static async Task<int> RunAsync(string[] args, string root)
    {
        bool offline = args.SequenceEqual(new[] { "--reports" });
        bool ui = args.SequenceEqual(new[] { "--reports-ui" });
        bool uiSql = args.SequenceEqual(new[] { "--reports-ui-readonly-sql" });
        bool readOnly = args.SequenceEqual(new[] { "--reports-readonly-sql" });
        bool scratch = args.SequenceEqual(new[] { "--reports-sql", "--allow-scratch-writes" });
        if (!offline && !readOnly && !scratch && !ui && !uiSql) { Console.WriteLine("FAIL: select an explicit reports mode and approved scratch flag; no SQL opened."); return 1; }
        var directory = Path.Combine(root, "tmp", ui || uiSql ? "p6-b-redesign" : "p6-a", Guid.NewGuid().ToString("N")); Directory.CreateDirectory(directory);
        var suite = new Suite(directory, "reports");
        try
        {
            if (ui || uiSql) await TicketUiTests.InUiAsync(() => ui ? ReportUiTests.RunAsync(suite) : ReportUiSqlTests.RunAsync(suite, root));
            else if (offline) await Offline(suite);
            else await ReportSqlTests.RunAsync(suite, root, readOnly);
        }
        catch (Exception error) { suite.Fail("Reports infrastructure", error); }
        return suite.Finish();
    }
    private sealed class FakeRepository : IReportRepository
    {
        internal int Calls;
        internal DateOnly Reference;
        internal ReportRequest? Request;
        internal Func<Task<ReportResult<IReadOnlyList<ReportRow>>>>? Load;
        internal Func<Task<ReportResult<IReadOnlyList<ReportOption>>>>? Options;
        public Task<ReportResult<IReadOnlyList<ReportRow>>> LoadAsync(AuthenticatedSession actor, ReportRequest request, DateOnly referenceDate, CancellationToken token)
        { Calls++; Reference = referenceDate; Request = request; return Load?.Invoke() ?? Task.FromResult(new ReportResult<IReadOnlyList<ReportRow>>(ReportLoadStatus.Success, Array.Empty<ReportRow>())); }
        public Task<ReportResult<IReadOnlyList<ReportOption>>> OptionsAsync(AuthenticatedSession actor, ReportLookup lookup, CancellationToken token)
        { Calls++; return Options?.Invoke() ?? Task.FromResult(new ReportResult<IReadOnlyList<ReportOption>>(ReportLoadStatus.Success, Array.Empty<ReportOption>())); }
    }
    private sealed class Logger : IExceptionLogger
    {
        public string LogDirectory => "Unused";
        internal int Calls;
        public bool TryLog(Exception error, string context) { Calls++; return false; }
    }
    private static ReportService Service(FakeRepository repo, SessionContext? session = null, Func<DateTimeOffset>? clock = null)
        => new(repo, session ?? PersonnelTests.Session(), new Logger(), clock);
    private static async Task Offline(Suite suite)
    {
        foreach (var definition in ReportDefinition.All)
            await suite.Check(definition.Identifier + " empty typed snapshot and exact report contract", async () =>
            {
                var repo = new FakeRepository(); using var service = Service(repo);
                var result = await service.LoadAsync(new(definition.Id)); Require(result.Success && result.Value is not null);
                var snapshot = result.Value!;
                Require(snapshot.Title == definition.Title && snapshot.TotalCount == 0 && snapshot.IncludesAllMatchingRows);
                Require(snapshot.Columns.Count > 0 && snapshot.Columns.Select(c => c.Key).Distinct().Count() == snapshot.Columns.Count);
                Require(snapshot.AppliedFilters.Status == definition.DefaultStatus && repo.Calls == 1);
            });
        await suite.Check("Exactly ten approved identifiers and no sensitive output columns", () =>
        {
            Require(ReportDefinition.All.Select(d => (int)d.Id).SequenceEqual(Enumerable.Range(1, 10)));
            Require(ReportDefinition.All.SelectMany(d => d.Columns).All(c => !new[] { "PasswordHash", "Username", "UserAccountID", "PhotoRelativePath" }.Contains(c.Key)));
            Require(ReportDefinition.Get(ReportId.R08).Columns[0].DataType == typeof(decimal));
            Require(ReportDefinition.Get(ReportId.R09).Columns.Single(c => c.Key == "IncidentDateTime").DataType == typeof(DateTime));
        });
        await suite.Check("Manila reference date captured once across midnight; completed timestamp retained", async () =>
        {
            var repo = new FakeRepository(); int clockCalls = 0;
            using var service = Service(repo, clock: () => new DateTimeOffset(2026, 12, 31, 15, 59, 59, TimeSpan.Zero).AddSeconds(clockCalls++ * 2));
            var snapshot = (await service.LoadAsync(new(ReportId.R01))).Value!;
            Require(repo.Reference == new DateOnly(2026, 12, 31) && snapshot.ReferenceDate == repo.Reference);
            Require(snapshot.LoadedAt.Day == 1 && snapshot.LoadedAt.Year == 2027 && snapshot.ReferenceTime.Offset == TimeSpan.FromHours(8) && clockCalls == 2);
        });
        await suite.Check("Snapshot copies provider list, preserves typed identifiers, formats nullable/currency/date values", async () =>
        {
            var rows = new List<ReportRow> { new ViolationReportRow(1, "0001", "Peña", "Long\ntext", "Category", 1234.50m, false) };
            var repo = new FakeRepository { Load = () => Task.FromResult(new ReportResult<IReadOnlyList<ReportRow>>(ReportLoadStatus.Success, rows)) };
            using var service = Service(repo);
            var snapshot = (await service.LoadAsync(new(ReportId.R08))).Value!; rows.Clear();
            Require(snapshot.TotalCount == 1 && (string)snapshot.Columns.Single(c => c.Key == "ViolationCode").GetValue(snapshot.Rows[0])! == "0001");
            Require(snapshot.Columns[0].FormatValue(snapshot.Rows[0]) == "PHP 1,234.50");
            Require(snapshot.Columns.Last().FormatValue(snapshot.Rows[0]) == "Inactive");
            Require(((IList<ReportRow>)snapshot.Rows).IsReadOnly);
            var municipality = new MunicipalityReportRow("0012345678", "City", null, "Region");
            Require(ReportDefinition.Get(ReportId.R02).Columns[1].FormatValue(municipality) == "—");
        });
        await suite.Check("Invalid bounds and stale report filters never reach repository", async () =>
        {
            var repo = new FakeRepository(); using var service = Service(repo);
            foreach (var request in new[] { new ReportRequest((ReportId)0), new(ReportId.R01, (ReportStatusFilter)8), new(ReportId.R01, Age: -1),
                new(ReportId.R02, Age: 20), new(ReportId.R03, Gender: new string('x', 31)), new(ReportId.R04, Make: "wrong control"),
                new(ReportId.R05, Color: "wrong control"), new(ReportId.R06, LastName: new string('x', 61)), new(ReportId.R07, MinimumFine: 1),
                new(ReportId.R08, MinimumFine: -1), new(ReportId.R08, MinimumFine: 1.001m), new(ReportId.R08, MaximumFine: 10000000000m),
                new(ReportId.R08, MinimumFine: 2, MaximumFine: 1), new(ReportId.R09, ReportStatusFilter.All),
                new(ReportId.R09, FromDate: new(2026, 2, 2), ToDate: new(2026, 2, 1)), new(ReportId.R09, Street: "wrong control"),
                new(ReportId.R10, BarangayId: 0), new(ReportId.R10, Street: new string('x', 201)) })
                Require((await service.LoadAsync(request)).Status == ReportLoadStatus.ValidationFailure);
            Require(repo.Calls == 0);
            Require((await service.LoadAsync(new(ReportId.R03, Gender: " Non-binary "))).Success && repo.Request!.Gender == "Non-binary");
        });
        await suite.Check("Every query uses typed parameters, escaped patterns, fixed ordering and no paging or DML", () =>
        {
            foreach (var id in Enum.GetValues<ReportId>())
            {
                using var command = SqlReportRepository.BuildCommand(new(id, Text: "' OR 1=1--", Street: "%_[~", Search: "%_[~", DriverId: 123), new(2026, 1, 1));
                Require(!command.CommandText.Contains("' OR 1=1--") && !command.CommandText.Contains("%_[~"));
                Require(command.CommandText.Contains("ORDER BY") && !command.CommandText.Contains("OFFSET") && !command.CommandText.Contains("TOP("));
                Require(!System.Text.RegularExpressions.Regex.IsMatch(command.CommandText, @"\b(INSERT|UPDATE|DELETE|MERGE|CREATE|ALTER|DROP)\b"));
                Require(command.Parameters["@min"].SqlDbType == SqlDbType.Decimal && command.Parameters["@min"].Precision == 12 && command.Parameters["@min"].Scale == 2);
                Require((string)command.Parameters["@streetPattern"].Value == "%~%~_~[~~%");
                Require((string)command.Parameters["@searchPattern"].Value == "%~%~_~[~~%" && command.Parameters["@driver"].SqlDbType == SqlDbType.Int);
            }
        });
        await suite.Check("Management searches normalize and driver IDs are restricted to charge reports", async () =>
        {
            var repo = new FakeRepository(); using var service = Service(repo);
            foreach (var id in Enum.GetValues<ReportId>().Where(id => id < ReportId.R09))
            { Require((await service.LoadAsync(new(id, Search: "  Niño  "))).Success); Require(repo.Request!.Search == "Niño"); }
            int calls = repo.Calls;
            foreach (var request in new[] { new ReportRequest(ReportId.R01, Search: new string('x', 151)), new(ReportId.R09, Search: "ambiguous name"), new(ReportId.R01, DriverId: 1), new(ReportId.R10, DriverId: 0) })
                Require((await service.LoadAsync(request)).Status == ReportLoadStatus.ValidationFailure);
            Require(repo.Calls == calls);
            Require((await service.LoadAsync(new(ReportId.R09, DriverId: 17))).Success && repo.Request!.DriverId == 17);
        });
        await suite.Check("Driver identity and barangay metadata enrichment retain every applied row and timestamp", () =>
        {
            var original = new ReportSnapshot(new(ReportId.R10, DriverId: 17, BarangayId: 2), [], DateTimeOffset.UtcNow, DateTimeOffset.UtcNow);
            var copy = original.WithDriver(new(17, "00017", "Niño Dela Cruz")).WithBarangayLabel(new("2", "Barangay 002"));
            Require(original.AppliedDriver is null && copy.AppliedDriver!.LicenseNumber == "00017" && copy.AppliedBarangayLabel == "Barangay 002");
            Require(copy.AppliedFilters == original.AppliedFilters && copy.Rows.SequenceEqual(original.Rows) && copy.ReferenceTime == original.ReferenceTime && copy.LoadedAt == original.LoadedAt);
            bool rejected = false; try { original.WithDriver(new(18, "00018", "Wrong")); } catch (ArgumentException) { rejected = true; } Require(rejected);
        });
        await suite.Check("End day is exclusive next midnight and maximum SQL date does not overflow", () =>
        {
            using var normal = SqlReportRepository.BuildCommand(new(ReportId.R09, FromDate: new(2026, 12, 31), ToDate: new(2026, 12, 31)), new(2026, 1, 1));
            Require((DateTime)normal.Parameters["@until"].Value == new DateTime(2027, 1, 1));
            using var maximum = SqlReportRepository.BuildCommand(new(ReportId.R09, ToDate: DateOnly.MaxValue), new(2026, 1, 1));
            Require(maximum.Parameters["@until"].Value == DBNull.Value);
        });
        await suite.Check("No session and disposed service cannot load reports or lookups", async () =>
        {
            var repo = new FakeRepository(); using var service = Service(repo, new SessionContext());
            Require((await service.LoadAsync(new(ReportId.R01))).Status == ReportLoadStatus.SessionEnded);
            Require((await service.OptionsAsync(ReportLookup.Gender)).Status == ReportLoadStatus.SessionEnded && repo.Calls == 0);
            using var active = Service(repo); active.Dispose(); Require((await active.LoadAsync(new(ReportId.R01))).Status == ReportLoadStatus.SessionEnded);
        });
        await suite.Check("Logout and same-account replacement reject late report results", async () =>
        {
            var pending = new TaskCompletionSource<ReportResult<IReadOnlyList<ReportRow>>>();
            var repo = new FakeRepository { Load = () => pending.Task }; var session = PersonnelTests.Session(); using var service = Service(repo, session);
            var result = service.LoadAsync(new(ReportId.R01)); var identity = session.Current!; session.Clear();
            Require(session.TryBeginAttempt(out var generation) && session.TryEstablish(generation, identity with { }, default));
            pending.SetResult(new(ReportLoadStatus.Success, Array.Empty<ReportRow>()));
            Require((await result).Status == ReportLoadStatus.SessionEnded);
        });
        await suite.Check("Late lookup results and deactivated actors invalidate safely", async () =>
        {
            var pending = new TaskCompletionSource<ReportResult<IReadOnlyList<ReportOption>>>();
            var repo = new FakeRepository { Options = () => pending.Task }; var session = PersonnelTests.Session(); using var service = Service(repo, session);
            var result = service.OptionsAsync(ReportLookup.Gender); session.Clear(); pending.SetResult(new(ReportLoadStatus.Success, Array.Empty<ReportOption>()));
            Require((await result).Status == ReportLoadStatus.SessionEnded);
            var second = PersonnelTests.Session(); repo.Load = () => Task.FromResult(new ReportResult<IReadOnlyList<ReportRow>>(ReportLoadStatus.SessionEnded));
            using var active = Service(repo, second); Require((await active.LoadAsync(new(ReportId.R01))).Status == ReportLoadStatus.SessionEnded && !second.IsAuthenticated);
        });
        await suite.Check("Cancellation, provider errors, invalid row shapes and subsequent recovery", async () =>
        {
            var repo = new FakeRepository(); using var service = Service(repo); using var cancelled = new CancellationTokenSource(); cancelled.Cancel();
            Require((await service.LoadAsync(new(ReportId.R01), cancelled.Token)).Status == ReportLoadStatus.Cancelled && repo.Calls == 0);
            repo.Load = () => throw new IOException("PRIVATE driver data"); var failure = await service.LoadAsync(new(ReportId.R01));
            Require(failure.Status == ReportLoadStatus.TechnicalFailure && !failure.Message.Contains("PRIVATE"));
            repo.Load = () => Task.FromResult(new ReportResult<IReadOnlyList<ReportRow>>(ReportLoadStatus.Success, new ReportRow[] { new MunicipalityReportRow("code", "city", null, "region") }));
            Require((await service.LoadAsync(new(ReportId.R01))).Status == ReportLoadStatus.TechnicalFailure);
            repo.Load = null; Require((await service.LoadAsync(new(ReportId.R01))).Success);
        });
        await suite.Check("Cancellation during loading discards a completed provider result without ending the session", async () =>
        {
            var pending = new TaskCompletionSource<ReportResult<IReadOnlyList<ReportRow>>>();
            var repo = new FakeRepository { Load = () => pending.Task }; using var service = Service(repo); using var cancelled = new CancellationTokenSource();
            var load = service.LoadAsync(new(ReportId.R01), cancelled.Token); cancelled.Cancel();
            pending.SetResult(new(ReportLoadStatus.Success, Array.Empty<ReportRow>()));
            Require((await load).Status == ReportLoadStatus.Cancelled && service.IsCurrent);
            repo.Load = null; Require((await service.LoadAsync(new(ReportId.R01))).Success);
        });
    }
}

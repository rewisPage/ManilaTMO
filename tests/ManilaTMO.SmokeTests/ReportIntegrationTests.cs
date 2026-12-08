using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text.Json;
using ManilaTMO.WinForms.Configuration;
using ManilaTMO.WinForms.Forms;
using ManilaTMO.WinForms.Models;
using ManilaTMO.WinForms.Services;
using Microsoft.Data.SqlClient;
using UglyToad.PdfPig;
using static ManilaTMO.SmokeTests.AuthenticationTests;
using static ManilaTMO.SmokeTests.AuthenticationSqlTests;
using static ManilaTMO.SmokeTests.DriverSqlTests;
using static ManilaTMO.SmokeTests.ReportPdfTests;
using static ManilaTMO.SmokeTests.ReportUiTests;
using FakeService = ManilaTMO.SmokeTests.ReportUiTests.FakeService;

namespace ManilaTMO.SmokeTests;

internal static class ReportIntegrationTests
{
    internal static async Task<int> RunAsync(string[] args, string root)
    {
        if (!args.SequenceEqual(new[] { "--reports-integration-readonly-sql" })) return 1;
        string directory = Path.Combine(root, "tmp", "p6-d", Guid.NewGuid().ToString("N")); Directory.CreateDirectory(directory);
        var suite = new Suite(directory, "reports-integration");
        try { await TicketUiTests.InUiAsync(() => Live(suite, root)); }
        catch (Exception error) { suite.Fail("Integration infrastructure", error); }
        return suite.Finish();
    }

    private static async Task Live(Suite suite, string root)
    {
        await using var app = await OpenAsync("ManilaTMO"); await VerifySchemaAsync(app, root);
        var before = await FingerprintAllAsync(app); string photoRoot = new TicketPhotoOptions().Root;
        var photos = Directory.Exists(photoRoot) ? TicketReadTests.Manifest(photoRoot) : [];
        var matrix = new List<object>();
        try
        {
            await suite.Check("Complete schema plus all thirteen foreign-key relationships have no orphan rows or disabled/untrusted constraints", async () =>
            {
                var links = new (string Child, string Column, string Parent, string Key)[]
                {
                    ("Drivers", "LicenseTypeID", "LicenseTypes", "LicenseTypeID"),
                    ("Drivers", "GeographicLocationID", "GeographicLocations", "GeographicLocationID"),
                    ("Vehicles", "OwnerLicenseNumber", "Drivers", "LicenseNumber"),
                    ("AgencyPersonnel", "GeographicLocationID", "GeographicLocations", "GeographicLocationID"),
                    ("UserAccounts", "PersonnelID", "AgencyPersonnel", "PersonnelID"),
                    ("Tickets", "DriverID", "Drivers", "DriverID"), ("Tickets", "VehicleID", "Vehicles", "VehicleID"),
                    ("Tickets", "TrafficEnforcerID", "TrafficEnforcers", "TrafficEnforcerID"),
                    ("Tickets", "EncodedByPersonnelID", "AgencyPersonnel", "PersonnelID"),
                    ("Tickets", "GeographicLocationID", "GeographicLocations", "GeographicLocationID"),
                    ("Tickets", "DeletedByPersonnelID", "AgencyPersonnel", "PersonnelID"),
                    ("TicketViolations", "TicketID", "Tickets", "TicketID"),
                    ("TicketViolations", "ViolationID", "Violations", "ViolationID")
                };
                foreach (var link in links)
                {
                    // Identifiers are fixed test literals, never supplied by a user or record.
                    await using var command = new SqlCommand($"SELECT COUNT_BIG(*) FROM dbo.[{link.Child}] c LEFT JOIN dbo.[{link.Parent}] p ON p.[{link.Key}]=c.[{link.Column}] WHERE c.[{link.Column}] IS NOT NULL AND p.[{link.Key}] IS NULL", app);
                    Check((long)(await command.ExecuteScalarAsync())! == 0, "Orphan relation: " + link.Child + "." + link.Column);
                }
                await using var guards = new SqlCommand("SELECT COUNT(*) FROM sys.foreign_keys WHERE is_disabled=1 OR is_not_trusted=1", app);
                Check((int)(await guards.ExecuteScalarAsync())! == 0, "Disabled/untrusted foreign key");
            });

            var actor = await ReportSqlTests.Actor(app); var inventory = await ReportSqlTests.Inventory.Read(app);
            var session = PersonnelTests.Session(actor.PersonnelID, actor.UserAccountID);
            using var source = new MeasuredService(new ReportService(new ConnectionSettingsProvider(), session, new Logger()));
            using var exporter = new MeasuredPdf(new ReportPdfExportService(session, new Logger()));
            var dialog = new ReportPdfUiTests.Dialog(suite.Directory);
            using var form = new ReportsForm(source, exporter, dialog);
            var initial = Stopwatch.StartNew(); form.Show(); await Ready(form); initial.Stop();
            foreach (var id in Enum.GetValues<ReportId>())
                await suite.Check(id + " live SQL, every grid page/cell, preview and saved PDF agree; separate timings recorded", async () =>
                {
                    var selected = Stopwatch.StartNew(); await Select(form, id); selected.Stop();
                    double firstService = source.LastLoadMilliseconds;
                    double firstGrid = id == ReportId.R01 ? initial.Elapsed.TotalMilliseconds : selected.Elapsed.TotalMilliseconds;
                    var firstSnapshot = form.CurrentSnapshot!;
                    Check(firstSnapshot.ReportId == id && firstSnapshot.Rows.SequenceEqual(ReportSqlTests.Expected(inventory, firstSnapshot.AppliedFilters, firstSnapshot.ReferenceDate)), "Initial SQL inventory mismatch");
                    var repeatedService = new List<double>(); var repeatedGrid = new List<double>();
                    for (int i = 0; i < 3; i++)
                    {
                        var ready = Stopwatch.StartNew(); await form.LoadReportAsync(); await Ready(form); ready.Stop();
                        repeatedService.Add(source.LastLoadMilliseconds); repeatedGrid.Add(ready.Elapsed.TotalMilliseconds);
                        var loaded = form.CurrentSnapshot!;
                        Check(loaded.Rows.SequenceEqual(ReportSqlTests.Expected(inventory, loaded.AppliedFilters, loaded.ReferenceDate)), "Repeated-load SQL inventory mismatch");
                    }
                    var snapshot = form.CurrentSnapshot!;
                    var expected = ReportSqlTests.Expected(inventory, snapshot.AppliedFilters, snapshot.ReferenceDate);
                    int observedGridRows = Cells(form, exportEnabled: true), calls = source.LoadCount, results = dialog.Results.Count;
                    Check(observedGridRows == expected.Length, "Observed grid count mismatch");
                    int pageIndex = form.CurrentPageIndex;
                    await form.ExportPdfAsync();
                    Check(dialog.Results.Count == results + 1 && dialog.Results.Last().Success, dialog.Results.LastOrDefault()?.Message ?? "No saved PDF");
                    Check(source.LoadCount == calls && ReferenceEquals(snapshot, form.CurrentSnapshot) && form.CurrentPageIndex == pageIndex,
                        "Preview/save queried or replaced displayed snapshot/page");
                    string path = dialog.Results.Last().SavedPath!;
                    var inspect = Stopwatch.StartNew(); ReportPdfTests.Inspect(path, snapshot); inspect.Stop();
                    using var pdf = PdfDocument.Open(path);
                    Check(pdf.NumberOfPages == exporter.PreviewPageCount, "Preview and saved page counts differ");
                    var warm = repeatedService.Order().ToArray();
                    matrix.Add(new
                    {
                        Report = snapshot.Definition.Identifier, snapshot.Title, Sources = Sources(id), RowMeaning = Meaning(id),
                        Sort = snapshot.Definition.SortDescription, snapshot.AppliedFilters, snapshot.FilterDescriptions,
                        snapshot.ReferenceTime, snapshot.LoadedAt, snapshot.TotalCount, IndependentExpectedRows = expected.Length,
                        ObservedGridRows = observedGridRows, DisplayPageSize = 50,
                        PdfRowsVerifiedByExactColumnValues = expected.Length, PdfColumns = snapshot.Columns.Select(c => new { c.Key, c.Header }),
                        PreviewPages = exporter.PreviewPageCount, PdfPages = pdf.NumberOfPages, PdfBytes = new FileInfo(path).Length,
                        exporter.PreviewImageBytes, exporter.ManagedBytesBefore, exporter.ManagedBytesAfter,
                        FirstServiceLoadMs = firstService, FirstGridReadyMs = firstGrid,
                        RepeatedServiceLoadMs = repeatedService, RepeatedGridReadyMs = repeatedGrid,
                        WarmServiceMedianMs = warm[1], WarmServiceMinMs = warm[0], WarmServiceMaxMs = warm[2],
                        LoadObservationsAboveThreeSeconds = repeatedService.Prepend(firstService).Count(ms => ms > 3000),
                        PreviewPreparationMs = exporter.PrepareMilliseconds, PdfSaveMs = exporter.SaveMilliseconds,
                        IndependentPdfInspectionMs = inspect.Elapsed.TotalMilliseconds,
                        PdfPath = path, Verification = "Passed: independent SQL + all grid cells + complete ordered PDF columns",
                        OwnerVisualReview = "All ten PDF appearances accepted by owner on 8 December 2026",
                        Limits = "Initial observation is not a forced cold cache; memory observations are not peak/retained allocations; UI paging is not export truncation."
                    });
                    Console.WriteLine($"{snapshot.Definition.Identifier}: {observedGridRows} rows; {pdf.NumberOfPages} pages; load {firstService:F1} ms; warm median {warm[1]:F1} ms; preview {exporter.PrepareMilliseconds:F1} ms; save {exporter.SaveMilliseconds:F1} ms");
                });
            await suite.Check("Acceptance matrix contains evidence for all ten mandatory reports", () => Check(matrix.Count == 10, "Some report evidence is missing; see failed checks"));
        }
        finally
        {
            File.WriteAllText(Path.Combine(suite.Directory, "acceptance-matrix.json"), JsonSerializer.Serialize(new
            {
                CapturedAtManila = DateTimeOffset.UtcNow.ToOffset(TimeSpan.FromHours(8)),
                RuntimeInformation.FrameworkDescription, RuntimeInformation.OSDescription, Environment.ProcessorCount, Environment.Is64BitProcess,
                Scope = "SELECT-only application data. First observation and three repeats. PDF parsing excluded from load/preview/save timings.",
                Reports = matrix
            }, new JsonSerializerOptions { WriteIndented = true }));
            await suite.Check("All ten application tables preserved through integration and benchmark", async () => Check(before.SequenceEqual(await FingerprintAllAsync(app)), "Application data changed"));
            await suite.Check("All original photograph bytes and paths preserved through integration", () => Check(photos.SequenceEqual(Directory.Exists(photoRoot) ? TicketReadTests.Manifest(photoRoot) : []), "Photos changed"));
        }
    }

    private static string[] Sources(ReportId id) => id switch
    {
        ReportId.R01 => ["Drivers", "LicenseTypes"], ReportId.R02 => ["Drivers", "GeographicLocations"], ReportId.R03 => ["Drivers"],
        ReportId.R04 or ReportId.R05 => ["Vehicles", "Drivers"], ReportId.R06 => ["AgencyPersonnel"],
        ReportId.R07 or ReportId.R08 => ["Violations"],
        _ => ["TicketViolations", "Tickets", "Drivers", "Vehicles", "AgencyPersonnel", "GeographicLocations"]
    };
    private static string Meaning(ReportId id) => id switch
    {
        ReportId.R01 or ReportId.R03 => "One driver", ReportId.R02 => "One distinct qualifying residential city/municipality code",
        ReportId.R04 or ReportId.R05 => "One vehicle", ReportId.R06 => "One agency personnel record",
        ReportId.R07 or ReportId.R08 => "One current catalog definition",
        _ => "One recorded charge of a non-deleted ticket; historical name and fine"
    };

    private sealed class MeasuredService(IReportService inner) : IReportService
    {
        internal int LoadCount; internal double LastLoadMilliseconds;
        public bool IsCurrent => inner.IsCurrent;
        public event EventHandler? SessionEnded { add => inner.SessionEnded += value; remove => inner.SessionEnded -= value; }
        public async Task<ReportResult<ReportSnapshot>> LoadAsync(ReportRequest request, CancellationToken token = default)
        {
            LoadCount++; var timer = Stopwatch.StartNew();
            try { return await inner.LoadAsync(request, token); } finally { LastLoadMilliseconds = timer.Elapsed.TotalMilliseconds; }
        }
        public Task<ReportResult<IReadOnlyList<ReportOption>>> OptionsAsync(ReportLookup lookup, CancellationToken token = default) => inner.OptionsAsync(lookup, token);
        public void Dispose() => inner.Dispose();
    }
    private sealed class MeasuredPdf(IReportPdfExportService inner) : IReportPdfExportService
    {
        internal double PrepareMilliseconds, SaveMilliseconds;
        internal int PreviewPageCount; internal long PreviewImageBytes, ManagedBytesBefore, ManagedBytesAfter;
        public bool IsCurrent => inner.IsCurrent;
        public async Task<ReportPdfPreviewResult> PreparePreviewAsync(ReportSnapshot snapshot, CancellationToken token = default)
        {
            ManagedBytesBefore = GC.GetTotalMemory(false); var timer = Stopwatch.StartNew();
            var result = await inner.PreparePreviewAsync(snapshot, token); timer.Stop(); PrepareMilliseconds = timer.Elapsed.TotalMilliseconds;
            ManagedBytesAfter = GC.GetTotalMemory(false); PreviewPageCount = result.Preview?.PageCount ?? 0; PreviewImageBytes = 0;
            if (result.Preview is { } preview)
                for (int i = 0; i < preview.PageCount; i++) { using var stream = preview.OpenPage(i); PreviewImageBytes += stream.Length; }
            return result;
        }
        public async Task<ReportPdfResult> ExportPreparedAsync(ReportPdfPreview preview, ReportPdfDestination destination, CancellationToken token = default)
        {
            var timer = Stopwatch.StartNew();
            try { return await inner.ExportPreparedAsync(preview, destination, token); } finally { SaveMilliseconds = timer.Elapsed.TotalMilliseconds; }
        }
        public Task<ReportPdfResult> ExportAsync(ReportSnapshot snapshot, ReportPdfDestination destination, CancellationToken token = default) => inner.ExportAsync(snapshot, destination, token);
        public void Dispose() => inner.Dispose();
    }

    // Called only from the separately approved rollback harness. Snapshot is already independently checked there.
    internal static Task FixtureGridPdf(Suite suite, ReportSnapshot snapshot, string label, Func<Task>? whilePreviewOpen = null)
        => TicketUiTests.InUiAsync(async () =>
        {
            var source = new FakeService { Load = (r, _) => Task.FromResult(new ReportResult<ReportSnapshot>(ReportLoadStatus.Success,
                r.ReportId == snapshot.ReportId ? snapshot : ReportPdfTests.Snapshot(r.ReportId, 0, r))) };
            using var pdf = new ReportPdfExportService(source.Session, new Logger());
            var dialog = new FixtureDialog(Path.Combine(suite.Directory, label + ".pdf"), whilePreviewOpen);
            using var form = new ReportsForm(source, pdf, dialog); form.Show(); await Ready(form); await Select(form, snapshot.ReportId);
            foreach (var (name, date) in new[] { ("FromDatePicker", snapshot.AppliedFilters.FromDate), ("ThroughDatePicker", snapshot.AppliedFilters.ToDate) })
            {
                var picker = V<DateTimePicker>(form, name);
                if (date.HasValue) picker.Value = date.Value.ToDateTime(TimeOnly.MinValue);
                picker.Checked = date.HasValue;
            }
            await form.LoadReportAsync();
            Check(ReferenceEquals(form.CurrentSnapshot, snapshot) && Cells(form, true) == snapshot.TotalCount, "Fixture grid changed snapshot or rows");
            int calls = source.Requests.Count; await form.ExportPdfAsync();
            Check(dialog.Result?.Success == true && source.Requests.Count == calls && ReferenceEquals(form.CurrentSnapshot, snapshot), "Fixture export lost snapshot or failed");
            Check(dialog.PreparedBytes!.SequenceEqual(File.ReadAllBytes(dialog.Result!.SavedPath!)), "Saved bytes differ from the PDF prepared before catalog change");
            ReportPdfTests.Inspect(dialog.Result.SavedPath!, snapshot);
            TicketUiTests.Capture(form, suite.Directory, label);
        });

    private sealed class FixtureDialog(string path, Func<Task>? whilePreviewOpen) : IReportExportDialog
    {
        internal byte[]? PreparedBytes; internal ReportPdfResult? Result;
        public async Task PreviewAsync(IWin32Window owner, ReportPdfPreview preview, Func<IWin32Window, CancellationToken, Task> save, CancellationToken token)
        {
            using var copy = new MemoryStream(); preview.CopyPdfTo(copy, token); PreparedBytes = copy.ToArray();
            if (whilePreviewOpen is not null) await whilePreviewOpen();
            await save(owner, token);
        }
        public ReportPdfDestination? Choose(IWin32Window owner, ReportSnapshot snapshot) => AtomicPdfFilePublisher.Capture(path);
        public void ShowResult(IWin32Window owner, ReportPdfResult result) => Result = result;
    }
}

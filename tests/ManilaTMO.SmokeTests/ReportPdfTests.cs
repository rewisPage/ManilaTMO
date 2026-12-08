using System.Diagnostics;
using System.Globalization;
using System.Text.RegularExpressions;
using ManilaTMO.WinForms.Infrastructure;
using ManilaTMO.WinForms.Models;
using ManilaTMO.WinForms.Services;
using UglyToad.PdfPig;
using UglyToad.PdfPig.DocumentLayoutAnalysis.TextExtractor;
using static ManilaTMO.SmokeTests.AuthenticationTests;

namespace ManilaTMO.SmokeTests;

internal static class ReportPdfTests
{
    internal static readonly DateTimeOffset Time = new(2026, 12, 7, 14, 23, 45, TimeSpan.FromHours(8));
    internal static void Check(bool condition, string message) { if (!condition) { Console.WriteLine(message); throw new InvalidOperationException(message); } }
    internal static string Compact(string text) => Regex.Replace(text.Normalize(), @"\s+", "").Replace("\u200B", "");
    internal static async Task<int> RunAsync(string[] args, string root)
    {
        string mode = args.SingleOrDefault() ?? "";
        if (mode is not ("--reports-pdf" or "--reports-pdf-ui" or "--reports-pdf-readonly-sql")) return 1;
        var directory = Path.Combine(root, "tmp", "p6-c", Guid.NewGuid().ToString("N")); Directory.CreateDirectory(directory);
        var suite = new Suite(directory, "report-pdf");
        try
        {
            if (mode == "--reports-pdf") { await Run(suite); await ReportPdfPreviewTests.Run(suite); }
            else await TicketUiTests.InUiAsync(() => mode == "--reports-pdf-ui" ? ReportPdfUiTests.Run(suite) : ReportPdfSqlTests.Run(suite, root));
        }
        catch (Exception e) { suite.Fail("PDF infrastructure", e); }
        return suite.Finish();
    }
    internal static ReportSnapshot Snapshot(ReportId id, int count = 3, ReportRequest? request = null)
    {
        IEnumerable<ReportRow> rows = Enumerable.Range(1, count).Select(i => Row(id, i));
        return new(ReportService.Normalize(request ?? new(id))!, rows, Time.AddHours(-1), Time.AddMinutes(-5));
    }
    internal static ReportRow Row(ReportId id, int i) => id switch
    {
        ReportId.R01 => new DriverAgeReportRow(i, $"A00-00-{i:000000}", $"Niño Peñaflor {i:0000}", "Professional", new(1984, 12, 7), 42, i % 2 == 1),
        ReportId.R02 => new MunicipalityReportRow($"00{i:00000000}", $"City of Manila {i:0000}", null, "National Capital Region"),
        ReportId.R03 => new DriverGenderReportRow(i, "Female", $"A00-00-{i:000000}", $"María Peña {i:0000}", true),
        ReportId.R04 or ReportId.R05 => new VehicleReportRow(i, "Midnight Blue", $"AA{i:00000}", "Passenger Car", "Mitsubishi", $"A00-00-{i:000000}", $"Registered Owner {i:0000}", true),
        ReportId.R06 => new PersonnelReportRow(i, $"PER-{i:000000}", $"Dela Cruz {i:0000}", "Niña", null, null, true),
        ReportId.R07 or ReportId.R08 => new ViolationReportRow(i, $"CAT-{i:000000}", $"Disregarding traffic signs {i:0000}", "Failure to follow a posted regulatory sign at the intersection; demonstration definition. Niño / Peña / ₱.", "Traffic regulation", 1234.56m + i, true),
        _ => new DriverViolationReportRow(i, (i + 1) / 2, new(2026, 11, 23, 16, 45, 59), $"TKT-{i:000000}", i,
            $"Recorded violation {i:000000}", 234.56m + i, "Barangay 001", "Padre Burgos Avenue / near City Hall",
            "A00-00-000001", "Niño Peñaflor", "AA00001", "PER-000001", "María Dela Cruz")
    };
    internal static string Write(Suite suite, ReportSnapshot snapshot, string? name = null)
    {
        string path = Path.Combine(suite.Directory, (name ?? snapshot.Definition.Identifier) + ".pdf");
        using var stream = File.Create(path); ReportPdfDocument.Render(snapshot, Time, stream, default); return path;
    }
    internal static void Inspect(string path, ReportSnapshot snapshot, bool allValues = true)
    {
        using var pdf = PdfDocument.Open(path);
        Check(pdf.NumberOfPages > 0, "Readable PDF pages required");
        string text = Compact(string.Join("\n", pdf.GetPages().Select(p => ContentOrderTextExtractor.GetText(p))));
        Check(text.Contains(Compact(snapshot.Title)), "Exact title missing");
        Check(text.Contains(Compact("All " + snapshot.TotalCount.ToString("N0", CultureInfo.InvariantCulture) + " matching rows")), "Snapshot count missing");
        foreach (string filter in snapshot.FilterDescriptions) Check(text.Contains(Compact(filter)), "Missing applied filter: " + filter);
        foreach (var page in pdf.GetPages())
        {
            string pageText = Compact(ContentOrderTextExtractor.GetText(page));
            Check(pageText.Contains("MANILA-TMO") && pageText.Contains(Compact(snapshot.Title)), "Shared heading missing from page");
            Check(pageText.Contains("GENERATEDINMANILA") && pageText.Contains("UTC+08:00"), "Manila timestamp missing");
            Check(pageText.Contains($"Page{page.Number}of{pdf.NumberOfPages}"), "Page numbering wrong");
            Check(page.NumberOfImages > 0, "Existing logo missing from page");
            Check(Math.Abs(Math.Min(page.Width, page.Height) - 595.28) < 2 && Math.Abs(Math.Max(page.Width, page.Height) - 841.89) < 2, "A4 dimensions wrong");
            foreach (var column in snapshot.Columns) Check(pageText.Contains(Compact(column.Header)), "Repeated column heading missing: " + column.Key);
            foreach (var letter in page.Letters.Where(l => !string.IsNullOrWhiteSpace(l.Value)))
                Check(letter.BoundingBox.Left >= 28 && letter.BoundingBox.Right <= page.Width - 28
                    && letter.BoundingBox.Bottom >= 28 && letter.BoundingBox.Top <= page.Height - 28, "Text outside printable margins");
        }
        if (snapshot.TotalCount == 0) Check(text.Contains("Nomatchingrecordsfortheappliedfilters."), "Empty message missing");
        if (allValues)
            if (snapshot.TotalCount > 0)
            {
                var actual = ReadTableColumns(pdf, snapshot);
                for (int col = 0; col < snapshot.Columns.Count; col++)
                {
                    string expected = Compact(string.Concat(snapshot.Rows.Select(snapshot.Columns[col].FormatValue)));
                    Check(actual[col] == expected, "PDF column values/count/order differ: " + snapshot.Columns[col].Key);
                }
            }
    }
    // Recover each physical column from its header positions, then join its cells across pages.
    // This handles a continued cell interrupted by repeated headers/other columns in whole-page text.
    private static string[] ReadTableColumns(PdfDocument pdf, ReportSnapshot snapshot)
    {
        var result = Enumerable.Range(0, snapshot.Columns.Count).Select(_ => new System.Text.StringBuilder()).ToArray();
        string heading = Compact(string.Concat(snapshot.Columns.Select(c => c.Header)));
        foreach (var page in pdf.GetPages())
        {
            var characters = page.Letters.SelectMany(letter => Compact(letter.Value).Select(character => (character, letter))).ToArray();
            string raw = new(characters.Select(c => c.character).ToArray()); int start = raw.IndexOf(heading, StringComparison.Ordinal);
            Check(start >= 0, "PDF stream has no ordered table headings");
            var header = characters.Skip(start).Take(heading.Length).Select(c => c.letter).ToArray();
            double bodyTop = header.Min(l => l.BoundingBox.Bottom) - 4;
            double[] boundaries = new double[snapshot.Columns.Count + 1]; int offset = start;
            for (int col = 0; col < snapshot.Columns.Count; col++)
            {
                int length = Compact(snapshot.Columns[col].Header).Length;
                boundaries[col] = characters.Skip(offset).Take(length).Min(c => c.letter.StartBaseLine.X) - 5.1;
                offset += length;
            }
            boundaries[^1] = page.Width - 30;
            foreach (var letter in page.Letters.Where(l => l.BoundingBox.Top < bodyTop && l.BoundingBox.Bottom > 55))
            {
                double x = (letter.BoundingBox.Left + letter.BoundingBox.Right) / 2;
                int col = Enumerable.Range(0, snapshot.Columns.Count).Single(c => x >= boundaries[c] && x < boundaries[c + 1]);
                result[col].Append(letter.Value);
            }
        }
        return result.Select(s => Compact(s.ToString())).ToArray();
    }
    private static async Task Run(Suite suite)
    {
        foreach (var id in Enum.GetValues<ReportId>())
            await suite.Check(id + " readable PDF: shared logo header, exact columns/values, filters, formatting and A4 bounds", () =>
            {
                var snapshot = Snapshot(id); string path = Write(suite, snapshot); Inspect(path, snapshot);
            });
        await suite.Check("All ten empty reports remain valid with columns, logo and explicit empty message", () =>
        {
            foreach (var id in Enum.GetValues<ReportId>()) { var s = Snapshot(id, 0); Inspect(Write(suite, s, id + "-empty"), s); }
        });
        await suite.Check("2,003 charge rows exported in exact order across pages with no duplicates or 50-row cap", () =>
        {
            var s = Snapshot(ReportId.R09, 2003); var timer = Stopwatch.StartNew(); string path = Write(suite, s, "R09-2003");
            Inspect(path, s); using var pdf = PdfDocument.Open(path);
            string text = Compact(string.Join("", pdf.GetPages().Select(p => ContentOrderTextExtractor.GetText(p))));
            var actual = Regex.Matches(text, @"TKT-\d{6}").Select(m => m.Value).ToArray();
            Check(actual.SequenceEqual(s.Rows.Cast<DriverViolationReportRow>().Select(r => r.TicketNumber)), "Lost, duplicated or reordered charge rows");
            Check(pdf.NumberOfPages > 2, "Scale report must span pages");
            File.WriteAllText(Path.Combine(suite.Directory, "scale.txt"), $"Rows: {s.TotalCount}; pages: {pdf.NumberOfPages}; generation and inspection ms: {timer.ElapsedMilliseconds}");
        });
        await suite.Check("Long wrapped descriptions and unbroken tokens flow across pages without dropping text", () =>
        {
            var row = (ViolationReportRow)Row(ReportId.R07, 1);
            string description = string.Join(" ", Enumerable.Range(1, 700).Select(i => $"term{i:0000}")) + " " + new string('X', 600) + " END-OF-DESCRIPTION";
            var s = new ReportSnapshot(ReportService.Normalize(new(ReportId.R07))!, [row with { Description = description }], Time, Time);
            string path = Write(suite, s, "R07-long"); Inspect(path, s);
            using var pdf = PdfDocument.Open(path); string text = Compact(string.Join("", pdf.GetPages().Select(p => ContentOrderTextExtractor.GetText(p))));
            Check(pdf.NumberOfPages > 1 && text.Contains("END-OF-DESCRIPTION"), "Long content truncated");
            Check(Regex.Matches(text, @"term\d{4}").Select(m => m.Value).SequenceEqual(Enumerable.Range(1, 700).Select(i => $"term{i:0000}")), "Long row lost/repeated terms");
        });
        await suite.Check("Ordinary multi-line catalog entries stay together with their IDs, names and full descriptions", () =>
        {
            var rows = Enumerable.Range(1, 18).Select(i => ((ViolationReportRow)Row(ReportId.R07, i)) with
            { Description = $"DESCSTART{i:0000} " + string.Join(" ", Enumerable.Repeat("Complete demonstration details for this particular violation.", 9)) + $" DESCEND{i:0000}" }).ToArray();
            var s = new ReportSnapshot(ReportService.Normalize(new(ReportId.R07))!, rows, Time, Time);
            string path = Write(suite, s, "R07-whole-entries"); Inspect(path, s);
            using var pdf = PdfDocument.Open(path);
            var pages = pdf.GetPages().Select(p => Compact(ContentOrderTextExtractor.GetText(p))).ToArray();
            for (int i = 1; i <= rows.Length; i++)
            {
                var matches = pages.Where(p => p.Contains($"CAT-{i:000000}")).ToArray();
                Check(matches.Length == 1 && matches[0].Contains($"DESCSTART{i:0000}") && matches[0].Contains($"DESCEND{i:0000}")
                    && matches[0].Contains(Compact(rows[i - 1].ViolationName)), "Ordinary row split into independently paged cells");
            }
        });
        await suite.Check("Exact-driver/location filters and recorded historical fine survive catalog differences", () =>
        {
            var request = new ReportRequest(ReportId.R10, DriverId: 1, BarangayId: 1, Street: "Padre Burgos", FromDate: new(2026, 11, 1), ToDate: new(2026, 11, 30));
            var s = Snapshot(ReportId.R10, 2, request).WithDriver(new(1, "A00-00-000001", "Niño Peñaflor")).WithBarangayLabel(new("1", "Barangay 001"));
            Inspect(Write(suite, s, "R10-driver"), s);
            using var pdf = PdfDocument.Open(Path.Combine(suite.Directory, "R10-driver.pdf"));
            string text = Compact(string.Join("", pdf.GetPages().Select(p => ContentOrderTextExtractor.GetText(p))));
            Check(text.Contains("PHP235.56") && !text.Contains("PHP1,235.56"), "Recorded fine replaced by current catalog fine");
        });
        await FileCases(suite);
    }
    internal sealed class Logger : IExceptionLogger
    {
        internal readonly List<Exception> Errors = [];
        public string LogDirectory => "test";
        public bool TryLog(Exception exception, string context) { lock (Errors) Errors.Add(exception); return true; }
    }
    private static async Task FileCases(Suite suite)
    {
        var s = Snapshot(ReportId.R01); var session = PersonnelTests.Session(); var logger = new Logger();
        using var service = new ReportPdfExportService(session, logger);
        string PathFor(string name) => Path.Combine(suite.Directory, name + ".pdf");
        await suite.Check("New file and explicitly confirmed replacement publish valid PDFs atomically", async () =>
        {
            string path = PathFor("atomic"); var result = await service.ExportAsync(s, AtomicPdfFilePublisher.Capture(path)); Check(result.Success, result.Message); Inspect(path, s);
            var replacement = Snapshot(ReportId.R02); result = await service.ExportAsync(replacement, AtomicPdfFilePublisher.Capture(path));
            if (!result.Success) Console.WriteLine(logger.Errors.LastOrDefault()?.Message);
            Check(result.Success, result.Message); Inspect(path, replacement);
            Check(!Directory.GetFiles(suite.Directory, "*.partial").Any(), "Temporary output left after success");
        });
        await suite.Check("Changed destination and unconfirmed existing file are preserved", async () =>
        {
            string path = PathFor("changed"); var destination = AtomicPdfFilePublisher.Capture(path); File.WriteAllText(path, "OWNER FILE");
            Check(!(await service.ExportAsync(s, destination)).Success && File.ReadAllText(path) == "OWNER FILE", "Unconfirmed file overwritten");
            destination = AtomicPdfFilePublisher.Capture(path); File.WriteAllText(path, "NEW OWNER FILE");
            Check(!(await service.ExportAsync(s, destination)).Success && File.ReadAllText(path) == "NEW OWNER FILE", "Changed file overwritten");
        });
        await suite.Check("Real Windows locked destination and invalid extension fail safely", async () =>
        {
            string path = PathFor("locked"); File.WriteAllText(path, "KEEP"); var destination = AtomicPdfFilePublisher.Capture(path);
            using (var held = new FileStream(path, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
                Check((await service.ExportAsync(s, destination)).Status == ReportPdfStatus.Failed, "Locked destination succeeded");
            Check(File.ReadAllText(path) == "KEEP", "Locked file damaged");
            try { AtomicPdfFilePublisher.Capture(Path.Combine(suite.Directory, "invalid.txt")); throw new Exception("Extension accepted"); } catch (ArgumentException) { }
            try { AtomicPdfFilePublisher.Capture(Path.Combine(suite.Directory, "missing-folder", "a.pdf")); throw new Exception("Missing folder accepted"); } catch (DirectoryNotFoundException) { }
        });
        await suite.Check("Rendering/permissions/publication failures preserve existing file and clean partial output", async () =>
        {
            foreach (int failure in Enumerable.Range(0, 3))
            {
                string path = PathFor("failed-" + failure); File.WriteAllText(path, "KEEP");
                var files = new FaultFiles { DenyCreate = failure == 1, FailPublish = failure == 2 };
                using var exporter = new ReportPdfExportService(session, logger, files, (snapshot, time, stream, token) =>
                { if (failure == 0) { stream.Write("%PDF-partial"u8); throw new Exception("SENSITIVE DRIVER NAME"); } ReportPdfDocument.Render(snapshot, time, stream, token); });
                Check(!(await exporter.ExportAsync(s, AtomicPdfFilePublisher.Capture(path))).Success && File.ReadAllText(path) == "KEEP", "Failure replaced existing data");
                Check(!Directory.GetFiles(suite.Directory, "*.partial").Any(), "Partial output leaked");
            }
            Check(logger.Errors.All(e => !e.ToString().Contains("SENSITIVE DRIVER NAME")), "PII leaked to diagnostic logger");
        });
        await suite.Check("Real read-only destination preserves the original PDF and supports retry after permission repair", async () =>
        {
            string path = PathFor("read-only"); File.WriteAllText(path, "KEEP READONLY"); var destination = AtomicPdfFilePublisher.Capture(path);
            File.SetAttributes(path, FileAttributes.ReadOnly);
            try { Check(!(await service.ExportAsync(s, destination)).Success && File.ReadAllText(path) == "KEEP READONLY", "Read-only file overwritten"); }
            finally { File.SetAttributes(path, FileAttributes.Normal); }
            var result = await service.ExportAsync(s, destination); Check(result.Success, result.Message); Inspect(path, s);
        });
        await suite.Check("Destination changed during rendering is not replaced; unsupported glyphs and pre-cancellation publish nothing", async () =>
        {
            string path = PathFor("race"); File.WriteAllText(path, "ORIGINAL"); var destination = AtomicPdfFilePublisher.Capture(path);
            using var racing = new ReportPdfExportService(session, logger, new(), (snapshot, time, stream, token) =>
            { ReportPdfDocument.Render(snapshot, time, stream, token); File.WriteAllText(path, "CHANGED DURING EXPORT"); });
            Check(!(await racing.ExportAsync(s, destination)).Success && File.ReadAllText(path) == "CHANGED DURING EXPORT", "Concurrent modification lost");
            var glyphRow = (ViolationReportRow)Row(ReportId.R07, 1);
            var missingGlyph = new ReportSnapshot(ReportService.Normalize(new(ReportId.R07))!, [glyphRow with { Description = "Unsupported CJK: 道路" }], Time, Time);
            string glyphPath = PathFor("missing-glyph");
            Check(!(await service.ExportAsync(missingGlyph, AtomicPdfFilePublisher.Capture(glyphPath))).Success && !File.Exists(glyphPath), "Missing glyph silently published");
            using var cancelled = new CancellationTokenSource(); cancelled.Cancel(); string cancelledPath = PathFor("pre-cancel");
            Check((await service.ExportAsync(s, AtomicPdfFilePublisher.Capture(cancelledPath), cancelled.Token)).Status == ReportPdfStatus.Cancelled && !File.Exists(cancelledPath), "Pre-cancel published");
        });
        await suite.Check("Cleanup failure is explicitly reported without deleting unrelated files", async () =>
        {
            var files = new FaultFiles { FailCleanup = true }; string path = PathFor("cleanup");
            using var exporter = new ReportPdfExportService(session, logger, files, (_, _, stream, _) => { stream.Write("%PDF-"u8); throw new IOException(); });
            var result = await exporter.ExportAsync(s, AtomicPdfFilePublisher.Capture(path));
            Check(!result.Success && result.Message.Contains("cleanup failed") && !File.Exists(path), "Cleanup failure concealed");
            Check(files.Owned is not null && File.Exists(files.Owned), "Expected owned temporary evidence"); File.Delete(files.Owned!);
        });
        foreach (bool logout in new[] { false, true })
            await suite.Check((logout ? "Logout" : "Cancel") + " during native-style delayed rendering prevents publication and duplicate submission", async () =>
            {
                var local = PersonnelTests.Session(); using var started = new ManualResetEventSlim(); using var release = new ManualResetEventSlim(); using var cancellation = new CancellationTokenSource();
                using var exporter = new ReportPdfExportService(local, logger, new(), (snapshot, time, stream, token) =>
                { started.Set(); Check(release.Wait(15000), "Test release timeout"); ReportPdfDocument.Render(snapshot, time, stream, default); });
                string path = PathFor("cancel-" + logout); var destination = AtomicPdfFilePublisher.Capture(path);
                var task = exporter.ExportAsync(s, destination, cancellation.Token); Check(started.Wait(10000), "Renderer did not start");
                try
                {
                    Check((await exporter.ExportAsync(s, destination)).Status == ReportPdfStatus.Busy, "Duplicate export admitted");
                    if (logout) local.Clear(); else cancellation.Cancel();
                }
                finally { release.Set(); }
                var result = await task; Check(result.Status == (logout ? ReportPdfStatus.SessionEnded : ReportPdfStatus.Cancelled) && !File.Exists(path), "Cancelled export published");
            });
        await suite.Check("Publication admitted before logout may finish; later exports are denied", async () =>
        {
            var local = PersonnelTests.Session(); var files = new FaultFiles { BeforePublish = local.Clear };
            using var exporter = new ReportPdfExportService(local, logger, files, ReportPdfDocument.Render);
            string path = PathFor("admitted"); Check((await exporter.ExportAsync(s, AtomicPdfFilePublisher.Capture(path))).Success, "Admitted commit failed"); Inspect(path, s);
            Check((await exporter.ExportAsync(s, AtomicPdfFilePublisher.Capture(PathFor("after-logout")))).Status == ReportPdfStatus.SessionEnded, "Ended identity reused");
        });
    }
    private sealed class FaultFiles : AtomicPdfFilePublisher
    {
        internal bool DenyCreate, FailPublish, FailCleanup;
        internal string? Owned;
        internal Action? BeforePublish;
        internal override FileStream CreateTemporary(string destination, out string path)
        {
            if (DenyCreate) throw new UnauthorizedAccessException();
            var stream = base.CreateTemporary(destination, out path); Owned = path; return stream;
        }
        internal override void Publish(string temporary, ReportPdfDestination destination)
        { BeforePublish?.Invoke(); if (FailPublish) throw new IOException(); base.Publish(temporary, destination); }
        internal override void Cleanup(string path) { if (FailCleanup) throw new IOException(); base.Cleanup(path); }
    }
}

using ManilaTMO.WinForms.Forms;
using ManilaTMO.WinForms.Models;
using ManilaTMO.WinForms.Services;
using UglyToad.PdfPig;
using static ManilaTMO.SmokeTests.AuthenticationTests;
using static ManilaTMO.SmokeTests.ReportPdfTests;
using static ManilaTMO.SmokeTests.ReportUiTests;
using static ManilaTMO.SmokeTests.TicketUiTests;
using FakeService = ManilaTMO.SmokeTests.ReportUiTests.FakeService;

namespace ManilaTMO.SmokeTests;

internal static class ReportPdfPreviewTests
{
    internal static async Task Run(Suite suite)
    {
        await suite.Check("All ten previews have matching PDF pages; repeated saves copy identical bytes without rendering again", async () =>
        {
            int renders = 0, clocks = 0;
            using var exporter = new ReportPdfExportService(PersonnelTests.Session(), new Logger(), new(), (s, t, o, c) =>
            { renders++; ReportPdfDocument.Render(s, t, o, c); }, () => { clocks++; return Time; });
            foreach (var id in Enum.GetValues<ReportId>())
            {
                var snapshot = Snapshot(id, id == ReportId.R07 ? 24 : id == ReportId.R02 ? 0 : 3);
                var result = await exporter.PreparePreviewAsync(snapshot);
                using var preview = result.Preview;
                Check(result.Result.Success && preview is not null, result.Result.Message);
                int rendered = renders, times = clocks;
                string path = Path.Combine(suite.Directory, $"preview-{id}.pdf"), copy = Path.Combine(suite.Directory, $"preview-{id}-copy.pdf");
                Check((await exporter.ExportPreparedAsync(preview!, AtomicPdfFilePublisher.Capture(path))).Success, "Preview save failed");
                Check((await exporter.ExportPreparedAsync(preview!, AtomicPdfFilePublisher.Capture(copy))).Success, "Preview second save failed");
                Check(File.ReadAllBytes(path).SequenceEqual(File.ReadAllBytes(copy)) && renders == rendered && clocks == times, "Save re-rendered preview");
                Inspect(path, snapshot);
                using var pdf = PdfDocument.Open(path);
                Check(preview!.PageCount == pdf.NumberOfPages, "Preview and PDF pagination differ");
                for (int page = 0; page < preview.PageCount; page++)
                {
                    using var stream = preview.OpenPage(page); using var image = Image.FromStream(stream);
                    var pdfPage = pdf.GetPage(page + 1);
                    Check(Math.Abs((double)image.Width / image.Height - pdfPage.Width / pdfPage.Height) < 0.003, "Preview orientation/ratio differs");
                    if (page == 0 || page == preview.PageCount - 1)
                        image.Save(Path.Combine(suite.Directory, $"preview-{id}-page-{page + 1}.png"));
                }
            }
            Check(renders == 10 && clocks == 10, "Preparation must freeze one PDF and timestamp");
        });
        await suite.Check("Preview failure/cancellation create no files; ended, foreign and disposed previews cannot be saved", async () =>
        {
            int files = Directory.GetFiles(suite.Directory).Length;
            using var broken = new ReportPdfExportService(PersonnelTests.Session(), new Logger(), new(), (_, _, _, _) => throw new InvalidOperationException("synthetic"));
            Check((await broken.PreparePreviewAsync(Snapshot(ReportId.R01))).Result.Status == ReportPdfStatus.Failed, "Render failure escaped");
            var session = PersonnelTests.Session(); using var exporter = new ReportPdfExportService(session, new Logger());
            Check((await exporter.PreparePreviewAsync(Snapshot(ReportId.R01), new CancellationToken(true))).Result.Status == ReportPdfStatus.Cancelled, "Precancel rendered");
            using var preview = (await exporter.PreparePreviewAsync(Snapshot(ReportId.R01))).Preview!;
            var destination = AtomicPdfFilePublisher.Capture(Path.Combine(suite.Directory, "forbidden-preview.pdf"));
            Check(!(await broken.ExportPreparedAsync(preview, destination)).Success, "Foreign preview saved");
            preview.Dispose(); Check(!(await exporter.ExportPreparedAsync(preview, destination)).Success, "Disposed preview saved");
            using var ended = (await exporter.PreparePreviewAsync(Snapshot(ReportId.R01))).Preview!;
            session.Clear(); Check((await exporter.ExportPreparedAsync(ended, destination)).Status == ReportPdfStatus.SessionEnded, "Ended preview saved");
            Check(files == Directory.GetFiles(suite.Directory).Length, "Unsuccessful preview left files");
        });
    }

    private sealed class NativePreviewDialog(string directory) : IReportExportDialog
    {
        internal int Choices;
        internal bool CancelSave, FailSave;
        internal readonly List<ReportPdfResult> Results = [];
        public Task PreviewAsync(IWin32Window owner, ReportPdfPreview preview, Func<IWin32Window, CancellationToken, Task> save, CancellationToken token)
            => new ReportExportDialog().PreviewAsync(owner, preview, save, token);
        public ReportPdfDestination? Choose(IWin32Window owner, ReportSnapshot snapshot)
        {
            Choices++;
            if (CancelSave) return null;
            if (FailSave) return new(Path.Combine(directory, "does-not-exist", "preview.pdf"), null);
            return AtomicPdfFilePublisher.Capture(Path.Combine(directory, $"native-preview-{Choices}.pdf"));
        }
        public void ShowResult(IWin32Window owner, ReportPdfResult result) => Results.Add(result);
    }

    internal static async Task RunUi(Suite suite)
    {
        await suite.Check("Native preview navigates/zooms, keeps cancelled/failed saves open, retries and saves reviewed PDF", async () =>
        {
            var source = new FakeService { Load = (r, _) => Task.FromResult(new ReportResult<ReportSnapshot>(ReportLoadStatus.Success, Snapshot(r.ReportId, 35, r))) };
            var dialogs = new NativePreviewDialog(suite.Directory) { CancelSave = true };
            using var form = new ReportsForm(source, new ReportPdfExportService(source.Session, new Logger()), dialogs);
            form.Show(); await Ready(form); var snapshot = form.CurrentSnapshot!; int calls = source.Requests.Count;
            var task = form.ExportPdfAsync();
            await Until(() => Application.OpenForms.OfType<ReportPdfPreviewForm>().Any());
            var preview = Application.OpenForms.OfType<ReportPdfPreviewForm>().Single();
            try
            {
                await Until(() => C<PictureBox>(preview, "PageImage").Image is not null);
                var number = C<NumericUpDown>(preview, "PageNumber");
                Check(number.Maximum > 1 && !C<Button>(preview, "PreviousPage").Enabled, "First page state wrong");
                Click(preview, "NextPage"); Check(number.Value == 2, "Next page failed");
                number.Value = number.Maximum; Check(!C<Button>(preview, "NextPage").Enabled, "Last page state wrong");
                Click(preview, "PreviousPage"); Check(number.Value == number.Maximum - 1, "Previous page failed"); number.Value = 1;
                Capture(preview, suite.Directory, "native-preview-portrait");
                var zoom = C<ComboBox>(preview, "Zoom"); zoom.SelectedIndex = 4;
                Check(C<PictureBox>(preview, "PageImage").Height > preview.ClientSize.Height, "Zoom did not enlarge page");
                zoom.SelectedIndex = 1; preview.Size = preview.MinimumSize; await Task.Delay(60);
                Check(!((ScrollableControl)C<PictureBox>(preview, "PageImage").Parent!).HorizontalScroll.Visible, "Fit width left a horizontal scrollbar");
                foreach (string name in new[] { "SavePdf", "ClosePreview", "PreviousPage", "NextPage", "PageNumber", "Zoom" })
                { var control = C<Control>(preview, name); Check(control.Parent!.ClientRectangle.Contains(control.Bounds), name + " clipped at minimum size"); }
                Capture(preview, suite.Directory, "native-preview-minimum");
                Click(preview, "SavePdf"); await Until(() => C<Button>(preview, "SavePdf").Enabled);
                Check(dialogs.Choices == 1 && dialogs.Results.Count == 0 && preview.Visible, "Cancelled save closed preview");
                dialogs.CancelSave = false; dialogs.FailSave = true; Click(preview, "SavePdf"); await Until(() => dialogs.Results.Count == 1);
                Check(!dialogs.Results[0].Success && preview.Visible, "Failed save closed preview");
                dialogs.FailSave = false; Click(preview, "SavePdf"); await Until(() => dialogs.Results.Count == 2);
                Check(dialogs.Results[1].Success && preview.Visible, "Save failed or removed preview"); Inspect(dialogs.Results[1].SavedPath!, snapshot);
                Check(source.Requests.Count == calls && ReferenceEquals(snapshot, form.CurrentSnapshot), "Preview reloaded report");
            }
            finally { preview.Close(); }
            await task; Check(form.CanExport, "Preview close did not restore report controls");
            await Select(form, ReportId.R09);
            task = form.ExportPdfAsync(); await Until(() => Application.OpenForms.OfType<ReportPdfPreviewForm>().Any());
            preview = Application.OpenForms.OfType<ReportPdfPreviewForm>().Single();
            try
            {
                await Until(() => C<PictureBox>(preview, "PageImage").Image is not null);
                Capture(preview, suite.Directory, "native-preview-landscape");
                C<NumericUpDown>(preview, "PageNumber").Value = C<NumericUpDown>(preview, "PageNumber").Maximum;
                Capture(preview, suite.Directory, "native-preview-last-page");
            }
            finally { preview.Close(); }
            await task;
        });
        await suite.Check("Native preview close, owner close and logout dispose preview without choosing a path or publishing", async () =>
        {
            foreach (int scenario in Enumerable.Range(0, 3))
            {
                var source = new FakeService(); var dialogs = new NativePreviewDialog(suite.Directory);
                using var form = new ReportsForm(source, new ReportPdfExportService(source.Session, new Logger()), dialogs);
                form.Show(); await Ready(form); int files = Directory.GetFiles(suite.Directory).Length;
                var task = form.ExportPdfAsync(); await Until(() => Application.OpenForms.OfType<ReportPdfPreviewForm>().Any());
                var preview = Application.OpenForms.OfType<ReportPdfPreviewForm>().Single();
                if (scenario == 0) Click(preview, "ClosePreview");
                else if (scenario == 1) form.Close(); else source.Session.Clear();
                await task;
                Check(preview.IsDisposed && dialogs.Choices == 0 && dialogs.Results.Count == 0 && files == Directory.GetFiles(suite.Directory).Length, "Preview lifecycle published or leaked window");
            }
        });
        await suite.Check("Native preview close/logout during pending save cancels before publication and releases the window", async () =>
        {
            foreach (bool logout in new[] { false, true })
            {
                using var entered = new ManualResetEventSlim(); using var release = new ManualResetEventSlim();
                var source = new FakeService(); var dialogs = new NativePreviewDialog(suite.Directory);
                using var exporter = new ReportPdfExportService(source.Session, new Logger(), new DelayedFiles(entered, release), ReportPdfDocument.Render);
                using var form = new ReportsForm(source, exporter, dialogs); form.Show(); await Ready(form);
                int files = Directory.GetFiles(suite.Directory).Length;
                var task = form.ExportPdfAsync(); await Until(() => Application.OpenForms.OfType<ReportPdfPreviewForm>().Any());
                var preview = Application.OpenForms.OfType<ReportPdfPreviewForm>().Single();
                try
                {
                    Click(preview, "SavePdf"); await Until(() => entered.IsSet);
                    if (logout) source.Session.Clear(); else Click(preview, "ClosePreview");
                }
                finally { release.Set(); }
                await task;
                Check(preview.IsDisposed && dialogs.Results.Count == 0 && files == Directory.GetFiles(suite.Directory).Length,
                    "Cancelled save published a file, notification or leaked preview");
            }
        });
    }

    private sealed class DelayedFiles(ManualResetEventSlim entered, ManualResetEventSlim release) : AtomicPdfFilePublisher
    {
        internal override FileStream CreateTemporary(string destination, out string path)
        {
            entered.Set(); Check(release.Wait(15000), "Delayed save release timeout");
            return base.CreateTemporary(destination, out path);
        }
    }
}

using ManilaTMO.WinForms.Forms;
using ManilaTMO.WinForms.Models;
using ManilaTMO.WinForms.Services;
using static ManilaTMO.SmokeTests.AuthenticationTests;
using static ManilaTMO.SmokeTests.TicketUiTests;
using static ManilaTMO.SmokeTests.ReportUiTests;
using static ManilaTMO.SmokeTests.ReportPdfTests;
using FakeService = ManilaTMO.SmokeTests.ReportUiTests.FakeService;
using System.Runtime.InteropServices;
using System.Text;

namespace ManilaTMO.SmokeTests;

internal static class ReportPdfUiTests
{
    internal sealed class Dialog(string directory) : IReportExportDialog
    {
        internal bool Cancel;
        internal Action? DuringChoose;
        internal int Choices;
        internal readonly List<ReportPdfResult> Results = [];
        internal int Previews;
        internal bool ClosePreview;
        public async Task PreviewAsync(IWin32Window owner, ReportPdfPreview preview, Func<IWin32Window, CancellationToken, Task> save, CancellationToken token)
        {
            Previews++;
            Check(preview.PageCount > 0 && ReferenceEquals(preview.Snapshot, ((ReportsForm)owner).CurrentSnapshot), "Preview lost current snapshot");
            if (!ClosePreview) await save(owner, token);
        }
        public ReportPdfDestination? Choose(IWin32Window owner, ReportSnapshot snapshot)
        {
            Choices++; DuringChoose?.Invoke();
            return Cancel ? null : AtomicPdfFilePublisher.Capture(Path.Combine(directory, $"UI-{snapshot.ReportId}-{Choices}.pdf"));
        }
        public void ShowResult(IWin32Window owner, ReportPdfResult result) => Results.Add(result);
    }
    internal static async Task Run(Suite suite)
    {
        await ReportPdfPreviewTests.RunUi(suite);
        await suite.Check("Closing a prepared preview opens no Save dialog and writes no file", async () =>
        {
            var source = new FakeService(); var dialog = new Dialog(suite.Directory) { ClosePreview = true };
            using var form = new ReportsForm(source, new ReportPdfExportService(source.Session, new Logger()), dialog);
            form.Show(); await Ready(form); int files = Directory.GetFiles(suite.Directory).Length, calls = source.Requests.Count;
            var snapshot = form.CurrentSnapshot; await form.ExportPdfAsync();
            Check(dialog.Previews == 1 && dialog.Choices == 0 && dialog.Results.Count == 0 && files == Directory.GetFiles(suite.Directory).Length,
                "Preview close selected a destination or wrote a file");
            Check(ReferenceEquals(snapshot, form.CurrentSnapshot) && source.Requests.Count == calls && form.CanExport, "Preview close changed report");
        });
        await suite.Check("Native Windows SaveFileDialog cancellation returns no destination and creates no files", () =>
        {
            using var owner = new Form(); owner.Show(); bool found = false; int attempts = 0;
            using var timer = new System.Windows.Forms.Timer { Interval = 150 };
            uint thread = GetCurrentThreadId(); int files = Directory.GetFiles(suite.Directory).Length;
            timer.Tick += (_, _) =>
            {
                attempts++;
                EnumThreadWindows(thread, (handle, _) =>
                {
                    var caption = new StringBuilder(256); GetWindowText(handle, caption, caption.Capacity);
                    if (caption.ToString().StartsWith("Export R-01 - all", StringComparison.Ordinal))
                    { found = true; PostMessage(handle, 0x0010, IntPtr.Zero, IntPtr.Zero); }
                    return true;
                }, IntPtr.Zero);
                if (attempts > 60) { timer.Stop(); owner.Close(); }
            };
            timer.Start(); var destination = new ReportExportDialog().Choose(owner, Snapshot(ReportId.R01)); timer.Stop();
            Check(found && destination is null && Directory.GetFiles(suite.Directory).Length == files, "Native save dialog cancellation failed");
        });
        await suite.Check("All ten actual Export buttons create PDFs from the exact displayed snapshot, with no report reload", async () =>
        {
            var source = new FakeService { Load = (r, _) => Task.FromResult(new ReportResult<ReportSnapshot>(ReportLoadStatus.Success, Snapshot(r.ReportId, 3, r))) };
            var dialog = new Dialog(suite.Directory); using var exporter = new ReportPdfExportService(source.Session, new Logger());
            using var form = new ReportsForm(source, exporter, dialog); form.Show(); await Ready(form);
            foreach (var id in Enum.GetValues<ReportId>())
            {
                await Select(form, id); var snapshot = form.CurrentSnapshot!; int calls = source.Requests.Count, results = dialog.Results.Count;
                Check(V<Button>(form, "ExportButton").Enabled, "Export not enabled"); ClickActive(form, "ExportButton");
                await Until(() => dialog.Results.Count > results); await Ready(form);
                Check(dialog.Results.Last().Success, dialog.Results.Last().Message); Inspect(dialog.Results.Last().SavedPath!, snapshot);
                Check(ReferenceEquals(snapshot, form.CurrentSnapshot) && source.Requests.Count == calls, "Export reloaded or replaced report");
            }
            Capture(form, suite.Directory, "export-ready");
        });
        await suite.Check("Pending filters/unresolved driver disable export; applied management searches and empty snapshots export", async () =>
        {
            var source = new FakeService { Load = (r, _) => Task.FromResult(new ReportResult<ReportSnapshot>(ReportLoadStatus.Success, Snapshot(r.ReportId, r.Search == "empty" ? 0 : 1, r))) };
            var dialog = new Dialog(suite.Directory); using var form = new ReportsForm(source, new ReportPdfExportService(source.Session, new Logger()), dialog); form.Show(); await Ready(form);
            foreach (var id in Enum.GetValues<ReportId>().Where(id => id < ReportId.R09))
            {
                await Select(form, id); V<TextBox>(form, "SearchTextBox").Text = "empty";
                Check(!V<Button>(form, "ExportButton").Enabled, "Pending search exported"); int choices = dialog.Choices;
                await form.ExportPdfAsync(); Check(dialog.Choices == choices, "Pending filter opened save dialog");
                await form.LoadReportAsync(); await form.ExportPdfAsync(); Check(dialog.Results.Last().Success, dialog.Results.Last().Message);
                Inspect(dialog.Results.Last().SavedPath!, form.CurrentSnapshot!);
            }
            await Select(form, ReportId.R09); V<TextBox>(form, "SearchTextBox").Text = "ambiguous driver";
            Check(!V<Button>(form, "ExportButton").Enabled, "Unresolved driver exported");
        });
        await suite.Check("Export from display page 41 includes all 2,003 rows and leaves page/snapshot unchanged", async () =>
        {
            var source = new FakeService { Load = (r, _) => Task.FromResult(new ReportResult<ReportSnapshot>(ReportLoadStatus.Success, Snapshot(r.ReportId, r.ReportId >= ReportId.R09 ? 2003 : 1, r))) };
            var dialog = new Dialog(suite.Directory); using var form = new ReportsForm(source, new ReportPdfExportService(source.Session, new Logger()), dialog); form.Show(); await Ready(form); await Select(form, ReportId.R09);
            for (int i = 0; i < 40; i++) ClickActive(form, "NextButton");
            var snapshot = form.CurrentSnapshot!; int calls = source.Requests.Count;
            var watch = System.Diagnostics.Stopwatch.StartNew(); await form.ExportPdfAsync(); watch.Stop();
            File.WriteAllText(Path.Combine(suite.Directory, "preview-scale.txt"), $"2,003-row / page-41 preview preparation and save: {watch.ElapsedMilliseconds} ms\n");
            Check(dialog.Results.Last().Success, dialog.Results.Last().Message); Inspect(dialog.Results.Last().SavedPath!, snapshot);
            Check(form.CurrentPageIndex == 40 && ReferenceEquals(snapshot, form.CurrentSnapshot) && calls == source.Requests.Count, "Export changed page or queried SQL");
        });
        await suite.Check("Dialog cancellation creates no output; session/input changes inside dialog abort export", async () =>
        {
            foreach (int scenario in Enumerable.Range(0, 3))
            {
                var source = new FakeService(); var dialog = new Dialog(suite.Directory) { Cancel = scenario == 0 };
                using var form = new ReportsForm(source, new ReportPdfExportService(source.Session, new Logger()), dialog); form.Show(); await Ready(form);
                int files = Directory.GetFiles(suite.Directory).Length;
                if (scenario == 1) dialog.DuringChoose = source.Session.Clear;
                if (scenario == 2) dialog.DuringChoose = () => V<TextBox>(form, "SearchTextBox").Text = "changed in dialog";
                await form.ExportPdfAsync(); Check(dialog.Results.Count == 0 && files == Directory.GetFiles(suite.Directory).Length, "Cancelled/invalidated dialog created output");
            }
        });
        await suite.Check("Delayed export keeps UI responsive, blocks duplicate/tab/filter actions, and cancels without losing snapshot", async () =>
        {
            var source = new FakeService(); var dialog = new Dialog(suite.Directory);
            using var entered = new ManualResetEventSlim(); using var release = new ManualResetEventSlim();
            using var exporter = new ReportPdfExportService(source.Session, new Logger(), new(), (s, t, stream, token) =>
            { entered.Set(); Check(release.Wait(15000), "Release timeout"); ReportPdfDocument.Render(s, t, stream, default); });
            using var form = new ReportsForm(source, exporter, dialog); form.Show(); await Ready(form);
            var snapshot = form.CurrentSnapshot; var task = form.ExportPdfAsync(); await Until(() => entered.IsSet);
            try
            {
                bool ticked = false; form.BeginInvoke(new Action(() => ticked = true)); await Until(() => ticked);
                Check(!V<Button>(form, "ExportButton").Enabled && !V<Button>(form, "ResetButton").Enabled && !V<FlowLayoutPanel>(form, "FiltersLayout").Enabled, "Actions not locked");
                C<TabControl>(form, "managementTabs").SelectedIndex = 1; Check(C<TabControl>(form, "managementTabs").SelectedIndex == 0, "Tab changed during export");
                await form.ExportPdfAsync(); Check(dialog.Choices == 0 && dialog.Previews == 0, "Save/preview opened before preparation or duplicate escaped"); ClickActive(form, "CancelButton");
            }
            finally { release.Set(); }
            await task; Check(dialog.Results.Count == 0 && dialog.Previews == 0 && ReferenceEquals(snapshot, form.CurrentSnapshot), "Cancelled preview escaped or lost snapshot");
        });
        await suite.Check("Logout/close during pending export suppress late files and UI completion", async () =>
        {
            foreach (bool logout in new[] { false, true })
            {
                var source = new FakeService(); var dialog = new Dialog(suite.Directory); using var entered = new ManualResetEventSlim(); using var release = new ManualResetEventSlim();
                using var exporter = new ReportPdfExportService(source.Session, new Logger(), new(), (s, t, stream, token) => { entered.Set(); Check(release.Wait(15000), "Release timeout"); ReportPdfDocument.Render(s, t, stream, default); });
                using var form = new ReportsForm(source, exporter, dialog); form.Show(); await Ready(form); int files = Directory.GetFiles(suite.Directory).Length;
                var task = form.ExportPdfAsync(); await Until(() => entered.IsSet);
                try { if (logout) source.Session.Clear(); else form.Close(); } finally { release.Set(); }
                await task; Check(form.IsDisposed && source.Disposed && dialog.Results.Count == 0 && files == Directory.GetFiles(suite.Directory).Length, "Late completion escaped disposed form");
            }
        });
    }
    private delegate bool WindowCallback(IntPtr window, IntPtr parameter);
    [DllImport("kernel32.dll")] private static extern uint GetCurrentThreadId();
    [DllImport("user32.dll")] private static extern bool EnumThreadWindows(uint thread, WindowCallback callback, IntPtr parameter);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] private static extern int GetWindowText(IntPtr window, StringBuilder text, int maximum);
    [DllImport("user32.dll")] private static extern bool PostMessage(IntPtr window, uint message, IntPtr wparam, IntPtr lparam);
}

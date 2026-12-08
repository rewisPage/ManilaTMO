using ManilaTMO.WinForms.Models;
using ManilaTMO.WinForms.Services;

namespace ManilaTMO.WinForms.Forms;

internal interface IReportExportDialog
{
    Task PreviewAsync(IWin32Window owner, ReportPdfPreview preview, Func<IWin32Window, CancellationToken, Task> save, CancellationToken token);
    ReportPdfDestination? Choose(IWin32Window owner, ReportSnapshot snapshot);
    void ShowResult(IWin32Window owner, ReportPdfResult result);
}
internal sealed class ReportExportDialog : IReportExportDialog
{
    public Task PreviewAsync(IWin32Window owner, ReportPdfPreview preview, Func<IWin32Window, CancellationToken, Task> save, CancellationToken token)
    {
        using var dialog = new ReportPdfPreviewForm(preview, save, token);
        if (!token.IsCancellationRequested) dialog.ShowDialog(owner);
        return Task.CompletedTask;
    }

    public ReportPdfDestination? Choose(IWin32Window owner, ReportSnapshot snapshot)
    {
        using var dialog = new SaveFileDialog
        {
            Title = $"Export {snapshot.Definition.Identifier} - all {snapshot.TotalCount:N0} matching rows",
            Filter = "PDF document (*.pdf)|*.pdf", DefaultExt = "pdf", AddExtension = true,
            CheckPathExists = true, OverwritePrompt = false, RestoreDirectory = true,
            FileName = $"ManilaTMO-{snapshot.Definition.Identifier}-{DateTimeOffset.UtcNow.ToOffset(TimeSpan.FromHours(8)):yyyyMMdd-HHmmss}.pdf"
        };
        ReportPdfDestination? selected = null;
        dialog.FileOk += (_, e) =>
        {
            try
            {
                // Capture BEFORE confirmation. Later changes invalidate this exact authorization.
                var destination = AtomicPdfFilePublisher.Capture(dialog.FileName);
                if (destination.ExistingHash is not null && MessageBox.Show(owner,
                    "This PDF already exists. Replace it only after the new report has been generated successfully?",
                    "Confirm PDF replacement", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                { e.Cancel = true; return; }
                selected = destination;
            }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
            {
                e.Cancel = true;
                MessageBox.Show(owner, "Choose an accessible .pdf file. The destination may be locked, invalid or unavailable.",
                    "PDF destination", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        };
        return dialog.ShowDialog(owner) == DialogResult.OK ? selected : null;
    }
    public void ShowResult(IWin32Window owner, ReportPdfResult result)
        => MessageBox.Show(owner, result.Message, result.Success ? "PDF saved" : "PDF export",
            MessageBoxButtons.OK, result.Success ? MessageBoxIcon.Information : result.Status == ReportPdfStatus.Failed ? MessageBoxIcon.Warning : MessageBoxIcon.Information);
}

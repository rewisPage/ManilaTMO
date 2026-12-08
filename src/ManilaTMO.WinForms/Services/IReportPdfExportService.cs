using ManilaTMO.WinForms.Models;

namespace ManilaTMO.WinForms.Services;

public interface IReportPdfExportService : IDisposable
{
    bool IsCurrent { get; }
    Task<ReportPdfPreviewResult> PreparePreviewAsync(ReportSnapshot snapshot, CancellationToken token = default);
    Task<ReportPdfResult> ExportPreparedAsync(ReportPdfPreview preview, ReportPdfDestination destination, CancellationToken token = default);
    Task<ReportPdfResult> ExportAsync(ReportSnapshot snapshot, ReportPdfDestination destination, CancellationToken token = default);
}

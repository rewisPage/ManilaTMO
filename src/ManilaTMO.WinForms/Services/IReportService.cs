using ManilaTMO.WinForms.Models;
namespace ManilaTMO.WinForms.Services;

public interface IReportService : IDisposable
{
    bool IsCurrent { get; }
    event EventHandler? SessionEnded;
    Task<ReportResult<ReportSnapshot>> LoadAsync(ReportRequest request, CancellationToken token = default);
    Task<ReportResult<IReadOnlyList<ReportOption>>> OptionsAsync(ReportLookup lookup, CancellationToken token = default);
}

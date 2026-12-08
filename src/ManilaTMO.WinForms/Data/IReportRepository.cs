using ManilaTMO.WinForms.Models;

namespace ManilaTMO.WinForms.Data;

public interface IReportRepository
{
    Task<ReportResult<IReadOnlyList<ReportRow>>> LoadAsync(AuthenticatedSession actor, ReportRequest request, DateOnly referenceDate, CancellationToken token);
    Task<ReportResult<IReadOnlyList<ReportOption>>> OptionsAsync(AuthenticatedSession actor, ReportLookup lookup, CancellationToken token);
}

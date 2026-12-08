using ManilaTMO.WinForms.Configuration;
using ManilaTMO.WinForms.Data;
using ManilaTMO.WinForms.Infrastructure;
using ManilaTMO.WinForms.Models;

namespace ManilaTMO.WinForms.Services;

public sealed class ReportService : IReportService
{
    private readonly IReportRepository _repository;
    private readonly SessionContext _session;
    private readonly AuthenticatedSession? _identity;
    private readonly IExceptionLogger _logger;
    private readonly Func<DateTimeOffset> _clock;
    private readonly CancellationTokenSource _ended = new();
    private bool _disposed;
    public bool IsCurrent => !_disposed && _identity is not null && ReferenceEquals(_identity, _session.Current);
    public event EventHandler? SessionEnded;
    public ReportService(ConnectionSettingsProvider settings, SessionContext session, IExceptionLogger logger)
        : this(new SqlReportRepository(settings), session, logger) { }
    internal ReportService(IReportRepository repository, SessionContext session, IExceptionLogger logger, Func<DateTimeOffset>? clock = null)
    {
        (_repository, _session, _logger, _clock, _identity) = (repository, session, logger, clock ?? (() => DateTimeOffset.UtcNow), session.Current);
        session.SessionEnded += Ended;
    }
    private void Ended(object? sender, EventArgs e) { _ended.Cancel(); SessionEnded?.Invoke(this, EventArgs.Empty); }
    private static ReportResult<T> End<T>() => new(ReportLoadStatus.SessionEnded, Message: "Your session ended. Sign in again.");
    private async Task<ReportResult<T>> ReadAsync<T>(Func<CancellationToken, Task<ReportResult<T>>> action, CancellationToken token)
    {
        if (!IsCurrent) return End<T>();
        using var linked = CancellationTokenSource.CreateLinkedTokenSource(token, _ended.Token);
        try
        {
            linked.Token.ThrowIfCancellationRequested();
            var result = await action(linked.Token).ConfigureAwait(false);
            if (!IsCurrent) return End<T>();
            linked.Token.ThrowIfCancellationRequested();
            if (result.Status == ReportLoadStatus.SessionEnded)
            {
                if (ReferenceEquals(_identity, _session.Current)) _session.Clear();
                return End<T>();
            }
            return result;
        }
        catch (OperationCanceledException) { return IsCurrent ? new(ReportLoadStatus.Cancelled, Message: "Report loading cancelled.") : End<T>(); }
        catch (Exception error)
        {
            try { _logger.TryLog(error, "Report loading"); } catch { }
            return IsCurrent ? new(ReportLoadStatus.TechnicalFailure, Message: "The report could not be loaded. Check connectivity and try again.") : End<T>();
        }
    }

    internal static ReportRequest? Normalize(ReportRequest r)
    {
        if (!Enum.IsDefined(r.ReportId) || (r.Status is { } status && !Enum.IsDefined(status))) return null;
        r = r with { Status = r.Status ?? ReportDefinition.Get(r.ReportId).DefaultStatus,
            Gender = r.Gender?.Trim() ?? "", Color = r.Color?.Trim() ?? "", Make = r.Make?.Trim() ?? "",
            LastName = r.LastName?.Trim() ?? "", Text = r.Text?.Trim() ?? "", Category = r.Category?.Trim() ?? "", Street = r.Street?.Trim() ?? "",
            Search = r.Search?.Trim() ?? "" };
        bool charges = r.ReportId >= ReportId.R09, catalog = r.ReportId is ReportId.R07 or ReportId.R08;
        if (r.Age is < 0 or > 9998 || r.BarangayId is <= 0 || r.FromDate > r.ToDate || r.MinimumFine > r.MaximumFine
            || r.Gender.Length > 30 || r.Color.Length > 50 || r.Make.Length > 80 || r.LastName.Length > 60
            || r.Text.Length > 150 || r.Category.Length > 60 || r.Street.Length > 200 || r.Search.Length > 150 || r.DriverId is <= 0) return null;
        foreach (var fine in new[] { r.MinimumFine, r.MaximumFine })
            if (fine is { } value && (value < 0 || value > 9999999999.99m || decimal.Round(value, 2) != value)) return null;
        // Reject stale controls rather than silently applying/ignoring filters for another report.
        if ((r.Age.HasValue && r.ReportId != ReportId.R01) || (r.Gender.Length > 0 && r.ReportId != ReportId.R03)
            || (r.Color.Length > 0 && r.ReportId != ReportId.R04) || (r.Make.Length > 0 && r.ReportId != ReportId.R05)
            || (r.LastName.Length > 0 && r.ReportId != ReportId.R06) || (r.Text.Length > 0 && r.ReportId != ReportId.R07)
            || (r.Category.Length > 0 && !catalog) || ((r.MinimumFine.HasValue || r.MaximumFine.HasValue) && r.ReportId != ReportId.R08)
            || ((r.FromDate.HasValue || r.ToDate.HasValue) && !charges) || (r.Status.HasValue && charges)
            || ((r.BarangayId.HasValue || r.Street.Length > 0) && r.ReportId != ReportId.R10)
            || (r.Search.Length > 0 && charges) || (r.DriverId.HasValue && !charges)) return null;
        return r;
    }
    public Task<ReportResult<ReportSnapshot>> LoadAsync(ReportRequest request, CancellationToken token = default)
    {
        if (!IsCurrent) return Task.FromResult(End<ReportSnapshot>());
        var clean = Normalize(request);
        if (clean is null) return Task.FromResult(new ReportResult<ReportSnapshot>(ReportLoadStatus.ValidationFailure,
            Message: "Review the filters: use valid bounds and only filters supported by the selected report."));
        return ReadAsync<ReportSnapshot>(async t =>
        {
            var reference = _clock().ToOffset(TimeSpan.FromHours(8));
            var result = await _repository.LoadAsync(_identity!, clean, DateOnly.FromDateTime(reference.DateTime), t).ConfigureAwait(false);
            if (!result.Success) return new(result.Status, Message: result.Message);
            if (!IsCurrent) return End<ReportSnapshot>();
            t.ThrowIfCancellationRequested();
            return new(ReportLoadStatus.Success, new(clean, result.Value ?? throw new InvalidOperationException("Missing report rows."), reference, _clock()));
        }, token);
    }
    public Task<ReportResult<IReadOnlyList<ReportOption>>> OptionsAsync(ReportLookup lookup, CancellationToken token = default)
        => ReadAsync(t => Enum.IsDefined(lookup) ? _repository.OptionsAsync(_identity!, lookup, t)
            : Task.FromResult(new ReportResult<IReadOnlyList<ReportOption>>(ReportLoadStatus.ValidationFailure, Message: "Select a valid report filter.")), token);
    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true; _session.SessionEnded -= Ended; _ended.Cancel();
        // Pending linked operations may still be unwinding, as in the existing ticket read service.
    }
}

using ManilaTMO.WinForms.Configuration;
using ManilaTMO.WinForms.Data;
using ManilaTMO.WinForms.Infrastructure;
using ManilaTMO.WinForms.Models;

namespace ManilaTMO.WinForms.Services;

public sealed class TicketReadService : ITicketReadService
{
    private readonly ITicketReadRepository _repository;
    private readonly ITicketPhotoReader _photos;
    private readonly SessionContext _session;
    private readonly AuthenticatedSession? _identity;
    private readonly IExceptionLogger _logger;
    private readonly CancellationTokenSource _ended = new();
    private bool _disposed;
    public bool IsCurrent => !_disposed && _identity is not null && ReferenceEquals(_identity, _session.Current);
    public event EventHandler? SessionEnded;
    public TicketReadService(ConnectionSettingsProvider settings, SessionContext session, IExceptionLogger logger)
        : this(new SqlTicketReadRepository(settings), new TicketPhotoStore(new TicketPhotoOptions(), () => "", logger), session, logger) { }
    internal TicketReadService(ITicketReadRepository repository, ITicketPhotoReader photos, SessionContext session, IExceptionLogger logger)
    {
        (_repository, _photos, _session, _logger, _identity) = (repository, photos, session, logger, session.Current);
        session.SessionEnded += Ended;
    }
    private void Ended(object? sender, EventArgs e) { _ended.Cancel(); SessionEnded?.Invoke(this, EventArgs.Empty); }
    private static TicketReadResult<T> End<T>() => new(TicketReadStatus.SessionEnded, Message: "Your session ended. Sign in again.");
    private async Task<TicketReadResult<T>> ReadAsync<T>(Func<CancellationToken, Task<TicketReadResult<T>>> read, CancellationToken token)
    {
        if (!IsCurrent) return End<T>();
        using var linked = CancellationTokenSource.CreateLinkedTokenSource(token, _ended.Token);
        try
        {
            linked.Token.ThrowIfCancellationRequested();
            var result = await read(linked.Token).ConfigureAwait(false);
            if (!IsCurrent) return End<T>();
            linked.Token.ThrowIfCancellationRequested();
            if (result.Status == TicketReadStatus.SessionEnded)
            {
                if (ReferenceEquals(_session.Current, _identity)) _session.Clear();
                return End<T>();
            }
            return result;
        }
        catch (OperationCanceledException)
        {
            return IsCurrent ? new(TicketReadStatus.Cancelled, Message: "Loading cancelled.") : End<T>();
        }
        catch (Exception e)
        {
            try { _logger.TryLog(e, "Ticket retrieval"); } catch { }
            return IsCurrent ? new(TicketReadStatus.TechnicalFailure, Message: "Tickets could not be loaded. Check connectivity and try Refresh.") : End<T>();
        }
    }
    public Task<TicketReadResult<TicketPage>> SearchAsync(TicketSearch search, CancellationToken token = default)
    {
        if (!IsCurrent) return Task.FromResult(End<TicketPage>());
        string number = search.TicketNumber?.Trim() ?? "", location = search.Location?.Trim() ?? "";
        if (number.Length > 40 || location.Length > 200 || search.ViolationID is <= 0 || search.Page < 1)
            return Task.FromResult(new TicketReadResult<TicketPage>(TicketReadStatus.ValidationFailure,
                Message: "Use a ticket number up to 40 characters, a positive violation ID, a location up to 200 characters and a valid page."));
        var clean = search with { TicketNumber = number, Location = location,
            IncidentDate = search.IncidentDate is { } date ? DateTime.SpecifyKind(date.Date, DateTimeKind.Unspecified) : null };
        return ReadAsync(t => _repository.SearchAsync(_identity!, clean, t), token);
    }
    public Task<TicketReadResult<TicketDetails>> GetDetailsAsync(int ticketID, CancellationToken token = default)
        => ReadAsync(t => ticketID > 0 ? _repository.GetDetailsAsync(_identity!, ticketID, t)
            : Task.FromResult(new TicketReadResult<TicketDetails>(TicketReadStatus.ValidationFailure, Message: "Select a ticket.")), token);
    public Task<TicketReadResult<TicketPhotoResult>> GetPhotoAsync(int ticketID, CancellationToken token = default)
        => ReadAsync<TicketPhotoResult>(async t =>
        {
            if (ticketID <= 0) return new(TicketReadStatus.ValidationFailure, Message: "Select a ticket.");
            var reference = await _repository.GetPhotoReferenceAsync(_identity!, ticketID, t).ConfigureAwait(false);
            if (!reference.Success || reference.Value is null) return new(reference.Status, Message: reference.Message);
            if (!IsCurrent) return End<TicketPhotoResult>();
            var photo = await _photos.LoadStoredAsync(reference.Value.RelativePath, t).ConfigureAwait(false);
            if (!IsCurrent) return End<TicketPhotoResult>();
            var current = await _repository.GetPhotoReferenceAsync(_identity!, ticketID, t).ConfigureAwait(false);
            if (!current.Success) return new(current.Status, Message: current.Message);
            if (current.Value != reference.Value)
                return new(TicketReadStatus.NotFound, Message: "The ticket attachment changed. Refresh the details.");
            return new(TicketReadStatus.Success, photo);
        }, token);
    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true; _session.SessionEnded -= Ended; _ended.Cancel();
        // Linked operations can still be unwinding; do not dispose their cancellation source early.
    }
}

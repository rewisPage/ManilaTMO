using ManilaTMO.WinForms.Configuration;
using ManilaTMO.WinForms.Data;
using ManilaTMO.WinForms.Infrastructure;
using ManilaTMO.WinForms.Models;
using Microsoft.Data.SqlClient;

namespace ManilaTMO.WinForms.Services;

public sealed class TicketUpdateService : ITicketUpdateService
{
    private readonly ITicketUpdateRepository _repository;
    private readonly SessionContext _session;
    private readonly AuthenticatedSession? _identity;
    private readonly IExceptionLogger _logger;
    private readonly ITicketUpdatePhotoStore? _photos;
    private readonly ITicketEntryService? _choices;
    private readonly CancellationTokenSource _ended = new();
    private TicketEditSnapshot? _original;
    private TicketUpdateRequest? _pending;
    private int _busy;
    private bool _disposed;
    public bool IsCurrent => !_disposed && _identity is not null && ReferenceEquals(_session.Current, _identity);
    public bool RequiresReconciliation => _pending is not null;
    public event EventHandler? SessionEnded;
    public TicketUpdateService(ConnectionSettingsProvider settings, SessionContext session, IExceptionLogger logger)
        : this(new SqlTicketUpdateRepository(settings, logger), session, logger,
            new TicketPhotoStore(new TicketPhotoOptions(), () =>
            {
                var c = new SqlConnectionStringBuilder(settings.ReadConnectionString());
                return c.DataSource.Trim().ToUpperInvariant() + "|" + c.InitialCatalog.Trim().ToUpperInvariant();
            }, logger), new TicketService(settings, session, logger)) { }
    internal TicketUpdateService(ITicketUpdateRepository repository, SessionContext session, IExceptionLogger logger,
        ITicketUpdatePhotoStore? photos = null, ITicketEntryService? choices = null)
    {
        (_repository, _session, _identity, _logger, _photos, _choices) = (repository, session, session.Current, logger, photos, choices);
        session.SessionEnded += Ended;
    }
    private void Ended(object? sender, EventArgs e) { _ended.Cancel(); SessionEnded?.Invoke(this, EventArgs.Empty); }
    private static TicketUpdateResult EndResult() => new(TicketUpdateStatus.SessionEnded, "Your session ended. Sign in again.");
    private static TicketUpdateResult BusyResult() => new(TicketUpdateStatus.Busy, "Wait for the current operation or check the pending saved result.");
    private void Observe(TicketUpdateResult result)
    {
        if (result.Diagnostic is { } e) Log(e);
        if (result.Status == TicketUpdateStatus.SessionEnded && IsCurrent) _session.Clear();
    }
    private void Log(Exception e) { try { _logger.TryLog(e, "Ticket update"); } catch { } }
    public async Task<TicketUpdateResult> LoadAsync(int ticketID, CancellationToken token = default)
    {
        if (!IsCurrent) return EndResult();
        if (_pending is not null || Interlocked.CompareExchange(ref _busy, 1, 0) != 0) return BusyResult();
        try
        {
            using var linked = CancellationTokenSource.CreateLinkedTokenSource(token, _ended.Token);
            var result = await _repository.LoadAsync(_identity!, ticketID, linked.Token).ConfigureAwait(false); Observe(result);
            if (!IsCurrent) return EndResult();
            if (result.Status == TicketUpdateStatus.Success && result.Snapshot is { Header.IsDeleted: false } s)
                _original = s.Freeze();
            else _original = null;
            return result;
        }
        catch (OperationCanceledException) { return new(TicketUpdateStatus.Cancelled, "Loading cancelled."); }
        catch (Exception e) { Log(e); return new(TicketUpdateStatus.TechnicalFailure, "Could not load the ticket."); }
        finally { Interlocked.Exchange(ref _busy, 0); }
    }
    public async Task<TicketUpdateResult> SaveAsync(TicketUpdateRequest request, CancellationToken token = default)
    {
        if (!IsCurrent) return EndResult();
        if (Interlocked.CompareExchange(ref _busy, 1, 0) != 0) return BusyResult();
        PreparedTicketUpdatePhoto? photo = null; bool dispatched = false;
        try
        {
            if (_pending is not null) return BusyResult();
            if (_original is null) return new(TicketUpdateStatus.Conflict, "Load the ticket before editing.");
            var clean = TicketUpdateRules.Normalize(_original, request, DateTimeOffset.UtcNow, out string error);
            if (clean is null) return new(TicketUpdateStatus.ValidationFailure, error);
            using var linked = CancellationTokenSource.CreateLinkedTokenSource(token, _ended.Token);
            linked.Token.ThrowIfCancellationRequested();
            if (clean.PhotoAction is TicketPhotoAction.Add or TicketPhotoAction.Replace)
            {
                if (_photos is null) return new(TicketUpdateStatus.ValidationFailure, "Photo storage is unavailable.");
                photo = await _photos.PrepareUpdateAsync(clean.Photo!, _identity!, _original, clean, linked.Token).ConfigureAwait(false);
                clean = clean with { PhotoRelativePath = photo.RelativePath };
            }
            linked.Token.ThrowIfCancellationRequested();
            _pending = clean; dispatched = true;
            var result = await _repository.UpdateAsync(_identity!, _original, clean,
                () => !_disposed && _session.TryAuthorizeTicketCommit(_identity!, linked.Token), linked.Token).ConfigureAwait(false);
            Observe(result);
            if (result.Status != TicketUpdateStatus.Uncertain) _pending = null;
            if (result.Confirmed && result.Snapshot is { IsVerificationOnly: false } saved)
            {
                _original = saved.Freeze();
                if (photo is not null)
                {
                    try { result = result with { Photo = await _photos!.FinishUpdateAsync(photo, saved).ConfigureAwait(false) }; }
                    catch (Exception e) { Log(e); result = result with { Photo = new(TicketPhotoAvailability.Pending, "Changes saved; photo finalization pending.") }; }
                }
            }
            else if (photo is not null)
            {
                if (result.Status is TicketUpdateStatus.Uncertain or TicketUpdateStatus.StagedForVerification)
                    result = result with { Photo = new(TicketPhotoAvailability.Pending, "Prepared photo retained. SQL outcome is not a confirmed commit.") };
                else
                {
                    string? warning;
                    try { warning = await _photos!.CleanupUpdateAsync(photo).ConfigureAwait(false); }
                    catch (Exception e) { Log(e); warning = "New temporary photo files were retained because cleanup could not finish."; }
                    if (warning is not null) result = result with { Photo = new(TicketPhotoAvailability.Pending, warning) };
                }
            }
            return result;
        }
        catch (Exception e)
        {
            Log(e);
            if (!dispatched && photo is not null) try { await _photos!.CleanupUpdateAsync(photo).ConfigureAwait(false); } catch (Exception cleanup) { Log(cleanup); }
            return new(dispatched ? TicketUpdateStatus.Uncertain : e is OperationCanceledException ? TicketUpdateStatus.Cancelled : TicketUpdateStatus.TechnicalFailure,
                dispatched ? "Update could not be confirmed. Check the saved result before retrying." : "Update did not start. Check the fields, photo storage and connection.");
        }
        finally { photo?.Dispose(); Interlocked.Exchange(ref _busy, 0); }
    }
    public async Task<TicketUpdateResult> CheckAsync(CancellationToken token = default)
    {
        if (!IsCurrent) return EndResult();
        if (Interlocked.CompareExchange(ref _busy, 1, 0) != 0) return BusyResult();
        try
        {
            if (_original is null) return new(TicketUpdateStatus.Conflict, "Load the ticket first.");
            using var linked = CancellationTokenSource.CreateLinkedTokenSource(token, _ended.Token);
            var result = await _repository.LoadAsync(_identity!, _original.Header.TicketID, linked.Token).ConfigureAwait(false); Observe(result);
            if (!IsCurrent) return EndResult();
            if (result.Status != TicketUpdateStatus.Success || result.Snapshot is not { Header.IsDeleted: false } current)
                return result with { Message = result.Message + " Pending evidence is retained; no retry or photo promotion was performed." };
            if (current.IsVerificationOnly)
                return new(TicketUpdateStatus.StagedForVerification, "A harness-owned transaction cannot confirm a committed update or finalize a photo.", current);
            if (_pending is { } pending)
            {
                if (pending.Matches(_original, current))
                {
                    _pending = null; _original = current.Freeze();
                    result = new(TicketUpdateStatus.Matching, "Stored ticket matches this update.", current);
                }
                else if (_original.SameState(current))
                {
                    _pending = null;
                    return new(TicketUpdateStatus.Unchanged, "Stored ticket is unchanged. Review the draft before an explicit retry; prepared files remain retained.", current);
                }
                else return new(TicketUpdateStatus.Conflict, "Stored ticket differs from both versions. Pending evidence is retained; no overwrite is allowed.");
            }
            else result = new(TicketUpdateStatus.NoChanges, "Checked the current stored ticket; your unsaved draft is unchanged.");
            if (_photos is not null)
            {
                try { result = result with { Photo = await _photos.RecoverUpdateAsync(_identity!, current, linked.Token).ConfigureAwait(false) }; }
                catch (Exception e) { Log(e); result = result with { Photo = new(TicketPhotoAvailability.Unavailable, "Stored result checked; photo remains unavailable and files are retained.") }; }
            }
            return IsCurrent ? result : EndResult();
        }
        catch (Exception e) { Log(e); return new(TicketUpdateStatus.Uncertain, "Could not confirm the saved result. Pending evidence is retained."); }
        finally { Interlocked.Exchange(ref _busy, 0); }
    }
    public async Task<TicketPhotoResult> PreviewAsync(CancellationToken token = default)
    {
        if (!IsCurrent || _original is null || _photos is null) return new(TicketPhotoAvailability.Unavailable, "Photo preview is unavailable.");
        using var linked = CancellationTokenSource.CreateLinkedTokenSource(token, _ended.Token);
        var result = await _photos.LoadStoredAsync(_original.Header.PhotoRelativePath, linked.Token).ConfigureAwait(false);
        return IsCurrent ? result : new(TicketPhotoAvailability.Unavailable, "Your session ended.");
    }
    public async Task<TicketPhotoCaptureResult> CaptureAsync(string path, CancellationToken token = default)
    {
        if (!IsCurrent || _photos is null || RequiresReconciliation) return new(false, "Photo selection is unavailable.");
        using var linked = CancellationTokenSource.CreateLinkedTokenSource(token, _ended.Token);
        var result = await _photos.CaptureAsync(path, linked.Token).ConfigureAwait(false);
        return IsCurrent ? result : new(false, "Your session ended.");
    }
    private static Task<TicketLookupResult<T>> NoChoices<T>() => Task.FromResult(new TicketLookupResult<T>(default, "Choices are unavailable.", false));
    public Task<TicketLookupResult<IReadOnlyList<DriverRecord>>> FindDriversAsync(string license, CancellationToken token = default)
        => IsCurrent && _choices is not null ? _choices.FindDriversAsync(license, token) : NoChoices<IReadOnlyList<DriverRecord>>();
    public Task<TicketLookupResult<IReadOnlyList<VehicleRecord>>> FindVehiclesAsync(string plate, CancellationToken token = default)
        => IsCurrent && _choices is not null ? _choices.FindVehiclesAsync(plate, token) : NoChoices<IReadOnlyList<VehicleRecord>>();
    public Task<TicketLookupResult<IReadOnlyList<TrafficEnforcerRecord>>> FindEnforcersAsync(string badge, string name, CancellationToken token = default)
        => IsCurrent && _choices is not null ? _choices.FindEnforcersAsync(badge, name, token) : NoChoices<IReadOnlyList<TrafficEnforcerRecord>>();
    public Task<TicketLookupResult<ViolationPage>> FindViolationsAsync(string text, int page = 1, CancellationToken token = default)
        => IsCurrent && _choices is not null ? _choices.FindViolationsAsync(text, page, token: token) : NoChoices<ViolationPage>();
    public Task<TicketLookupResult<IReadOnlyList<GeographicOption>>> ManilaBarangaysAsync(CancellationToken token = default)
        => IsCurrent && _choices is not null ? _choices.ManilaBarangaysAsync(token) : NoChoices<IReadOnlyList<GeographicOption>>();
    public void Dispose()
    {
        if (_disposed) return; _disposed = true; _session.SessionEnded -= Ended; _ended.Cancel(); _choices?.Dispose();
        // A running operation may still use the token; its cancellation source is intentionally retained.
    }
}

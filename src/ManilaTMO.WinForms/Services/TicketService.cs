using ManilaTMO.WinForms.Configuration;
using ManilaTMO.WinForms.Data;
using ManilaTMO.WinForms.Infrastructure;
using ManilaTMO.WinForms.Models;

namespace ManilaTMO.WinForms.Services;

public sealed class TicketService : ITicketEntryService, ITicketPhotoEntryService
{
    public const string ManilaCityCode = "1380600000";
    public const string NcrRegionCode = "1300000000";
    private readonly ITicketRepository _tickets;
    private readonly SessionContext _session;
    private readonly AuthenticatedSession? _identity;
    private readonly IExceptionLogger _logger;
    private readonly Func<DateTimeOffset> _utcNow;
    private readonly CancellationTokenSource _ended = new();
    private readonly DriverService? _drivers;
    private readonly VehicleService? _vehicles;
    private readonly TrafficEnforcerService? _enforcers;
    private readonly ViolationService? _violations;
    private readonly IGeographyRepository? _geography;
    private TicketCreateRequest? _pending;
    private readonly ITicketPhotoStore? _photos;
    private TicketCreateRequest? _confirmedRequest;
    private TicketSaveReceipt? _confirmedReceipt;
    private int _busy;
    private bool _disposed;
    public bool IsCurrent => !_disposed && _identity is not null && ReferenceEquals(_session.Current, _identity);
    public bool RequiresReconciliation => _pending is not null;
    public AuthenticatedSession? Encoder => IsCurrent ? _identity : null;
    public event EventHandler? SessionEnded;

    public TicketService(ConnectionSettingsProvider settings, SessionContext session, IExceptionLogger logger)
        : this(settings, session, logger, null) { }

    public TicketService(ConnectionSettingsProvider settings, SessionContext session, IExceptionLogger logger, TicketPhotoOptions? photoOptions)
        : this(new SqlTicketRepository(settings, logger), session, logger)
    {
        _photos = new TicketPhotoStore(photoOptions ?? new(), () =>
        {
            var connection = new Microsoft.Data.SqlClient.SqlConnectionStringBuilder(settings.ReadConnectionString());
            return connection.DataSource.Trim().ToUpperInvariant() + "|" + connection.InitialCatalog.Trim().ToUpperInvariant();
        }, logger);
        _geography = new SqlPersonnelRepository(settings);
        _drivers = new(new SqlDriverRepository(settings), _geography, session, logger);
        _vehicles = new(new SqlVehicleRepository(settings), session, logger);
        _enforcers = new(new SqlTrafficEnforcerRepository(settings), session, logger);
        _violations = new(new SqlViolationRepository(settings), session, logger);
    }

    internal TicketService(ITicketRepository tickets, SessionContext session, IExceptionLogger logger,
        Func<DateTimeOffset>? utcNow = null, ITicketPhotoStore? photos = null)
    {
        (_tickets, _session, _logger, _identity) = (tickets, session, logger, session.Current);
        _utcNow = utcNow ?? (() => DateTimeOffset.UtcNow);
        _photos = photos;
        session.SessionEnded += Ended;
    }
    // Uses the same service composition inside the rollback-only SQL/UI harness.
    internal TicketService(ITicketRepository tickets, IDriverRepository drivers, IVehicleRepository vehicles,
        ITrafficEnforcerRepository enforcers, IViolationRepository violations, IGeographyRepository geography,
        SessionContext session, IExceptionLogger logger, ITicketPhotoStore? photos = null) : this(tickets, session, logger, photos: photos)
    {
        _geography = geography;
        _drivers = new(drivers, geography, session, logger);
        _vehicles = new(vehicles, session, logger);
        _enforcers = new(enforcers, session, logger);
        _violations = new(violations, session, logger);
    }
    private void Ended(object? sender, EventArgs e)
    {
        _ended.Cancel();
        SessionEnded?.Invoke(this, EventArgs.Empty);
    }

    internal static TicketCreateRequest? Validate(TicketCreateRequest? request, DateTimeOffset utcNow,
        out IReadOnlyDictionary<string, string> errors)
    {
        var problems = new Dictionary<string, string>();
        errors = problems;
        if (request is null) { problems["Ticket"] = "Enter ticket details."; return null; }
        string rawNumber = request.TicketNumber ?? "", number = rawNumber.Trim().ToUpperInvariant();
        if (rawNumber.Any(char.IsControl) || number.Length is < 1 or > 40
            || !number.All(c => c is >= ' ' and <= '~') || !number.Any(char.IsAsciiLetterOrDigit))
            problems["TicketNumber"] = "Use 1-40 printable ASCII characters including a letter or digit.";
        foreach (var (name, id) in new[] { ("DriverID", request.DriverID), ("VehicleID", request.VehicleID),
            ("TrafficEnforcerID", request.TrafficEnforcerID), ("GeographicLocationID", request.GeographicLocationID) })
            if (id <= 0) problems[name] = "Select an existing active record.";
        string street = request.StreetLandmark?.Trim() ?? "";
        if (street.Length is < 1 or > 200 || (request.StreetLandmark?.Any(char.IsControl) ?? false))
            problems["StreetLandmark"] = "Enter a street or landmark up to 200 characters, without control characters.";
        string? remarks = string.IsNullOrWhiteSpace(request.Remarks) ? null : request.Remarks.Trim();
        if (remarks?.Length > 500 || (request.Remarks?.Any(c => char.IsControl(c) && c is not '\r' and not '\n') ?? false))
            problems["Remarks"] = "Remarks may contain up to 500 characters and normal line breaks.";
        // Truncate rather than round: never move an entered instant forward a second.
        DateTime incident = new(request.ViolationDateTime.Ticks / TimeSpan.TicksPerSecond * TimeSpan.TicksPerSecond, DateTimeKind.Unspecified);
        if (request.ViolationDateTime.Kind != DateTimeKind.Unspecified
            || request.ViolationDateTime > utcNow.ToOffset(TimeSpan.FromHours(8)).DateTime)
            problems["ViolationDateTime"] = "Enter a Manila incident date/time that is not in the future.";
        var charges = request.Charges?.ToArray() ?? [];
        if (charges.Length == 0 || charges.Any(x => x is null || x.ViolationID <= 0)
            || charges.Where(x => x is not null).Select(x => x.ViolationID).Distinct().Count() != charges.Length)
            problems["Charges"] = "Select at least one distinct active violation; duplicates are not allowed.";
        if (charges.Any(x => x is not null && (string.IsNullOrWhiteSpace(x.ExpectedName) || x.ExpectedName.Length > 150
            || x.ExpectedFine < 0 || x.ExpectedFine > ViolationService.MaximumFine || decimal.Round(x.ExpectedFine, 2) != x.ExpectedFine)))
            problems["Charges"] = "Reload the full violation name and fine before reviewing charges.";
        return problems.Count != 0 ? null : request with { TicketNumber = number, StreetLandmark = street,
            Remarks = remarks, ViolationDateTime = incident, Charges = Array.AsReadOnly(charges.OrderBy(x => x.ViolationID).ToArray()),
            PhotoRelativePath = null, AllowStoredPhotoRecovery = false };
    }

    public async Task<TicketSaveResult> CreateAsync(TicketCreateRequest request, CancellationToken token = default)
    {
        if (!IsCurrent) return new(TicketSaveStatus.SessionEnded, "Your session ended. Sign in again.");
        if (Interlocked.CompareExchange(ref _busy, 1, 0) != 0) return new(TicketSaveStatus.Busy, "Please wait for the current operation.");
        bool dispatched = false;
        PreparedTicketPhoto? photo = null;
        try
        {
            if (_pending is not null) return new(TicketSaveStatus.Uncertain, "Reconcile the previous ticket number before another save.");
            var clean = Validate(request, _utcNow(), out var errors);
            if (clean is null) return new(TicketSaveStatus.ValidationFailure, "Correct the highlighted fields.", Errors: errors);
            using var linked = CancellationTokenSource.CreateLinkedTokenSource(token, _ended.Token);
            linked.Token.ThrowIfCancellationRequested();
            if (clean.Photo is not null)
            {
                if (_photos is null) return new(TicketSaveStatus.ValidationFailure, "Photo storage is unavailable.");
                photo = await _photos.PrepareAsync(clean.Photo, _identity!, clean, linked.Token).ConfigureAwait(false);
                clean = clean with { PhotoRelativePath = photo.RelativePath };
                linked.Token.ThrowIfCancellationRequested();
            }
            _pending = clean; dispatched = true;
            var result = await _tickets.CreateAsync(_identity!, clean,
                () => !_disposed && _session.TryAuthorizeTicketCommit(_identity!, linked.Token), linked.Token).ConfigureAwait(false);
            Log(result.Diagnostic);
            if (!result.RequiresReconciliation) _pending = null;
            if (result.Success && result.Receipt is { } receipt)
            {
                _confirmedRequest = clean; _confirmedReceipt = receipt;
                if (photo is not null)
                {
                    // SQL success is irrevocable here. Photo failure must never turn it into a failed save.
                    TicketPhotoResult status;
                    try { status = await _photos!.FinishAsync(photo, receipt).ConfigureAwait(false); }
                    catch (Exception e) { Log(e); status = new(TicketPhotoAvailability.Pending, "Ticket saved; photo finalization is pending. Use Check photo."); }
                    result = result with { Photo = status };
                }
            }
            else if (photo is not null)
            {
                if (result.RequiresReconciliation || result.Status == TicketSaveStatus.StagedForVerification)
                    result = result with { Photo = new(TicketPhotoAvailability.Pending, "Prepared photograph retained until the SQL outcome is confirmed.") };
                else
                {
                    var warning = await _photos!.CleanupAsync(photo).ConfigureAwait(false);
                    if (warning is not null) result = result with { Photo = new(TicketPhotoAvailability.Pending, warning) };
                }
            }
            // Acknowledged commit remains success even if logout occurred while awaiting it.
            return result;
        }
        catch (OperationCanceledException) when (!dispatched)
        {
            if (photo is not null) await _photos!.CleanupAsync(photo).ConfigureAwait(false);
            return new(TicketSaveStatus.Cancelled, "Ticket creation cancelled before saving.");
        }
        catch (Exception e)
        {
            Log(!dispatched && request.Photo is not null ? new IOException("Photo preparation: " + e.GetType().Name) : e);
            if (!dispatched && photo is not null) await _photos!.CleanupAsync(photo).ConfigureAwait(false);
            return new(dispatched ? TicketSaveStatus.Uncertain : TicketSaveStatus.TechnicalFailure,
                dispatched ? "Save could not be confirmed. Reconcile the ticket number before retrying; any prepared photo is retained." : "Ticket creation could not start. Check photo storage and connectivity; temporary files may have been retained.");
        }
        finally { photo?.Dispose(); Interlocked.Exchange(ref _busy, 0); }
    }

    // An explicit request permits recovery after app restart/relogin without a new
    // request-ID column. The encoder must still be this authenticated personnel.
    public async Task<TicketReconciliationResult> ReconcileAsync(TicketCreateRequest request, CancellationToken token = default)
    {
        if (!IsCurrent) return new(TicketReconciliationStatus.SessionEnded, "Sign in again before checking the ticket.");
        if (Interlocked.CompareExchange(ref _busy, 1, 0) != 0) return new(TicketReconciliationStatus.Busy, "Please wait for the current operation.");
        try
        {
            var clean = _pending;
            if (clean is null)
            {
                clean = Validate(request, _utcNow(), out _);
                if (clean is not null) clean = clean with { AllowStoredPhotoRecovery = true };
            }
            if (clean is null) return new(TicketReconciliationStatus.Unresolved, "Enter the original valid ticket details for reconciliation.");
            // Recovery can begin in a fresh service after restart. An unavailable
            // reconciliation must also block writes in that new instance.
            _pending = clean;
            using var linked = CancellationTokenSource.CreateLinkedTokenSource(token, _ended.Token);
            var result = await _tickets.ReconcileAsync(_identity!, clean, linked.Token).ConfigureAwait(false);
            Log(result.Diagnostic);
            if (!IsCurrent || linked.IsCancellationRequested)
                return new(TicketReconciliationStatus.SessionEnded, "Your session ended; the ticket outcome has not been resolved here.");
            if (result.Status is TicketReconciliationStatus.Matching or TicketReconciliationStatus.Absent or TicketReconciliationStatus.Conflict)
                _pending = null;
            if (result.Status == TicketReconciliationStatus.Matching && result.Receipt is { } receipt)
            {
                _confirmedRequest = clean; _confirmedReceipt = receipt;
                result = result with { Photo = await ReadConfirmedPhotoAsync(linked.Token).ConfigureAwait(false) };
                if (!IsCurrent) return new(TicketReconciliationStatus.SessionEnded, "Your session ended.");
            }
            return result;
        }
        catch (Exception e) { Log(e); return new(TicketReconciliationStatus.Unresolved, "The ticket outcome is still unknown. Do not retry saving yet."); }
        finally { Interlocked.Exchange(ref _busy, 0); }
    }

    public async Task<TicketPhotoCaptureResult> CapturePhotoAsync(string sourcePath, CancellationToken token = default)
    {
        if (!IsCurrent || _photos is null || RequiresReconciliation) return new(false, "Photo selection is unavailable in this session.");
        using var linked = CancellationTokenSource.CreateLinkedTokenSource(token, _ended.Token);
        var result = await _photos.CaptureAsync(sourcePath, linked.Token).ConfigureAwait(false);
        return IsCurrent && !linked.IsCancellationRequested ? result : new(false, "Photo selection cancelled.");
    }

    public async Task<TicketPhotoResult> CheckPhotoAsync(CancellationToken token = default)
    {
        if (!IsCurrent || _confirmedReceipt is null) return new(TicketPhotoAvailability.Unavailable, "Confirm the saved ticket in this session first.");
        if (Interlocked.CompareExchange(ref _busy, 1, 0) != 0) return new(TicketPhotoAvailability.Pending, "Wait for the current operation.");
        try
        {
            using var linked = CancellationTokenSource.CreateLinkedTokenSource(token, _ended.Token);
            var result = await ReadConfirmedPhotoAsync(linked.Token).ConfigureAwait(false);
            return IsCurrent && !linked.IsCancellationRequested ? result : new(TicketPhotoAvailability.Unavailable, "Your session ended.");
        }
        finally { Interlocked.Exchange(ref _busy, 0); }
    }
    private async Task<TicketPhotoResult> ReadConfirmedPhotoAsync(CancellationToken token)
    {
        if (_confirmedReceipt?.PhotoRelativePath is null) return new(TicketPhotoAvailability.None, "No photograph attached.");
        if (_confirmedReceipt.IsVerificationOnly) return new(TicketPhotoAvailability.Pending, "Rollback verification only; photo is not published.");
        if (_photos is null || _confirmedRequest is null) return new(TicketPhotoAvailability.Unavailable, "Photo storage is unavailable; the ticket remains valid.");
        try { return await _photos.RecoverAsync(_identity!, _confirmedRequest, _confirmedReceipt, token).ConfigureAwait(false); }
        catch (Exception e) { Log(e); return new(TicketPhotoAvailability.Unavailable, "Photo is unavailable; the ticket remains valid."); }
    }

    public Task<TicketLookupResult<IReadOnlyList<DriverRecord>>> FindDriversAsync(string license, CancellationToken token = default)
        => LookupAsync(async t => { var r = await _drivers!.ActiveDriversAsync(license, t); return new TicketLookupResult<IReadOnlyList<DriverRecord>>(r.Value, r.Message, r.Success); }, token);
    public Task<TicketLookupResult<IReadOnlyList<VehicleRecord>>> FindVehiclesAsync(string plate, CancellationToken token = default)
        => LookupAsync(async t => { var r = await _vehicles!.SearchAsync(new(plate), t); return new TicketLookupResult<IReadOnlyList<VehicleRecord>>(r.Value, r.Message, r.Success); }, token);
    public Task<TicketLookupResult<IReadOnlyList<TrafficEnforcerRecord>>> FindEnforcersAsync(string badge, string name, CancellationToken token = default)
        => LookupAsync(async t => { var r = await _enforcers!.SearchAsync(new(badge, name), t); return new TicketLookupResult<IReadOnlyList<TrafficEnforcerRecord>>(r.Value, r.Message, r.Success); }, token);
    public Task<TicketLookupResult<ViolationPage>> FindViolationsAsync(string text, int page = 1, string category = "", CancellationToken token = default)
        => LookupAsync(async t => { var r = await _violations!.SearchAsync(new(text, category, ViolationStatusFilter.Active, page), t); return new TicketLookupResult<ViolationPage>(r.Value, r.Message, r.Success); }, token);
    public Task<TicketLookupResult<IReadOnlyList<GeographicOption>>> ManilaBarangaysAsync(CancellationToken token = default)
        => LookupAsync(async t => new TicketLookupResult<IReadOnlyList<GeographicOption>>(
            await _geography!.BarangaysAsync(NcrRegionCode, ManilaCityCode, t), "", true), token);

    private async Task<TicketLookupResult<T>> LookupAsync<T>(Func<CancellationToken, Task<TicketLookupResult<T>>> action, CancellationToken token)
    {
        if (!IsCurrent) return new(default, "Your session ended. Sign in again.", false);
        try
        {
            using var linked = CancellationTokenSource.CreateLinkedTokenSource(token, _ended.Token);
            linked.Token.ThrowIfCancellationRequested();
            var result = await action(linked.Token).ConfigureAwait(false);
            return IsCurrent && !linked.IsCancellationRequested ? result : new(default, "Your session ended or the lookup was cancelled.", false);
        }
        catch (OperationCanceledException) { return new(default, "Lookup cancelled.", false); }
        catch (Exception e) { Log(e); return new(default, "Ticket choices could not be loaded. Please retry.", false); }
    }
    private void Log(Exception? e) { if (e is not null) try { _logger.TryLog(e, "Ticket operation"); } catch { } }
    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true; _session.SessionEnded -= Ended; _ended.Cancel();
        _drivers?.Dispose(); _vehicles?.Dispose(); _enforcers?.Dispose(); _violations?.Dispose();
    }
}

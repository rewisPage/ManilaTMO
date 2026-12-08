using ManilaTMO.WinForms.Configuration;
using ManilaTMO.WinForms.Data;
using ManilaTMO.WinForms.Infrastructure;
using ManilaTMO.WinForms.Models;
namespace ManilaTMO.WinForms.Services;

public sealed class TicketDeleteService : ITicketDeleteService
{
    private readonly ITicketDeleteRepository _repository;
    private readonly TicketPasswordConfirmationService _confirmation;
    private readonly SessionContext _session;
    private readonly AuthenticatedSession? _identity;
    private readonly IExceptionLogger _logger;
    private readonly CancellationTokenSource _ended = new();
    private TicketEditSnapshot? _original, _receipt;
    private bool _pending, _terminal, _disposed;
    private int _busy;
    public bool IsCurrent => !_disposed && _identity is not null && ReferenceEquals(_session.Current, _identity);
    public bool RequiresReconciliation => _pending;
    public string CurrentAccount => _identity is null ? "" : _identity.Username + " | " + _identity.DisplayName;
    public event EventHandler? SessionEnded;
    public TicketDeleteService(ConnectionSettingsProvider settings, TicketPasswordConfirmationService confirmation,
        SessionContext session, IExceptionLogger logger) : this(new SqlTicketDeleteRepository(settings, logger), confirmation, session, logger) { }
    internal TicketDeleteService(ITicketDeleteRepository repository, TicketPasswordConfirmationService confirmation,
        SessionContext session, IExceptionLogger logger)
    {
        (_repository, _confirmation, _session, _identity, _logger) = (repository, confirmation, session, session.Current, logger);
        session.SessionEnded += Ended;
    }
    private static TicketDeleteResult EndResult() => new(TicketDeleteStatus.SessionEnded, "Your session ended. Sign in again.");
    private static TicketDeleteResult BusyResult() => new(TicketDeleteStatus.Busy, "Finish or check the current operation first.");
    public async Task<TicketDeleteResult> LoadAsync(int ticketID, CancellationToken token = default)
    {
        if (!IsCurrent) return EndResult();
        if (_pending || Interlocked.CompareExchange(ref _busy, 1, 0) != 0) return BusyResult();
        try
        {
            using var linked = CancellationTokenSource.CreateLinkedTokenSource(token, _ended.Token);
            _original = null; _receipt = null; _terminal = false;
            var result = await _repository.LoadAsync(_identity!, ticketID, linked.Token).ConfigureAwait(false);
            if (!IsCurrent) return EndResult();
            if (result.Status == TicketDeleteStatus.Loaded && result.Snapshot is { } s)
            {
                if (s.Header.IsDeleted) { _terminal = true; return new(TicketDeleteStatus.AlreadyDeleted, "Ticket was already deleted.", s); }
                _original = s.Freeze();
            }
            return result;
        }
        catch (OperationCanceledException) { return new(TicketDeleteStatus.Cancelled, "Loading cancelled."); }
        catch (Exception e) { Log(e); return new(TicketDeleteStatus.TechnicalFailure, "Could not load the ticket."); }
        finally { Interlocked.Exchange(ref _busy, 0); }
    }
    public async Task<TicketDeleteResult> VerifyAndDeleteAsync(ReadOnlyMemory<char> password, CancellationToken token = default)
    {
        if (!IsCurrent) return EndResult();
        if (_pending || _terminal || Interlocked.CompareExchange(ref _busy, 1, 0) != 0) return BusyResult();
        char[] secret = [];
        bool dispatched = false;
        try
        {
            if (_original is null) return new(TicketDeleteStatus.ValidationFailure, "Reload and review the ticket first.");
            if (password.Length is < 1 or > 128) return new(TicketDeleteStatus.ValidationFailure, "Enter your current password (up to 128 characters).");
            secret = password.ToArray();
            using var linked = CancellationTokenSource.CreateLinkedTokenSource(token, _ended.Token);
            var verification = _confirmation.VerifyAsync(_identity!, _original, secret, linked.Token);
            // VerifyAsync copies synchronously before awaiting; retain only its derivation buffer.
            Array.Clear(secret);
            var verified = await verification.ConfigureAwait(false);
            using var permit = verified.Permit;
            if (!IsCurrent) return EndResult();
            linked.Token.ThrowIfCancellationRequested();
            if (permit is null) return new(verified.Status, verified.Status switch
            {
                TicketDeleteStatus.Cooldown => "Please wait before another password attempt. After five failures, wait 30 seconds.",
                TicketDeleteStatus.SessionEnded => "Your account is unavailable. Sign out and sign in again.",
                TicketDeleteStatus.Busy => "Another password check is running. Try again when it finishes.",
                _ => "Password confirmation failed. Enter your current account password."
            });
            _pending = true; dispatched = true;
            var result = await _repository.DeleteAsync(_identity!, _original, permit,
                () => IsCurrent && permit.Fresh && _session.TryAuthorizeTicketCommit(_identity!, linked.Token), linked.Token).ConfigureAwait(false);
            _pending = result.Status == TicketDeleteStatus.Uncertain;
            _receipt = _pending ? result.Snapshot?.Freeze() : null;
            _terminal = result.Confirmed || result.Status is TicketDeleteStatus.AlreadyDeleted or TicketDeleteStatus.StagedForVerification;
            // Every non-password failure requires a fresh snapshot and renewed intention.
            if (!_pending && !_terminal && result.Status != TicketDeleteStatus.PasswordRejected) _original = null;
            return IsCurrent ? result : EndResult();
        }
        catch (OperationCanceledException) when (!dispatched) { return new(TicketDeleteStatus.Cancelled, "Cancelled before deletion started."); }
        catch (Exception e)
        {
            Log(e); _pending = dispatched;
            return new(dispatched ? TicketDeleteStatus.Uncertain : TicketDeleteStatus.TechnicalFailure,
                dispatched ? "Deletion could not be confirmed. Check Result before retrying." : "Password verification could not finish. Check the connection.");
        }
        finally { Array.Clear(secret); Interlocked.Exchange(ref _busy, 0); }
    }
    public async Task<TicketDeleteResult> CheckAsync(CancellationToken token = default)
    {
        if (!IsCurrent) return EndResult();
        if (Interlocked.CompareExchange(ref _busy, 1, 0) != 0) return BusyResult();
        try
        {
            if (_original is null || !_pending) return new(TicketDeleteStatus.ValidationFailure, "There is no uncertain deletion to check.");
            using var linked = CancellationTokenSource.CreateLinkedTokenSource(token, _ended.Token);
            var read = await _repository.LoadAsync(_identity!, _original.Header.TicketID, linked.Token).ConfigureAwait(false);
            if (!IsCurrent) return EndResult();
            if (read.Status != TicketDeleteStatus.Loaded || read.Snapshot is not { } current)
                return new(read.Status == TicketDeleteStatus.SessionEnded ? TicketDeleteStatus.SessionEnded : TicketDeleteStatus.Uncertain,
                    "Could not confirm the stored outcome. No retry was performed.");
            if (current.IsVerificationOnly) return new(TicketDeleteStatus.StagedForVerification, "An uncommitted test read cannot confirm deletion.", current);
            if (current.Header.IsDeleted)
            {
                bool matching = _receipt is not null && _receipt.SameState(current) && TicketDeletionState.Preserved(_original, current)
                    && current.Header.DeletedByPersonnelID == _identity!.PersonnelID;
                _pending = false; _terminal = true; _receipt = null;
                return new(matching ? TicketDeleteStatus.ConfirmedDeleted : TicketDeleteStatus.AlreadyDeleted,
                    matching ? "Ticket is confirmed deleted. Records and photos are retained."
                        : "Ticket is already deleted. Stored attribution is preserved; this attempt's authorship is not confirmed.", current);
            }
            if (_original.SameState(current))
            {
                _pending = false; _receipt = null; _original = null;
                return new(TicketDeleteStatus.Unchanged, "Ticket is unchanged. Reload, review and enter your password for a new attempt.");
            }
            return new(TicketDeleteStatus.Conflict, "Ticket differs from the reviewed state. No deletion retry is allowed; evidence is retained.");
        }
        catch (Exception e) { Log(e); return new(TicketDeleteStatus.Uncertain, "Could not check the result. No retry was performed."); }
        finally { Interlocked.Exchange(ref _busy, 0); }
    }
    private void Log(Exception e) { try { _logger.TryLog(e, "Ticket deletion service"); } catch { } }
    private void Ended(object? sender, EventArgs e)
    {
        _ended.Cancel();
        SessionEnded?.Invoke(this, EventArgs.Empty);
    }
    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true; _session.SessionEnded -= Ended; _ended.Cancel();
        _original = _receipt = null;
        // The source stays valid until outstanding linked operations finish.
    }
}

using ManilaTMO.WinForms.Data;
using ManilaTMO.WinForms.Infrastructure;
using ManilaTMO.WinForms.Models;

namespace ManilaTMO.WinForms.Services;

// One instance per application SessionContext, shared by all delete windows.
public sealed class TicketPasswordConfirmationService : IDisposable
{
    private readonly IAuthenticationRepository _repository;
    private readonly Pbkdf2PasswordVerifier _verifier;
    private readonly SessionContext _session;
    private readonly TimeProvider _clock;
    private readonly object _gate = new();
    private int _failures;
    private bool _busy, _disposed, _waiting;
    private long _failedAt;
    private TimeSpan _delay;
    public TicketPasswordConfirmationService(IAuthenticationRepository repository, Pbkdf2PasswordVerifier verifier,
        SessionContext session, TimeProvider? clock = null)
    {
        (_repository, _verifier, _session, _clock) = (repository, verifier, session, clock ?? TimeProvider.System);
        session.SessionEnded += Ended;
    }
    internal sealed class Permit : IDisposable
    {
        private string? _hash;
        private int _used;
        private readonly TimeProvider _clock;
        private readonly long _issued;
        internal AuthenticatedSession Actor { get; }
        internal TicketEditSnapshot Original { get; }
        internal Permit(AuthenticatedSession actor, TicketEditSnapshot original, string hash, TimeProvider clock)
        { Actor = actor; Original = original.Freeze(); _hash = hash; _clock = clock; _issued = clock.GetTimestamp(); }
        internal bool Fresh => _hash is not null && _clock.GetElapsedTime(_issued) < TimeSpan.FromSeconds(60);
        internal bool Consume(AuthenticatedSession actor, TicketEditSnapshot original)
            => ReferenceEquals(Actor, actor) && Original.SameState(original) && Fresh && Interlocked.CompareExchange(ref _used, 1, 0) == 0;
        internal bool MatchesHash(string? hash) => _hash is not null && string.Equals(_hash, hash, StringComparison.Ordinal);
        public void Dispose() => _hash = null; // Never retain credential material with reconciliation evidence.
    }
    internal async Task<(TicketDeleteStatus Status, Permit? Permit)> VerifyAsync(AuthenticatedSession actor,
        TicketEditSnapshot original, ReadOnlyMemory<char> password, CancellationToken token)
    {
        lock (_gate)
        {
            if (_disposed || !ReferenceEquals(_session.Current, actor)) return (TicketDeleteStatus.SessionEnded, null);
            if (_busy) return (TicketDeleteStatus.Busy, null);
            if (_waiting && _clock.GetElapsedTime(_failedAt) < _delay) return (TicketDeleteStatus.Cooldown, null);
            if (password.Length is < 1 or > 128) return (TicketDeleteStatus.ValidationFailure, null);
            _busy = true;
        }
        char[] secret = password.ToArray();
        try
        {
            token.ThrowIfCancellationRequested();
            var account = await _repository.FindBySessionAsync(actor, token).ConfigureAwait(false);
            if (!Current(actor)) return (TicketDeleteStatus.SessionEnded, null);
            token.ThrowIfCancellationRequested();
            if (account is null || !account.AccountIsActive || !account.PersonnelIsActive ||
                account.UserAccountID != actor.UserAccountID || account.PersonnelID != actor.PersonnelID)
                return (TicketDeleteStatus.SessionEnded, null);
            bool valid = await Task.Run(() => _verifier.Verify(secret, account.PasswordHash), token).ConfigureAwait(false);
            token.ThrowIfCancellationRequested();
            lock (_gate)
            {
                if (!Current(actor)) return (TicketDeleteStatus.SessionEnded, null);
                if (!valid)
                {
                    _failures++;
                    _delay = TimeSpan.FromSeconds(_failures >= 5 ? 30 : 1);
                    _failedAt = _clock.GetTimestamp(); _waiting = true;
                    return (TicketDeleteStatus.PasswordRejected, null);
                }
                _failures = 0; _waiting = false;
                return (TicketDeleteStatus.Loaded, new Permit(actor, original, account.PasswordHash, _clock));
            }
        }
        finally { Array.Clear(secret); lock (_gate) _busy = false; }
    }
    private bool Current(AuthenticatedSession actor) => !_disposed && ReferenceEquals(_session.Current, actor);
    private void Ended(object? sender, EventArgs e)
    { lock (_gate) { _failures = 0; _waiting = false; } }
    public void Dispose()
    {
        lock (_gate) { _disposed = true; _failures = 0; _waiting = false; }
        _session.SessionEnded -= Ended;
    }
}

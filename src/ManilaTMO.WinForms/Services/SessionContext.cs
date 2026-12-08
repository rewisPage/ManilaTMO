using ManilaTMO.WinForms.Models;

namespace ManilaTMO.WinForms.Services;

public sealed class SessionContext
{
    private readonly object _gate = new();
    private AuthenticatedSession? _current;
    private long _generation;
    private bool _attemptActive;

    public event EventHandler? SessionEnded;

    public AuthenticatedSession? Current { get { lock (_gate) return _current; } }
    public bool IsAuthenticated => Current is not null;

    internal bool TryBeginAttempt(out long generation)
    {
        bool ended;
        lock (_gate)
        {
            generation = _generation;
            if (_attemptActive) return false;
            ended = _current is not null;
            _current = null;
            generation = ++_generation;
            _attemptActive = true;
        }
        if (ended) SessionEnded?.Invoke(this, EventArgs.Empty);
        return true;
    }

    internal bool TryEstablish(long generation, AuthenticatedSession session, CancellationToken cancellationToken)
    {
        lock (_gate)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (!_attemptActive || generation != _generation) return false;
            _current = session;
            return true;
        }
    }

    internal void EndAttempt() { lock (_gate) _attemptActive = false; }

    // The decision to admit a commit is ordered against Clear/TryBeginAttempt.
    // Once admitted, a server commit may finish after logout; it always belongs
    // to this exact captured identity. No monitor is held while awaiting SQL.
    internal bool TryAuthorizeTicketCommit(AuthenticatedSession identity, CancellationToken token)
    {
        lock (_gate)
            return !token.IsCancellationRequested && ReferenceEquals(_current, identity);
    }

    // Same admission boundary as ticket commits; do not hold the session monitor during filesystem I/O.
    internal bool TryAuthorizeReportExport(AuthenticatedSession identity, CancellationToken token)
    {
        lock (_gate)
            return !token.IsCancellationRequested && ReferenceEquals(_current, identity);
    }

    internal void Clear()
    {
        bool ended;
        lock (_gate)
        {
            ended = _current is not null;
            _current = null;
            ++_generation; // A pending SQL/PBKDF2 operation must not restore the session.
        }
        if (ended) SessionEnded?.Invoke(this, EventArgs.Empty);
    }
}

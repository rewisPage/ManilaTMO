using ManilaTMO.WinForms.Models;

namespace ManilaTMO.WinForms.Services;

public sealed class SessionContext
{
    private readonly object _gate = new();
    private AuthenticatedSession? _current;
    private long _generation;
    private bool _attemptActive;

    public AuthenticatedSession? Current { get { lock (_gate) return _current; } }
    public bool IsAuthenticated => Current is not null;

    internal bool TryBeginAttempt(out long generation)
    {
        lock (_gate)
        {
            generation = _generation;
            if (_attemptActive) return false;
            _current = null;
            generation = ++_generation;
            _attemptActive = true;
            return true;
        }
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

    internal void Clear()
    {
        lock (_gate)
        {
            _current = null;
            ++_generation; // A pending SQL/PBKDF2 operation must not restore the session.
        }
    }
}

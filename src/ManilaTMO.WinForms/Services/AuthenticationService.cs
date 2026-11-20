using ManilaTMO.WinForms.Data;
using ManilaTMO.WinForms.Infrastructure;
using ManilaTMO.WinForms.Models;

namespace ManilaTMO.WinForms.Services;

public sealed class AuthenticationService
{
    private readonly IAuthenticationRepository _repository;
    private readonly Pbkdf2PasswordVerifier _verifier;
    private readonly SessionContext _session;
    private readonly IExceptionLogger _logger;

    public AuthenticationService(IAuthenticationRepository repository, Pbkdf2PasswordVerifier verifier,
        SessionContext session, IExceptionLogger logger)
    {
        _repository = repository;
        _verifier = verifier;
        _session = session;
        _logger = logger;
    }

    public async Task<AuthenticationResult> LoginAsync(string username, ReadOnlyMemory<char> password,
        CancellationToken cancellationToken = default)
    {
        if (!_session.TryBeginAttempt(out long generation))
        {
            cancellationToken.ThrowIfCancellationRequested();
            return AuthenticationResult.Unavailable();
        }
        char[] secret = [];
        try
        {
            cancellationToken.ThrowIfCancellationRequested();
            string normalized = username?.Trim() ?? "";
            if (normalized.Length is < 1 or > 50 || password.Length is < 1 or > 128)
                return AuthenticationResult.InvalidInput();
            // Copy before awaiting; the caller retains ownership of its input and should clear it.
            secret = password.ToArray();
            var account = await _repository.FindByUsernameAsync(normalized, cancellationToken).ConfigureAwait(false);
            cancellationToken.ThrowIfCancellationRequested();
            if (account is null || !account.AccountIsActive || !account.PersonnelIsActive)
                return AuthenticationResult.Rejected();

            // Cancellation cannot interrupt PBKDF2 itself. Await it before clearing its input.
            bool verified = await Task.Run(() => _verifier.Verify(secret, account.PasswordHash),
                cancellationToken).ConfigureAwait(false);
            cancellationToken.ThrowIfCancellationRequested();
            if (!verified) return AuthenticationResult.Rejected();
            string displayName = string.Join(" ", new[] { account.FirstName, account.MiddleName,
                account.LastName, account.Suffix }.Where(part => !string.IsNullOrWhiteSpace(part)));
            var identity = new AuthenticatedSession(account.UserAccountID, account.PersonnelID,
                account.PersonnelNumber, account.Username, displayName);
            return _session.TryEstablish(generation, identity, cancellationToken)
                ? AuthenticationResult.Success() : AuthenticationResult.Unavailable();
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested) { throw; }
        catch (Exception exception)
        {
            bool logged;
            try { logged = _logger.TryLog(exception, "Personnel authentication"); }
            catch { logged = false; } // A failing diagnostic sink must not replace the safe outcome.
            return AuthenticationResult.Unavailable(logged);
        }
        finally
        {
            Array.Clear(secret);
            _session.EndAttempt();
        }
    }

    public void Logout() => _session.Clear();
}

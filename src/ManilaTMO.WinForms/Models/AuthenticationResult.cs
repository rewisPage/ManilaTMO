namespace ManilaTMO.WinForms.Models;

public enum AuthenticationStatus { Success, InvalidInput, InvalidCredentials, Unavailable }

public sealed record AuthenticationResult(AuthenticationStatus Status, string Message, bool LogWritten = true)
{
    public bool IsAuthenticated => Status == AuthenticationStatus.Success;

    internal static AuthenticationResult Success() => new(AuthenticationStatus.Success, "Signed in successfully.");
    internal static AuthenticationResult InvalidInput() => new(AuthenticationStatus.InvalidInput,
        "Enter a username of 1 to 50 characters and a password of 1 to 128 characters.");
    internal static AuthenticationResult Rejected() => new(AuthenticationStatus.InvalidCredentials,
        "Unable to sign in with these credentials.");
    internal static AuthenticationResult Unavailable(bool logWritten = true) => new(AuthenticationStatus.Unavailable,
        "Sign-in could not be completed. Please try again.", logWritten);
}

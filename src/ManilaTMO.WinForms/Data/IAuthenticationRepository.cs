namespace ManilaTMO.WinForms.Data;

public interface IAuthenticationRepository
{
    Task<AuthenticationAccount?> FindByUsernameAsync(string username, CancellationToken cancellationToken);
}

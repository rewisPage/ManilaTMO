namespace ManilaTMO.WinForms.Data;

public interface IAuthenticationRepository
{
    Task<AuthenticationAccount?> FindByUsernameAsync(string username, CancellationToken cancellationToken);
    async Task<AuthenticationAccount?> FindBySessionAsync(Models.AuthenticatedSession actor, CancellationToken token)
    {
        var account = await FindByUsernameAsync(actor.Username, token).ConfigureAwait(false);
        return account?.UserAccountID == actor.UserAccountID && account.PersonnelID == actor.PersonnelID ? account : null;
    }
}

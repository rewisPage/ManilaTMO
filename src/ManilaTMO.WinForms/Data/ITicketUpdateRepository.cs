using ManilaTMO.WinForms.Models;

namespace ManilaTMO.WinForms.Data;

public interface ITicketUpdateRepository
{
    Task<TicketUpdateResult> LoadAsync(AuthenticatedSession actor, int ticketID, CancellationToken token);
    Task<TicketUpdateResult> UpdateAsync(AuthenticatedSession actor, TicketEditSnapshot original,
        TicketUpdateRequest request, Func<bool> authorizeCommit, CancellationToken token);
}

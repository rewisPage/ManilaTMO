using ManilaTMO.WinForms.Models;
using ManilaTMO.WinForms.Services;

namespace ManilaTMO.WinForms.Data;

internal interface ITicketDeleteRepository
{
    Task<TicketDeleteResult> LoadAsync(AuthenticatedSession actor, int ticketID, CancellationToken token);
    Task<TicketDeleteResult> DeleteAsync(AuthenticatedSession actor, TicketEditSnapshot original,
        TicketPasswordConfirmationService.Permit permit, Func<bool> authorizeCommit, CancellationToken token);
}

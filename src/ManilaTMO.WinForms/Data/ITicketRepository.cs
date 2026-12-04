using ManilaTMO.WinForms.Models;

namespace ManilaTMO.WinForms.Data;

public interface ITicketRepository
{
    Task<TicketSaveResult> CreateAsync(AuthenticatedSession actor, TicketCreateRequest request,
        Func<bool> authorizeCommit, CancellationToken token);
    Task<TicketReconciliationResult> ReconcileAsync(AuthenticatedSession actor,
        TicketCreateRequest request, CancellationToken token);
}

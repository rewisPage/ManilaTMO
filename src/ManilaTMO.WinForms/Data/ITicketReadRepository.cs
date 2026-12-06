using ManilaTMO.WinForms.Models;

namespace ManilaTMO.WinForms.Data;

public interface ITicketReadRepository
{
    Task<TicketReadResult<TicketPage>> SearchAsync(AuthenticatedSession actor, TicketSearch search, CancellationToken token);
    Task<TicketReadResult<TicketDetails>> GetDetailsAsync(AuthenticatedSession actor, int ticketID, CancellationToken token);
    Task<TicketReadResult<TicketPhotoReference>> GetPhotoReferenceAsync(AuthenticatedSession actor, int ticketID, CancellationToken token);
}

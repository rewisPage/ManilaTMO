using ManilaTMO.WinForms.Models;
namespace ManilaTMO.WinForms.Services;

public interface ITicketReadService : IDisposable
{
    bool IsCurrent { get; }
    event EventHandler? SessionEnded;
    Task<TicketReadResult<TicketPage>> SearchAsync(TicketSearch search, CancellationToken token = default);
    Task<TicketReadResult<TicketDetails>> GetDetailsAsync(int ticketID, CancellationToken token = default);
    Task<TicketReadResult<TicketPhotoResult>> GetPhotoAsync(int ticketID, CancellationToken token = default);
}

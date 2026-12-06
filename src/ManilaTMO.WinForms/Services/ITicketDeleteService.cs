using ManilaTMO.WinForms.Models;
namespace ManilaTMO.WinForms.Services;

public interface ITicketDeleteService : IDisposable
{
    bool IsCurrent { get; }
    bool RequiresReconciliation { get; }
    string CurrentAccount { get; }
    event EventHandler? SessionEnded;
    Task<TicketDeleteResult> LoadAsync(int ticketID, CancellationToken token = default);
    Task<TicketDeleteResult> VerifyAndDeleteAsync(ReadOnlyMemory<char> password, CancellationToken token = default);
    Task<TicketDeleteResult> CheckAsync(CancellationToken token = default);
}

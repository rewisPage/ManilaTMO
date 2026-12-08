using ManilaTMO.WinForms.Models;
namespace ManilaTMO.WinForms.Services;

internal interface ITicketPhotoReader
{
    Task<TicketPhotoResult> LoadStoredAsync(string? relativePath, CancellationToken token);
}

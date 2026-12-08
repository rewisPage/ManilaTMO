using ManilaTMO.WinForms.Models;

namespace ManilaTMO.WinForms.Services;

internal interface ITicketPhotoStore
{
    Task<TicketPhotoCaptureResult> CaptureAsync(string path, CancellationToken token);
    Task<PreparedTicketPhoto> PrepareAsync(TicketPhotoSelection photo, AuthenticatedSession actor, TicketCreateRequest request, CancellationToken token);
    Task<TicketPhotoResult> FinishAsync(PreparedTicketPhoto attempt, TicketSaveReceipt receipt);
    Task<string?> CleanupAsync(PreparedTicketPhoto attempt);
    Task<TicketPhotoResult> RecoverAsync(AuthenticatedSession actor, TicketCreateRequest request, TicketSaveReceipt receipt, CancellationToken token);
}

internal sealed class PreparedTicketPhoto(string id, string path, FileStream lease, PhotoMarker marker) : IDisposable
{
    internal string ID { get; } = id;
    internal string RelativePath { get; } = path;
    internal PhotoMarker Marker { get; } = marker;
    public void Dispose() => lease.Dispose();
}

internal sealed record PhotoMarker(int Version, string Attempt, string RelativePath, string Database,
    int Personnel, int Account, string TicketNumber, string RequestHash, int Length, string ContentHash);

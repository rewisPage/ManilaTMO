using ManilaTMO.WinForms.Models;

namespace ManilaTMO.WinForms.Services;

internal interface ITicketUpdatePhotoStore : ITicketPhotoReader
{
    Task<TicketPhotoCaptureResult> CaptureAsync(string path, CancellationToken token);
    Task<PreparedTicketUpdatePhoto> PrepareUpdateAsync(TicketPhotoSelection photo, AuthenticatedSession actor,
        TicketEditSnapshot original, TicketUpdateRequest request, CancellationToken token);
    Task<TicketPhotoResult> FinishUpdateAsync(PreparedTicketUpdatePhoto attempt, TicketEditSnapshot saved);
    Task<string?> CleanupUpdateAsync(PreparedTicketUpdatePhoto attempt);
    Task<TicketPhotoResult> RecoverUpdateAsync(AuthenticatedSession actor, TicketEditSnapshot current, CancellationToken token);
}
internal sealed record TicketUpdatePhotoMarker(int Version, string Kind, string Attempt, string RelativePath,
    string Database, int TicketID, string TicketNumber, int Personnel, int Account, string OriginalHash,
    string DesiredHash, int[] RetainedRows, int[] RemovedRows, int Length, string ContentHash);
internal sealed class PreparedTicketUpdatePhoto(TicketUpdatePhotoMarker marker, FileStream lease) : IDisposable
{
    internal TicketUpdatePhotoMarker Marker { get; } = marker;
    internal string RelativePath => Marker.RelativePath;
    public void Dispose() => lease.Dispose();
}

using ManilaTMO.WinForms.Models;

namespace ManilaTMO.WinForms.Services;

public interface ITicketUpdateService : IDisposable
{
    bool IsCurrent { get; }
    bool RequiresReconciliation { get; }
    event EventHandler? SessionEnded;
    Task<TicketUpdateResult> LoadAsync(int ticketID, CancellationToken token = default);
    Task<TicketUpdateResult> SaveAsync(TicketUpdateRequest request, CancellationToken token = default);
    Task<TicketUpdateResult> CheckAsync(CancellationToken token = default);
    Task<TicketPhotoResult> PreviewAsync(CancellationToken token = default);
    Task<TicketPhotoCaptureResult> CaptureAsync(string path, CancellationToken token = default);
    Task<TicketLookupResult<IReadOnlyList<DriverRecord>>> FindDriversAsync(string license, CancellationToken token = default);
    Task<TicketLookupResult<IReadOnlyList<VehicleRecord>>> FindVehiclesAsync(string plate, CancellationToken token = default);
    Task<TicketLookupResult<IReadOnlyList<TrafficEnforcerRecord>>> FindEnforcersAsync(string badge, string name, CancellationToken token = default);
    Task<TicketLookupResult<ViolationPage>> FindViolationsAsync(string text, int page = 1, CancellationToken token = default);
    Task<TicketLookupResult<IReadOnlyList<GeographicOption>>> ManilaBarangaysAsync(CancellationToken token = default);
}

using ManilaTMO.WinForms.Models;

namespace ManilaTMO.WinForms.Services;

public interface ITicketEntryService : IDisposable
{
    bool IsCurrent { get; }
    bool RequiresReconciliation { get; }
    AuthenticatedSession? Encoder { get; }
    event EventHandler? SessionEnded;
    Task<TicketLookupResult<IReadOnlyList<DriverRecord>>> FindDriversAsync(string license, CancellationToken token = default);
    Task<TicketLookupResult<IReadOnlyList<VehicleRecord>>> FindVehiclesAsync(string plate, CancellationToken token = default);
    Task<TicketLookupResult<IReadOnlyList<TrafficEnforcerRecord>>> FindEnforcersAsync(string badge, string name, CancellationToken token = default);
    Task<TicketLookupResult<ViolationPage>> FindViolationsAsync(string text, int page = 1, string category = "", CancellationToken token = default);
    Task<TicketLookupResult<IReadOnlyList<GeographicOption>>> ManilaBarangaysAsync(CancellationToken token = default);
    Task<TicketSaveResult> CreateAsync(TicketCreateRequest request, CancellationToken token = default);
    Task<TicketReconciliationResult> ReconcileAsync(TicketCreateRequest request, CancellationToken token = default);
}

public interface ITicketPhotoEntryService
{
    Task<TicketPhotoCaptureResult> CapturePhotoAsync(string sourcePath, CancellationToken token = default);
    Task<TicketPhotoResult> CheckPhotoAsync(CancellationToken token = default);
}

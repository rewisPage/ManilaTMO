using ManilaTMO.WinForms.Models;

namespace ManilaTMO.WinForms.Data;

public interface IVehicleRepository
{
    Task<IReadOnlyList<VehicleRecord>> SearchAsync(VehicleSearch search, CancellationToken token);
    Task<VehicleRecord?> ReadAsync(int id, CancellationToken token);
    Task<int?> CreateAsync(AuthenticatedSession actor, VehicleEdit edit, CancellationToken token);
    Task<bool> UpdateAsync(AuthenticatedSession actor, VehicleRecord original, VehicleEdit edit, CancellationToken token);
    Task<bool> DeactivateAsync(AuthenticatedSession actor, VehicleRecord original, CancellationToken token);
}

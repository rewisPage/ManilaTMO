using ManilaTMO.WinForms.Models;

namespace ManilaTMO.WinForms.Data;

public interface IDriverRepository
{
    Task<IReadOnlyList<DriverRecord>> SearchAsync(DriverSearch search, DateOnly asOf, CancellationToken token);
    Task<DriverRecord?> ReadAsync(int id, DateOnly asOf, CancellationToken token);
    Task<IReadOnlyList<LicenseTypeOption>> LicenseTypesAsync(CancellationToken token);
    Task<int?> CreateAsync(AuthenticatedSession actor, DriverEdit edit, CancellationToken token);
    Task<bool> UpdateAsync(AuthenticatedSession actor, DriverRecord original, DriverEdit edit, CancellationToken token);
    Task<bool> DeactivateAsync(AuthenticatedSession actor, DriverRecord original, CancellationToken token);
}

using ManilaTMO.WinForms.Models;
namespace ManilaTMO.WinForms.Data;

public interface ITrafficEnforcerRepository
{
    Task<IReadOnlyList<TrafficEnforcerRecord>> SearchAsync(TrafficEnforcerSearch search, CancellationToken token);
    Task<TrafficEnforcerRecord?> ReadAsync(int id, CancellationToken token);
    Task<TrafficEnforcerRecord?> FindBadgeAsync(string badge, CancellationToken token);
    Task<int?> CreateAsync(AuthenticatedSession actor, TrafficEnforcerEdit edit, CancellationToken token);
    Task<bool> UpdateAsync(AuthenticatedSession actor, TrafficEnforcerRecord original, TrafficEnforcerEdit edit, CancellationToken token);
    Task<bool> DeactivateAsync(AuthenticatedSession actor, TrafficEnforcerRecord original, CancellationToken token);
}

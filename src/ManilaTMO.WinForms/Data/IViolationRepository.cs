using ManilaTMO.WinForms.Models;
namespace ManilaTMO.WinForms.Data;

public interface IViolationRepository
{
    Task<ViolationPage> SearchAsync(ViolationSearch search, CancellationToken token);
    Task<IReadOnlyList<string>> CategoriesAsync(CancellationToken token);
    Task<ViolationRecord?> ReadAsync(int id, CancellationToken token);
    Task<ViolationRecord?> FindCodeAsync(string code, CancellationToken token);
    Task<int?> CreateAsync(AuthenticatedSession actor, ViolationEdit edit, CancellationToken token);
    Task<bool> UpdateAsync(AuthenticatedSession actor, ViolationRecord original, ViolationEdit edit, CancellationToken token);
    Task<bool> DeactivateAsync(AuthenticatedSession actor, ViolationRecord original, CancellationToken token);
}

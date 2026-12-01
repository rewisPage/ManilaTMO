using ManilaTMO.WinForms.Models;

namespace ManilaTMO.WinForms.Data;

public interface IPersonnelRepository
{
    Task<IReadOnlyList<PersonnelRecord>> SearchAsync(PersonnelSearch field, string text, CancellationToken token);
    Task<PersonnelRecord?> ReadOwnAsync(AuthenticatedSession identity, CancellationToken token);
    Task<bool> SaveOwnAsync(AuthenticatedSession identity, ProfileEdit original, ProfileEdit edit, CancellationToken token);
}

public interface IGeographyRepository
{
    Task<IReadOnlyList<GeographicOption>> RegionsAsync(CancellationToken token);
    Task<IReadOnlyList<GeographicOption>> CitiesAsync(string region, CancellationToken token);
    Task<IReadOnlyList<GeographicOption>> BarangaysAsync(string region, string city, CancellationToken token);
    Task<IReadOnlyList<GeographicOption>> ProvincesAsync(string region, CancellationToken token);
    Task<IReadOnlyList<GeographicOption>> CitiesAsync(string region, string? province, CancellationToken token);
    Task<bool> MatchesAsync(int location, string region, string? province, string city, CancellationToken token);
}

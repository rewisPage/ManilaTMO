namespace ManilaTMO.WinForms.Models;

public enum TrafficEnforcerStatusFilter { Active, Inactive, All }
public sealed record TrafficEnforcerSearch(string Badge = "", string Name = "", TrafficEnforcerStatusFilter Status = TrafficEnforcerStatusFilter.Active);
public sealed record TrafficEnforcerEdit(string BadgeNumber, string FirstName, string? MiddleName, string LastName, string? Suffix);
public sealed record TrafficEnforcerRecord(int TrafficEnforcerID, TrafficEnforcerEdit Details, bool IsActive, DateTime CreatedAt, DateTime? UpdatedAt)
{
    public string BadgeNumber => Details.BadgeNumber;
    public string FirstName => Details.FirstName;
    public string? MiddleName => Details.MiddleName;
    public string LastName => Details.LastName;
    public string? Suffix => Details.Suffix;
    public string FullName => string.Join(" ", new[] { FirstName, MiddleName, LastName, Suffix }.Where(s => !string.IsNullOrEmpty(s)));
    public string Status => IsActive ? "Active" : "Inactive";
}
public sealed record TrafficEnforcerResult<T>(T? Value, string Message, bool Success, IReadOnlyDictionary<string, string>? Errors = null, bool RequiresReload = false)
{
    public static TrafficEnforcerResult<T> Ok(T value, string message = "") => new(value, message, true);
    public static TrafficEnforcerResult<T> Fail(string message, IReadOnlyDictionary<string, string>? errors = null, bool reload = false) => new(default, message, false, errors, reload);
}

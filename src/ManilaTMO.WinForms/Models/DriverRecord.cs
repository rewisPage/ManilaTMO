namespace ManilaTMO.WinForms.Models;

public enum DriverStatusFilter { Active, Inactive, All }
public sealed record DriverSearch(string LicenseNumber = "", string LastName = "", int? Age = null,
    DriverStatusFilter Status = DriverStatusFilter.Active);
public sealed record LicenseTypeOption(byte ID, string Name, bool IsActive);

public sealed record DriverEdit
{
    public string LicenseNumber { get; init; } = "";
    public byte LicenseTypeID { get; init; }
    public string FirstName { get; init; } = "";
    public string? MiddleName { get; init; }
    public string LastName { get; init; } = "";
    public string? Suffix { get; init; }
    public DateOnly? DateOfBirth { get; init; }
    public string Gender { get; init; } = "";
    public string CivilStatus { get; init; } = "";
    public ProfileEdit Contact { get; init; } = new(null, "", 0, "", null, null, null);
    public string RegionCode { get; init; } = "";
    public string? ProvinceCode { get; init; }
    public string CityCode { get; init; } = "";
}

public sealed record DriverRecord(int DriverID, DriverEdit Details, bool IsActive,
    DateTime CreatedAt, DateTime? UpdatedAt, string LicenseTypeName,
    string RegionName, string? ProvinceName, string CityName, string BarangayName, int CurrentAge)
{
    public string LicenseNumber => Details.LicenseNumber;
    public string DisplayName => string.Join(" ", new[] { Details.FirstName, Details.MiddleName, Details.LastName, Details.Suffix }
        .Where(s => !string.IsNullOrWhiteSpace(s)));
    public string Gender => Details.Gender;
    public string Status => IsActive ? "Active" : "Inactive";
}

public sealed record DriverResult<T>(T? Value, string Message, bool Success,
    IReadOnlyDictionary<string, string>? Errors = null, bool RequiresReload = false)
{
    public static DriverResult<T> Ok(T value, string message = "") => new(value, message, true);
    public static DriverResult<T> Fail(string message, IReadOnlyDictionary<string, string>? errors = null,
        bool reload = false) => new(default, message, false, errors, reload);
}

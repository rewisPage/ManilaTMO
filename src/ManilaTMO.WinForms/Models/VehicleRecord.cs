namespace ManilaTMO.WinForms.Models;

public enum VehicleStatusFilter { Active, Inactive, All }
public sealed record VehicleSearch(string PlateNumber = "", string OwnerLicenseNumber = "", VehicleStatusFilter Status = VehicleStatusFilter.Active);
public sealed record VehicleEdit(string PlateNumber, string VehicleType, string VehicleColor, string VehicleMake, string OwnerLicenseNumber);
public sealed record VehicleRecord(int VehicleID, VehicleEdit Details, bool IsActive, DateTime CreatedAt,
    DateTime? UpdatedAt, string OwnerName, bool OwnerIsActive, bool HasTickets)
{
    public string PlateNumber => Details.PlateNumber;
    public string VehicleType => Details.VehicleType;
    public string VehicleColor => Details.VehicleColor;
    public string VehicleMake => Details.VehicleMake;
    public string OwnerLicenseNumber => Details.OwnerLicenseNumber;
    public string OwnerStatus => OwnerIsActive ? "Active" : "Inactive";
    public string Status => IsActive ? "Active" : "Inactive";
}
public sealed record VehicleResult<T>(T? Value, string Message, bool Success,
    IReadOnlyDictionary<string, string>? Errors = null, bool RequiresReload = false)
{
    public static VehicleResult<T> Ok(T value, string message = "") => new(value, message, true);
    public static VehicleResult<T> Fail(string message, IReadOnlyDictionary<string, string>? errors = null,
        bool reload = false) => new(default, message, false, errors, reload);
}

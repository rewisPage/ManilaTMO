namespace ManilaTMO.WinForms.Models;

public enum ReportId { R01 = 1, R02, R03, R04, R05, R06, R07, R08, R09, R10 }
public enum ReportStatusFilter { Active, Inactive, All }
public enum ReportLoadStatus { Success, ValidationFailure, SessionEnded, Cancelled, TechnicalFailure }
public enum ReportLookup { Gender, Color, Make, Category, ManilaBarangay }

public sealed record ReportRequest(ReportId ReportId, ReportStatusFilter? Status = null,
    int? Age = null, string Gender = "", string Color = "", string Make = "", string LastName = "",
    string Text = "", string Category = "", decimal? MinimumFine = null, decimal? MaximumFine = null,
    DateOnly? FromDate = null, DateOnly? ToDate = null, int? BarangayId = null, string Street = "",
    string Search = "", int? DriverId = null);
public sealed record ReportDriverSelection(int DriverId, string LicenseNumber, string DriverName)
{
    public string Label => DriverId == 0 ? DriverName : DriverName + " | " + LicenseNumber;
}
public sealed record ReportOption(string Value, string Label);
public sealed record ReportResult<T>(ReportLoadStatus Status, T? Value = default, string Message = "")
{
    public bool Success => Status == ReportLoadStatus.Success;
}

// All row values are immutable scalar values. Identity keys are not automatically display columns.
public abstract record ReportRow;
public sealed record DriverAgeReportRow(int DriverID, string LicenseNumber, string DriverName,
    string LicenseType, DateOnly DateOfBirth, int Age, bool IsActive) : ReportRow;
public sealed record MunicipalityReportRow(string CityCode, string City, string? Province, string Region) : ReportRow;
public sealed record DriverGenderReportRow(int DriverID, string Gender, string LicenseNumber,
    string DriverName, bool IsActive) : ReportRow;
public sealed record VehicleReportRow(int VehicleID, string Color, string PlateNumber, string VehicleType,
    string Make, string OwnerLicenseNumber, string OwnerName, bool IsActive) : ReportRow;
public sealed record PersonnelReportRow(int PersonnelID, string PersonnelNumber, string LastName,
    string FirstName, string? MiddleName, string? Suffix, bool IsActive) : ReportRow;
public sealed record ViolationReportRow(int ViolationID, string ViolationCode, string ViolationName,
    string Description, string Category, decimal FineAmount, bool IsActive) : ReportRow;
public sealed record DriverViolationReportRow(int TicketViolationID, int TicketID, DateTime IncidentDateTime,
    string TicketNumber, int ViolationID, string RecordedName, decimal RecordedFine, string Barangay,
    string Street, string DriverLicenseNumber, string DriverName, string PlateNumber,
    string EncoderPersonnelNumber, string EncoderName) : ReportRow;

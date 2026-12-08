using System.Globalization;
using System.Reflection;

namespace ManilaTMO.WinForms.Models;

public sealed class ReportColumn
{
    private readonly PropertyInfo _property;
    public string Key => _property.Name;
    public string Header { get; }
    public Type DataType => _property.PropertyType;
    public bool Nullable { get; }
    public string Format { get; }
    internal ReportColumn(Type rowType, string key, string header, bool nullable = false, string format = "")
    {
        _property = rowType.GetProperty(key) ?? throw new ArgumentException("Unknown report column.", nameof(key));
        Header = header; Nullable = nullable; Format = format;
    }
    public object? GetValue(ReportRow row) => _property.GetValue(row);
    public string FormatValue(ReportRow row)
    {
        object? value = GetValue(row);
        return value switch
        {
            null => "—",
            bool active => active ? "Active" : "Inactive",
            decimal amount => "PHP " + amount.ToString("N2", CultureInfo.GetCultureInfo("en-PH")),
            DateOnly day => day.ToString("dd MMM yyyy", CultureInfo.InvariantCulture),
            DateTime time => time.ToString("dd MMM yyyy HH:mm:ss", CultureInfo.InvariantCulture),
            _ => Convert.ToString(value, CultureInfo.InvariantCulture) ?? ""
        };
    }
}

public sealed class ReportDefinition
{
    public ReportId Id { get; }
    public string Identifier => $"R-{(int)Id:00}";
    public string Title { get; }
    public Type RowType { get; }
    public IReadOnlyList<ReportColumn> Columns { get; }
    public string SortDescription { get; }
    public IReadOnlyList<string> AllowedFilters => Array.AsReadOnly(Id switch
    {
        ReportId.R01 => new[] { "Status", "Age", "Search" }, ReportId.R02 => ["Status", "Search"],
        ReportId.R03 => ["Status", "Gender", "Search"], ReportId.R04 => ["Status", "Color", "Search"],
        ReportId.R05 => ["Status", "Make", "Search"], ReportId.R06 => ["Status", "LastName", "Search"],
        ReportId.R07 => ["Status", "Text", "Category", "Search"], ReportId.R08 => ["Status", "MinimumFine", "MaximumFine", "Category", "Search"],
        ReportId.R09 => ["FromDate", "ToDate", "DriverId"], ReportId.R10 => ["FromDate", "ToDate", "BarangayId", "Street", "DriverId"],
        _ => throw new InvalidOperationException("Unknown report.")
    });
    public ReportStatusFilter? DefaultStatus => Id >= ReportId.R09 ? null
        : Id == ReportId.R06 ? ReportStatusFilter.All : ReportStatusFilter.Active;
    private ReportDefinition(ReportId id, string title, Type rowType, string sort, params ReportColumn[] columns)
        => (Id, Title, RowType, SortDescription, Columns) = (id, title, rowType, sort, Array.AsReadOnly(columns));

    private static ReportColumn C<T>(string key, string header, bool nullable = false, string format = "") where T : ReportRow
        => new(typeof(T), key, header, nullable, format);
    private static ReportColumn[] Vehicles(bool byMake) =>
    [
        C<VehicleReportRow>(byMake ? "Make" : "Color", byMake ? "Make" : "Color"),
        C<VehicleReportRow>("PlateNumber", "Plate Number"), C<VehicleReportRow>("VehicleType", "Vehicle Type"),
        C<VehicleReportRow>(byMake ? "Color" : "Make", byMake ? "Color" : "Make"),
        C<VehicleReportRow>("OwnerLicenseNumber", "Registered Owner License Number"),
        C<VehicleReportRow>("OwnerName", "Registered Owner Name"), C<VehicleReportRow>("IsActive", "Vehicle Status")
    ];
    private static ReportColumn[] Violations(bool byFine)
    {
        var columns = new[] { C<ViolationReportRow>("ViolationID", "Violation ID"), C<ViolationReportRow>("ViolationCode", "Violation Code"),
            C<ViolationReportRow>("ViolationName", "Violation Name"), C<ViolationReportRow>("Description", "Description"),
            C<ViolationReportRow>("Category", "Category"), C<ViolationReportRow>("FineAmount", "Current Fine", format: "PHP N2"),
            C<ViolationReportRow>("IsActive", "Status") };
        return byFine ? [columns[5], .. columns.Take(5), columns[6]] : columns;
    }
    private static ReportColumn[] Charges(bool byLocation)
    {
        var columns = new[] { C<DriverViolationReportRow>("IncidentDateTime", "Incident Date/Time", format: "dd MMM yyyy HH:mm:ss"),
            C<DriverViolationReportRow>("TicketNumber", "Ticket Number"), C<DriverViolationReportRow>("ViolationID", "Charged Violation ID"),
            C<DriverViolationReportRow>("RecordedName", "Recorded Violation Name"), C<DriverViolationReportRow>("RecordedFine", "Recorded Fine", format: "PHP N2"),
            C<DriverViolationReportRow>("Barangay", "Manila Barangay"), C<DriverViolationReportRow>("Street", "Street / Road / Landmark"),
            C<DriverViolationReportRow>("DriverLicenseNumber", "Driver License Number"), C<DriverViolationReportRow>("DriverName", "Driver Name"),
            C<DriverViolationReportRow>("PlateNumber", "Vehicle Plate"), C<DriverViolationReportRow>("EncoderPersonnelNumber", "Encoding Personnel Number"),
            C<DriverViolationReportRow>("EncoderName", "Encoding Personnel Name") };
        return byLocation ? [columns[5], columns[6], .. columns.Take(5), .. columns.Skip(7)] : columns;
    }
    public static IReadOnlyList<ReportDefinition> All { get; } = Array.AsReadOnly(new[]
    {
        new ReportDefinition(ReportId.R01, "List of Drivers by Age", typeof(DriverAgeReportRow), "Age, Last Name, First Name, Driver ID",
            C<DriverAgeReportRow>("LicenseNumber", "License Number"), C<DriverAgeReportRow>("DriverName", "Driver Name"),
            C<DriverAgeReportRow>("LicenseType", "License / Permit Type"), C<DriverAgeReportRow>("DateOfBirth", "Date of Birth", format: "dd MMM yyyy"),
            C<DriverAgeReportRow>("Age", "Age"), C<DriverAgeReportRow>("IsActive", "Status")),
        new ReportDefinition(ReportId.R02, "List of City or Municipality", typeof(MunicipalityReportRow), "City / Municipality, Region, Province, City Code",
            C<MunicipalityReportRow>("City", "City / Municipality"), C<MunicipalityReportRow>("Province", "Province", true),
            C<MunicipalityReportRow>("Region", "Region"), C<MunicipalityReportRow>("CityCode", "City / Municipality PSGC Code")),
        new ReportDefinition(ReportId.R03, "List of Drivers by Gender", typeof(DriverGenderReportRow), "Gender, Last Name, First Name, Driver ID",
            C<DriverGenderReportRow>("Gender", "Gender"), C<DriverGenderReportRow>("LicenseNumber", "License Number"),
            C<DriverGenderReportRow>("DriverName", "Driver Name"), C<DriverGenderReportRow>("IsActive", "Status")),
        new ReportDefinition(ReportId.R04, "List of Vehicles by Color", typeof(VehicleReportRow), "Color, Plate Number, Vehicle ID", Vehicles(false)),
        new ReportDefinition(ReportId.R05, "List of Vehicles by Make", typeof(VehicleReportRow), "Make, Plate Number, Vehicle ID", Vehicles(true)),
        new ReportDefinition(ReportId.R06, "List of Agency Personnel by Last Name", typeof(PersonnelReportRow), "Last Name, First Name, Personnel Number, Personnel ID",
            C<PersonnelReportRow>("PersonnelNumber", "Personnel Number"), C<PersonnelReportRow>("LastName", "Last Name"),
            C<PersonnelReportRow>("FirstName", "First Name"), C<PersonnelReportRow>("MiddleName", "Middle Name", true),
            C<PersonnelReportRow>("Suffix", "Suffix", true), C<PersonnelReportRow>("IsActive", "Status")),
        new ReportDefinition(ReportId.R07, "List of Violations by Name", typeof(ViolationReportRow), "Violation Name, Violation Code, Violation ID", Violations(false)),
        new ReportDefinition(ReportId.R08, "List of Violations by Fine Amount", typeof(ViolationReportRow), "Current Fine, Violation Name, Violation Code, Violation ID", Violations(true)),
        new ReportDefinition(ReportId.R09, "List of Driver Violations by Date", typeof(DriverViolationReportRow), "Incident Date/Time, Ticket ID, Charge ID", Charges(false)),
        new ReportDefinition(ReportId.R10, "List of Driver Violations by Location", typeof(DriverViolationReportRow), "Barangay, Barangay Code, Street, Incident Date/Time, Ticket ID, Charge ID", Charges(true))
    });
    public static ReportDefinition Get(ReportId id) => All.Single(d => d.Id == id);
}

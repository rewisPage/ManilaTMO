using System.Globalization;

namespace ManilaTMO.WinForms.Models;

public sealed class ReportSnapshot
{
    public ReportDefinition Definition { get; }
    public ReportId ReportId => Definition.Id;
    public string Title => Definition.Title;
    public ReportRequest AppliedFilters { get; }
    public IReadOnlyList<string> FilterDescriptions { get; }
    public IReadOnlyList<ReportColumn> Columns => Definition.Columns;
    public IReadOnlyList<ReportRow> Rows { get; }
    public DateTimeOffset ReferenceTime { get; }
    public DateOnly ReferenceDate => DateOnly.FromDateTime(ReferenceTime.DateTime);
    public DateTimeOffset LoadedAt { get; }
    public string? AppliedBarangayLabel { get; }
    public ReportDriverSelection? AppliedDriver { get; }
    public long TotalCount => Rows.Count;
    public bool IncludesAllMatchingRows => true;
    internal ReportSnapshot(ReportRequest request, IEnumerable<ReportRow> rows, DateTimeOffset reference, DateTimeOffset loaded, string? barangayLabel = null, ReportDriverSelection? driver = null)
    {
        Definition = ReportDefinition.Get(request.ReportId);
        AppliedFilters = request;
        AppliedBarangayLabel = barangayLabel;
        AppliedDriver = driver;
        var copy = rows.ToArray();
        if (copy.Any(row => row is null || row.GetType() != Definition.RowType)) throw new ArgumentException("Report row type mismatch.", nameof(rows));
        Rows = Array.AsReadOnly(copy);
        ReferenceTime = reference.ToOffset(TimeSpan.FromHours(8)); LoadedAt = loaded.ToOffset(TimeSpan.FromHours(8));
        var filters = new List<string>();
        if (request.Search.Length > 0) filters.Add("Search: " + request.Search);
        if (request.DriverId is { } driverId) filters.Add(driver is null ? "Driver reference ID: " + driverId : "Driver: " + driver.Label);
        if (request.Status is { } status) filters.Add((ReportId == ReportId.R02 ? "Residential municipalities from drivers: " : "Status: ") + status);
        if (request.Age is { } age) filters.Add("Age: " + age);
        foreach (var (label, value) in new[] { ("Gender", request.Gender), ("Color", request.Color), ("Make", request.Make),
            ("Last name contains", request.LastName), ("Code/name contains", request.Text), ("Category", request.Category), ("Street/landmark contains", request.Street) })
            if (value.Length > 0) filters.Add(label + ": " + value);
        if (request.MinimumFine is { } min) filters.Add("Minimum current fine: PHP " + min.ToString("N2", CultureInfo.GetCultureInfo("en-PH")));
        if (request.MaximumFine is { } max) filters.Add("Maximum current fine: PHP " + max.ToString("N2", CultureInfo.GetCultureInfo("en-PH")));
        if (request.FromDate is { } from) filters.Add("Incident date from: " + from.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
        if (request.ToDate is { } to) filters.Add("Incident date through: " + to.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
        if (request.BarangayId is { } barangay) filters.Add(barangayLabel is null ? "Manila barangay reference ID: " + barangay : "Manila barangay: " + barangayLabel);
        if (ReportId >= ReportId.R09) filters.Add("Non-deleted tickets; inactive historical references included. Manila incident times.");
        if (ReportId == ReportId.R01) filters.Add("Age as of: " + ReferenceDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
        FilterDescriptions = filters.AsReadOnly();
    }

    // The caller captures this option from the protected lookup at Load time.
    // Enrichment never changes rows, applied IDs, timestamps, columns or their ordering.
    public ReportSnapshot WithBarangayLabel(ReportOption selection)
    {
        if (AppliedFilters.BarangayId is not { } id || !int.TryParse(selection.Value, NumberStyles.None,
            CultureInfo.InvariantCulture, out int selectedId) || selectedId != id || string.IsNullOrWhiteSpace(selection.Label))
            throw new ArgumentException("The barangay label must match the applied filter.", nameof(selection));
        return new(AppliedFilters, Rows, ReferenceTime, LoadedAt, selection.Label, AppliedDriver);
    }

    public ReportSnapshot WithDriver(ReportDriverSelection selection)
    {
        if (AppliedFilters.DriverId != selection.DriverId || selection.DriverId <= 0
            || string.IsNullOrWhiteSpace(selection.LicenseNumber) || string.IsNullOrWhiteSpace(selection.DriverName))
            throw new ArgumentException("Driver selection must match the applied filter.", nameof(selection));
        return new(AppliedFilters, Rows, ReferenceTime, LoadedAt, AppliedBarangayLabel, selection);
    }
}

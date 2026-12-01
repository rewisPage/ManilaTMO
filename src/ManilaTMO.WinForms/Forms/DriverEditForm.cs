using System.ComponentModel;
using ManilaTMO.WinForms.Models;
using ManilaTMO.WinForms.Services;

namespace ManilaTMO.WinForms.Forms;

public partial class DriverEditForm : Form
{
    private readonly DriverService? _service;
    private readonly CancellationTokenSource _lifetime = new();
    private int? _id;
    private bool _closed, _busy, _loading, _loaded, _dirty, _inactive, _mustReload;
    public event EventHandler? DriverSaved;
    public DriverEditForm() => InitializeComponent();
    public DriverEditForm(DriverService service, int? id = null) : this() => (_service, _id) = (service, id);
    private bool Alive => !_closed && _service?.IsCurrent == true;
    protected override async void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
        if (!Alive) { Enabled = false; BeginInvoke(new Action(Close)); return; }
        await LoadRecordAsync();
    }
    private void Busy(bool busy)
    {
        _busy = busy; fieldsPanel.Enabled = !busy && _loaded && !_inactive && !_mustReload;
        saveButton.Enabled = !busy && _loaded && !_inactive && !_mustReload;
        reloadButton.Enabled = !busy;
    }
    private static void Bind(ComboBox box, IReadOnlyList<GeographicOption> options, string? selected = null)
    {
        box.DataSource = options.ToList(); box.DisplayMember = nameof(GeographicOption.Name); box.ValueMember = nameof(GeographicOption.Code);
        box.SelectedIndex = -1; if (selected is not null) box.SelectedValue = selected;
    }
    private static string Code(ComboBox box) => (box.SelectedItem as GeographicOption)?.Code ?? "";
    private string? Province => Code(provinceComboBox) is { Length: > 0 } code ? code : null;
    private async Task LoadRecordAsync()
    {
        if (!Alive || _busy) return;
        _loading = true; _loaded = false; Busy(true); errorProvider.Clear(); statusLabel.Text = "Loading driver details…";
        try
        {
            // An uncertain create is resolved by exact lookup before another save is allowed.
            if (_id is null && _mustReload)
            {
                var existing = await _service!.SearchAsync(new(licenseTextBox.Text, Status: DriverStatusFilter.All), _lifetime.Token);
                if (!Alive) return;
                if (!existing.Success) { statusLabel.Text = existing.Message; return; }
                _id = existing.Value!.SingleOrDefault()?.DriverID;
            }
            DriverRecord? row = null;
            if (_id is int id)
            {
                var result = await _service!.LoadAsync(id, _lifetime.Token);
                if (!Alive) return;
                if (!result.Success) { statusLabel.Text = result.Message; return; }
                row = result.Value!;
            }
            var types = await _service!.LicenseTypesAsync(_lifetime.Token);
            if (!Alive) return;
            var regions = await _service.RegionsAsync(_lifetime.Token);
            if (!Alive) return;
            if (!types.Success || !regions.Success) { statusLabel.Text = "Reference choices could not be loaded. Reload to retry."; return; }
            licenseTypeComboBox.DataSource = types.Value!.Where(t => t.IsActive || t.ID == row?.Details.LicenseTypeID).ToList();
            licenseTypeComboBox.DisplayMember = nameof(LicenseTypeOption.Name); licenseTypeComboBox.ValueMember = nameof(LicenseTypeOption.ID);
            licenseTypeComboBox.SelectedIndex = -1;
            Bind(regionComboBox, regions.Value!);
            Bind(provinceComboBox, []); Bind(cityComboBox, []); Bind(barangayComboBox, []);
            if (row is not null)
            {
                if (row.Details.DateOfBirth!.Value.ToDateTime(TimeOnly.MinValue) < birthDatePicker.MinDate)
                { statusLabel.Text = "Stored birth date is outside this date control's supported range. No changes can be saved."; return; }
                Populate(row);
                var provinces = await _service.ProvincesAsync(row.Details.RegionCode, _lifetime.Token);
                if (!Alive) return;
                var cities = await _service.CitiesAsync(row.Details.RegionCode, row.Details.ProvinceCode, _lifetime.Token);
                if (!Alive) return;
                var barangays = await _service.BarangaysAsync(row.Details.RegionCode, row.Details.CityCode, _lifetime.Token);
                if (!Alive) return;
                if (!provinces.Success || !cities.Success || !barangays.Success) { statusLabel.Text = "Address choices could not be loaded. Reload to retry."; return; }
                regionComboBox.SelectedValue = row.Details.RegionCode;
                Bind(provinceComboBox, provinces.Value!, row.Details.ProvinceCode ?? "");
                Bind(cityComboBox, cities.Value!, row.Details.CityCode);
                Bind(barangayComboBox, barangays.Value!, row.Details.Contact.GeographicLocationID.ToString());
                provinceComboBox.Enabled = !(provinces.Value!.Count == 1 && provinces.Value[0].Code == "");
                if (barangayComboBox.SelectedItem is null) { statusLabel.Text = "Stored address is unavailable. Reload to retry."; return; }
            }
            else
            {
                licenseTextBox.Clear(); firstNameTextBox.Clear(); middleNameTextBox.Clear(); lastNameTextBox.Clear(); suffixTextBox.Clear();
                birthDatePicker.Checked = false; genderComboBox.Text = ""; civilStatusComboBox.Text = "";
                houseTextBox.Clear(); streetTextBox.Clear(); zipTextBox.Clear(); mobileTextBox.Clear(); landlineTextBox.Clear(); emailTextBox.Clear();
            }
            _inactive = row is { IsActive: false };
            licenseTextBox.ReadOnly = row is not null;
            metadataLabel.Text = row is null ? "New driver · Required fields are marked *" :
                $"Driver #{row.DriverID} · {row.Status} · Created {row.CreatedAt:dd MMM yyyy HH:mm} · Updated {row.UpdatedAt?.ToString("dd MMM yyyy HH:mm") ?? "—"}";
            statusLabel.Text = _inactive ? "Inactive record: view only. Historical links are retained." : "Enter driver details, then Save. The license number cannot change after registration.";
            _loaded = true; _mustReload = false; _dirty = false; UpdateAge(); UpdateLicenseHint();
        }
        finally { if (Alive) { _loading = false; Busy(false); } }
    }
    private void Populate(DriverRecord row)
    {
        var e = row.Details; licenseTextBox.Text = e.LicenseNumber; licenseTypeComboBox.SelectedValue = e.LicenseTypeID;
        firstNameTextBox.Text = e.FirstName; middleNameTextBox.Text = e.MiddleName; lastNameTextBox.Text = e.LastName; suffixTextBox.Text = e.Suffix;
        birthDatePicker.Value = e.DateOfBirth!.Value.ToDateTime(TimeOnly.MinValue); birthDatePicker.Checked = true;
        genderComboBox.Text = e.Gender; civilStatusComboBox.Text = e.CivilStatus;
        houseTextBox.Text = e.Contact.HouseNumber; streetTextBox.Text = e.Contact.StreetSubdivision; zipTextBox.Text = e.Contact.ZipCode;
        mobileTextBox.Text = e.Contact.MobileNumber; landlineTextBox.Text = e.Contact.LandlineNumber; emailTextBox.Text = e.Contact.Email;
    }
    private async void geographyChanged(object? sender, EventArgs e)
    {
        if (_loading || !Alive || _busy) return;
        _dirty = true; _loading = true; Busy(true); errorProvider.Clear();
        try
        {
            if (ReferenceEquals(sender, regionComboBox))
            {
                Bind(provinceComboBox, []); Bind(cityComboBox, []); Bind(barangayComboBox, []);
                var provinces = await _service!.ProvincesAsync(Code(regionComboBox), _lifetime.Token);
                if (!Alive) return;
                if (!provinces.Success) { statusLabel.Text = provinces.Message + " Select the region again to retry."; return; }
                Bind(provinceComboBox, provinces.Value!); provinceComboBox.Enabled = true;
                if (provinces.Value!.Count == 1 && provinces.Value[0].Code == "")
                { provinceComboBox.SelectedIndex = 0; provinceComboBox.Enabled = false; }
                else { statusLabel.Text = "Select a province or No province, then a city/municipality."; return; }
            }
            if (ReferenceEquals(sender, regionComboBox) || ReferenceEquals(sender, provinceComboBox))
            {
                Bind(cityComboBox, []); Bind(barangayComboBox, []);
                var cities = await _service!.CitiesAsync(Code(regionComboBox), Province, _lifetime.Token);
                if (!Alive) return;
                if (cities.Success) Bind(cityComboBox, cities.Value!);
                statusLabel.Text = cities.Success ? "Select a city/municipality, then a barangay." : cities.Message + " Select the province again to retry.";
            }
            else
            {
                Bind(barangayComboBox, []);
                var barangays = await _service!.BarangaysAsync(Code(regionComboBox), Code(cityComboBox), _lifetime.Token);
                if (!Alive) return;
                if (barangays.Success) Bind(barangayComboBox, barangays.Value!);
                statusLabel.Text = barangays.Success ? "Select a barangay." : barangays.Message + " Select the city again to retry.";
            }
        }
        finally { if (Alive) { _loading = false; Busy(false); } }
    }
    private void edited(object? sender, EventArgs e) { if (!_loading) _dirty = true; }
    private void birthDatePicker_ValueChanged(object? sender, EventArgs e) { edited(sender, e); UpdateAge(); }
    private void UpdateAge() => ageValueLabel.Text = birthDatePicker.Checked && _service is not null
        ? DriverService.CalculateAge(DateOnly.FromDateTime(birthDatePicker.Value), _service.Today).ToString() : "—";
    private void licenseTypeComboBox_SelectedIndexChanged(object? sender, EventArgs e) { edited(sender, e); UpdateLicenseHint(); }
    private void UpdateLicenseHint() => licenseHintLabel.Text = (licenseTypeComboBox.SelectedItem as LicenseTypeOption)?.ID is 3 or 4
        ? "Provisional permit rule: 1–25 letters, digits, spaces or hyphens. Not official LTO verification."
        : "Regular license: A00-00-000000. This project format differs from the case study’s 12-digit requirement.";
    private DriverEdit Input()
    {
        int.TryParse(Code(barangayComboBox), out int geo);
        return new() { LicenseNumber = licenseTextBox.Text, LicenseTypeID = (licenseTypeComboBox.SelectedItem as LicenseTypeOption)?.ID ?? 0,
            FirstName = firstNameTextBox.Text, MiddleName = middleNameTextBox.Text, LastName = lastNameTextBox.Text, Suffix = suffixTextBox.Text,
            DateOfBirth = birthDatePicker.Checked ? DateOnly.FromDateTime(birthDatePicker.Value) : null,
            Gender = genderComboBox.Text, CivilStatus = civilStatusComboBox.Text,
            Contact = new(houseTextBox.Text, streetTextBox.Text, geo, zipTextBox.Text, mobileTextBox.Text, landlineTextBox.Text, emailTextBox.Text),
            RegionCode = Code(regionComboBox), ProvinceCode = Province, CityCode = Code(cityComboBox) };
    }
    private async void saveButton_Click(object? sender, EventArgs e)
    {
        if (!Alive || _busy || !_loaded || _inactive || _mustReload) return;
        Busy(true); errorProvider.Clear(); statusLabel.Text = "Saving driver…";
        var result = _id is null ? await _service!.CreateAsync(Input(), _lifetime.Token) : await _service!.UpdateAsync(Input(), _lifetime.Token);
        if (!Alive) return;
        statusLabel.Text = result.Message; _mustReload = result.RequiresReload;
        if (result.Success) { _dirty = false; DriverSaved?.Invoke(this, EventArgs.Empty); Close(); return; }
        if (result.Errors is not null)
            foreach (var error in result.Errors)
            {
                Control control = error.Key switch { "LicenseNumber" => licenseTextBox, "LicenseTypeID" => licenseTypeComboBox,
                    "FirstName" => firstNameTextBox, "MiddleName" => middleNameTextBox, "LastName" => lastNameTextBox, "Suffix" => suffixTextBox,
                    "DateOfBirth" => birthDatePicker, "Gender" => genderComboBox, "CivilStatus" => civilStatusComboBox,
                    "HouseNumber" => houseTextBox, "StreetSubdivision" => streetTextBox, "ZipCode" => zipTextBox,
                    "MobileNumber" => mobileTextBox, "LandlineNumber" => landlineTextBox, "Email" => emailTextBox,
                    "GeographicLocationID" => barangayComboBox, _ => streetTextBox };
                errorProvider.SetError(control, error.Value);
            }
        Busy(false);
    }
    private bool DiscardConfirmed() => !_dirty || MessageBox.Show(this, "Discard unsaved driver changes?", "Driver details",
        MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes;
    private async void reloadButton_Click(object? sender, EventArgs e) { if (!_busy && DiscardConfirmed()) await LoadRecordAsync(); }
    private void cancelButton_Click(object? sender, EventArgs e) => Close();
    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (Alive && e.CloseReason == CloseReason.UserClosing && !DiscardConfirmed()) { e.Cancel = true; return; }
        _closed = true; _lifetime.Cancel(); base.OnFormClosing(e);
    }
    private void ReleaseResources() { _closed = true; _lifetime.Cancel(); _service?.Dispose(); }
}

using System.ComponentModel;
using ManilaTMO.WinForms.Models;
using ManilaTMO.WinForms.Services;

namespace ManilaTMO.WinForms.Forms;

public partial class MyProfileForm : Form
{
    private readonly PersonnelService? _service;
    private readonly CancellationTokenSource _lifetime = new();
    private bool _closed, _loading, _busy, _dirty, _loaded;
    public event EventHandler? ProfileSaved;
    public MyProfileForm() => InitializeComponent();
    public MyProfileForm(PersonnelService service) : this() => _service = service;
    private bool Alive => !_closed && _service?.IsCurrent == true;
    protected override async void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
        if (!Alive) { Enabled = false; BeginInvoke(new Action(Close)); return; }
        await LoadProfileAsync();
    }
    private void Busy(bool busy)
    {
        _busy = busy;
        fieldsPanel.Enabled = !busy && _loaded;
        saveButton.Enabled = !busy && _loaded;
        reloadButton.Enabled = !busy;
    }
    private static void Bind(ComboBox combo, IReadOnlyList<GeographicOption> options, string? selected = null)
    {
        combo.DataSource = options.ToList();
        combo.DisplayMember = nameof(GeographicOption.Name);
        combo.ValueMember = nameof(GeographicOption.Code);
        combo.SelectedIndex = -1;
        if (selected is not null) combo.SelectedValue = selected;
    }
    private static string Code(ComboBox combo) => (combo.SelectedItem as GeographicOption)?.Code ?? "";
    private async Task LoadProfileAsync()
    {
        if (!Alive || _busy) return;
        _loading = true;
        _loaded = false;
        Busy(true);
        statusLabel.Text = "Loading your profile…";
        var result = await _service!.LoadOwnAsync(_lifetime.Token);
        if (!Alive) return;
        if (!result.Success) { statusLabel.Text = result.Message; _loading = false; Busy(false); return; }
        var p = result.Value!;
        identityLabel.Text = $"{p.PersonnelNumber}  •  {p.DisplayName}\nSigned in as {_service.Username}";
        houseTextBox.Text = p.Contact.HouseNumber;
        streetTextBox.Text = p.Contact.StreetSubdivision;
        zipTextBox.Text = p.Contact.ZipCode;
        mobileTextBox.Text = p.Contact.MobileNumber;
        landlineTextBox.Text = p.Contact.LandlineNumber;
        emailTextBox.Text = p.Contact.Email;
        var regions = await _service.RegionsAsync(_lifetime.Token);
        if (!Alive) return;
        var cities = await _service.CitiesAsync(p.RegionCode, _lifetime.Token);
        if (!Alive) return;
        var barangays = await _service.BarangaysAsync(p.RegionCode, p.CityCode, _lifetime.Token);
        if (!Alive) return;
        if (regions.Success && cities.Success && barangays.Success)
        {
            Bind(regionComboBox, regions.Value!, p.RegionCode);
            Bind(cityComboBox, cities.Value!, p.CityCode);
            Bind(barangayComboBox, barangays.Value!, p.Contact.GeographicLocationID.ToString());
            _loaded = true;
            _dirty = false;
            statusLabel.Text = "Edit your contact and address details. Identity fields cannot be changed.";
        }
        else statusLabel.Text = "Address choices could not be loaded. Please reload your profile.";
        _loading = false;
        Busy(false);
    }
    private async void regionComboBox_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_loading || !Alive || _busy) return;
        _dirty = true;
        _loading = true;
        Busy(true);
        Bind(cityComboBox, []); Bind(barangayComboBox, []);
        var result = await _service!.CitiesAsync(Code(regionComboBox), _lifetime.Token);
        if (!Alive) return;
        if (result.Success) { Bind(cityComboBox, result.Value!); statusLabel.Text = "Select a city/municipality, then a barangay."; }
        else statusLabel.Text = result.Message + " Select the region again to retry.";
        _loading = false; Busy(false);
    }
    private async void cityComboBox_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_loading || !Alive || _busy) return;
        _dirty = true;
        _loading = true;
        Busy(true);
        Bind(barangayComboBox, []);
        var result = await _service!.BarangaysAsync(Code(regionComboBox), Code(cityComboBox), _lifetime.Token);
        if (!Alive) return;
        if (result.Success) { Bind(barangayComboBox, result.Value!); statusLabel.Text = "Select a barangay."; }
        else statusLabel.Text = result.Message + " Select the city again to retry.";
        _loading = false; Busy(false);
    }
    private void edited(object? sender, EventArgs e) { if (!_loading) _dirty = true; }
    private async void saveButton_Click(object? sender, EventArgs e)
    {
        if (!Alive || _busy || !_loaded) return;
        int.TryParse(Code(barangayComboBox), out int location);
        var edit = new ProfileEdit(houseTextBox.Text, streetTextBox.Text, location, zipTextBox.Text,
            mobileTextBox.Text, landlineTextBox.Text, emailTextBox.Text);
        Busy(true);
        statusLabel.Text = "Saving your profile…";
        var result = await _service!.SaveOwnAsync(edit, _lifetime.Token);
        if (!Alive) return;
        statusLabel.Text = result.Message;
        if (result.Success) { _dirty = false; ProfileSaved?.Invoke(this, EventArgs.Empty); }
        Busy(false);
    }
    private bool DiscardConfirmed() => !_dirty || MessageBox.Show(this, "Discard unsaved profile changes?",
        "My Profile", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
    private async void reloadButton_Click(object? sender, EventArgs e)
    {
        if (!_busy && DiscardConfirmed()) await LoadProfileAsync();
    }
    private void closeButton_Click(object? sender, EventArgs e) => Close();
    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (Alive && e.CloseReason == CloseReason.UserClosing && !DiscardConfirmed()) { e.Cancel = true; return; }
        _closed = true;
        _lifetime.Cancel();
        base.OnFormClosing(e);
    }
    private void ReleaseResources()
    {
        _closed = true;
        _lifetime.Cancel();
        _service?.Dispose();
    }
}

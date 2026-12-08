using ManilaTMO.WinForms.Models;
using ManilaTMO.WinForms.Services;
using System.ComponentModel;

namespace ManilaTMO.WinForms.Forms;

public partial class VehicleEditForm : Form
{
    private readonly VehicleService? _service;
    private readonly DriverService? _drivers;
    private readonly CancellationTokenSource _lifetime = new();
    private int? _id;
    private string? _ownerLicense;
    private bool _closed, _busy, _loading, _loaded, _dirty, _inactive, _mustReload;
    public event EventHandler? VehicleSaved;
    public VehicleEditForm() => InitializeComponent();
    public VehicleEditForm(VehicleService service, DriverService drivers, int? id = null) : this()
        => (_service, _drivers, _id) = (service, drivers, id);
    private bool Alive => !_closed && _service?.IsCurrent == true && _drivers?.IsCurrent == true;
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
        findOwnerButton.Enabled = _id is null;
    }
    private async Task LoadRecordAsync()
    {
        if (!Alive || _busy) return;
        _loading = true; _loaded = false; Busy(true); errorProvider.Clear(); statusLabel.Text = "Loading vehicle details…";
        try
        {
            // Resolve an uncertain registration before enabling a second attempt.
            if (_id is null && _mustReload)
            {
                var existing = await _service!.SearchAsync(new(plateTextBox.Text, Status: VehicleStatusFilter.All), _lifetime.Token);
                if (!Alive) return;
                if (!existing.Success) { statusLabel.Text = existing.Message; return; }
                _id = existing.Value!.SingleOrDefault()?.VehicleID;
            }
            VehicleRecord? row = null;
            if (_id is int id)
            {
                var result = await _service!.LoadAsync(id, _lifetime.Token);
                if (!Alive) return;
                if (!result.Success) { statusLabel.Text = result.Message; return; }
                row = result.Value!;
            }
            if (row is not null)
            {
                plateTextBox.Text = row.PlateNumber; typeTextBox.Text = row.VehicleType;
                colorTextBox.Text = row.VehicleColor; makeTextBox.Text = row.VehicleMake;
                ownerLicenseTextBox.Text = row.OwnerLicenseNumber; _ownerLicense = row.OwnerLicenseNumber;
                ownerNameValueLabel.Text = row.OwnerName; ownerStatusValueLabel.Text = row.OwnerStatus;
            }
            else
            {
                // Preserve entered vehicle details when recovering a failed registration.
                if (!_mustReload) { plateTextBox.Clear(); typeTextBox.Clear(); colorTextBox.Clear(); makeTextBox.Clear(); ownerLicenseTextBox.Clear(); }
                ClearOwner();
            }
            _inactive = row is { IsActive: false };
            plateTextBox.ReadOnly = row?.HasTickets == true || _inactive;
            ownerLicenseTextBox.ReadOnly = row is not null;
            metadataLabel.Text = row is null ? "New vehicle · Required fields are marked *" :
                $"Vehicle #{row.VehicleID} · {row.Status} · Created {row.CreatedAt:dd MMM yyyy HH:mm} · Updated {row.UpdatedAt?.ToString("dd MMM yyyy HH:mm") ?? "—"}";
            plateHintLabel.Text = row?.HasTickets == true ? "This plate is protected because it appears in ticket history." :
                "1–20 characters. Spaces and punctuation are allowed; letters are saved in uppercase.";
            statusLabel.Text = _inactive ? "Inactive record: view only. Ticket history is retained." : row is null
                ? "Enter vehicle details and find an active registered owner before saving."
                : "The registered owner cannot change. Vehicle details remain editable even if the owner becomes inactive.";
            _loaded = true; _mustReload = false; _dirty = false;
        }
        finally { if (Alive) { _loading = false; Busy(false); } }
    }
    private void ClearOwner()
    { _ownerLicense = null; ownerNameValueLabel.Text = "No owner selected"; ownerStatusValueLabel.Text = "—"; }
    private void edited(object? sender, EventArgs e) { if (!_loading) _dirty = true; }
    private void ownerLicenseTextBox_TextChanged(object? sender, EventArgs e)
    { if (!_loading) { _dirty = true; ClearOwner(); } }
    private async void findOwnerButton_Click(object? sender, EventArgs e)
    {
        if (!Alive || _busy || _id is not null || !_loaded || _mustReload) return;
        ClearOwner(); errorProvider.SetError(ownerLicenseTextBox, "");
        if (string.IsNullOrWhiteSpace(ownerLicenseTextBox.Text))
        { errorProvider.SetError(ownerLicenseTextBox, "Enter an exact license or permit number."); statusLabel.Text = "Enter an owner license or permit number before searching."; return; }
        Busy(true); statusLabel.Text = "Finding active owner…";
        var result = await _drivers!.ActiveDriversAsync(ownerLicenseTextBox.Text, _lifetime.Token);
        if (!Alive) return;
        var owner = result.Success ? result.Value!.SingleOrDefault() : null;
        if (owner is not null)
        {
            _loading = true; ownerLicenseTextBox.Text = owner.LicenseNumber; _loading = false;
            _ownerLicense = owner.LicenseNumber; ownerNameValueLabel.Text = owner.DisplayName; ownerStatusValueLabel.Text = owner.Status;
            statusLabel.Text = "Active owner selected. Their status will be checked again when you save.";
        }
        else statusLabel.Text = result.Success ? "No active driver matches that exact license or permit number." : result.Message;
        Busy(false);
    }
    private async void saveButton_Click(object? sender, EventArgs e)
    {
        if (!Alive || _busy || !_loaded || _inactive || _mustReload) return;
        errorProvider.Clear();
        if (_ownerLicense is null)
        { errorProvider.SetError(ownerLicenseTextBox, "Find and select an active owner before saving."); statusLabel.Text = "Find an active registered owner before saving."; return; }
        var input = new VehicleEdit(plateTextBox.Text, typeTextBox.Text, colorTextBox.Text, makeTextBox.Text, _ownerLicense);
        Busy(true); statusLabel.Text = "Saving vehicle…";
        var result = _id is null ? await _service!.CreateAsync(input, _lifetime.Token) : await _service!.UpdateAsync(input, _lifetime.Token);
        if (!Alive) return;
        statusLabel.Text = result.Message; _mustReload = result.RequiresReload;
        if (result.Success) { _dirty = false; VehicleSaved?.Invoke(this, EventArgs.Empty); Close(); return; }
        if (result.Errors is not null)
            foreach (var error in result.Errors)
                errorProvider.SetError(error.Key switch
                {
                    "PlateNumber" => plateTextBox,
                    "VehicleType" => typeTextBox,
                    "VehicleColor" => colorTextBox,
                    "VehicleMake" => makeTextBox,
                    _ => ownerLicenseTextBox
                }, error.Value);
        Busy(false);
    }
    private bool DiscardConfirmed() => !_dirty || MessageBox.Show(this, "Discard unsaved vehicle changes?", "Vehicle details",
        MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes;
    private async void reloadButton_Click(object? sender, EventArgs e)
    { if (!_busy && (_mustReload || DiscardConfirmed())) await LoadRecordAsync(); }
    private void cancelButton_Click(object? sender, EventArgs e) => Close();
    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (Alive && e.CloseReason == CloseReason.UserClosing && !DiscardConfirmed()) { e.Cancel = true; return; }
        _closed = true; _lifetime.Cancel(); base.OnFormClosing(e);
    }
    private void ReleaseResources() { _closed = true; _lifetime.Cancel(); _service?.Dispose(); _drivers?.Dispose(); }
}

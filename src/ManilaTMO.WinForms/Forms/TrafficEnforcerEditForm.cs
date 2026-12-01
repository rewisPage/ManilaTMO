using System.ComponentModel;
using System.Globalization;
using ManilaTMO.WinForms.Models;
using ManilaTMO.WinForms.Services;

namespace ManilaTMO.WinForms.Forms;

public partial class TrafficEnforcerEditForm : Form
{
    private readonly TrafficEnforcerService? _service;
    private readonly CancellationTokenSource _lifetime = new();
    private int? _id;
    private bool _closed, _busy, _loading, _loaded, _dirty, _inactive, _mustReload;
    public event EventHandler? TrafficEnforcerSaved;
    public TrafficEnforcerEditForm() => InitializeComponent();
    public TrafficEnforcerEditForm(TrafficEnforcerService service, int? id = null) : this() => (_service, _id) = (service, id);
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
        _busy = busy;
        fieldsPanel.Enabled = !busy && _loaded && !_mustReload;
        saveButton.Enabled = fieldsPanel.Enabled && !_inactive;
        badgeTextBox.ReadOnly = firstNameTextBox.ReadOnly = middleNameTextBox.ReadOnly = lastNameTextBox.ReadOnly = suffixTextBox.ReadOnly = _inactive;
        reloadButton.Enabled = !busy;
    }
    private async Task LoadRecordAsync()
    {
        if (!Alive || _busy) return;
        _loading = true; _loaded = false; Busy(true); errorProvider.Clear(); statusLabel.Text = "Loading enforcer…";
        try
        {
            if (_id is null && _mustReload)
            {
                var found = await _service!.FindBadgeAsync(badgeTextBox.Text, _lifetime.Token);
                if (!Alive) return;
                if (!found.Success) { statusLabel.Text = found.Message; return; }
                _id = found.Value?.TrafficEnforcerID;
            }
            TrafficEnforcerRecord? row = null;
            if (_id is int id)
            {
                var result = await _service!.LoadAsync(id, _lifetime.Token);
                if (!Alive) return;
                if (!result.Success) { statusLabel.Text = result.Message; return; }
                row = result.Value!;
            }
            if (row is not null)
            {
                badgeTextBox.Text = row.BadgeNumber; firstNameTextBox.Text = row.FirstName;
                middleNameTextBox.Text = row.MiddleName; lastNameTextBox.Text = row.LastName; suffixTextBox.Text = row.Suffix;
            }
            else if (!_mustReload)
            { badgeTextBox.Clear(); firstNameTextBox.Clear(); middleNameTextBox.Clear(); lastNameTextBox.Clear(); suffixTextBox.Clear(); }
            _inactive = row is { IsActive: false };
            metadataLabel.Text = row is null ? "New enforcer · Required fields are marked *" :
                $"{row.Status} · Created {row.CreatedAt:dd MMM yyyy HH:mm} · Updated {row.UpdatedAt?.ToString("dd MMM yyyy HH:mm") ?? "—"}";
            statusLabel.Text = _inactive ? "Inactive enforcer: view only. Historical ticket links remain accessible." : "Enter badge and name details. Enforcers do not have application accounts.";
            _loaded = true; _mustReload = false; _dirty = false;
        }
        finally { if (Alive) { _loading = false; Busy(false); } }
    }
    private void edited(object? sender, EventArgs e) { if (!_loading) _dirty = true; }
    private async void saveButton_Click(object? sender, EventArgs e)
    {
        if (!Alive || _busy || !_loaded || _inactive || _mustReload) return;
        errorProvider.Clear();
        var edit = new TrafficEnforcerEdit(badgeTextBox.Text, firstNameTextBox.Text, middleNameTextBox.Text, lastNameTextBox.Text, suffixTextBox.Text);
        Busy(true); statusLabel.Text = "Saving enforcer…";
        var result = _id is null ? await _service!.CreateAsync(edit, _lifetime.Token) : await _service!.UpdateAsync(edit, _lifetime.Token);
        if (!Alive) return;
        statusLabel.Text = result.Message; _mustReload = result.RequiresReload;
        if (result.Success) { _dirty = false; TrafficEnforcerSaved?.Invoke(this, EventArgs.Empty); Close(); return; }
        if (result.Errors is not null)
            foreach (var error in result.Errors)
                errorProvider.SetError(error.Key switch { "BadgeNumber" => badgeTextBox, "FirstName" => firstNameTextBox,
                    "MiddleName" => middleNameTextBox, "LastName" => lastNameTextBox, _ => suffixTextBox }, error.Value);
        Busy(false);
    }
    private bool DiscardConfirmed() => !_dirty || MessageBox.Show(this, "Discard unsaved enforcer changes?", "TrafficEnforcer details",
        MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes;
    private async void reloadButton_Click(object? sender, EventArgs e)
    { if (!_busy && (_mustReload || DiscardConfirmed())) await LoadRecordAsync(); }
    private void cancelButton_Click(object? sender, EventArgs e) => Close();
    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (Alive && e.CloseReason == CloseReason.UserClosing && !DiscardConfirmed()) { e.Cancel = true; return; }
        _closed = true; _lifetime.Cancel(); base.OnFormClosing(e);
    }
    private void ReleaseResources() { _closed = true; _lifetime.Cancel(); _service?.Dispose(); }
}

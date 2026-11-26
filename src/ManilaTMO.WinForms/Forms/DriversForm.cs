using System.ComponentModel;
using ManilaTMO.WinForms.Models;
using ManilaTMO.WinForms.Services;

namespace ManilaTMO.WinForms.Forms;

public partial class DriversForm : Form
{
    private readonly DriverService? _service;
    private readonly Func<DriverService>? _factory;
    private readonly CancellationTokenSource _lifetime = new();
    private DriverEditForm? _editor;
    private bool _closed, _busy;
    public DriversForm()
    {
        InitializeComponent();
        // AutoGenerateColumns is not exposed in the Designer property grid.
        // Keep this behavioral setting even when Visual Studio reserializes the form.
        grid.AutoGenerateColumns = false;
    }
    public DriversForm(DriverService service, Func<DriverService> factory) : this() => (_service, _factory) = (service, factory);
    private bool Alive => !_closed && _service?.IsCurrent == true;
    private DriverRecord? Selected => grid.CurrentRow?.DataBoundItem as DriverRecord;
    protected override async void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
        if (!Alive) { Enabled = false; BeginInvoke(new Action(Close)); return; }
        statusComboBox.SelectedIndex = 0;
        await RefreshRecordsAsync();
    }
    public async Task RefreshRecordsAsync()
    {
        if (!Alive || _busy) return;
        int? age = null;
        if (!string.IsNullOrWhiteSpace(ageTextBox.Text))
        {
            if (!int.TryParse(ageTextBox.Text, out int value) || value < 0)
            { statusLabel.Text = "Age must be a nonnegative whole number."; return; }
            age = value;
        }
        Busy(true); statusLabel.Text = "Loading drivers…";
        var result = await _service!.SearchAsync(new(licenseSearchTextBox.Text, lastNameSearchTextBox.Text, age,
            (DriverStatusFilter)Math.Max(0, statusComboBox.SelectedIndex)), _lifetime.Token);
        if (!Alive) return;
        driversBindingSource.DataSource = result.Success ? result.Value!.ToList() : new List<DriverRecord>();
        statusLabel.Text = result.Success ? (result.Value!.Count == 0 ? "No matching drivers." : $"{result.Value.Count} driver(s). Age as of {_service.LastSearchDate:dd MMM yyyy}.") : result.Message;
        Busy(false);
    }
    private void Busy(bool busy)
    {
        _busy = busy; searchPanel.Enabled = !busy; searchButton.Enabled = clearButton.Enabled = addButton.Enabled = !busy;
        grid.Enabled = !busy; SelectionChanged();
    }
    private void SelectionChanged()
    {
        // Disposing the BindingSource clears its currency manager before the grid
        // finishes clearing selection. Do not read DataBoundItem during teardown.
        if (_closed || Disposing || IsDisposed) return;
        editButton.Enabled = !_busy && Selected is not null;
        deactivateButton.Enabled = !_busy && Selected?.IsActive == true;
    }
    private void grid_SelectionChanged(object? sender, EventArgs e) => SelectionChanged();
    private async void searchButton_Click(object? sender, EventArgs e) => await RefreshRecordsAsync();
    private async void clearButton_Click(object? sender, EventArgs e)
    {
        licenseSearchTextBox.Clear(); lastNameSearchTextBox.Clear(); ageTextBox.Clear(); statusComboBox.SelectedIndex = 0;
        await RefreshRecordsAsync();
    }
    private void addButton_Click(object? sender, EventArgs e) => OpenEditor(null);
    private void editButton_Click(object? sender, EventArgs e) { if (Selected is { } row) OpenEditor(row.DriverID); }
    private void grid_CellDoubleClick(object? sender, DataGridViewCellEventArgs e) { if (e.RowIndex >= 0) editButton_Click(sender, e); }
    private void OpenEditor(int? id)
    {
        if (!Alive || _busy || _factory is null) return;
        if (_editor is { IsDisposed: false }) { _editor.Activate(); return; }
        _editor = new DriverEditForm(_factory(), id);
        _editor.DriverSaved += async (_, _) => { if (Alive) await RefreshRecordsAsync(); };
        _editor.Show(this);
    }
    private async void deactivateButton_Click(object? sender, EventArgs e)
    {
        if (!Alive || _busy || Selected is not { IsActive: true } row) return;
        if (MessageBox.Show(this, $"Deactivate {row.DisplayName} ({row.LicenseNumber})?\n\nExisting vehicle and ticket links will be retained.",
            "Deactivate driver", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
        Busy(true);
        var result = await _service!.DeactivateAsync(row, _lifetime.Token);
        if (!Alive) return;
        Busy(false);
        await RefreshRecordsAsync();
        if (Alive) statusLabel.Text = result.Message;
    }
    private void closeButton_Click(object? sender, EventArgs e) => Close();
    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        // Give an owned dirty editor its normal discard prompt before ending this window.
        if (Alive && _editor is { IsDisposed: false })
        { _editor.Close(); if (!_editor.IsDisposed) { e.Cancel = true; return; } }
        _closed = true; _lifetime.Cancel(); base.OnFormClosing(e);
    }
    private void ReleaseResources()
    { _closed = true; _lifetime.Cancel(); _editor?.Dispose(); _service?.Dispose(); }
}

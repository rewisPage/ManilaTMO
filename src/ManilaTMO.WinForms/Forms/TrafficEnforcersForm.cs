using ManilaTMO.WinForms.Models;
using ManilaTMO.WinForms.Services;
using System.ComponentModel;

namespace ManilaTMO.WinForms.Forms;

public partial class TrafficEnforcersForm : Form
{
    private readonly TrafficEnforcerService? _service;
    private readonly Func<TrafficEnforcerService>? _factory;
    private readonly CancellationTokenSource _lifetime = new();
    private TrafficEnforcerEditForm? _editor;
    private bool _closed, _busy;
    public TrafficEnforcersForm()
    {
        InitializeComponent();
        // Behavioral setting also retained when Visual Studio reserializes the layout.
        grid.AutoGenerateColumns = false;
    }
    public TrafficEnforcersForm(TrafficEnforcerService service, Func<TrafficEnforcerService> factory) : this()
        => (_service, _factory) = (service, factory);
    private bool Alive => !_closed && _service?.IsCurrent == true;
    private TrafficEnforcerRecord? Selected => grid.CurrentRow?.DataBoundItem as TrafficEnforcerRecord;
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
        int? selectedId = Selected?.TrafficEnforcerID;
        Busy(true); statusLabel.Text = "Loading trafficEnforcers…";
        var result = await _service!.SearchAsync(new(badgeSearchTextBox.Text, nameSearchTextBox.Text,
            (TrafficEnforcerStatusFilter)Math.Max(0, statusComboBox.SelectedIndex)), _lifetime.Token);
        if (!Alive) return;
        trafficEnforcersBindingSource.DataSource = result.Success ? result.Value!.ToList() : new List<TrafficEnforcerRecord>();
        statusLabel.Text = result.Success ? (result.Value!.Count == 0 ? "No matching trafficEnforcers." : $"{result.Value.Count} enforcer(s).") : result.Message;
        Busy(false);
        foreach (DataGridViewRow row in grid.Rows)
            if ((row.DataBoundItem as TrafficEnforcerRecord)?.TrafficEnforcerID == selectedId) { grid.CurrentCell = row.Cells[0]; break; }
    }
    private void Busy(bool busy)
    {
        _busy = busy; searchPanel.Enabled = !busy; searchButton.Enabled = clearButton.Enabled = addButton.Enabled = !busy;
        grid.Enabled = !busy; SelectionChanged();
    }
    private void SelectionChanged()
    {
        // BindingSource disposal can raise selection events after its currency manager clears.
        if (_closed || Disposing || IsDisposed) return;
        editButton.Enabled = !_busy && Selected is not null;
        deactivateButton.Enabled = !_busy && Selected?.IsActive == true;
    }
    private void grid_SelectionChanged(object? sender, EventArgs e) => SelectionChanged();
    private async void searchButton_Click(object? sender, EventArgs e) => await RefreshRecordsAsync();
    private async void clearButton_Click(object? sender, EventArgs e)
    { badgeSearchTextBox.Clear(); nameSearchTextBox.Clear(); statusComboBox.SelectedIndex = 0; await RefreshRecordsAsync(); }
    private void addButton_Click(object? sender, EventArgs e) => OpenEditor(null);
    private void editButton_Click(object? sender, EventArgs e) { if (Selected is { } row) OpenEditor(row.TrafficEnforcerID); }
    private void grid_CellDoubleClick(object? sender, DataGridViewCellEventArgs e) { if (e.RowIndex >= 0) editButton_Click(sender, e); }
    private void OpenEditor(int? id)
    {
        if (!Alive || _busy || _factory is null) return;
        if (_editor is { IsDisposed: false }) { _editor.Activate(); return; }
        _editor = new TrafficEnforcerEditForm(_factory(), id);
        _editor.TrafficEnforcerSaved += async (_, _) => { if (Alive) await RefreshRecordsAsync(); };
        _editor.Show(this);
    }
    private async void deactivateButton_Click(object? sender, EventArgs e)
    {
        if (!Alive || _busy || Selected is not { IsActive: true } row) return;
        if (MessageBox.Show(this, $"Deactivate enforcer {row.BadgeNumber}?\n\nExisting ticket links will be retained.",
            "Deactivate enforcer", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
        Busy(true);
        var result = await _service!.DeactivateAsync(row, _lifetime.Token);
        if (!Alive) return;
        Busy(false); await RefreshRecordsAsync();
        if (Alive) statusLabel.Text = result.Message;
    }
    private void closeButton_Click(object? sender, EventArgs e) => Close();
    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (Alive && _editor is { IsDisposed: false })
        { _editor.Close(); if (!_editor.IsDisposed) { e.Cancel = true; return; } }
        _closed = true; _lifetime.Cancel(); base.OnFormClosing(e);
    }
    private void ReleaseResources()
    { _closed = true; _lifetime.Cancel(); _editor?.Dispose(); _service?.Dispose(); }
}

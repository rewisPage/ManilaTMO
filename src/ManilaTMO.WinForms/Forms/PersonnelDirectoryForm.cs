using System.ComponentModel;
using ManilaTMO.WinForms.Models;
using ManilaTMO.WinForms.Services;

namespace ManilaTMO.WinForms.Forms;

public partial class PersonnelDirectoryForm : Form
{
    private readonly PersonnelService? _service;
    private readonly CancellationTokenSource _lifetime = new();
    private bool _closed, _busy, _refreshPending;
    public PersonnelDirectoryForm() { InitializeComponent(); fieldComboBox.SelectedIndex = 0; }
    public PersonnelDirectoryForm(PersonnelService service) : this() => _service = service;
    protected override async void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
        if (_service?.IsCurrent != true) { Enabled = false; BeginInvoke(new Action(Close)); return; }
        await RefreshRecordsAsync();
    }
    public async Task RefreshRecordsAsync()
    {
        if (_closed || _service?.IsCurrent != true) return;
        if (_busy) { _refreshPending = true; return; }
        _busy = true;
        searchPanel.Enabled = false;
        statusLabel.Text = "Loading personnel…";
        grid.DataSource = null;
        var result = await _service.SearchAsync((PersonnelSearch)fieldComboBox.SelectedIndex, searchTextBox.Text, _lifetime.Token);
        if (_closed || !_service.IsCurrent) return;
        if (result.Success)
        {
            grid.DataSource = result.Value!.Select(p => new
            {
                p.PersonnelNumber, p.FirstName, p.MiddleName, p.LastName, p.Suffix, p.Address,
                p.Contact.MobileNumber, p.Contact.LandlineNumber, p.Contact.Email, p.IsActive
            }).ToList();
            statusLabel.Text = result.Value!.Count == 0 ? "No matching personnel." : $"{result.Value.Count} personnel record(s).";
        }
        else statusLabel.Text = result.Message;
        _busy = false;
        searchPanel.Enabled = true;
        if (_refreshPending) { _refreshPending = false; await RefreshRecordsAsync(); }
    }
    private async void searchButton_Click(object? sender, EventArgs e) => await RefreshRecordsAsync();
    private async void clearButton_Click(object? sender, EventArgs e) { searchTextBox.Clear(); await RefreshRecordsAsync(); }
    private void closeButton_Click(object? sender, EventArgs e) => Close();
    protected override void OnFormClosing(FormClosingEventArgs e)
    {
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

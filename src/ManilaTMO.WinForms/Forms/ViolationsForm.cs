using System.ComponentModel;
using ManilaTMO.WinForms.Models;
using ManilaTMO.WinForms.Services;

namespace ManilaTMO.WinForms.Forms;

public partial class ViolationsForm : Form
{
    private readonly ViolationService? _service;
    private readonly Func<ViolationService>? _factory;
    private readonly CancellationTokenSource _lifetime = new();
    private ViolationEditForm? _editor;
    private bool _closed, _busy, _categoriesLoaded;
    private int _page = 1, _pages = 1;
    private ViolationSearch _query = new();
    public ViolationsForm()
    {
        InitializeComponent();
        // Behavioral setting also retained when Visual Studio reserializes the layout.
        grid.AutoGenerateColumns = false;
    }
    public ViolationsForm(ViolationService service, Func<ViolationService> factory) : this()
        => (_service, _factory) = (service, factory);
    private bool Alive => !_closed && _service?.IsCurrent == true;
    private ViolationRecord? Selected => grid.CurrentRow?.DataBoundItem as ViolationRecord;
    protected override async void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
        if (!Alive) { Enabled = false; BeginInvoke(new Action(Close)); return; }
        statusComboBox.SelectedIndex = 0;
        categoryComboBox.SelectedIndex = 0;
        await RefreshRecordsAsync();
    }
    public async Task RefreshRecordsAsync()
    {
        if (!Alive || _busy) return;
        Busy(true); statusLabel.Text = "Loading violations…";
        if (!_categoriesLoaded)
        {
            var categories = await _service!.CategoriesAsync(_lifetime.Token);
            if (!Alive) return;
            if (!categories.Success) { statusLabel.Text = categories.Message; Busy(false); return; }
            categoryComboBox.Items.AddRange(ViolationService.Categories.Concat(categories.Value!).Distinct().OrderBy(x => x).Cast<object>().ToArray());
            _categoriesLoaded = true;
        }
        var result = await _service!.SearchAsync(_query with { Page = _page }, _lifetime.Token);
        if (!Alive) return;
        violationsBindingSource.DataSource = result.Success ? result.Value!.Rows.ToList() : new List<ViolationRecord>();
        if (result.Success) { _page = result.Value!.Page; _pages = result.Value.Pages; }
        else { _page = _pages = 1; }
        pageLabel.Text = $"Page {_page} of {_pages}";
        statusLabel.Text = result.Success ? $"{result.Value!.Total} matching violation(s). Current catalog amounts are not automatically verified official penalties." : result.Message;
        Busy(false);
    }
    private void Busy(bool busy)
    {
        _busy = busy; searchPanel.Enabled = !busy; searchButton.Enabled = clearButton.Enabled = addButton.Enabled = !busy;
        grid.Enabled = !busy; previousButton.Enabled = !busy && _page > 1; nextButton.Enabled = !busy && _page < _pages; SelectionChanged();
    }
    private void SelectionChanged()
    { if (_closed || Disposing || IsDisposed) return; editButton.Enabled = !_busy && Selected is not null; deactivateButton.Enabled = !_busy && Selected?.IsActive == true; }
    private void grid_SelectionChanged(object? sender, EventArgs e) => SelectionChanged();
    private async void searchButton_Click(object? sender, EventArgs e)
    {
        if (_busy) return;
        _page = 1;
        _query = new(searchTextBox.Text, categoryComboBox.SelectedIndex <= 0 ? "" : categoryComboBox.Text,
            (ViolationStatusFilter)Math.Max(0, statusComboBox.SelectedIndex));
        await RefreshRecordsAsync();
    }
    private async void clearButton_Click(object? sender, EventArgs e)
    {
        if (_busy) return;
        searchTextBox.Clear(); categoryComboBox.SelectedIndex = 0; statusComboBox.SelectedIndex = 0;
        _query = new(); _page = 1; await RefreshRecordsAsync();
    }
    private async void previousButton_Click(object? sender, EventArgs e) { if (!_busy && _page > 1) { _page--; await RefreshRecordsAsync(); } }
    private async void nextButton_Click(object? sender, EventArgs e) { if (!_busy && _page < _pages) { _page++; await RefreshRecordsAsync(); } }
    private void addButton_Click(object? sender, EventArgs e) => OpenEditor(null);
    private void editButton_Click(object? sender, EventArgs e) { if (Selected is { } row) OpenEditor(row.ViolationID); }
    private void grid_CellDoubleClick(object? sender, DataGridViewCellEventArgs e) { if (e.RowIndex >= 0) editButton_Click(sender, e); }
    private void OpenEditor(int? id)
    {
        if (!Alive || _busy || _factory is null) return;
        if (_editor is { IsDisposed: false }) { _editor.Activate(); return; }
        _editor = new ViolationEditForm(_factory(), id);
        _editor.ViolationSaved += async (_, _) => { if (Alive) await RefreshRecordsAsync(); };
        _editor.Show(this);
    }
    private async void deactivateButton_Click(object? sender, EventArgs e)
    {
        if (!Alive || _busy || Selected is not { IsActive: true } row) return;
        if (MessageBox.Show(this, $"Deactivate violation {row.ViolationCode} — {row.ViolationName}?\n\nHistorical ticket names and fines will be retained.",
            "Deactivate violation", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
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

using System.ComponentModel;
using System.Globalization;
using ManilaTMO.WinForms.Models;
using ManilaTMO.WinForms.Services;

namespace ManilaTMO.WinForms.Forms;

public partial class TicketsForm : Form
{
    private readonly ITicketReadService? _service;
    private readonly Func<ITicketReadService>? _detailFactory;
    private CancellationTokenSource? _request;
    private TicketSearch _applied = new();
    private TicketPage? _page;
    private TicketDetailsForm? _details;
    private bool _closed, _busy, _filtersChanged;
    private long _version;
    public event EventHandler? NewTicketRequested;
    public event Action<int>? EditTicketRequested;
    public event Action<int>? DeleteTicketRequested;
    private bool Alive => !_closed && !IsDisposed && !Disposing && _service?.IsCurrent == true;
    public TicketsForm() => InitializeComponent();
    public TicketsForm(ITicketReadService service, Func<ITicketReadService> detailFactory) : this()
    {
        _service = service; _detailFactory = detailFactory; service.SessionEnded += SessionEnded;
    }
    protected override async void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
        if (!Alive) { Close(); return; }
        await RefreshRecordsAsync();
    }
    protected override void OnActivated(EventArgs e)
    {
        base.OnActivated(e); if (_service is not null && !Alive) Close();
    }
    private void SessionEnded(object? sender, EventArgs e)
    {
        if (_closed || IsDisposed || Disposing) return;
        if (InvokeRequired)
        {
            try { BeginInvoke(new Action(() => { if (!IsDisposed) Close(); })); }
            catch (InvalidOperationException) when (IsDisposed || Disposing || !IsHandleCreated) { }
        }
        else Close();
    }
    private async void searchButton_Click(object? sender, EventArgs e)
    {
        errors.Clear(); int? id = null;
        string text = violationTextBox.Text.Trim();
        if (text.Length > 0)
        {
            if (!int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out int value) || value <= 0)
            {
                _request?.Cancel(); _version++; ticketsBindingSource.DataSource = Array.Empty<TicketListRow>();
                _page = null; _busy = false; errors.SetError(violationTextBox, "Enter a positive numeric charged Violation ID.");
                statusLabel.Text = "Correct the Violation ID, then Search."; UpdateState(); return;
            }
            id = value;
        }
        _applied = new(ticketNumberTextBox.Text.Trim(), id, incidentDatePicker.Checked ? incidentDatePicker.Value.Date : null, locationTextBox.Text.Trim());
        _filtersChanged = false;
        await RefreshRecordsAsync();
    }
    private async void clearButton_Click(object? sender, EventArgs e)
    {
        ticketNumberTextBox.Clear(); violationTextBox.Clear(); locationTextBox.Clear(); incidentDatePicker.Checked = false;
        errors.Clear(); _applied = new(); _filtersChanged = false; await RefreshRecordsAsync();
    }
    private void FilterChanged(object? sender, EventArgs e)
    {
        if (!Alive) return;
        _filtersChanged = true;
        if (!_busy) statusLabel.Text = "Filters changed. Choose Search to apply them.";
    }
    private async void refreshButton_Click(object? sender, EventArgs e) => await RefreshRecordsAsync();
    private async void previousButton_Click(object? sender, EventArgs e)
    { if (_page is { Page: > 1 }) { _applied = _applied with { Page = _page.Page - 1 }; await RefreshRecordsAsync(); } }
    private async void nextButton_Click(object? sender, EventArgs e)
    { if (_page is { } p && p.Page < p.Pages) { _applied = _applied with { Page = p.Page + 1 }; await RefreshRecordsAsync(); } }
    public async Task RefreshRecordsAsync()
    {
        if (!Alive) return;
        _request?.Cancel(); var request = new CancellationTokenSource(); _request = request;
        long version = ++_version; _busy = true; _page = null;
        ticketsBindingSource.DataSource = Array.Empty<TicketListRow>(); statusLabel.Text = "Loading tickets..."; UpdateState();
        try
        {
            var result = await _service!.SearchAsync(_applied, request.Token);
            if (!Alive || version != _version) return;
            if (result.Success && result.Value is { } page)
            {
                _page = page; _applied = _applied with { Page = page.Page }; ticketsBindingSource.DataSource = page.Rows.ToList();
                grid.ClearSelection(); grid.CurrentCell = null;
                statusLabel.Text = page.Total == 0 ? "No tickets match. Change the filters or choose Clear."
                    : page.Rows.Any(r => r.ChargeCount == 0) ? "Warning: a ticket has no recorded charges. No data has been repaired."
                    : "Select a ticket to view details. Newly saved tickets must match the applied filters.";
                if (_filtersChanged) statusLabel.Text += " Filters changed; choose Search to apply them.";
            }
            else { statusLabel.Text = result.Message; if (result.Status == TicketReadStatus.SessionEnded) Close(); }
        }
        finally
        {
            request.Dispose();
            if (ReferenceEquals(_request, request)) _request = null;
            if (!_closed && version == _version) { _busy = false; UpdateState(); }
        }
    }
    private TicketListRow? Selection => !_closed && grid.CurrentCell is { RowIndex: >= 0 } c && c.RowIndex < ticketsBindingSource.Count
        ? ticketsBindingSource[c.RowIndex] as TicketListRow : null;
    private void SelectionChanged(object? sender, EventArgs e) { if (!_closed) UpdateState(); }
    private async void viewButton_Click(object? sender, EventArgs e)
    {
        if (!Alive || _busy || Selection is not { } row || _detailFactory is null) return;
        if (_details is null || _details.IsDisposed)
        { _details = new TicketDetailsForm(_detailFactory(), row.TicketID); _details.Show(this); }
        else { _details.Activate(); await _details.LoadTicketAsync(row.TicketID); }
    }
    private void grid_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    { if (e.RowIndex >= 0) viewButton_Click(sender, EventArgs.Empty); }
    private void newButton_Click(object? sender, EventArgs e) { if (Alive) NewTicketRequested?.Invoke(this, EventArgs.Empty); }
    private void editButton_Click(object? sender, EventArgs e)
    { if (Alive && !_busy && Selection is { } row) EditTicketRequested?.Invoke(row.TicketID); }
    private void deleteButton_Click(object? sender, EventArgs e)
    { if (Alive && !_busy && Selection is { } row) DeleteTicketRequested?.Invoke(row.TicketID); }
    public async Task<bool> TicketDeletedAsync(int ticketID)
    {
        if (_details is { IsDisposed: false } details && details.CurrentTicketID == ticketID) details.Close();
        await RefreshRecordsAsync();
        return Alive && _page is not null;
    }
    public async Task TicketUpdatedAsync(int ticketID)
    {
        int? selected = Selection?.TicketID;
        await RefreshRecordsAsync();
        if (!Alive) return;
        foreach (DataGridViewRow row in grid.Rows)
            if (row.DataBoundItem is TicketListRow item && item.TicketID == selected)
            { grid.CurrentCell = row.Cells[0]; row.Selected = true; break; }
        if (_page is { } page && !page.Rows.Any(r => r.TicketID == ticketID))
            statusLabel.Text = "Updated ticket is outside the current filter/page. Adjust filters to find it.";
        if (_details is { IsDisposed: false } details && details.CurrentTicketID == ticketID)
            await details.LoadTicketAsync(ticketID);
    }
    private void closeButton_Click(object? sender, EventArgs e) => Close();
    private void UpdateState()
    {
        if (_closed) return;
        viewButton.Enabled = Alive && !_busy && Selection is not null;
        editButton.Enabled = Alive && !_busy && Selection is not null && EditTicketRequested is not null;
        deleteButton.Enabled = Alive && !_busy && Selection is not null && DeleteTicketRequested is not null;
        previousButton.Enabled = Alive && !_busy && _page is { Page: > 1 };
        nextButton.Enabled = Alive && !_busy && _page is { } p && p.Page < p.Pages;
        pageLabel.Text = _page is { } page ? $"Page {page.Page:N0} of {page.Pages:N0} | {page.Total:N0} ticket(s)" : "";
        newButton.Enabled = Alive;
    }
    protected override void OnFormClosing(FormClosingEventArgs e) { ReleaseResources(); base.OnFormClosing(e); }
    private void ReleaseResources()
    {
        if (_closed) return;
        _closed = true; _request?.Cancel(); _details?.Dispose();
        if (_service is not null) { _service.SessionEnded -= SessionEnded; _service.Dispose(); }
    }
}

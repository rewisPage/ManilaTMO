using System.ComponentModel;
using ManilaTMO.WinForms.Models;
using ManilaTMO.WinForms.Services;
namespace ManilaTMO.WinForms.Forms;

public partial class PasswordConfirmDialog : Form
{
    private readonly ITicketDeleteService? _service;
    private readonly int _ticketID;
    private readonly CancellationTokenSource _lifetime = new();
    private CancellationTokenSource? _attempt;
    private bool _busy, _closed, _cleaned, _loaded, _intent, _terminal;
    public event EventHandler? TicketDeleted;
    public PasswordConfirmDialog() => InitializeComponent();
    public PasswordConfirmDialog(ITicketDeleteService service, int ticketID) : this()
    {
        (_service, _ticketID) = (service, ticketID);
        accountLabel.Text = "Current account: " + service.CurrentAccount;
        service.SessionEnded += SessionEnded;
    }
    private bool Alive => !_closed && !IsDisposed && _service?.IsCurrent == true;
    private bool Pending => _service?.RequiresReconciliation == true;
    protected override async void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || DesignMode) return;
        if (_service is null) return;
        await ReloadAsync();
    }
    internal async Task ReloadAsync()
    {
        if (!Alive || _busy || Pending) return;
        _busy = true; _loaded = _intent = false; passwordTextBox.Clear(); UpdateState();
        try
        {
            var result = await _service!.LoadAsync(_ticketID, _lifetime.Token);
            if (!Alive) return;
            statusLabel.Text = result.Message;
            if (result.Status == TicketDeleteStatus.Loaded && result.Snapshot is { } s)
            {
                _loaded = true;
                summaryLabel.Text = $"Ticket: {s.Header.TicketNumber}\r\nDriver: {s.Display?.Driver}\r\n" +
                    $"Incident: {s.Header.Fields.ViolationDateTime:dd MMM yyyy HH:mm}\r\n" +
                    $"Charges: {s.Charges.Count}    Total: PHP {s.TotalFine:N2}\r\n" +
                    $"Original encoder: {s.Display?.Encoder}\r\nEncoded: {s.Header.EncodedAt:dd MMM yyyy HH:mm}";
                statusLabel.Text = "Review this ticket, then choose Continue to confirm your intention.";
            }
            else _terminal = result.Status == TicketDeleteStatus.AlreadyDeleted;
        }
        finally { _busy = false; if (Alive) UpdateState(); }
    }
    private void continueButton_Click(object? sender, EventArgs e)
    {
        if (!Alive || !_loaded || _busy || Pending) return;
        _intent = true; statusLabel.Text = "Enter your own current account password to verify and delete this ticket.";
        UpdateState(); passwordTextBox.Focus();
    }
    private async void deleteButton_Click(object? sender, EventArgs e) => await DeleteAsync();
    internal async Task DeleteAsync()
    {
        if (!Alive || !_loaded || !_intent || _busy || Pending || _terminal) return;
        char[] secret = passwordTextBox.Text.ToCharArray(); passwordTextBox.Clear();
        _busy = true; statusLabel.Text = "Verifying your password and checking the ticket..."; UpdateState();
        using var attempt = CancellationTokenSource.CreateLinkedTokenSource(_lifetime.Token);
        _attempt = attempt;
        try
        {
            var operation = _service!.VerifyAndDeleteAsync(secret, attempt.Token);
            // The service copies before its first await. Do not keep a UI buffer during SQL.
            Array.Clear(secret);
            var result = await operation;
            if (!Alive) return;
            Apply(result);
        }
        finally { _attempt = null; Array.Clear(secret); _busy = false; if (Alive) UpdateState(); }
    }
    private async void checkButton_Click(object? sender, EventArgs e) => await CheckAsync();
    internal async Task CheckAsync()
    {
        if (!Alive || _busy || !Pending) return;
        _busy = true; UpdateState();
        try { var result = await _service!.CheckAsync(_lifetime.Token); if (Alive) Apply(result); }
        finally { _busy = false; if (Alive) UpdateState(); }
    }
    private void Apply(TicketDeleteResult result)
    {
        statusLabel.Text = result.Message;
        passwordTextBox.Clear();
        if (result.Confirmed || result.Status == TicketDeleteStatus.AlreadyDeleted)
        {
            _terminal = true; _loaded = _intent = false;
            TicketDeleted?.Invoke(this, EventArgs.Empty);
        }
        else if (result.Status is not (TicketDeleteStatus.PasswordRejected or TicketDeleteStatus.Cooldown or TicketDeleteStatus.ValidationFailure or TicketDeleteStatus.Busy))
            _loaded = _intent = false;
    }
    internal void ReportRefreshFailure()
    {
        if (Alive) statusLabel.Text = "Ticket is deleted, but the list could not refresh. Use Refresh on the ticket list.";
    }
    private async void reloadButton_Click(object? sender, EventArgs e) => await ReloadAsync();
    private void cancelButton_Click(object? sender, EventArgs e) => Close();
    private void UpdateState()
    {
        continueButton.Enabled = Alive && _loaded && !_intent && !_busy && !Pending && !_terminal;
        passwordTextBox.Enabled = deleteButton.Enabled = Alive && _loaded && _intent && !_busy && !Pending && !_terminal;
        reloadButton.Enabled = Alive && !_busy && !Pending && !_terminal;
        checkButton.Enabled = Alive && !_busy && Pending;
        cancelButton.Text = _busy ? "&Cancel Request" : Pending ? "&Hide" : _terminal ? "&Close" : "&Cancel";
        // Never make Delete the default Enter action before the explicit intention step.
        AcceptButton = _intent && !_busy && !Pending && !_terminal ? deleteButton : cancelButton;
    }
    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        passwordTextBox.Clear();
        if (Alive && (_busy || Pending)) { _attempt?.Cancel(); e.Cancel = true; Hide(); }
        else { _closed = true; _lifetime.Cancel(); }
        base.OnFormClosing(e);
    }
    private void SessionEnded(object? sender, EventArgs e)
    {
        if (IsDisposed || _closed) return;
        if (InvokeRequired) { try { BeginInvoke(new Action(() => SessionEnded(sender, e))); } catch (InvalidOperationException) { } return; }
        _closed = true; passwordTextBox.Clear(); _lifetime.Cancel(); Close();
    }
    private void ReleaseResources()
    {
        if (_cleaned) return;
        _cleaned = _closed = true; passwordTextBox.Clear(); _lifetime.Cancel();
        if (_service is not null) { _service.SessionEnded -= SessionEnded; _service.Dispose(); }
        _lifetime.Dispose();
    }
}

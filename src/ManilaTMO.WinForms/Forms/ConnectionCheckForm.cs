using ManilaTMO.WinForms.Infrastructure;
using ManilaTMO.WinForms.Services;

namespace ManilaTMO.WinForms.Forms;

public partial class ConnectionCheckForm : Form
{
    private readonly ConnectionCheckService? _service;
    private readonly IExceptionLogger? _logger;
    private readonly CancellationTokenSource _lifetime = new();
    private bool _checking;
    private bool _closing;
    private bool _lifetimeDisposed;

    public event EventHandler? ConnectionSucceeded;

    // The parameterless constructor allows the Visual Studio Forms Designer to open this form.
    public ConnectionCheckForm()
    {
        InitializeComponent();
    }

    public ConnectionCheckForm(ConnectionCheckService service, IExceptionLogger logger) : this()
    {
        _service = service;
        _logger = logger;
        logPathLabel.Text = $"Diagnostic logs: {logger.LogDirectory}";
    }

    private async void ConnectionCheckForm_Shown(object? sender, EventArgs e)
    {
        if (_service is not null)
            await CheckConnectionAsync();
    }

    private async void retryButton_Click(object? sender, EventArgs e) => await CheckConnectionAsync();

    private void exitButton_Click(object? sender, EventArgs e) => Close();

    private void ConnectionCheckForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        _closing = true;
        _lifetime.Cancel();
    }

    private async Task CheckConnectionAsync()
    {
        if (_checking || _closing || _service is null)
            return;

        _checking = true;
        retryButton.Enabled = false;
        statusLabel.Text = "Checking the local SQL Server connection...";
        statusLabel.ForeColor = SystemColors.ControlText;
        progressBar.Visible = true;

        try
        {
            var result = await _service.CheckAsync(_lifetime.Token);
            if (_closing || IsDisposed)
                return;

            statusLabel.Text = result.Message;
            statusLabel.ForeColor = result.IsConnected ? Color.DarkGreen : Color.Firebrick;
            retryButton.Text = result.IsConnected ? "Check &again" : "&Retry";
            if (!result.LogWritten)
                statusLabel.Text += "\nThe diagnostic log could not be written. Check local folder permissions.";
            if (result.IsConnected)
                ConnectionSucceeded?.Invoke(this, EventArgs.Empty);
        }
        catch (OperationCanceledException) when (_closing)
        {
            // Closing the form cancels the active connection attempt.
        }
        catch (Exception exception)
        {
            bool logged = _logger?.TryLog(exception, "Connection check UI") ?? false;
            if (!_closing && !IsDisposed)
            {
                statusLabel.Text = "An unexpected error occurred. Select Retry to try again."
                    + (logged ? " Technical details were logged." : " The diagnostic log could not be written.");
                statusLabel.ForeColor = Color.Firebrick;
                retryButton.Text = "&Retry";
            }
        }
        finally
        {
            _checking = false;
            if (!_closing && !IsDisposed)
            {
                progressBar.Visible = false;
                retryButton.Enabled = true;
                retryButton.Focus();
            }
        }
    }
}

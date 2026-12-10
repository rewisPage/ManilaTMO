using ManilaTMO.WinForms.Infrastructure;
using ManilaTMO.WinForms.Services;

namespace ManilaTMO.WinForms.Forms;

public partial class LoginForm : Form
{
    private readonly AuthenticationService? _authentication;
    private readonly SessionContext? _session;
    private readonly IExceptionLogger? _logger;
    private readonly CancellationTokenSource _lifetime = new();
    private bool _busy, _closing, _cleaned;
    public event EventHandler? Authenticated;

    public LoginForm() => InitializeComponent();

    public LoginForm(AuthenticationService authentication, SessionContext session, IExceptionLogger logger) : this()
    {
        _authentication = authentication;
        _session = session;
        _logger = logger;
    }

    private async void loginButton_Click(object? sender, EventArgs e) => await LoginAsync();
    private void exitButton_Click(object? sender, EventArgs e) => Close();

    private async Task LoginAsync()
    {
        if (_busy || _closing || _authentication is null) return;
        if (string.IsNullOrWhiteSpace(usernameTextBox.Text) || passwordTextBox.TextLength == 0)
        {
            statusLabel.Text = "Enter your username and password.";
            if (string.IsNullOrWhiteSpace(usernameTextBox.Text)) usernameTextBox.Focus();
            else passwordTextBox.Focus();
            return;
        }
        char[] password = passwordTextBox.Text.ToCharArray();
        passwordTextBox.Clear();
        _busy = true;
        loginButton.Enabled = usernameTextBox.Enabled = passwordTextBox.Enabled = false;
        progressBar.Visible = true;
        statusLabel.Text = "Signing in...";
        try
        {
            var result = await _authentication.LoginAsync(usernameTextBox.Text, password, _lifetime.Token);
            if (_closing || IsDisposed) return;
            if (result.IsAuthenticated && _session!.IsAuthenticated)
            {
                usernameTextBox.Clear();
                statusLabel.Text = "";
                Authenticated?.Invoke(this, EventArgs.Empty);
            }
            else
                statusLabel.Text = result.Message + (result.LogWritten ? "" : " Diagnostic logging is unavailable.");
        }
        catch (OperationCanceledException) when (_closing) { }
        catch (Exception exception)
        {
            _logger.TryLogSafely(exception, "Login interface");
            if (!_closing && !IsDisposed) statusLabel.Text = "Sign-in could not be completed. Please try again.";
        }
        finally
        {
            Array.Clear(password);
            _busy = false;
            if (!_closing && !IsDisposed)
            {
                loginButton.Enabled = usernameTextBox.Enabled = passwordTextBox.Enabled = true;
                progressBar.Visible = false;
                passwordTextBox.Focus();
            }
        }
    }

    private void LoginForm_FormClosing(object? sender, FormClosingEventArgs e) => ClearSensitiveInput();

    private void ClearSensitiveInput()
    {
        if (_closing) return;
        _closing = true;
        _lifetime.Cancel();
        usernameTextBox.Clear();
        passwordTextBox.Clear();
    }

    private void ReleaseResources()
    {
        if (_cleaned) return;
        _cleaned = true;
        ClearSensitiveInput();
        _lifetime.Dispose();
    }
}

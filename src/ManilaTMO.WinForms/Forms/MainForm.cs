using System.ComponentModel;
using ManilaTMO.WinForms.Models;
using ManilaTMO.WinForms.Services;

namespace ManilaTMO.WinForms.Forms;

public partial class MainForm : Form
{
    private readonly SessionContext? _session;
    private AuthenticatedSession? _identity;
    private bool _invalidated, _cleaned;
    public event EventHandler? LogoutRequested;
    public event EventHandler? SessionInvalidated;

    public MainForm() => InitializeComponent();

    public MainForm(SessionContext session)
    {
        _identity = session.Current ?? throw new InvalidOperationException("An authenticated session is required.");
        _session = session;
        InitializeComponent();
        identityLabel.Text = _identity.DisplayName + "  |  " + _identity.PersonnelNumber;
        session.SessionEnded += SessionEnded;
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || DesignMode) return;
        if (_identity is null || !ReferenceEquals(_session?.Current, _identity)) InvalidateSession();
    }

    protected override void OnActivated(EventArgs e)
    {
        base.OnActivated(e);
        if (_session is not null && !ReferenceEquals(_session.Current, _identity)) InvalidateSession();
    }

    private void logoutButton_Click(object? sender, EventArgs e) => LogoutRequested?.Invoke(this, EventArgs.Empty);

    private void SessionEnded(object? sender, EventArgs e)
    {
        if (IsDisposed || Disposing) return;
        if (InvokeRequired)
        {
            try { BeginInvoke(new Action(InvalidateSession)); }
            catch (InvalidOperationException) when (IsDisposed || Disposing || !IsHandleCreated) { }
        }
        else InvalidateSession();
    }

    private void InvalidateSession()
    {
        if (_invalidated || IsDisposed) return;
        _invalidated = true;
        _identity = null;
        identityLabel.Text = "";
        Enabled = false;
        Hide();
        SessionInvalidated?.Invoke(this, EventArgs.Empty);
        if (!IsDisposed) Close();
    }

    private void ReleaseResources()
    {
        if (_cleaned) return;
        _cleaned = true;
        if (_session is not null) _session.SessionEnded -= SessionEnded;
        _identity = null;
        identityLabel.Text = "";
    }
}

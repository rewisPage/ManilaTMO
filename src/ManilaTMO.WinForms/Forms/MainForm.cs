using System.ComponentModel;
using ManilaTMO.WinForms.Models;
using ManilaTMO.WinForms.Services;

namespace ManilaTMO.WinForms.Forms;

public partial class MainForm : Form
{
    private readonly SessionContext? _session;
    private AuthenticatedSession? _identity;
    private readonly Func<PersonnelService>? _personnelFactory;
    private PersonnelDirectoryForm? _directory;
    private MyProfileForm? _profile;
    private bool _invalidated, _cleaned;
    public event EventHandler? LogoutRequested;
    public event EventHandler? SessionInvalidated;

    public MainForm() => InitializeComponent();

    public MainForm(SessionContext session, Func<PersonnelService>? personnelFactory = null)
    {
        _identity = session.Current ?? throw new InvalidOperationException("An authenticated session is required.");
        _session = session;
        _personnelFactory = personnelFactory;
        InitializeComponent();
        personnelButton.Enabled = profileButton.Enabled = personnelFactory is not null;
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

    private void personnelButton_Click(object? sender, EventArgs e)
    {
        if (_personnelFactory is null || !ReferenceEquals(_session?.Current, _identity) || _identity is null) return;
        if (_directory is { IsDisposed: false }) { _directory.Activate(); return; }
        _directory = new PersonnelDirectoryForm(_personnelFactory());
        _directory.Show(this);
    }

    private void profileButton_Click(object? sender, EventArgs e)
    {
        if (_personnelFactory is null || !ReferenceEquals(_session?.Current, _identity) || _identity is null) return;
        if (_profile is { IsDisposed: false }) { _profile.Activate(); return; }
        _profile = new MyProfileForm(_personnelFactory());
        _profile.ProfileSaved += async (_, _) =>
        {
            if (_directory is { IsDisposed: false }) await _directory.RefreshRecordsAsync();
        };
        _profile.Show(this);
    }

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
        _directory?.Dispose();
        _profile?.Dispose();
        if (_session is not null) _session.SessionEnded -= SessionEnded;
        _identity = null;
        identityLabel.Text = "";
    }
}

using System.ComponentModel;
using ManilaTMO.WinForms.Models;
using ManilaTMO.WinForms.Services;

namespace ManilaTMO.WinForms.Forms;

public partial class MainForm : Form
{
    private readonly SessionContext? _session;
    private AuthenticatedSession? _identity;
    private readonly Func<PersonnelService>? _personnelFactory;
    private readonly Func<DriverService>? _driverFactory;
    private DriversForm? _drivers;
    private readonly Func<VehicleService>? _vehicleFactory;
    private VehiclesForm? _vehicles;
    private readonly Func<ViolationService>? _violationFactory;
    private readonly Func<TrafficEnforcerService>? _enforcerFactory;
    private ViolationsForm? _violations;
    private TrafficEnforcersForm? _enforcers;
    private PersonnelDirectoryForm? _directory;
    private MyProfileForm? _profile;
    private readonly Func<ITicketEntryService>? _ticketFactory;
    private TicketEditForm? _ticket;
    private readonly Func<ITicketReadService>? _ticketReadFactory;
    private TicketsForm? _tickets;
    private readonly Func<ITicketUpdateService>? _ticketUpdateFactory;
    private readonly Dictionary<int, TicketUpdateForm> _ticketUpdates = new();
    private readonly Func<ITicketDeleteService>? _ticketDeleteFactory;
    private readonly Func<IReportService>? _reportFactory;
    private readonly Func<IReportPdfExportService>? _reportPdfFactory;
    private ReportsForm? _reports;
    private readonly Dictionary<int, PasswordConfirmDialog> _ticketDeletes = new();
    private bool _invalidated, _cleaned;
    public event EventHandler? LogoutRequested;
    public event EventHandler? SessionInvalidated;

    public MainForm() => InitializeComponent();

    public MainForm(SessionContext session, Func<PersonnelService>? personnelFactory = null, Func<DriverService>? driverFactory = null,
        Func<VehicleService>? vehicleFactory = null, Func<ViolationService>? violationFactory = null, Func<TrafficEnforcerService>? enforcerFactory = null,
        Func<ITicketEntryService>? ticketFactory = null, Func<ITicketReadService>? ticketReadFactory = null,
        Func<ITicketUpdateService>? ticketUpdateFactory = null, Func<ITicketDeleteService>? ticketDeleteFactory = null,
        Func<IReportService>? reportFactory = null, Func<IReportPdfExportService>? reportPdfFactory = null)
    {
        _identity = session.Current ?? throw new InvalidOperationException("An authenticated session is required.");
        _session = session;
        _personnelFactory = personnelFactory;
        _driverFactory = driverFactory;
        _vehicleFactory = vehicleFactory;
        _violationFactory = violationFactory;
        _enforcerFactory = enforcerFactory;
        _ticketFactory = ticketFactory;
        _ticketReadFactory = ticketReadFactory;
        _ticketUpdateFactory = ticketUpdateFactory;
        _ticketDeleteFactory = ticketDeleteFactory;
        _reportFactory = reportFactory;
        _reportPdfFactory = reportPdfFactory;
        InitializeComponent();
        personnelButton.Enabled = profileButton.Enabled = personnelFactory is not null;
        driversButton.Enabled = driverFactory is not null;
        vehiclesButton.Enabled = vehicleFactory is not null && driverFactory is not null;
        violationsButton.Enabled = violationFactory is not null;
        enforcersButton.Enabled = enforcerFactory is not null;
        ticketsButton.Enabled = ticketFactory is not null && ticketReadFactory is not null;
        reportsButton.Enabled = reportFactory is not null;
        reportsButton.Click += reportsButton_Click;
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

    private void reportsButton_Click(object? sender, EventArgs e)
    {
        if (_reportFactory is null || _identity is null || !ReferenceEquals(_session?.Current, _identity)) return;
        if (_reports is { IsDisposed: false }) { if (!_reports.Visible) _reports.Show(this); _reports.Activate(); return; }
        _reports = new ReportsForm(_reportFactory(), _reportPdfFactory?.Invoke());
        _reports.Show(this);
    }

    private void ticketsButton_Click(object? sender, EventArgs e)
    {
        if (_ticketReadFactory is null || _identity is null || !ReferenceEquals(_session?.Current, _identity)) return;
        if (_tickets is { IsDisposed: false }) { _tickets.Activate(); return; }
        _tickets = new TicketsForm(_ticketReadFactory(), _ticketReadFactory);
        _tickets.NewTicketRequested += (_, _) => OpenTicketEntry();
        if (_ticketUpdateFactory is not null) _tickets.EditTicketRequested += OpenTicketUpdate;
        if (_ticketDeleteFactory is not null) _tickets.DeleteTicketRequested += OpenTicketDelete;
        _tickets.Show(this);
    }

    private void OpenTicketUpdate(int ticketID)
    {
        if (_ticketUpdateFactory is null || _identity is null || !ReferenceEquals(_session?.Current, _identity)) return;
        if (_ticketDeletes.TryGetValue(ticketID, out var deleting) && !deleting.IsDisposed)
        { if (!deleting.Visible) deleting.Show(this); deleting.Activate(); return; }
        if (_ticketUpdates.TryGetValue(ticketID, out var existing) && !existing.IsDisposed)
        { if (!existing.Visible) existing.Show(this); existing.Activate(); return; }
        var editor = new TicketUpdateForm(_ticketUpdateFactory(), ticketID);
        _ticketUpdates[ticketID] = editor;
        editor.TicketConfirmed += async (_, _) =>
        {
            if (ReferenceEquals(_session?.Current, _identity) && _identity is not null && _tickets is { IsDisposed: false } list)
                await list.TicketUpdatedAsync(ticketID);
        };
        editor.Show(this);
    }

    private void OpenTicketDelete(int ticketID)
    {
        if (_ticketDeleteFactory is null || _identity is null || !ReferenceEquals(_session?.Current, _identity)) return;
        if (_ticketUpdates.TryGetValue(ticketID, out var editing) && !editing.IsDisposed)
        {
            if (!editing.Visible) editing.Show(this);
            editing.Activate();
            MessageBox.Show(editing, "Close this ticket's editor using its Save/Cancel controls before deleting. Unresolved saves must be checked first.",
                "Ticket editor is open", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        if (_ticketDeletes.TryGetValue(ticketID, out var existing) && !existing.IsDisposed)
        { if (!existing.Visible) existing.Show(this); existing.Activate(); return; }
        var dialog = new PasswordConfirmDialog(_ticketDeleteFactory(), ticketID);
        _ticketDeletes[ticketID] = dialog;
        dialog.TicketDeleted += async (_, _) =>
        {
            if (_identity is null || !ReferenceEquals(_session?.Current, _identity)) return;
            try
            {
                if (_tickets is { IsDisposed: false } list && !await list.TicketDeletedAsync(ticketID))
                    dialog.ReportRefreshFailure();
            }
            catch { dialog.ReportRefreshFailure(); }
        };
        dialog.Show(this);
    }

    private void OpenTicketEntry()
    {
        if (_ticketFactory is null || _identity is null || !ReferenceEquals(_session?.Current, _identity)) return;
        if (_ticket is { IsDisposed: false })
        {
            if (!_ticket.Visible) _ticket.Show(this);
            _ticket.Activate();
            return;
        }
        _ticket = new TicketEditForm(_ticketFactory());
        _ticket.TicketConfirmed += async (_, _) =>
        {
            if (ReferenceEquals(_session?.Current, _identity) && _identity is not null && _tickets is { IsDisposed: false })
                await _tickets.RefreshRecordsAsync();
        };
        _ticket.Show(this);
    }

    private void driversButton_Click(object? sender, EventArgs e)
    {
        if (_driverFactory is null || _identity is null || !ReferenceEquals(_session?.Current, _identity)) return;
        if (_drivers is { IsDisposed: false }) { _drivers.Activate(); return; }
        _drivers = new DriversForm(_driverFactory(), _driverFactory);
        _drivers.Show(this);
    }

    private void personnelButton_Click(object? sender, EventArgs e)
    {
        if (_personnelFactory is null || !ReferenceEquals(_session?.Current, _identity) || _identity is null) return;
        if (_directory is { IsDisposed: false }) { _directory.Activate(); return; }
        _directory = new PersonnelDirectoryForm(_personnelFactory());
        _directory.Show(this);
    }

    private void enforcersButton_Click(object? sender, EventArgs e)
    {
        if (_enforcerFactory is null || _identity is null || !ReferenceEquals(_session?.Current, _identity)) return;
        if (_enforcers is { IsDisposed: false }) { _enforcers.Activate(); return; }
        _enforcers = new TrafficEnforcersForm(_enforcerFactory(), _enforcerFactory);
        _enforcers.Show(this);
    }

    private void violationsButton_Click(object? sender, EventArgs e)
    {
        if (_violationFactory is null || _identity is null || !ReferenceEquals(_session?.Current, _identity)) return;
        if (_violations is { IsDisposed: false }) { _violations.Activate(); return; }
        _violations = new ViolationsForm(_violationFactory(), _violationFactory);
        _violations.Show(this);
    }

    private void vehiclesButton_Click(object? sender, EventArgs e)
    {
        if (_vehicleFactory is null || _driverFactory is null || _identity is null || !ReferenceEquals(_session?.Current, _identity)) return;
        if (_vehicles is { IsDisposed: false }) { _vehicles.Activate(); return; }
        _vehicles = new VehiclesForm(_vehicleFactory(), _vehicleFactory, _driverFactory);
        _vehicles.Show(this);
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
        _drivers?.Dispose();
        _vehicles?.Dispose();
        _violations?.Dispose();
        _enforcers?.Dispose();
        _ticket?.Dispose();
        _tickets?.Dispose();
        _reports?.Dispose();
        foreach (var editor in _ticketUpdates.Values) editor.Dispose();
        _ticketUpdates.Clear();
        foreach (var dialog in _ticketDeletes.Values) dialog.Dispose();
        _ticketDeletes.Clear();
        if (_session is not null) _session.SessionEnded -= SessionEnded;
        _identity = null;
        identityLabel.Text = "";
    }
}

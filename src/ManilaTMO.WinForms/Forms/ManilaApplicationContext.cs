using ManilaTMO.WinForms.Infrastructure;
using ManilaTMO.WinForms.Services;

namespace ManilaTMO.WinForms.Forms;

public sealed class ManilaApplicationContext : ApplicationContext
{
    private readonly AuthenticationService _authentication;
    private readonly SessionContext _session;
    private readonly IExceptionLogger _logger;
    private readonly Func<PersonnelService>? _personnelFactory;
    private readonly Func<DriverService>? _driverFactory;
    private readonly Func<VehicleService>? _vehicleFactory;
    private readonly Func<ViolationService>? _violationFactory;
    private readonly Func<TrafficEnforcerService>? _enforcerFactory;
    private readonly Func<ITicketEntryService>? _ticketFactory;
    private readonly Func<ITicketReadService>? _ticketReadFactory;
    private readonly Func<ITicketUpdateService>? _ticketUpdateFactory;
    private readonly Func<ITicketDeleteService>? _ticketDeleteFactory;
    private readonly Func<IReportService>? _reportFactory;
    private readonly Func<IReportPdfExportService>? _reportPdfFactory;
    private bool _exiting;
    internal Form? ActiveForm { get; private set; }

    public ManilaApplicationContext(ConnectionCheckService connection, AuthenticationService authentication,
        SessionContext session, IExceptionLogger logger, Func<PersonnelService>? personnelFactory = null,
        Func<DriverService>? driverFactory = null, Func<VehicleService>? vehicleFactory = null, Func<ViolationService>? violationFactory = null, Func<TrafficEnforcerService>? enforcerFactory = null,
        Func<ITicketEntryService>? ticketFactory = null, Func<ITicketReadService>? ticketReadFactory = null,
        Func<ITicketUpdateService>? ticketUpdateFactory = null, Func<ITicketDeleteService>? ticketDeleteFactory = null,
        Func<IReportService>? reportFactory = null, Func<IReportPdfExportService>? reportPdfFactory = null)
    {
        _authentication = authentication;
        _session = session;
        _logger = logger;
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
        var checker = new ConnectionCheckForm(connection, logger);
        checker.ConnectionSucceeded += (_, _) => ShowLogin();
        SwitchTo(checker);
    }

    private void ShowLogin()
    {
        if (_exiting) return;
        var login = new LoginForm(_authentication, _session, _logger);
        login.Authenticated += (_, _) =>
        {
            if (_exiting || !ReferenceEquals(ActiveForm, login) || !_session.IsAuthenticated) return;
            var main = new MainForm(_session, _personnelFactory, _driverFactory, _vehicleFactory, _violationFactory, _enforcerFactory, _ticketFactory, _ticketReadFactory, _ticketUpdateFactory, _ticketDeleteFactory, _reportFactory, _reportPdfFactory);
            main.SessionInvalidated += (_, _) => { if (ReferenceEquals(ActiveForm, main)) ShowLogin(); };
            main.LogoutRequested += (_, _) =>
            {
                _authentication.Logout();
                if (ReferenceEquals(ActiveForm, main)) ShowLogin();
            };
            SwitchTo(main);
        };
        SwitchTo(login);
    }

    private void SwitchTo(Form next)
    {
        if (_exiting) { next.Dispose(); return; }
        var previous = ActiveForm;
        ActiveForm = next;
        next.FormClosed += (_, _) => { if (ReferenceEquals(ActiveForm, next)) ExitThread(); };
        previous?.Close();
        previous?.Dispose();
        next.Show();
    }

    protected override void ExitThreadCore()
    {
        if (_exiting) return;
        _exiting = true;
        var form = ActiveForm;
        ActiveForm = null;
        _authentication.Logout();
        form?.Close();
        form?.Dispose();
        base.ExitThreadCore();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing && !_exiting) ExitThreadCore();
        base.Dispose(disposing);
    }
}

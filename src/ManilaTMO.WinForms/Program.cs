using ManilaTMO.WinForms.Configuration;
using ManilaTMO.WinForms.Data;
using ManilaTMO.WinForms.Forms;
using ManilaTMO.WinForms.Infrastructure;
using ManilaTMO.WinForms.Services;

namespace ManilaTMO.WinForms;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        IExceptionLogger logger = new FileExceptionLogger();
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (_, args) =>
        {
            ShowFatalError(logger, args.Exception, "UI thread");
            Application.Exit();
        };
        AppDomain.CurrentDomain.UnhandledException += (_, args) =>
        {
            if (args.ExceptionObject is Exception exception)
                logger.TryLog(exception, "Unhandled process exception");
        };
        TaskScheduler.UnobservedTaskException += (_, args) =>
        {
            logger.TryLog(args.Exception, "Unobserved task exception");
            args.SetObserved();
        };

        try
        {
            ApplicationConfiguration.Initialize();
            var service = new ConnectionCheckService(
                new ConnectionSettingsProvider(), new SqlServerConnectionProbe(), logger);
            var session = new SessionContext();
            var authentication = new AuthenticationService(new SqlAuthenticationRepository(new()),
                new Pbkdf2PasswordVerifier(), session, logger);
            var personnel = new SqlPersonnelRepository(new());
            var drivers = new SqlDriverRepository(new());
            var vehicles = new SqlVehicleRepository(new());
            var violations = new SqlViolationRepository(new());
            var enforcers = new SqlTrafficEnforcerRepository(new());
            using var confirmation = new TicketPasswordConfirmationService(new SqlAuthenticationRepository(new()),
                new Pbkdf2PasswordVerifier(), session);
            using var context = new ManilaApplicationContext(service, authentication, session, logger,
                () => new PersonnelService(personnel, personnel, session, logger),
                () => new DriverService(drivers, personnel, session, logger),
                () => new VehicleService(vehicles, session, logger),
                () => new ViolationService(violations, session, logger),
                () => new TrafficEnforcerService(enforcers, session, logger),
                () => new TicketService(new Configuration.ConnectionSettingsProvider(), session, logger),
                () => new TicketReadService(new Configuration.ConnectionSettingsProvider(), session, logger),
                () => new TicketUpdateService(new Configuration.ConnectionSettingsProvider(), session, logger),
                () => new TicketDeleteService(new Configuration.ConnectionSettingsProvider(), confirmation, session, logger),
                () => new ReportService(new Configuration.ConnectionSettingsProvider(), session, logger),
                () => new ReportPdfExportService(session, logger));
            Application.Run(context);
        }
        catch (Exception exception)
        {
            ShowFatalError(logger, exception, "Application startup");
        }
    }

    private static void ShowFatalError(IExceptionLogger logger, Exception exception, string context)
    {
        bool logged = logger.TryLog(exception, context);
        string details = logged
            ? $"Technical details were saved to:\n{logger.LogDirectory}"
            : "The diagnostic log could not be written. Check your local folder permissions.";
        MessageBox.Show($"Manila-TMO encountered an unexpected error and must close.\n\n{details}",
            "Manila-TMO", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}

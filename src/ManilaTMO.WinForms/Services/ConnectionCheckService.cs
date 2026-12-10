using ManilaTMO.WinForms.Configuration;
using ManilaTMO.WinForms.Data;
using ManilaTMO.WinForms.Infrastructure;
using ManilaTMO.WinForms.Models;
using System.Text.Json;

namespace ManilaTMO.WinForms.Services;

public sealed class ConnectionCheckService
{
    private readonly ConnectionSettingsProvider _settingsProvider;
    private readonly IDatabaseConnectionProbe _probe;
    private readonly IExceptionLogger _logger;

    public ConnectionCheckService(ConnectionSettingsProvider settingsProvider,
        IDatabaseConnectionProbe probe, IExceptionLogger logger)
    {
        _settingsProvider = settingsProvider;
        _probe = probe;
        _logger = logger;
    }

    public async Task<ConnectionCheckResult> CheckAsync(CancellationToken cancellationToken)
    {
        try
        {
            cancellationToken.ThrowIfCancellationRequested();
            var connectionString = _settingsProvider.ReadConnectionString();
            await _probe.CheckAsync(connectionString, cancellationToken).ConfigureAwait(false);
            cancellationToken.ThrowIfCancellationRequested();
            return new ConnectionCheckResult(true,
                "Connected to the local SQL Server. Entering the application...");
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            // Closing the window is intentional, not an error to log or display.
            throw;
        }
        catch (Exception exception)
        {
            var logged = _logger.TryLogSafely(exception, "Local SQL Server connection check");
            var message = exception switch
            {
                FileNotFoundException =>
                    "appsettings.json is missing beside the application. Restore the file, then select Retry.",
                JsonException =>
                    "appsettings.json contains invalid JSON. Correct the file, then select Retry.",
                InvalidDataException or ArgumentException =>
                    "Check ConnectionStrings:LocalSqlServer in appsettings.json. Use a local SQL Server, "
                    + "Windows Integrated Security, and a Connect Timeout of 1 to 30 seconds, then select Retry.",
                IOException or UnauthorizedAccessException =>
                    "The application could not read appsettings.json. Check its location and file permissions, then select Retry.",
                _ =>
                    "Could not connect to the local SQL Server. Check that its service is running and "
                    + "appsettings.json names the correct local instance and an accessible database, then select Retry."
            };

            return new ConnectionCheckResult(false, message, logged);
        }
    }
}

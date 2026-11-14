using System.Net;
using System.Text.Json;
using Microsoft.Data.SqlClient;

namespace ManilaTMO.WinForms.Configuration;

public sealed class ConnectionSettingsProvider
{
    private readonly string _filePath;

    public ConnectionSettingsProvider(string? filePath = null)
    {
        _filePath = filePath ?? Path.Combine(AppContext.BaseDirectory, "appsettings.json");
    }

    public string ReadConnectionString()
    {
        // Read on every attempt so fixing the file does not require restarting the app.
        using var document = JsonDocument.Parse(File.ReadAllText(_filePath));
        if (document.RootElement.ValueKind != JsonValueKind.Object
            || !document.RootElement.TryGetProperty("ConnectionStrings", out var connectionStrings)
            || connectionStrings.ValueKind != JsonValueKind.Object
            || !connectionStrings.TryGetProperty("LocalSqlServer", out var setting)
            || setting.ValueKind != JsonValueKind.String
            || string.IsNullOrWhiteSpace(setting.GetString()))
        {
            throw new InvalidDataException("A LocalSqlServer connection string is required.");
        }

        var builder = new SqlConnectionStringBuilder(setting.GetString());
        if (!builder.IntegratedSecurity || !string.IsNullOrEmpty(builder.UserID)
            || !string.IsNullOrEmpty(builder.Password)
            || builder.Authentication != SqlAuthenticationMethod.NotSpecified)
        {
            throw new InvalidDataException("Use Windows Integrated Security without SQL credentials.");
        }

        if (!IsLocalDataSource(builder.DataSource))
        {
            throw new InvalidDataException("The SQL Server target must be on this computer.");
        }

        if (!string.IsNullOrWhiteSpace(builder.AttachDBFilename) || builder.UserInstance)
        {
            throw new InvalidDataException("Attaching or creating a database is outside Phase P0.");
        }

        if (builder.ConnectTimeout is < 1 or > 30)
        {
            throw new InvalidDataException("Connect Timeout must be between 1 and 30 seconds.");
        }

        // Recovery is explicit through the UI's Retry button.
        builder.ConnectRetryCount = 0;
        return builder.ConnectionString;
    }

    private static bool IsLocalDataSource(string dataSource)
    {
        var target = dataSource.Trim();
        var hasProtocol = target.StartsWith("tcp:", StringComparison.OrdinalIgnoreCase)
                          || target.StartsWith("lpc:", StringComparison.OrdinalIgnoreCase);
        if (hasProtocol)
        {
            target = target[4..];
        }

        var comma = target.LastIndexOf(',');
        var hasPort = comma >= 0;
        if (hasPort)
        {
            if (!ushort.TryParse(target[(comma + 1)..], out var port) || port == 0)
            {
                return false;
            }

            target = target[..comma];
        }

        var parts = target.Split('\\');
        if (parts.Length > 2 || (parts.Length == 2
            && (string.IsNullOrWhiteSpace(parts[1])
                || parts[1].Any(character => !char.IsLetterOrDigit(character)
                                            && character != '_' && character != '-'))))
        {
            return false;
        }

        var host = parts[0];
        if (host.Equals("(localdb)", StringComparison.OrdinalIgnoreCase))
        {
            return parts.Length == 2 && !hasProtocol && !hasPort;
        }

        return host.Equals(".", StringComparison.OrdinalIgnoreCase)
               || host.Equals("(local)", StringComparison.OrdinalIgnoreCase)
               || host.Equals("localhost", StringComparison.OrdinalIgnoreCase)
               || host.Equals(Environment.MachineName, StringComparison.OrdinalIgnoreCase)
               || (IPAddress.TryParse(host.Trim('[', ']'), out var address)
                   && IPAddress.IsLoopback(address));
    }
}

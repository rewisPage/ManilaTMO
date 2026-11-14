using System.Globalization;
using System.Security;
using System.Text;
using Microsoft.Data.SqlClient;

namespace ManilaTMO.WinForms.Infrastructure;

/// <summary>
/// Writes technical diagnostics only. Exception messages and Data are deliberately
/// omitted because parser/provider messages can contain credentials or personal data.
/// </summary>
public sealed class FileExceptionLogger : IExceptionLogger
{
    private readonly object _writeLock = new();

    public FileExceptionLogger(string? logDirectory = null)
    {
        LogDirectory = logDirectory ?? Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "ManilaTMO", "Logs");
    }

    public string LogDirectory { get; }

    public bool TryLog(Exception exception, string context)
    {
        try
        {
            var now = DateTimeOffset.Now;
            var entry = new StringBuilder()
                .Append('[').Append(now.ToString("O", CultureInfo.InvariantCulture)).Append("] ")
                .AppendLine(context.Replace('\r', ' ').Replace('\n', ' '));

            // Bound traversal in case a third-party exception contains a long chain.
            Exception? current = exception;
            for (var depth = 0; current is not null && depth < 8; depth++, current = current.InnerException)
            {
                entry.Append("Exception[").Append(depth).Append("]: ")
                    .Append(current.GetType().FullName)
                    .Append("; HResult=0x")
                    .AppendLine(current.HResult.ToString("X8", CultureInfo.InvariantCulture));

                if (current is SqlException sqlException)
                {
                    foreach (SqlError error in sqlException.Errors)
                    {
                        entry.Append("SQL Number=").Append(error.Number)
                            .Append("; State=").Append(error.State)
                            .Append("; Class=").Append(error.Class).AppendLine();
                    }
                }

                entry.AppendLine(current.StackTrace ?? "(No stack trace available.)");
            }

            entry.AppendLine();
            lock (_writeLock)
            {
                Directory.CreateDirectory(LogDirectory);
                var filePath = Path.Combine(LogDirectory,
                    $"errors-{now.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)}.log");
                File.AppendAllText(filePath, entry.ToString(), new UTF8Encoding(false));
            }

            return true;
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException
                                     or SecurityException or ArgumentException or NotSupportedException)
        {
            // Logging must not replace the original failure with another exception.
            return false;
        }
    }
}

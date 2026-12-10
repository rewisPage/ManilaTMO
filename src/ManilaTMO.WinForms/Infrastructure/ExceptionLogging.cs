using System.Runtime.ExceptionServices;

namespace ManilaTMO.WinForms.Infrastructure;

internal static class ExceptionLogging
{
    internal static bool TryLogSafely(this IExceptionLogger? logger, Exception error, string context)
    {
        try { return logger?.TryLog(error, context) ?? false; }
        catch { return false; }
    }

    // Image/PDF provider messages can contain source paths or complete report paragraphs.
    // Preserve useful metadata outside Message, which FileExceptionLogger deliberately omits.
    internal static bool TryLogTechnical(this IExceptionLogger logger, Exception error, string context)
    {
        try
        {
            var diagnostic = ExceptionDispatchInfo.SetRemoteStackTrace(new Exception(), error.StackTrace ?? "(No stack trace available.)");
            return logger.TryLogSafely(diagnostic, $"{context} / {error.GetType().FullName} / 0x{error.HResult:X8}");
        }
        catch { return false; }
    }
}

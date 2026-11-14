namespace ManilaTMO.WinForms.Infrastructure;

public interface IExceptionLogger
{
    string LogDirectory { get; }

    // Context must be a fixed operation label, never user input or a connection string.
    bool TryLog(Exception exception, string context);
}

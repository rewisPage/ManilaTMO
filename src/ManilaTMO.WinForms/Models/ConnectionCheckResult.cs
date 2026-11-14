namespace ManilaTMO.WinForms.Models;

public sealed record ConnectionCheckResult(
    bool IsConnected,
    string Message,
    bool LogWritten = true);

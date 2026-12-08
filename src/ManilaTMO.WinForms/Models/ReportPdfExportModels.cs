namespace ManilaTMO.WinForms.Models;

// A destination records the exact existing file the user agreed to replace.
public sealed record ReportPdfDestination(string Path, string? ExistingHash);
public enum ReportPdfStatus { Success, Cancelled, SessionEnded, Busy, Failed }
public sealed record ReportPdfResult(ReportPdfStatus Status, string Message, string? SavedPath = null)
{
    public bool Success => Status == ReportPdfStatus.Success;
}

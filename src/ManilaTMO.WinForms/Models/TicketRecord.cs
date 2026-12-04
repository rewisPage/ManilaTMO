namespace ManilaTMO.WinForms.Models;

public sealed record TicketChargeSelection(int ViolationID, string ExpectedName, decimal ExpectedFine);
public sealed record TicketCreateRequest(string TicketNumber, int DriverID, int VehicleID,
    int TrafficEnforcerID, DateTime ViolationDateTime, int GeographicLocationID, string StreetLandmark,
    bool PlateConfiscated, bool Towed, bool Impounded, string? Remarks,
    IReadOnlyList<TicketChargeSelection> Charges, TicketPhotoSelection? Photo = null)
{
    internal string? PhotoRelativePath { get; init; }
    internal bool AllowStoredPhotoRecovery { get; init; }
}
public sealed record TicketChargeSnapshot(int ViolationID, string ViolationNameAtRecording, decimal FineAmountAtRecording);
public sealed record TicketSaveReceipt(int TicketID, string TicketNumber, int EncodedByPersonnelID,
    DateTime ViolationDateTime, DateTime EncodedAt, IReadOnlyList<TicketChargeSnapshot> Charges, string? PhotoRelativePath = null)
{
    public decimal TotalFine => Charges.Sum(x => x.FineAmountAtRecording);
    internal bool IsVerificationOnly { get; init; }
}

public enum TicketSaveStatus
{
    Success, ValidationFailure, Conflict, SessionEnded, Busy, Cancelled, TechnicalFailure, Uncertain,
    // Only the internal rollback-harness constructor can return this. It is never a saved ticket.
    StagedForVerification
}
public sealed record TicketSaveResult(TicketSaveStatus Status, string Message,
    TicketSaveReceipt? Receipt = null, IReadOnlyDictionary<string, string>? Errors = null)
{
    public bool Success => Status == TicketSaveStatus.Success;
    public bool RequiresReconciliation => Status == TicketSaveStatus.Uncertain;
    internal Exception? Diagnostic { get; init; }
    public TicketPhotoResult? Photo { get; init; }
}
public enum TicketReconciliationStatus { Matching, Conflict, Absent, Unresolved, SessionEnded, Busy }
public sealed record TicketReconciliationResult(TicketReconciliationStatus Status, string Message,
    TicketSaveReceipt? Receipt = null, bool IsDeleted = false)
{
    internal Exception? Diagnostic { get; init; }
    public TicketPhotoResult? Photo { get; init; }
}
public sealed record TicketLookupResult<T>(T? Value, string Message, bool Success);

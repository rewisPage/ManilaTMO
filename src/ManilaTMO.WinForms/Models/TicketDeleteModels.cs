namespace ManilaTMO.WinForms.Models;

public enum TicketDeleteStatus
{
    Loaded, Committed, ConfirmedDeleted, AlreadyDeleted, Unchanged, ValidationFailure,
    PasswordRejected, Cooldown, Expired, SessionEnded, Conflict, Busy, Cancelled,
    TechnicalFailure, Uncertain, StagedForVerification
}

public sealed record TicketDeleteResult(TicketDeleteStatus Status, string Message, TicketEditSnapshot? Snapshot = null)
{
    public bool Confirmed => Status is TicketDeleteStatus.Committed or TicketDeleteStatus.ConfirmedDeleted;
}

internal static class TicketDeletionState
{
    internal static bool Preserved(TicketEditSnapshot original, TicketEditSnapshot deleted)
        => deleted.Header.IsDeleted && deleted.Header.DeletedAt is not null && deleted.Header.DeletedByPersonnelID is not null
        && original.SameState(deleted with { Header = deleted.Header with
        { IsDeleted = original.Header.IsDeleted, DeletedAt = original.Header.DeletedAt, DeletedByPersonnelID = original.Header.DeletedByPersonnelID } });
}

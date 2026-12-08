using System.Security.Cryptography;
using System.Text.Json;

namespace ManilaTMO.WinForms.Models;

public sealed record TicketEditableFields(int DriverID, int VehicleID, int TrafficEnforcerID,
    DateTime ViolationDateTime, int GeographicLocationID, string StreetLandmark,
    bool PlateConfiscated, bool Towed, bool Impounded, string? Remarks);
public sealed record TicketUpdateHeader(int TicketID, string TicketNumber, int EncodedByPersonnelID,
    DateTime EncodedAt, TicketEditableFields Fields, string? PhotoRelativePath, DateTime? UpdatedAt,
    bool IsDeleted, DateTime? DeletedAt, int? DeletedByPersonnelID);
public sealed record TicketStoredCharge(int TicketViolationID, int TicketID, int ViolationID,
    string ViolationNameAtRecording, decimal FineAmountAtRecording);
public sealed record TicketEditDisplay(string Driver, string Vehicle, string Enforcer, string Encoder, string Barangay);
public sealed record TicketEditSnapshot(TicketUpdateHeader Header, IReadOnlyList<TicketStoredCharge> Charges,
    TicketEditDisplay? Display = null)
{
    public decimal TotalFine => Charges.Sum(c => c.FineAmountAtRecording);
    internal bool IsVerificationOnly { get; init; }
    internal TicketEditSnapshot Freeze() => this with { Charges = Array.AsReadOnly(Charges.ToArray()) };
    internal bool SameState(TicketEditSnapshot other) => Header == other.Header
        && Charges.OrderBy(c => c.TicketViolationID).SequenceEqual(other.Charges.OrderBy(c => c.TicketViolationID));
    internal string StateHash() => Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(new
        { Header, Charges = Charges.OrderBy(c => c.TicketViolationID).ToArray() })));
    internal string LogicalHash(IReadOnlySet<int> retained) => Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(new
    {
        Header = Header with { UpdatedAt = null },
        Charges = Charges.OrderBy(c => c.ViolationID).Select(c => c with
            { TicketViolationID = retained.Contains(c.TicketViolationID) ? c.TicketViolationID : 0 }).ToArray()
    })));
}
public enum TicketPhotoAction { Keep, Add, Replace, Remove }
public sealed record TicketUpdateCharge(int ViolationID, string Name, decimal Fine, int? RetainedRowID = null)
{
    public string Pricing => RetainedRowID.HasValue ? "Recorded price" : "Current catalog price";
}
public sealed record TicketUpdateRequest(TicketEditableFields Fields, IReadOnlyList<TicketUpdateCharge> Charges,
    TicketPhotoAction PhotoAction = TicketPhotoAction.Keep, TicketPhotoSelection? Photo = null)
{
    internal string? PhotoRelativePath { get; init; }
    public static TicketUpdateRequest From(TicketEditSnapshot snapshot) => new(snapshot.Header.Fields,
        Array.AsReadOnly(snapshot.Charges.Select(c => new TicketUpdateCharge(c.ViolationID,
            c.ViolationNameAtRecording, c.FineAmountAtRecording, c.TicketViolationID)).ToArray()));
    internal TicketEditSnapshot Desired(TicketEditSnapshot original) => new(original.Header with
    {
        Fields = Fields,
        PhotoRelativePath = PhotoAction == TicketPhotoAction.Keep ? original.Header.PhotoRelativePath
            : PhotoAction == TicketPhotoAction.Remove ? null : PhotoRelativePath
    }, Array.AsReadOnly(Charges.Select(c => new TicketStoredCharge(c.RetainedRowID ?? 0,
        original.Header.TicketID, c.ViolationID, c.Name, c.Fine)).ToArray()));
    internal bool Matches(TicketEditSnapshot original, TicketEditSnapshot current)
    {
        var desired = Desired(original);
        if (current.Header != desired.Header with { UpdatedAt = current.Header.UpdatedAt }
            || current.Charges.Count != Charges.Count) return false;
        return Charges.All(c => current.Charges.Any(s => s.TicketID == original.Header.TicketID
            && s.ViolationID == c.ViolationID && s.ViolationNameAtRecording == c.Name && s.FineAmountAtRecording == c.Fine
            && (c.RetainedRowID is int id ? s.TicketViolationID == id
                : !original.Charges.Any(o => o.TicketViolationID == s.TicketViolationID))));
    }
}
public enum TicketUpdateStatus
{
    Success, NoChanges, ValidationFailure, Conflict, SessionEnded, Busy, Cancelled, TechnicalFailure,
    Uncertain, StagedForVerification, Matching, Unchanged
}
public sealed record TicketUpdateResult(TicketUpdateStatus Status, string Message, TicketEditSnapshot? Snapshot = null)
{
    public bool Confirmed => Status is TicketUpdateStatus.Success or TicketUpdateStatus.Matching;
    public TicketPhotoResult? Photo { get; init; }
    internal Exception? Diagnostic { get; init; }
}

internal static class TicketUpdateRules
{
    internal static TicketUpdateRequest? Normalize(TicketEditSnapshot original, TicketUpdateRequest? request,
        DateTimeOffset now, out string error, bool prepared = false)
    {
        error = "Review the fields, charge selection and photo action.";
        if (request?.Fields is not { } f || request.Charges is null || !Enum.IsDefined(request.PhotoAction)) return null;
        if (f.DriverID <= 0 || f.VehicleID <= 0 || f.TrafficEnforcerID <= 0 || f.GeographicLocationID <= 0)
        { error = "Select a driver, vehicle, enforcer and Manila barangay."; return null; }
        if (f.ViolationDateTime.Kind != DateTimeKind.Unspecified || f.ViolationDateTime > now.ToOffset(TimeSpan.FromHours(8)).DateTime)
        { error = "Enter a Manila incident date/time that is not in the future."; return null; }
        if (string.IsNullOrWhiteSpace(f.StreetLandmark) || f.StreetLandmark.Length > 200 || f.StreetLandmark.Any(char.IsControl))
        { error = "Enter a street or landmark up to 200 characters without control characters."; return null; }
        if (f.Remarks?.Length > 500 || (f.Remarks?.Any(c => char.IsControl(c) && c is not '\r' and not '\n') ?? false))
        { error = "Remarks may contain up to 500 characters and normal line breaks."; return null; }
        var charges = request.Charges.ToArray();
        if (charges.Length == 0 || charges.Any(c => c is null || c.ViolationID <= 0 || string.IsNullOrWhiteSpace(c.Name)
            || c.Name.Length > 150 || c.Fine < 0 || c.Fine > 9999999999.99m || decimal.Round(c.Fine, 2) != c.Fine)
            || charges.Select(c => c.ViolationID).Distinct().Count() != charges.Length)
        { error = "Select at least one distinct charge with a valid reviewed name and fine; duplicates are not allowed."; return null; }
        foreach (var c in charges.Where(c => c.RetainedRowID.HasValue))
            if (!original.Charges.Any(o => o.TicketViolationID == c.RetainedRowID && o.TicketID == original.Header.TicketID
                && o.ViolationID == c.ViolationID && o.ViolationNameAtRecording == c.Name && o.FineAmountAtRecording == c.Fine))
            { error = "A retained charge was changed. Reload the ticket; only new selections use current catalog prices."; return null; }
        bool hasPhoto = original.Header.PhotoRelativePath is not null;
        if (request.PhotoAction == TicketPhotoAction.Add && hasPhoto)
        { error = "This ticket already has a photo association. Choose Keep, Replace or Remove."; return null; }
        if (request.PhotoAction == TicketPhotoAction.Replace && !hasPhoto)
        { error = "This ticket has no photo association. Choose Add to attach a photograph."; return null; }
        if (request.PhotoAction is TicketPhotoAction.Add or TicketPhotoAction.Replace
                ? prepared ? !TicketPhotoPath.IsValid(request.PhotoRelativePath) : request.Photo is null
                : request.Photo is not null || request.PhotoRelativePath is not null)
        { error = "Choose a validated JPEG/PNG for Add or Replace, or choose Keep/Remove without a new image."; return null; }
        var clean = f with
        {
            StreetLandmark = f.StreetLandmark == original.Header.Fields.StreetLandmark ? f.StreetLandmark : f.StreetLandmark.Trim(),
            Remarks = f.Remarks == original.Header.Fields.Remarks ? f.Remarks : string.IsNullOrWhiteSpace(f.Remarks) ? null : f.Remarks.Trim(),
            ViolationDateTime = new DateTime(f.ViolationDateTime.Ticks / TimeSpan.TicksPerSecond * TimeSpan.TicksPerSecond, DateTimeKind.Unspecified)
        };
        error = "";
        return request with { Fields = clean, Charges = Array.AsReadOnly(charges.OrderBy(c => c.ViolationID).ToArray()) };
    }
}

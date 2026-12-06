namespace ManilaTMO.WinForms.Models;

public sealed record TicketSearch(string TicketNumber = "", int? ViolationID = null,
    DateTime? IncidentDate = null, string Location = "", long Page = 1)
{
    public const int PageSize = 50;
}
public sealed record TicketListRow(int TicketID, string TicketNumber, DateTime ViolationDateTime,
    string DriverName, string LicenseNumber, string PlateNumber, string EnforcerName,
    string Location, long ChargeCount, decimal TotalRecordedFine, string EncoderName, DateTime EncodedAt);
public sealed record TicketPage(IReadOnlyList<TicketListRow> Rows, long Total, long Page)
{
    public long Pages => Math.Max(1, Total / TicketSearch.PageSize + (Total % TicketSearch.PageSize == 0 ? 0 : 1));
}
public sealed record TicketChargeDetail(int TicketViolationID, int ViolationID, string ViolationCode,
    string ViolationNameAtRecording, decimal FineAmountAtRecording, bool IsActive);
public sealed record TicketDetails(TicketListRow Header, int EncoderPersonnelID, string EncoderNumber,
    string VehicleDescription, string OwnerName, string OwnerLicenseNumber, string BadgeNumber,
    bool PlateConfiscated, bool Towed, bool Impounded, string Remarks,
    IReadOnlyList<TicketChargeDetail> Charges)
{
    public decimal TotalFine => Charges.Sum(c => c.FineAmountAtRecording);
}
public sealed record TicketPhotoReference(int TicketID, string? RelativePath);
public enum TicketReadStatus { Success, ValidationFailure, NotFound, SessionEnded, Cancelled, TechnicalFailure }
public sealed record TicketReadResult<T>(TicketReadStatus Status, T? Value = default, string Message = "")
{
    public bool Success => Status == TicketReadStatus.Success;
}

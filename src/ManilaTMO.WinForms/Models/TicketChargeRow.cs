namespace ManilaTMO.WinForms.Models;

public sealed record TicketChargeRow(int ViolationID, string ViolationCode, string ViolationName, decimal FineAmount);

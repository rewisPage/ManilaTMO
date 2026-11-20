namespace ManilaTMO.WinForms.Models;

public sealed record AuthenticatedSession(
    int UserAccountID, int PersonnelID, string PersonnelNumber, string Username, string DisplayName);

namespace ManilaTMO.WinForms.Data;

// Credential material stays in the repository/service boundary, never in a UI result.
// Deliberately not a record: generated ToString must not disclose PasswordHash.
public sealed class AuthenticationAccount
{
    public required int UserAccountID { get; init; }
    public required int PersonnelID { get; init; }
    public required string Username { get; init; }
    public required string PasswordHash { get; init; }
    public required bool AccountIsActive { get; init; }
    public required bool PersonnelIsActive { get; init; }
    public required string PersonnelNumber { get; init; }
    public required string FirstName { get; init; }
    public string? MiddleName { get; init; }
    public required string LastName { get; init; }
    public string? Suffix { get; init; }
}

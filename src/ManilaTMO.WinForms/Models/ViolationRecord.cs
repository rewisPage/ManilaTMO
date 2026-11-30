namespace ManilaTMO.WinForms.Models;

public enum ViolationStatusFilter { Active, Inactive, All }
public sealed record ViolationSearch(string Text = "", string Category = "", ViolationStatusFilter Status = ViolationStatusFilter.Active, int Page = 1)
{ public const int PageSize = 50; }
public sealed record ViolationEdit(string ViolationCode, string ViolationName, string ViolationDescription, string Category, decimal FineAmount);
public sealed record ViolationRecord(int ViolationID, ViolationEdit Details, bool IsActive, DateTime CreatedAt, DateTime? UpdatedAt, bool HasCharges)
{
    public string ViolationCode => Details.ViolationCode;
    public string ViolationName => Details.ViolationName;
    public string ViolationDescription => Details.ViolationDescription;
    public string Category => Details.Category;
    public decimal FineAmount => Details.FineAmount;
    public string Status => IsActive ? "Active" : "Inactive";
}
public sealed record ViolationPage(IReadOnlyList<ViolationRecord> Rows, int Total, int Page)
{ public int Pages => Math.Max(1, (int)Math.Ceiling(Total / (decimal)ViolationSearch.PageSize)); }
public sealed record ViolationResult<T>(T? Value, string Message, bool Success, IReadOnlyDictionary<string, string>? Errors = null, bool RequiresReload = false)
{
    public static ViolationResult<T> Ok(T value, string message = "") => new(value, message, true);
    public static ViolationResult<T> Fail(string message, IReadOnlyDictionary<string, string>? errors = null, bool reload = false) => new(default, message, false, errors, reload);
}

using ManilaTMO.WinForms.Data;
using ManilaTMO.WinForms.Infrastructure;
using ManilaTMO.WinForms.Models;
using Microsoft.Data.SqlClient;

namespace ManilaTMO.WinForms.Services;

public sealed class ViolationService : IDisposable
{
    private readonly IViolationRepository _violations;
    private readonly SessionContext _session;
    private readonly AuthenticatedSession? _identity;
    private readonly IExceptionLogger _logger;
    private readonly CancellationTokenSource _ended = new();
    private ViolationRecord? _original;
    private int _busy;
    private bool _disposed;
    public bool IsCurrent => !_disposed && _identity is not null && ReferenceEquals(_session.Current, _identity);

    public ViolationService(IViolationRepository violations, SessionContext session, IExceptionLogger logger)
    {
        (_violations, _session, _logger, _identity) = (violations, session, logger, session.Current);
        session.SessionEnded += Ended;
    }
    private void Ended(object? sender, EventArgs e) => _ended.Cancel();
    public static readonly IReadOnlyList<string> Categories = Array.AsReadOnly(new[] { "Licensing and Permits", "Traffic Signs and Signals", "Driving Behavior", "Vehicle Condition", "Parking and Road Use" });
    public const decimal MaximumFine = 9999999999.99m;
    public static bool TryParseFine(string text, out decimal fine)
    {
        fine=0; string value=text.Trim();
        if(!System.Text.RegularExpressions.Regex.IsMatch(value, @"^[0-9]+(?:\.[0-9]{1,2})?$")) return false;
        return decimal.TryParse(value,System.Globalization.NumberStyles.AllowDecimalPoint,System.Globalization.CultureInfo.InvariantCulture,out fine) && fine<=MaximumFine;
    }
    public Task<ViolationResult<ViolationPage>> SearchAsync(ViolationSearch search,CancellationToken token=default)
    {
        if (!Enum.IsDefined(search.Status) || search.Page<1 || search.Text.Length>150 || search.Category.Length>60 || search.Text.Any(char.IsControl) || search.Category.Any(char.IsControl))
            return Task.FromResult(ViolationResult<ViolationPage>.Fail("Enter valid search text (150 characters), category and page."));
        return ReadAsync(async t=>
        {
            var query=search with {Text=search.Text.Trim()};
            var page=await _violations.SearchAsync(query,t).ConfigureAwait(false);
            if(page.Page>page.Pages) page=await _violations.SearchAsync(query with {Page=page.Pages},t).ConfigureAwait(false);
            return page;
        },token);
    }
    public Task<ViolationResult<ViolationPage>> ActiveViolationsAsync(string text,int page=1,CancellationToken token=default)
        => SearchAsync(new(text,Page:page),token);
    public Task<ViolationResult<IReadOnlyList<string>>> CategoriesAsync(CancellationToken token=default)
        => ReadAsync(t=>_violations.CategoriesAsync(t),token);
    public Task<ViolationResult<ViolationRecord?>> FindCodeAsync(string code,CancellationToken token=default)
    {
        if(!ValidCode(code.Trim())) return Task.FromResult(ViolationResult<ViolationRecord?>.Fail("Enter a valid code."));
        return ReadAsync(t=>_violations.FindCodeAsync(code.Trim(),t),token);
    }
    public async Task<ViolationResult<ViolationRecord>> LoadAsync(int id,CancellationToken token=default)
    {
        _original=null;
        var result=await ReadAsync(t=>_violations.ReadAsync(id,t),token).ConfigureAwait(false);
        if(result.Success && result.Value is not null) { _original=result.Value; return ViolationResult<ViolationRecord>.Ok(result.Value); }
        return ViolationResult<ViolationRecord>.Fail(result.Success ? "The violation is no longer available." : result.Message);
    }
    public Task<ViolationResult<int>> CreateAsync(ViolationEdit edit,CancellationToken token=default)=>SaveAsync(edit,true,token);
    public Task<ViolationResult<int>> UpdateAsync(ViolationEdit edit,CancellationToken token=default)=>SaveAsync(edit,false,token);
    private async Task<ViolationResult<int>> SaveAsync(ViolationEdit edit,bool create,CancellationToken token)
    {
        var original=_original;
        if(!create && original is not {IsActive:true}) return ViolationResult<int>.Fail("Reload an active violation before saving.",reload:true);
        var valid=Validate(edit,create?null:original);
        if(!valid.Success) return ViolationResult<int>.Fail(valid.Message,valid.Errors);
        var clean=valid.Value!;
        var result=await RunAsync(async t=>
        {
            if(create)
            {
                int? id=await _violations.CreateAsync(_identity!,clean,t).ConfigureAwait(false);
                return id is int saved ? ViolationResult<int>.Ok(saved,"Violation added.") : ViolationResult<int>.Fail("The account is no longer eligible. Reload before saving.",reload:true);
            }
            return await _violations.UpdateAsync(_identity!,original!,clean,t).ConfigureAwait(false)
                ? ViolationResult<int>.Ok(original!.ViolationID,"Violation saved. Historical charges are unchanged.")
                : ViolationResult<int>.Fail("The record changed, became inactive, or its code is now referenced. Reload before saving.",reload:true);
        },token,writing:true).ConfigureAwait(false);
        if(result.Success || result.RequiresReload) _original=null;
        return result;
    }
    public Task<ViolationResult<bool>> DeactivateAsync(ViolationRecord original,CancellationToken token=default)
        => RunAsync(async t=>original.IsActive && await _violations.DeactivateAsync(_identity!,original,t).ConfigureAwait(false)
            ? ViolationResult<bool>.Ok(true,"Violation deactivated. Historical charges are unchanged.")
            : ViolationResult<bool>.Fail("The record changed or is already inactive. Reload the list.",reload:true),token,writing:true);
    private static bool ValidCode(string code)=>code.Length is >=1 and <=20 && code.All(c=>c is >= ' ' and <= '~') && code.Any(char.IsAsciiLetterOrDigit);
    internal static ViolationResult<ViolationEdit> Validate(ViolationEdit edit,ViolationRecord? original=null)
    {
        var errors=new Dictionary<string,string>();
        string code=edit.ViolationCode.Trim().ToUpperInvariant();
        if(edit.ViolationCode.Any(char.IsControl) || !ValidCode(code)) errors["ViolationCode"]="Use 1–20 printable ASCII characters including a letter or digit.";
        if(original is not null && edit.ViolationCode==original.ViolationCode) code=original.ViolationCode;
        if(original?.HasCharges==true && edit.ViolationCode!=original.ViolationCode) errors["ViolationCode"]="Ticket history protects this code, including its casing.";
        if(string.IsNullOrWhiteSpace(edit.ViolationName) || edit.ViolationName.Trim().Length>150 || edit.ViolationName.Any(char.IsControl)) errors["ViolationName"]="Name is required, up to 150 characters.";
        if(string.IsNullOrWhiteSpace(edit.ViolationDescription) || edit.ViolationDescription.Trim().Length>500 || edit.ViolationDescription.Any(c=>char.IsControl(c) && c!='\r' && c!='\n')) errors["ViolationDescription"]="Description is required, up to 500 characters; line breaks are allowed.";
        string category=edit.Category.Trim();
        if(string.IsNullOrWhiteSpace(category) || category.Length>60 || category.Any(char.IsControl) || (!Categories.Contains(category) && edit.Category!=original?.Category)) errors["Category"]="Choose a project category or retain the record's existing category.";
        if(original is not null && edit.Category==original.Category) category=original.Category;
        if(edit.FineAmount<0 || edit.FineAmount>MaximumFine || decimal.Round(edit.FineAmount,2)!=edit.FineAmount) errors["FineAmount"]="Enter PHP 0 to 9999999999.99 with at most two decimal places.";
        return errors.Count>0 ? ViolationResult<ViolationEdit>.Fail("Please correct the highlighted fields.",errors)
            : ViolationResult<ViolationEdit>.Ok(edit with {ViolationCode=code,ViolationName=edit.ViolationName.Trim(),ViolationDescription=edit.ViolationDescription.Trim(),Category=category});
    }
    private Task<ViolationResult<T>> ReadAsync<T>(Func<CancellationToken, Task<T>> operation, CancellationToken token)
        => RunAsync(async t => ViolationResult<T>.Ok(await operation(t).ConfigureAwait(false)), token);
    private async Task<ViolationResult<T>> RunAsync<T>(Func<CancellationToken, Task<ViolationResult<T>>> operation, CancellationToken token, bool writing = false)
    {
        if (!IsCurrent) return ViolationResult<T>.Fail("Your session ended. Sign in again.");
        if (Interlocked.CompareExchange(ref _busy, 1, 0) != 0) return ViolationResult<T>.Fail("Please wait for the current operation.");
        try
        {
            using var linked = CancellationTokenSource.CreateLinkedTokenSource(token, _ended.Token);
            linked.Token.ThrowIfCancellationRequested();
            var result = await operation(linked.Token).ConfigureAwait(false);
            linked.Token.ThrowIfCancellationRequested();
            return IsCurrent ? result : ViolationResult<T>.Fail("Your session ended. Sign in again.", reload: writing);
        }
        catch (OperationCanceledException)
        { return ViolationResult<T>.Fail(writing ? "Save interrupted. Reload to check the stored record before retrying." : "Operation cancelled.", reload: writing); }
        catch (SqlException e) when (e.Number is 2601 or 2627)
        { return ViolationResult<T>.Fail("That code already exists, possibly on an inactive violation.", new Dictionary<string, string> { ["ViolationCode"] = "Code already registered." }); }
        catch (SqlException e) when (e.Number is 547 or 51105)
        { Log(e); return ViolationResult<T>.Fail("The saved values conflict with database rules. Reload and review the violation.", reload: writing); }
        catch (Exception e)
        { Log(e); return ViolationResult<T>.Fail(writing ? "Save could not be confirmed. Reload to check the stored record before retrying." : "Violation information could not be loaded. Please retry.", reload: writing); }
        finally { Interlocked.Exchange(ref _busy, 0); }
    }
    private void Log(Exception e) { try { _logger.TryLog(e, "Violation operation"); } catch { } }
    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true; _session.SessionEnded -= Ended; _ended.Cancel(); _original = null;
    }
}

using ManilaTMO.WinForms.Data;
using ManilaTMO.WinForms.Infrastructure;
using ManilaTMO.WinForms.Models;
using Microsoft.Data.SqlClient;

namespace ManilaTMO.WinForms.Services;

public sealed class TrafficEnforcerService : IDisposable
{
    private readonly ITrafficEnforcerRepository _enforcers;
    private readonly SessionContext _session;
    private readonly AuthenticatedSession? _identity;
    private readonly IExceptionLogger _logger;
    private readonly CancellationTokenSource _ended = new();
    private TrafficEnforcerRecord? _original;
    private int _busy;
    private bool _disposed;
    public bool IsCurrent => !_disposed && _identity is not null && ReferenceEquals(_session.Current, _identity);

    public TrafficEnforcerService(ITrafficEnforcerRepository enforcers, SessionContext session, IExceptionLogger logger)
    {
        (_enforcers, _session, _logger, _identity) = (enforcers, session, logger, session.Current);
        session.SessionEnded += Ended;
    }
    private void Ended(object? sender, EventArgs e) => _ended.Cancel();
    public Task<TrafficEnforcerResult<IReadOnlyList<TrafficEnforcerRecord>>> SearchAsync(TrafficEnforcerSearch search, CancellationToken token = default)
    {
        if (!Enum.IsDefined(search.Status) || search.Badge.Length > 30 || search.Name.Length > 200 || search.Badge.Any(char.IsControl) || search.Name.Any(char.IsControl))
            return Task.FromResult(TrafficEnforcerResult<IReadOnlyList<TrafficEnforcerRecord>>.Fail("Enter a badge up to 30 characters, a name up to 200 characters and a valid status."));
        return ReadAsync(t => _enforcers.SearchAsync(search with { Badge = search.Badge.Trim(), Name = search.Name.Trim() }, t), token);
    }
    public Task<TrafficEnforcerResult<IReadOnlyList<TrafficEnforcerRecord>>> ActiveEnforcersAsync(string name, CancellationToken token = default)
        => SearchAsync(new(Name: name), token);
    public Task<TrafficEnforcerResult<TrafficEnforcerRecord?>> FindBadgeAsync(string badge, CancellationToken token = default)
    {
        if (!ValidBadge(badge.Trim())) return Task.FromResult(TrafficEnforcerResult<TrafficEnforcerRecord?>.Fail("Enter a valid badge."));
        return ReadAsync(t => _enforcers.FindBadgeAsync(badge.Trim(), t), token);
    }
    public async Task<TrafficEnforcerResult<TrafficEnforcerRecord>> LoadAsync(int id,CancellationToken token=default)
    {
        _original=null;
        var result=await ReadAsync(t=>_enforcers.ReadAsync(id,t),token).ConfigureAwait(false);
        if(result.Success && result.Value is not null) { _original=result.Value; return TrafficEnforcerResult<TrafficEnforcerRecord>.Ok(result.Value); }
        return TrafficEnforcerResult<TrafficEnforcerRecord>.Fail(result.Success ? "The enforcer is no longer available." : result.Message);
    }
    public Task<TrafficEnforcerResult<int>> CreateAsync(TrafficEnforcerEdit edit,CancellationToken token=default)=>SaveAsync(edit,true,token);
    public Task<TrafficEnforcerResult<int>> UpdateAsync(TrafficEnforcerEdit edit,CancellationToken token=default)=>SaveAsync(edit,false,token);
    private async Task<TrafficEnforcerResult<int>> SaveAsync(TrafficEnforcerEdit edit,bool create,CancellationToken token)
    {
        var original=_original;
        if(!create && original is not {IsActive:true}) return TrafficEnforcerResult<int>.Fail("Reload an active enforcer before saving.",reload:true);
        var valid=Validate(edit,create?null:original);
        if(!valid.Success) return TrafficEnforcerResult<int>.Fail(valid.Message,valid.Errors);
        var clean=valid.Value!;
        var result=await RunAsync(async t=>
        {
            if(create)
            {
                int? id=await _enforcers.CreateAsync(_identity!,clean,t).ConfigureAwait(false);
                return id is int saved ? TrafficEnforcerResult<int>.Ok(saved,"Traffic enforcer added.") : TrafficEnforcerResult<int>.Fail("The account is no longer eligible. Reload before saving.",reload:true);
            }
            return await _enforcers.UpdateAsync(_identity!,original!,clean,t).ConfigureAwait(false)
                ? TrafficEnforcerResult<int>.Ok(original!.TrafficEnforcerID,"Traffic enforcer saved. Historical ticket links are unchanged.")
                : TrafficEnforcerResult<int>.Fail("The record changed, or became inactive. Reload before saving.",reload:true);
        },token,writing:true).ConfigureAwait(false);
        if(result.Success || result.RequiresReload) _original=null;
        return result;
    }
    public Task<TrafficEnforcerResult<bool>> DeactivateAsync(TrafficEnforcerRecord original,CancellationToken token=default)
        => RunAsync(async t=>original.IsActive && await _enforcers.DeactivateAsync(_identity!,original,t).ConfigureAwait(false)
            ? TrafficEnforcerResult<bool>.Ok(true,"Traffic enforcer deactivated. Historical ticket links are unchanged.")
            : TrafficEnforcerResult<bool>.Fail("The record changed or is already inactive. Reload the list.",reload:true),token,writing:true);
    private static bool ValidBadge(string badge) => badge.Length is >= 1 and <= 30 && badge.All(c => c is >= ' ' and <= '~') && badge.Any(char.IsAsciiLetterOrDigit);
    internal static TrafficEnforcerResult<TrafficEnforcerEdit> Validate(TrafficEnforcerEdit edit, TrafficEnforcerRecord? original = null)
    {
        var errors = new Dictionary<string, string>();
        string badge = edit.BadgeNumber.Trim().ToUpperInvariant();
        if (edit.BadgeNumber.Any(char.IsControl) || !ValidBadge(badge)) errors["BadgeNumber"] = "Use 1–30 printable ASCII characters including a letter or digit.";
        if (original is not null && edit.BadgeNumber == original.BadgeNumber) badge = original.BadgeNumber;
        foreach (var (field, value, length, required) in new[] {
            ("FirstName", edit.FirstName, 60, true), ("MiddleName", edit.MiddleName, 60, false),
            ("LastName", edit.LastName, 60, true), ("Suffix", edit.Suffix, 15, false) })
            if ((required && string.IsNullOrWhiteSpace(value)) || (value?.Trim().Length ?? 0) > length || (value?.Any(char.IsControl) ?? false))
                errors[field] = $"{(required ? "Required; " : "Optional; ")}maximum {length} characters, without control characters.";
        foreach (var (field, value) in new[] { ("FirstName", edit.FirstName), ("MiddleName", edit.MiddleName), ("LastName", edit.LastName), ("Suffix", edit.Suffix) })
            if (!errors.ContainsKey(field) && !PersonNameValidation.IsValid(value)) errors[field] = PersonNameValidation.Message;
        static string? Optional(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        return errors.Count > 0 ? TrafficEnforcerResult<TrafficEnforcerEdit>.Fail("Please correct the highlighted fields.", errors)
            : TrafficEnforcerResult<TrafficEnforcerEdit>.Ok(new(badge, edit.FirstName.Trim(), Optional(edit.MiddleName), edit.LastName.Trim(), Optional(edit.Suffix)));
    }
    private Task<TrafficEnforcerResult<T>> ReadAsync<T>(Func<CancellationToken, Task<T>> operation, CancellationToken token)
        => RunAsync(async t => TrafficEnforcerResult<T>.Ok(await operation(t).ConfigureAwait(false)), token);
    private async Task<TrafficEnforcerResult<T>> RunAsync<T>(Func<CancellationToken, Task<TrafficEnforcerResult<T>>> operation, CancellationToken token, bool writing = false)
    {
        if (!IsCurrent) return TrafficEnforcerResult<T>.Fail("Your session ended. Sign in again.");
        if (Interlocked.CompareExchange(ref _busy, 1, 0) != 0) return TrafficEnforcerResult<T>.Fail("Please wait for the current operation.");
        try
        {
            using var linked = CancellationTokenSource.CreateLinkedTokenSource(token, _ended.Token);
            linked.Token.ThrowIfCancellationRequested();
            var result = await operation(linked.Token).ConfigureAwait(false);
            linked.Token.ThrowIfCancellationRequested();
            return IsCurrent ? result : TrafficEnforcerResult<T>.Fail("Your session ended. Sign in again.", reload: writing);
        }
        catch (OperationCanceledException)
        { return TrafficEnforcerResult<T>.Fail(writing ? "Save interrupted. Reload to check the stored record before retrying." : "Operation cancelled.", reload: writing); }
        catch (SqlException e) when (e.Number is 2601 or 2627)
        { return TrafficEnforcerResult<T>.Fail("That badge already exists, possibly on an inactive enforcer.", new Dictionary<string, string> { ["BadgeNumber"] = "Badge already registered." }); }
        catch (SqlException e) when (e.Number is 547)
        { Log(e); return TrafficEnforcerResult<T>.Fail("The saved values conflict with database rules. Reload and review the enforcer.", reload: writing); }
        catch (Exception e)
        { Log(e); return TrafficEnforcerResult<T>.Fail(writing ? "Save could not be confirmed. Reload to check the stored record before retrying." : "Traffic enforcer information could not be loaded. Please retry.", reload: writing); }
        finally { Interlocked.Exchange(ref _busy, 0); }
    }
    private void Log(Exception e) { try { _logger.TryLog(e, "Traffic enforcer operation"); } catch { } }
    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true; _session.SessionEnded -= Ended; _ended.Cancel(); _original = null;
    }
}

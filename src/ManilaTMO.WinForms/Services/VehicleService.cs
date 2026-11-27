using ManilaTMO.WinForms.Data;
using ManilaTMO.WinForms.Infrastructure;
using ManilaTMO.WinForms.Models;
using Microsoft.Data.SqlClient;

namespace ManilaTMO.WinForms.Services;

public sealed class VehicleService : IDisposable
{
    private readonly IVehicleRepository _vehicles;
    private readonly SessionContext _session;
    private readonly AuthenticatedSession? _identity;
    private readonly IExceptionLogger _logger;
    private readonly CancellationTokenSource _ended = new();
    private VehicleRecord? _original;
    private int _busy;
    private bool _disposed;
    public bool IsCurrent => !_disposed && _identity is not null && ReferenceEquals(_session.Current, _identity);

    public VehicleService(IVehicleRepository vehicles, SessionContext session, IExceptionLogger logger)
    {
        (_vehicles, _session, _logger, _identity) = (vehicles, session, logger, session.Current);
        session.SessionEnded += Ended;
    }
    private void Ended(object? sender, EventArgs e) => _ended.Cancel();
    public static string NormalizePlate(string value) => value.Trim().ToUpperInvariant();
    private static bool ValidPlate(string value) => value.Length is >= 1 and <= 20
        && value.All(c => c is >= ' ' and <= '~') && value.Any(char.IsAsciiLetterOrDigit);

    public Task<VehicleResult<IReadOnlyList<VehicleRecord>>> SearchAsync(VehicleSearch search, CancellationToken token = default)
    {
        string plate = NormalizePlate(search.PlateNumber), owner = search.OwnerLicenseNumber.Trim().ToUpperInvariant();
        if (!Enum.IsDefined(search.Status) || search.PlateNumber.Any(char.IsControl)
            || plate.Length > 0 && !ValidPlate(plate) || owner.Length > 25 || search.OwnerLicenseNumber.Any(char.IsControl))
            return Task.FromResult(VehicleResult<IReadOnlyList<VehicleRecord>>.Fail("Enter a valid plate (20 characters) or owner license (25 characters)."));
        return ReadAsync(t => _vehicles.SearchAsync(search with { PlateNumber = plate, OwnerLicenseNumber = owner }, t), token);
    }
    public async Task<VehicleResult<VehicleRecord>> LoadAsync(int id, CancellationToken token = default)
    {
        _original = null;
        var result = await ReadAsync(t => _vehicles.ReadAsync(id, t), token).ConfigureAwait(false);
        if (result.Success && result.Value is not null)
        { _original = result.Value; return VehicleResult<VehicleRecord>.Ok(result.Value); }
        return VehicleResult<VehicleRecord>.Fail(result.Success ? "The vehicle is no longer available." : result.Message);
    }
    public Task<VehicleResult<int>> CreateAsync(VehicleEdit edit, CancellationToken token = default) => SaveAsync(edit, true, token);
    public Task<VehicleResult<int>> UpdateAsync(VehicleEdit edit, CancellationToken token = default) => SaveAsync(edit, false, token);
    private async Task<VehicleResult<int>> SaveAsync(VehicleEdit edit, bool create, CancellationToken token)
    {
        var original = _original;
        if (!create && original is not { IsActive: true })
            return VehicleResult<int>.Fail("Reload an active vehicle before saving.", reload: true);
        if (!create && edit.OwnerLicenseNumber != original!.OwnerLicenseNumber)
            return VehicleResult<int>.Fail("The registered owner cannot be changed.", new Dictionary<string, string> { ["OwnerLicenseNumber"] = "Registered owner is immutable." });
        var validation = Validate(edit, create);
        if (!validation.Success) return VehicleResult<int>.Fail(validation.Message, validation.Errors);
        var clean = validation.Value!;
        // Descriptive edits must preserve an existing protected plate verbatim,
        // including legacy casing saved outside this module.
        if (!create && original!.HasTickets && edit.PlateNumber == original.PlateNumber)
            clean = clean with { PlateNumber = original.PlateNumber };
        if (!create && original!.HasTickets && clean.PlateNumber != original.PlateNumber)
            return VehicleResult<int>.Fail("This plate is referenced by a ticket and cannot be changed.", new Dictionary<string, string> { ["PlateNumber"] = "Ticket history protects this plate." });
        var result = await RunAsync(async t =>
        {
            if (create)
            {
                int? id = await _vehicles.CreateAsync(_identity!, clean, t).ConfigureAwait(false);
                return id is int saved ? VehicleResult<int>.Ok(saved, "Vehicle registered.")
                    : VehicleResult<int>.Fail("The owner or account is no longer active. Reload and select an active owner before saving.", reload: true);
            }
            return await _vehicles.UpdateAsync(_identity!, original!, clean, t).ConfigureAwait(false)
                ? VehicleResult<int>.Ok(original!.VehicleID, "Vehicle saved.")
                : VehicleResult<int>.Fail("The vehicle changed, became inactive, or its plate is now referenced by a ticket. Reload before saving.", reload: true);
        }, token, writing: true).ConfigureAwait(false);
        if (result.Success || result.RequiresReload) _original = null;
        return result;
    }
    public Task<VehicleResult<bool>> DeactivateAsync(VehicleRecord original, CancellationToken token = default)
        => RunAsync(async t => original.IsActive && await _vehicles.DeactivateAsync(_identity!, original, t).ConfigureAwait(false)
            ? VehicleResult<bool>.Ok(true, "Vehicle deactivated. Ticket history is retained.")
            : VehicleResult<bool>.Fail("The vehicle changed or is already inactive. Reload the list.", reload: true), token, writing: true);
    private Task<VehicleResult<T>> ReadAsync<T>(Func<CancellationToken, Task<T>> operation, CancellationToken token)
        => RunAsync(async t => VehicleResult<T>.Ok(await operation(t).ConfigureAwait(false)), token);
    private async Task<VehicleResult<T>> RunAsync<T>(Func<CancellationToken, Task<VehicleResult<T>>> operation, CancellationToken token, bool writing = false)
    {
        if (!IsCurrent) return VehicleResult<T>.Fail("Your session ended. Sign in again.");
        if (Interlocked.CompareExchange(ref _busy, 1, 0) != 0) return VehicleResult<T>.Fail("Please wait for the current operation.");
        try
        {
            using var linked = CancellationTokenSource.CreateLinkedTokenSource(token, _ended.Token);
            linked.Token.ThrowIfCancellationRequested();
            var result = await operation(linked.Token).ConfigureAwait(false);
            linked.Token.ThrowIfCancellationRequested();
            return IsCurrent ? result : VehicleResult<T>.Fail("Your session ended. Sign in again.", reload: writing);
        }
        catch (OperationCanceledException)
        { return VehicleResult<T>.Fail(writing ? "Save interrupted. Reload to check the stored record before retrying." : "Operation cancelled.", reload: writing); }
        catch (SqlException e) when (e.Number is 2601 or 2627)
        { return VehicleResult<T>.Fail("That plate already exists, possibly on an inactive vehicle.", new Dictionary<string, string> { ["PlateNumber"] = "Plate already registered." }); }
        catch (SqlException e) when (e.Number == 547)
        { Log(e); return VehicleResult<T>.Fail("The saved values conflict with database rules. Reload and review the vehicle.", reload: writing); }
        catch (Exception e)
        { Log(e); return VehicleResult<T>.Fail(writing ? "Save could not be confirmed. Reload to check the stored record before retrying." : "Vehicle information could not be loaded. Please retry.", reload: writing); }
        finally { Interlocked.Exchange(ref _busy, 0); }
    }
    private void Log(Exception e) { try { _logger.TryLog(e, "Vehicle operation"); } catch { } }
    internal static VehicleResult<VehicleEdit> Validate(VehicleEdit edit, bool normalizeOwner = true)
    {
        var errors = new Dictionary<string, string>();
        string plate = NormalizePlate(edit.PlateNumber);
        if (edit.PlateNumber.Any(char.IsControl) || !ValidPlate(plate))
            errors["PlateNumber"] = "Use 1–20 printable ASCII characters including a letter or digit.";
        foreach (var (key, value, max) in new[] { ("VehicleType", edit.VehicleType, 50), ("VehicleColor", edit.VehicleColor, 50),
            ("VehicleMake", edit.VehicleMake, 80), ("OwnerLicenseNumber", edit.OwnerLicenseNumber, 25) })
            if (string.IsNullOrWhiteSpace(value) || value.Trim().Length > max || value.Any(char.IsControl))
                errors[key] = $"Required. Maximum {max} characters; no control characters.";
        if (errors.Count > 0) return VehicleResult<VehicleEdit>.Fail("Please correct the highlighted fields. " + errors.First().Value, errors);
        return VehicleResult<VehicleEdit>.Ok(edit with { PlateNumber = plate, VehicleType = edit.VehicleType.Trim(),
            VehicleColor = edit.VehicleColor.Trim(), VehicleMake = edit.VehicleMake.Trim(),
            OwnerLicenseNumber = normalizeOwner ? edit.OwnerLicenseNumber.Trim().ToUpperInvariant() : edit.OwnerLicenseNumber });
    }
    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true; _session.SessionEnded -= Ended; _ended.Cancel(); _original = null;
    }
}

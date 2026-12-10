using System.Text.RegularExpressions;
using System.Net.Mail;
using ManilaTMO.WinForms.Data;
using ManilaTMO.WinForms.Infrastructure;
using ManilaTMO.WinForms.Models;
using Microsoft.Data.SqlClient;

namespace ManilaTMO.WinForms.Services;

public sealed class DriverService : IDisposable
{
    private readonly IDriverRepository _drivers;
    private readonly IGeographyRepository _geography;
    private readonly SessionContext _session;
    private readonly AuthenticatedSession? _identity;
    private readonly IExceptionLogger _logger;
    private readonly Func<DateOnly> _today;
    private readonly CancellationTokenSource _ended = new();
    private DriverRecord? _original;
    private int _busy;
    private bool _disposed;
    public bool IsCurrent => !_disposed && _identity is not null && ReferenceEquals(_session.Current, _identity);
    public DateOnly Today => _today();
    public DateOnly? LastSearchDate { get; private set; }
    public DriverService(IDriverRepository drivers, IGeographyRepository geography, SessionContext session,
        IExceptionLogger logger, Func<DateOnly>? today = null)
    {
        (_drivers, _geography, _session, _logger, _identity) = (drivers, geography, session, logger, session.Current);
        _today = today ?? (() => DateOnly.FromDateTime(DateTime.UtcNow.AddHours(8)));
        session.SessionEnded += Ended;
    }
    private void Ended(object? sender, EventArgs e) => _ended.Cancel();
    public static int CalculateAge(DateOnly birth, DateOnly asOf)
        => asOf.Year - birth.Year - (birth.Month * 100 + birth.Day > asOf.Month * 100 + asOf.Day ? 1 : 0);

    public Task<DriverResult<IReadOnlyList<DriverRecord>>> SearchAsync(DriverSearch search, CancellationToken token = default)
    {
        if (!IsCurrent) return Task.FromResult(DriverResult<IReadOnlyList<DriverRecord>>.Fail("Your session ended. Sign in again."));
        if (!Enum.IsDefined(search.Status) || search.Age is < 0 or > 9998 || search.LicenseNumber.Length > 25
            || search.LastName.Length > 60 || (search.LicenseNumber + search.LastName).Any(char.IsControl))
            return Task.FromResult(DriverResult<IReadOnlyList<DriverRecord>>.Fail("Enter a valid license (25 characters), last name (60), or nonnegative age."));
        var clean = search with { LicenseNumber = search.LicenseNumber.Trim().ToUpperInvariant(), LastName = search.LastName.Trim() };
        var asOf = Today;
        return SearchCoreAsync(clean, asOf, token);
    }
    private async Task<DriverResult<IReadOnlyList<DriverRecord>>> SearchCoreAsync(DriverSearch search, DateOnly asOf, CancellationToken token)
    {
        var result = await ReadAsync(t => _drivers.SearchAsync(search, asOf, t), token).ConfigureAwait(false);
        if (result.Success) LastSearchDate = asOf;
        return result;
    }
    public Task<DriverResult<IReadOnlyList<DriverRecord>>> ActiveDriversAsync(string license, CancellationToken token = default)
        => SearchAsync(new(license, Status: DriverStatusFilter.Active), token);
    public async Task<DriverResult<DriverRecord>> LoadAsync(int id, CancellationToken token = default)
    {
        _original = null;
        var result = await ReadAsync(t => _drivers.ReadAsync(id, Today, t), token).ConfigureAwait(false);
        if (result.Success && result.Value is not null)
        { _original = result.Value; return DriverResult<DriverRecord>.Ok(result.Value); }
        return DriverResult<DriverRecord>.Fail(result.Success ? "The driver is no longer available." : result.Message);
    }
    public Task<DriverResult<IReadOnlyList<LicenseTypeOption>>> LicenseTypesAsync(CancellationToken token = default)
        => ReadAsync(t => _drivers.LicenseTypesAsync(t), token);
    public Task<DriverResult<IReadOnlyList<GeographicOption>>> RegionsAsync(CancellationToken token = default)
        => ReadAsync(t => _geography.RegionsAsync(t), token);
    public Task<DriverResult<IReadOnlyList<GeographicOption>>> ProvincesAsync(string region, CancellationToken token = default)
        => ReadAsync(t => _geography.ProvincesAsync(region, t), token);
    public Task<DriverResult<IReadOnlyList<GeographicOption>>> CitiesAsync(string region, string? province, CancellationToken token = default)
        => ReadAsync(t => _geography.CitiesAsync(region, province, t), token);
    public Task<DriverResult<IReadOnlyList<GeographicOption>>> BarangaysAsync(string region, string city, CancellationToken token = default)
        => ReadAsync(t => _geography.BarangaysAsync(region, city, t), token);

    public Task<DriverResult<int>> CreateAsync(DriverEdit edit, CancellationToken token = default) => SaveAsync(edit, true, token);
    public Task<DriverResult<int>> UpdateAsync(DriverEdit edit, CancellationToken token = default) => SaveAsync(edit, false, token);
    private async Task<DriverResult<int>> SaveAsync(DriverEdit edit, bool create, CancellationToken token)
    {
        DriverRecord? original = _original;
        if (!create && (original is null || !original.IsActive))
            return DriverResult<int>.Fail("Reload an active driver before saving.", reload: true);
        if (!create && edit.LicenseNumber != original!.LicenseNumber)
            return DriverResult<int>.Fail("The saved license number cannot be changed.", new Dictionary<string, string> { ["LicenseNumber"] = "License number is immutable." });
        var validation = Validate(edit, Today, normalizeLicense: create);
        if (!validation.Success) return DriverResult<int>.Fail(validation.Message, validation.Errors);
        var clean = validation.Value!;
        var result = await RunAsync(async t =>
        {
            var types = await _drivers.LicenseTypesAsync(t).ConfigureAwait(false);
            if (!types.Any(x => x.ID == clean.LicenseTypeID && x.IsActive))
                return DriverResult<int>.Fail("Select an active license/permit type.", new Dictionary<string, string> { ["LicenseTypeID"] = "Select an active type." });
            if (!await _geography.MatchesAsync(clean.Contact.GeographicLocationID, clean.RegionCode, clean.ProvinceCode, clean.CityCode, t).ConfigureAwait(false))
                return DriverResult<int>.Fail("Select a valid residential address hierarchy.", new Dictionary<string, string> { ["GeographicLocationID"] = "The selected barangay does not match the address hierarchy." });
            t.ThrowIfCancellationRequested();
            if (!IsCurrent) return DriverResult<int>.Fail("Your session ended. Sign in again.");
            if (create)
            {
                int? id = await _drivers.CreateAsync(_identity!, clean, t).ConfigureAwait(false);
                return id is int saved ? DriverResult<int>.Ok(saved, "Driver registered.")
                    : DriverResult<int>.Fail("The account or reference selection is no longer eligible. Reload before saving.", reload: true);
            }
            return await _drivers.UpdateAsync(_identity!, original!, clean, t).ConfigureAwait(false)
                ? DriverResult<int>.Ok(original!.DriverID, "Driver saved.")
                : DriverResult<int>.Fail("The record changed or is no longer eligible. Reload before saving.", reload: true);
        }, token, writing: true).ConfigureAwait(false);
        if (result.Success || result.RequiresReload) _original = null;
        return result;
    }
    public Task<DriverResult<bool>> DeactivateAsync(DriverRecord original, CancellationToken token = default)
        => RunAsync(async t => original.IsActive && await _drivers.DeactivateAsync(_identity!, original, t).ConfigureAwait(false)
            ? DriverResult<bool>.Ok(true, "Driver deactivated. Historical records are retained.")
            : DriverResult<bool>.Fail("The record changed or is already inactive. Reload the driver list.", reload: true), token, writing: true);

    private Task<DriverResult<T>> ReadAsync<T>(Func<CancellationToken, Task<T>> operation, CancellationToken token)
        => RunAsync(async t => DriverResult<T>.Ok(await operation(t).ConfigureAwait(false)), token);
    private async Task<DriverResult<T>> RunAsync<T>(Func<CancellationToken, Task<DriverResult<T>>> operation, CancellationToken token, bool writing = false)
    {
        if (!IsCurrent) return DriverResult<T>.Fail("Your session ended. Sign in again.");
        if (Interlocked.CompareExchange(ref _busy, 1, 0) != 0) return DriverResult<T>.Fail("Please wait for the current operation.");
        try
        {
            using var linked = CancellationTokenSource.CreateLinkedTokenSource(token, _ended.Token);
            linked.Token.ThrowIfCancellationRequested();
            var result = await operation(linked.Token).ConfigureAwait(false);
            linked.Token.ThrowIfCancellationRequested();
            return IsCurrent ? result : DriverResult<T>.Fail("Your session ended. Sign in again.", reload: writing);
        }
        catch (OperationCanceledException)
        { return DriverResult<T>.Fail(writing ? "Save interrupted. Reload to check the stored record before retrying." : "Operation cancelled.", reload: writing); }
        catch (SqlException e) when (e.Number is 2601 or 2627)
        { return DriverResult<T>.Fail("That license/permit number already exists, possibly on an inactive record.", new Dictionary<string, string> { ["LicenseNumber"] = "Identifier already registered." }); }
        catch (SqlException e) when (e.Number is 547 or 51104)
        { Log(e); return DriverResult<T>.Fail("The saved values conflict with database rules. Reload and review the record.", reload: writing); }
        catch (Exception e)
        { Log(e); return DriverResult<T>.Fail(writing ? "Save could not be confirmed. Reload to check the stored record before retrying." : "Driver information could not be loaded. Please retry.", reload: writing); }
        finally { Interlocked.Exchange(ref _busy, 0); }
    }
    private void Log(Exception exception) { try { _logger.TryLog(exception, "Driver operation"); } catch { } }

    internal static DriverResult<DriverEdit> Validate(DriverEdit e, DateOnly today, bool normalizeLicense = true)
    {
        static string? Clean(string? s) => string.IsNullOrWhiteSpace(s) ? null : s.Trim();
        var errors = new Dictionary<string, string>();
        void Text(string key, string? value, int max, bool required)
        {
            if (value?.Any(char.IsControl) == true || (value?.Trim().Length ?? 0) > max || required && string.IsNullOrWhiteSpace(value))
                errors[key] = $"{(required ? "Required. " : "")}Maximum {max} characters; no control characters.";
        }
        Text("LicenseNumber", e.LicenseNumber, 25, true); Text("FirstName", e.FirstName, 60, true);
        Text("LastName", e.LastName, 60, true); Text("MiddleName", e.MiddleName, 60, false); Text("Suffix", e.Suffix, 15, false);
        foreach (var (field, value) in new[] { ("FirstName", e.FirstName), ("MiddleName", e.MiddleName), ("LastName", e.LastName), ("Suffix", e.Suffix) })
            if (!errors.ContainsKey(field) && !PersonNameValidation.IsValid(value)) errors[field] = PersonNameValidation.Message;
        Text("Gender", e.Gender, 30, true); Text("CivilStatus", e.CivilStatus, 30, true);
        if (e.LicenseTypeID is < 1 or > 4) errors["LicenseTypeID"] = "Select a predefined license/permit type.";
        string license = normalizeLicense ? e.LicenseNumber.Trim().ToUpperInvariant() : e.LicenseNumber;
        if (e.LicenseTypeID is 1 or 2)
        {
            if (!Regex.IsMatch(license, "\\A[A-Z][0-9]{2}-[0-9]{2}-[0-9]{6}\\z", RegexOptions.CultureInvariant))
                errors["LicenseNumber"] = "Use the approved regular license format A00-00-000000.";
        }
        else if (e.LicenseTypeID is 3 or 4 && (!Regex.IsMatch(license, "\\A[A-Z0-9 -]{1,25}\\z", RegexOptions.CultureInvariant)
            || !license.Any(char.IsAsciiLetterOrDigit)))
            errors["LicenseNumber"] = "Use 1–25 letters, digits, spaces or hyphens, including at least one letter or digit (provisional rule).";
        if (e.DateOfBirth is null || e.DateOfBirth > today) errors["DateOfBirth"] = "Select a birth date that is not in the future.";
        var contact = PersonnelService.Validate(e.Contact);
        // Retain P2-C normalization while identifying the specific driver editor controls.
        Text("HouseNumber", e.Contact.HouseNumber, 30, false);
        Text("StreetSubdivision", e.Contact.StreetSubdivision, 150, true);
        if (e.Contact.GeographicLocationID <= 0) errors["GeographicLocationID"] = "Select a barangay.";
        string zip = e.Contact.ZipCode.Trim();
        if (zip.Length != 4 || zip.Any(c => c is < '0' or > '9') || e.Contact.ZipCode.Any(char.IsControl))
            errors["ZipCode"] = "ZIP code must contain exactly four digits.";
        foreach (var (key, raw) in new[] { ("MobileNumber", e.Contact.MobileNumber), ("LandlineNumber", e.Contact.LandlineNumber) })
        {
            string? phone = Clean(raw);
            if (raw?.Any(char.IsControl) == true || phone is not null && (phone.Length > 25
                || !phone.Any(c => c is >= '0' and <= '9') || phone.Any(c => !(c is >= '0' and <= '9') && !" +-().".Contains(c))))
                errors[key] = "Use up to 25 characters: digits, spaces, +, -, parentheses or period; or leave blank.";
        }
        string? email = Clean(e.Contact.Email);
        if (e.Contact.Email?.Any(char.IsControl) == true || email is not null && (email.Length > 254
            || !MailAddress.TryCreate(email, out var address) || address.Address != email || address.DisplayName.Length != 0))
            errors["Email"] = "Enter an email address without a display name, or leave blank.";
        if (!contact.Success && errors.Count == 0) errors["Contact"] = contact.Message;
        if (!Code(e.RegionCode) || !Code(e.CityCode) || e.ProvinceCode is not null && !Code(e.ProvinceCode))
            errors["GeographicLocationID"] = "Select region, province where applicable, city/municipality and barangay.";
        if (errors.Count > 0) return DriverResult<DriverEdit>.Fail("Please correct the highlighted fields. " + errors.First().Value, errors);
        return DriverResult<DriverEdit>.Ok(e with { LicenseNumber = license, FirstName = e.FirstName.Trim(), LastName = e.LastName.Trim(),
            MiddleName = Clean(e.MiddleName), Suffix = Clean(e.Suffix), Gender = e.Gender.Trim(), CivilStatus = e.CivilStatus.Trim(), Contact = contact.Value! });
    }
    private static bool Code(string code) => code.Length == 10 && code.All(c => c is >= '0' and <= '9');
    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true; _session.SessionEnded -= Ended; _ended.Cancel(); _original = null;
    }
}

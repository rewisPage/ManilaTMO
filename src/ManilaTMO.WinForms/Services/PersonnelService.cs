using System.Net.Mail;
using ManilaTMO.WinForms.Data;
using ManilaTMO.WinForms.Infrastructure;
using ManilaTMO.WinForms.Models;

namespace ManilaTMO.WinForms.Services;

// One instance per protected window: an old editor can never adopt a new login.
public sealed class PersonnelService : IDisposable
{
    private readonly IPersonnelRepository _people;
    private readonly IGeographyRepository _geography;
    private readonly SessionContext _session;
    private readonly AuthenticatedSession? _identity;
    private readonly IExceptionLogger _logger;
    private readonly CancellationTokenSource _ended = new();
    private ProfileEdit? _original;
    private int _busy;
    private bool _disposed;
    public string Username => _identity?.Username ?? "";
    public bool IsCurrent => !_disposed && _identity is not null && ReferenceEquals(_session.Current, _identity);

    public PersonnelService(IPersonnelRepository people, IGeographyRepository geography, SessionContext session, IExceptionLogger logger)
    {
        (_people, _geography, _session, _logger, _identity) = (people, geography, session, logger, session.Current);
        session.SessionEnded += Ended;
    }
    private void Ended(object? sender, EventArgs e) => _ended.Cancel();

    public Task<PersonnelResult<IReadOnlyList<PersonnelRecord>>> SearchAsync(PersonnelSearch field, string text, CancellationToken token = default)
    {
        text = text.Trim();
        if (!Enum.IsDefined(field) || text.Length > (field == PersonnelSearch.PersonnelNumber ? 20 : 60) || text.Any(char.IsControl))
            return Task.FromResult(PersonnelResult<IReadOnlyList<PersonnelRecord>>.Fail("Enter a valid search (personnel number: 20 characters; last name: 60)."));
        return RunAsync(t => _people.SearchAsync(field, text, t), token);
    }

    public async Task<PersonnelResult<PersonnelRecord>> LoadOwnAsync(CancellationToken token = default)
    {
        var result = await RunAsync(async t => await _people.ReadOwnAsync(_identity!, t).ConfigureAwait(false), token).ConfigureAwait(false);
        _original = result.Success ? result.Value?.Contact : null;
        return result.Success && result.Value is not null
            ? PersonnelResult<PersonnelRecord>.Ok(result.Value)
            : PersonnelResult<PersonnelRecord>.Fail(result.Success ? "Your active profile is unavailable. Sign in again." : result.Message);
    }

    public async Task<PersonnelResult<bool>> SaveOwnAsync(ProfileEdit edit, CancellationToken token = default)
    {
        var validation = Validate(edit);
        if (!validation.Success) return PersonnelResult<bool>.Fail(validation.Message);
        ProfileEdit? original = _original;
        if (original is null) return PersonnelResult<bool>.Fail("Reload your profile before saving.");
        var result = await RunAsync(t => _people.SaveOwnAsync(_identity!, original, validation.Value!, t), token, saving: true).ConfigureAwait(false);
        if (result.Success && result.Value)
        {
            _original = validation.Value;
            return PersonnelResult<bool>.Ok(true, "Your profile was saved.");
        }
        _original = null; // A conflict or uncertain completion must be reloaded.
        return PersonnelResult<bool>.Fail(result.Success
            ? "The profile changed or is no longer eligible, or the address is unavailable. Reload before saving."
            : result.Message);
    }

    public Task<PersonnelResult<IReadOnlyList<GeographicOption>>> RegionsAsync(CancellationToken token = default)
        => RunAsync(t => _geography.RegionsAsync(t), token);
    public Task<PersonnelResult<IReadOnlyList<GeographicOption>>> CitiesAsync(string region, CancellationToken token = default)
        => RunAsync(t => _geography.CitiesAsync(region, t), token);
    public Task<PersonnelResult<IReadOnlyList<GeographicOption>>> BarangaysAsync(string region, string city, CancellationToken token = default)
        => RunAsync(t => _geography.BarangaysAsync(region, city, t), token);

    private async Task<PersonnelResult<T>> RunAsync<T>(Func<CancellationToken, Task<T>> operation, CancellationToken token, bool saving = false)
    {
        if (!IsCurrent) return PersonnelResult<T>.Fail("Your session ended. Sign in again.");
        if (Interlocked.CompareExchange(ref _busy, 1, 0) != 0)
            return PersonnelResult<T>.Fail("Please wait for the current operation.");
        try
        {
            using var linked = CancellationTokenSource.CreateLinkedTokenSource(token, _ended.Token);
            linked.Token.ThrowIfCancellationRequested();
            if (!IsCurrent) return PersonnelResult<T>.Fail("Your session ended. Sign in again.");
            var value = await operation(linked.Token).ConfigureAwait(false);
            linked.Token.ThrowIfCancellationRequested();
            return IsCurrent ? PersonnelResult<T>.Ok(value) : PersonnelResult<T>.Fail("Your session ended. Sign in again.");
        }
        catch (OperationCanceledException)
        {
            return PersonnelResult<T>.Fail(saving ? "Save interrupted. Reload to check the stored profile before retrying." : "Operation cancelled.");
        }
        catch (Exception exception)
        {
            try { _logger.TryLog(exception, "Personnel operation"); }
            catch { /* Diagnostic failures must not escape into the UI. */ }
            return PersonnelResult<T>.Fail(saving ? "Save could not be confirmed. Reload to check the stored profile before retrying."
                : "Personnel information could not be loaded. Please retry.");
        }
        finally { Interlocked.Exchange(ref _busy, 0); }
    }

    internal static PersonnelResult<ProfileEdit> Validate(ProfileEdit edit)
    {
        static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        var clean = new ProfileEdit(Clean(edit.HouseNumber), edit.StreetSubdivision.Trim(), edit.GeographicLocationID,
            edit.ZipCode.Trim(), Clean(edit.MobileNumber), Clean(edit.LandlineNumber), Clean(edit.Email));
        string?[] fields = [edit.HouseNumber, edit.StreetSubdivision, edit.ZipCode, edit.MobileNumber, edit.LandlineNumber, edit.Email];
        if (fields.Any(v => v?.Any(char.IsControl) == true)) return PersonnelResult<ProfileEdit>.Fail("Contact and address fields cannot contain control characters.");
        if (clean.HouseNumber?.Length > 30 || clean.StreetSubdivision.Length is < 1 or > 150)
            return PersonnelResult<ProfileEdit>.Fail("Street/subdivision is required (maximum 150 characters); house number allows 30.");
        if (clean.GeographicLocationID <= 0) return PersonnelResult<ProfileEdit>.Fail("Select a region, city/municipality and barangay.");
        if (clean.ZipCode.Length != 4 || clean.ZipCode.Any(c => c < '0' || c > '9'))
            return PersonnelResult<ProfileEdit>.Fail("ZIP code must contain exactly four digits.");
        foreach (var phone in new[] { clean.MobileNumber, clean.LandlineNumber })
            if (phone is not null && (phone.Length > 25 || !phone.Any(c => c is >= '0' and <= '9')
                || phone.Any(c => !(c is >= '0' and <= '9') && !" +-().".Contains(c))))
                return PersonnelResult<ProfileEdit>.Fail("Phone numbers allow up to 25 characters: digits, spaces, +, -, parentheses and period.");
        if (clean.Email is not null && (clean.Email.Length > 254 || !MailAddress.TryCreate(clean.Email, out var address)
            || address.Address != clean.Email || address.DisplayName.Length != 0))
            return PersonnelResult<ProfileEdit>.Fail("Enter a valid email address without a display name, or leave it blank.");
        return PersonnelResult<ProfileEdit>.Ok(clean);
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        _session.SessionEnded -= Ended;
        _ended.Cancel();
        // Keep the cancelled source usable by operations already unwinding.
        _original = null;
    }
}

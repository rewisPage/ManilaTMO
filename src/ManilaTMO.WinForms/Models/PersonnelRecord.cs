namespace ManilaTMO.WinForms.Models;

public enum PersonnelSearch { PersonnelNumber, LastName }

public sealed record ProfileEdit(string? HouseNumber, string StreetSubdivision,
    int GeographicLocationID, string ZipCode, string? MobileNumber, string? LandlineNumber, string? Email);

public sealed record PersonnelRecord(int PersonnelID, string PersonnelNumber, string FirstName,
    string? MiddleName, string LastName, string? Suffix, bool IsActive, ProfileEdit Contact,
    string RegionCode, string CityCode, string RegionName, string? ProvinceName,
    string CityName, string BarangayName)
{
    public string DisplayName => string.Join(" ", new[] { FirstName, MiddleName, LastName, Suffix }
        .Where(s => !string.IsNullOrWhiteSpace(s)));
    public string Address => string.Join(", ", new[] { Contact.HouseNumber, Contact.StreetSubdivision,
        BarangayName, CityName, ProvinceName, RegionName, Contact.ZipCode }.Where(s => !string.IsNullOrWhiteSpace(s)));
}

public sealed record GeographicOption(string Code, string Name)
{
    public override string ToString() => Name;
}

public sealed record PersonnelResult<T>(T? Value, string Message, bool Success)
{
    public static PersonnelResult<T> Ok(T value, string message = "") => new(value, message, true);
    public static PersonnelResult<T> Fail(string message) => new(default, message, false);
}

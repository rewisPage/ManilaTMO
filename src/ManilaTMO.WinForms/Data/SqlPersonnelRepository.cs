using System.Data;
using ManilaTMO.WinForms.Configuration;
using ManilaTMO.WinForms.Models;
using Microsoft.Data.SqlClient;

namespace ManilaTMO.WinForms.Data;

public sealed class SqlPersonnelRepository : IPersonnelRepository, IGeographyRepository
{
    private readonly ConnectionSettingsProvider? _settings;
    private readonly SqlConnection? _testConnection;
    private readonly SqlTransaction? _testTransaction;
    public SqlPersonnelRepository(ConnectionSettingsProvider settings) => _settings = settings;
    internal SqlPersonnelRepository(SqlConnection connection, SqlTransaction transaction)
        => (_testConnection, _testTransaction) = (connection, transaction);

    private async Task<T> ExecuteAsync<T>(string sql, Action<SqlParameterCollection> parameters,
        Func<SqlCommand, Task<T>> execute, CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        await using var owned = _testConnection is null
            ? new SqlConnection(new SqlConnectionStringBuilder(_settings!.ReadConnectionString()) { Pooling = false }.ConnectionString) : null;
        var connection = _testConnection ?? owned!;
        if (owned is not null) await owned.OpenAsync(token).ConfigureAwait(false);
        await using var command = new SqlCommand(sql, connection, _testTransaction) { CommandTimeout = 5 };
        parameters(command.Parameters);
        return await execute(command).ConfigureAwait(false);
    }

    private const string Select = """
        SELECT p.PersonnelID,p.PersonnelNumber,p.FirstName,p.MiddleName,p.LastName,p.Suffix,p.IsActive,
            p.HouseNumber,p.StreetSubdivision,p.GeographicLocationID,p.ZipCode,p.MobileNumber,p.LandlineNumber,p.Email,
            g.RegionCode,g.CityMunicipalityCode,g.RegionName,g.ProvinceName,g.CityMunicipalityName,g.BarangayName
        FROM dbo.AgencyPersonnel p JOIN dbo.GeographicLocations g ON g.GeographicLocationID=p.GeographicLocationID
        """;
    private const string Eligible = """
        p.PersonnelID=@personnel AND p.IsActive=1 AND EXISTS
        (SELECT 1 FROM dbo.UserAccounts u WHERE u.PersonnelID=p.PersonnelID AND u.UserAccountID=@account AND u.IsActive=1)
        """;

    private static void Identity(SqlParameterCollection p, AuthenticatedSession identity)
    {
        p.Add("@personnel", SqlDbType.Int).Value = identity.PersonnelID;
        p.Add("@account", SqlDbType.Int).Value = identity.UserAccountID;
    }

    public Task<IReadOnlyList<PersonnelRecord>> SearchAsync(PersonnelSearch field, string text, CancellationToken token)
    {
        string predicate = field switch
        {
            PersonnelSearch.PersonnelNumber => "p.PersonnelNumber=@text",
            PersonnelSearch.LastName => "p.LastName LIKE @text ESCAPE '~'",
            _ => throw new ArgumentOutOfRangeException(nameof(field))
        };
        string value = field == PersonnelSearch.LastName
            ? "%" + text.Replace("~", "~~").Replace("%", "~%").Replace("_", "~_").Replace("[", "~[") + "%" : text;
        return ExecuteAsync(Select + (text.Length == 0 ? "" : " WHERE " + predicate)
            + " ORDER BY p.LastName,p.FirstName,p.PersonnelNumber;",
            p => p.Add("@text", SqlDbType.NVarChar, 122).Value = value, c => ReadAsync(c, token), token);
    }

    public async Task<PersonnelRecord?> ReadOwnAsync(AuthenticatedSession identity, CancellationToken token)
        => (await ExecuteAsync(Select + " WHERE " + Eligible, p => Identity(p, identity),
            c => ReadAsync(c, token), token).ConfigureAwait(false)).SingleOrDefault();

    private static async Task<IReadOnlyList<PersonnelRecord>> ReadAsync(SqlCommand command, CancellationToken token)
    {
        var rows = new List<PersonnelRecord>();
        await using var r = await command.ExecuteReaderAsync(token).ConfigureAwait(false);
        while (await r.ReadAsync(token).ConfigureAwait(false))
        {
            string? Optional(int i) => r.IsDBNull(i) ? null : r.GetString(i);
            rows.Add(new(r.GetInt32(0), r.GetString(1), r.GetString(2), Optional(3), r.GetString(4), Optional(5), r.GetBoolean(6),
                new(Optional(7), r.GetString(8), r.GetInt32(9), r.GetString(10), Optional(11), Optional(12), Optional(13)),
                r.GetString(14), r.GetString(15), r.GetString(16), Optional(17), r.GetString(18), r.GetString(19)));
        }
        return rows;
    }

    public Task<bool> SaveOwnAsync(AuthenticatedSession identity, ProfileEdit original, ProfileEdit edit, CancellationToken token)
        => ExecuteAsync("""
            UPDATE p SET HouseNumber=@house,StreetSubdivision=@street,GeographicLocationID=@geo,
                ZipCode=@zip,MobileNumber=@mobile,LandlineNumber=@landline,Email=@email,
                UpdatedAt=DATEADD(HOUR,8,SYSUTCDATETIME())
            FROM dbo.AgencyPersonnel p WHERE
            """ + "\n" + Eligible + "\n" + """
             AND EXISTS (SELECT 1 FROM dbo.GeographicLocations WHERE GeographicLocationID=@geo)
             AND NOT EXISTS (
                SELECT CONVERT(varbinary(max),p.HouseNumber),CONVERT(varbinary(max),p.StreetSubdivision),p.GeographicLocationID,
                    CONVERT(varbinary(max),p.ZipCode),CONVERT(varbinary(max),p.MobileNumber),
                    CONVERT(varbinary(max),p.LandlineNumber),CONVERT(varbinary(max),p.Email)
                EXCEPT SELECT CONVERT(varbinary(max),@oldhouse),CONVERT(varbinary(max),@oldstreet),@oldgeo,
                    CONVERT(varbinary(max),@oldzip),CONVERT(varbinary(max),@oldmobile),
                    CONVERT(varbinary(max),@oldlandline),CONVERT(varbinary(max),@oldemail));
            """, p => { Identity(p, identity); AddEdit(p, "", edit); AddEdit(p, "old", original); },
            async c => await c.ExecuteNonQueryAsync(token).ConfigureAwait(false) == 1, token);

    private static void AddEdit(SqlParameterCollection p, string prefix, ProfileEdit edit)
    {
        void Add(string name, SqlDbType type, int length, string? value)
            => p.Add("@" + prefix + name, type, length).Value = (object?)value ?? DBNull.Value;
        Add("house", SqlDbType.NVarChar, 30, edit.HouseNumber);
        Add("street", SqlDbType.NVarChar, 150, edit.StreetSubdivision);
        p.Add("@" + prefix + "geo", SqlDbType.Int).Value = edit.GeographicLocationID;
        Add("zip", SqlDbType.Char, 4, edit.ZipCode);
        Add("mobile", SqlDbType.VarChar, 25, edit.MobileNumber);
        Add("landline", SqlDbType.VarChar, 25, edit.LandlineNumber);
        Add("email", SqlDbType.NVarChar, 254, edit.Email);
    }

    public Task<IReadOnlyList<GeographicOption>> RegionsAsync(CancellationToken token)
        => OptionsAsync("SELECT DISTINCT RegionCode,RegionName FROM dbo.GeographicLocations ORDER BY RegionName", _ => { }, token);
    public Task<IReadOnlyList<GeographicOption>> ProvincesAsync(string region, CancellationToken token)
        => OptionsAsync("""
            SELECT DISTINCT COALESCE(ProvinceCode,''),COALESCE(ProvinceName,N'No province') AS Name
            FROM dbo.GeographicLocations WHERE RegionCode=@region ORDER BY Name
            """, p => p.Add("@region", SqlDbType.Char, 10).Value = region, token);
    public Task<IReadOnlyList<GeographicOption>> CitiesAsync(string region, string? province, CancellationToken token)
        => OptionsAsync("""
            SELECT DISTINCT CityMunicipalityCode,CityMunicipalityName FROM dbo.GeographicLocations
            WHERE RegionCode=@region AND (ProvinceCode=@province OR (ProvinceCode IS NULL AND @province IS NULL))
            ORDER BY CityMunicipalityName
            """, p => { p.Add("@region", SqlDbType.Char, 10).Value = region;
                p.Add("@province", SqlDbType.Char, 10).Value = (object?)province ?? DBNull.Value; }, token);
    public Task<bool> MatchesAsync(int location, string region, string? province, string city, CancellationToken token)
        => ExecuteAsync("""
            SELECT COUNT(*) FROM dbo.GeographicLocations WHERE GeographicLocationID=@id AND RegionCode=@region
            AND CityMunicipalityCode=@city AND (ProvinceCode=@province OR (ProvinceCode IS NULL AND @province IS NULL))
            """, p => { p.Add("@id", SqlDbType.Int).Value = location; p.Add("@region", SqlDbType.Char, 10).Value = region;
                p.Add("@city", SqlDbType.Char, 10).Value = city;
                p.Add("@province", SqlDbType.Char, 10).Value = (object?)province ?? DBNull.Value; },
            async c => (int)(await c.ExecuteScalarAsync(token).ConfigureAwait(false))! == 1, token);
    public Task<IReadOnlyList<GeographicOption>> CitiesAsync(string region, CancellationToken token)
        => OptionsAsync("""
            SELECT DISTINCT CityMunicipalityCode,CityMunicipalityName + COALESCE(N' — ' + ProvinceName,N'') AS Name
            FROM dbo.GeographicLocations WHERE RegionCode=@region ORDER BY Name
            """, p => p.Add("@region", SqlDbType.Char, 10).Value = region, token);
    public Task<IReadOnlyList<GeographicOption>> BarangaysAsync(string region, string city, CancellationToken token)
        => OptionsAsync("""
            SELECT CONVERT(varchar(20),GeographicLocationID),BarangayName FROM dbo.GeographicLocations
            WHERE RegionCode=@region AND CityMunicipalityCode=@city ORDER BY BarangayName
            """, p => { p.Add("@region", SqlDbType.Char, 10).Value = region; p.Add("@city", SqlDbType.Char, 10).Value = city; }, token);
    private Task<IReadOnlyList<GeographicOption>> OptionsAsync(string sql, Action<SqlParameterCollection> p, CancellationToken token)
        => ExecuteAsync<IReadOnlyList<GeographicOption>>(sql, p, async c =>
        {
            var options = new List<GeographicOption>();
            await using var r = await c.ExecuteReaderAsync(token).ConfigureAwait(false);
            while (await r.ReadAsync(token).ConfigureAwait(false)) options.Add(new(r.GetString(0), r.GetString(1)));
            return options;
        }, token);
}

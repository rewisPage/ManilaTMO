using System.Data;
using ManilaTMO.WinForms.Configuration;
using ManilaTMO.WinForms.Models;
using Microsoft.Data.SqlClient;

namespace ManilaTMO.WinForms.Data;

public sealed class SqlDriverRepository : IDriverRepository
{
    private readonly ConnectionSettingsProvider? _settings;
    private readonly SqlConnection? _connection;
    private readonly SqlTransaction? _transaction;
    public SqlDriverRepository(ConnectionSettingsProvider settings) => _settings = settings;
    internal SqlDriverRepository(SqlConnection connection, SqlTransaction transaction)
        => (_connection, _transaction) = (connection, transaction);

    private async Task<T> ExecuteAsync<T>(string sql, Action<SqlParameterCollection> parameters,
        Func<SqlCommand, Task<T>> execute, CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        await using var owned = _connection is null ? new SqlConnection(new SqlConnectionStringBuilder(
            _settings!.ReadConnectionString()) { Pooling = false }.ConnectionString) : null;
        var connection = _connection ?? owned!;
        if (owned is not null) await owned.OpenAsync(token).ConfigureAwait(false);
        await using var command = new SqlCommand(sql, connection, _transaction) { CommandTimeout = 5 };
        parameters(command.Parameters);
        return await execute(command).ConfigureAwait(false);
    }

    // Month/day comparison deliberately makes Feb 29 birthdays advance Mar 1 in non-leap years.
    private const string Age = "DATEDIFF(year,d.DateOfBirth,@asOf)-CASE WHEN MONTH(d.DateOfBirth)*100+DAY(d.DateOfBirth)>MONTH(@asOf)*100+DAY(@asOf) THEN 1 ELSE 0 END";
    private const string Select = """
        SELECT d.DriverID,d.LicenseNumber,d.LicenseTypeID,d.FirstName,d.MiddleName,d.LastName,d.Suffix,
            d.DateOfBirth,d.Gender,d.CivilStatus,d.HouseNumber,d.StreetSubdivision,d.GeographicLocationID,
            d.ZipCode,d.MobileNumber,d.LandlineNumber,d.Email,d.IsActive,d.CreatedAt,d.UpdatedAt,
            l.TypeName,g.RegionCode,g.ProvinceCode,g.CityMunicipalityCode,g.RegionName,g.ProvinceName,
            g.CityMunicipalityName,g.BarangayName,
        """;
    private static readonly string ReadSelect = Select + Age + " AS CurrentAge FROM dbo.Drivers d "
        + "JOIN dbo.LicenseTypes l ON l.LicenseTypeID=d.LicenseTypeID "
        + "JOIN dbo.GeographicLocations g ON g.GeographicLocationID=d.GeographicLocationID ";

    public Task<IReadOnlyList<DriverRecord>> SearchAsync(DriverSearch search, DateOnly asOf, CancellationToken token)
    {
        string text = "%" + search.LastName.Replace("~", "~~").Replace("%", "~%").Replace("_", "~_").Replace("[", "~[") + "%";
        return ExecuteAsync(ReadSelect + " WHERE (@status=2 OR d.IsActive=@active)"
            + " AND (@license='' OR d.LicenseNumber=@license) AND (@surname='' OR d.LastName LIKE @pattern ESCAPE '~')"
            + " AND (@age IS NULL OR (" + Age + ")=@age) ORDER BY d.LastName,d.FirstName,d.DriverID;", p =>
            {
                AsOf(p, asOf); p.Add("@status", SqlDbType.Int).Value = (int)search.Status;
                p.Add("@active", SqlDbType.Bit).Value = search.Status == DriverStatusFilter.Active;
                p.Add("@license", SqlDbType.VarChar, 25).Value = search.LicenseNumber;
                p.Add("@surname", SqlDbType.NVarChar, 60).Value = search.LastName;
                p.Add("@pattern", SqlDbType.NVarChar, 122).Value = text;
                p.Add("@age", SqlDbType.Int).Value = (object?)search.Age ?? DBNull.Value;
            }, c => ReadRowsAsync(c, token), token);
    }
    public async Task<DriverRecord?> ReadAsync(int id, DateOnly asOf, CancellationToken token)
        => (await ExecuteAsync(ReadSelect + " WHERE d.DriverID=@id;", p =>
            { AsOf(p, asOf); p.Add("@id", SqlDbType.Int).Value = id; }, c => ReadRowsAsync(c, token), token)
            .ConfigureAwait(false)).SingleOrDefault();
    private static void AsOf(SqlParameterCollection p, DateOnly date)
        => p.Add("@asOf", SqlDbType.Date).Value = date.ToDateTime(TimeOnly.MinValue);

    private static async Task<IReadOnlyList<DriverRecord>> ReadRowsAsync(SqlCommand command, CancellationToken token)
    {
        var rows = new List<DriverRecord>();
        await using var r = await command.ExecuteReaderAsync(token).ConfigureAwait(false);
        while (await r.ReadAsync(token).ConfigureAwait(false))
        {
            string? Optional(int i) => r.IsDBNull(i) ? null : r.GetString(i);
            var edit = new DriverEdit
            {
                LicenseNumber = r.GetString(1), LicenseTypeID = r.GetByte(2), FirstName = r.GetString(3),
                MiddleName = Optional(4), LastName = r.GetString(5), Suffix = Optional(6),
                DateOfBirth = DateOnly.FromDateTime(r.GetDateTime(7)), Gender = r.GetString(8), CivilStatus = r.GetString(9),
                Contact = new(Optional(10), r.GetString(11), r.GetInt32(12), r.GetString(13), Optional(14), Optional(15), Optional(16)),
                RegionCode = r.GetString(21), ProvinceCode = Optional(22), CityCode = r.GetString(23)
            };
            rows.Add(new(r.GetInt32(0), edit, r.GetBoolean(17), r.GetDateTime(18), r.IsDBNull(19) ? null : r.GetDateTime(19),
                r.GetString(20), r.GetString(24), Optional(25), r.GetString(26), r.GetString(27), r.GetInt32(28)));
        }
        return rows;
    }
    public Task<IReadOnlyList<LicenseTypeOption>> LicenseTypesAsync(CancellationToken token)
        => ExecuteAsync<IReadOnlyList<LicenseTypeOption>>("SELECT LicenseTypeID,TypeName,IsActive FROM dbo.LicenseTypes ORDER BY LicenseTypeID;", _ => { }, async c =>
        {
            var rows = new List<LicenseTypeOption>();
            await using var r = await c.ExecuteReaderAsync(token).ConfigureAwait(false);
            while (await r.ReadAsync(token).ConfigureAwait(false)) rows.Add(new(r.GetByte(0), r.GetString(1), r.GetBoolean(2)));
            return rows;
        }, token);

    private const string Actor = """
        EXISTS (SELECT 1 FROM dbo.UserAccounts u JOIN dbo.AgencyPersonnel p ON p.PersonnelID=u.PersonnelID
        WHERE u.UserAccountID=@account AND p.PersonnelID=@personnel AND u.IsActive=1 AND p.IsActive=1)
        """;
    private const string ReferenceChecks = """
        EXISTS (SELECT 1 FROM dbo.LicenseTypes WHERE LicenseTypeID=@LicenseTypeID AND IsActive=1)
        AND EXISTS (SELECT 1 FROM dbo.GeographicLocations WHERE GeographicLocationID=@GeographicLocationID
            AND RegionCode=@region AND CityMunicipalityCode=@city
            AND (ProvinceCode=@province OR (ProvinceCode IS NULL AND @province IS NULL)))
        """;
    // Fixed schema identifiers only; user input is always a typed parameter.
    private static readonly string[] Columns = ["LicenseNumber", "LicenseTypeID", "FirstName", "MiddleName", "LastName", "Suffix",
        "DateOfBirth", "Gender", "CivilStatus", "HouseNumber", "StreetSubdivision", "GeographicLocationID", "ZipCode", "MobileNumber", "LandlineNumber", "Email"];
    private static readonly string Snapshot = "d.DriverID=@id AND d.IsActive=1 AND NOT EXISTS (SELECT "
        + string.Join(",", Columns.Select(c => "CONVERT(varbinary(max),d." + c + ")"))
        + ",d.CreatedAt,d.UpdatedAt EXCEPT SELECT "
        + string.Join(",", Columns.Select(c => "CONVERT(varbinary(max),@old" + c + ")")) + ",@created,@updated)";

    public Task<int?> CreateAsync(AuthenticatedSession actor, DriverEdit edit, CancellationToken token)
        => ExecuteAsync<int?>("DECLARE @saved TABLE(ID int); INSERT dbo.Drivers (" + string.Join(",", Columns)
            + ") OUTPUT inserted.DriverID INTO @saved SELECT " + string.Join(",", Columns.Select(c => "@" + c))
            + " WHERE " + Actor + " AND " + ReferenceChecks + "; SELECT ID FROM @saved;", p =>
            { Identity(p, actor); AddEdit(p, "", edit); Geography(p, edit); }, async c =>
            { var value = await c.ExecuteScalarAsync(token).ConfigureAwait(false); return value is int id ? id : null; }, token);

    public Task<bool> UpdateAsync(AuthenticatedSession actor, DriverRecord original, DriverEdit edit, CancellationToken token)
        => ExecuteAsync("DECLARE @saved TABLE(ID int); UPDATE d SET "
            + string.Join(",", Columns.Skip(1).Select(c => c + "=@" + c))
            + ",UpdatedAt=DATEADD(hour,8,SYSUTCDATETIME()) OUTPUT inserted.DriverID INTO @saved FROM dbo.Drivers d WHERE "
            + Snapshot + " AND " + Actor + " AND " + ReferenceChecks + "; SELECT COUNT(*) FROM @saved;", p =>
            { Identity(p, actor); Original(p, original); AddEdit(p, "", edit); Geography(p, edit); },
            async c => (int)(await c.ExecuteScalarAsync(token).ConfigureAwait(false))! == 1, token);

    public Task<bool> DeactivateAsync(AuthenticatedSession actor, DriverRecord original, CancellationToken token)
        => ExecuteAsync("DECLARE @saved TABLE(ID int); UPDATE d SET IsActive=0,UpdatedAt=DATEADD(hour,8,SYSUTCDATETIME()) "
            + "OUTPUT inserted.DriverID INTO @saved FROM dbo.Drivers d WHERE " + Snapshot + " AND " + Actor
            + "; SELECT COUNT(*) FROM @saved;", p => { Identity(p, actor); Original(p, original); },
            async c => (int)(await c.ExecuteScalarAsync(token).ConfigureAwait(false))! == 1, token);

    private static void Identity(SqlParameterCollection p, AuthenticatedSession actor)
    { p.Add("@account", SqlDbType.Int).Value = actor.UserAccountID; p.Add("@personnel", SqlDbType.Int).Value = actor.PersonnelID; }
    private static void Geography(SqlParameterCollection p, DriverEdit edit)
    {
        p.Add("@region", SqlDbType.Char, 10).Value = edit.RegionCode;
        p.Add("@city", SqlDbType.Char, 10).Value = edit.CityCode;
        p.Add("@province", SqlDbType.Char, 10).Value = (object?)edit.ProvinceCode ?? DBNull.Value;
    }
    private static void Original(SqlParameterCollection p, DriverRecord original)
    {
        p.Add("@id", SqlDbType.Int).Value = original.DriverID; AddEdit(p, "old", original.Details);
        p.Add("@created", SqlDbType.DateTime2).Value = original.CreatedAt;
        p.Add("@updated", SqlDbType.DateTime2).Value = (object?)original.UpdatedAt ?? DBNull.Value;
    }
    private static void AddEdit(SqlParameterCollection p, string prefix, DriverEdit e)
    {
        void Add(string name, SqlDbType type, int size, object? value)
            => p.Add("@" + prefix + name, type, size).Value = value ?? DBNull.Value;
        Add("LicenseNumber", SqlDbType.VarChar, 25, e.LicenseNumber); Add("LicenseTypeID", SqlDbType.TinyInt, 0, e.LicenseTypeID);
        Add("FirstName", SqlDbType.NVarChar, 60, e.FirstName); Add("MiddleName", SqlDbType.NVarChar, 60, e.MiddleName);
        Add("LastName", SqlDbType.NVarChar, 60, e.LastName); Add("Suffix", SqlDbType.NVarChar, 15, e.Suffix);
        Add("DateOfBirth", SqlDbType.Date, 0, e.DateOfBirth?.ToDateTime(TimeOnly.MinValue));
        Add("Gender", SqlDbType.NVarChar, 30, e.Gender); Add("CivilStatus", SqlDbType.NVarChar, 30, e.CivilStatus);
        Add("HouseNumber", SqlDbType.NVarChar, 30, e.Contact.HouseNumber); Add("StreetSubdivision", SqlDbType.NVarChar, 150, e.Contact.StreetSubdivision);
        Add("GeographicLocationID", SqlDbType.Int, 0, e.Contact.GeographicLocationID); Add("ZipCode", SqlDbType.Char, 4, e.Contact.ZipCode);
        Add("MobileNumber", SqlDbType.VarChar, 25, e.Contact.MobileNumber); Add("LandlineNumber", SqlDbType.VarChar, 25, e.Contact.LandlineNumber);
        Add("Email", SqlDbType.NVarChar, 254, e.Contact.Email);
    }
}

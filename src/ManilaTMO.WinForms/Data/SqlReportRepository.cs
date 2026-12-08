using System.Data;
using System.Globalization;
using ManilaTMO.WinForms.Configuration;
using ManilaTMO.WinForms.Models;
using Microsoft.Data.SqlClient;

namespace ManilaTMO.WinForms.Data;

public sealed class SqlReportRepository : IReportRepository
{
    private readonly ConnectionSettingsProvider? _settings;
    private readonly SqlConnection? _connection;
    private readonly SqlTransaction? _transaction;
    public SqlReportRepository(ConnectionSettingsProvider settings) => _settings = settings;
    internal SqlReportRepository(SqlConnection connection, SqlTransaction transaction)
        => (_connection, _transaction) = (connection, transaction);

    private async Task<ReportResult<T>> ReadAsync<T>(AuthenticatedSession actor,
        Func<SqlConnection, SqlTransaction, Task<ReportResult<T>>> read, CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        await using var owned = _connection is null ? new SqlConnection(new SqlConnectionStringBuilder(
            _settings!.ReadConnectionString()) { Pooling = false, ConnectRetryCount = 0 }.ConnectionString) : null;
        var c = _connection ?? owned!;
        if (owned is not null) await c.OpenAsync(token).ConfigureAwait(false);
        await using var ownedTransaction = _transaction is null
            ? (SqlTransaction)await c.BeginTransactionAsync(IsolationLevel.Serializable, token).ConfigureAwait(false) : null;
        var tx = _transaction ?? ownedTransaction!;
        await using var guard = new SqlCommand("""
            SELECT COUNT(*) FROM dbo.UserAccounts u WITH(HOLDLOCK)
            JOIN dbo.AgencyPersonnel p WITH(HOLDLOCK) ON p.PersonnelID=u.PersonnelID
            WHERE u.UserAccountID=@account AND u.PersonnelID=@personnel AND u.IsActive=1 AND p.IsActive=1;
            """, c, tx) { CommandTimeout = 5 };
        guard.Parameters.Add("@account", SqlDbType.Int).Value = actor.UserAccountID;
        guard.Parameters.Add("@personnel", SqlDbType.Int).Value = actor.PersonnelID;
        if ((int)(await guard.ExecuteScalarAsync(token).ConfigureAwait(false))! != 1)
            return new(ReportLoadStatus.SessionEnded, Message: "Your account is no longer active. Sign in again.");
        // SELECT-only owned transaction is disposed after complete materialization; never commit a test transaction.
        return await read(c, tx).ConfigureAwait(false);
    }

    private const string Age = "DATEDIFF(year,d.DateOfBirth,@asOf)-CASE WHEN MONTH(d.DateOfBirth)*100+DAY(d.DateOfBirth)>MONTH(@asOf)*100+DAY(@asOf) THEN 1 ELSE 0 END";
    private const string DriverName = "CONCAT_WS(' ',d.FirstName,NULLIF(d.MiddleName,''),d.LastName,NULLIF(d.Suffix,''))";
    private const string PersonnelName = "CONCAT_WS(' ',p.FirstName,NULLIF(p.MiddleName,''),p.LastName,NULLIF(p.Suffix,''))";
    private static string Search(params string[] fields) => "(@search='' OR " + string.Join(" OR ", fields.Select(f => f + " LIKE @searchPattern ESCAPE '~'")) + ")";
    private static string Status(string alias) => $"(@status=2 OR {alias}.IsActive=@active)";
    // All SQL fragments and ORDER BY expressions below are fixed source literals, never supplied by callers.
    internal static SqlCommand BuildCommand(ReportRequest request, DateOnly referenceDate)
    {
        var id = request.ReportId;
        string sql = id switch
        {
            ReportId.R01 => $"SELECT d.DriverID,d.LicenseNumber,{DriverName},l.TypeName,d.DateOfBirth,{Age} Age,d.IsActive FROM dbo.Drivers d JOIN dbo.LicenseTypes l ON l.LicenseTypeID=d.LicenseTypeID WHERE {Status("d")} AND (@age IS NULL OR ({Age})=@age) AND {Search("d.LicenseNumber", DriverName)} ORDER BY Age,d.LastName,d.FirstName,d.DriverID;",
            ReportId.R02 => $"""
                SELECT g.CityMunicipalityCode,g.CityMunicipalityName,g.ProvinceName,g.RegionName
                FROM dbo.Drivers d JOIN dbo.GeographicLocations g ON g.GeographicLocationID=d.GeographicLocationID
                WHERE {Status("d")} AND {Search("g.CityMunicipalityName")}
                GROUP BY g.CityMunicipalityCode,g.CityMunicipalityName,g.RegionCode,g.RegionName,g.ProvinceCode,g.ProvinceName
                ORDER BY g.CityMunicipalityName,g.RegionName,g.ProvinceName,g.CityMunicipalityCode;
                """,
            ReportId.R03 => $"SELECT d.DriverID,d.Gender,d.LicenseNumber,{DriverName},d.IsActive FROM dbo.Drivers d WHERE {Status("d")} AND (@gender='' OR d.Gender=@gender) AND {Search("d.LicenseNumber", DriverName)} ORDER BY d.Gender,d.LastName,d.FirstName,d.DriverID;",
            ReportId.R04 or ReportId.R05 => $"""
                SELECT v.VehicleID,v.VehicleColor,v.PlateNumber,v.VehicleType,v.VehicleMake,v.OwnerLicenseNumber,{DriverName},v.IsActive
                FROM dbo.Vehicles v JOIN dbo.Drivers d ON d.LicenseNumber=v.OwnerLicenseNumber
                WHERE {Status("v")} AND (@color='' OR v.VehicleColor=@color) AND (@make='' OR v.VehicleMake=@make)
                AND {Search("v.PlateNumber", "v.OwnerLicenseNumber", DriverName)}
                ORDER BY {(id == ReportId.R04 ? "v.VehicleColor" : "v.VehicleMake")},v.PlateNumber,v.VehicleID;
                """,
            ReportId.R06 => $"""
                SELECT p.PersonnelID,p.PersonnelNumber,p.LastName,p.FirstName,p.MiddleName,p.Suffix,p.IsActive
                FROM dbo.AgencyPersonnel p WHERE {Status("p")} AND (@surname='' OR p.LastName LIKE @surnamePattern ESCAPE '~')
                AND {Search("p.PersonnelNumber", PersonnelName)}
                ORDER BY p.LastName,p.FirstName,p.PersonnelNumber,p.PersonnelID;
                """,
            ReportId.R07 or ReportId.R08 => $"""
                SELECT v.ViolationID,v.ViolationCode,v.ViolationName,v.ViolationDescription,v.Category,v.FineAmount,v.IsActive
                FROM dbo.Violations v WHERE {Status("v")}
                AND (@text='' OR v.ViolationCode LIKE @textPattern ESCAPE '~' OR v.ViolationName LIKE @textPattern ESCAPE '~')
                AND (@category='' OR v.Category=@category)
                AND {Search("v.ViolationCode", "v.ViolationName")}
                AND (@min IS NULL OR v.FineAmount>=@min) AND (@max IS NULL OR v.FineAmount<=@max)
                ORDER BY {(id == ReportId.R08 ? "v.FineAmount," : "")}v.ViolationName,v.ViolationCode,v.ViolationID;
                """,
            ReportId.R09 or ReportId.R10 => $"""
                SELECT tv.TicketViolationID,t.TicketID,t.ViolationDateTime,t.TicketNumber,tv.ViolationID,
                    tv.ViolationNameAtRecording,tv.FineAmountAtRecording,g.BarangayName,t.StreetLandmark,
                    d.LicenseNumber,{DriverName},v.PlateNumber,p.PersonnelNumber,
                    CONCAT_WS(' ',p.FirstName,NULLIF(p.MiddleName,''),p.LastName,NULLIF(p.Suffix,''))
                FROM dbo.TicketViolations tv JOIN dbo.Tickets t ON t.TicketID=tv.TicketID
                JOIN dbo.Drivers d ON d.DriverID=t.DriverID JOIN dbo.Vehicles v ON v.VehicleID=t.VehicleID
                JOIN dbo.AgencyPersonnel p ON p.PersonnelID=t.EncodedByPersonnelID
                JOIN dbo.GeographicLocations g ON g.GeographicLocationID=t.GeographicLocationID
                WHERE t.IsDeleted=0 AND (@from IS NULL OR t.ViolationDateTime>=@from)
                AND (@driver IS NULL OR t.DriverID=@driver)
                AND (@until IS NULL OR t.ViolationDateTime<@until)
                AND (@barangay IS NULL OR t.GeographicLocationID=@barangay)
                AND (@street='' OR t.StreetLandmark LIKE @streetPattern ESCAPE '~')
                ORDER BY {(id == ReportId.R10 ? "g.BarangayName,g.BarangayCode,t.StreetLandmark," : "")}t.ViolationDateTime,t.TicketID,tv.TicketViolationID;
                """,
            _ => throw new ArgumentOutOfRangeException(nameof(request))
        };
        var command = new SqlCommand(sql) { CommandTimeout = 5 };
        var p = command.Parameters;
        var status = request.Status ?? ReportDefinition.Get(id).DefaultStatus ?? ReportStatusFilter.All;
        p.Add("@status", SqlDbType.Int).Value = (int)status;
        p.Add("@active", SqlDbType.Bit).Value = status == ReportStatusFilter.Active;
        p.Add("@asOf", SqlDbType.Date).Value = referenceDate.ToDateTime(TimeOnly.MinValue);
        p.Add("@age", SqlDbType.Int).Value = (object?)request.Age ?? DBNull.Value;
        void Text(string name, int length, string value) => p.Add(name, SqlDbType.NVarChar, length).Value = value;
        Text("@gender", 30, request.Gender); Text("@color", 50, request.Color); Text("@make", 80, request.Make);
        Text("@surname", 60, request.LastName); Text("@surnamePattern", 122, SqlViolationRepository.LikePattern(request.LastName));
        Text("@text", 150, request.Text); Text("@textPattern", 302, SqlViolationRepository.LikePattern(request.Text));
        Text("@search", 150, request.Search); Text("@searchPattern", 302, SqlViolationRepository.LikePattern(request.Search));
        p.Add("@driver", SqlDbType.Int).Value = (object?)request.DriverId ?? DBNull.Value;
        Text("@category", 60, request.Category); Text("@street", 200, request.Street); Text("@streetPattern", 402, SqlViolationRepository.LikePattern(request.Street));
        foreach (var (name, value) in new[] { ("@min", request.MinimumFine), ("@max", request.MaximumFine) })
        { var parameter = p.Add(name, SqlDbType.Decimal); parameter.Precision = 12; parameter.Scale = 2; parameter.Value = (object?)value ?? DBNull.Value; }
        p.Add("@from", SqlDbType.DateTime2).Value = (object?)request.FromDate?.ToDateTime(TimeOnly.MinValue) ?? DBNull.Value;
        // SQL datetime2 has no values after the last calendar day; no upper predicate is needed in that case.
        DateTime? until = request.ToDate is { } end && end < DateOnly.MaxValue ? end.AddDays(1).ToDateTime(TimeOnly.MinValue) : null;
        p.Add("@until", SqlDbType.DateTime2).Value = (object?)until ?? DBNull.Value;
        p.Add("@barangay", SqlDbType.Int).Value = (object?)request.BarangayId ?? DBNull.Value;
        return command;
    }

    public Task<ReportResult<IReadOnlyList<ReportRow>>> LoadAsync(AuthenticatedSession actor, ReportRequest request, DateOnly referenceDate, CancellationToken token)
        => ReadAsync<IReadOnlyList<ReportRow>>(actor, async (c, tx) =>
        {
            if (request.BarangayId is { } barangay)
            {
                await using var location = new SqlCommand("SELECT COUNT(*) FROM dbo.GeographicLocations WHERE GeographicLocationID=@id AND CityMunicipalityCode='1380600000';", c, tx) { CommandTimeout = 5 };
                location.Parameters.Add("@id", SqlDbType.Int).Value = barangay;
                if ((int)(await location.ExecuteScalarAsync(token).ConfigureAwait(false))! != 1)
                    return new(ReportLoadStatus.ValidationFailure, Message: "Select an existing City of Manila barangay.");
            }
            await using var command = BuildCommand(request, referenceDate);
            command.Connection = c; command.Transaction = tx;
            await using var reader = await command.ExecuteReaderAsync(token).ConfigureAwait(false);
            var rows = new List<ReportRow>();
            while (await reader.ReadAsync(token).ConfigureAwait(false)) rows.Add(Map(request.ReportId, reader));
            return new(ReportLoadStatus.Success, rows.AsReadOnly());
        }, token);

    private static ReportRow Map(ReportId id, SqlDataReader r) => id switch
    {
        ReportId.R01 => new DriverAgeReportRow(r.GetInt32(0), r.GetString(1), r.GetString(2), r.GetString(3), DateOnly.FromDateTime(r.GetDateTime(4)), r.GetInt32(5), r.GetBoolean(6)),
        ReportId.R02 => new MunicipalityReportRow(r.GetString(0), r.GetString(1), r.IsDBNull(2) ? null : r.GetString(2), r.GetString(3)),
        ReportId.R03 => new DriverGenderReportRow(r.GetInt32(0), r.GetString(1), r.GetString(2), r.GetString(3), r.GetBoolean(4)),
        ReportId.R04 or ReportId.R05 => new VehicleReportRow(r.GetInt32(0), r.GetString(1), r.GetString(2), r.GetString(3), r.GetString(4), r.GetString(5), r.GetString(6), r.GetBoolean(7)),
        ReportId.R06 => new PersonnelReportRow(r.GetInt32(0), r.GetString(1), r.GetString(2), r.GetString(3), r.IsDBNull(4) ? null : r.GetString(4), r.IsDBNull(5) ? null : r.GetString(5), r.GetBoolean(6)),
        ReportId.R07 or ReportId.R08 => new ViolationReportRow(r.GetInt32(0), r.GetString(1), r.GetString(2), r.GetString(3), r.GetString(4), r.GetDecimal(5), r.GetBoolean(6)),
        ReportId.R09 or ReportId.R10 => new DriverViolationReportRow(r.GetInt32(0), r.GetInt32(1), DateTime.SpecifyKind(r.GetDateTime(2), DateTimeKind.Unspecified),
            r.GetString(3), r.GetInt32(4), r.GetString(5), r.GetDecimal(6), r.GetString(7), r.GetString(8), r.GetString(9), r.GetString(10), r.GetString(11), r.GetString(12), r.GetString(13)),
        _ => throw new ArgumentOutOfRangeException(nameof(id))
    };

    public Task<ReportResult<IReadOnlyList<ReportOption>>> OptionsAsync(AuthenticatedSession actor, ReportLookup lookup, CancellationToken token)
        => ReadAsync<IReadOnlyList<ReportOption>>(actor, async (c, tx) =>
        {
            string sql = lookup switch
            {
                ReportLookup.Gender => "SELECT DISTINCT Gender FROM dbo.Drivers ORDER BY Gender;",
                ReportLookup.Color => "SELECT DISTINCT VehicleColor FROM dbo.Vehicles ORDER BY VehicleColor;",
                ReportLookup.Make => "SELECT DISTINCT VehicleMake FROM dbo.Vehicles ORDER BY VehicleMake;",
                ReportLookup.Category => "SELECT DISTINCT Category FROM dbo.Violations ORDER BY Category;",
                ReportLookup.ManilaBarangay => "SELECT GeographicLocationID,BarangayName FROM dbo.GeographicLocations WHERE CityMunicipalityCode='1380600000' ORDER BY BarangayName,BarangayCode;",
                _ => throw new ArgumentOutOfRangeException(nameof(lookup))
            };
            await using var command = new SqlCommand(sql, c, tx) { CommandTimeout = 5 };
            await using var r = await command.ExecuteReaderAsync(token).ConfigureAwait(false);
            var options = new List<ReportOption>();
            while (await r.ReadAsync(token).ConfigureAwait(false))
                options.Add(lookup == ReportLookup.ManilaBarangay ? new(r.GetInt32(0).ToString(CultureInfo.InvariantCulture), r.GetString(1)) : new(r.GetString(0), r.GetString(0)));
            return new(ReportLoadStatus.Success, options.AsReadOnly());
        }, token);
}

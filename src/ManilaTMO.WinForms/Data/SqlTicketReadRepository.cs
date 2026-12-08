using System.Data;
using ManilaTMO.WinForms.Configuration;
using ManilaTMO.WinForms.Models;
using Microsoft.Data.SqlClient;

namespace ManilaTMO.WinForms.Data;

public sealed class SqlTicketReadRepository : ITicketReadRepository
{
    private readonly ConnectionSettingsProvider? _settings;
    private readonly SqlConnection? _connection;
    private readonly SqlTransaction? _transaction;
    public SqlTicketReadRepository(ConnectionSettingsProvider settings) => _settings = settings;
    internal SqlTicketReadRepository(SqlConnection connection, SqlTransaction transaction)
        => (_connection, _transaction) = (connection, transaction);

    private static SqlCommand Command(string sql, SqlConnection c, SqlTransaction tx) => new(sql, c, tx) { CommandTimeout = 5 };
    private async Task<TicketReadResult<T>> ReadAsync<T>(AuthenticatedSession actor,
        Func<SqlConnection, SqlTransaction, Task<TicketReadResult<T>>> read, CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        await using var owned = _connection is null ? new SqlConnection(new SqlConnectionStringBuilder(
            _settings!.ReadConnectionString()) { Pooling = false, ConnectRetryCount = 0 }.ConnectionString) : null;
        var c = _connection ?? owned!;
        if (owned is not null) await owned.OpenAsync(token).ConfigureAwait(false);
        await using var ownedTransaction = _transaction is null
            ? (SqlTransaction)await c.BeginTransactionAsync(IsolationLevel.Serializable, token).ConfigureAwait(false) : null;
        var tx = _transaction ?? ownedTransaction!;
        await using var guard = Command("""
            SELECT COUNT(*) FROM dbo.UserAccounts u WITH(HOLDLOCK)
            JOIN dbo.AgencyPersonnel p WITH(HOLDLOCK) ON p.PersonnelID=u.PersonnelID
            WHERE u.UserAccountID=@account AND u.PersonnelID=@personnel AND u.IsActive=1 AND p.IsActive=1;
            """, c, tx);
        guard.Parameters.Add("@account", SqlDbType.Int).Value = actor.UserAccountID;
        guard.Parameters.Add("@personnel", SqlDbType.Int).Value = actor.PersonnelID;
        if ((int)(await guard.ExecuteScalarAsync(token).ConfigureAwait(false))! != 1)
            return new(TicketReadStatus.SessionEnded, Message: "Your account is no longer active. Sign in again.");
        // Disposing this SELECT-only transaction releases locks; never commit a harness transaction.
        return await read(c, tx).ConfigureAwait(false);
    }

    private const string Filter = """
         WHERE t.IsDeleted=0
         AND (@number IS NULL OR t.TicketNumber=@number)
         AND (@violation IS NULL OR EXISTS(SELECT 1 FROM dbo.TicketViolations matched
             WHERE matched.TicketID=t.TicketID AND matched.ViolationID=@violation))
         AND (@dayStart IS NULL OR t.ViolationDateTime>=@dayStart)
         AND (@nextDay IS NULL OR t.ViolationDateTime<@nextDay)
         AND (@location IS NULL OR g.BarangayName LIKE @pattern ESCAPE '~' OR t.StreetLandmark LIKE @pattern ESCAPE '~')
        """;
    private const string Joins = """
         FROM dbo.Tickets t
         JOIN dbo.GeographicLocations g ON g.GeographicLocationID=t.GeographicLocationID
         JOIN dbo.Drivers d ON d.DriverID=t.DriverID
         JOIN dbo.Vehicles v ON v.VehicleID=t.VehicleID
         JOIN dbo.TrafficEnforcers e ON e.TrafficEnforcerID=t.TrafficEnforcerID
         JOIN dbo.AgencyPersonnel p ON p.PersonnelID=t.EncodedByPersonnelID
         OUTER APPLY(SELECT COUNT_BIG(*) ChargeCount,COALESCE(SUM(tv.FineAmountAtRecording),0) TotalFine
             FROM dbo.TicketViolations tv WHERE tv.TicketID=t.TicketID) totals
        """;
    private const string Columns = """
        SELECT t.TicketID,t.TicketNumber,t.ViolationDateTime,
        CONCAT_WS(' ',d.FirstName,NULLIF(d.MiddleName,''),d.LastName,NULLIF(d.Suffix,'')),d.LicenseNumber,v.PlateNumber,
        CONCAT_WS(' ',e.FirstName,NULLIF(e.MiddleName,''),e.LastName,NULLIF(e.Suffix,'')),
        CONCAT(g.BarangayName,' - ',t.StreetLandmark,', ',g.CityMunicipalityName),
        totals.ChargeCount,totals.TotalFine,
        CONCAT_WS(' ',p.FirstName,NULLIF(p.MiddleName,''),p.LastName,NULLIF(p.Suffix,'')),t.EncodedAt
        """;
    private static TicketListRow Row(SqlDataReader r) => new(r.GetInt32(0), r.GetString(1), r.GetDateTime(2),
        r.GetString(3), r.GetString(4), r.GetString(5), r.GetString(6), r.GetString(7), r.GetInt64(8),
        r.GetDecimal(9), r.GetString(10), r.GetDateTime(11));
    private static void SearchParameters(SqlParameterCollection p, TicketSearch s)
    {
        p.Add("@number", SqlDbType.VarChar, 40).Value = string.IsNullOrEmpty(s.TicketNumber) ? DBNull.Value : s.TicketNumber;
        p.Add("@violation", SqlDbType.Int).Value = (object?)s.ViolationID ?? DBNull.Value;
        DateTime? start = s.IncidentDate?.Date;
        DateTime? end = start is null || start == DateTime.MaxValue.Date ? null : start.Value.AddDays(1);
        p.Add("@dayStart", SqlDbType.DateTime2).Value = (object?)start ?? DBNull.Value;
        p.Add("@nextDay", SqlDbType.DateTime2).Value = (object?)end ?? DBNull.Value;
        p.Add("@location", SqlDbType.NVarChar, 200).Value = string.IsNullOrEmpty(s.Location) ? DBNull.Value : s.Location;
        p.Add("@pattern", SqlDbType.NVarChar, 402).Value = SqlViolationRepository.LikePattern(s.Location);
    }
    public Task<TicketReadResult<TicketPage>> SearchAsync(AuthenticatedSession actor, TicketSearch search, CancellationToken token)
        => ReadAsync<TicketPage>(actor, async (c, tx) =>
        {
            await using var count = Command("SELECT COUNT_BIG(*) FROM dbo.Tickets t JOIN dbo.GeographicLocations g ON g.GeographicLocationID=t.GeographicLocationID" + Filter, c, tx);
            SearchParameters(count.Parameters, search);
            long total = (long)(await count.ExecuteScalarAsync(token).ConfigureAwait(false))!;
            long pages = Math.Max(1, total / 50 + (total % 50 == 0 ? 0 : 1));
            long page = Math.Clamp(search.Page, 1, pages);
            await using var command = Command(Columns + Joins + Filter + " ORDER BY t.ViolationDateTime DESC,t.TicketID DESC OFFSET @offset ROWS FETCH NEXT 50 ROWS ONLY;", c, tx);
            SearchParameters(command.Parameters, search);
            command.Parameters.Add("@offset", SqlDbType.BigInt).Value = checked((page - 1) * 50);
            await using var reader = await command.ExecuteReaderAsync(token).ConfigureAwait(false);
            var rows = new List<TicketListRow>();
            while (await reader.ReadAsync(token).ConfigureAwait(false)) rows.Add(Row(reader));
            return new(TicketReadStatus.Success, new(rows.AsReadOnly(), total, page));
        }, token);

    public Task<TicketReadResult<TicketDetails>> GetDetailsAsync(AuthenticatedSession actor, int ticketID, CancellationToken token)
        => ReadAsync<TicketDetails>(actor, async (c, tx) =>
        {
            await using var command = Command(Columns + """
                ,p.PersonnelID,p.PersonnelNumber,CONCAT_WS(' / ',v.VehicleType,v.VehicleMake,v.VehicleColor),
                CONCAT_WS(' ',o.FirstName,NULLIF(o.MiddleName,''),o.LastName,NULLIF(o.Suffix,'')),o.LicenseNumber,e.BadgeNumber,
                t.PlateConfiscated,t.Towed,t.Impounded,COALESCE(t.Remarks,'')
                """ + Joins + " JOIN dbo.Drivers o ON o.LicenseNumber=v.OwnerLicenseNumber WHERE t.TicketID=@id AND t.IsDeleted=0;" + """
                SELECT tv.TicketViolationID,tv.ViolationID,v.ViolationCode,tv.ViolationNameAtRecording,tv.FineAmountAtRecording,v.IsActive
                FROM dbo.TicketViolations tv JOIN dbo.Tickets t ON t.TicketID=tv.TicketID
                JOIN dbo.Violations v ON v.ViolationID=tv.ViolationID
                WHERE t.TicketID=@id AND t.IsDeleted=0 ORDER BY tv.TicketViolationID;
                """, c, tx);
            command.Parameters.Add("@id", SqlDbType.Int).Value = ticketID;
            await using var r = await command.ExecuteReaderAsync(token).ConfigureAwait(false);
            if (!await r.ReadAsync(token).ConfigureAwait(false)) return Missing<TicketDetails>();
            var header = Row(r);
            int personnel = r.GetInt32(12); string number = r.GetString(13), vehicle = r.GetString(14), owner = r.GetString(15), license = r.GetString(16), badge = r.GetString(17);
            bool plate = r.GetBoolean(18), towed = r.GetBoolean(19), impounded = r.GetBoolean(20); string remarks = r.GetString(21);
            await r.NextResultAsync(token).ConfigureAwait(false);
            var charges = new List<TicketChargeDetail>();
            while (await r.ReadAsync(token).ConfigureAwait(false)) charges.Add(new(r.GetInt32(0), r.GetInt32(1), r.GetString(2), r.GetString(3), r.GetDecimal(4), r.GetBoolean(5)));
            return new(TicketReadStatus.Success, new(header, personnel, number, vehicle, owner, license, badge, plate, towed, impounded, remarks, charges.AsReadOnly()));
        }, token);

    public Task<TicketReadResult<TicketPhotoReference>> GetPhotoReferenceAsync(AuthenticatedSession actor, int ticketID, CancellationToken token)
        => ReadAsync<TicketPhotoReference>(actor, async (c, tx) =>
        {
            await using var command = Command("SELECT PhotoRelativePath FROM dbo.Tickets WHERE TicketID=@id AND IsDeleted=0;", c, tx);
            command.Parameters.Add("@id", SqlDbType.Int).Value = ticketID;
            await using var r = await command.ExecuteReaderAsync(token).ConfigureAwait(false);
            return await r.ReadAsync(token).ConfigureAwait(false)
                ? new(TicketReadStatus.Success, new(ticketID, r.IsDBNull(0) ? null : r.GetString(0))) : Missing<TicketPhotoReference>();
        }, token);
    private static TicketReadResult<T> Missing<T>() => new(TicketReadStatus.NotFound, Message: "Ticket is no longer available. Refresh the list.");
}

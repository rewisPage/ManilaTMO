using System.Data;
using ManilaTMO.WinForms.Configuration;
using ManilaTMO.WinForms.Models;
using Microsoft.Data.SqlClient;

namespace ManilaTMO.WinForms.Data;

public sealed class SqlVehicleRepository : IVehicleRepository
{
    private readonly ConnectionSettingsProvider? _settings;
    private readonly SqlConnection? _connection;
    private readonly SqlTransaction? _transaction;
    public SqlVehicleRepository(ConnectionSettingsProvider settings) => _settings = settings;
    internal SqlVehicleRepository(SqlConnection connection, SqlTransaction transaction)
        => (_connection, _transaction) = (connection, transaction);

    private async Task<T> ExecuteAsync<T>(string sql, Action<SqlParameterCollection> parameters,
        Func<SqlCommand, Task<T>> execute, CancellationToken token, bool writing = false)
    {
        token.ThrowIfCancellationRequested();
        await using var owned = _connection is null ? new SqlConnection(new SqlConnectionStringBuilder(
            _settings!.ReadConnectionString()) { Pooling = false }.ConnectionString) : null;
        var connection = _connection ?? owned!;
        if (owned is not null) await owned.OpenAsync(token).ConfigureAwait(false);
        // Test transactions belong to the rollback-only harness; never commit those.
        await using var transaction = writing && _transaction is null
            ? (SqlTransaction)await connection.BeginTransactionAsync(token).ConfigureAwait(false) : null;
        await using var command = new SqlCommand(sql, connection, _transaction ?? transaction) { CommandTimeout = 5 };
        parameters(command.Parameters);
        var result = await execute(command).ConfigureAwait(false);
        if (transaction is not null) await transaction.CommitAsync(token).ConfigureAwait(false);
        return result;
    }

    private const string Select = """
        SELECT v.VehicleID,v.PlateNumber,v.VehicleType,v.VehicleColor,v.VehicleMake,v.OwnerLicenseNumber,
            v.IsActive,v.CreatedAt,v.UpdatedAt,d.FirstName,d.MiddleName,d.LastName,d.Suffix,d.IsActive,
            CAST(CASE WHEN EXISTS(SELECT 1 FROM dbo.Tickets t WHERE t.VehicleID=v.VehicleID) THEN 1 ELSE 0 END AS bit)
        FROM dbo.Vehicles v JOIN dbo.Drivers d ON d.LicenseNumber=v.OwnerLicenseNumber
        """;
    public Task<IReadOnlyList<VehicleRecord>> SearchAsync(VehicleSearch search, CancellationToken token)
        => ExecuteAsync(Select + " WHERE (@status=2 OR v.IsActive=@active) AND (@plate='' OR v.PlateNumber=@plate)"
            + " AND (@owner='' OR v.OwnerLicenseNumber=@owner) ORDER BY v.PlateNumber,v.VehicleID;", p =>
            {
                p.Add("@status",SqlDbType.Int).Value=(int)search.Status;
                p.Add("@active",SqlDbType.Bit).Value=search.Status==VehicleStatusFilter.Active;
                p.Add("@plate",SqlDbType.VarChar,20).Value=search.PlateNumber;
                p.Add("@owner",SqlDbType.VarChar,25).Value=search.OwnerLicenseNumber;
            }, c => ReadRowsAsync(c,token),token);
    public async Task<VehicleRecord?> ReadAsync(int id,CancellationToken token)
        => (await ExecuteAsync(Select+" WHERE v.VehicleID=@id;",p=>p.Add("@id",SqlDbType.Int).Value=id,
            c=>ReadRowsAsync(c,token),token).ConfigureAwait(false)).SingleOrDefault();
    private static async Task<IReadOnlyList<VehicleRecord>> ReadRowsAsync(SqlCommand c,CancellationToken token)
    {
        var rows=new List<VehicleRecord>();
        await using var r=await c.ExecuteReaderAsync(token).ConfigureAwait(false);
        while(await r.ReadAsync(token).ConfigureAwait(false))
        {
            string? Optional(int i)=>r.IsDBNull(i)?null:r.GetString(i);
            string owner=string.Join(" ",new[]{r.GetString(9),Optional(10),r.GetString(11),Optional(12)}.Where(x=>!string.IsNullOrWhiteSpace(x)));
            rows.Add(new(r.GetInt32(0),new(r.GetString(1),r.GetString(2),r.GetString(3),r.GetString(4),r.GetString(5)),
                r.GetBoolean(6),r.GetDateTime(7),r.IsDBNull(8)?null:r.GetDateTime(8),owner,r.GetBoolean(13),r.GetBoolean(14)));
        }
        return rows;
    }
    private const string Actor = """
        EXISTS(SELECT 1 FROM dbo.UserAccounts u JOIN dbo.AgencyPersonnel p ON p.PersonnelID=u.PersonnelID
        WHERE u.UserAccountID=@account AND p.PersonnelID=@personnel AND u.IsActive=1 AND p.IsActive=1)
        """;
    private const string Snapshot = """
        v.VehicleID=@id AND v.IsActive=1 AND NOT EXISTS(
            SELECT CONVERT(varbinary(max),v.PlateNumber),CONVERT(varbinary(max),v.VehicleType),
                CONVERT(varbinary(max),v.VehicleColor),CONVERT(varbinary(max),v.VehicleMake),
                CONVERT(varbinary(max),v.OwnerLicenseNumber),v.CreatedAt,v.UpdatedAt
            EXCEPT SELECT CONVERT(varbinary(max),@oldplate),CONVERT(varbinary(max),@oldtype),
                CONVERT(varbinary(max),@oldcolor),CONVERT(varbinary(max),@oldmake),
                CONVERT(varbinary(max),@oldowner),@created,@updated)
        """;
    public Task<int?> CreateAsync(AuthenticatedSession actor,VehicleEdit edit,CancellationToken token)
        => ExecuteAsync<int?>("""
            DECLARE @saved TABLE(ID int);
            INSERT dbo.Vehicles(PlateNumber,VehicleType,VehicleColor,VehicleMake,OwnerLicenseNumber)
            OUTPUT inserted.VehicleID INTO @saved
            SELECT @plate,@type,@color,@make,d.LicenseNumber FROM dbo.Drivers d WITH(HOLDLOCK)
            WHERE d.LicenseNumber=@owner AND d.IsActive=1 AND
            """ + " " + Actor + "; SELECT ID FROM @saved;",p=>{Identity(p,actor);Edit(p,"",edit);},async c=>
            {var value=await c.ExecuteScalarAsync(token).ConfigureAwait(false);return value is int id?id:null;},token,writing:true);

    public Task<bool> UpdateAsync(AuthenticatedSession actor,VehicleRecord original,VehicleEdit edit,CancellationToken token)
        => ExecuteAsync("""
            DECLARE @saved TABLE(ID int);
            DECLARE @locked int;
            -- X row lock serializes plate correction with a new ticket's FK check.
            SELECT @locked=VehicleID FROM dbo.Vehicles WITH(XLOCK,HOLDLOCK) WHERE VehicleID=@id;
            UPDATE v SET PlateNumber=@plate,VehicleType=@type,VehicleColor=@color,VehicleMake=@make,
                UpdatedAt=DATEADD(hour,8,SYSUTCDATETIME()) OUTPUT inserted.VehicleID INTO @saved
            FROM dbo.Vehicles v WHERE
            """+" "+Snapshot+" AND "+Actor+" "+"""
             AND CONVERT(varbinary(max),@owner)=CONVERT(varbinary(max),v.OwnerLicenseNumber)
             AND (CONVERT(varbinary(max),@plate)=CONVERT(varbinary(max),v.PlateNumber)
                  OR NOT EXISTS(SELECT 1 FROM dbo.Tickets WITH(HOLDLOCK) WHERE VehicleID=@id));
             SELECT COUNT(*) FROM @saved;
            """,p=>{Identity(p,actor);Original(p,original);Edit(p,"",edit);},
            async c=>(int)(await c.ExecuteScalarAsync(token).ConfigureAwait(false))! ==1,token,writing:true);
    public Task<bool> DeactivateAsync(AuthenticatedSession actor,VehicleRecord original,CancellationToken token)
        => ExecuteAsync("DECLARE @saved TABLE(ID int); UPDATE v SET IsActive=0,UpdatedAt=DATEADD(hour,8,SYSUTCDATETIME()) "
            +"OUTPUT inserted.VehicleID INTO @saved FROM dbo.Vehicles v WHERE "+Snapshot+" AND "+Actor+"; SELECT COUNT(*) FROM @saved;",
            p=>{Identity(p,actor);Original(p,original);},async c=>(int)(await c.ExecuteScalarAsync(token).ConfigureAwait(false))! ==1,token,writing:true);
    private static void Identity(SqlParameterCollection p,AuthenticatedSession actor)
    {p.Add("@account",SqlDbType.Int).Value=actor.UserAccountID;p.Add("@personnel",SqlDbType.Int).Value=actor.PersonnelID;}
    private static void Original(SqlParameterCollection p,VehicleRecord row)
    {
        p.Add("@id",SqlDbType.Int).Value=row.VehicleID;Edit(p,"old",row.Details);
        p.Add("@created",SqlDbType.DateTime2).Value=row.CreatedAt;p.Add("@updated",SqlDbType.DateTime2).Value=(object?)row.UpdatedAt??DBNull.Value;
    }
    private static void Edit(SqlParameterCollection p,string prefix,VehicleEdit e)
    {
        p.Add("@"+prefix+"plate",SqlDbType.VarChar,20).Value=e.PlateNumber;
        p.Add("@"+prefix+"owner",SqlDbType.VarChar,25).Value=e.OwnerLicenseNumber;
        p.Add("@"+prefix+"type",SqlDbType.NVarChar,50).Value=e.VehicleType;
        p.Add("@"+prefix+"color",SqlDbType.NVarChar,50).Value=e.VehicleColor;
        p.Add("@"+prefix+"make",SqlDbType.NVarChar,80).Value=e.VehicleMake;
    }
}

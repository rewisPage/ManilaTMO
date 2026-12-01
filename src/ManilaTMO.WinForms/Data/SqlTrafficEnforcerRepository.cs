using System.Data;
using ManilaTMO.WinForms.Configuration;
using ManilaTMO.WinForms.Models;
using Microsoft.Data.SqlClient;

namespace ManilaTMO.WinForms.Data;

public sealed class SqlTrafficEnforcerRepository : ITrafficEnforcerRepository
{
    private readonly ConnectionSettingsProvider? _settings;
    private readonly SqlConnection? _connection;
    private readonly SqlTransaction? _transaction;
    public SqlTrafficEnforcerRepository(ConnectionSettingsProvider settings) => _settings = settings;
    internal SqlTrafficEnforcerRepository(SqlConnection connection, SqlTransaction transaction)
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

    private const string Select = "SELECT e.TrafficEnforcerID,e.BadgeNumber,e.FirstName,e.MiddleName,e.LastName,e.Suffix,e.IsActive,e.CreatedAt,e.UpdatedAt FROM dbo.TrafficEnforcers e";
    public static string LikePattern(string text) => "%" + text.Replace("~", "~~").Replace("%", "~%").Replace("_", "~_").Replace("[", "~[") + "%";
    public Task<IReadOnlyList<TrafficEnforcerRecord>> SearchAsync(TrafficEnforcerSearch search, CancellationToken token)
        => ExecuteAsync(Select + """
             WHERE (@status=2 OR e.IsActive=@active) AND (@badge='' OR e.BadgeNumber=@badge)
             AND (@name='' OR e.FirstName LIKE @pattern ESCAPE '~' OR e.MiddleName LIKE @pattern ESCAPE '~'
             OR e.LastName LIKE @pattern ESCAPE '~'
             OR CONCAT_WS(N' ',e.FirstName,NULLIF(e.MiddleName,N''),e.LastName,NULLIF(e.Suffix,N'')) LIKE @pattern ESCAPE '~')
             ORDER BY e.LastName,e.FirstName,e.TrafficEnforcerID;
            """, p => {
                p.Add("@status",SqlDbType.Int).Value=(int)search.Status;
                p.Add("@active",SqlDbType.Bit).Value=search.Status==TrafficEnforcerStatusFilter.Active;
                p.Add("@badge",SqlDbType.VarChar,30).Value=search.Badge;
                p.Add("@name",SqlDbType.NVarChar,200).Value=search.Name;
                p.Add("@pattern",SqlDbType.NVarChar,402).Value=LikePattern(search.Name);
            }, async c => { await using var r=await c.ExecuteReaderAsync(token).ConfigureAwait(false); return await RowsAsync(r,token).ConfigureAwait(false); }, token);
    public Task<TrafficEnforcerRecord?> ReadAsync(int id,CancellationToken token)
        => OneAsync(" WHERE e.TrafficEnforcerID=@id",p=>p.Add("@id",SqlDbType.Int).Value=id,token);
    public Task<TrafficEnforcerRecord?> FindBadgeAsync(string badge,CancellationToken token)
        => OneAsync(" WHERE e.BadgeNumber=@badge",p=>p.Add("@badge",SqlDbType.VarChar,30).Value=badge,token);
    private Task<TrafficEnforcerRecord?> OneAsync(string where,Action<SqlParameterCollection> parameters,CancellationToken token)
        => ExecuteAsync(Select+where,parameters,async c=>
        { await using var r=await c.ExecuteReaderAsync(token).ConfigureAwait(false); return (await RowsAsync(r,token).ConfigureAwait(false)).SingleOrDefault(); },token);
    private static async Task<IReadOnlyList<TrafficEnforcerRecord>> RowsAsync(SqlDataReader r,CancellationToken token)
    {
        var rows=new List<TrafficEnforcerRecord>();
        while(await r.ReadAsync(token).ConfigureAwait(false)) rows.Add(new(r.GetInt32(0),new(r.GetString(1),r.GetString(2),r.IsDBNull(3)?null:r.GetString(3),r.GetString(4),r.IsDBNull(5)?null:r.GetString(5)),r.GetBoolean(6),r.GetDateTime(7),r.IsDBNull(8)?null:r.GetDateTime(8)));
        return rows;
    }
    private const string Actor = """
        EXISTS(SELECT 1 FROM dbo.UserAccounts u WITH(HOLDLOCK) JOIN dbo.AgencyPersonnel p WITH(HOLDLOCK) ON p.PersonnelID=u.PersonnelID
        WHERE u.UserAccountID=@account AND p.PersonnelID=@personnel AND u.IsActive=1 AND p.IsActive=1)
        """;
    private const string Snapshot = """
        e.TrafficEnforcerID=@id AND e.IsActive=1 AND NOT EXISTS(
            SELECT CONVERT(varbinary(max),e.BadgeNumber),CONVERT(varbinary(max),e.FirstName),CONVERT(varbinary(max),e.MiddleName),
                CONVERT(varbinary(max),e.LastName),CONVERT(varbinary(max),e.Suffix),e.CreatedAt,e.UpdatedAt
            EXCEPT SELECT CONVERT(varbinary(max),@oldbadge),CONVERT(varbinary(max),@oldfirst),CONVERT(varbinary(max),@oldmiddle),
                CONVERT(varbinary(max),@oldlast),CONVERT(varbinary(max),@oldsuffix),@created,@updated)
        """;
    public Task<int?> CreateAsync(AuthenticatedSession actor,TrafficEnforcerEdit edit,CancellationToken token)
        => ExecuteAsync<int?>("DECLARE @saved TABLE(ID int); INSERT dbo.TrafficEnforcers(BadgeNumber,FirstName,MiddleName,LastName,Suffix) OUTPUT inserted.TrafficEnforcerID INTO @saved SELECT @badge,@first,@middle,@last,@suffix WHERE "
            +Actor+"; SELECT ID FROM @saved;",p=>{Identity(p,actor);Edit(p,"",edit);},async c=>
            { var value=await c.ExecuteScalarAsync(token).ConfigureAwait(false);return value is int id?id:null; },token,writing:true);
    public Task<bool> UpdateAsync(AuthenticatedSession actor,TrafficEnforcerRecord original,TrafficEnforcerEdit edit,CancellationToken token)
        => ExecuteAsync("DECLARE @saved TABLE(ID int); UPDATE e SET BadgeNumber=@badge,FirstName=@first,MiddleName=@middle,LastName=@last,Suffix=@suffix,UpdatedAt=DATEADD(hour,8,SYSUTCDATETIME()) OUTPUT inserted.TrafficEnforcerID INTO @saved FROM dbo.TrafficEnforcers e WHERE "+Snapshot+" AND "+Actor+"; SELECT COUNT(*) FROM @saved;",
            p=>{Identity(p,actor);Original(p,original);Edit(p,"",edit);},async c=>(int)(await c.ExecuteScalarAsync(token).ConfigureAwait(false))! ==1,token,writing:true);
    public Task<bool> DeactivateAsync(AuthenticatedSession actor,TrafficEnforcerRecord original,CancellationToken token)
        => ExecuteAsync("DECLARE @saved TABLE(ID int); UPDATE e SET IsActive=0,UpdatedAt=DATEADD(hour,8,SYSUTCDATETIME()) OUTPUT inserted.TrafficEnforcerID INTO @saved FROM dbo.TrafficEnforcers e WHERE "+Snapshot+" AND "+Actor+"; SELECT COUNT(*) FROM @saved;",
            p=>{Identity(p,actor);Original(p,original);},async c=>(int)(await c.ExecuteScalarAsync(token).ConfigureAwait(false))! ==1,token,writing:true);
    private static void Identity(SqlParameterCollection p,AuthenticatedSession actor)
    {p.Add("@account",SqlDbType.Int).Value=actor.UserAccountID;p.Add("@personnel",SqlDbType.Int).Value=actor.PersonnelID;}
    private static void Original(SqlParameterCollection p,TrafficEnforcerRecord row)
    {
        p.Add("@id",SqlDbType.Int).Value=row.TrafficEnforcerID;Edit(p,"old",row.Details);
        p.Add("@created",SqlDbType.DateTime2).Value=row.CreatedAt;p.Add("@updated",SqlDbType.DateTime2).Value=(object?)row.UpdatedAt??DBNull.Value;
    }
    private static void Edit(SqlParameterCollection p,string prefix,TrafficEnforcerEdit e)
    {
        p.Add("@"+prefix+"badge",SqlDbType.VarChar,30).Value=e.BadgeNumber;
        p.Add("@"+prefix+"first",SqlDbType.NVarChar,60).Value=e.FirstName;
        p.Add("@"+prefix+"middle",SqlDbType.NVarChar,60).Value=(object?)e.MiddleName??DBNull.Value;
        p.Add("@"+prefix+"last",SqlDbType.NVarChar,60).Value=e.LastName;
        p.Add("@"+prefix+"suffix",SqlDbType.NVarChar,15).Value=(object?)e.Suffix??DBNull.Value;
    }
}

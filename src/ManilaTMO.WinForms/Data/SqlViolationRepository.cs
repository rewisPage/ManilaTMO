using System.Data;
using ManilaTMO.WinForms.Configuration;
using ManilaTMO.WinForms.Models;
using Microsoft.Data.SqlClient;

namespace ManilaTMO.WinForms.Data;

public sealed class SqlViolationRepository : IViolationRepository
{
    private readonly ConnectionSettingsProvider? _settings;
    private readonly SqlConnection? _connection;
    private readonly SqlTransaction? _transaction;
    public SqlViolationRepository(ConnectionSettingsProvider settings) => _settings = settings;
    internal SqlViolationRepository(SqlConnection connection, SqlTransaction transaction)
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
        SELECT v.ViolationID,v.ViolationCode,v.ViolationName,v.ViolationDescription,v.Category,v.FineAmount,
            v.IsActive,v.CreatedAt,v.UpdatedAt,
            CAST(CASE WHEN EXISTS(SELECT 1 FROM dbo.TicketViolations tv WHERE tv.ViolationID=v.ViolationID) THEN 1 ELSE 0 END AS bit)
        FROM dbo.Violations v
        """;
    private const string Filter = " WHERE (@status=2 OR v.IsActive=@active) AND (@text='' OR v.ViolationCode LIKE @pattern ESCAPE '~' OR v.ViolationName LIKE @pattern ESCAPE '~') AND (@category='' OR v.Category=@category)";
    public static string LikePattern(string text) => "%" + text.Replace("~", "~~").Replace("%", "~%").Replace("_", "~_").Replace("[", "~[") + "%";
    public Task<ViolationPage> SearchAsync(ViolationSearch search, CancellationToken token)
        => ExecuteAsync("SELECT COUNT(*) FROM dbo.Violations v" + Filter + ";" + Select + Filter
            + " ORDER BY v.ViolationCode,v.ViolationID OFFSET @offset ROWS FETCH NEXT 50 ROWS ONLY;", p =>
            {
                p.Add("@status",SqlDbType.Int).Value=(int)search.Status;
                p.Add("@active",SqlDbType.Bit).Value=search.Status==ViolationStatusFilter.Active;
                p.Add("@text",SqlDbType.NVarChar,150).Value=search.Text;
                p.Add("@pattern",SqlDbType.NVarChar,302).Value=LikePattern(search.Text);
                p.Add("@category",SqlDbType.NVarChar,60).Value=search.Category;
                p.Add("@offset",SqlDbType.BigInt).Value=((long)search.Page-1)*ViolationSearch.PageSize;
            }, async c =>
            {
                await using var r=await c.ExecuteReaderAsync(token).ConfigureAwait(false);
                await r.ReadAsync(token).ConfigureAwait(false); int count=r.GetInt32(0);
                await r.NextResultAsync(token).ConfigureAwait(false);
                return new ViolationPage(await RowsAsync(r,token).ConfigureAwait(false),count,search.Page);
            },token);
    public Task<IReadOnlyList<string>> CategoriesAsync(CancellationToken token)
        => ExecuteAsync<IReadOnlyList<string>>("SELECT DISTINCT Category FROM dbo.Violations ORDER BY Category;", _ => {}, async c =>
        {
            var rows=new List<string>(); await using var r=await c.ExecuteReaderAsync(token).ConfigureAwait(false);
            while(await r.ReadAsync(token).ConfigureAwait(false)) rows.Add(r.GetString(0)); return rows;
        },token);
    public Task<ViolationRecord?> ReadAsync(int id,CancellationToken token)
        => OneAsync(" WHERE v.ViolationID=@id",p=>p.Add("@id",SqlDbType.Int).Value=id,token);
    public Task<ViolationRecord?> FindCodeAsync(string code,CancellationToken token)
        => OneAsync(" WHERE v.ViolationCode=@code",p=>p.Add("@code",SqlDbType.VarChar,20).Value=code,token);
    private Task<ViolationRecord?> OneAsync(string where,Action<SqlParameterCollection> parameters,CancellationToken token)
        => ExecuteAsync(Select+where,parameters,async c=>
        { await using var r=await c.ExecuteReaderAsync(token).ConfigureAwait(false); return (await RowsAsync(r,token).ConfigureAwait(false)).SingleOrDefault(); },token);
    private static async Task<IReadOnlyList<ViolationRecord>> RowsAsync(SqlDataReader r,CancellationToken token)
    {
        var rows=new List<ViolationRecord>();
        while(await r.ReadAsync(token).ConfigureAwait(false)) rows.Add(new(r.GetInt32(0),new(r.GetString(1),r.GetString(2),r.GetString(3),r.GetString(4),r.GetDecimal(5)),
            r.GetBoolean(6),r.GetDateTime(7),r.IsDBNull(8)?null:r.GetDateTime(8),r.GetBoolean(9)));
        return rows;
    }
    private const string Actor = """
        EXISTS(SELECT 1 FROM dbo.UserAccounts u WITH(HOLDLOCK) JOIN dbo.AgencyPersonnel p WITH(HOLDLOCK) ON p.PersonnelID=u.PersonnelID
        WHERE u.UserAccountID=@account AND p.PersonnelID=@personnel AND u.IsActive=1 AND p.IsActive=1)
        """;
    private const string Snapshot = """
        v.ViolationID=@id AND v.IsActive=1 AND NOT EXISTS(
            SELECT CONVERT(varbinary(max),v.ViolationCode),CONVERT(varbinary(max),v.ViolationName),
                CONVERT(varbinary(max),v.ViolationDescription),CONVERT(varbinary(max),v.Category),v.FineAmount,v.CreatedAt,v.UpdatedAt
            EXCEPT SELECT CONVERT(varbinary(max),@oldcode),CONVERT(varbinary(max),@oldname),
                CONVERT(varbinary(max),@olddescription),CONVERT(varbinary(max),@oldcategory),@oldfine,@created,@updated)
        """;
    public Task<int?> CreateAsync(AuthenticatedSession actor,ViolationEdit edit,CancellationToken token)
        => ExecuteAsync<int?>("DECLARE @saved TABLE(ID int); INSERT dbo.Violations(ViolationCode,ViolationName,ViolationDescription,Category,FineAmount) OUTPUT inserted.ViolationID INTO @saved SELECT @code,@name,@description,@category,@fine WHERE "
            +Actor+"; SELECT ID FROM @saved;",p=>{Identity(p,actor);Edit(p,"",edit);},async c=>
            { var value=await c.ExecuteScalarAsync(token).ConfigureAwait(false);return value is int id?id:null; },token,writing:true);
    public Task<bool> UpdateAsync(AuthenticatedSession actor,ViolationRecord original,ViolationEdit edit,CancellationToken token)
        => ExecuteAsync("""
            DECLARE @saved TABLE(ID int);
            DECLARE @locked int;
            SELECT @locked=ViolationID FROM dbo.Violations WITH(XLOCK,HOLDLOCK) WHERE ViolationID=@id;
            UPDATE v SET ViolationCode=@code,ViolationName=@name,ViolationDescription=@description,Category=@category,FineAmount=@fine,
                UpdatedAt=DATEADD(hour,8,SYSUTCDATETIME()) OUTPUT inserted.ViolationID INTO @saved FROM dbo.Violations v WHERE
            """+" "+Snapshot+" AND "+Actor+" AND (CONVERT(varbinary(max),@code)=CONVERT(varbinary(max),v.ViolationCode) OR NOT EXISTS(SELECT 1 FROM dbo.TicketViolations WITH(HOLDLOCK) WHERE ViolationID=@id)); SELECT COUNT(*) FROM @saved;",
            p=>{Identity(p,actor);Original(p,original);Edit(p,"",edit);},async c=>(int)(await c.ExecuteScalarAsync(token).ConfigureAwait(false))! ==1,token,writing:true);
    public Task<bool> DeactivateAsync(AuthenticatedSession actor,ViolationRecord original,CancellationToken token)
        => ExecuteAsync("DECLARE @saved TABLE(ID int); UPDATE v SET IsActive=0,UpdatedAt=DATEADD(hour,8,SYSUTCDATETIME()) OUTPUT inserted.ViolationID INTO @saved FROM dbo.Violations v WHERE "+Snapshot+" AND "+Actor+"; SELECT COUNT(*) FROM @saved;",
            p=>{Identity(p,actor);Original(p,original);},async c=>(int)(await c.ExecuteScalarAsync(token).ConfigureAwait(false))! ==1,token,writing:true);
    private static void Identity(SqlParameterCollection p,AuthenticatedSession actor)
    {p.Add("@account",SqlDbType.Int).Value=actor.UserAccountID;p.Add("@personnel",SqlDbType.Int).Value=actor.PersonnelID;}
    private static void Original(SqlParameterCollection p,ViolationRecord row)
    {
        p.Add("@id",SqlDbType.Int).Value=row.ViolationID;Edit(p,"old",row.Details);
        p.Add("@created",SqlDbType.DateTime2).Value=row.CreatedAt;p.Add("@updated",SqlDbType.DateTime2).Value=(object?)row.UpdatedAt??DBNull.Value;
    }
    private static void Edit(SqlParameterCollection p,string prefix,ViolationEdit e)
    {
        p.Add("@"+prefix+"code",SqlDbType.VarChar,20).Value=e.ViolationCode;
        p.Add("@"+prefix+"name",SqlDbType.NVarChar,150).Value=e.ViolationName;
        p.Add("@"+prefix+"description",SqlDbType.NVarChar,500).Value=e.ViolationDescription;
        p.Add("@"+prefix+"category",SqlDbType.NVarChar,60).Value=e.Category;
        var fine=p.Add("@"+prefix+"fine",SqlDbType.Decimal);fine.Precision=12;fine.Scale=2;fine.Value=e.FineAmount;
    }
}

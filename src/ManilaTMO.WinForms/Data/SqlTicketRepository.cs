using System.Data;
using ManilaTMO.WinForms.Configuration;
using ManilaTMO.WinForms.Infrastructure;
using ManilaTMO.WinForms.Models;
using Microsoft.Data.SqlClient;

namespace ManilaTMO.WinForms.Data;

internal enum TicketWriteStage { BeforeEligibility, AfterHeader, AfterCharge, BeforeCommit }
internal sealed class TicketRepositoryHooks
{
    internal Func<TicketWriteStage, SqlConnection, SqlTransaction, CancellationToken, Task>? AtStage { get; init; }
    internal Func<SqlTransaction, CancellationToken, Task>? Commit { get; init; }
    internal Func<SqlTransaction, string?, CancellationToken, Task>? Rollback { get; init; }
}

public sealed class SqlTicketRepository : ITicketRepository
{
    private readonly ConnectionSettingsProvider? _settings;
    private readonly SqlConnection? _externalConnection;
    private readonly SqlTransaction? _externalTransaction;
    private readonly TicketRepositoryHooks? _hooks;
    private readonly IExceptionLogger? _logger;
    public SqlTicketRepository(ConnectionSettingsProvider settings, IExceptionLogger? logger = null)
        => (_settings, _logger) = (settings, logger);
    // Never commits the harness transaction. Reports StagedForVerification, not Success.
    internal SqlTicketRepository(SqlConnection connection, SqlTransaction transaction, TicketRepositoryHooks? hooks = null)
        => (_externalConnection, _externalTransaction, _hooks) = (connection, transaction, hooks);
    internal SqlTicketRepository(ConnectionSettingsProvider settings, TicketRepositoryHooks hooks)
        => (_settings, _hooks) = (settings, hooks);

    private SqlConnection NewConnection() => new(new SqlConnectionStringBuilder(_settings!.ReadConnectionString())
        { Pooling = false, ConnectRetryCount = 0 }.ConnectionString);
    private static SqlCommand Command(string sql, SqlConnection connection, SqlTransaction transaction)
        => new(sql, connection, transaction) { CommandTimeout = 5 };
    private static void Actor(SqlParameterCollection p, AuthenticatedSession actor)
    {
        p.Add("@account", SqlDbType.Int).Value = actor.UserAccountID;
        p.Add("@personnel", SqlDbType.Int).Value = actor.PersonnelID;
    }
    private static async Task<bool> ActorActiveAsync(SqlConnection c, SqlTransaction tx, AuthenticatedSession actor, CancellationToken token)
    {
        await using var command = Command("""
            SELECT COUNT(*) FROM dbo.UserAccounts u WITH(HOLDLOCK)
            JOIN dbo.AgencyPersonnel p WITH(HOLDLOCK) ON p.PersonnelID=u.PersonnelID
            WHERE u.UserAccountID=@account AND u.PersonnelID=@personnel AND u.IsActive=1 AND p.IsActive=1;
            """, c, tx);
        Actor(command.Parameters, actor);
        return (int)(await command.ExecuteScalarAsync(token).ConfigureAwait(false))! == 1;
    }
    private sealed class RuleException(TicketSaveStatus status, string field, string message) : Exception(message)
    {
        internal TicketSaveResult Result => new(status, "Review the ticket before saving.",
            Errors: new Dictionary<string, string> { [field] = Message });
    }
    private static void Reject(string field, string message) => throw new RuleException(TicketSaveStatus.Conflict, field, message);

    private static async Task CheckEligibilityAsync(SqlConnection c, SqlTransaction tx, AuthenticatedSession actor,
        TicketCreateRequest request, CancellationToken token)
    {
        if (!await ActorActiveAsync(c, tx, actor, token).ConfigureAwait(false))
            throw new RuleException(TicketSaveStatus.SessionEnded, "Session", "The account or personnel is no longer active.");
        // These identifiers are fixed source literals, never caller input.
        foreach (var (table, key, id) in new[] { ("Drivers", "DriverID", request.DriverID),
            ("Vehicles", "VehicleID", request.VehicleID), ("TrafficEnforcers", "TrafficEnforcerID", request.TrafficEnforcerID) })
        {
            await using var command = Command($"SELECT COUNT(*) FROM dbo.{table} WITH(HOLDLOCK) WHERE {key}=@id AND IsActive=1;", c, tx);
            command.Parameters.Add("@id", SqlDbType.Int).Value = id;
            if ((int)(await command.ExecuteScalarAsync(token).ConfigureAwait(false))! != 1)
                Reject(key, "Select an existing active record from its management module.");
        }
        await using (var command = Command("""
            SELECT COUNT(*) FROM dbo.GeographicLocations WITH(UPDLOCK,HOLDLOCK)
            WHERE GeographicLocationID=@id AND CityMunicipalityCode='1380600000';
            """, c, tx))
        {
            command.Parameters.Add("@id", SqlDbType.Int).Value = request.GeographicLocationID;
            if ((int)(await command.ExecuteScalarAsync(token).ConfigureAwait(false))! != 1)
                Reject("GeographicLocationID", "Select a City of Manila barangay.");
        }
        await using (var command = Command("SELECT CAST(CASE WHEN @incident<=DATEADD(hour,8,SYSUTCDATETIME()) THEN 1 ELSE 0 END AS int);", c, tx))
        {
            var p = command.Parameters.Add("@incident", SqlDbType.DateTime2); p.Scale = 0; p.Value = request.ViolationDateTime;
            if ((int)(await command.ExecuteScalarAsync(token).ConfigureAwait(false))! != 1)
                Reject("ViolationDateTime", "The incident is later than the SQL Server's current Manila time.");
        }
        foreach (var charge in request.Charges.OrderBy(x => x.ViolationID))
        {
            await using var command = Command("SELECT ViolationName,FineAmount FROM dbo.Violations WITH(HOLDLOCK) WHERE ViolationID=@id AND IsActive=1;", c, tx);
            command.Parameters.Add("@id", SqlDbType.Int).Value = charge.ViolationID;
            await using var reader = await command.ExecuteReaderAsync(token).ConfigureAwait(false);
            if (!await reader.ReadAsync(token).ConfigureAwait(false)) Reject("Charges", "A selected violation is missing or inactive. Reload the choices.");
            if (!string.Equals(reader.GetString(0), charge.ExpectedName, StringComparison.Ordinal) || reader.GetDecimal(1) != charge.ExpectedFine)
                Reject("Charges", "A violation name or fine changed. Reload and review the charges before saving.");
        }
    }

    public async Task<TicketSaveResult> CreateAsync(AuthenticatedSession actor, TicketCreateRequest request,
        Func<bool> authorizeCommit, CancellationToken token)
    {
        SqlConnection? owned = null;
        SqlTransaction? tx = null;
        bool began = false, commitDispatched = false, headerInsert = false;
        string savepoint = "P4A" + Guid.NewGuid().ToString("N")[..20];
        try
        {
            token.ThrowIfCancellationRequested();
            if (request.PhotoRelativePath is not null && !TicketPhotoPath.IsValid(request.PhotoRelativePath))
                throw new RuleException(TicketSaveStatus.ValidationFailure, "Photo", "Use an application-prepared photograph.");
            // Defense against malformed direct repository callers as well as service callers.
            if (request.Charges.Count == 0 || request.Charges.Select(x => x.ViolationID).Distinct().Count() != request.Charges.Count)
                throw new RuleException(TicketSaveStatus.ValidationFailure, "Charges", "Select distinct charges before saving.");
            var c = _externalConnection ?? (owned = NewConnection());
            if (owned is not null) await owned.OpenAsync(token).ConfigureAwait(false);
            tx = _externalTransaction ?? (SqlTransaction)await c.BeginTransactionAsync(token).ConfigureAwait(false);
            if (_externalTransaction is not null) await tx.SaveAsync(savepoint, token).ConfigureAwait(false);
            began = true;
            await Stage(TicketWriteStage.BeforeEligibility, c, tx, token).ConfigureAwait(false);
            await CheckEligibilityAsync(c, tx, actor, request, token).ConfigureAwait(false);
            int id;
            headerInsert = true;
            await using (var command = Command("""
                DECLARE @saved TABLE(ID int);
                INSERT dbo.Tickets(TicketNumber,DriverID,VehicleID,TrafficEnforcerID,EncodedByPersonnelID,
                    ViolationDateTime,GeographicLocationID,StreetLandmark,PlateConfiscated,Towed,Impounded,Remarks,PhotoRelativePath)
                OUTPUT inserted.TicketID INTO @saved
                VALUES(@number,@driver,@vehicle,@enforcer,@personnel,@incident,@geo,@street,@plate,@towed,@impounded,@remarks,@photo);
                SELECT ID FROM @saved;
                """, c, tx))
            {
                Header(command.Parameters, actor, request);
                id = (int)(await command.ExecuteScalarAsync(token).ConfigureAwait(false))!;
            }
            headerInsert = false;
            await Stage(TicketWriteStage.AfterHeader, c, tx, token).ConfigureAwait(false);
            foreach (var charge in request.Charges.OrderBy(x => x.ViolationID))
            {
                await using var command = Command("""
                    INSERT dbo.TicketViolations(TicketID,ViolationID,ViolationNameAtRecording,FineAmountAtRecording)
                    SELECT @ticket,ViolationID,ViolationName,FineAmount FROM dbo.Violations WITH(HOLDLOCK)
                    WHERE ViolationID=@violation AND IsActive=1;
                    SELECT @@ROWCOUNT;
                    """, c, tx);
                command.Parameters.Add("@ticket", SqlDbType.Int).Value = id;
                command.Parameters.Add("@violation", SqlDbType.Int).Value = charge.ViolationID;
                if ((int)(await command.ExecuteScalarAsync(token).ConfigureAwait(false))! != 1)
                    Reject("Charges", "A charge could not be saved. Reload the choices.");
                await Stage(TicketWriteStage.AfterCharge, c, tx, token).ConfigureAwait(false);
            }
            await Stage(TicketWriteStage.BeforeCommit, c, tx, token).ConfigureAwait(false);
            await CheckEligibilityAsync(c, tx, actor, request, token).ConfigureAwait(false);
            var stored = await ReadStoredAsync(c, tx, request.TicketNumber, token).ConfigureAwait(false);
            if (stored is null || !Matches(stored, actor, request with { AllowStoredPhotoRecovery = false })) Reject("Ticket", "The complete ticket could not be verified.");
            token.ThrowIfCancellationRequested();
            if (!authorizeCommit()) throw new RuleException(TicketSaveStatus.SessionEnded, "Session", "Your session ended before commit.");
            if (_externalTransaction is not null)
                return new(TicketSaveStatus.StagedForVerification, "Staged in a harness-owned transaction; not committed.", stored!.Receipt with { IsVerificationOnly = true });
            commitDispatched = true;
            if (_hooks?.Commit is { } commit) await commit(tx, token).ConfigureAwait(false);
            else await tx.CommitAsync(token).ConfigureAwait(false);
            return new(TicketSaveStatus.Success, "Ticket recorded.", stored!.Receipt);
        }
        catch (Exception e)
        {
            bool rolledBack = !began;
            if (began && tx is not null)
            {
                try
                {
                    using var cleanup = new CancellationTokenSource(TimeSpan.FromSeconds(5));
                    string? target = _externalTransaction is not null ? savepoint : null;
                    if (_hooks?.Rollback is { } rollback) await rollback(tx, target, cleanup.Token).ConfigureAwait(false);
                    else if (target is not null) await tx.RollbackAsync(target, cleanup.Token).ConfigureAwait(false);
                    else await tx.RollbackAsync(cleanup.Token).ConfigureAwait(false);
                    rolledBack = true;
                }
                catch (Exception cleanupError) { LogCleanup(cleanupError); }
            }
            // SQL Server explicitly aborts the whole victim transaction on 1205.
            bool deadlockVictim = e is SqlException { Number: 1205 };
            if ((commitDispatched || !rolledBack) && !deadlockVictim)
                return new(TicketSaveStatus.Uncertain, "Save could not be confirmed. Reconcile this ticket number before retrying.") { Diagnostic = e };
            if (e is RuleException rule) return rule.Result;
            if (e is OperationCanceledException) return new(TicketSaveStatus.Cancelled, "Ticket creation cancelled; no ticket was saved.");
            if (e is SqlException { Number: 2601 or 2627 } && headerInsert)
                return new(TicketSaveStatus.Conflict, "That ticket number already exists, possibly on a deleted ticket.",
                    Errors: new Dictionary<string, string> { ["TicketNumber"] = "Ticket number cannot be reused." });
            if (e is SqlException { Number: 547 or 51102 or 2601 or 2627 })
                return new(TicketSaveStatus.Conflict, "Database rules rejected the ticket. Reload and review the selections.") { Diagnostic = e };
            return new(TicketSaveStatus.TechnicalFailure, "Ticket creation failed before commit. Review connectivity and retry when ready.") { Diagnostic = e };
        }
        finally
        {
            await DisposeOwnedAsync(tx, owned).ConfigureAwait(false);
        }
    }
    private Task Stage(TicketWriteStage stage, SqlConnection c, SqlTransaction tx, CancellationToken token)
        => _hooks?.AtStage?.Invoke(stage, c, tx, token) ?? Task.CompletedTask;
    private void LogCleanup(Exception e)
    { try { _logger?.TryLog(e, "Ticket transaction cleanup"); } catch { } }
    private async Task DisposeOwnedAsync(SqlTransaction? tx, SqlConnection? connection)
    {
        // Disposal errors must not erase an already acknowledged commit or the
        // original uncertain result. Always attempt closing the connection too.
        if (_externalTransaction is null && tx is not null)
            try { await tx.DisposeAsync().ConfigureAwait(false); } catch (Exception e) { LogCleanup(e); }
        if (connection is not null)
            try { await connection.DisposeAsync().ConfigureAwait(false); } catch (Exception e) { LogCleanup(e); }
    }
    private static void Header(SqlParameterCollection p, AuthenticatedSession actor, TicketCreateRequest r)
    {
        p.Add("@number", SqlDbType.VarChar, 40).Value = r.TicketNumber;
        p.Add("@driver", SqlDbType.Int).Value = r.DriverID;
        p.Add("@vehicle", SqlDbType.Int).Value = r.VehicleID;
        p.Add("@enforcer", SqlDbType.Int).Value = r.TrafficEnforcerID;
        p.Add("@personnel", SqlDbType.Int).Value = actor.PersonnelID;
        var incident = p.Add("@incident", SqlDbType.DateTime2); incident.Scale = 0; incident.Value = r.ViolationDateTime;
        p.Add("@geo", SqlDbType.Int).Value = r.GeographicLocationID;
        p.Add("@street", SqlDbType.NVarChar, 200).Value = r.StreetLandmark;
        p.Add("@plate", SqlDbType.Bit).Value = r.PlateConfiscated;
        p.Add("@towed", SqlDbType.Bit).Value = r.Towed;
        p.Add("@impounded", SqlDbType.Bit).Value = r.Impounded;
        p.Add("@remarks", SqlDbType.NVarChar, 500).Value = (object?)r.Remarks ?? DBNull.Value;
        p.Add("@photo", SqlDbType.NVarChar, 500).Value = (object?)r.PhotoRelativePath ?? DBNull.Value;
    }

    private sealed record StoredTicket(TicketSaveReceipt Receipt, int Driver, int Vehicle, int Enforcer,
        int Location, string Street, bool Plate, bool Towed, bool Impounded, string? Remarks, bool Deleted, string? Photo);
    private static bool Matches(StoredTicket s, AuthenticatedSession actor, TicketCreateRequest r)
        => s.Receipt.EncodedByPersonnelID == actor.PersonnelID && s.Driver == r.DriverID && s.Vehicle == r.VehicleID
        && s.Enforcer == r.TrafficEnforcerID && s.Location == r.GeographicLocationID && s.Street == r.StreetLandmark
        && s.Plate == r.PlateConfiscated && s.Towed == r.Towed && s.Impounded == r.Impounded && s.Remarks == r.Remarks
        && (r.AllowStoredPhotoRecovery || string.Equals(s.Photo, r.PhotoRelativePath, StringComparison.Ordinal)) && s.Receipt.ViolationDateTime == r.ViolationDateTime
        && s.Receipt.Charges.Count == r.Charges.Count
        && s.Receipt.Charges.OrderBy(x => x.ViolationID).Select(x => (x.ViolationID, x.ViolationNameAtRecording, x.FineAmountAtRecording))
            .SequenceEqual(r.Charges.OrderBy(x => x.ViolationID).Select(x => (x.ViolationID, x.ExpectedName, x.ExpectedFine)));

    private static async Task<StoredTicket?> ReadStoredAsync(SqlConnection c, SqlTransaction tx, string number, CancellationToken token)
    {
        await using var command = Command("""
            SELECT TicketID,TicketNumber,EncodedByPersonnelID,ViolationDateTime,EncodedAt,DriverID,VehicleID,
                TrafficEnforcerID,GeographicLocationID,StreetLandmark,PlateConfiscated,Towed,Impounded,Remarks,IsDeleted,PhotoRelativePath
            FROM dbo.Tickets WITH(HOLDLOCK) WHERE TicketNumber=@number;
            SELECT tv.ViolationID,tv.ViolationNameAtRecording,tv.FineAmountAtRecording
            FROM dbo.TicketViolations tv WITH(HOLDLOCK) JOIN dbo.Tickets t WITH(HOLDLOCK) ON t.TicketID=tv.TicketID
            WHERE t.TicketNumber=@number ORDER BY tv.ViolationID;
            """, c, tx);
        command.Parameters.Add("@number", SqlDbType.VarChar, 40).Value = number;
        await using var reader = await command.ExecuteReaderAsync(token).ConfigureAwait(false);
        if (!await reader.ReadAsync(token).ConfigureAwait(false)) return null;
        var receipt = new TicketSaveReceipt(reader.GetInt32(0), reader.GetString(1), reader.GetInt32(2), reader.GetDateTime(3), reader.GetDateTime(4), []);
        var stored = new StoredTicket(receipt, reader.GetInt32(5), reader.GetInt32(6), reader.GetInt32(7), reader.GetInt32(8), reader.GetString(9),
            reader.GetBoolean(10), reader.GetBoolean(11), reader.GetBoolean(12), reader.IsDBNull(13) ? null : reader.GetString(13),
            reader.GetBoolean(14), reader.IsDBNull(15) ? null : reader.GetString(15));
        await reader.NextResultAsync(token).ConfigureAwait(false);
        var charges = new List<TicketChargeSnapshot>();
        while (await reader.ReadAsync(token).ConfigureAwait(false)) charges.Add(new(reader.GetInt32(0), reader.GetString(1), reader.GetDecimal(2)));
        return stored with { Receipt = receipt with { Charges = charges.AsReadOnly(), PhotoRelativePath = stored.Photo } };
    }

    public async Task<TicketReconciliationResult> ReconcileAsync(AuthenticatedSession actor, TicketCreateRequest request, CancellationToken token)
    {
        SqlConnection? owned = null;
        SqlTransaction? tx = null;
        try
        {
            var c = _externalConnection ?? (owned = NewConnection());
            if (owned is not null) await owned.OpenAsync(token).ConfigureAwait(false);
            tx = _externalTransaction ?? (SqlTransaction)await c.BeginTransactionAsync(IsolationLevel.Serializable, token).ConfigureAwait(false);
            if (!await ActorActiveAsync(c, tx, actor, token).ConfigureAwait(false))
                return new(TicketReconciliationStatus.SessionEnded, "The account or personnel is no longer active.");
            var stored = await ReadStoredAsync(c, tx, request.TicketNumber, token).ConfigureAwait(false);
            return stored is null ? new(TicketReconciliationStatus.Absent, "No stored ticket was found after a locking read. You may deliberately retry the same number.")
                : Matches(stored, actor, request)
                    ? new(TicketReconciliationStatus.Matching, stored.Deleted ? "Matching ticket is stored but deleted. Its number cannot be reused." : "A complete matching ticket is stored. Do not save it again.", stored.Receipt with { IsVerificationOnly = _externalTransaction is not null }, stored.Deleted)
                    : new(TicketReconciliationStatus.Conflict, "That number belongs to a ticket with different details. Do not overwrite it.", IsDeleted: stored.Deleted);
        }
        catch (Exception e) { return new(TicketReconciliationStatus.Unresolved, "The ticket outcome is still unknown. Do not retry saving yet.") { Diagnostic = e }; }
        finally
        {
            // Read-only transaction disposal rolls back/releases locks; never commits data.
            await DisposeOwnedAsync(tx, owned).ConfigureAwait(false);
        }
    }
}

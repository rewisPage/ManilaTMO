using System.Data;
using ManilaTMO.WinForms.Configuration;
using ManilaTMO.WinForms.Infrastructure;
using ManilaTMO.WinForms.Models;
using Microsoft.Data.SqlClient;

namespace ManilaTMO.WinForms.Data;

internal enum TicketUpdateStage { BeforeEligibility, AfterHeader, AfterRemoval, AfterCharge, BeforeCommit }
internal sealed class TicketUpdateHooks
{
    internal Func<TicketUpdateStage, SqlConnection, SqlTransaction, CancellationToken, Task>? AtStage { get; init; }
    internal Func<SqlTransaction, CancellationToken, Task>? Commit { get; init; }
    internal Func<SqlTransaction, string?, CancellationToken, Task>? Rollback { get; init; }
}

public sealed class SqlTicketUpdateRepository : ITicketUpdateRepository
{
    private readonly ConnectionSettingsProvider? _settings;
    private readonly SqlConnection? _connection;
    private readonly SqlTransaction? _transaction;
    private readonly TicketUpdateHooks? _hooks;
    private readonly IExceptionLogger? _logger;
    public SqlTicketUpdateRepository(ConnectionSettingsProvider settings, IExceptionLogger? logger = null)
        => (_settings, _logger) = (settings, logger);
    internal SqlTicketUpdateRepository(SqlConnection c, SqlTransaction tx, TicketUpdateHooks? hooks = null)
        => (_connection, _transaction, _hooks) = (c, tx, hooks);
    internal SqlTicketUpdateRepository(ConnectionSettingsProvider settings, TicketUpdateHooks hooks)
        => (_settings, _hooks) = (settings, hooks);
    private SqlConnection NewConnection() => new(new SqlConnectionStringBuilder(_settings!.ReadConnectionString())
        { Pooling = false, ConnectRetryCount = 0 }.ConnectionString);
    private static SqlCommand Command(string sql, SqlConnection c, SqlTransaction tx) => new(sql, c, tx) { CommandTimeout = 5 };
    private sealed class Rejected(TicketUpdateStatus status, string message) : Exception(message)
    { internal TicketUpdateResult Result => new(status, Message); }
    private static void Conflict(string message) => throw new Rejected(TicketUpdateStatus.Conflict, message);
    private static async Task Guard(SqlConnection c, SqlTransaction tx, AuthenticatedSession actor, CancellationToken token)
    {
        await using var cmd = Command("""
            SELECT COUNT(*) FROM dbo.UserAccounts u WITH(HOLDLOCK)
            JOIN dbo.AgencyPersonnel p WITH(HOLDLOCK) ON p.PersonnelID=u.PersonnelID
            WHERE u.UserAccountID=@account AND u.PersonnelID=@person AND u.IsActive=1 AND p.IsActive=1;
            """, c, tx);
        cmd.Parameters.Add("@account", SqlDbType.Int).Value = actor.UserAccountID;
        cmd.Parameters.Add("@person", SqlDbType.Int).Value = actor.PersonnelID;
        if ((int)(await cmd.ExecuteScalarAsync(token).ConfigureAwait(false))! != 1)
            throw new Rejected(TicketUpdateStatus.SessionEnded, "Your account or personnel is no longer active.");
    }
    public async Task<TicketUpdateResult> LoadAsync(AuthenticatedSession actor, int ticketID, CancellationToken token)
    {
        SqlConnection? owned = null; SqlTransaction? tx = null;
        try
        {
            var c = _connection ?? (owned = NewConnection());
            if (owned is not null) await owned.OpenAsync(token).ConfigureAwait(false);
            tx = _transaction ?? (SqlTransaction)await c.BeginTransactionAsync(IsolationLevel.Serializable, token).ConfigureAwait(false);
            await Guard(c, tx, actor, token).ConfigureAwait(false);
            var snapshot = await TicketSnapshotReader.Read(c, tx, ticketID, false, token).ConfigureAwait(false);
            return snapshot is null || snapshot.Header.IsDeleted ? new(TicketUpdateStatus.Conflict, "The ticket is missing or deleted. No change is allowed.")
                : new(TicketUpdateStatus.Success, "Ticket loaded.", snapshot with { IsVerificationOnly = _transaction is not null });
        }
        catch (Rejected e) { return e.Result; }
        catch (OperationCanceledException) { return new(TicketUpdateStatus.Cancelled, "Loading cancelled."); }
        catch (Exception e) { return new(TicketUpdateStatus.TechnicalFailure, "Could not read the ticket. Try again when the connection is available.") { Diagnostic = e }; }
        finally { await DisposeOwned(tx, owned).ConfigureAwait(false); }
    }
    private static async Task Eligible(SqlConnection c, SqlTransaction tx, AuthenticatedSession actor,
        TicketEditSnapshot original, TicketUpdateRequest request, CancellationToken token)
    {
        await Guard(c, tx, actor, token).ConfigureAwait(false);
        var f = request.Fields; var old = original.Header.Fields;
        foreach (var (table, key, id, prior) in new[] { ("Drivers", "DriverID", f.DriverID, old.DriverID),
            ("Vehicles", "VehicleID", f.VehicleID, old.VehicleID), ("TrafficEnforcers", "TrafficEnforcerID", f.TrafficEnforcerID, old.TrafficEnforcerID) })
        {
            await using var cmd = Command($"SELECT COUNT(*) FROM dbo.{table} WITH(HOLDLOCK) WHERE {key}=@id AND (@kept=1 OR IsActive=1);", c, tx);
            cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
            cmd.Parameters.Add("@kept", SqlDbType.Bit).Value = id == prior;
            if ((int)(await cmd.ExecuteScalarAsync(token).ConfigureAwait(false))! != 1) Conflict($"{key}: choose an active replacement; only the original reference may remain inactive.");
        }
        await using (var cmd = Command("SELECT COUNT(*) FROM dbo.GeographicLocations WITH(UPDLOCK,HOLDLOCK) WHERE GeographicLocationID=@id AND CityMunicipalityCode='1380600000';", c, tx))
        {
            cmd.Parameters.Add("@id", SqlDbType.Int).Value = f.GeographicLocationID;
            if ((int)(await cmd.ExecuteScalarAsync(token).ConfigureAwait(false))! != 1) Conflict("Select a City of Manila barangay.");
        }
        await using (var cmd = Command("SELECT CAST(CASE WHEN @incident<=DATEADD(hour,8,SYSUTCDATETIME()) THEN 1 ELSE 0 END AS int);", c, tx))
        {
            var p = cmd.Parameters.Add("@incident", SqlDbType.DateTime2); p.Scale = 0; p.Value = f.ViolationDateTime;
            if ((int)(await cmd.ExecuteScalarAsync(token).ConfigureAwait(false))! != 1) Conflict("Incident time must not be in the future.");
        }
        foreach (var charge in request.Charges.Where(x => !x.RetainedRowID.HasValue).OrderBy(x => x.ViolationID))
        {
            await using var cmd = Command("SELECT ViolationName,FineAmount FROM dbo.Violations WITH(HOLDLOCK) WHERE ViolationID=@id AND IsActive=1;", c, tx);
            cmd.Parameters.Add("@id", SqlDbType.Int).Value = charge.ViolationID;
            await using var r = await cmd.ExecuteReaderAsync(token).ConfigureAwait(false);
            if (!await r.ReadAsync(token).ConfigureAwait(false) || r.GetString(0) != charge.Name || r.GetDecimal(1) != charge.Fine)
                Conflict("A new charge is inactive or its name/fine changed. Reload the catalog and review its current price.");
        }
    }
    public async Task<TicketUpdateResult> UpdateAsync(AuthenticatedSession actor, TicketEditSnapshot original,
        TicketUpdateRequest request, Func<bool> authorizeCommit, CancellationToken token)
    {
        SqlConnection? owned = null; SqlTransaction? tx = null; bool began = false, dispatched = false;
        string savepoint = "P5B" + Guid.NewGuid().ToString("N")[..20];
        try
        {
            original = original.Freeze();
            var clean = TicketUpdateRules.Normalize(original, request, DateTimeOffset.UtcNow, out string error, prepared: true);
            if (clean is null) return new(TicketUpdateStatus.ValidationFailure, error);
            request = clean;
            var c = _connection ?? (owned = NewConnection());
            if (owned is not null) await owned.OpenAsync(token).ConfigureAwait(false);
            tx = _transaction ?? (SqlTransaction)await c.BeginTransactionAsync(token).ConfigureAwait(false);
            if (_transaction is not null) await tx.SaveAsync(savepoint, token).ConfigureAwait(false);
            began = true;
            await Stage(TicketUpdateStage.BeforeEligibility, c, tx, token).ConfigureAwait(false);
            await Guard(c, tx, actor, token).ConfigureAwait(false);
            var current = await TicketSnapshotReader.Read(c, tx, original.Header.TicketID, true, token).ConfigureAwait(false);
            if (current is null || current.Header.IsDeleted || !original.SameState(current)) Conflict("This ticket changed or was deleted. Reload and review your draft before saving.");
            await Eligible(c, tx, actor, original, request, token).ConfigureAwait(false);
            if (request.Desired(original).SameState(original))
            {
                if (!authorizeCommit()) throw new Rejected(TicketUpdateStatus.SessionEnded, "Your session ended.");
                return new(TicketUpdateStatus.NoChanges, "No changes to save.", current);
            }
            var desired = request.Desired(original);
            await using (var cmd = Command("""
                UPDATE dbo.Tickets SET DriverID=@driver,VehicleID=@vehicle,TrafficEnforcerID=@enforcer,
                    ViolationDateTime=@incident,GeographicLocationID=@geo,StreetLandmark=@street,
                    PlateConfiscated=@plate,Towed=@towed,Impounded=@impounded,Remarks=@remarks,PhotoRelativePath=@photo,
                    UpdatedAt=DATEADD(hour,8,SYSUTCDATETIME()) WHERE TicketID=@id AND IsDeleted=0;
                SELECT @@ROWCOUNT;
                """, c, tx))
            {
                var p = cmd.Parameters; var f = request.Fields;
                p.Add("@id", SqlDbType.Int).Value = original.Header.TicketID;
                p.Add("@driver", SqlDbType.Int).Value = f.DriverID; p.Add("@vehicle", SqlDbType.Int).Value = f.VehicleID;
                p.Add("@enforcer", SqlDbType.Int).Value = f.TrafficEnforcerID;
                var incident = p.Add("@incident", SqlDbType.DateTime2); incident.Scale = 0; incident.Value = f.ViolationDateTime;
                p.Add("@geo", SqlDbType.Int).Value = f.GeographicLocationID; p.Add("@street", SqlDbType.NVarChar, 200).Value = f.StreetLandmark;
                p.Add("@plate", SqlDbType.Bit).Value = f.PlateConfiscated; p.Add("@towed", SqlDbType.Bit).Value = f.Towed;
                p.Add("@impounded", SqlDbType.Bit).Value = f.Impounded; p.Add("@remarks", SqlDbType.NVarChar, 500).Value = (object?)f.Remarks ?? DBNull.Value;
                p.Add("@photo", SqlDbType.NVarChar, 500).Value = (object?)desired.Header.PhotoRelativePath ?? DBNull.Value;
                if ((int)(await cmd.ExecuteScalarAsync(token).ConfigureAwait(false))! != 1) Conflict("The ticket could not be updated.");
            }
            await Stage(TicketUpdateStage.AfterHeader, c, tx, token).ConfigureAwait(false);
            foreach (var removed in original.Charges.Where(o => !request.Charges.Any(n => n.RetainedRowID == o.TicketViolationID)))
            {
                await using var cmd = Command("DELETE dbo.TicketViolations WHERE TicketID=@id AND TicketViolationID=@row; SELECT @@ROWCOUNT;", c, tx);
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = original.Header.TicketID;
                cmd.Parameters.Add("@row", SqlDbType.Int).Value = removed.TicketViolationID;
                if ((int)(await cmd.ExecuteScalarAsync(token).ConfigureAwait(false))! != 1) Conflict("A charge changed. Reload the ticket.");
            }
            await Stage(TicketUpdateStage.AfterRemoval, c, tx, token).ConfigureAwait(false);
            foreach (var added in request.Charges.Where(n => !n.RetainedRowID.HasValue).OrderBy(n => n.ViolationID))
            {
                await using var cmd = Command("""
                    INSERT dbo.TicketViolations(TicketID,ViolationID,ViolationNameAtRecording,FineAmountAtRecording)
                    SELECT @id,ViolationID,ViolationName,FineAmount FROM dbo.Violations WITH(HOLDLOCK) WHERE ViolationID=@violation AND IsActive=1;
                    SELECT @@ROWCOUNT;
                    """, c, tx);
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = original.Header.TicketID;
                cmd.Parameters.Add("@violation", SqlDbType.Int).Value = added.ViolationID;
                if ((int)(await cmd.ExecuteScalarAsync(token).ConfigureAwait(false))! != 1) Conflict("A new charge could not be inserted.");
                await Stage(TicketUpdateStage.AfterCharge, c, tx, token).ConfigureAwait(false);
            }
            await Stage(TicketUpdateStage.BeforeCommit, c, tx, token).ConfigureAwait(false);
            await Eligible(c, tx, actor, original, request, token).ConfigureAwait(false);
            var saved = await TicketSnapshotReader.Read(c, tx, original.Header.TicketID, true, token).ConfigureAwait(false);
            if (saved is null || !request.Matches(original, saved)) Conflict("The complete updated ticket could not be verified.");
            token.ThrowIfCancellationRequested();
            if (!authorizeCommit()) throw new Rejected(TicketUpdateStatus.SessionEnded, "Your session ended before commit.");
            if (_transaction is not null) return new(TicketUpdateStatus.StagedForVerification,
                "Staged in a rollback-only test transaction; not committed.", saved! with { IsVerificationOnly = true });
            dispatched = true;
            if (_hooks?.Commit is { } commit) await commit(tx, token).ConfigureAwait(false);
            else await tx.CommitAsync(token).ConfigureAwait(false);
            return new(TicketUpdateStatus.Success, "Ticket changes saved.", saved);
        }
        catch (Exception e)
        {
            bool rolledBack = !began;
            if (began && tx is not null)
            {
                try
                {
                    using var cleanup = new CancellationTokenSource(TimeSpan.FromSeconds(5));
                    string? target = _transaction is not null ? savepoint : null;
                    if (_hooks?.Rollback is { } rollback) await rollback(tx, target, cleanup.Token).ConfigureAwait(false);
                    else if (target is not null) await tx.RollbackAsync(target, cleanup.Token).ConfigureAwait(false);
                    else await tx.RollbackAsync(cleanup.Token).ConfigureAwait(false);
                    rolledBack = true;
                }
                catch (Exception cleanup) { Log(cleanup); }
            }
            if ((dispatched || !rolledBack) && e is not SqlException { Number: 1205 })
                return new(TicketUpdateStatus.Uncertain, "Update could not be confirmed. Check the saved result before retrying.") { Diagnostic = e };
            if (e is Rejected rejected) return rejected.Result;
            if (e is OperationCanceledException) return new(TicketUpdateStatus.Cancelled, "Update cancelled; no changes saved.");
            if (e is SqlException { Number: 547 or 51102 or 2601 or 2627 })
                return new(TicketUpdateStatus.Conflict, "Database rules rejected these changes. Reload and review the selections; the update was rolled back.") { Diagnostic = e };
            return new(TicketUpdateStatus.TechnicalFailure, "Update failed and was rolled back. Review the connection and selections.") { Diagnostic = e };
        }
        finally { await DisposeOwned(tx, owned).ConfigureAwait(false); }
    }
    private Task Stage(TicketUpdateStage stage, SqlConnection c, SqlTransaction tx, CancellationToken token)
        => _hooks?.AtStage?.Invoke(stage, c, tx, token) ?? Task.CompletedTask;
    private void Log(Exception e) { try { _logger?.TryLog(e, "Ticket update transaction"); } catch { } }
    private async Task DisposeOwned(SqlTransaction? tx, SqlConnection? connection)
    {
        if (_transaction is null && tx is not null) try { await tx.DisposeAsync().ConfigureAwait(false); } catch (Exception e) { Log(e); }
        if (connection is not null) try { await connection.DisposeAsync().ConfigureAwait(false); } catch (Exception e) { Log(e); }
    }
}

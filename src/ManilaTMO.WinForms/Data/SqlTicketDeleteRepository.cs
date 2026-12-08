using System.Data;
using ManilaTMO.WinForms.Configuration;
using ManilaTMO.WinForms.Infrastructure;
using ManilaTMO.WinForms.Models;
using ManilaTMO.WinForms.Services;
using Microsoft.Data.SqlClient;

namespace ManilaTMO.WinForms.Data;

internal enum TicketDeleteStage { BeforeEligibility, AfterMetadata, BeforeCommit }
internal sealed class TicketDeleteHooks
{
    internal Func<TicketDeleteStage, SqlConnection, SqlTransaction, CancellationToken, Task>? AtStage { get; init; }
    internal Func<SqlTransaction, CancellationToken, Task>? Commit { get; init; }
    internal Func<SqlTransaction, string?, CancellationToken, Task>? Rollback { get; init; }
}
internal sealed class SqlTicketDeleteRepository : ITicketDeleteRepository
{
    private readonly ConnectionSettingsProvider? _settings;
    private readonly SqlConnection? _connection;
    private readonly SqlTransaction? _transaction;
    private readonly TicketDeleteHooks? _hooks;
    private readonly IExceptionLogger? _logger;
    internal SqlTicketDeleteRepository(ConnectionSettingsProvider settings, IExceptionLogger? logger = null, TicketDeleteHooks? hooks = null)
        => (_settings, _logger, _hooks) = (settings, logger, hooks);
    internal SqlTicketDeleteRepository(SqlConnection c, SqlTransaction tx, TicketDeleteHooks? hooks = null)
        => (_connection, _transaction, _hooks) = (c, tx, hooks);
    private SqlConnection NewConnection() => new(new SqlConnectionStringBuilder(_settings!.ReadConnectionString())
        { Pooling = false, ConnectRetryCount = 0 }.ConnectionString);
    private static SqlCommand Command(string sql, SqlConnection c, SqlTransaction tx) => new(sql, c, tx) { CommandTimeout = 5 };
    private sealed class Rejected(TicketDeleteStatus status, string message) : Exception(message)
    { internal TicketDeleteResult Result => new(status, Message); }
    private static async Task Guard(SqlConnection c, SqlTransaction tx, AuthenticatedSession actor,
        TicketPasswordConfirmationService.Permit? permit, CancellationToken token)
    {
        await using var cmd = Command("""
            SELECT u.PasswordHash FROM dbo.UserAccounts u WITH(HOLDLOCK)
            JOIN dbo.AgencyPersonnel p WITH(HOLDLOCK) ON p.PersonnelID=u.PersonnelID
            WHERE u.UserAccountID=@account AND u.PersonnelID=@person AND u.IsActive=1 AND p.IsActive=1;
            """, c, tx);
        cmd.Parameters.Add("@account", SqlDbType.Int).Value = actor.UserAccountID;
        cmd.Parameters.Add("@person", SqlDbType.Int).Value = actor.PersonnelID;
        var hash = await cmd.ExecuteScalarAsync(token).ConfigureAwait(false) as string;
        if (hash is null) throw new Rejected(TicketDeleteStatus.SessionEnded, "Your account or personnel is no longer active.");
        if (permit is not null && !permit.MatchesHash(hash))
            throw new Rejected(TicketDeleteStatus.Expired, "Your credentials changed. Review the ticket and enter your current password again.");
    }
    public async Task<TicketDeleteResult> LoadAsync(AuthenticatedSession actor, int ticketID, CancellationToken token)
    {
        SqlConnection? owned = null; SqlTransaction? tx = null;
        try
        {
            var c = _connection ?? (owned = NewConnection());
            if (owned is not null) await c.OpenAsync(token).ConfigureAwait(false);
            tx = _transaction ?? (SqlTransaction)await c.BeginTransactionAsync(IsolationLevel.Serializable, token).ConfigureAwait(false);
            await Guard(c, tx, actor, null, token).ConfigureAwait(false);
            var s = await TicketSnapshotReader.Read(c, tx, ticketID, false, token).ConfigureAwait(false);
            return s is null ? new(TicketDeleteStatus.Conflict, "Ticket is unavailable.")
                : new(TicketDeleteStatus.Loaded, "Ticket loaded.", s with { IsVerificationOnly = _transaction is not null });
        }
        catch (Rejected e) { return e.Result; }
        catch (OperationCanceledException) { return new(TicketDeleteStatus.Cancelled, "Loading cancelled."); }
        catch (Exception e) { Log(e); return new(TicketDeleteStatus.TechnicalFailure, "Could not read the ticket. Check the connection."); }
        finally { await DisposeOwned(tx, owned).ConfigureAwait(false); }
    }
    public async Task<TicketDeleteResult> DeleteAsync(AuthenticatedSession actor, TicketEditSnapshot original,
        TicketPasswordConfirmationService.Permit permit, Func<bool> authorizeCommit, CancellationToken token)
    {
        SqlConnection? owned = null; SqlTransaction? tx = null; bool began = false, dispatched = false;
        TicketEditSnapshot? receipt = null;
        string savepoint = "P5C" + Guid.NewGuid().ToString("N")[..20];
        try
        {
            original = original.Freeze();
            if (!permit.Consume(actor, original)) return new(TicketDeleteStatus.Expired, "Review the ticket and confirm with your password again.");
            if (original.Header.IsDeleted) return new(TicketDeleteStatus.AlreadyDeleted, "Ticket was already deleted.", original);
            var c = _connection ?? (owned = NewConnection());
            if (owned is not null) await c.OpenAsync(token).ConfigureAwait(false);
            tx = _transaction ?? (SqlTransaction)await c.BeginTransactionAsync(token).ConfigureAwait(false);
            if (_transaction is not null) await tx.SaveAsync(savepoint, token).ConfigureAwait(false);
            began = true;
            await Stage(TicketDeleteStage.BeforeEligibility, c, tx, token).ConfigureAwait(false);
            await Guard(c, tx, actor, permit, token).ConfigureAwait(false);
            var current = await TicketSnapshotReader.Read(c, tx, original.Header.TicketID, true, token).ConfigureAwait(false);
            if (current is null) throw new Rejected(TicketDeleteStatus.Conflict, "Ticket is unavailable.");
            if (current.Header.IsDeleted) throw new Rejected(TicketDeleteStatus.AlreadyDeleted, "Ticket was already deleted; its original attribution is preserved.");
            if (!original.SameState(current)) throw new Rejected(TicketDeleteStatus.Conflict, "Ticket changed. Reload and review it before confirming again.");
            token.ThrowIfCancellationRequested();
            if (!permit.Fresh) throw new Rejected(TicketDeleteStatus.Expired, "Password confirmation expired. Review and confirm again.");
            if (!authorizeCommit()) throw new Rejected(TicketDeleteStatus.SessionEnded, "Your session ended before deletion.");
            await using (var cmd = Command("""
                UPDATE dbo.Tickets SET IsDeleted=1,DeletedAt=DATEADD(hour,8,SYSUTCDATETIME()),DeletedByPersonnelID=@actor
                WHERE TicketID=@id AND IsDeleted=0; SELECT @@ROWCOUNT;
                """, c, tx))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = original.Header.TicketID;
                cmd.Parameters.Add("@actor", SqlDbType.Int).Value = actor.PersonnelID;
                if (Convert.ToInt32(await cmd.ExecuteScalarAsync(token).ConfigureAwait(false)) != 1)
                    throw new Rejected(TicketDeleteStatus.Conflict, "Ticket changed before deletion.");
            }
            await Stage(TicketDeleteStage.AfterMetadata, c, tx, token).ConfigureAwait(false);
            receipt = await TicketSnapshotReader.Read(c, tx, original.Header.TicketID, true, token).ConfigureAwait(false);
            if (receipt is null || !TicketDeletionState.Preserved(original, receipt) || receipt.Header.DeletedByPersonnelID != actor.PersonnelID)
                throw new Rejected(TicketDeleteStatus.Conflict, "Deletion could not be verified; changes were rolled back.");
            await Stage(TicketDeleteStage.BeforeCommit, c, tx, token).ConfigureAwait(false);
            await Guard(c, tx, actor, permit, token).ConfigureAwait(false);
            token.ThrowIfCancellationRequested();
            if (!permit.Fresh) throw new Rejected(TicketDeleteStatus.Expired, "Confirmation expired before commit. Nothing was deleted.");
            if (!authorizeCommit()) throw new Rejected(TicketDeleteStatus.SessionEnded, "Your session ended before commit.");
            if (_transaction is not null) return new(TicketDeleteStatus.StagedForVerification,
                "Staged in a rollback-only test transaction; not committed.", receipt with { IsVerificationOnly = true });
            dispatched = true;
            // Commit admission is the cancellation boundary. A lost acknowledgement must be reconciled.
            if (_hooks?.Commit is { } commit) await commit(tx, CancellationToken.None).ConfigureAwait(false);
            else await tx.CommitAsync(CancellationToken.None).ConfigureAwait(false);
            return new(TicketDeleteStatus.Committed, "Ticket deleted. Historical records and photos are retained.", receipt);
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
            if (e is not Rejected && e is not OperationCanceledException) Log(e);
            if ((dispatched || !rolledBack) && e is not SqlException { Number: 1205 })
                return new(TicketDeleteStatus.Uncertain, "Deletion could not be confirmed. Check Result before any new attempt.", receipt);
            if (e is Rejected rejected) return rejected.Result;
            if (e is OperationCanceledException) return new(TicketDeleteStatus.Cancelled, "Cancelled before commit; nothing was deleted.");
            return new(TicketDeleteStatus.TechnicalFailure, "Deletion failed and was rolled back. Review the connection before trying again.");
        }
        finally { await DisposeOwned(tx, owned).ConfigureAwait(false); }
    }
    private Task Stage(TicketDeleteStage stage, SqlConnection c, SqlTransaction tx, CancellationToken token)
        => _hooks?.AtStage?.Invoke(stage, c, tx, token) ?? Task.CompletedTask;
    private void Log(Exception e) { try { _logger?.TryLog(e, "Ticket deletion transaction"); } catch { } }
    private async Task DisposeOwned(SqlTransaction? tx, SqlConnection? c)
    {
        if (_transaction is null && tx is not null) try { await tx.DisposeAsync().ConfigureAwait(false); } catch (Exception e) { Log(e); }
        if (c is not null) try { await c.DisposeAsync().ConfigureAwait(false); } catch (Exception e) { Log(e); }
    }
}

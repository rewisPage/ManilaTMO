using System.Data;
using ManilaTMO.WinForms.Configuration;
using ManilaTMO.WinForms.Data;
using ManilaTMO.WinForms.Infrastructure;
using ManilaTMO.WinForms.Models;
using ManilaTMO.WinForms.Services;
using Microsoft.Data.SqlClient;
using static ManilaTMO.SmokeTests.AuthenticationTests;
using static ManilaTMO.SmokeTests.AuthenticationSqlTests;
using static ManilaTMO.SmokeTests.DriverSqlTests;

namespace ManilaTMO.SmokeTests;

// Separate execution approval is required. Never called by the regression runner.
internal static class TicketCommitSqlTests
{
    private const string Target = "ManilaTMO_P4A_CommitVerification";
    private const string ConnectionString = "Server=.\\SQLEXPRESS;Database=" + Target + ";Integrated Security=True;Encrypt=True;TrustServerCertificate=True;Connect Timeout=5;ConnectRetryCount=0;Pooling=False";
    private static async Task<SqlConnection> OpenIsolatedAsync()
    {
        var c = new SqlConnection(ConnectionString);
        try { await c.OpenAsync(); await AssertDatabaseAsync(c, Target); return c; }
        catch { await c.DisposeAsync(); throw; }
    }
    private static async Task VerifyIsolatedSchemaAsync(SqlConnection c, string root)
    {
        await AssertDatabaseAsync(c, Target);
        string sql = string.Join("\n", new[] { "expected_schema.sql", "expected_indexes_and_guards.sql", "assert_schema.sql" }
            .Select(name => File.ReadAllText(Path.Combine(root, "database", "verification", name))));
        const string originalTargets = "N'ManilaTMO', N'ManilaTMO_P1A_Verification'";
        Require(sql.Contains(originalTargets, StringComparison.Ordinal));
        // Only the fixed execution target differs. Every schema/guard assertion stays intact.
        sql = sql.Replace(originalTargets, "N'" + Target + "'", StringComparison.Ordinal)
            .Replace("$(SchemaStage)", "COMPLETE", StringComparison.Ordinal);
        await using var command = new SqlCommand(sql, c) { CommandTimeout = 60 };
        await command.ExecuteNonQueryAsync();
    }
    internal static async Task RunAsync(Suite suite, string root)
    {
        await using var app = await OpenAsync("ManilaTMO"); await using var scratch = await OpenAsync("ManilaTMO_P1A_Verification");
        var appBefore = await FingerprintAllAsync(app); var scratchBefore = await FingerprintAllAsync(scratch);
        await using var control = await OpenIsolatedAsync(); await VerifyIsolatedSchemaAsync(control, root);
        string settingsPath = Path.Combine(suite.Directory, "isolated.json"); WriteSettings(settingsPath, ConnectionString);
        var settings = new ConnectionSettingsProvider(settingsPath); var logger = new FileExceptionLogger(Path.Combine(suite.Directory, "logs"));
        TicketService Service(TicketSqlTests.Fixture f, TicketRepositoryHooks? hooks = null)
            => new(hooks is null ? new SqlTicketRepository(settings, logger) : new SqlTicketRepository(settings, hooks),
                PersonnelTests.Session(f.Actor.PersonnelID, f.Actor.UserAccountID), logger);
        async Task<TicketSqlTests.Fixture> Fixture()
        {
            await AssertDatabaseAsync(control, Target);
            await using var tx = (SqlTransaction)await control.BeginTransactionAsync();
            try { var f = await TicketSqlTests.SeedAsync(control, tx); await tx.CommitAsync(); return f; }
            catch { if (tx.Connection is not null) await tx.RollbackAsync(); throw; }
        }
        async Task<int> Count(string number)
        {
            await using var c = await OpenIsolatedAsync();
            await using var command = new SqlCommand("SELECT COUNT(*) FROM dbo.Tickets WHERE TicketNumber=@number;", c);
            command.Parameters.Add("@number", SqlDbType.VarChar, 40).Value = number;
            return (int)(await command.ExecuteScalarAsync())!;
        }
        try
        {
            await suite.Check("Production COMMIT persists one header and two exact snapshots across fresh connections", async () =>
            {
                var f = await Fixture(); using var service = Service(f); var saved = await service.CreateAsync(f.Request);
                Require(saved.Success && saved.Receipt!.TotalFine == 69.12m && await Count(f.Request.TicketNumber) == 1);
                using var fresh = Service(f); var result = await fresh.ReconcileAsync(f.Request);
                Require(result.Status == TicketReconciliationStatus.Matching && result.Receipt!.Charges.Count == 2);
            });
            await suite.Check("Production rollback after first charge leaves no stored ticket", async () =>
            {
                var f = await Fixture(); using var service = Service(f, new() {
                    AtStage = (stage, _, _, _) => stage == TicketWriteStage.AfterCharge ? throw new IOException("Injected after charge") : Task.CompletedTask });
                Require((await service.CreateAsync(f.Request)).Status == TicketSaveStatus.TechnicalFailure && await Count(f.Request.TicketNumber) == 0);
            });
            await suite.Check("Concurrent duplicate submissions commit exactly one complete ticket", async () =>
            {
                var f = await Fixture(); using var a = Service(f); using var b = Service(f);
                var results = await Task.WhenAll(a.CreateAsync(f.Request), b.CreateAsync(f.Request));
                Require(results.Count(x => x.Success) == 1 && results.Count(x => x.Status == TicketSaveStatus.Conflict) == 1 && await Count(f.Request.TicketNumber) == 1);
                Require((await a.ReconcileAsync(f.Request)).Status == TicketReconciliationStatus.Matching);
            });
            await suite.Check("Committed deactivation before save rejects the fixture vehicle", async () =>
            {
                var f = await Fixture(); await using var change = new SqlCommand("UPDATE dbo.Vehicles SET IsActive=0 WHERE VehicleID=@id;", control);
                change.Parameters.Add("@id", SqlDbType.Int).Value = f.Request.VehicleID; await change.ExecuteNonQueryAsync();
                using var service = Service(f); Require((await service.CreateAsync(f.Request)).Status == TicketSaveStatus.Conflict && await Count(f.Request.TicketNumber) == 0);
            });
            foreach (string table in new[] { "Vehicles", "Violations", "UserAccounts" })
                await suite.Check("Transaction holds " + table + " eligibility/snapshot lock until commit", async () =>
                {
                    var f = await Fixture(); var held = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
                    var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
                    using var service = Service(f, new() { AtStage = async (stage, _, _, token) => {
                        if (stage == TicketWriteStage.AfterHeader) { held.TrySetResult(); await release.Task.WaitAsync(token); } } });
                    var save = service.CreateAsync(f.Request);
                    try
                    {
                        await held.Task.WaitAsync(TimeSpan.FromSeconds(10));
                        await using var contender = await OpenIsolatedAsync();
                        var (key, id) = table switch { "Vehicles" => ("VehicleID", f.Request.VehicleID),
                            "Violations" => ("ViolationID", f.Request.Charges[0].ViolationID), _ => ("UserAccountID", f.Actor.UserAccountID) };
                        await using var command = new SqlCommand($"UPDATE dbo.{table} SET IsActive=0 WHERE {key}=@id;", contender) { CommandTimeout = 1 };
                        command.Parameters.Add("@id", SqlDbType.Int).Value = id;
                        bool blocked = false;
                        try { await command.ExecuteNonQueryAsync(); } catch (SqlException e) when (e.Number == -2) { blocked = true; }
                        Require(blocked);
                    }
                    finally { release.TrySetResult(); await save; }
                    Require((await save).Success);
                });
            await suite.Check("Reconciliation cannot report absence while another transaction holds the inserted header", async () =>
            {
                var f = await Fixture(); var held = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
                var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
                using var saving = Service(f, new() { AtStage = async (stage, _, _, token) => {
                    if (stage == TicketWriteStage.AfterHeader) { held.TrySetResult(); await release.Task.WaitAsync(token); } } });
                var save = saving.CreateAsync(f.Request);
                try
                {
                    await held.Task.WaitAsync(TimeSpan.FromSeconds(10)); using var checking = Service(f);
                    Require((await checking.ReconcileAsync(f.Request)).Status == TicketReconciliationStatus.Unresolved);
                }
                finally { release.TrySetResult(); await save; }
                Require((await save).Success && (await saving.ReconcileAsync(f.Request)).Status == TicketReconciliationStatus.Matching);
            });
            await suite.Check("Simulated lost commit acknowledgement reconciles actual persisted data without retry", async () =>
            {
                var f = await Fixture(); using var service = Service(f, new() { Commit = async (tx, token) => {
                    await tx.CommitAsync(token); throw new IOException("Simulated lost acknowledgement after server commit"); } });
                Require((await service.CreateAsync(f.Request)).Status == TicketSaveStatus.Uncertain);
                Require((await service.CreateAsync(f.Request)).Status == TicketSaveStatus.Uncertain && await Count(f.Request.TicketNumber) == 1);
                Require((await service.ReconcileAsync(f.Request)).Status == TicketReconciliationStatus.Matching && !service.RequiresReconciliation);
            });
            await suite.Check("Real deadlock victim rolls back rather than reporting a committed ticket", async () =>
            {
                var f = await Fixture(); var other = await Fixture();
                await using var blocker = await OpenIsolatedAsync(); await using var blockerTx = (SqlTransaction)await blocker.BeginTransactionAsync();
                await TicketSqlTests.ScalarAsync(blocker, blockerTx, "UPDATE dbo.Vehicles SET VehicleColor=VehicleColor WHERE VehicleID=@id; SELECT 1;", other.Request.VehicleID);
                var header = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
                using var service = Service(f, new() { AtStage = async (stage, c, tx, token) => {
                    if (stage == TicketWriteStage.BeforeEligibility)
                    { await using var low = new SqlCommand("SET DEADLOCK_PRIORITY LOW;", c, tx); await low.ExecuteNonQueryAsync(token); }
                    if (stage == TicketWriteStage.AfterHeader)
                    {
                        header.TrySetResult();
                        await using var wait = new SqlCommand("SELECT VehicleID FROM dbo.Vehicles WITH(HOLDLOCK) WHERE VehicleID=@id;", c, tx) { CommandTimeout = 20 };
                        wait.Parameters.Add("@id", SqlDbType.Int).Value = other.Request.VehicleID; await wait.ExecuteScalarAsync(token);
                    }
                }});
                var save = service.CreateAsync(f.Request);
                try
                {
                    await header.Task.WaitAsync(TimeSpan.FromSeconds(10));
                    await using var cycle = new SqlCommand("UPDATE dbo.Vehicles SET VehicleColor=VehicleColor WHERE VehicleID=@id;", blocker, blockerTx) { CommandTimeout = 20 };
                    cycle.Parameters.Add("@id", SqlDbType.Int).Value = f.Request.VehicleID; await cycle.ExecuteNonQueryAsync();
                }
                finally { if (blockerTx.Connection is not null) await blockerTx.RollbackAsync(); await save; }
                Require((await save).Status == TicketSaveStatus.TechnicalFailure && await Count(f.Request.TicketNumber) == 0);
            });
        }
        finally
        {
            await suite.Check("Isolated execution preserved all application and original scratch values", async () =>
                Require(appBefore.SequenceEqual(await FingerprintAllAsync(app)) && scratchBefore.SequenceEqual(await FingerprintAllAsync(scratch))));
        }
    }
}

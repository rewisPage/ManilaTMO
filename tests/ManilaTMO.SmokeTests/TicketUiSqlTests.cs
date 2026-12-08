using System.Data;
using ManilaTMO.WinForms.Configuration;
using ManilaTMO.WinForms.Data;
using ManilaTMO.WinForms.Forms;
using ManilaTMO.WinForms.Infrastructure;
using ManilaTMO.WinForms.Models;
using ManilaTMO.WinForms.Services;
using Microsoft.Data.SqlClient;
using static ManilaTMO.SmokeTests.AuthenticationTests;
using static ManilaTMO.SmokeTests.AuthenticationSqlTests;
using static ManilaTMO.SmokeTests.DriverSqlTests;
using static ManilaTMO.SmokeTests.TicketUiTests;

namespace ManilaTMO.SmokeTests;

internal static class TicketUiSqlTests
{
    private const string Isolated = "ManilaTMO_P4A_CommitVerification";
    internal static async Task RunAsync(Suite suite, string root, bool readOnly, bool commit)
    {
        await using var app = await OpenAsync("ManilaTMO");
        await using var scratch = await OpenAsync("ManilaTMO_P1A_Verification");
        await VerifySchemaAsync(app, root); await VerifySchemaAsync(scratch, root);
        byte[] appBefore = await FingerprintAllAsync(app), scratchBefore = await FingerprintAllAsync(scratch);
        try
        {
            if (readOnly) await ReadOnlyAsync(suite, app);
            else if (commit) await CommitAsync(suite, root);
            else
            {
                await AssertDatabaseAsync(scratch, "ManilaTMO_P1A_Verification");
                var keys = await KeysAsync(scratch);
                await using var tx = (SqlTransaction)await scratch.BeginTransactionAsync();
                try
                {
                    var fixture = await TicketSqlTests.SeedAsync(scratch, tx);
                    var logger = new FileExceptionLogger(Path.Combine(suite.Directory, "logs"));
                    TicketService Service() => new(new SqlTicketRepository(scratch, tx), new SqlDriverRepository(scratch, tx),
                        new SqlVehicleRepository(scratch, tx), new SqlTrafficEnforcerRepository(scratch, tx), new SqlViolationRepository(scratch, tx),
                        new SqlPersonnelRepository(scratch, tx), PersonnelTests.Session(fixture.Actor.PersonnelID, fixture.Actor.UserAccountID), logger);
                    await suite.Check("Catalog change after UI review rejects save and preserves reviewed fine", async () =>
                    {
                        var probe = new ProbeService(Service()); using var form = new TicketEditForm(probe); form.Show();
                        await FillFixtureAsync(form, probe, fixture);
                        await TicketSqlTests.ScalarAsync(scratch, tx, "UPDATE dbo.Violations SET FineAmount=99.00 WHERE ViolationID=@id; SELECT 1;", fixture.Request.Charges[0].ViolationID);
                        Click(form, "saveButton"); await Until(() => probe.Result is not null && C<Button>(form, "cancelButton").Enabled);
                        Require(probe.Result!.Status == TicketSaveStatus.Conflict && C<Label>(form, "totalLabel").Text.Contains("69.12"));
                        Require(await TicketSqlTests.ScalarAsync(scratch, tx, "SELECT COUNT(*) FROM dbo.Tickets WHERE TicketNumber=@number;", number: fixture.Request.TicketNumber) == 0);
                        // Only this newly created fixture is restored, inside the outer rollback transaction.
                        await TicketSqlTests.ScalarAsync(scratch, tx, "UPDATE dbo.Violations SET FineAmount=12.34 WHERE ViolationID=@id; SELECT 1;", fixture.Request.Charges[0].ViolationID);
                    });
                    await SaveChecksAsync(suite, Service, fixture, false, async () =>
                        await TicketSqlTests.ScalarAsync(scratch, tx, "SELECT COUNT(*) FROM dbo.Tickets WHERE TicketNumber=@number;", number: fixture.Request.TicketNumber));
                    await suite.Check("UI transaction retains exact original rows before rollback", async () => Require(scratchBefore.SequenceEqual(await FingerprintAllAsync(scratch, tx, keys))));
                }
                finally { if (tx.Connection is not null) await tx.RollbackAsync(); }
            }
        }
        finally
        {
            await suite.Check("Application all-table fingerprints unchanged", async () => Require(appBefore.SequenceEqual(await FingerprintAllAsync(app))));
            await suite.Check("Scratch all-table fingerprints unchanged after rollback/read-only checks", async () => Require(scratchBefore.SequenceEqual(await FingerprintAllAsync(scratch))));
        }
    }

    private static async Task ReadOnlyAsync(Suite suite, SqlConnection app)
    {
        int person, account;
        await using (var cmd = new SqlCommand("SELECT TOP(1) u.PersonnelID,u.UserAccountID FROM dbo.UserAccounts u JOIN dbo.AgencyPersonnel p ON p.PersonnelID=u.PersonnelID WHERE u.IsActive=1 AND p.IsActive=1 ORDER BY u.UserAccountID;", app))
        { await using var reader = await cmd.ExecuteReaderAsync(); Require(await reader.ReadAsync()); person = reader.GetInt32(0); account = reader.GetInt32(1); }
        string path = Path.Combine(suite.Directory, "readonly.json"); WriteSettings(path, app.ConnectionString);
        var session = PersonnelTests.Session(person, account);
        using var f = new TicketEditForm(new TicketService(new(path), session, new FileExceptionLogger(Path.Combine(suite.Directory, "logs")))); f.Show();
        await Ready(f);
        await suite.Check("SQL-bound active driver/vehicle/enforcer and owner detail are visible", async () =>
        {
            await Fill(f);
            Require(((DriverRecord)C<ComboBox>(f, "driverComboBox").SelectedItem!).IsActive);
            var vehicle = (VehicleRecord)C<ComboBox>(f, "vehicleComboBox").SelectedItem!;
            Require(vehicle.IsActive && C<Label>(f, "vehicleDetailsLabel").Text.Contains(vehicle.OwnerName) && C<Label>(f, "vehicleDetailsLabel").Text.Contains(vehicle.OwnerLicenseNumber));
            Require(((TrafficEnforcerRecord)C<ComboBox>(f, "enforcerComboBox").SelectedItem!).IsActive);
            Require(C<ComboBox>(f, "barangayComboBox").Items.Count == 897);
        });
        await suite.Check("UI paging reaches all 52 SQL definitions with populated cells and excludes inactive demos", async () =>
        {
            Tab(f, 2); var grid = C<DataGridView>(f, "catalogGrid"); Require(grid.Rows.Count == 50); GridChecks.AssertBoundValues(grid);
            var ids = grid.Rows.Cast<DataGridViewRow>().Select(x => ((ViolationRecord)x.DataBoundItem).ViolationID).ToHashSet();
            AddRow(f, 0); Click(f, "nextPageButton"); await Until(() => C<Label>(f, "pageLabel").Text.StartsWith("Page 2"));
            Require(grid.Rows.Count == 2); GridChecks.AssertBoundValues(grid);
            foreach (DataGridViewRow row in grid.Rows) { var v = (ViolationRecord)row.DataBoundItem; Require(v.IsActive); ids.Add(v.ViolationID); }
            Require(ids.Count == 52); AddRow(f, 1); GridChecks.AssertBoundValues(C<DataGridView>(f, "chargesGrid"));
            Capture(f, suite.Directory, "live-catalog-page-two");
            C<TextBox>(f, "catalogTextBox").Text = "DEMO-V"; Click(f, "catalogSearchButton");
            await Until(() => C<Button>(f, "catalogSearchButton").Enabled); Require(grid.Rows.Count == 0 && C<DataGridView>(f, "chargesGrid").Rows.Count == 2);
        });
        await suite.Check("SQL UI logout disposes without saving the draft", async () => { session.Clear(); await Until(() => f.IsDisposed); });
    }

    private static async Task SaveChecksAsync(Suite suite, Func<TicketService> serviceFactory, TicketSqlTests.Fixture fixture,
        bool committed, Func<Task<int>> count)
    {
        TicketCreateRequest? submitted = null;
        await suite.Check(committed ? "Actual UI Save commits once despite repeated clicks; receipt is confirmed" : "Actual UI Save stages correct header/charges once; never claims durable success", async () =>
        {
            var probe = new ProbeService(serviceFactory()); using var f = new TicketEditForm(probe); f.Show();
            await FillFixtureAsync(f, probe, fixture);
            Click(f, "saveButton"); Click(f, "saveButton");
            await Until(() => probe.Result is not null && C<Button>(f, "cancelButton").Enabled);
            Require(probe.Writes == 1 && probe.Result!.Status == (committed ? TicketSaveStatus.Success : TicketSaveStatus.StagedForVerification));
            Require(probe.Result!.Receipt!.TotalFine == 69.12m && probe.Result.Receipt.Charges.Count == 2 && await count() == 1);
            Require((C<Button>(f, "cancelButton").Text == "&Close") == committed);
            submitted = probe.Submitted;
            Require(submitted is not null && submitted.DriverID != fixture.OwnerID && submitted.TicketNumber == fixture.Request.TicketNumber);
            // Reconciliation compares every header field and snapshot, not just counts.
            Require((await probe.Inner.ReconcileAsync(submitted!)).Status == TicketReconciliationStatus.Matching);
            Capture(f, suite.Directory, committed ? "sql-committed-receipt" : "sql-rollback-staged");
        });
        await suite.Check("Second UI submission of the same physical number is rejected and retains input", async () =>
        {
            var probe = new ProbeService(serviceFactory()); using var f = new TicketEditForm(probe); f.Show();
            await FillFixtureAsync(f, probe, fixture); Click(f, "saveButton");
            await Until(() => probe.Result is not null && C<Button>(f, "cancelButton").Enabled);
            Require(probe.Result!.Status == TicketSaveStatus.Conflict && await count() == 1 && C<TextBox>(f, "ticketNumberTextBox").Text == fixture.Request.TicketNumber);
            Tab(f, 4); Require(!C<Button>(f, "saveButton").Enabled);
        });
        if (committed)
            await suite.Check("Fresh production service/connection finds the full committed UI request", async () =>
            {
                Require(submitted is not null); using var fresh = serviceFactory();
                var result = await fresh.ReconcileAsync(submitted!);
                Require(result.Status == TicketReconciliationStatus.Matching && result.Receipt!.TotalFine == 69.12m && result.Receipt.Charges.Count == 2);
            });
    }

    private static async Task FillFixtureAsync(TicketEditForm form, ProbeService probe, TicketSqlTests.Fixture fixture)
    {
        await Ready(form);
        var drivers = (await probe.FindDriversAsync("")).Value!;
        var vehicles = (await probe.FindVehiclesAsync("")).Value!;
        var enforcers = (await probe.FindEnforcersAsync("", "")).Value!;
        await Fill(form, drivers.Single(x => x.DriverID == fixture.Request.DriverID).LicenseNumber,
            vehicles.Single(x => x.VehicleID == fixture.Request.VehicleID).PlateNumber,
            enforcers.Single(x => x.TrafficEnforcerID == fixture.Request.TrafficEnforcerID).BadgeNumber, fixture.Request.TicketNumber);
        var barangays = C<ComboBox>(form, "barangayComboBox");
        barangays.SelectedItem = barangays.Items.Cast<GeographicOption>().Single(x => x.Code == fixture.Request.GeographicLocationID.ToString());
        Tab(form, 2);
        // Fixture names are unique through the associated generated code prefix.
        var catalog = (await probe.FindViolationsAsync("")).Value!;
        ViolationRecord? first = catalog.Rows.FirstOrDefault(x => x.ViolationID == fixture.Request.Charges[0].ViolationID);
        for (int p = 2; first is null && p <= catalog.Pages; p++)
            first = (await probe.FindViolationsAsync("", p)).Value!.Rows.FirstOrDefault(x => x.ViolationID == fixture.Request.Charges[0].ViolationID);
        Require(first is not null);
        C<TextBox>(form, "catalogTextBox").Text = first!.ViolationCode[..^1]; Click(form, "catalogSearchButton");
        await Until(() => C<Button>(form, "catalogSearchButton").Enabled);
        Require(C<DataGridView>(form, "catalogGrid").Rows.Count == 2); AddRow(form, 0); AddRow(form, 1); Tab(form, 4);
        Require(C<Button>(form, "saveButton").Enabled);
    }

    private static async Task<Dictionary<string, int>> KeysAsync(SqlConnection c)
    {
        var keys = new Dictionary<string, int>();
        foreach (var (table, key) in Tables)
        { await using var cmd = new SqlCommand($"SELECT COALESCE(MAX({key}),0) FROM dbo.{table};", c); keys[table] = Convert.ToInt32(await cmd.ExecuteScalarAsync()); }
        return keys;
    }

    // Compiled/prepared only until the owner separately approves this package.
    private static async Task CommitAsync(Suite suite, string root)
    {
        const string connection = "Server=.\\SQLEXPRESS;Database=" + Isolated + ";Integrated Security=True;Encrypt=True;TrustServerCertificate=True;Connect Timeout=5;ConnectRetryCount=0;Pooling=False";
        await using var control = new SqlConnection(connection); await control.OpenAsync(); await AssertDatabaseAsync(control, Isolated);
        string sql = string.Join("\n", new[] { "expected_schema.sql", "expected_indexes_and_guards.sql", "assert_schema.sql" }.Select(name => File.ReadAllText(Path.Combine(root, "database", "verification", name))));
        const string originalTargets = "N'ManilaTMO', N'ManilaTMO_P1A_Verification'";
        Require(sql.Contains(originalTargets, StringComparison.Ordinal));
        sql = sql.Replace(originalTargets, "N'" + Isolated + "'", StringComparison.Ordinal).Replace("$(SchemaStage)", "COMPLETE", StringComparison.Ordinal);
        await using (var verify = new SqlCommand(sql, control) { CommandTimeout = 60 }) await verify.ExecuteNonQueryAsync();
        var keys = await KeysAsync(control); byte[] before = await FingerprintAllAsync(control);
        try
        {
            TicketSqlTests.Fixture fixture;
            await using (var tx = (SqlTransaction)await control.BeginTransactionAsync())
            {
                try { fixture = await TicketSqlTests.SeedAsync(control, tx); await tx.CommitAsync(); }
                catch { if (tx.Connection is not null) await tx.RollbackAsync(); throw; }
            }
            string path = Path.Combine(suite.Directory, "isolated.json"); WriteSettings(path, connection);
            var logger = new FileExceptionLogger(Path.Combine(suite.Directory, "logs"));
            TicketService Service() => new(new(path), PersonnelTests.Session(fixture.Actor.PersonnelID, fixture.Actor.UserAccountID), logger);
            await SaveChecksAsync(suite, Service, fixture, true, async () =>
            {
                await using var fresh = new SqlConnection(connection); await fresh.OpenAsync(); await AssertDatabaseAsync(fresh, Isolated);
                await using var cmd = new SqlCommand("SELECT COUNT(*) FROM dbo.Tickets WHERE TicketNumber=@number;", fresh);
                cmd.Parameters.Add("@number", SqlDbType.VarChar, 40).Value = fixture.Request.TicketNumber;
                return Convert.ToInt32(await cmd.ExecuteScalarAsync());
            });
        }
        finally
        {
            await suite.Check("All pre-existing isolated fixtures preserved; only new fictional rows retained", async () => Require(before.SequenceEqual(await FingerprintAllAsync(control, maxKeys: keys))));
        }
    }

    private sealed class ProbeService(ITicketEntryService inner) : ITicketEntryService
    {
        internal ITicketEntryService Inner => inner;
        internal int Writes;
        internal TicketCreateRequest? Submitted;
        internal TicketSaveResult? Result;
        public bool IsCurrent => inner.IsCurrent;
        public bool RequiresReconciliation => inner.RequiresReconciliation;
        public AuthenticatedSession? Encoder => inner.Encoder;
        public event EventHandler? SessionEnded { add => inner.SessionEnded += value; remove => inner.SessionEnded -= value; }
        public Task<TicketLookupResult<IReadOnlyList<DriverRecord>>> FindDriversAsync(string license, CancellationToken token = default) => inner.FindDriversAsync(license, token);
        public Task<TicketLookupResult<IReadOnlyList<VehicleRecord>>> FindVehiclesAsync(string plate, CancellationToken token = default) => inner.FindVehiclesAsync(plate, token);
        public Task<TicketLookupResult<IReadOnlyList<TrafficEnforcerRecord>>> FindEnforcersAsync(string badge, string name, CancellationToken token = default) => inner.FindEnforcersAsync(badge, name, token);
        public Task<TicketLookupResult<ViolationPage>> FindViolationsAsync(string text, int page = 1, string category = "", CancellationToken token = default) => inner.FindViolationsAsync(text, page, category, token);
        public Task<TicketLookupResult<IReadOnlyList<GeographicOption>>> ManilaBarangaysAsync(CancellationToken token = default) => inner.ManilaBarangaysAsync(token);
        public async Task<TicketSaveResult> CreateAsync(TicketCreateRequest request, CancellationToken token = default)
        { Writes++; Submitted = request; return Result = await inner.CreateAsync(request, token); }
        public Task<TicketReconciliationResult> ReconcileAsync(TicketCreateRequest request, CancellationToken token = default) => inner.ReconcileAsync(request, token);
        public void Dispose() => inner.Dispose();
    }
}

using ManilaTMO.WinForms.Configuration;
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

internal static class ReportUiSqlTests
{
    // SELECT-only. All expected values use the independent raw-table inventory from P6-A.
    internal static async Task RunAsync(Suite suite, string root)
    {
        await using var app = await OpenAsync("ManilaTMO"); await VerifySchemaAsync(app, root);
        var before = await FingerprintAllAsync(app);
        string photoRoot = new TicketPhotoOptions().Root;
        var photos = Directory.Exists(photoRoot) ? TicketReadTests.Manifest(photoRoot) : [];
        try
        {
            var actor = await ReportSqlTests.Actor(app); var inventory = await ReportSqlTests.Inventory.Read(app);
            using var service = new ReportService(new ConnectionSettingsProvider(), PersonnelTests.Session(actor.PersonnelID, actor.UserAccountID), new FileExceptionLogger(Path.Combine(suite.Directory, "logs")));
            using var f = new ReportsForm(service); f.Show(); await ReportUiTests.Ready(f);
            foreach (var id in Enum.GetValues<ReportId>())
                await suite.Check($"{id} actual SQL into grid: independent rows/order and every raw/formatted cell", async () =>
                {
                    await ReportUiTests.Select(f, id); await f.LoadReportAsync(); Verify();
                    if (id < ReportId.R09)
                        foreach (var status in new[] { ReportStatusFilter.Inactive, ReportStatusFilter.All })
                        { ReportUiTests.V<ComboBox>(f, "StatusComboBox").SelectedItem = status; await f.LoadReportAsync(); Verify(); }
                    if (id == ReportId.R10) Capture(f, suite.Directory, "R10-live-grid");
                });
            await suite.Check("Live lookup filters, exact age, text, decimal fine, dates and location match independent rows", async () =>
            {
                foreach (var (id, name) in new[] { (ReportId.R03, "GenderComboBox"), (ReportId.R04, "ColorComboBox"), (ReportId.R05, "MakeComboBox"), (ReportId.R07, "CategoryComboBox"), (ReportId.R10, "BarangayComboBox") })
                { await ReportUiTests.Select(f, id); var combo = ReportUiTests.V<ComboBox>(f, name); Require(combo.Items.Count > 1); combo.SelectedIndex = 1; await f.LoadReportAsync(); Verify(); }
                await ReportUiTests.Select(f, ReportId.R01); ReportUiTests.V<CheckBox>(f, "AgeCheckBox").Checked = true; ReportUiTests.V<NumericUpDown>(f, "AgeNumeric").Value = 30; await f.LoadReportAsync(); Verify();
                await ReportUiTests.Select(f, ReportId.R06); ReportUiTests.V<TextBox>(f, "SearchTextBox").Text = "a"; await f.LoadReportAsync(); Verify();
                await ReportUiTests.Select(f, ReportId.R07); ReportUiTests.V<TextBox>(f, "SearchTextBox").Text = "driv"; await f.LoadReportAsync(); Verify();
                await ReportUiTests.Select(f, ReportId.R08); ReportUiTests.V<CheckBox>(f, "MinimumFineCheckBox").Checked = ReportUiTests.V<CheckBox>(f, "MaximumFineCheckBox").Checked = true;
                ReportUiTests.V<NumericUpDown>(f, "MinimumFineNumeric").Value = 200.50M; ReportUiTests.V<NumericUpDown>(f, "MaximumFineNumeric").Value = 5000M; await f.LoadReportAsync(); Verify();
                await ReportUiTests.Select(f, ReportId.R09); ReportUiTests.V<DateTimePicker>(f, "FromDatePicker").Value = new(2026, 1, 1); ReportUiTests.V<DateTimePicker>(f, "FromDatePicker").Checked = true;
                ReportUiTests.V<DateTimePicker>(f, "ThroughDatePicker").Value = new(2026, 12, 31); ReportUiTests.V<DateTimePicker>(f, "ThroughDatePicker").Checked = true; await f.LoadReportAsync(); Verify();
                await ReportUiTests.Select(f, ReportId.R10); ReportUiTests.V<TextBox>(f, "StreetTextBox").Text = "NO-MATCH-P6B-" + Guid.NewGuid().ToString("N"); await f.LoadReportAsync(); Verify(); Require(f.CurrentSnapshot!.TotalCount == 0);
            });
            await suite.Check("Each management search reaches SQL and binds the independent filtered dataset", async () =>
            {
                foreach (var id in Enum.GetValues<ReportId>().Where(id => id < ReportId.R09))
                {
                    await ReportUiTests.Select(f, id);
                    foreach (string search in new[] { "a", "0", "%_[~", "' OR 1=1--", "NO-MATCH-P6B-" + Guid.NewGuid().ToString("N") })
                    {
                        ReportUiTests.V<TextBox>(f, "SearchTextBox").Text = search; await f.LoadReportAsync(); Verify();
                    }
                }
            });
            await suite.Check("Find/select actual drivers then load only their exact charged history in date and location reports", async () =>
            {
                foreach (var driver in inventory["Drivers"])
                {
                    int driverId = (int)driver["DriverID"]; string license = (string)driver["LicenseNumber"];
                    foreach (var id in new[] { ReportId.R09, ReportId.R10 })
                    {
                        await ReportUiTests.Select(f, id);
                        ReportUiTests.V<TextBox>(f, "SearchTextBox").Text = license;
                        await f.FindDriversAsync();
                        var combo = ReportUiTests.V<ComboBox>(f, "DriverComboBox");
                        combo.SelectedItem = combo.Items.Cast<ReportDriverSelection>().Single(d => d.DriverId == driverId);
                        await f.LoadReportAsync(); Verify();
                        Require(f.CurrentSnapshot!.AppliedFilters.DriverId == driverId && f.CurrentSnapshot.AppliedDriver!.LicenseNumber == license);
                        Require(f.CurrentSnapshot.Rows.Cast<DriverViolationReportRow>().All(r => r.DriverLicenseNumber == license));
                        Capture(f, suite.Directory, id + "-driver-" + driverId);
                    }
                }
            });
            await suite.Check("Actual failed SQL connection clears success; same form can retry a restored connection", async () =>
            {
                string path = Path.Combine(suite.Directory, "failure-settings.json");
                WriteSettings(path, app.ConnectionString);
                using var failing = new ReportsForm(new ReportService(new ConnectionSettingsProvider(path), PersonnelTests.Session(actor.PersonnelID, actor.UserAccountID), new FileExceptionLogger(Path.Combine(suite.Directory, "failure-logs"))));
                failing.Show(); await ReportUiTests.Ready(failing); await failing.LoadReportAsync(); Require(failing.CurrentSnapshot is not null);
                var missing = new SqlConnectionStringBuilder(app.ConnectionString) { InitialCatalog = "ManilaTMO_P6B_Missing_" + Guid.NewGuid().ToString("N"), ConnectTimeout = 1, Pooling = false };
                WriteSettings(path, missing.ConnectionString); await failing.LoadReportAsync();
                Require(failing.CurrentSnapshot is null && ReportUiTests.V<DataGridView>(failing, "Grid").RowCount == 0 && !ReportUiTests.V<Label>(failing, "StatusLabel").Text.Contains(missing.InitialCatalog));
                WriteSettings(path, app.ConnectionString); await failing.LoadReportAsync(); ReportUiTests.Cells(failing);
            });
            void Verify()
            {
                ReportUiTests.Cells(f); var snapshot = f.CurrentSnapshot!;
                Require(snapshot.Rows.SequenceEqual(ReportSqlTests.Expected(inventory, snapshot.AppliedFilters, snapshot.ReferenceDate)));
            }
        }
        finally
        {
            await suite.Check("Every value in all ten application tables remains unchanged", async () => Require(before.SequenceEqual(await FingerprintAllAsync(app))));
            await suite.Check("Original photograph tree remains byte-for-byte unchanged", () =>
            { Require(photos.SequenceEqual(Directory.Exists(photoRoot) ? TicketReadTests.Manifest(photoRoot) : [])); return Task.CompletedTask; });
        }
    }
}

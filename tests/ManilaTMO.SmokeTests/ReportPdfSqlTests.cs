using ManilaTMO.WinForms.Configuration;
using ManilaTMO.WinForms.Forms;
using ManilaTMO.WinForms.Models;
using ManilaTMO.WinForms.Services;
using static ManilaTMO.SmokeTests.AuthenticationTests;
using static ManilaTMO.SmokeTests.AuthenticationSqlTests;
using static ManilaTMO.SmokeTests.DriverSqlTests;
using static ManilaTMO.SmokeTests.ReportPdfTests;

namespace ManilaTMO.SmokeTests;

internal static class ReportPdfSqlTests
{
    // SELECT-only: no new SQL fixtures or modifications of catalog/history/photo data.
    internal static async Task Run(Suite suite, string root)
    {
        await using var app = await OpenAsync("ManilaTMO"); await VerifySchemaAsync(app, root);
        var before = await FingerprintAllAsync(app); var photoRoot = new TicketPhotoOptions().Root;
        var photos = Directory.Exists(photoRoot) ? TicketReadTests.Manifest(photoRoot) : [];
        try
        {
            var actor = await ReportSqlTests.Actor(app); var inventory = await ReportSqlTests.Inventory.Read(app);
            var session = PersonnelTests.Session(actor.PersonnelID, actor.UserAccountID); var logger = new Logger();
            using var source = new ReportService(new ConnectionSettingsProvider(), session, logger);
            using var exporter = new ReportPdfExportService(session, logger); var dialog = new ReportPdfUiTests.Dialog(suite.Directory);
            using var form = new ReportsForm(source, exporter, dialog); form.Show(); await ReportUiTests.Ready(form);
            foreach (var id in Enum.GetValues<ReportId>())
                await suite.Check(id + " actual SQL -> displayed snapshot -> PDF matches independent inventory", async () =>
                {
                    await ReportUiTests.Select(form, id); await ExportAndCompare();
                });
            await suite.Check("Every management search and selected driver's history export exactly their applied rows", async () =>
            {
                foreach (var id in new[] { ReportId.R01, ReportId.R04, ReportId.R06, ReportId.R07 })
                {
                    await ReportUiTests.Select(form, id); ReportUiTests.V<TextBox>(form, "SearchTextBox").Text = "a";
                    await form.LoadReportAsync(); await ExportAndCompare();
                }
                foreach (var id in new[] { ReportId.R09, ReportId.R10 })
                {
                    await ReportUiTests.Select(form, id);
                    var driver = inventory["Drivers"].First(); int driverId = (int)driver["DriverID"];
                    ReportUiTests.V<TextBox>(form, "SearchTextBox").Text = (string)driver["LicenseNumber"];
                    await form.FindDriversAsync(); var combo = ReportUiTests.V<ComboBox>(form, "DriverComboBox");
                    combo.SelectedItem = combo.Items.Cast<ReportDriverSelection>().Single(d => d.DriverId == driverId);
                    await form.LoadReportAsync(); Check(form.CurrentSnapshot?.AppliedFilters.DriverId == driverId, "Wrong selected driver"); await ExportAndCompare();
                }
            });
            async Task ExportAndCompare()
            {
                var snapshot = form.CurrentSnapshot ?? throw new Exception("SQL snapshot unavailable");
                Check(snapshot.Rows.SequenceEqual(ReportSqlTests.Expected(inventory, snapshot.AppliedFilters, snapshot.ReferenceDate)), "SQL inventory differs from snapshot");
                await form.ExportPdfAsync(); Check(dialog.Results.Count > 0 && dialog.Results.Last().Success, dialog.Results.LastOrDefault()?.Message ?? "No export result");
                Inspect(dialog.Results.Last().SavedPath!, snapshot);
                Check(ReferenceEquals(snapshot, form.CurrentSnapshot), "Export replaced snapshot");
            }
        }
        finally
        {
            await suite.Check("All ten SQL tables unchanged after PDF exports", async () => Check(before.SequenceEqual(await FingerprintAllAsync(app)), "Database values changed"));
            await suite.Check("Existing photo files unchanged after PDF exports", () => Check(photos.SequenceEqual(Directory.Exists(photoRoot) ? TicketReadTests.Manifest(photoRoot) : []), "Photos changed"));
        }
    }
}

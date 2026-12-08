using System.Diagnostics;
using System.Drawing.Imaging;
using ManilaTMO.WinForms.Data;
using ManilaTMO.WinForms.Infrastructure;
using ManilaTMO.WinForms.Services;
using ManilaTMO.WinForms.Forms;
using ManilaTMO.WinForms.Models;
using static ManilaTMO.SmokeTests.AuthenticationTests;
using static ManilaTMO.SmokeTests.VehicleTests;

namespace ManilaTMO.SmokeTests;

internal static class VehicleUiTests
{
    internal static Task RunAsync(Suite suite, bool sql = false)
    {
        var done = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var thread = new Thread(() =>
        {
            try
            {
                Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException);
                Application.SetHighDpiMode(HighDpiMode.SystemAware); Application.EnableVisualStyles();
                using var host = new Form { Opacity = 0, ShowInTaskbar = false, Width = 1, Height = 1 };
                host.Shown += async (_, _) => { try { if (sql) await SqlReadChecksAsync(suite); else await ChecksAsync(suite); done.SetResult(); } catch (Exception e) { done.SetException(e); } finally { host.Close(); } };
                Application.Run(host);
            }
            catch (Exception e) { done.TrySetException(e); }
        });
        thread.SetApartmentState(ApartmentState.STA); thread.IsBackground = true; thread.Start(); return done.Task;
    }
    private static async Task ChecksAsync(Suite suite)
    {
        await suite.Check("Designer constructors expose editable controls and eight explicit bound columns", () =>
        {
            var list = new VehiclesForm(); var edit = new VehicleEditForm(); var grid = C<DataGridView>(list, "grid");
            Require(grid.Columns.Count == 8 && !grid.AutoGenerateColumns);
            Require(grid.DataSource is BindingSource { DataSource: Type type } && type == typeof(VehicleRecord));
            Require(grid.Columns.Cast<DataGridViewColumn>().Select(c => c.DataPropertyName).SequenceEqual(new[] { "PlateNumber", "VehicleType", "VehicleColor", "VehicleMake", "OwnerLicenseNumber", "OwnerName", "OwnerStatus", "Status" }));
            // Owner-reviewed layout uses cards in place of the former GroupBoxes.
            // Verify actual containment and required fields, not detached legacy controls.
            var vehicleCard = C<Panel>(edit, "vehicleDetailsCard");
            var ownerCard = C<Panel>(edit, "registeredOwnerCard");
            var fields = C<TableLayoutPanel>(edit, "fieldsPanel");
            Require(vehicleCard.Parent == fields && ownerCard.Parent == fields);
            Require(vehicleCard.Controls.Count == 1 && vehicleCard.Controls[0] == C<TableLayoutPanel>(edit, "vehicleDetailsLayout"));
            Require(ownerCard.Controls.Count == 1 && ownerCard.Controls[0] == C<TableLayoutPanel>(edit, "ownerLayout"));
            foreach (string field in new[] { "plateTextBox", "typeTextBox", "colorTextBox", "makeTextBox" })
                Require(C<TextBox>(vehicleCard, field) == C<TextBox>(edit, field));
            Require(C<TextBox>(ownerCard, "ownerLicenseTextBox") == C<TextBox>(edit, "ownerLicenseTextBox"));
            Require(C<Button>(ownerCard, "findOwnerButton") == C<Button>(edit, "findOwnerButton"));
            Require(C<TextBox>(edit, "plateTextBox").MaxLength == 20 && C<Panel>(edit, "scrollPanel").AutoScroll);
            list.Dispose(); list.Dispose(); edit.Dispose(); edit.Dispose();
        });
        await suite.Check("Unbound forms close safely at runtime", async () =>
        {
            using var list = new VehiclesForm(); using var edit = new VehicleEditForm(); list.Show(); edit.Show();
            await Until(() => list.IsDisposed && edit.IsDisposed);
        });
        await suite.Check("Bound list keeps eight columns; search, empty results and Clear work", async () =>
        {
            var repo = new FakeRepository(); using var list = new VehiclesForm(Service(repo), () => Service(repo), () => DriverTests.Service(new()));
            C<DataGridView>(list, "grid").DataError += (_, e) => e.ThrowException = true;
            list.Show();
            await Until(() => C<DataGridView>(list, "grid").Rows.Count == 1);
            var grid = C<DataGridView>(list, "grid"); Require(grid.Columns.Count == 8 && !grid.AutoGenerateColumns);
            GridChecks.AssertBoundValues(grid);
            AssertCells(grid.Rows[0], repo.Row);
            Snapshot(list, suite.Directory, "vehicles-list");
            C<TextBox>(list, "plateSearchTextBox").Text = "MISS"; C<Button>(list, "searchButton").PerformClick(); await Until(() => grid.Rows.Count == 0);
            Require(!C<Button>(list, "editButton").Enabled && !C<Button>(list, "deactivateButton").Enabled);
            C<TextBox>(list, "ownerSearchTextBox").Text = "MISS"; C<ComboBox>(list, "statusComboBox").SelectedIndex = 2;
            C<Button>(list, "clearButton").PerformClick(); await Until(() => grid.Rows.Count == 1);
            Require(repo.LastSearch == new VehicleSearch() && C<TextBox>(list, "ownerSearchTextBox").Text == ""); list.Close();
        });
        await suite.Check("Blank, missing and inactive owner lookups cannot authorize registration", async () =>
        {
            var repo = new FakeRepository(); var drivers = new DriverTests.FakeRepository(); using var edit = Editor(repo, drivers); edit.Show(); await Loaded(edit);
            C<Button>(edit, "findOwnerButton").PerformClick(); Require(drivers.Calls == 0);
            C<TextBox>(edit, "ownerLicenseTextBox").Text = "MISSING"; C<Button>(edit, "findOwnerButton").PerformClick();
            await Until(() => C<Label>(edit, "statusLabel").Text.StartsWith("No active"));
            drivers.Row = drivers.Row with { IsActive = false }; C<TextBox>(edit, "ownerLicenseTextBox").Text = Edit.OwnerLicenseNumber;
            C<Button>(edit, "findOwnerButton").PerformClick(); await Until(() => C<Button>(edit, "saveButton").Enabled);
            C<Button>(edit, "saveButton").PerformClick(); Require(repo.Writes == 0 && C<Label>(edit, "ownerNameValueLabel").Text == "No owner selected");
        });
        await suite.Check("Owner input changes invalidate selection; all permit types use exact active lookup", async () =>
        {
            var repo = new FakeRepository(); var drivers = new DriverTests.FakeRepository { Row = DriverTests.Record(DriverTests.Edit with { LicenseTypeID = 3, LicenseNumber = "PERMIT-123" }) };
            using var edit = Editor(repo, drivers); edit.Show(); await Loaded(edit); Fill(edit);
            C<TextBox>(edit, "ownerLicenseTextBox").Text = " permit-123 "; C<Button>(edit, "findOwnerButton").PerformClick();
            await Until(() => C<Label>(edit, "ownerStatusValueLabel").Text == "Active");
            Require(C<TextBox>(edit, "ownerLicenseTextBox").Text == "PERMIT-123");
            C<TextBox>(edit, "ownerLicenseTextBox").Text = "PERMIT-124"; C<Button>(edit, "saveButton").PerformClick(); Require(repo.Writes == 0);
            C<TextBox>(edit, "ownerLicenseTextBox").Text = "PERMIT-123"; C<Button>(edit, "findOwnerButton").PerformClick(); await Loaded(edit);
            Snapshot(edit, suite.Directory, "vehicle-registration"); C<Button>(edit, "saveButton").PerformClick(); await Until(() => edit.IsDisposed);
            Require(repo.Writes == 1 && repo.Row.OwnerLicenseNumber == "PERMIT-123");
        });
        await suite.Check("Existing owner is immutable, referenced plate is read only, descriptions save", async () =>
        {
            var repo = new FakeRepository { Row = Record(tickets: true) with { OwnerIsActive = false } };
            using var edit = Editor(repo, id: 1); edit.Show(); await Loaded(edit);
            Require(C<TextBox>(edit, "plateTextBox").ReadOnly && C<TextBox>(edit, "ownerLicenseTextBox").ReadOnly && !C<Button>(edit, "findOwnerButton").Enabled);
            Require(C<Label>(edit, "ownerStatusValueLabel").Text == "Inactive"); Snapshot(edit, suite.Directory, "vehicle-referenced");
            C<TextBox>(edit, "colorTextBox").Text = "Red"; C<Button>(edit, "saveButton").PerformClick(); await Until(() => edit.IsDisposed);
            Require(repo.Row.VehicleColor == "Red" && repo.Row.PlateNumber == Edit.PlateNumber);
        });
        await suite.Check("Inactive vehicle is view only and minimum size remains usable", async () =>
        {
            var repo = new FakeRepository { Row = Record(active: false) }; using var edit = Editor(repo, id: 1); edit.Show();
            await Until(() => C<Label>(edit, "statusLabel").Text.StartsWith("Inactive record"));
            Require(!C<Button>(edit, "saveButton").Enabled && !C<TableLayoutPanel>(edit, "fieldsPanel").Enabled);
            edit.Size = edit.MinimumSize; Snapshot(edit, suite.Directory, "vehicle-inactive-minimum"); edit.Close();
        });
        await suite.Check("Pending save freezes inputs and suppresses repeated writes", async () =>
        {
            var repo = new FakeRepository { PendingCreate = new(TaskCreationOptions.RunContinuationsAsynchronously) };
            using var edit = Editor(repo); edit.Show(); await Loaded(edit); Fill(edit); await SelectOwner(edit);
            C<Button>(edit, "saveButton").PerformClick(); Require(!C<TableLayoutPanel>(edit, "fieldsPanel").Enabled && !C<Button>(edit, "reloadButton").Enabled);
            C<Button>(edit, "saveButton").PerformClick(); Require(repo.Writes == 1);
            repo.PendingCreate.SetResult(1); await Until(() => edit.IsDisposed);
        });
        await suite.Check("Uncertain registration reload searches exact plate across all statuses before retry", async () =>
        {
            var repo = new FakeRepository(); using var edit = Editor(repo); edit.Show(); await Loaded(edit); Fill(edit); await SelectOwner(edit);
            repo.Throw = true; C<Button>(edit, "saveButton").PerformClick(); await Until(() => C<Button>(edit, "reloadButton").Enabled);
            Require(!C<Button>(edit, "saveButton").Enabled && !C<TableLayoutPanel>(edit, "fieldsPanel").Enabled);
            repo.Throw = false; repo.Row = Record(active: false); C<Button>(edit, "reloadButton").PerformClick();
            await Until(() => C<Label>(edit, "statusLabel").Text.StartsWith("Inactive record"));
            Require(repo.LastSearch == new VehicleSearch(Edit.PlateNumber, Status: VehicleStatusFilter.All)); Require(!C<Button>(edit, "saveButton").Enabled); edit.Close();
        });
        await suite.Check("Stale edit disables save until reload and exposes new ticket plate restriction", async () =>
        {
            var repo = new FakeRepository(); using var edit = Editor(repo, id: 1); edit.Show(); await Loaded(edit);
            Require(!C<TextBox>(edit, "plateTextBox").ReadOnly); repo.Row = repo.Row with { HasTickets = true };
            C<TextBox>(edit, "plateTextBox").Text = "NEW.1"; C<Button>(edit, "saveButton").PerformClick(); await Until(() => C<Button>(edit, "reloadButton").Enabled);
            Require(!C<Button>(edit, "saveButton").Enabled); C<Button>(edit, "reloadButton").PerformClick(); await Loaded(edit);
            Require(C<TextBox>(edit, "plateTextBox").ReadOnly && C<TextBox>(edit, "plateTextBox").Text == Edit.PlateNumber); edit.Close();
        });
        await suite.Check("Read failure permits retry; closing pending editor suppresses late result", async () =>
        {
            var repo = new FakeRepository { Throw = true }; using var edit = Editor(repo, id: 1); edit.Show(); await Until(() => C<Button>(edit, "reloadButton").Enabled);
            Require(!C<Button>(edit, "saveButton").Enabled); repo.Throw = false; C<Button>(edit, "reloadButton").PerformClick(); await Loaded(edit); edit.Close();
            repo.PendingRead = new(TaskCreationOptions.RunContinuationsAsynchronously); using var pending = Editor(repo, id: 1); pending.Show(); pending.Close();
            repo.PendingRead.SetResult(repo.Row); await Task.Delay(50); Require(pending.IsDisposed);
        });
        await suite.Check("Main reuses vehicle window; logout disposes dirty nested editor", async () =>
        {
            var repo = new FakeRepository(); var drivers = new DriverTests.FakeRepository(); var session = PersonnelTests.Session();
            using var main = new MainForm(session, driverFactory: () => DriverTests.Service(drivers, session), vehicleFactory: () => Service(repo, session)); main.Show();
            C<Button>(main, "vehiclesButton").PerformClick(); C<Button>(main, "vehiclesButton").PerformClick();
            var list = main.OwnedForms.OfType<VehiclesForm>().Single(); await Until(() => C<DataGridView>(list, "grid").Rows.Count == 1);
            C<Button>(list, "editButton").PerformClick(); C<Button>(list, "addButton").PerformClick();
            var edit = list.OwnedForms.OfType<VehicleEditForm>().Single(); await Loaded(edit); C<TextBox>(edit, "makeTextBox").Text = "Unsaved";
            main.LogoutRequested += (_, _) => session.Clear(); C<Button>(main, "logoutButton").PerformClick();
            await Until(() => main.IsDisposed && list.IsDisposed && edit.IsDisposed); Require(repo.Writes == 0);
        });
    }
    private static void AssertCells(DataGridViewRow row, VehicleRecord record)
    {
        foreach (var (column, value) in new[] { ("plateColumn", record.PlateNumber), ("typeColumn", record.VehicleType),
            ("colorColumn", record.VehicleColor), ("makeColumn", record.VehicleMake), ("ownerLicenseColumn", record.OwnerLicenseNumber),
            ("ownerNameColumn", record.OwnerName), ("ownerStatusColumn", record.OwnerStatus), ("statusColumn", record.Status) })
            Require(row.DataGridView!.Columns[column].Visible && Convert.ToString(row.Cells[column].FormattedValue) == value);
    }
    private static async Task SqlReadChecksAsync(Suite suite)
    {
        await suite.Check("Actual application vehicle rows render all eight cells for every status without writes", async () =>
        {
            var repo = new SqlVehicleRepository(new());
            var session = PersonnelTests.Session(); // Test identity: no login or write calls in this check.
            var logger = new FileExceptionLogger(Path.Combine(suite.Directory, "logs"));
            VehicleService CreateService() => new(repo, session, logger);
            using var list = new VehiclesForm(CreateService(), CreateService,
                () => new DriverService(new SqlDriverRepository(new()), new SqlPersonnelRepository(new()), session, logger));
            var grid = C<DataGridView>(list, "grid"); grid.DataError += (_, e) => e.ThrowException = true;
            list.Show(); await Until(() => C<Button>(list, "searchButton").Enabled);
            foreach (var status in new[] { VehicleStatusFilter.Active, VehicleStatusFilter.All, VehicleStatusFilter.Inactive })
            {
                C<ComboBox>(list, "statusComboBox").SelectedIndex = (int)status;
                await list.RefreshRecordsAsync();
                var expected = await repo.SearchAsync(new(Status: status), default);
                Require(grid.Columns.Count == 8 && !grid.AutoGenerateColumns && grid.Rows.Count == expected.Count);
                Require(C<Label>(list, "statusLabel").Text == (expected.Count == 0 ? "No matching vehicles." : $"{expected.Count} vehicle(s)."));
                foreach (DataGridViewRow row in grid.Rows)
                {
                    var record = (VehicleRecord)row.DataBoundItem;
                    Require(expected.Any(r => r.VehicleID == record.VehicleID)); AssertCells(row, record);
                }
                Console.WriteLine($"Verified {status}: {expected.Count} vehicle(s) with bound cell values.");
            }
            list.Close();
        });
    }
    private static VehicleEditForm Editor(FakeRepository repo, DriverTests.FakeRepository? drivers = null, int? id = null)
        => new(Service(repo), DriverTests.Service(drivers ?? new()), id);
    private static void Fill(Form form)
    {
        C<TextBox>(form, "plateTextBox").Text = Edit.PlateNumber; C<TextBox>(form, "typeTextBox").Text = Edit.VehicleType;
        C<TextBox>(form, "colorTextBox").Text = Edit.VehicleColor; C<TextBox>(form, "makeTextBox").Text = Edit.VehicleMake;
    }
    private static async Task SelectOwner(Form form)
    { C<TextBox>(form, "ownerLicenseTextBox").Text = Edit.OwnerLicenseNumber; C<Button>(form, "findOwnerButton").PerformClick(); await Loaded(form); }
    private static T C<T>(Control parent, string name) where T : Control => (T)parent.Controls.Find(name, true).Single();
    private static Task Loaded(Form form) => Until(() => C<Button>(form, "saveButton").Enabled);
    private static async Task Until(Func<bool> condition)
    { var watch = Stopwatch.StartNew(); while (!condition()) { if (watch.Elapsed > TimeSpan.FromSeconds(10)) throw new TimeoutException(); await Task.Delay(20); } }
    private static void Snapshot(Form form, string directory, string name)
    { form.PerformLayout(); using var bitmap = new Bitmap(form.Width, form.Height); form.DrawToBitmap(bitmap, new Rectangle(Point.Empty, form.Size)); bitmap.Save(Path.Combine(directory, name + ".png"), ImageFormat.Png); }
}

using System.Diagnostics;
using System.Drawing.Imaging;
using System.Reflection;
using ManilaTMO.WinForms.Forms;
using ManilaTMO.WinForms.Models;
using ManilaTMO.WinForms.Services;
using static ManilaTMO.SmokeTests.AuthenticationTests;

namespace ManilaTMO.SmokeTests;

internal static class TicketUiTests
{
    internal static async Task<int> RunAsync(string[] args, string root)
    {
        bool offline = args.SequenceEqual(new[] { "--tickets-ui" });
        bool readOnly = args.SequenceEqual(new[] { "--tickets-ui-readonly-sql" });
        bool scratch = args.SequenceEqual(new[] { "--tickets-ui-sql", "--allow-scratch-writes" });
        bool commit = args.SequenceEqual(new[] { "--tickets-ui-commit-sql", "--allow-isolated-writes" });
        if (!offline && !readOnly && !scratch && !commit)
        { Console.WriteLine("FAIL: explicit ticket UI mode and appropriate scratch/isolated execution flag required."); return 1; }
        string directory = Path.Combine(root, "tmp", "p4-b", Guid.NewGuid().ToString("N")); Directory.CreateDirectory(directory);
        var suite = new Suite(directory, "ticket-ui");
        try
        {
            await InUiAsync(async () =>
            {
                if (offline) await Checks(suite);
                else await TicketUiSqlTests.RunAsync(suite, root, readOnly, commit);
            });
        }
        catch (Exception e) { suite.Fail("Ticket UI infrastructure", e); }
        return suite.Finish();
    }

    internal static Task InUiAsync(Func<Task> action)
    {
        var done = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var thread = new Thread(() =>
        {
            try
            {
                Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException);
                Application.SetHighDpiMode(HighDpiMode.SystemAware); Application.EnableVisualStyles();
                using var host = new Form { Opacity = 0, ShowInTaskbar = false, Width = 1, Height = 1 };
                host.Shown += async (_, _) => { try { await action(); done.TrySetResult(); } catch (Exception e) { done.TrySetException(e); } finally { host.Close(); } };
                Application.Run(host);
            }
            catch (Exception e) { done.TrySetException(e); }
        });
        thread.SetApartmentState(ApartmentState.STA); thread.IsBackground = true; thread.Start();
        return done.Task;
    }

    internal static T C<T>(Control parent, string name) where T : Control => (T)parent.Controls.Find(name, true).Single();
    internal static async Task Until(Func<bool> test)
    {
        var watch = Stopwatch.StartNew();
        while (!test()) { if (watch.Elapsed > TimeSpan.FromSeconds(12)) throw new TimeoutException("Ticket UI condition did not complete."); await Task.Delay(15); }
    }
    internal static void Tab(Form form, int index) => C<TabControl>(form, "tabs").SelectedIndex = index;
    internal static void Click(Form form, string name) => C<Button>(form, name).PerformClick();
    internal static async Task Ready(Form form)
        => await Until(() => C<ComboBox>(form, "barangayComboBox").Items.Count > 0 && C<Button>(form, "catalogSearchButton").Enabled);
    internal static async Task Fill(TicketEditForm form, string license = "", string plate = "", string badge = "", string number = " ui-ticket ")
    {
        await Ready(form); Tab(form, 0);
        C<TextBox>(form, "ticketNumberTextBox").Text = number;
        foreach (var (query, value, button, combo) in new[] {
            ("licenseTextBox", license, "driverSearchButton", "driverComboBox"),
            ("plateTextBox", plate, "vehicleSearchButton", "vehicleComboBox"),
            ("badgeTextBox", badge, "enforcerSearchButton", "enforcerComboBox") })
        {
            C<TextBox>(form, query).Text = value; Click(form, button);
            await Until(() => C<ComboBox>(form, combo).Items.Count > 0 && C<Button>(form, button).Enabled);
            Require(C<ComboBox>(form, combo).SelectedIndex == -1);
            C<ComboBox>(form, combo).SelectedIndex = 0;
        }
        Tab(form, 1);
        C<DateTimePicker>(form, "datePicker").Value = new(2026, 1, 1);
        C<DateTimePicker>(form, "timePicker").Value = new(2026, 1, 1, 10, 30, 0);
        C<ComboBox>(form, "barangayComboBox").SelectedIndex = 0;
        C<TextBox>(form, "streetTextBox").Text = " Fictional test street ";
        C<TextBox>(form, "remarksTextBox").Text = "Two\r\nlines";
        C<CheckBox>(form, "plateConfiscatedCheckBox").Checked = true;
        C<CheckBox>(form, "impoundedCheckBox").Checked = true;
    }
    internal static void AddRow(TicketEditForm form, int row)
    {
        Tab(form, 2);
        var grid = C<DataGridView>(form, "catalogGrid"); grid.CurrentCell = grid.Rows[row].Cells[0];
        Click(form, "addChargeButton");
    }
    internal static void Capture(Form form, string directory, string name)
    {
        using var bitmap = new Bitmap(form.Width, form.Height); form.DrawToBitmap(bitmap, new(Point.Empty, form.Size));
        bitmap.Save(Path.Combine(directory, name + ".png"), ImageFormat.Png);
    }

    private static async Task Checks(Suite suite)
    {
        await suite.Check("Designer initializes four tabs, explicit typed grids and controls without services", () =>
        {
            using var f = new TicketEditForm(); Require(C<TabControl>(f, "tabs").TabCount == 5);
            foreach (var (name, type) in new[] { ("catalogGrid", typeof(ViolationRecord)), ("chargesGrid", typeof(TicketChargeRow)) })
            {
                var grid = C<DataGridView>(f, name);
                Require(!grid.AutoGenerateColumns && grid.Columns.Count == 3 && grid.ReadOnly);
                Require(grid.DataSource is BindingSource b && b.DataSource is Type t && t == type);
                Require(grid.Columns.Cast<DataGridViewColumn>().Select(c => c.DataPropertyName).SequenceEqual(new[] { "ViolationCode", "ViolationName", "FineAmount" }));
            }
            Require(C<ComboBox>(f, "barangayComboBox").DropDownStyle == ComboBoxStyle.DropDownList);
            Require(C<TextBox>(f, "remarksTextBox").MaxLength == 500 && C<TextBox>(f, "ticketNumberTextBox").MaxLength == 40);
        });
        await suite.Check("Unbound and logged-out forms close without exposing operations", async () =>
        {
            using var f = new TicketEditForm(); f.Show(); await Until(() => f.IsDisposed);
            var service = new FakeService(); service.Session.Clear(); using var other = new TicketEditForm(service); other.Show(); await Until(() => other.IsDisposed);
        });
        await suite.Check("Lookups display independent driver/owner and explicit selections; edit invalidates ID", async () =>
        {
            using var f = new TicketEditForm(new FakeService()); f.Show(); await Fill(f);
            Require(C<Label>(f, "driverDetailsLabel").Text.Contains("Violating Driver"));
            Require(C<Label>(f, "vehicleDetailsLabel").Text.Contains("Different Owner") && C<Label>(f, "vehicleDetailsLabel").Text.Contains("Inactive"));
            Require(C<Label>(f, "enforcerDetailsLabel").Text.Contains("Fictional Enforcer"));
            Tab(f, 0); Capture(f, suite.Directory, "ticket-persons");
            C<TextBox>(f, "licenseTextBox").Text = "changed";
            Require(C<ComboBox>(f, "driverComboBox").SelectedIndex == -1 && C<Label>(f, "driverDetailsLabel").Text == "No driver selected.");
            Click(f, "driverSearchButton"); await Until(() => C<Button>(f, "driverSearchButton").Enabled);
            Require(C<Label>(f, "statusLabel").Text.Contains("Main → Drivers"));
        });
        await suite.Check("Searchable Manila barangays reject typed identities and retry failed geography", async () =>
        {
            var service = new FakeService { FailGeography = true }; using var f = new TicketEditForm(service); f.Show();
            await Until(() => C<Button>(f, "geographyRetryButton").Enabled);
            Require(C<ComboBox>(f, "barangayComboBox").Items.Count == 0);
            service.FailGeography = false; Tab(f, 1); Click(f, "geographyRetryButton"); await Ready(f);
            C<TextBox>(f, "barangayFilterTextBox").Text = "102";
            Require(C<ComboBox>(f, "barangayComboBox").Items.Count == 1 && C<ComboBox>(f, "barangayComboBox").SelectedIndex == -1);
            Require(C<Label>(f, "cityLabel").Text == "City of Manila");
            Capture(f, suite.Directory, "ticket-place");
        });
        await suite.Check("All 52 active definitions reachable; chosen charges survive paging and total changes", async () =>
        {
            var service = new FakeService(); using var f = new TicketEditForm(service); f.Show(); await Ready(f); Tab(f, 2);
            Require(C<DataGridView>(f, "catalogGrid").Rows.Count == 50);
            GridChecks.AssertBoundValues(C<DataGridView>(f, "catalogGrid"));
            AddRow(f, 0); AddRow(f, 0); Require(C<DataGridView>(f, "chargesGrid").Rows.Count == 1);
            Click(f, "nextPageButton"); await Until(() => C<Label>(f, "pageLabel").Text.StartsWith("Page 2"));
            Require(C<DataGridView>(f, "catalogGrid").Rows.Count == 2);
            AddRow(f, 1); Require(C<DataGridView>(f, "chargesGrid").Rows.Count == 2);
            GridChecks.AssertBoundValues(C<DataGridView>(f, "chargesGrid"));
            Require(C<Label>(f, "totalLabel").Text.Contains("53.00"));
            Require(C<TextBox>(f, "catalogDetailsTextBox").Text.Contains("Full description 52"));
            Capture(f, suite.Directory, "ticket-charges"); f.Size = f.MinimumSize; Capture(f, suite.Directory, "ticket-charges-minimum");
            C<DataGridView>(f, "chargesGrid").CurrentCell = C<DataGridView>(f, "chargesGrid").Rows[1].Cells[0];
            Click(f, "removeChargeButton"); Require(C<Label>(f, "totalLabel").Text.Contains("1.00"));
            service.CatalogSize = 125; Click(f, "catalogClearButton"); await Until(() => C<Label>(f, "pageLabel").Text.Contains("125"));
            Click(f, "nextPageButton"); await Until(() => C<Label>(f, "pageLabel").Text.StartsWith("Page 2"));
            Click(f, "nextPageButton"); await Until(() => C<Label>(f, "pageLabel").Text.StartsWith("Page 3"));
            Require(C<DataGridView>(f, "catalogGrid").Rows.Count == 25 && !C<Button>(f, "nextPageButton").Enabled);
            service.CatalogSize = 2; Click(f, "previousPageButton");
            await Until(() => C<Label>(f, "pageLabel").Text.StartsWith("Page 1 of 1"));
            Require(C<DataGridView>(f, "catalogGrid").Rows.Count == 2 && C<DataGridView>(f, "chargesGrid").Rows.Count == 1);
        });
        await suite.Check("Review validates required/future fields and sends normalized copied request once", async () =>
        {
            var service = new FakeService(); using var f = new TicketEditForm(service); f.Show(); await Ready(f);
            Tab(f, 4); Require(!C<Button>(f, "saveButton").Enabled);
            Click(f, "nextButton"); Require(C<TabControl>(f, "tabs").SelectedIndex == 0 && C<TextBox>(f, "ticketNumberTextBox").Focused);
            await Fill(f); AddRow(f, 0); AddRow(f, 1);
            Tab(f, 1); C<DateTimePicker>(f, "datePicker").Value = DateTime.Today.AddDays(2);
            Tab(f, 4); Require(!C<Button>(f, "saveButton").Enabled);
            Tab(f, 1); C<DateTimePicker>(f, "datePicker").Value = new(2026, 1, 1); Tab(f, 4);
            Require(C<TextBox>(f, "reviewTextBox").Text.Contains("UI-TICKET")); Capture(f, suite.Directory, "ticket-review");
            var release = new TaskCompletionSource<TicketSaveResult>(); service.Save = _ => release.Task;
            Click(f, "saveButton"); Click(f, "saveButton");
            Require(service.Writes == 1 && !C<Button>(f, "saveButton").Enabled && !C<TableLayoutPanel>(f, "peopleLayout").Enabled);
            Require(service.Submitted is { TicketNumber: "UI-TICKET", StreetLandmark: "Fictional test street", DriverID: 1, VehicleID: 2, TrafficEnforcerID: 3, PlateConfiscated: true, Towed: false, Impounded: true });
            Require(service.Submitted!.ViolationDateTime.Kind == DateTimeKind.Unspecified && service.Submitted.Charges.Count == 2 && service.Submitted.Remarks == "Two\r\nlines");
            f.Close(); Require(!f.IsDisposed);
            release.SetResult(new(TicketSaveStatus.Success, "Saved", TicketTests.Receipt(service.Submitted)));
            await Until(() => C<Button>(f, "cancelButton").Text == "&Close");
            Require(C<TextBox>(f, "reviewTextBox").Text.Contains("3.00") && !C<Button>(f, "saveButton").Enabled);
            Click(f, "cancelButton"); Require(f.IsDisposed);
        });
        await suite.Check("Validation, conflict and known failure preserve draft; staged rows never show success", async () =>
        {
            foreach (var status in new[] { TicketSaveStatus.ValidationFailure, TicketSaveStatus.Conflict, TicketSaveStatus.TechnicalFailure, TicketSaveStatus.Cancelled, TicketSaveStatus.StagedForVerification })
            {
                var service = new FakeService { Save = _ => Task.FromResult(new TicketSaveResult(status, status.ToString(), Errors: new Dictionary<string, string> { ["StreetLandmark"] = "Review this field." })) };
                using var f = new TicketEditForm(service); f.Show(); await Fill(f); AddRow(f, 0); Tab(f, 4); Click(f, "saveButton");
                await Until(() => C<Button>(f, "cancelButton").Enabled);
                Require(!f.IsDisposed && C<TextBox>(f, "streetTextBox").Text == " Fictional test street " && C<Button>(f, "cancelButton").Text != "&Close");
                if (status == TicketSaveStatus.Conflict) { Tab(f, 4); Require(!C<Button>(f, "saveButton").Enabled); }
            }
        });
        await suite.Check("Uncertain save blocks retries; unresolved check freezes; absent restores explicit retry", async () =>
        {
            var service = new FakeService { Save = _ => Task.FromResult(new TicketSaveResult(TicketSaveStatus.Uncertain, "Unknown")) };
            using var f = new TicketEditForm(service); f.Show(); await Fill(f); AddRow(f, 0); Tab(f, 4); Click(f, "saveButton");
            Require(!C<Button>(f, "saveButton").Enabled && C<Button>(f, "checkSavedButton").Enabled);
            Click(f, "checkSavedButton"); Require(!C<Button>(f, "saveButton").Enabled);
            service.ReconcileStatus = TicketReconciliationStatus.Absent; Click(f, "checkSavedButton");
            Require(C<Button>(f, "saveButton").Enabled && service.Writes == 1 && C<TextBox>(f, "ticketNumberTextBox").Text == " ui-ticket ");
        });
        await suite.Check("Fresh recovery, matching/deleted and conflicting numbers have distinct safe states", async () =>
        {
            foreach (var status in new[] { TicketReconciliationStatus.Unresolved, TicketReconciliationStatus.Matching, TicketReconciliationStatus.Conflict })
            {
                var service = new FakeService { ReconcileStatus = status, Deleted = true };
                using var f = new TicketEditForm(service); f.Show(); await Fill(f); AddRow(f, 0); Tab(f, 4); Click(f, "checkSavedButton");
                Require(service.Writes == 0 && !C<Button>(f, "saveButton").Enabled);
                if (status == TicketReconciliationStatus.Matching) Require(C<TextBox>(f, "reviewTextBox").Text.Contains("deleted"));
            }
        });
        await suite.Check("New query and logout suppress old lookup and save completions", async () =>
        {
            var old = new TaskCompletionSource<TicketLookupResult<IReadOnlyList<DriverRecord>>>();
            var service = new FakeService { DriverLookup = (_, _) => old.Task }; using var f = new TicketEditForm(service); f.Show(); await Ready(f);
            Click(f, "driverSearchButton"); C<TextBox>(f, "licenseTextBox").Text = "changed";
            old.SetResult(new([FakeService.Driver], "", true)); await Task.Delay(60);
            Require(C<ComboBox>(f, "driverComboBox").Items.Count == 0);
            service.DriverLookup = null; await Fill(f); AddRow(f, 0); Tab(f, 4);
            var release = new TaskCompletionSource<TicketSaveResult>(); service.Save = _ => release.Task;
            Click(f, "saveButton"); service.Session.Clear(); await Until(() => f.IsDisposed);
            release.SetResult(new(TicketSaveStatus.Success, "Saved", TicketTests.Receipt(service.Submitted!))); await Task.Delay(60);
            Require(service.Disposed);
        });
        await suite.Check("Main opens one owned draft, reopens hidden unresolved state and logout disposes it", async () =>
        {
            var session = PersonnelTests.Session(); FakeService? service = null; int factories = 0;
            using var main = new MainForm(session, ticketFactory: () => { factories++; return service = new FakeService(session); },
                ticketReadFactory: () => TicketReadTests.Service(new(), session)); main.Show();
            Click(main, "ticketsButton"); var list = main.OwnedForms.OfType<TicketsForm>().Single();
            await TicketReadUiTests.Loaded(list); Click(list, "newButton");
            var f = main.OwnedForms.OfType<TicketEditForm>().Single(); await Fill(f); AddRow(f, 0); Tab(f, 4);
            service!.Save = _ => Task.FromResult(new TicketSaveResult(TicketSaveStatus.Uncertain, "Unknown")); Click(f, "saveButton");
            f.Hide(); list.Close(); Click(main, "ticketsButton");
            list = main.OwnedForms.OfType<TicketsForm>().Single(); await TicketReadUiTests.Loaded(list); Click(list, "newButton");
            Require(f.Visible && factories == 1 && main.OwnedForms.OfType<TicketEditForm>().Single() == f && !C<Button>(f, "saveButton").Enabled);
            session.Clear(); await Until(() => main.IsDisposed && f.IsDisposed); Require(service.Disposed);
        });
        await suite.Check("Minimum-size tabs retain fully visible toolbar buttons and keyboard field traversal", async () =>
        {
            using var f = new TicketEditForm(new FakeService()); f.Show(); await Fill(f); AddRow(f, 0);
            f.Size = f.MinimumSize;
            for (int tab = 0; tab < 5; tab++)
            {
                Tab(f, tab); Capture(f, suite.Directory, "ticket-minimum-tab-" + tab);
                foreach (string name in new[] { "backButton", "nextButton", "cancelButton", "catalogSearchButton", "previousPageButton", "nextPageButton", "removeChargeButton", "saveButton", "checkSavedButton" })
                {
                    var button = C<Button>(f, name);
                    if (button.Visible) Require(button.Parent!.ClientRectangle.Contains(button.Bounds));
                }
            }
            Tab(f, 0); C<TextBox>(f, "ticketNumberTextBox").Focus();
            Require(f.SelectNextControl(C<TextBox>(f, "ticketNumberTextBox"), true, true, true, true));
            Require(C<TextBox>(f, "licenseTextBox").Focused);
        });
    }

    internal sealed class FakeService : ITicketEntryService, ITicketPhotoEntryService
    {
        internal Func<string, CancellationToken, Task<TicketPhotoCaptureResult>>? CapturePhoto;
        public Task<TicketPhotoCaptureResult> CapturePhotoAsync(string path, CancellationToken token = default)
            => CapturePhoto?.Invoke(path, token) ?? Task.FromResult(new TicketPhotoCaptureResult(false, "No test photo store"));
        public Task<TicketPhotoResult> CheckPhotoAsync(CancellationToken token = default)
            => Task.FromResult(new TicketPhotoResult(TicketPhotoAvailability.Unavailable, "Test photo unavailable"));
        internal readonly SessionContext Session;
        private readonly AuthenticatedSession _identity;
        internal bool Disposed, FailGeography, Deleted;
        internal int Writes, CatalogSize = 52;
        internal TicketCreateRequest? Submitted;
        internal Func<TicketCreateRequest, Task<TicketSaveResult>>? Save;
        internal Func<string, CancellationToken, Task<TicketLookupResult<IReadOnlyList<DriverRecord>>>>? DriverLookup;
        internal TicketReconciliationStatus ReconcileStatus = TicketReconciliationStatus.Unresolved;
        public bool IsCurrent => !Disposed && ReferenceEquals(Session.Current, _identity);
        public bool RequiresReconciliation { get; private set; }
        public AuthenticatedSession? Encoder => IsCurrent ? _identity : null;
        public event EventHandler? SessionEnded;
        internal FakeService(SessionContext? session = null)
        { Session = session ?? PersonnelTests.Session(); _identity = Session.Current!; Session.SessionEnded += Ended; }
        private void Ended(object? sender, EventArgs e) => SessionEnded?.Invoke(this, e);
        internal static readonly DriverRecord Driver = new(1, new() { FirstName = "Violating", LastName = "Driver", LicenseNumber = "DRIVER-1" }, true, new(2026, 1, 1), null, "Student", "NCR", null, "Manila", "Barangay 101", 30);
        internal static readonly VehicleRecord Vehicle = new(2, new("ABC123", "Sedan", "Blue", "Fictional make", "OWNER-2"), true, new(2026, 1, 1), null, "Different Owner", false, false);
        internal static readonly TrafficEnforcerRecord Enforcer = new(3, new("BADGE-3", "Fictional", null, "Enforcer", null), true, new(2026, 1, 1), null);
        public Task<TicketLookupResult<IReadOnlyList<DriverRecord>>> FindDriversAsync(string license, CancellationToken token = default)
            => DriverLookup?.Invoke(license, token) ?? Task.FromResult(new TicketLookupResult<IReadOnlyList<DriverRecord>>(license == "changed" ? [] : [Driver, Driver with { DriverID = 9, IsActive = false }], "", true));
        public Task<TicketLookupResult<IReadOnlyList<VehicleRecord>>> FindVehiclesAsync(string plate, CancellationToken token = default)
            => Task.FromResult(new TicketLookupResult<IReadOnlyList<VehicleRecord>>([Vehicle], "", true));
        public Task<TicketLookupResult<IReadOnlyList<TrafficEnforcerRecord>>> FindEnforcersAsync(string badge, string name, CancellationToken token = default)
            => Task.FromResult(new TicketLookupResult<IReadOnlyList<TrafficEnforcerRecord>>([Enforcer], "", true));
        public Task<TicketLookupResult<ViolationPage>> FindViolationsAsync(string text, int page = 1, string category = "", CancellationToken token = default)
        {
            var rows = Enumerable.Range(1, CatalogSize).Select(i => new ViolationRecord(i,
                new($"CODE-{i:D3}", $"Full violation name {i} — manual second offense tier", $"Full description {i}", "Driving Behavior", i), true, new(2026, 1, 1), null, false)).ToList();
            var selected = rows.Skip((page - 1) * 50).Take(50).ToList();
            selected.Add(new(9999, new("INACTIVE", "Inactive demo", "Not selectable", "Demo", 999), false, new(2026, 1, 1), null, false));
            return Task.FromResult(new TicketLookupResult<ViolationPage>(new(selected, rows.Count, page), "", true));
        }
        public Task<TicketLookupResult<IReadOnlyList<GeographicOption>>> ManilaBarangaysAsync(CancellationToken token = default)
            => Task.FromResult(new TicketLookupResult<IReadOnlyList<GeographicOption>>(FailGeography ? null : [new("101", "Barangay 101"), new("102", "Barangay 102")], "Retry geography", !FailGeography));
        public async Task<TicketSaveResult> CreateAsync(TicketCreateRequest request, CancellationToken token = default)
        {
            Writes++; Submitted = request;
            var result = Save is null ? new(TicketSaveStatus.Success, "Saved", TicketTests.Receipt(request)) : await Save(request);
            RequiresReconciliation = result.RequiresReconciliation; return result;
        }
        public Task<TicketReconciliationResult> ReconcileAsync(TicketCreateRequest request, CancellationToken token = default)
        {
            RequiresReconciliation = ReconcileStatus is TicketReconciliationStatus.Unresolved or TicketReconciliationStatus.Busy;
            return Task.FromResult(new TicketReconciliationResult(ReconcileStatus, ReconcileStatus.ToString(), ReconcileStatus == TicketReconciliationStatus.Matching ? TicketTests.Receipt(request) : null, Deleted));
        }
        public void Dispose() { Disposed = true; Session.SessionEnded -= Ended; }
    }
}

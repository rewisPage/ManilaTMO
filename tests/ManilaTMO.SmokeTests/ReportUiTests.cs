using ManilaTMO.WinForms.Forms;
using ManilaTMO.WinForms.Models;
using ManilaTMO.WinForms.Services;
using static ManilaTMO.SmokeTests.AuthenticationTests;
using static ManilaTMO.SmokeTests.TicketUiTests;

namespace ManilaTMO.SmokeTests;

internal static class ReportUiTests
{
    private static void Require(bool condition, string message = "Report Center assertion failed")
    { if (!condition) { Console.WriteLine(message); throw new InvalidOperationException(message); } }
    internal static T V<T>(ReportsForm f, string suffix) where T : Control
    {
        var tab = C<TabControl>(f, "managementTabs").SelectedTab!;
        return C<T>(tab, tab.Name[..^3] + suffix);
    }
    internal static async Task Ready(ReportsForm f) => await Until(() => V<Button>(f, "ApplyButton").Enabled);
    internal static async Task Select(ReportsForm f, ReportId id)
    {
        C<TabControl>(f, "managementTabs").SelectedIndex = id <= ReportId.R03 ? 0 : id <= ReportId.R05 ? 1 : id == ReportId.R06 ? 2 : id <= ReportId.R08 ? 3 : 4;
        await Ready(f);
        V<ComboBox>(f, "ReportComboBox").SelectedItem = ReportDefinition.Get(id);
        await Ready(f);
    }
    internal static void ClickActive(ReportsForm f, string suffix) => V<Button>(f, suffix).PerformClick();
    internal static int Cells(ReportsForm f, bool exportEnabled = false)
    {
        var s = f.CurrentSnapshot ?? throw new Exception("Missing snapshot");
        var grid = V<DataGridView>(f, "Grid"); int original = f.CurrentPageIndex;
        while (f.CurrentPageIndex > 0) ClickActive(f, "PreviousButton");
        Require(grid.Columns.Count == s.Columns.Count && grid.VirtualMode && grid.ReadOnly && !grid.AutoGenerateColumns);
        Require(!grid.AllowUserToAddRows && !grid.AllowUserToDeleteRows && !grid.AllowUserToOrderColumns);
        int visited = 0;
        do
        {
            int start = f.CurrentPageIndex * 50;
            Require(grid.RowCount == Math.Min(50, s.Rows.Count - start));
            for (int col = 0; col < s.Columns.Count; col++)
            {
                var descriptor = s.Columns[col];
                Require(grid.Columns[col].Name == descriptor.Key && grid.Columns[col].HeaderText == descriptor.Header
                    && grid.Columns[col].ValueType == descriptor.DataType && grid.Columns[col].SortMode == DataGridViewColumnSortMode.NotSortable);
                for (int row = 0; row < grid.RowCount; row++)
                {
                    Require(Equals(grid[col, row].Value, descriptor.GetValue(s.Rows[start + row])), $"Raw mismatch {s.ReportId} {start + row}/{col}");
                    Require((string?)grid[col, row].FormattedValue == descriptor.FormatValue(s.Rows[start + row]), $"Format mismatch {s.ReportId} {start + row}/{col}");
                }
            }
            visited += grid.RowCount;
            if (!V<Button>(f, "NextButton").Enabled) break;
            ClickActive(f, "NextButton");
        } while (true);
        Require(visited == s.Rows.Count && ReferenceEquals(s, f.CurrentSnapshot), "Paging must retain the full immutable snapshot");
        while (f.CurrentPageIndex > 0) ClickActive(f, "PreviousButton");
        while (f.CurrentPageIndex < original) ClickActive(f, "NextButton");
        Require(V<Button>(f, "ExportButton").Enabled == exportEnabled && V<Label>(f, "TitleLabel").Text == s.Title);
        foreach (string filter in s.FilterDescriptions) Require(V<Label>(f, "AppliedLabel").Text.Contains(filter));
        Require(V<Label>(f, "UpdatedLabel").Text.Contains("Manila"));
        return visited;
    }
    internal static async Task RunAsync(Suite suite)
    {
        await suite.Check("Designer constructors create five named tab pages without services; runtime rejects missing session", async () =>
        {
            using var f = new ReportsForm();
            Require(C<TabControl>(f, "managementTabs").TabCount == 5);
            Require(new[] { "Drivers", "Vehicles", "Agency Personnel", "Violation Catalog", "Driver Violations" }.SequenceEqual(C<TabControl>(f, "managementTabs").TabPages.Cast<TabPage>().Select(t => t.Text)));
            f.Show(); await Until(() => f.IsDisposed);
        });
        await suite.Check("All ten report variants auto-load with exact columns, every cell, formats and defaults", async () =>
        {
            var service = new FakeService(); using var f = new ReportsForm(service); f.Show(); await Ready(f);
            Require(service.Requests.Count == 1 && f.CurrentSnapshot!.ReportId == ReportId.R01);
            foreach (var definition in ReportDefinition.All)
            {
                await Select(f, definition.Id); Cells(f);
                Require(f.CurrentSnapshot!.AppliedFilters.Status == definition.DefaultStatus);
                Require(V<ComboBox>(f, "ReportComboBox").Items.Count == (definition.Id <= ReportId.R03 ? 3 : definition.Id == ReportId.R06 ? 1 : 2));
                if (definition.Id >= ReportId.R09) Require(f.CurrentSnapshot.TotalCount == 5 && V<Label>(f, "CountLabel").Text.Contains("2 tickets"));
            }
        });
        await suite.Check("Tab state retains results, report choice, pending inputs and page while refresh uses applied filters", async () =>
        {
            var service = new FakeService(); using var f = new ReportsForm(service); f.Show(); await Ready(f);
            V<TextBox>(f, "SearchTextBox").Text = "  0001  "; await f.LoadReportAsync();
            var snapshot = f.CurrentSnapshot; int calls = service.Requests.Count;
            V<TextBox>(f, "SearchTextBox").Text = "not applied";
            Require(ReferenceEquals(snapshot, f.CurrentSnapshot) && !C<Button>(f, "refreshButton").Enabled && V<Label>(f, "StatusLabel").Text.Contains("Not applied"));
            await Select(f, ReportId.R04); C<TabControl>(f, "managementTabs").SelectedIndex = 0; await Ready(f);
            Require(ReferenceEquals(snapshot, f.CurrentSnapshot) && V<TextBox>(f, "SearchTextBox").Text == "not applied" && service.Requests.Count == calls + 1);
            V<TextBox>(f, "SearchTextBox").Text = "0001";
            Require(C<Button>(f, "refreshButton").Enabled); Click(f, "refreshButton"); await Ready(f);
            Require(service.Requests.Last().Search == "0001");
            ClickActive(f, "ResetButton"); await Ready(f);
            Require(V<TextBox>(f, "SearchTextBox").Text == "" && f.CurrentSnapshot is not null && f.CurrentSnapshot.AppliedFilters.Search == "");
        });
        await suite.Check("Management search fields and optional report filters produce only the intended request", async () =>
        {
            var service = new FakeService(); using var f = new ReportsForm(service); f.Show(); await Ready(f);
            foreach (var id in Enum.GetValues<ReportId>().Where(id => id < ReportId.R09))
            {
                await Select(f, id); V<TextBox>(f, "SearchTextBox").Text = "  Niño  "; await f.LoadReportAsync();
                Require(service.Requests.Last().Search == "  Niño  " && f.CurrentSnapshot!.AppliedFilters.Search == "Niño");
                Require(f.CurrentSnapshot!.AppliedFilters.DriverId is null);
            }
            await Select(f, ReportId.R01); V<CheckBox>(f, "AgeCheckBox").Checked = true; V<NumericUpDown>(f, "AgeNumeric").Value = 42; await f.LoadReportAsync(); Require(f.CurrentSnapshot!.AppliedFilters.Age == 42);
            await Select(f, ReportId.R03); Require(!V<Panel>(f, "AgePanel").Visible && V<Panel>(f, "GenderPanel").Visible); V<ComboBox>(f, "GenderComboBox").SelectedIndex = 1; await f.LoadReportAsync(); Require(f.CurrentSnapshot!.AppliedFilters is { Age: null, Gender: "Choice" });
            await Select(f, ReportId.R08); V<CheckBox>(f, "MinimumFineCheckBox").Checked = V<CheckBox>(f, "MaximumFineCheckBox").Checked = true;
            V<NumericUpDown>(f, "MinimumFineNumeric").Value = 0; V<NumericUpDown>(f, "MaximumFineNumeric").Value = 1234.50M; await f.LoadReportAsync();
            Require(f.CurrentSnapshot!.AppliedFilters is { MinimumFine: 0M, MaximumFine: 1234.50M });
        });
        await suite.Check("Driver history requires explicit identity selection; namesakes and inactive drivers stay distinct", async () =>
        {
            var service = new FakeService(); using var f = new ReportsForm(service); f.Show(); await Ready(f); await Select(f, ReportId.R09);
            var initial = f.CurrentSnapshot; V<TextBox>(f, "SearchTextBox").Text = "Niño"; int calls = service.Requests.Count;
            await f.LoadReportAsync(); Require(service.Requests.Count == calls && ReferenceEquals(initial, f.CurrentSnapshot));
            await f.FindDriversAsync();
            Require(service.Requests.Last() is { ReportId: ReportId.R01, Status: ReportStatusFilter.All, Search: "Niño" });
            var combo = V<ComboBox>(f, "DriverComboBox"); Require(combo.Items.Count == 3 && combo.SelectedIndex == 0);
            Require(((ReportDriverSelection)combo.Items[1]!).Label.Contains("0001") && ((ReportDriverSelection)combo.Items[2]!).Label.Contains("0002"));
            await f.LoadReportAsync(); Require(ReferenceEquals(initial, f.CurrentSnapshot));
            combo.SelectedIndex = 2; await f.LoadReportAsync(); Cells(f);
            Require(f.CurrentSnapshot!.AppliedFilters.DriverId == 2 && f.CurrentSnapshot.AppliedDriver!.LicenseNumber == "0002" && f.CurrentSnapshot.TotalCount == 3);
            Require(f.CurrentSnapshot.Rows.Cast<DriverViolationReportRow>().All(r => r.DriverLicenseNumber == "0002"));
            Require(V<Label>(f, "CountLabel").Text.Contains("1 tickets") && V<Label>(f, "AppliedLabel").Text.Contains("0002"));
            var selected = f.CurrentSnapshot; V<TextBox>(f, "SearchTextBox").Text = "Changed";
            Require(combo.SelectedIndex == 0 && !C<Button>(f, "refreshButton").Enabled && ReferenceEquals(selected, f.CurrentSnapshot));
            ClickActive(f, "ClearDriverButton"); await f.LoadReportAsync(); Require(f.CurrentSnapshot!.AppliedFilters.DriverId is null && f.CurrentSnapshot.TotalCount == 5);
        });
        await suite.Check("Driver and location identities enrich the same applied snapshot, preserving inclusive dates", async () =>
        {
            using var f = new ReportsForm(new FakeService()); f.Show(); await Ready(f); await Select(f, ReportId.R10);
            V<TextBox>(f, "SearchTextBox").Text = "0001"; await f.FindDriversAsync(); V<ComboBox>(f, "DriverComboBox").SelectedIndex = 1;
            V<ComboBox>(f, "BarangayComboBox").SelectedIndex = 1; V<TextBox>(f, "StreetTextBox").Text = "  Niño  ";
            V<DateTimePicker>(f, "FromDatePicker").Value = new(2026, 1, 1); V<DateTimePicker>(f, "FromDatePicker").Checked = true;
            V<DateTimePicker>(f, "ThroughDatePicker").Value = new(2026, 1, 2); V<DateTimePicker>(f, "ThroughDatePicker").Checked = true;
            await f.LoadReportAsync(); Cells(f);
            Require(f.CurrentSnapshot!.AppliedFilters is { DriverId: 1, BarangayId: 1, Street: "Niño", FromDate: not null, ToDate: not null });
            Require(f.CurrentSnapshot.AppliedDriver!.LicenseNumber == "0001" && f.CurrentSnapshot.AppliedBarangayLabel == "Barangay 001");
        });
        await suite.Check("Invalid date/fine bounds remain local; empty and failure outcomes recover without false success", async () =>
        {
            var service = new FakeService(); using var f = new ReportsForm(service); f.Show(); await Ready(f); await Select(f, ReportId.R09);
            V<DateTimePicker>(f, "FromDatePicker").Value = new(2026, 1, 2); V<DateTimePicker>(f, "FromDatePicker").Checked = true;
            V<DateTimePicker>(f, "ThroughDatePicker").Value = new(2026, 1, 1); V<DateTimePicker>(f, "ThroughDatePicker").Checked = true;
            int calls = service.Requests.Count; await f.LoadReportAsync(); Require(service.Requests.Count == calls);
            await Select(f, ReportId.R08); V<CheckBox>(f, "MinimumFineCheckBox").Checked = V<CheckBox>(f, "MaximumFineCheckBox").Checked = true;
            V<NumericUpDown>(f, "MinimumFineNumeric").Value = 2; V<NumericUpDown>(f, "MaximumFineNumeric").Value = 1;
            calls = service.Requests.Count; await f.LoadReportAsync(); Require(service.Requests.Count == calls);
            ClickActive(f, "ResetButton"); await Ready(f);
            foreach (var status in new[] { ReportLoadStatus.TechnicalFailure, ReportLoadStatus.ValidationFailure, ReportLoadStatus.Cancelled })
            { service.Load = (_, _) => Task.FromResult(new ReportResult<ReportSnapshot>(status, Message: "Retry report")); await f.LoadReportAsync(); Require(f.CurrentSnapshot is null && V<DataGridView>(f, "Grid").RowCount == 0); }
            service.Load = (r, _) => Task.FromResult(Success(r, [])); await f.LoadReportAsync(); Cells(f); Require(V<Label>(f, "StatusLabel").Text.Contains("No matching") && V<Label>(f, "PageLabel").Text == "No pages");
            service.Load = null; await f.LoadReportAsync(); Cells(f);
        });
        await suite.Check("Cancel and report switch reject stale loads from a provider that ignores cancellation", async () =>
        {
            var service = new FakeService(); using var f = new ReportsForm(service); f.Show(); await Ready(f);
            foreach (bool change in new[] { false, true })
            {
                var pending = new TaskCompletionSource<ReportResult<ReportSnapshot>>(); CancellationToken token = default;
                service.Load = (r, t) => { token = t; return pending.Task; }; var task = f.LoadReportAsync();
                Require(V<Button>(f, "CancelButton").Visible && !V<Button>(f, "ApplyButton").Enabled);
                service.Load = null;
                if (change) { V<ComboBox>(f, "ReportComboBox").SelectedItem = ReportDefinition.Get(ReportId.R02); await Ready(f); }
                else ClickActive(f, "CancelButton");
                Require(token.IsCancellationRequested); var current = f.CurrentSnapshot;
                pending.SetResult(Success(new(ReportId.R01))); await task;
                Require(ReferenceEquals(current, f.CurrentSnapshot));
            }
        });
        await suite.Check("Tab switch cancels pending work; returning retains a retryable state", async () =>
        {
            var service = new FakeService(); using var f = new ReportsForm(service); f.Show(); await Ready(f);
            var pending = new TaskCompletionSource<ReportResult<ReportSnapshot>>(); service.Load = (_, _) => pending.Task; var task = f.LoadReportAsync(); service.Load = null;
            await Select(f, ReportId.R04); var vehicle = f.CurrentSnapshot; pending.SetResult(Success(new(ReportId.R01))); await task;
            Require(ReferenceEquals(vehicle, f.CurrentSnapshot)); C<TabControl>(f, "managementTabs").SelectedIndex = 0; await Ready(f);
            Require(f.CurrentSnapshot is null && V<Label>(f, "StatusLabel").Text.Contains("cancelled")); await f.LoadReportAsync(); Cells(f);
        });
        await suite.Check("Driver lookup failure, zero matches and stale lookup completion cannot select the wrong person", async () =>
        {
            var service = new FakeService(); using var f = new ReportsForm(service); f.Show(); await Ready(f); await Select(f, ReportId.R09);
            V<TextBox>(f, "SearchTextBox").Text = "Niño";
            service.Load = (_, _) => Task.FromResult(new ReportResult<ReportSnapshot>(ReportLoadStatus.TechnicalFailure));
            await f.FindDriversAsync(); Require(V<ComboBox>(f, "DriverComboBox").Items.Count == 1);
            service.Load = (r, _) => Task.FromResult(Success(r, [])); await f.FindDriversAsync(); Require(V<Label>(f, "StatusLabel").Text.Contains("No matching"));
            var pending = new TaskCompletionSource<ReportResult<ReportSnapshot>>(); service.Load = (_, _) => pending.Task; var task = f.FindDriversAsync();
            V<TextBox>(f, "SearchTextBox").Text = "0002"; pending.SetResult(Success(new(ReportId.R01, ReportStatusFilter.All, Search: "Niño"))); await task;
            Require(V<ComboBox>(f, "DriverComboBox").Items.Count == 1);
            service.Load = null; await f.FindDriversAsync(); Require(V<ComboBox>(f, "DriverComboBox").Items.Count == 2);
        });
        await suite.Check("Filter lookup failure retries and stale lookup choices cannot affect another report", async () =>
        {
            var service = new FakeService(); using var f = new ReportsForm(service); f.Show(); await Ready(f);
            service.Options = (_, _) => Task.FromResult(new ReportResult<IReadOnlyList<ReportOption>>(ReportLoadStatus.TechnicalFailure));
            await Select(f, ReportId.R03); Require(f.CurrentSnapshot is null); service.Options = null; await f.LoadReportAsync(); Cells(f);
            var pending = new TaskCompletionSource<ReportResult<IReadOnlyList<ReportOption>>>(); service.Options = (_, _) => pending.Task;
            V<ComboBox>(f, "ReportComboBox").SelectedItem = ReportDefinition.Get(ReportId.R01);
            await Ready(f); V<ComboBox>(f, "ReportComboBox").SelectedItem = ReportDefinition.Get(ReportId.R03);
            service.Options = null; await Select(f, ReportId.R04); var current = f.CurrentSnapshot;
            pending.SetResult(new(ReportLoadStatus.Success, [new("late", "Late")])); await Task.Delay(40);
            Require(ReferenceEquals(current, f.CurrentSnapshot)); Cells(f);
        });
        await suite.Check("Logout and close suppress pending work and dispose protected services", async () =>
        {
            foreach (bool logout in new[] { true, false })
            {
                var service = new FakeService(); using var f = new ReportsForm(service); f.Show(); await Ready(f);
                var pending = new TaskCompletionSource<ReportResult<ReportSnapshot>>(); service.Load = (_, _) => pending.Task; var task = f.LoadReportAsync();
                if (logout) service.Session.Clear(); else f.Close(); await Until(() => f.IsDisposed);
                pending.SetResult(Success(new(ReportId.R01))); await task; Require(service.Disposed && f.CurrentSnapshot is null);
            }
        });
        await suite.Check("Main retains one owned Report Center and creates a fresh service after close", async () =>
        {
            var session = PersonnelTests.Session(); var services = new List<FakeService>();
            using var main = new MainForm(session, reportFactory: () => { var s = new FakeService(session); services.Add(s); return s; }); main.Show();
            Click(main, "reportsButton"); var first = main.OwnedForms.OfType<ReportsForm>().Single(); await Ready(first);
            first.Hide(); Click(main, "reportsButton"); Require(first.Visible && services.Count == 1);
            first.Close(); Click(main, "reportsButton"); var second = main.OwnedForms.OfType<ReportsForm>().Single(); await Ready(second);
            Require(services.Count == 2 && services[0].Disposed); session.Clear(); await Until(() => second.IsDisposed && main.IsDisposed); Require(services[1].Disposed);
        });
        await suite.Check("All 2003 rows survive 41 pages; no missing, duplicated or reordered cells and no extra queries", async () =>
        {
            var service = new FakeService();
            using var f = new ReportsForm(service); f.Show(); await Ready(f); await Select(f, ReportId.R09);
            service.Load = (r, _) => Task.FromResult(Success(r, Enumerable.Range(1, 2003).Select(i => (ReportRow)Charge(i, 1))));
            await f.LoadReportAsync(); int calls = service.Requests.Count; Cells(f); Require(calls == service.Requests.Count);
            for (int i = 0; i < 40; i++) ClickActive(f, "NextButton");
            Require(f.CurrentPageIndex == 40 && V<DataGridView>(f, "Grid").RowCount == 3 && !V<Button>(f, "NextButton").Enabled);
            var grid = V<DataGridView>(f, "Grid"); grid.CurrentCell = grid[3, 2]; ClickActive(f, "DetailsButton");
            Require(V<TextBox>(f, "DetailsTextBox").Text.Contains("2003") && V<Label>(f, "CountLabel").Text.Contains("2,003"));
            await Select(f, ReportId.R04); C<TabControl>(f, "managementTabs").SelectedIndex = 4; await Ready(f);
            Require(f.CurrentPageIndex == 40 && f.CurrentSnapshot!.TotalCount == 2003);
            ClickActive(f, "ResetButton"); await Ready(f); Require(f.CurrentPageIndex == 0);
        });
        await suite.Check("All five tabs render at normal/minimum sizes with visible filters, actions and expandable details", async () =>
        {
            using var f = new ReportsForm(new FakeService()); f.Show(); await Ready(f);
            // The owner's startup layout may be maximized; exercise actual requested sizes.
            f.WindowState = FormWindowState.Normal;
            foreach (var id in new[] { ReportId.R03, ReportId.R05, ReportId.R06, ReportId.R08, ReportId.R10 })
            {
                await Select(f, id); Cells(f);
                foreach (bool minimum in new[] { false, true })
                {
                    f.Size = minimum ? f.MinimumSize : new Size(1396, 889); await Task.Delay(60);
                    Capture(f, suite.Directory, id + (minimum ? "-minimum" : "-normal"));
                    var flow = V<FlowLayoutPanel>(f, "FiltersLayout");
                    if (id < ReportId.R09) Require(V<Label>(f, "StatusLabel").Parent == V<TableLayoutPanel>(f, "Layout") && string.Equals(V<Label>(f, "StatusFilterLabel").Text, "Status", StringComparison.OrdinalIgnoreCase));
                    foreach (Control panel in flow.Controls) if (panel.Visible) Require(flow.ClientRectangle.Contains(panel.Bounds), panel.Name + " clipped");
                    Require(V<DataGridView>(f, "Grid").Height >= 100);
                    foreach (var suffix in new[] { "ApplyButton", "ResetButton", "ExportButton", "PreviousButton", "NextButton", "DetailsButton" })
                    { var button = V<Button>(f, suffix); Require(button.Parent!.ClientRectangle.Contains(button.Bounds), suffix + " clipped"); }
                }
            }
            var grid = V<DataGridView>(f, "Grid"); grid.CurrentCell = grid[1, 0]; ClickActive(f, "DetailsButton");
            Require(V<TextBox>(f, "DetailsTextBox").Visible && V<TextBox>(f, "DetailsTextBox").ReadOnly && V<TextBox>(f, "DetailsTextBox").Text.Contains("Niño"));
            Capture(f, suite.Directory, "R10-full-cell");
        });
    }
    internal static ReportResult<ReportSnapshot> Success(ReportRequest request, IEnumerable<ReportRow>? rows = null)
        => new(ReportLoadStatus.Success, new(ReportService.Normalize(request)!, rows ?? Rows(request), new(2026, 12, 7, 12, 0, 0, TimeSpan.FromHours(8)), new(2026, 12, 7, 12, 0, 1, TimeSpan.FromHours(8))));
    private static DriverViolationReportRow Charge(int id, int ticket) => new(id, ticket, new(2026, 1, ticket, 23, 59, 59), "000" + ticket, id, "Recorded charge " + id, 1234.50M,
        "Barangay 001", "Niño / 道路 — " + new string('X', 240), ticket == 1 ? "0001" : "0002", "Niño Dela Cruz", "001PLATE", "000PERSONNEL", "Encoder Name");
    private static IEnumerable<ReportRow> Rows(ReportRequest request)
    {
        var drivers = new[] { new DriverAgeReportRow(1, "0001", "Niño Dela Cruz", "Student", new(1984, 12, 7), 42, true),
            new DriverAgeReportRow(2, "0002", "Niño Dela Cruz", "Professional", new(1984, 12, 7), 42, false) };
        return request.ReportId switch
        {
            ReportId.R01 => drivers.Where(d => d.DriverName.Contains(request.Search.Trim(), StringComparison.OrdinalIgnoreCase) || d.LicenseNumber.Contains(request.Search.Trim(), StringComparison.OrdinalIgnoreCase)),
            ReportId.R02 => [new MunicipalityReportRow("0012345678", "Manila", null, "NCR")],
            ReportId.R03 => [new DriverGenderReportRow(1, "Other", "0001", "Niño Dela Cruz", false)],
            ReportId.R04 or ReportId.R05 => [new VehicleReportRow(1, "Blue", "001PLATE", "Sedan", "Make", "000OWNER", "Registered Owner", false)],
            ReportId.R06 => [new PersonnelReportRow(1, "000PERSONNEL", "Dela Cruz", "Niño", null, null, false)],
            ReportId.R07 or ReportId.R08 => [new ViolationReportRow(1, "000CODE", "Long violation name", "Niño / 道路 — " + new string('X', 600), "Choice", 1234.50M, true)],
            _ => new[] { Charge(1, 1), Charge(2, 1), Charge(3, 2), Charge(4, 2), Charge(5, 2) }.Where(r => request.DriverId is null || r.DriverLicenseNumber == (request.DriverId == 1 ? "0001" : "0002"))
        };
    }
    internal sealed class FakeService : IReportService
    {
        internal readonly SessionContext Session;
        private readonly AuthenticatedSession? _identity;
        internal bool Disposed;
        internal readonly List<ReportRequest> Requests = [];
        internal Func<ReportRequest, CancellationToken, Task<ReportResult<ReportSnapshot>>>? Load;
        internal Func<ReportLookup, CancellationToken, Task<ReportResult<IReadOnlyList<ReportOption>>>>? Options;
        public bool IsCurrent => !Disposed && _identity is not null && ReferenceEquals(Session.Current, _identity);
        public event EventHandler? SessionEnded;
        internal FakeService(SessionContext? session = null) { Session = session ?? PersonnelTests.Session(); _identity = Session.Current; Session.SessionEnded += Ended; }
        private void Ended(object? sender, EventArgs e) => SessionEnded?.Invoke(this, e);
        public Task<ReportResult<ReportSnapshot>> LoadAsync(ReportRequest r, CancellationToken token = default)
        { Requests.Add(r); return Load?.Invoke(r, token) ?? Task.FromResult(Success(r)); }
        public Task<ReportResult<IReadOnlyList<ReportOption>>> OptionsAsync(ReportLookup lookup, CancellationToken token = default)
            => Options?.Invoke(lookup, token) ?? Task.FromResult(new ReportResult<IReadOnlyList<ReportOption>>(ReportLoadStatus.Success, [new(lookup == ReportLookup.ManilaBarangay ? "1" : "Choice", lookup == ReportLookup.ManilaBarangay ? "Barangay 001" : "Choice")]));
        public void Dispose() { Disposed = true; Session.SessionEnded -= Ended; }
    }
}


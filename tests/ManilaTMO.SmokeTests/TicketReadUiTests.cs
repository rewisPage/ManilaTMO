using ManilaTMO.WinForms.Forms;
using ManilaTMO.WinForms.Models;
using ManilaTMO.WinForms.Services;
using static ManilaTMO.SmokeTests.AuthenticationTests;
using static ManilaTMO.SmokeTests.TicketReadTests;
using static ManilaTMO.SmokeTests.TicketUiTests;

namespace ManilaTMO.SmokeTests;

internal static class TicketReadUiTests
{
    internal static async Task Loaded(TicketsForm f) => await Until(() => C<Label>(f, "pageLabel").Text.Length > 0);
    internal static async Task RunAsync(Suite suite)
    {
        await suite.Check("Designer constructors retain explicit typed columns and SQL-free controls", () =>
        {
            using var f = new TicketsForm(); using var d = new TicketDetailsForm();
            foreach (var (form, name, type, fields) in new[] {
                ((Form)f, "grid", typeof(TicketListRow), new[] {"TicketNumber","ViolationDateTime","DriverName","LicenseNumber","PlateNumber","EnforcerName","Location","ChargeCount","TotalRecordedFine","EncoderName","EncodedAt"}),
                (d, "chargesGrid", typeof(TicketChargeDetail), new[] {"ViolationID","ViolationCode","ViolationNameAtRecording","FineAmountAtRecording"}) })
            {
                var grid = C<DataGridView>(form, name);
                Require(grid.ReadOnly && !grid.AutoGenerateColumns && grid.Columns.Count == fields.Length);
                Require(grid.DataSource is BindingSource b && b.DataSource is Type t && t == type);
                Require(grid.Columns.Cast<DataGridViewColumn>().Select(c => c.DataPropertyName).SequenceEqual(fields));
                Require(grid.Columns.Cast<DataGridViewColumn>().All(c => c.SortMode == DataGridViewColumnSortMode.NotSortable));
            }
            Require(C<TabControl>(d, "tabs").TabCount == 3 && C<TextBox>(d, "peopleTextBox").ReadOnly);
        });
        await suite.Check("Unbound views close safely", async () =>
        {
            using var f = new TicketsForm(); f.Show(); await Until(() => f.IsDisposed);
            using var d = new TicketDetailsForm(); d.Show(); await Until(() => d.IsDisposed);
        });
        await suite.Check("Populated cells, explicit filters, invalid IDs and reset", async () =>
        {
            var repo = new FakeRepository(); using var f = new TicketsForm(Service(repo), () => Service(new())); f.Show(); await Loaded(f);
            var grid = C<DataGridView>(f, "grid");
            Require(grid.Rows.Count == 1 && (string)grid.Rows[0].Cells[0].Value == Row.TicketNumber && (decimal)grid.Rows[0].Cells[8].Value == 25m);
            Require(!C<Button>(f, "viewButton").Enabled);
            C<TextBox>(f, "ticketNumberTextBox").Text = "READ-71"; C<TextBox>(f, "violationTextBox").Text = "401";
            var date = C<DateTimePicker>(f, "incidentDatePicker"); date.Value = new(2026, 1, 2); date.Checked = true;
            C<TextBox>(f, "locationTextBox").Text = "Street";
            Require(repo.SearchCalls == 1); Click(f, "searchButton"); await Loaded(f);
            Require(repo.LastSearch == new TicketSearch("READ-71", 401, new(2026, 1, 2), "Street"));
            C<TextBox>(f, "violationTextBox").Text = "2147483648"; int calls = repo.SearchCalls; Click(f, "searchButton");
            Require(repo.SearchCalls == calls && grid.Rows.Count == 0);
            Click(f, "clearButton"); await Loaded(f); Require(repo.LastSearch == new TicketSearch() && !date.Checked);
            Capture(f, suite.Directory, "tickets-default");
        });
        await suite.Check("Paging uses applied filters and resets selection", async () =>
        {
            var repo = new FakeRepository { Search = s => Task.FromResult(new TicketReadResult<TicketPage>(TicketReadStatus.Success,
                new(Enumerable.Range(1, s.Page == 1 ? 50 : 1).Select(i => Row with { TicketID = i, TicketNumber = "PAGE-" + s.Page + "-" + i }).ToList(), 51, s.Page))) };
            using var f = new TicketsForm(Service(repo), () => Service(new())); f.Show(); await Loaded(f);
            C<TextBox>(f, "locationTextBox").Text = "unapplied";
            Click(f, "nextButton"); await Loaded(f);
            Require(repo.LastSearch!.Page == 2 && repo.LastSearch.Location == "" && C<DataGridView>(f, "grid").Rows.Count == 1);
            Require(!C<Button>(f, "nextButton").Enabled && C<Button>(f, "previousButton").Enabled && !C<Button>(f, "viewButton").Enabled);
            Click(f, "clearButton"); await Loaded(f); Require(repo.LastSearch.Page == 1);
        });
        await suite.Check("Older searches cannot overwrite newer results or repopulate closed windows", async () =>
        {
            var first = new TaskCompletionSource<TicketReadResult<TicketPage>>(); var repo = new FakeRepository { Search = _ => first.Task };
            using var f = new TicketsForm(Service(repo), () => Service(new())); f.Show();
            await Until(() => repo.SearchCalls == 1);
            repo.Search = _ => Task.FromResult(new TicketReadResult<TicketPage>(TicketReadStatus.Success, new([], 0, 1)));
            Click(f, "clearButton"); await Loaded(f); first.SetResult(new(TicketReadStatus.Success, new([Row], 1, 1)));
            await Task.Delay(40); Require(C<DataGridView>(f, "grid").Rows.Count == 0 && C<Label>(f, "statusLabel").Text.Contains("No tickets"));
            var late = new TaskCompletionSource<TicketReadResult<TicketPage>>(); repo.Search = _ => late.Task;
            var pending = f.RefreshRecordsAsync(); f.Close(); late.SetResult(new(TicketReadStatus.Success, new([Row], 1, 1))); await pending; Require(f.IsDisposed);
        });
        await suite.Check("Details show all snapshots, independent owner, flags and unavailable media", async () =>
        {
            var photos = new FakePhotos { Load = _ => Task.FromResult(new TicketPhotoResult(TicketPhotoAvailability.Unavailable, "Missing optional photo")) };
            using var f = new TicketDetailsForm(Service(new(), photos: photos), 71); f.Show();
            await Until(() => C<Label>(f, "photoStatusLabel").Text == "Missing optional photo");
            Require(C<TextBox>(f, "peopleTextBox").Text.Contains("Violating Driver") && C<TextBox>(f, "peopleTextBox").Text.Contains("Different Owner"));
            var grid = C<DataGridView>(f, "chargesGrid"); Require(grid.Rows.Count == 2 && (string)grid.Rows[0].Cells[2].Value == "Recorded first name");
            Require((decimal)grid.Rows[0].Cells[3].Value == 12.5m && C<Label>(f, "totalLabel").Text.Contains("25.00"));
            Require(C<TextBox>(f, "incidentTextBox").Text.Contains("Impounded: Yes"));
            for (int i = 0; i < 3; i++) { Tab(f, i); Capture(f, suite.Directory, "details-tab-" + i); }
            f.Size = f.MinimumSize; Tab(f, 1); Capture(f, suite.Directory, "details-minimum");
        });
        await suite.Check("Deleted refresh clears prior details and late detail results cannot replace current ticket", async () =>
        {
            var repo = new FakeRepository(); using var f = new TicketDetailsForm(Service(repo), 71); f.Show();
            await Until(() => C<Label>(f, "photoStatusLabel").Text.Contains("No photograph"));
            var late = new TaskCompletionSource<TicketReadResult<TicketDetails>>(); repo.Detail = _ => late.Task;
            var pending = f.LoadTicketAsync(71);
            repo.Detail = _ => Task.FromResult(new TicketReadResult<TicketDetails>(TicketReadStatus.NotFound, Message: "No longer available"));
            await f.LoadTicketAsync(72); late.SetResult(new(TicketReadStatus.Success, Details)); await pending;
            Require(C<TextBox>(f, "peopleTextBox").Text == "" && C<DataGridView>(f, "chargesGrid").Rows.Count == 0 && C<PictureBox>(f, "photoPictureBox").Image is null);
        });
        await suite.Check("Detached preview loads and logout closes details during a delayed photo refresh", async () =>
        {
            var selection = await PhotoTests.Selection(Path.Combine(suite.Directory, "preview"));
            var photos = new FakePhotos { Load = _ => Task.FromResult(new TicketPhotoResult(TicketPhotoAvailability.Available, "Stored photograph is available.", selection)) };
            var session = PersonnelTests.Session(); using var f = new TicketDetailsForm(Service(new(), session, photos), 71); f.Show();
            await Until(() => C<PictureBox>(f, "photoPictureBox").Image is not null);
            Require(C<PictureBox>(f, "photoPictureBox").Image!.Width == 320);
            Tab(f, 2); Capture(f, suite.Directory, "details-preview");
            var late = new TaskCompletionSource<TicketPhotoResult>(); photos.Load = _ => late.Task;
            var pending = f.LoadTicketAsync(71); await Until(() => photos.Calls == 2);
            session.Clear(); await Until(() => f.IsDisposed);
            late.SetResult(new(TicketPhotoAvailability.Available, "Late photo", selection)); await pending;
            Require(!session.IsAuthenticated);
        });
        await suite.Check("Main navigation owns list, details and one P4 entry; confirmed save refreshes", async () =>
        {
            var session = PersonnelTests.Session(); var repo = new FakeRepository(); int entries = 0;
            using var main = new MainForm(session, ticketFactory: () => { entries++; return new FakeService(session); }, ticketReadFactory: () => Service(repo, session)); main.Show();
            Click(main, "ticketsButton"); var list = main.OwnedForms.OfType<TicketsForm>().Single(); await Loaded(list);
            Click(main, "ticketsButton"); Require(main.OwnedForms.OfType<TicketsForm>().Single() == list);
            var grid = C<DataGridView>(list, "grid"); grid.CurrentCell = grid.Rows[0].Cells[0]; Click(list, "viewButton");
            await Until(() => list.OwnedForms.OfType<TicketDetailsForm>().Any()); var details = list.OwnedForms.OfType<TicketDetailsForm>().Single();
            Click(list, "newButton"); var entry = main.OwnedForms.OfType<TicketEditForm>().Single(); await Fill(entry); AddRow(entry, 0); Tab(entry, 4);
            int before = repo.SearchCalls; Click(entry, "saveButton"); await Until(() => repo.SearchCalls > before);
            Require(entries == 1); list.Close(); Require(!entry.IsDisposed && details.IsDisposed);
            Click(main, "ticketsButton"); var reopened = main.OwnedForms.OfType<TicketsForm>().Single(); await Loaded(reopened); Click(reopened, "newButton"); Require(entries == 1);
            session.Clear(); await Until(() => main.IsDisposed && reopened.IsDisposed && entry.IsDisposed);
        });
        await suite.Check("Integrated edit and delete refresh retain applied filters and selected identity", async () =>
        {
            var repo = new FakeRepository();
            using var f = new TicketsForm(Service(repo), () => Service(new()));
            f.Show(); await Loaded(f);
            var grid = C<DataGridView>(f, "grid"); grid.CurrentCell = grid.Rows[0].Cells[0];
            C<TextBox>(f, "locationTextBox").Text = "not applied";
            await f.TicketUpdatedAsync(Row.TicketID);
            Require(repo.LastSearch!.Location == "" && grid.CurrentCell is not null);
            Require(((TicketListRow)grid.Rows[grid.CurrentCell!.RowIndex].DataBoundItem).TicketID == Row.TicketID);
            repo.Search = _ => Task.FromResult(new TicketReadResult<TicketPage>(TicketReadStatus.Success, new([], 0, 1)));
            Require(await f.TicketDeletedAsync(Row.TicketID));
            Require(grid.Rows.Count == 0 && repo.LastSearch!.Location == "" && !C<Button>(f, "viewButton").Enabled);
        });
        await suite.Check("Minimum list size keeps actions visible and keyboard navigation available", async () =>
        {
            using var f = new TicketsForm(Service(new()), () => Service(new())); f.Show(); await Loaded(f); f.Size = f.MinimumSize;
            foreach (string name in new[] { "searchButton", "clearButton", "refreshButton", "viewButton", "newButton", "closeButton", "previousButton", "nextButton" })
            { var c = C<Button>(f, name); Require(c.Parent!.ClientRectangle.Contains(c.Bounds)); }
            var input = C<TextBox>(f, "ticketNumberTextBox"); input.Focus(); Require(f.SelectNextControl(input, true, true, true, true));
            Require(C<TextBox>(f, "violationTextBox").Focused);
            Capture(f, suite.Directory, "tickets-minimum");
        });
    }
}

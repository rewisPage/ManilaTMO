using ManilaTMO.WinForms.Forms;
using ManilaTMO.WinForms.Models;
using ManilaTMO.WinForms.Services;
using static ManilaTMO.SmokeTests.AuthenticationTests;
using static ManilaTMO.SmokeTests.TicketUiTests;
using static ManilaTMO.SmokeTests.TicketUpdateTests;

namespace ManilaTMO.SmokeTests;

internal static class TicketUpdateUiTests
{
    internal static Task Loaded(Form form) => Until(() => !form.IsDisposed && C<Button>(form, "saveButton").Enabled);
    private static TicketUpdateForm Form(FakeRepository repo, SessionContext? session = null, FakeService? choices = null)
    {
        session ??= PersonnelTests.Session();
        return new(Service(repo, session, choices: choices ?? new FakeService(session)), 71) { ConfirmDiscard = () => true };
    }
    internal static async Task RunAsync(Suite suite)
    {
        await suite.Check("Designer constructors retain typed sources and explicit grid columns", () =>
        {
            using var f = new TicketUpdateForm();
            foreach (var name in new[] { "catalogGrid", "chargesGrid" })
            {
                var grid = C<DataGridView>(f, name);
                Require(!grid.AutoGenerateColumns && grid.Columns.Count == 4 && grid.ReadOnly
                    && grid.Columns.Cast<DataGridViewColumn>().All(c => c.DataPropertyName.Length > 0));
                Require(grid.DataSource is BindingSource source && source.DataSource is Type);
            }
            Require(C<TextBox>(f, "historyTextBox").ReadOnly && C<TextBox>(f, "reviewTextBox").ReadOnly);
        });
        await suite.Check("Loaded editor displays history, inactive references and exact charge cells", async () =>
        {
            using var f = Form(new()); f.Show(); await Loaded(f);
            Require(C<TextBox>(f, "historyTextBox").Text.Contains("EDIT-71") && C<TextBox>(f, "historyTextBox").Text.Contains("Original encoder"));
            Require(C<ComboBox>(f, "driverComboBox").Text.Contains("inactive"));
            Require(C<ComboBox>(f, "vehicleComboBox").Text.Contains("Different Owner"));
            Tab(f, 2); var grid = C<DataGridView>(f, "chargesGrid");
            Require(grid.Rows.Count == 2 && (string)grid.Rows[0].Cells[1].Value == "Recorded first name"
                && (decimal)grid.Rows[0].Cells[2].Value == 12.5m && (string)grid.Rows[0].Cells[3].Value == "Recorded price");
            Require(C<Label>(f, "totalLabel").Text.Contains("25.00"));
            Capture(f, suite.Directory, "update-charges-default");
            Tab(f, 0); Capture(f, suite.Directory, "update-people-default");
        });
        await suite.Check("Remarks save submits original reference IDs and retained row prices", async () =>
        {
            var repo = new FakeRepository(); using var f = Form(repo); int events = 0; f.TicketConfirmed += (_, _) => events++;
            f.Show(); await Loaded(f); Tab(f, 1); C<TextBox>(f, "remarksTextBox").Text = "UI remarks";
            Click(f, "saveButton"); await Until(() => events == 1); await Loaded(f);
            Require(repo.Last!.Fields.Remarks == "UI remarks" && repo.Last.Fields.DriverID == Original.Header.Fields.DriverID
                && repo.Last.Charges.All(c => c.RetainedRowID.HasValue) && repo.Current.TotalFine == 25m);
            Tab(f, 3); Require(C<TextBox>(f, "reviewTextBox").Text.Contains("UI remarks")); Capture(f, suite.Directory, "update-review");
        });
        await suite.Check("Catalog paging adds current-price rows, rejects duplicates and removes selected charge", async () =>
        {
            var repo = new FakeRepository(); using var f = Form(repo); f.Show(); await Loaded(f); Tab(f, 2);
            var catalog = C<DataGridView>(f, "catalogGrid"); Require(catalog.Rows.Count == 50);
            catalog.CurrentCell = catalog.Rows[0].Cells[0]; Click(f, "addButton");
            var grid = C<DataGridView>(f, "chargesGrid"); Require(grid.Rows.Count == 3 && (string)grid.Rows[2].Cells[3].Value == "Current catalog price");
            Click(f, "addButton"); Require(grid.Rows.Count == 3);
            Click(f, "nextButton"); await Until(() => C<Label>(f, "catalogPageLabel").Text.Contains("Page 2"));
            Require((int)catalog.Rows[0].Cells[0].Value == 51);
            grid.CurrentCell = grid.Rows[0].Cells[0]; Click(f, "removeButton"); Require(grid.Rows.Count == 2);
            Click(f, "saveButton"); await Until(() => repo.Writes == 1); await Loaded(f);
            Require(repo.Last!.Charges.Any(c => c.ViolationID == 1 && c.RetainedRowID is null)
                && !repo.Last.Charges.Any(c => c.ViolationID == 401));
        });
        await suite.Check("Invalid empty final selection preserves draft and never writes", async () =>
        {
            var repo = new FakeRepository(); using var f = Form(repo); f.Show(); await Loaded(f); Tab(f, 2);
            var grid = C<DataGridView>(f, "chargesGrid");
            while (grid.Rows.Count > 0) { grid.CurrentCell = grid.Rows[0].Cells[0]; Click(f, "removeButton"); }
            Click(f, "saveButton"); await Loaded(f);
            Require(repo.Writes == 0 && grid.Rows.Count == 0 && C<Label>(f, "statusLabel").Text.Contains("at least one distinct charge"));
        });
        await suite.Check("Uncertain save freezes edits, hides without disposal and checks matching state", async () =>
        {
            var repo = new FakeRepository();
            repo.Write = (o, r, _) => { repo.Current = Persist(o, r); return Task.FromResult(new TicketUpdateResult(TicketUpdateStatus.Uncertain, "Unknown")); };
            using var f = Form(repo); f.Show(); await Loaded(f); Tab(f, 1); C<TextBox>(f, "remarksTextBox").Text = "Pending edit";
            Click(f, "saveButton"); await Until(() => C<Label>(f, "statusLabel").Text == "Unknown");
            Require(!C<TabControl>(f, "tabs").Enabled && !C<Button>(f, "saveButton").Enabled && C<Button>(f, "checkButton").Enabled);
            f.Close(); Require(!f.IsDisposed && !f.Visible); f.Show(); Click(f, "checkButton"); await Loaded(f);
            Require(C<Label>(f, "statusLabel").Text.Contains("matches") && repo.Writes == 1);
        });
        await suite.Check("Busy save cannot double-submit; logout disposes editor and ignores late result", async () =>
        {
            var session = PersonnelTests.Session(); var done = new TaskCompletionSource<TicketUpdateResult>(); var repo = new FakeRepository { Write = (_, _, _) => done.Task };
            using var f = Form(repo, session); int events = 0; f.TicketConfirmed += (_, _) => events++;
            f.Show(); await Loaded(f); C<TextBox>(f, "remarksTextBox").Text = "Late";
            Click(f, "saveButton"); Click(f, "saveButton"); Require(repo.Writes == 1);
            session.Clear(); await Until(() => f.IsDisposed);
            done.SetResult(new(TicketUpdateStatus.Success, "Late success", Original)); await Task.Delay(40); Require(events == 0);
        });
        await suite.Check("Photo action is explicit; Keep default, Remove clears preview, invalid Add does not write", async () =>
        {
            var repo = new FakeRepository(); using var f = Form(repo); f.Show(); await Loaded(f); Tab(f, 4);
            var action = C<ComboBox>(f, "photoActionComboBox"); Require(action.SelectedIndex == 0 && !C<Button>(f, "choosePhotoButton").Enabled);
            action.SelectedIndex = 1; Require(C<Button>(f, "choosePhotoButton").Enabled);
            Click(f, "saveButton"); await Loaded(f); Require(repo.Writes == 0);
            action.SelectedIndex = 3; Require(C<PictureBox>(f, "photoPreview").Image is null);
            Capture(f, suite.Directory, "update-photo");
        });
        await suite.Check("Main reuses editor by ticket and preserves P4 entry when list closes", async () =>
        {
            var session = PersonnelTests.Session(); var read = new TicketReadTests.FakeRepository(); var repo = new FakeRepository();
            int factories = 0;
            using var main = new MainForm(session, ticketFactory: () => new FakeService(session),
                ticketReadFactory: () => TicketReadTests.Service(read, session),
                ticketUpdateFactory: () => { factories++; return Service(repo, session, choices: new FakeService(session)); });
            main.Show(); Click(main, "ticketsButton"); var list = main.OwnedForms.OfType<TicketsForm>().Single(); await TicketReadUiTests.Loaded(list);
            var grid = C<DataGridView>(list, "grid"); grid.CurrentCell = grid.Rows[0].Cells[0]; Click(list, "editButton");
            var editor = main.OwnedForms.OfType<TicketUpdateForm>().Single(); editor.ConfirmDiscard = () => true; await Loaded(editor);
            Click(list, "editButton"); Require(factories == 1);
            Click(list, "newButton"); var entry = main.OwnedForms.OfType<TicketEditForm>().Single();
            int before = read.SearchCalls; C<TextBox>(editor, "remarksTextBox").Text = "Refresh list";
            Click(editor, "saveButton"); await Until(() => read.SearchCalls > before); await Loaded(editor);
            list.Close(); Require(!editor.IsDisposed && !entry.IsDisposed);
            Click(main, "ticketsButton"); var reopened = main.OwnedForms.OfType<TicketsForm>().Single(); await TicketReadUiTests.Loaded(reopened);
            grid = C<DataGridView>(reopened, "grid"); grid.CurrentCell = grid.Rows[0].Cells[0]; Click(reopened, "editButton");
            Require(factories == 1); session.Clear(); await Until(() => main.IsDisposed && editor.IsDisposed && entry.IsDisposed);
        });
        await suite.Check("Minimum-size tabs and bottom actions remain usable", async () =>
        {
            using var f = Form(new()); f.Show(); await Loaded(f); f.Size = f.MinimumSize;
            foreach (string name in new[] { "saveButton", "reloadButton", "checkButton", "cancelButton" })
            { var control = C<Button>(f, name); Require(control.Parent!.ClientRectangle.Contains(control.Bounds)); }
            for (int i = 0; i < 5; i++) { Tab(f, i); Capture(f, suite.Directory, "update-minimum-tab-" + i); }
            Tab(f, 1); var input = C<TextBox>(f, "streetTextBox"); input.Focus(); Require(f.SelectNextControl(input, true, true, true, true));
        });
        await suite.Check("Dirty cancel/reload respects discard decision and clears draft only after approval", async () =>
        {
            var repo = new FakeRepository(); using var f = Form(repo); f.Show(); await Loaded(f);
            C<TextBox>(f, "remarksTextBox").Text = "Keep this draft"; f.ConfirmDiscard = () => false;
            f.Close(); Require(!f.IsDisposed && C<TextBox>(f, "remarksTextBox").Text == "Keep this draft");
            Click(f, "reloadButton"); Require(repo.Loads == 1);
            f.ConfirmDiscard = () => true; Click(f, "reloadButton"); await Until(() => repo.Loads == 2); await Loaded(f);
            Require(C<TextBox>(f, "remarksTextBox").Text == "" && repo.Writes == 0);
        });
        await suite.Check("Lookup retains historical selection and permits only active replacements", async () =>
        {
            var session = PersonnelTests.Session(); var repo = new FakeRepository();
            var choices = new FakeService(session)
            {
                DriverLookup = (_, _) => Task.FromResult(new TicketLookupResult<IReadOnlyList<DriverRecord>>(
                    [FakeService.Driver with { DriverID = 7 }, FakeService.Driver with { DriverID = 8, IsActive = false }], "", true))
            };
            using var f = Form(repo, session, choices); f.Show(); await Loaded(f); Tab(f, 0); Click(f, "driverSearchButton"); await Loaded(f);
            var combo = C<ComboBox>(f, "driverComboBox"); Require(combo.Items.Count == 2 && combo.Text.Contains("inactive"));
            combo.SelectedIndex = 1 - combo.SelectedIndex; Click(f, "saveButton"); await Until(() => repo.Writes == 1); await Loaded(f);
            Require(repo.Last!.Fields.DriverID == 7 && choices.Writes == 0);
        });
    }
}

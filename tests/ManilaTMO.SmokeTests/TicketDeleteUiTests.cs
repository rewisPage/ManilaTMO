using ManilaTMO.WinForms.Forms;
using ManilaTMO.WinForms.Models;
using static ManilaTMO.SmokeTests.AuthenticationTests;
using static ManilaTMO.SmokeTests.TicketUiTests;
using static ManilaTMO.SmokeTests.TicketDeleteTests;
namespace ManilaTMO.SmokeTests;

internal static class TicketDeleteUiTests
{
    private static Task Loaded(Form f) => Until(() => C<Button>(f, "continueButton").Enabled);
    internal static async Task RunAsync(Suite suite)
    {
        await suite.Check("SQL-free Designer dialog masks input and defaults to Cancel", () =>
        {
            using var f = new PasswordConfirmDialog();
            Require(C<TextBox>(f, "passwordTextBox").UseSystemPasswordChar && C<TextBox>(f, "passwordTextBox").MaxLength == 128);
            Require(ReferenceEquals(f.AcceptButton, C<Button>(f, "cancelButton")) && ReferenceEquals(f.CancelButton, f.AcceptButton));
            Require(!C<Button>(f, "deleteButton").Enabled);
            using var list = new TicketsForm();
            var grid = C<DataGridView>(list, "grid");
            Require(grid.Columns.Count == 11 && !grid.AutoGenerateColumns && grid.DataSource is BindingSource b && b.DataSource is Type);
        });
        await suite.Check("Read-only summary identifies ticket/actor and requires explicit intention", async () =>
        {
            using var r = new Rig(suite.Directory); using var f = new PasswordConfirmDialog(r.Service, 71);
            f.Show(); await Loaded(f);
            Require(C<Label>(f, "summaryLabel").Text.Contains("EDIT-71") && C<Label>(f, "summaryLabel").Text.Contains("25.00")
                && C<Label>(f, "accountLabel").Text.Contains(r.Session.Current!.Username));
            Require(!C<TextBox>(f, "passwordTextBox").Enabled && !C<Button>(f, "deleteButton").Enabled);
            Capture(f, suite.Directory, "delete-review-normal"); f.Size = f.MinimumSize;
            Capture(f, suite.Directory, "delete-review-minimum");
            Click(f, "continueButton"); Require(C<Button>(f, "deleteButton").Enabled);
            Capture(f, suite.Directory, "delete-password-minimum");
            f.Close(); Require(r.Repo.Writes == 0);
        });
        await suite.Check("Wrong password clears input and leaves ticket unchanged; cancel never writes", async () =>
        {
            using var r = new Rig(suite.Directory); using var f = new PasswordConfirmDialog(r.Service, 71);
            f.Show(); await Loaded(f); Click(f, "continueButton");
            C<TextBox>(f, "passwordTextBox").Text = new string(r.Wrong); await f.DeleteAsync();
            Require(C<TextBox>(f, "passwordTextBox").TextLength == 0 && r.Repo.Writes == 0);
            Require(C<Label>(f, "statusLabel").Text.Contains("failed"));
            Click(f, "cancelButton"); Require(f.IsDisposed);
        });
        await suite.Check("Confirmed deletion raises one refresh event and blocks duplicate clicks", async () =>
        {
            using var r = new Rig(suite.Directory); using var f = new PasswordConfirmDialog(r.Service, 71);
            int refreshed = 0; f.TicketDeleted += (_, _) => refreshed++;
            f.Show(); await Loaded(f); Click(f, "continueButton");
            C<TextBox>(f, "passwordTextBox").Text = new string(r.Secret); var save = f.DeleteAsync();
            await f.DeleteAsync(); await save;
            Require(refreshed == 1 && r.Repo.Writes == 1 && !C<Button>(f, "deleteButton").Enabled && C<TextBox>(f, "passwordTextBox").TextLength == 0);
            f.ReportRefreshFailure(); Require(C<Label>(f, "statusLabel").Text.Contains("could not refresh"));
        });
        await suite.Check("Cancel while password read is running prevents deletion and clears input", async () =>
        {
            using var r = new Rig(suite.Directory); using var f = new PasswordConfirmDialog(r.Service, 71);
            f.Show(); await Loaded(f); Click(f, "continueButton");
            var gate = new TaskCompletionSource<ManilaTMO.WinForms.Data.AuthenticationAccount?>(TaskCreationOptions.RunContinuationsAsynchronously);
            r.Auth.Read = () => gate.Task;
            C<TextBox>(f, "passwordTextBox").Text = new string(r.Secret); var pending = f.DeleteAsync();
            f.Close(); Require(!f.Visible && !f.IsDisposed);
            gate.SetResult(r.Auth.Account); await pending;
            Require(r.Repo.Writes == 0 && C<TextBox>(f, "passwordTextBox").TextLength == 0);
            f.Show(); f.Close();
        });
        await suite.Check("Uncertain dialog hides/reopens and only Check Result can resolve", async () =>
        {
            using var r = new Rig(suite.Directory);
            r.Repo.Write = (actor, original, _, _) =>
            {
                r.Repo.Current = Deleted(original, actor.PersonnelID);
                return Task.FromResult(new TicketDeleteResult(TicketDeleteStatus.Uncertain, "Unknown", r.Repo.Current));
            };
            using var f = new PasswordConfirmDialog(r.Service, 71);
            int confirmed = 0; f.TicketDeleted += (_, _) => confirmed++;
            f.Show(); await Loaded(f); Click(f, "continueButton");
            C<TextBox>(f, "passwordTextBox").Text = new string(r.Secret); await f.DeleteAsync();
            Require(confirmed == 0 && !C<Button>(f, "deleteButton").Enabled && C<Button>(f, "checkButton").Enabled);
            f.Close(); Require(!f.IsDisposed && !f.Visible);
            f.Show(); await f.CheckAsync(); Require(confirmed == 1 && r.Repo.Writes == 1);
        });
        await suite.Check("Logout closes dialog and rejects a late password result", async () =>
        {
            using var r = new Rig(suite.Directory); using var f = new PasswordConfirmDialog(r.Service, 71);
            f.Show(); await Loaded(f); Click(f, "continueButton");
            var gate = new TaskCompletionSource<ManilaTMO.WinForms.Data.AuthenticationAccount?>(TaskCreationOptions.RunContinuationsAsynchronously);
            r.Auth.Read = () => gate.Task;
            C<TextBox>(f, "passwordTextBox").Text = new string(r.Secret); var pending = f.DeleteAsync();
            r.Session.Clear(); gate.SetResult(r.Auth.Account); await pending;
            Require(f.IsDisposed && r.Repo.Writes == 0);
        });
        await suite.Check("Ticket list delete action uses selected ID and refresh clears deleted detail", async () =>
        {
            var repo = new TicketReadTests.FakeRepository(); var session = PersonnelTests.Session();
            using var f = new TicketsForm(TicketReadTests.Service(repo, session), () => TicketReadTests.Service(repo, session));
            int selected = 0; f.DeleteTicketRequested += id => selected = id;
            f.Show(); await TicketReadUiTests.Loaded(f);
            Require(!C<Button>(f, "deleteButton").Enabled);
            var grid = C<DataGridView>(f, "grid"); grid.CurrentCell = grid.Rows[0].Cells[0];
            Click(f, "deleteButton"); Require(selected == 71);
            Click(f, "viewButton"); await Until(() => f.OwnedForms.OfType<TicketDetailsForm>().Any());
            Require(await f.TicketDeletedAsync(71));
            Require(!f.OwnedForms.OfType<TicketDetailsForm>().Any() && grid.CurrentCell is null);
        });
        await suite.Check("Main reuses delete dialog and blocks opening an editor for its ticket", async () =>
        {
            using var r = new Rig(suite.Directory);
            var read = new TicketReadTests.FakeRepository(); int created = 0, editors = 0;
            using var main = new MainForm(r.Session, ticketFactory: () => new FakeService(r.Session),
                ticketReadFactory: () => TicketReadTests.Service(read, r.Session),
                ticketUpdateFactory: () => { editors++; return TicketUpdateTests.Service(new(), r.Session); },
                ticketDeleteFactory: () => { created++; return r.Service; });
            main.Show(); Click(main, "ticketsButton");
            var list = main.OwnedForms.OfType<TicketsForm>().Single(); await TicketReadUiTests.Loaded(list);
            var grid = C<DataGridView>(list, "grid"); grid.CurrentCell = grid.Rows[0].Cells[0];
            Click(list, "deleteButton"); var dialog = main.OwnedForms.OfType<PasswordConfirmDialog>().Single(); await Loaded(dialog);
            Click(list, "deleteButton"); Click(list, "editButton"); Require(created == 1 && editors == 0);
            r.Session.Clear(); await Until(() => dialog.IsDisposed);
        });
    }
}

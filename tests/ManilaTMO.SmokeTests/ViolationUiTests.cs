using System.Diagnostics;
using System.Drawing.Imaging;
using ManilaTMO.WinForms.Forms;
using ManilaTMO.WinForms.Models;
using static ManilaTMO.SmokeTests.AuthenticationTests;
using static ManilaTMO.SmokeTests.ViolationTests;

namespace ManilaTMO.SmokeTests;

internal static class ViolationUiTests
{
    internal static Task RunAsync(Suite suite)
    {
        var done = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var thread = new Thread(() =>
        {
            try
            {
                Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException);
                Application.SetHighDpiMode(HighDpiMode.SystemAware); Application.EnableVisualStyles();
                using var host = new Form { Opacity = 0, ShowInTaskbar = false, Width = 1, Height = 1 };
                host.Shown += async (_, _) => { try { await Checks(suite); done.SetResult(); } catch (Exception e) { done.SetException(e); } finally { host.Close(); } };
                Application.Run(host);
            }
            catch (Exception e) { done.TrySetException(e); }
        });
        thread.SetApartmentState(ApartmentState.STA); thread.IsBackground = true; thread.Start(); return done.Task;
    }
    private static async Task Checks(Suite suite)
    {
        await suite.Check("Designer columns use typed BindingSource and editable named controls", () =>
        {
            using var list = new ViolationsForm(); using var edit = new ViolationEditForm(); var grid = C<DataGridView>(list, "grid");
            Require(grid.Columns.Count == 7 && !grid.AutoGenerateColumns);
            Require(grid.DataSource is BindingSource source && source.DataSource is Type type && type == typeof(ViolationRecord));
            Require(grid.Columns.Cast<DataGridViewColumn>().Select(c => c.DataPropertyName).SequenceEqual(new[] { "ViolationID", "ViolationCode", "ViolationName", "ViolationDescription", "Category", "FineAmount", "Status" }));
            Require(C<TextBox>(edit, "descriptionTextBox").Multiline && C<ComboBox>(edit, "categoryComboBox").DropDownStyle == ComboBoxStyle.DropDownList);
        });
        await suite.Check("Unbound runtime forms close without exposing operations", async () =>
        {
            using var list = new ViolationsForm(); list.Show(); await Until(() => list.IsDisposed);
            using var edit = new ViolationEditForm(); edit.Show(); await Until(() => edit.IsDisposed);
        });
        await suite.Check("Thousand-row list binds 50 at a time and navigates all pages", async () =>
        {
            var repo = LargeRepository(); using var list = new ViolationsForm(Service(repo), () => Service(repo)); list.Show();
            var grid = C<DataGridView>(list, "grid"); await Until(() => grid.Rows.Count == 50 && C<Button>(list, "nextButton").Enabled);
            grid.DataError += (_, e) => throw e.Exception ?? new InvalidOperationException("Binding error");
            GridChecks.AssertBoundValues(grid);
            Require((string)grid.Rows[0].Cells[1].FormattedValue == "TEST-0001"); Capture(list, suite.Directory, "catalog-default");
            for (int page = 2; page <= 20; page++) { C<Button>(list, "nextButton").PerformClick(); await Until(() => C<Label>(list, "pageLabel").Text == $"Page {page} of 20"); }
            Require(!C<Button>(list, "nextButton").Enabled && (string)grid.Rows[49].Cells[1].FormattedValue == "TEST-1000");
            C<Button>(list, "previousButton").PerformClick(); await Until(() => C<Label>(list, "pageLabel").Text == "Page 19 of 20");
            C<TextBox>(list, "searchTextBox").Text = "absent"; C<Button>(list, "searchButton").PerformClick(); await Until(() => grid.Rows.Count == 0);
            C<Button>(list, "clearButton").PerformClick(); await Until(() => grid.Rows.Count == 50); Require(C<Label>(list, "pageLabel").Text == "Page 1 of 20");
            list.Size = list.MinimumSize; Capture(list, suite.Directory, "catalog-minimum"); list.Close();
        });
        await suite.Check("Referenced legacy definition retains category and protects exact code", async () =>
        {
            var repo = new FakeRepository { Rows = new() { Row with { Details = Edit with { Category = "Fictional sample", ViolationCode = "legacy-1" }, HasCharges = true } } };
            using var edit = new ViolationEditForm(Service(repo), 1); edit.Show(); await Loaded(edit);
            Require(C<TextBox>(edit, "codeTextBox").ReadOnly && C<ComboBox>(edit, "categoryComboBox").Text == "Fictional sample");
            Capture(edit, suite.Directory, "catalog-editor"); C<TextBox>(edit, "fineTextBox").Text = "200.99"; C<Button>(edit, "saveButton").PerformClick(); await Until(() => edit.IsDisposed);
            Require(repo.Rows[0].FineAmount == 200.99m && repo.Rows[0].Category == "Fictional sample" && repo.Rows[0].ViolationCode == "legacy-1");
        });
        await suite.Check("New editor requires deliberate fields and rejects fine rounding", async () =>
        {
            var repo = new FakeRepository(); using var edit = new ViolationEditForm(Service(repo)); edit.Show(); await Loaded(edit);
            Require(C<ComboBox>(edit, "categoryComboBox").SelectedIndex == -1);
            Fill(edit); C<TextBox>(edit, "fineTextBox").Text = "1.001"; C<Button>(edit, "saveButton").PerformClick(); Require(repo.Writes == 0 && !edit.IsDisposed);
            C<TextBox>(edit, "fineTextBox").Text = "0.00"; C<Button>(edit, "saveButton").PerformClick(); await Until(() => edit.IsDisposed); Require(repo.Rows.Last().FineAmount == 0);
        });
        await suite.Check("Inactive editor remains readable and cannot save", async () =>
        {
            var repo = new FakeRepository { Rows = new() { Row with { IsActive = false } } }; using var edit = new ViolationEditForm(Service(repo), 1); edit.Show();
            await Until(() => C<Button>(edit, "reloadButton").Enabled && C<Label>(edit, "statusLabel").Text.Contains("view only"));
            Require(!C<Button>(edit, "saveButton").Enabled); edit.Size = edit.MinimumSize; Capture(edit, suite.Directory, "catalog-inactive-minimum"); edit.Close();
        });
        await suite.Check("Uncertain registration resolves exact code across inactive records", async () =>
        {
            var repo = new FakeRepository { RejectWrite = true }; using var edit = new ViolationEditForm(Service(repo)); edit.Show(); await Loaded(edit); Fill(edit);
            C<Button>(edit, "saveButton").PerformClick(); await Until(() => C<Button>(edit, "reloadButton").Enabled); Require(!C<Button>(edit, "saveButton").Enabled);
            repo.Rows.Add(Row with { ViolationID = 2, Details = Edit with { ViolationCode = "NEW-UI" }, IsActive = false });
            C<Button>(edit, "reloadButton").PerformClick(); await Until(() => C<Label>(edit, "statusLabel").Text.Contains("view only")); Require(repo.Writes == 0); edit.Close();
        });
        await suite.Check("Main reuses catalog and disposes dirty nested editor on logout", async () =>
        {
            var repo = new FakeRepository(); var session = PersonnelTests.Session(); using var main = new MainForm(session, violationFactory: () => Service(repo, session)); main.Show();
            C<Button>(main, "violationsButton").PerformClick(); C<Button>(main, "violationsButton").PerformClick(); var list = main.OwnedForms.OfType<ViolationsForm>().Single();
            await Until(() => C<DataGridView>(list, "grid").Rows.Count == 1); C<Button>(list, "editButton").PerformClick(); C<Button>(list, "addButton").PerformClick();
            var edit = list.OwnedForms.OfType<ViolationEditForm>().Single(); await Loaded(edit); C<TextBox>(edit, "nameTextBox").Text = "Unsaved";
            main.LogoutRequested += (_, _) => session.Clear(); C<Button>(main, "logoutButton").PerformClick(); await Until(() => main.IsDisposed && list.IsDisposed && edit.IsDisposed); Require(repo.Writes == 0);
        });
        await suite.Check("Pending editor freezes save, then closure suppresses late completion", async () =>
        {
            var repo = new FakeRepository { Pending = new(TaskCreationOptions.RunContinuationsAsynchronously) }; using var edit = new ViolationEditForm(Service(repo), 1); edit.Show();
            Require(!C<Button>(edit, "saveButton").Enabled); edit.Close(); repo.Pending.SetResult(true); await Task.Delay(50); Require(edit.IsDisposed);
        });
        await suite.Check("Read failure permits reload without enabling an unloaded save", async () =>
        {
            var repo = new FakeRepository { Throw = true }; using var edit = new ViolationEditForm(Service(repo), 1); edit.Show(); await Until(() => C<Button>(edit, "reloadButton").Enabled);
            Require(!C<Button>(edit, "saveButton").Enabled); repo.Throw = false; C<Button>(edit, "reloadButton").PerformClick(); await Loaded(edit); edit.Close();
        });
    }
    private static void Fill(Form edit)
    {
        C<TextBox>(edit, "codeTextBox").Text = "NEW-UI"; C<TextBox>(edit, "nameTextBox").Text = Edit.ViolationName;
        C<TextBox>(edit, "descriptionTextBox").Text = Edit.ViolationDescription; C<ComboBox>(edit, "categoryComboBox").SelectedIndex = 0; C<TextBox>(edit, "fineTextBox").Text = "10.00";
    }
    private static T C<T>(Control parent, string name) where T : Control => (T)parent.Controls.Find(name, true).Single();
    private static Task Loaded(Form form) => Until(() => C<Button>(form, "saveButton").Enabled);
    private static async Task Until(Func<bool> condition) { var watch = Stopwatch.StartNew(); while (!condition()) { if (watch.Elapsed > TimeSpan.FromSeconds(10)) throw new TimeoutException(); await Task.Delay(20); } }
    private static void Capture(Form form, string dir, string name) { form.PerformLayout(); using var image = new Bitmap(form.Width, form.Height); form.DrawToBitmap(image, new Rectangle(Point.Empty, form.Size)); image.Save(Path.Combine(dir, name + ".png"), ImageFormat.Png); }
}

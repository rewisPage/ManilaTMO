using System.Diagnostics;
using System.Drawing.Imaging;
using ManilaTMO.WinForms.Forms;
using ManilaTMO.WinForms.Models;
using static ManilaTMO.SmokeTests.AuthenticationTests;
using static ManilaTMO.SmokeTests.TrafficEnforcerTests;

namespace ManilaTMO.SmokeTests;

internal static class TrafficEnforcerUiTests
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
            using var list = new TrafficEnforcersForm(); using var edit = new TrafficEnforcerEditForm(); var grid = C<DataGridView>(list, "grid");
            Require(grid.Columns.Count==6 && !grid.AutoGenerateColumns);
            Require(grid.DataSource is BindingSource source && source.DataSource is Type type && type==typeof(TrafficEnforcerRecord));
            Require(grid.Columns.Cast<DataGridViewColumn>().Select(c=>c.DataPropertyName).SequenceEqual(new[]{"BadgeNumber","FirstName","MiddleName","LastName","Suffix","Status"}));
            Require(C<TextBox>(edit,"badgeTextBox").MaxLength==30);
        });
        await suite.Check("Unbound runtime forms close without exposing operations", async () =>
        {
            using var list = new TrafficEnforcersForm(); list.Show(); await Until(() => list.IsDisposed);
            using var edit = new TrafficEnforcerEditForm(); edit.Show(); await Until(() => edit.IsDisposed);
        });
        await suite.Check("Populated grid values, exact/name searches, status and Clear", async () =>
        {
            var repo=new FakeRepository(); repo.Rows.Add(Row with {TrafficEnforcerID=2,Details=Edit with {BadgeNumber="INACTIVE"},IsActive=false});
            using var list=new TrafficEnforcersForm(Service(repo),()=>Service(repo)); list.Show();
            var grid=C<DataGridView>(list,"grid"); await Until(()=>grid.Rows.Count==1);
            grid.DataError+=(_,e)=>throw e.Exception??new InvalidOperationException("Binding error"); GridChecks.AssertBoundValues(grid);
            Capture(list,suite.Directory,"enforcers-default");
            C<TextBox>(list,"badgeSearchTextBox").Text="absent"; C<Button>(list,"searchButton").PerformClick(); await Until(()=>grid.Rows.Count==0);
            C<Button>(list,"clearButton").PerformClick(); await Until(()=>grid.Rows.Count==1);
            C<ComboBox>(list,"statusComboBox").SelectedIndex=2; C<TextBox>(list,"nameSearchTextBox").Text="Fictional Demo"; C<Button>(list,"searchButton").PerformClick(); await Until(()=>grid.Rows.Count==2); GridChecks.AssertBoundValues(grid);
            list.Size=list.MinimumSize; Capture(list,suite.Directory,"enforcers-minimum"); list.Close();
        });
        await suite.Check("Badge/name corrections save while retaining identity", async () =>
        {
            var repo=new FakeRepository(); using var edit=new TrafficEnforcerEditForm(Service(repo),1); edit.Show(); await Loaded(edit);
            Capture(edit,suite.Directory,"enforcer-editor"); C<TextBox>(edit,"badgeTextBox").Text="corrected-2"; C<TextBox>(edit,"lastNameTextBox").Text="Revised";
            C<Button>(edit,"saveButton").PerformClick(); await Until(()=>edit.IsDisposed);
            Require(repo.Rows[0].BadgeNumber=="CORRECTED-2" && repo.Rows[0].LastName=="Revised" && repo.Rows[0].TrafficEnforcerID==1);
        });
        await suite.Check("Registration rejects missing required names then saves", async () =>
        {
            var repo=new FakeRepository(); using var edit=new TrafficEnforcerEditForm(Service(repo)); edit.Show(); await Loaded(edit);
            C<Button>(edit,"saveButton").PerformClick(); Require(repo.Writes==0 && !edit.IsDisposed);
            Fill(edit);
            foreach (string field in new[] { "firstNameTextBox", "middleNameTextBox", "lastNameTextBox", "suffixTextBox" })
            {
                var input = C<TextBox>(edit, field); string original = input.Text;
                input.Text = "Ana123"; C<Button>(edit,"saveButton").PerformClick();
                await Until(()=>edit.IsDisposed || C<Button>(edit,"saveButton").Enabled);
                Require(!edit.IsDisposed && repo.Writes == 0);
                var errors = (ErrorProvider)typeof(TrafficEnforcerEditForm).GetField("errorProvider", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.GetValue(edit)!;
                Require(errors.GetError(input).Length > 0);
                input.Text = original;
            }
            C<Button>(edit,"saveButton").PerformClick(); await Until(()=>edit.IsDisposed); Require(repo.Rows.Last().BadgeNumber=="NEW-UI");
        });
        await suite.Check("Inactive editor remains readable and cannot save", async () =>
        {
            var repo = new FakeRepository { Rows = new() { Row with { IsActive = false } } }; using var edit = new TrafficEnforcerEditForm(Service(repo), 1); edit.Show();
            await Until(() => C<Button>(edit, "reloadButton").Enabled && C<Label>(edit, "statusLabel").Text.Contains("view only"));
            Require(!C<Button>(edit, "saveButton").Enabled); edit.Size = edit.MinimumSize; Capture(edit, suite.Directory, "catalog-inactive-minimum"); edit.Close();
        });
        await suite.Check("Uncertain registration resolves exact code across inactive records", async () =>
        {
            var repo = new FakeRepository { RejectWrite = true }; using var edit = new TrafficEnforcerEditForm(Service(repo)); edit.Show(); await Loaded(edit); Fill(edit);
            C<Button>(edit, "saveButton").PerformClick(); await Until(() => C<Button>(edit, "reloadButton").Enabled); Require(!C<Button>(edit, "saveButton").Enabled);
            repo.Rows.Add(Row with { TrafficEnforcerID = 2, Details = Edit with { BadgeNumber = "NEW-UI" }, IsActive = false });
            C<Button>(edit, "reloadButton").PerformClick(); await Until(() => C<Label>(edit, "statusLabel").Text.Contains("view only")); Require(repo.Writes == 0); edit.Close();
        });
        await suite.Check("Main reuses catalog and disposes dirty nested editor on logout", async () =>
        {
            var repo = new FakeRepository(); var session = PersonnelTests.Session(); using var main = new MainForm(session, enforcerFactory: () => Service(repo, session)); main.Show();
            C<Button>(main, "enforcersButton").PerformClick(); C<Button>(main, "enforcersButton").PerformClick(); var list = main.OwnedForms.OfType<TrafficEnforcersForm>().Single();
            await Until(() => C<DataGridView>(list, "grid").Rows.Count == 1); C<Button>(list, "editButton").PerformClick(); C<Button>(list, "addButton").PerformClick();
            var edit = list.OwnedForms.OfType<TrafficEnforcerEditForm>().Single(); await Loaded(edit); C<TextBox>(edit, "firstNameTextBox").Text = "Unsaved";
            main.LogoutRequested += (_, _) => session.Clear(); C<Button>(main, "logoutButton").PerformClick(); await Until(() => main.IsDisposed && list.IsDisposed && edit.IsDisposed); Require(repo.Writes == 0);
        });
        await suite.Check("Pending editor freezes save, then closure suppresses late completion", async () =>
        {
            var repo = new FakeRepository { Pending = new(TaskCreationOptions.RunContinuationsAsynchronously) }; using var edit = new TrafficEnforcerEditForm(Service(repo), 1); edit.Show();
            Require(!C<Button>(edit, "saveButton").Enabled); edit.Close(); repo.Pending.SetResult(true); await Task.Delay(50); Require(edit.IsDisposed);
        });
        await suite.Check("Read failure permits reload without enabling an unloaded save", async () =>
        {
            var repo = new FakeRepository { Throw = true }; using var edit = new TrafficEnforcerEditForm(Service(repo), 1); edit.Show(); await Until(() => C<Button>(edit, "reloadButton").Enabled);
            Require(!C<Button>(edit, "saveButton").Enabled); repo.Throw = false; C<Button>(edit, "reloadButton").PerformClick(); await Loaded(edit); edit.Close();
        });
    }
    private static void Fill(Form edit)
    {
        C<TextBox>(edit,"badgeTextBox").Text="NEW-UI"; C<TextBox>(edit,"firstNameTextBox").Text=Edit.FirstName;
        C<TextBox>(edit,"middleNameTextBox").Text=Edit.MiddleName; C<TextBox>(edit,"lastNameTextBox").Text=Edit.LastName; C<TextBox>(edit,"suffixTextBox").Text=Edit.Suffix;
    }
    private static T C<T>(Control parent, string name) where T : Control => (T)parent.Controls.Find(name, true).Single();
    private static Task Loaded(Form form) => Until(() => C<Button>(form, "saveButton").Enabled);
    private static async Task Until(Func<bool> condition) { var watch = Stopwatch.StartNew(); while (!condition()) { if (watch.Elapsed > TimeSpan.FromSeconds(10)) throw new TimeoutException(); await Task.Delay(20); } }
    private static void Capture(Form form, string dir, string name) { form.PerformLayout(); using var image = new Bitmap(form.Width, form.Height); form.DrawToBitmap(image, new Rectangle(Point.Empty, form.Size)); image.Save(Path.Combine(dir, name + ".png"), ImageFormat.Png); }
}

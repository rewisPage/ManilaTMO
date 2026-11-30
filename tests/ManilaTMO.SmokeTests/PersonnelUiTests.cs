using System.Diagnostics;
using System.Drawing.Imaging;
using ManilaTMO.WinForms.Forms;
using ManilaTMO.WinForms.Models;
using ManilaTMO.WinForms.Services;
using static ManilaTMO.SmokeTests.AuthenticationTests;
using static ManilaTMO.SmokeTests.PersonnelTests;

namespace ManilaTMO.SmokeTests;

internal static class PersonnelUiTests
{
    internal static Task RunAsync(Suite suite)
    {
        var completion = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var thread = new Thread(() =>
        {
            try
            {
                Application.SetHighDpiMode(HighDpiMode.SystemAware);
                Application.EnableVisualStyles();
                using var driver = new Form { Opacity = 0, ShowInTaskbar = false, Width = 1, Height = 1 };
                driver.Shown += async (_, _) =>
                {
                    try { await ChecksAsync(suite); completion.SetResult(); }
                    catch (Exception exception) { completion.SetException(exception); }
                    finally { driver.Close(); }
                };
                Application.Run(driver);
            }
            catch (Exception exception) { completion.TrySetException(exception); }
        });
        thread.SetApartmentState(ApartmentState.STA); thread.IsBackground = true; thread.Start();
        return completion.Task;
    }

    private static async Task ChecksAsync(Suite suite)
    {
        await suite.Check("Both new Designer constructors load and repeatedly dispose", () =>
        {
            var directory = new PersonnelDirectoryForm(); var profile = new MyProfileForm();
            Require(Control<DataGridView>(directory, "grid").ReadOnly);
            Require(Control<ComboBox>(profile, "regionComboBox").DropDownStyle == ComboBoxStyle.DropDownList);
            directory.Dispose(); directory.Dispose(); profile.Dispose(); profile.Dispose();
        });
        await suite.Check("Unbound protected forms close on runtime load", async () =>
        {
            using var directory = new PersonnelDirectoryForm(); using var profile = new MyProfileForm();
            directory.Show(); profile.Show();
            await Until(() => !directory.Visible && !profile.Visible);
        });
        await suite.Check("Directory displays safe read-only columns and both searches", async () =>
        {
            var repository = new FakeRepository(); using var form = new PersonnelDirectoryForm(Service(repository, Session(), suite.Directory));
            form.Show(); await Until(() => Control<DataGridView>(form, "grid").Rows.Count == 1);
            var grid = Control<DataGridView>(form, "grid");
            Require(grid.ReadOnly && !grid.AllowUserToAddRows && !grid.AllowUserToDeleteRows && grid.Columns.Count == 10);
            Require(grid.Columns.Cast<DataGridViewColumn>().All(c => c.DataPropertyName is not ("PersonnelID" or "PasswordHash" or "Username")));
            GridChecks.AssertBoundValues(grid);
            Control<TextBox>(form, "searchTextBox").Text = "TEST-1";
            Control<Button>(form, "searchButton").PerformClick(); await Until(() => repository.SearchText == "TEST-1");
            Control<ComboBox>(form, "fieldComboBox").SelectedIndex = 1;
            Control<TextBox>(form, "searchTextBox").Text = "Demo";
            Control<Button>(form, "searchButton").PerformClick(); await Until(() => repository.SearchField == PersonnelSearch.LastName);
            Snapshot(form, suite.Directory, "directory-default");
            form.Size = form.MinimumSize; Snapshot(form, suite.Directory, "directory-minimum");
            Control<TextBox>(form, "searchTextBox").Text = "absent";
            Control<Button>(form, "searchButton").PerformClick(); await Until(() => grid.Rows.Count == 0);
            Require(Control<Label>(form, "statusLabel").Text.Contains("No matching"));
            Control<Button>(form, "clearButton").PerformClick(); await Until(() => grid.Rows.Count == 1);
            form.Close();
        });
        await suite.Check("Profile identity, validation, save and reload work", async () =>
        {
            var repository = new FakeRepository(); var session = Session();
            using var form = new MyProfileForm(Service(repository, session, suite.Directory));
            form.Show(); await Until(() => Control<Button>(form, "saveButton").Enabled && Control<ComboBox>(form, "barangayComboBox").SelectedItem is not null);
            Require(Control<Label>(form, "identityLabel").Text.Contains("TEST-1") && Control<Label>(form, "identityLabel").Text.Contains("test.1"));
            Snapshot(form, suite.Directory, "profile-default"); form.Size = form.MinimumSize; Snapshot(form, suite.Directory, "profile-minimum");
            Control<TextBox>(form, "zipTextBox").Text = "x";
            Control<Button>(form, "saveButton").PerformClick(); await Until(() => Control<Label>(form, "statusLabel").Text.Contains("four digits"));
            Require(repository.Row.Contact.ZipCode == "0100");
            Control<TextBox>(form, "zipTextBox").Text = "0100";
            Control<TextBox>(form, "emailTextBox").Text = "updated@example.test";
            int saved = 0; form.ProfileSaved += (_, _) => saved++;
            Control<Button>(form, "saveButton").PerformClick(); await Until(() => saved == 1);
            Require(repository.Row.Contact.Email == "updated@example.test");
            Control<Button>(form, "reloadButton").PerformClick(); await Until(() => Control<Button>(form, "saveButton").Enabled);
            Require(Control<TextBox>(form, "emailTextBox").Text == "updated@example.test");
            form.Close();
        });
        await suite.Check("Region change clears city/barangay until a valid cascade is selected", async () =>
        {
            var repository = new FakeRepository(); using var form = new MyProfileForm(Service(repository, Session(), suite.Directory));
            form.Show(); await Until(() => Control<ComboBox>(form, "barangayComboBox").SelectedItem is not null);
            Control<ComboBox>(form, "regionComboBox").SelectedIndex = 1;
            await Until(() => Control<Button>(form, "saveButton").Enabled);
            Require(Control<ComboBox>(form, "cityComboBox").SelectedIndex == -1 && Control<ComboBox>(form, "barangayComboBox").SelectedIndex == -1);
            Control<Button>(form, "saveButton").PerformClick();
            Require(Control<Label>(form, "statusLabel").Text.Contains("Select a region"));
            Control<ComboBox>(form, "cityComboBox").SelectedIndex = 0;
            await Until(() => Control<ComboBox>(form, "barangayComboBox").Items.Count == 1);
            Control<ComboBox>(form, "barangayComboBox").SelectedIndex = 0;
            Control<Button>(form, "saveButton").PerformClick(); await Until(() => repository.Row.Contact.GeographicLocationID == 102);
            form.Close();
        });
        await suite.Check("Main reuses children, refreshes directory after save and closes dirty editors on logout", async () =>
        {
            var repository = new FakeRepository(); var session = Session();
            using var main = new MainForm(session, () => Service(repository, session, suite.Directory)); main.Show();
            Control<Button>(main, "personnelButton").PerformClick(); Control<Button>(main, "personnelButton").PerformClick();
            Control<Button>(main, "profileButton").PerformClick(); Control<Button>(main, "profileButton").PerformClick();
            Require(main.OwnedForms.Length == 2);
            var directory = main.OwnedForms.OfType<PersonnelDirectoryForm>().Single();
            var profile = main.OwnedForms.OfType<MyProfileForm>().Single();
            await Until(() => Control<ComboBox>(profile, "barangayComboBox").SelectedItem is not null);
            Control<TextBox>(profile, "emailTextBox").Text = "refresh@example.test";
            Control<Button>(profile, "saveButton").PerformClick();
            await Until(() => Equals(Control<DataGridView>(directory, "grid").Rows[0].Cells[8].Value, "refresh@example.test"));
            Control<TextBox>(profile, "streetTextBox").Text = "Unsaved change";
            main.LogoutRequested += (_, _) => session.Clear();
            Control<Button>(main, "logoutButton").PerformClick();
            await Until(() => main.IsDisposed && directory.IsDisposed && profile.IsDisposed);
            Require(!session.IsAuthenticated && repository.Row.Contact.StreetSubdivision == Contact.StreetSubdivision);
        });
        await suite.Check("Closing a loading profile suppresses late results", async () =>
        {
            var repository = new FakeRepository { PendingRead = new(TaskCreationOptions.RunContinuationsAsynchronously) };
            using var form = new MyProfileForm(Service(repository, Session(), suite.Directory));
            form.Show(); await Until(() => repository.Calls == 1);
            form.Close(); repository.PendingRead.SetResult(Record()); await Task.Delay(75);
            Require(form.IsDisposed);
        });
        await suite.Check("Profile load failure offers reload without exposing editable data", async () =>
        {
            var repository = new FakeRepository { Throw = true }; using var form = new MyProfileForm(Service(repository, Session(), suite.Directory));
            form.Show(); await Until(() => Control<Button>(form, "reloadButton").Enabled);
            Require(!Control<Button>(form, "saveButton").Enabled && !Control<Label>(form, "statusLabel").Text.Contains("PRIVATE"));
            repository.Throw = false; Control<Button>(form, "reloadButton").PerformClick();
            await Until(() => Control<ComboBox>(form, "barangayComboBox").SelectedItem is not null); form.Close();
        });
    }
    private static T Control<T>(Control parent, string name) where T : Control => (T)parent.Controls.Find(name, true).Single();
    private static async Task Until(Func<bool> condition)
    {
        var watch = Stopwatch.StartNew();
        while (!condition()) { if (watch.Elapsed > TimeSpan.FromSeconds(10)) throw new TimeoutException(); await Task.Delay(20); }
    }
    private static void Snapshot(Form form, string directory, string name)
    {
        form.PerformLayout();
        using var bitmap = new Bitmap(form.Width, form.Height);
        form.DrawToBitmap(bitmap, new Rectangle(Point.Empty, form.Size));
        bitmap.Save(Path.Combine(directory, name + ".png"), ImageFormat.Png);
    }
}

using System.Diagnostics;
using System.Drawing.Imaging;
using ManilaTMO.WinForms.Data;
using ManilaTMO.WinForms.Forms;
using ManilaTMO.WinForms.Infrastructure;
using ManilaTMO.WinForms.Models;
using ManilaTMO.WinForms.Services;
using static ManilaTMO.SmokeTests.AuthenticationTests;
using static ManilaTMO.SmokeTests.DriverTests;

namespace ManilaTMO.SmokeTests;

internal static class DriverUiTests
{
    internal static Task RunAsync(Suite suite, bool sql = false)
    {
        var done=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var thread=new Thread(()=>
        {
            try
            {
                Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException);
                Application.SetHighDpiMode(HighDpiMode.SystemAware); Application.EnableVisualStyles();
                using var host=new Form {Opacity=0,ShowInTaskbar=false,Width=1,Height=1};
                host.Shown+=async(_,_)=>{try{if(sql) await SqlReadChecksAsync(suite); else await ChecksAsync(suite);done.SetResult();}catch(Exception e){done.SetException(e);}finally{host.Close();}};
                Application.Run(host);
            }
            catch(Exception e){done.TrySetException(e);}
        });
        thread.SetApartmentState(ApartmentState.STA);thread.IsBackground=true;thread.Start();return done.Task;
    }
    private static async Task ChecksAsync(Suite suite)
    {
        await suite.Check("Designer constructors expose named editable controls and explicit grid columns",()=>
        {
            var list=new DriversForm();var edit=new DriverEditForm();
            Require(C<DataGridView>(list,"grid").Columns.Count==8 && !C<DataGridView>(list,"grid").AutoGenerateColumns);
            Require(C<DataGridView>(list,"grid").DataSource is BindingSource { DataSource: Type type } && type == typeof(ManilaTMO.WinForms.Models.DriverRecord));
            Require(C<TableLayoutPanel>(edit,"fieldsPanel").Controls.Count>30);
            Require(C<Panel>(edit,"scrollPanel").AutoScroll && C<DateTimePicker>(edit,"birthDatePicker").ShowCheckBox);
            list.Dispose();list.Dispose();edit.Dispose();edit.Dispose();
        });
        await suite.Check("Unbound driver forms close at runtime",async()=>
        {
            using var list=new DriversForm();using var edit=new DriverEditForm();list.Show();edit.Show();
            await Until(()=>!list.Visible&&!edit.Visible);
        });
        await suite.Check("Driver grid supports search, empty results, age feedback and Clear",async()=>
        {
            var repo=new FakeRepository();using var list=new DriversForm(Service(repo),()=>Service(repo));
            C<DataGridView>(list,"grid").DataError += (_, e) => e.ThrowException = true;
            list.Show();
            await Until(()=>C<DataGridView>(list,"grid").Rows.Count==1);
            var grid=C<DataGridView>(list,"grid");Require(grid.ReadOnly&&!grid.AllowUserToDeleteRows&&!grid.AllowUserToAddRows);
            Require(grid.Columns.Count==8 && !grid.AutoGenerateColumns);
            Require(grid.Columns.Cast<DataGridViewColumn>().Select(c=>c.DataPropertyName).SequenceEqual(new[]
                { "LicenseNumber", "LicenseTypeName", "DisplayName", "CurrentAge", "Gender", "CityName", "ProvinceName", "Status" }));
            Require(Convert.ToString(grid.Rows[0].Cells["licenseColumn"].Value)==Edit.LicenseNumber
                && Convert.ToString(grid.Rows[0].Cells["nameColumn"].Value)==repo.Row.DisplayName
                && Convert.ToInt32(grid.Rows[0].Cells["ageColumn"].Value)==repo.Row.CurrentAge);
            GridChecks.AssertBoundValues(grid);
            Snapshot(list,suite.Directory,"drivers-default");list.Size=list.MinimumSize;Snapshot(list,suite.Directory,"drivers-minimum");
            C<TextBox>(list,"ageTextBox").Text="bad";C<Button>(list,"searchButton").PerformClick();Require(C<Label>(list,"statusLabel").Text.Contains("whole number"));
            C<TextBox>(list,"ageTextBox").Text="25";C<TextBox>(list,"licenseSearchTextBox").Text=Edit.LicenseNumber;
            C<TextBox>(list,"lastNameSearchTextBox").Text="Peña";C<Button>(list,"searchButton").PerformClick();await Until(()=>repo.LastSearch?.Age==25);
            C<TextBox>(list,"lastNameSearchTextBox").Text="absent";C<Button>(list,"searchButton").PerformClick();await Until(()=>grid.Rows.Count==0);
            Require(!C<Button>(list,"editButton").Enabled&&!C<Button>(list,"deactivateButton").Enabled);
            C<Button>(list,"clearButton").PerformClick();await Until(()=>grid.Rows.Count==1);Require(C<TextBox>(list,"ageTextBox").Text=="");list.Close();
        });
        await suite.Check("Editor loads immutable license, age, nullable province and saves permitted fields",async()=>
        {
            var repo=new FakeRepository();using var edit=new DriverEditForm(Service(repo),1);edit.Show();await Loaded(edit);
            Require(C<TextBox>(edit,"licenseTextBox").ReadOnly && C<Label>(edit,"ageValueLabel").Text=="25");
            Require(!C<ComboBox>(edit,"provinceComboBox").Enabled);
            Snapshot(edit,suite.Directory,"driver-edit-default");edit.Size=edit.MinimumSize;Snapshot(edit,suite.Directory,"driver-edit-minimum");
            C<TextBox>(edit,"firstNameTextBox").Text="";C<Button>(edit,"saveButton").PerformClick();await Until(()=>C<Button>(edit,"saveButton").Enabled);
            Require(repo.Writes==0 && C<Label>(edit,"statusLabel").Text.Contains("highlighted"));
            C<TextBox>(edit,"firstNameTextBox").Text="Updated";C<Button>(edit,"saveButton").PerformClick();await Until(()=>edit.IsDisposed);
            Require(repo.Row.Details.FirstName=="Updated");
        });
        await suite.Check("New driver editor requires deliberate DOB and full geographic selection",async()=>
        {
            var repo=new FakeRepository();using var edit=new DriverEditForm(Service(repo));edit.Show();await Loaded(edit);
            Require(!C<TextBox>(edit,"licenseTextBox").ReadOnly&&!C<DateTimePicker>(edit,"birthDatePicker").Checked);
            C<TextBox>(edit,"licenseTextBox").Text="permit-123";C<ComboBox>(edit,"licenseTypeComboBox").SelectedIndex=2;
            Require(C<Label>(edit,"licenseHintLabel").Text.Contains("Provisional"));
            C<TextBox>(edit,"firstNameTextBox").Text="New";C<TextBox>(edit,"lastNameTextBox").Text="Driver";
            C<ComboBox>(edit,"genderComboBox").Text="Female";C<ComboBox>(edit,"civilStatusComboBox").Text="Single";
            C<TextBox>(edit,"streetTextBox").Text="Street";C<TextBox>(edit,"zipTextBox").Text="1000";
            C<ComboBox>(edit,"regionComboBox").SelectedIndex=0;await Until(()=>C<ComboBox>(edit,"cityComboBox").Items.Count==1);
            C<ComboBox>(edit,"cityComboBox").SelectedIndex=0;await Until(()=>C<ComboBox>(edit,"barangayComboBox").Items.Count==1);
            C<ComboBox>(edit,"barangayComboBox").SelectedIndex=0;
            C<Button>(edit,"saveButton").PerformClick();await Until(()=>C<Button>(edit,"saveButton").Enabled);Require(repo.Writes==0);
            C<DateTimePicker>(edit,"birthDatePicker").Value=new(2000,1,1);C<DateTimePicker>(edit,"birthDatePicker").Checked=true;
            foreach (string field in new[] { "firstNameTextBox", "middleNameTextBox", "lastNameTextBox", "suffixTextBox" })
            {
                var input = C<TextBox>(edit, field); string original = input.Text;
                input.Text = "Ana123"; C<Button>(edit,"saveButton").PerformClick();
                await Until(()=>edit.IsDisposed || C<Button>(edit,"saveButton").Enabled);
                Require(!edit.IsDisposed && repo.Writes == 0);
                var errors = (ErrorProvider)typeof(DriverEditForm).GetField("errorProvider", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.GetValue(edit)!;
                Require(errors.GetError(input).Length > 0);
                input.Text = original;
            }
            C<Button>(edit,"saveButton").PerformClick();await Until(()=>edit.IsDisposed);Require(repo.Row.LicenseNumber=="PERMIT-123");
        });
        await suite.Check("Region/province changes clear descendants before selecting a new address",async()=>
        {
            var repo=new FakeRepository();using var edit=new DriverEditForm(Service(repo),1);edit.Show();await Loaded(edit);
            C<ComboBox>(edit,"regionComboBox").SelectedIndex=1;await Until(()=>C<ComboBox>(edit,"provinceComboBox").Items.Count==2);
            Require(C<ComboBox>(edit,"cityComboBox").SelectedIndex==-1&&C<ComboBox>(edit,"barangayComboBox").SelectedIndex==-1);
            C<ComboBox>(edit,"provinceComboBox").SelectedIndex=0;await Until(()=>C<ComboBox>(edit,"cityComboBox").Items.Count==1);
            C<ComboBox>(edit,"cityComboBox").SelectedIndex=0;await Until(()=>C<ComboBox>(edit,"barangayComboBox").Items.Count==1);
            C<ComboBox>(edit,"barangayComboBox").SelectedIndex=0;C<Button>(edit,"saveButton").PerformClick();await Until(()=>edit.IsDisposed);
            Require(repo.Row.Details.ProvinceCode=="0410000000");
        });
        await suite.Check("Inactive driver remains viewable and cannot be edited",async()=>
        {
            var repo=new FakeRepository {Row=Record(active:false)};using var edit=new DriverEditForm(Service(repo),1);edit.Show();
            await Until(()=>C<Label>(edit,"statusLabel").Text.Contains("Inactive record"));
            Require(!C<Button>(edit,"saveButton").Enabled&&!C<TableLayoutPanel>(edit,"fieldsPanel").Enabled);edit.Close();
        });
        await suite.Check("Main reuses driver child and logout disposes dirty nested editor",async()=>
        {
            var repo=new FakeRepository();var session=PersonnelTests.Session();using var main=new MainForm(session,driverFactory:()=>Service(repo,session));main.Show();
            C<Button>(main,"driversButton").PerformClick();C<Button>(main,"driversButton").PerformClick();
            var list=main.OwnedForms.OfType<DriversForm>().Single();await Until(()=>C<DataGridView>(list,"grid").Rows.Count==1);
            C<Button>(list,"editButton").PerformClick();var edit=list.OwnedForms.OfType<DriverEditForm>().Single();await Loaded(edit);
            C<TextBox>(edit,"firstNameTextBox").Text="Unsaved";main.LogoutRequested+=(_,_)=>session.Clear();C<Button>(main,"logoutButton").PerformClick();
            await Until(()=>main.IsDisposed&&list.IsDisposed&&edit.IsDisposed);Require(repo.Writes==0);
        });
        await suite.Check("Closing pending editor suppresses late completion",async()=>
        {
            var repo=new FakeRepository {PendingRead=new(TaskCreationOptions.RunContinuationsAsynchronously)};using var edit=new DriverEditForm(Service(repo),1);edit.Show();
            await Until(()=>repo.Calls==1);edit.Close();repo.PendingRead.SetResult(repo.Row);await Task.Delay(50);Require(edit.IsDisposed);
        });
        await suite.Check("Editor failure permits reload while save stays disabled",async()=>
        {
            var repo=new FakeRepository {Throw=true};using var edit=new DriverEditForm(Service(repo),1);edit.Show();await Until(()=>C<Button>(edit,"reloadButton").Enabled);
            Require(!C<Button>(edit,"saveButton").Enabled);repo.Throw=false;C<Button>(edit,"reloadButton").PerformClick();await Loaded(edit);edit.Close();
        });
    }
    private static async Task SqlReadChecksAsync(Suite suite)
    {
        await suite.Check("Real application drivers render bound cell values for Active, All and Inactive without writes", async () =>
        {
            var repo = new SqlDriverRepository(new());
            var session = PersonnelTests.Session(); // Test identity only; this mode never calls a write or login operation.
            DriverService CreateService() => new(repo, new SqlPersonnelRepository(new()), session,
                new FileExceptionLogger(Path.Combine(suite.Directory, "logs")));
            using var service = CreateService();
            using var list = new DriversForm(service, CreateService);
            var grid = C<DataGridView>(list, "grid");
            grid.DataError += (_, e) => e.ThrowException = true;
            list.Show();
            await Until(() => C<Button>(list, "searchButton").Enabled);
            foreach (var filter in new[] { DriverStatusFilter.Active, DriverStatusFilter.All, DriverStatusFilter.Inactive })
            {
                C<ComboBox>(list, "statusComboBox").SelectedIndex = (int)filter;
                await list.RefreshRecordsAsync();
                var expected = await repo.SearchAsync(new(Status: filter), service.LastSearchDate ?? service.Today, default);
                Require(grid.Columns.Count == 8 && !grid.AutoGenerateColumns && grid.Rows.Count == expected.Count);
                Require(C<Label>(list, "statusLabel").Text == (expected.Count == 0 ? "No matching drivers." :
                    $"{expected.Count} driver(s). Age as of {service.LastSearchDate:dd MMM yyyy}."));
                foreach (DataGridViewRow row in grid.Rows)
                {
                    var driver = (DriverRecord)row.DataBoundItem;
                    Require(expected.Any(d => d.DriverID == driver.DriverID));
                    Require(Convert.ToString(row.Cells["licenseColumn"].Value) == driver.LicenseNumber
                        && Convert.ToString(row.Cells["nameColumn"].Value) == driver.DisplayName
                        && Convert.ToInt32(row.Cells["ageColumn"].Value) == driver.CurrentAge
                        && Convert.ToString(row.Cells["statusColumn"].Value) == driver.Status);
                }
                Console.WriteLine($"Verified {filter}: {expected.Count} displayed driver(s).");
            }
            list.Close();
        });
    }
    private static T C<T>(Control parent,string name) where T:Control => (T)parent.Controls.Find(name,true).Single();
    private static Task Loaded(Form edit)=>Until(()=>C<Button>(edit,"saveButton").Enabled);
    private static async Task Until(Func<bool> condition)
    {var watch=Stopwatch.StartNew();while(!condition()){if(watch.Elapsed>TimeSpan.FromSeconds(10))throw new TimeoutException();await Task.Delay(20);}}
    private static void Snapshot(Form form,string directory,string name)
    {form.PerformLayout();using var bitmap=new Bitmap(form.Width,form.Height);form.DrawToBitmap(bitmap,new Rectangle(Point.Empty,form.Size));bitmap.Save(Path.Combine(directory,name+".png"),ImageFormat.Png);}
}

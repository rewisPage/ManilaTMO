using System.Diagnostics;
using System.Globalization;
using System.Text.Json;
using ManilaTMO.WinForms.Data;
using ManilaTMO.WinForms.Forms;
using ManilaTMO.WinForms.Infrastructure;
using ManilaTMO.WinForms.Models;
using ManilaTMO.WinForms.Services;
using Microsoft.Data.SqlClient;
using static ManilaTMO.SmokeTests.AuthenticationTests;
using static ManilaTMO.SmokeTests.AuthenticationSqlTests;
using static ManilaTMO.SmokeTests.DriverSqlTests;

namespace ManilaTMO.SmokeTests;

internal static class CatalogImportTests
{
    internal static async Task<int> RunAsync(string[] args, string root)
    {
        bool sql = args.SequenceEqual(new[] { "--catalog-sql", "--allow-scratch-writes" });
        bool deployed = args.SequenceEqual(new[] { "--catalog-deployed-sql" });
        if (!sql && !deployed && !args.SequenceEqual(new[] { "--catalog" })) return 1;
        string directory = Path.Combine(root, "tmp", "p3-5-b", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        var suite = new Suite(directory, "catalog import");
        try
        {
            var records = ReadApproved(root);
            await suite.Check("Approved five records retain exact reviewed values and fit the service", () =>
            {
                using var review = JsonDocument.Parse(File.ReadAllText(Path.Combine(root,"docs/p3-5-review/review-manifest.json")));
                var proposed = review.RootElement.GetProperty("candidates").EnumerateArray()
                    .Select(c => c.GetProperty("proposed_record")).Where(r => r.ValueKind != JsonValueKind.Null).Select(Parse).ToArray();
                Require(records.SequenceEqual(proposed) && records.Length == 5);
                Require(records.Select(r => r.ViolationCode).Distinct(StringComparer.OrdinalIgnoreCase).Count() == 5);
                foreach (var r in records) Require(ViolationService.Validate(r).Success && r.FineAmount > 0 && r.ViolationName.StartsWith("LTO reference -"));
            });
            if (sql) await OnUiThread(() => SqlChecks(suite, root, records));
            if (deployed) await OnUiThread(() => DeployedChecks(suite, root, records.Concat(CatalogExpansionTests.ReadExpansion(root)).ToArray()));
        }
        catch (Exception e) { suite.Fail("Catalog infrastructure", e); }
        return suite.Finish();
    }
    private static ViolationEdit Parse(JsonElement r) => new(r.GetProperty("ViolationCode").GetString()!,r.GetProperty("ViolationName").GetString()!,r.GetProperty("ViolationDescription").GetString()!,r.GetProperty("Category").GetString()!,decimal.Parse(r.GetProperty("FineAmount").GetString()!,CultureInfo.InvariantCulture));
    private static ViolationEdit[] ReadApproved(string root)
    {
        using var json = JsonDocument.Parse(File.ReadAllText(Path.Combine(root,"docs/p3-5-review/approved-dataset.json")));
        return json.RootElement.GetProperty("records").EnumerateArray().Select(Parse).ToArray();
    }
    private static async Task SqlChecks(Suite suite, string root, ViolationEdit[] records)
    {
        await using var app = await OpenAsync("ManilaTMO");
        await using var scratch = await OpenAsync("ManilaTMO_P1A_Verification");
        await VerifySchemaAsync(app, root); await VerifySchemaAsync(scratch, root);
        byte[] appBefore=await FingerprintAllAsync(app), before=await FingerprintAllAsync(scratch);
        string payload=File.ReadAllText(Path.Combine(root,"database/p3-5/catalog.sql"));
        string apply=File.ReadAllText(Path.Combine(root,"database/p3-5/apply_catalog.sql"));
        await Execute(scratch,null,"SET XACT_ABORT ON; SET TRANSACTION ISOLATION LEVEL SERIALIZABLE;"+payload);
        var keys=new Dictionary<string,int>();
        foreach (var (table,key) in Tables)
        {
            await using var cmd=new SqlCommand($"SELECT COALESCE(MAX({key}),0) FROM dbo.{table}",scratch);
            keys[table]=Convert.ToInt32(await cmd.ExecuteScalarAsync());
        }
        // This mutation suite intentionally requires an unimported scratch catalog.
        // Never delete or replace an existing reference to make the precondition pass.
        var existing=new SqlViolationRepository(scratch,null!);
        Require((await existing.SearchAsync(new("MTMO-REF-",Status:ViolationStatusFilter.All),default)).Total==0);
        try
        {
            await using (var tx=(SqlTransaction)await scratch.BeginTransactionAsync())
            {
                try
                {
                    await suite.Check("Exact SQL payload inserts five active rows with defaults and correct fields",async()=>
                    {
                        Require(await Apply(scratch,tx,apply)==5);
                        var repo=new SqlViolationRepository(scratch,tx);
                        var page=await repo.SearchAsync(new("MTMO-REF-",Status:ViolationStatusFilter.All),default);
                        Require(page.Total==5);
                        foreach (var r in records)
                        {
                            var actual=await repo.FindCodeAsync(r.ViolationCode,default);
                            Require(actual is not null && actual.Details==r && actual.IsActive && actual.UpdatedAt is null && !actual.HasCharges);
                        }
                    });
                    await suite.Check("Matching rerun inserts zero and preserves every field and timestamp",async()=>
                    {
                        byte[] once=await FingerprintAllAsync(scratch,tx);
                        Require(await Apply(scratch,tx,apply)==0 && once.SequenceEqual(await FingerprintAllAsync(scratch,tx)));
                    });
                    await suite.Check("All pre-existing rows and historical charge snapshots are unchanged",async()=>Require(before.SequenceEqual(await FingerprintAllAsync(scratch,tx,keys))));
                    await suite.Check("P3-C list displays all five imported records and editor loads exact fields",()=>UiChecks(suite,scratch,tx,records));
                    await suite.Check("Imported scratch state still matches all ten-table schema constraints",async()=>
                    {
                        await using var cmd=new SqlCommand("DBCC CHECKCONSTRAINTS WITH ALL_CONSTRAINTS;",scratch,tx);
                        await using var reader=await cmd.ExecuteReaderAsync(); Require(!await reader.ReadAsync());
                    });
                }
                finally { if(tx.Connection is not null) await tx.RollbackAsync(); }
            }
            await suite.Check("Partial matching import adds only four missing rows",async()=>
            {
                await using var tx=(SqlTransaction)await scratch.BeginTransactionAsync();
                try { await Execute(scratch,tx,OneRow("FineAmount")); Require(await Apply(scratch,tx,apply)==4); }
                finally { if(tx.Connection is not null) await tx.RollbackAsync(); }
            });
            foreach (var (label,setup,error) in new (string,string,int)[] {
                ("conflicting existing fine",OneRow("FineAmount+1"),51355),
                ("case-only existing code",OneRow("FineAmount").Replace("SELECT ViolationCode,","SELECT LOWER(ViolationCode),",StringComparison.Ordinal),51355),
                ("inactive existing definition",OneRow("FineAmount")+"UPDATE dbo.Violations SET IsActive=0 WHERE ViolationCode='MTMO-REF-0001';",51355),
                ("duplicate staged code","UPDATE #P35Catalog SET ViolationCode=N'MTMO-REF-0001' WHERE ViolationCode=N'MTMO-REF-0002';",51354),
                ("overlength code","UPDATE #P35Catalog SET ViolationCode=REPLICATE(N'A',21) WHERE ViolationCode=N'MTMO-REF-0001';",51353),
                ("overlength name","UPDATE #P35Catalog SET ViolationName=REPLICATE(N'A',151);",51353),
                ("overlength description","UPDATE #P35Catalog SET ViolationDescription=REPLICATE(N'A',501);",51353),
                ("unapproved category","UPDATE #P35Catalog SET Category=N'Unapproved';",51353),
                ("unknown fine","UPDATE #P35Catalog SET FineAmount=NULL;",51353),
                ("zero fine","UPDATE #P35Catalog SET FineAmount=0;",51353),
                ("negative fine","UPDATE #P35Catalog SET FineAmount=-1;",51353),
                ("currency precision","UPDATE #P35Catalog SET FineAmount=1000.001;",51353),
                ("currency overflow","UPDATE #P35Catalog SET FineAmount=10000000000;",51353),
                ("missing approved row","DELETE #P35Catalog WHERE ViolationCode=N'MTMO-REF-0005';",51352)
            }) await suite.Check("Reject "+label+" without leaving changes",async()=>
            {
                await using var tx=(SqlTransaction)await scratch.BeginTransactionAsync(); bool rejected=false;
                try { await Execute(scratch,tx,setup); await Apply(scratch,tx,apply); }
                catch(SqlException e) when(e.Number==error) { rejected=true; }
                finally { if(tx.Connection is not null) await tx.RollbackAsync(); }
                Require(rejected && before.SequenceEqual(await FingerprintAllAsync(scratch)));
            });
        }
        finally
        {
            await suite.Check("Rollback preserves scratch data in all ten tables",async()=>Require(before.SequenceEqual(await FingerprintAllAsync(scratch))));
            await suite.Check("Application data in all ten tables remains unchanged",async()=>Require(appBefore.SequenceEqual(await FingerprintAllAsync(app))));
            await VerifySchemaAsync(scratch,root);
        }
    }
    private static string OneRow(string fine) => "INSERT dbo.Violations(ViolationCode,ViolationName,ViolationDescription,Category,FineAmount) SELECT ViolationCode,ViolationName,ViolationDescription,Category,"+fine+" FROM #P35Catalog WHERE ViolationCode=N'MTMO-REF-0001';";
    private static async Task Execute(SqlConnection c,SqlTransaction? tx,string sql)
    { await using var cmd=new SqlCommand(sql,c,tx){CommandTimeout=120}; await cmd.ExecuteNonQueryAsync(); }
    private static async Task<int> Apply(SqlConnection c,SqlTransaction tx,string sql)
    { await using var cmd=new SqlCommand("DECLARE @P35Inserted int;\n"+sql+"\nSELECT @P35Inserted;",c,tx){CommandTimeout=120}; return Convert.ToInt32(await cmd.ExecuteScalarAsync()); }
    private static async Task DeployedChecks(Suite suite,string root,ViolationEdit[] records)
    {
        await using var app=await OpenAsync("ManilaTMO");
        await VerifySchemaAsync(app,root);
        byte[] before=await FingerprintAllAsync(app);
        await using var tx=(SqlTransaction)await app.BeginTransactionAsync();
        try
        {
            var repo=new SqlViolationRepository(app,tx);
            await suite.Check("Application catalog contains all exact active approved references",async()=>
            {
                var page=await repo.SearchAsync(new("MTMO-REF-",Status:ViolationStatusFilter.All),default);
                Require(page.Total==records.Length);
                foreach(var expected in records)
                {
                    var actual=await repo.FindCodeAsync(expected.ViolationCode,default);
                    Require(actual is not null && actual.Details==expected && actual.IsActive && actual.UpdatedAt is null);
                }
            });
            await suite.Check("Application list and editors display the deployed approved values",()=>UiChecks(suite,app,tx,records,"application-imported-catalog.png"));
            await suite.Check("Application constraints remain satisfied",async()=>
            {
                await using var cmd=new SqlCommand("DBCC CHECKCONSTRAINTS WITH ALL_CONSTRAINTS;",app,tx);
                await using var reader=await cmd.ExecuteReaderAsync(); Require(!await reader.ReadAsync());
            });
        }
        finally
        {
            if(tx.Connection is not null) await tx.RollbackAsync();
            await suite.Check("Deployed read-only UI checks preserve all ten tables",async()=>Require(before.SequenceEqual(await FingerprintAllAsync(app))));
        }
    }
    internal static async Task UiChecks(Suite suite,SqlConnection c,SqlTransaction tx,ViolationEdit[] records,string screenshot="scratch-imported-catalog.png")
    {
        var repo=new SqlViolationRepository(c,tx);
        ViolationService Service()=>new(repo,PersonnelTests.Session(),new FileExceptionLogger(Path.Combine(suite.Directory,"logs")));
        using var list=new ViolationsForm(Service(),Service); list.Show();
        var grid=Control<DataGridView>(list,"grid");
        await Until(()=>grid.Rows.Count>=5 && Control<Button>(list,"searchButton").Enabled);
        Control<TextBox>(list,"searchTextBox").Text="MTMO-REF-";
        Control<Button>(list,"searchButton").PerformClick(); await Until(()=>grid.Rows.Count==Math.Min(50,records.Length) && Control<Button>(list,"searchButton").Enabled);
        var expected=records.OrderBy(r=>r.ViolationCode).ToArray();
        var seen=new List<ViolationEdit>();
        int pages=(records.Length+49)/50;
        for(int page=1;page<=pages;page++)
        {
            GridChecks.AssertBoundValues(grid);
            var actual=grid.Rows.Cast<DataGridViewRow>().Select(r=>((ViolationRecord)r.DataBoundItem!).Details).ToArray();
            Require(actual.SequenceEqual(expected.Skip((page-1)*50).Take(50)));
            Require(Control<Label>(list,"pageLabel").Text==$"Page {page} of {pages}");
            Require(Control<Button>(list,"previousButton").Enabled==(page>1) && Control<Button>(list,"nextButton").Enabled==(page<pages));
            seen.AddRange(actual);
            using(var pageImage=new Bitmap(list.Width,list.Height)) { list.DrawToBitmap(pageImage,new Rectangle(Point.Empty,list.Size)); pageImage.Save(Path.Combine(suite.Directory,Path.GetFileNameWithoutExtension(screenshot)+$"-page{page}.png")); }
            if(page<pages) { Control<Button>(list,"nextButton").PerformClick(); int next=page+1; await Until(()=>Control<Label>(list,"pageLabel").Text==$"Page {next} of {pages}" && Control<Button>(list,"searchButton").Enabled); }
        }
        Require(seen.SequenceEqual(expected) && seen.Select(r=>r.ViolationCode).Distinct().Count()==records.Length);
        for(int page=pages-1;page>=1;page--)
        {
            Control<Button>(list,"previousButton").PerformClick(); int previous=page;
            await Until(()=>Control<Label>(list,"pageLabel").Text==$"Page {previous} of {pages}" && Control<Button>(list,"searchButton").Enabled);
            Require(grid.Rows.Cast<DataGridViewRow>().Select(r=>((ViolationRecord)r.DataBoundItem!).Details).SequenceEqual(expected.Skip((page-1)*50).Take(50)));
        }
        using(var image=new Bitmap(list.Width,list.Height)) { list.DrawToBitmap(image,new Rectangle(Point.Empty,list.Size)); image.Save(Path.Combine(suite.Directory,screenshot)); }
        list.Close();
        foreach(var r in records)
        {
            var row=(await repo.FindCodeAsync(r.ViolationCode,default))!;
            using var edit=new ViolationEditForm(Service(),row.ViolationID); edit.Show();
            await Until(()=>Control<Button>(edit,"saveButton").Enabled);
            Require(Control<TextBox>(edit,"codeTextBox").Text==r.ViolationCode && Control<TextBox>(edit,"nameTextBox").Text==r.ViolationName && Control<TextBox>(edit,"descriptionTextBox").Text==r.ViolationDescription && Control<ComboBox>(edit,"categoryComboBox").Text==r.Category);
            Require(ViolationService.TryParseFine(Control<TextBox>(edit,"fineTextBox").Text,out decimal fine) && fine==r.FineAmount);
            edit.Close();
        }
    }
    private static T Control<T>(Control parent,string name) where T:Control => (T)parent.Controls.Find(name,true).Single();
    private static async Task Until(Func<bool> test)
    { var watch=Stopwatch.StartNew(); while(!test()) { if(watch.Elapsed>TimeSpan.FromSeconds(15)) throw new TimeoutException(); await Task.Delay(20); } }
    internal static Task OnUiThread(Func<Task> action)
    {
        var done=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var thread=new Thread(()=>
        {
            try
            {
                Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException);
                Application.SetHighDpiMode(HighDpiMode.SystemAware); Application.EnableVisualStyles();
                using var host=new Form {Opacity=0,ShowInTaskbar=false,Width=1,Height=1};
                host.Shown+=async(_,_)=> { try { await action(); done.SetResult(); } catch(Exception e) { done.SetException(e); } finally { host.Close(); } };
                Application.Run(host);
            }
            catch(Exception e) { done.TrySetException(e); }
        });
        thread.SetApartmentState(ApartmentState.STA); thread.IsBackground=true; thread.Start(); return done.Task;
    }
}

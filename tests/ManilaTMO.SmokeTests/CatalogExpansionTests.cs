using System.Text.Json;
using System.Globalization;
using ManilaTMO.WinForms.Data;
using ManilaTMO.WinForms.Models;
using ManilaTMO.WinForms.Services;
using Microsoft.Data.SqlClient;
using static ManilaTMO.SmokeTests.AuthenticationTests;
using static ManilaTMO.SmokeTests.AuthenticationSqlTests;
using static ManilaTMO.SmokeTests.DriverSqlTests;

namespace ManilaTMO.SmokeTests;

internal static class CatalogExpansionTests
{
    internal static ViolationEdit Parse(JsonElement r)=>new(r.GetProperty("ViolationCode").GetString()!,r.GetProperty("ViolationName").GetString()!,r.GetProperty("ViolationDescription").GetString()!,r.GetProperty("Category").GetString()!,decimal.Parse(r.GetProperty("FineAmount").GetString()!,CultureInfo.InvariantCulture));
    internal static ViolationEdit[] ReadExpansion(string root)
    {
        using var json=JsonDocument.Parse(File.ReadAllText(Path.Combine(root,"docs/p3-5-review/approved-expansion.json")));
        return json.RootElement.GetProperty("records").EnumerateArray().Select(Parse).ToArray();
    }
    internal static async Task<int> RunAsync(string[] args,string root)
    {
        bool sql=args.SequenceEqual(new[]{"--catalog-expansion-sql","--allow-scratch-writes"});
        bool deployed=args.SequenceEqual(new[]{"--catalog-expansion-deployed-sql"});
        if(!sql&&!deployed&&!args.SequenceEqual(new[]{"--catalog-expansion"})) return 1;
        string dir=Path.Combine(root,"tmp","p3-5-expansion",Guid.NewGuid().ToString("N")); Directory.CreateDirectory(dir);
        var suite=new Suite(dir,"catalog expansion");
        try
        {
            var additions=ReadExpansion(root);
            using var initial=JsonDocument.Parse(File.ReadAllText(Path.Combine(root,"docs/p3-5-review/approved-dataset.json")));
            var records=initial.RootElement.GetProperty("records").EnumerateArray().Select(Parse).Concat(additions).ToArray();
            await suite.Check("Exact approved expansion matches 47 reviewed records with valid fields",()=>
            {
                using var review=JsonDocument.Parse(File.ReadAllText(Path.Combine(root,"docs/p3-5-review/expansion-manifest.json")));
                var expected=review.RootElement.GetProperty("proposals").EnumerateArray().Select(r=>Parse(r.GetProperty("record"))).ToArray();
                Require(additions.Length==47&&additions.SequenceEqual(expected)&&records.Length==52);
                Require(records.Select(r=>r.ViolationCode).Distinct(StringComparer.OrdinalIgnoreCase).Count()==52);
                foreach(var r in additions) Require(ViolationService.Validate(r).Success&&r.FineAmount>0&&r.ViolationName.StartsWith("LTO reference -"));
            });
            if(sql) await CatalogImportTests.OnUiThread(()=>Scratch(suite,root,records));
            if(deployed) await CatalogImportTests.OnUiThread(()=>Deployed(suite,root,records));
        }
        catch(Exception e){suite.Fail("Expansion infrastructure",e);}
        return suite.Finish();
    }
    private static async Task Execute(SqlConnection c,SqlTransaction? tx,string text)
    { await using var cmd=new SqlCommand(text,c,tx){CommandTimeout=120};await cmd.ExecuteNonQueryAsync(); }
    private static async Task<int> Apply(SqlConnection c,SqlTransaction tx,string text)
    { await using var cmd=new SqlCommand("DECLARE @P35Inserted int;\n"+text+"\nSELECT @P35Inserted;",c,tx){CommandTimeout=120};return Convert.ToInt32(await cmd.ExecuteScalarAsync()); }
    private static async Task Scratch(Suite suite,string root,ViolationEdit[] records)
    {
        await using var app=await OpenAsync("ManilaTMO");await using var scratch=await OpenAsync("ManilaTMO_P1A_Verification");
        await VerifySchemaAsync(scratch,root);
        byte[] before=await FingerprintAllAsync(scratch),appBefore=await FingerprintAllAsync(app);
        var keys=new Dictionary<string,int>();foreach(var(table,key) in Tables){await using var cmd=new SqlCommand($"SELECT COALESCE(MAX({key}),0) FROM dbo.{table}",scratch);keys[table]=Convert.ToInt32(await cmd.ExecuteScalarAsync());}
        var baselineRepo=new SqlViolationRepository(scratch,null!);
        Require((await baselineRepo.SearchAsync(new("MTMO-REF-",Status:ViolationStatusFilter.All),default)).Total==0);
        string sqlDir=Path.Combine(root,"database/p3-5");
        string oldPayload=File.ReadAllText(Path.Combine(sqlDir,"catalog.sql")),oldApply=File.ReadAllText(Path.Combine(sqlDir,"apply_catalog.sql"));
        string payload=File.ReadAllText(Path.Combine(sqlDir,"expansion_catalog.sql")),apply=File.ReadAllText(Path.Combine(sqlDir,"apply_expansion.sql"));
        await Execute(scratch,null,"SET XACT_ABORT ON; SET TRANSACTION ISOLATION LEVEL SERIALIZABLE;");
        try
        {
            await using(var tx=(SqlTransaction)await scratch.BeginTransactionAsync())
            {
                try
                {
                    await Execute(scratch,tx,oldPayload);Require(await Apply(scratch,tx,oldApply)==5);await Execute(scratch,tx,"DROP TABLE #P35Catalog;"+payload);
                    await suite.Check("Expansion inserts 47 exact rows alongside the original five",async()=>{Require(await Apply(scratch,tx,apply)==47);await Exact(scratch,tx,records);});
                    await suite.Check("Matching expansion rerun inserts zero without changing any values",async()=>{var once=await FingerprintAllAsync(scratch,tx);Require(await Apply(scratch,tx,apply)==0&&once.SequenceEqual(await FingerprintAllAsync(scratch,tx)));});
                    await suite.Check("Next shows two rows and Previous restores the first 50",()=>CatalogImportTests.UiChecks(suite,scratch,tx,records,"expanded-scratch.png"));
                    await suite.Check("All existing scratch rows and historical snapshots remain unchanged",async()=>Require(before.SequenceEqual(await FingerprintAllAsync(scratch,tx,keys))));
                    await suite.Check("A partial expansion inserts only its one missing test row",async()=>
                    {
                        // This row was created inside this transaction, never an existing user row.
                        await Execute(scratch,tx,"DELETE dbo.Violations WHERE ViolationCode='MTMO-REF-0052';");
                        Require(await Apply(scratch,tx,apply)==1);await Exact(scratch,tx,records);
                    });
                    await suite.Check("Expanded scratch constraints pass",async()=>{await using var cmd=new SqlCommand("DBCC CHECKCONSTRAINTS WITH ALL_CONSTRAINTS;",scratch,tx);await using var r=await cmd.ExecuteReaderAsync();Require(!await r.ReadAsync());});
                }
                finally{if(tx.Connection is not null)await tx.RollbackAsync();}
            }
            foreach(var(label,change,error) in new(string,string,int)[]{
                ("conflicting fine","INSERT dbo.Violations(ViolationCode,ViolationName,ViolationDescription,Category,FineAmount) SELECT ViolationCode,ViolationName,ViolationDescription,Category,FineAmount+1 FROM #P35Catalog WHERE ViolationCode='MTMO-REF-0006';",51355),
                ("duplicate code","UPDATE #P35Catalog SET ViolationCode='MTMO-REF-0006' WHERE ViolationCode='MTMO-REF-0007';",51354),
                ("overlength description","UPDATE #P35Catalog SET ViolationDescription=REPLICATE(N'A',501);",51353),
                ("fractional currency precision","UPDATE #P35Catalog SET FineAmount=1000.001;",51353),
                ("unknown fine","UPDATE #P35Catalog SET FineAmount=NULL;",51353),
                ("zero fine","UPDATE #P35Catalog SET FineAmount=0;",51353)})
            await suite.Check("Expansion rejects "+label+" and leaves no changes",async()=>
            {
                await using var tx=(SqlTransaction)await scratch.BeginTransactionAsync();bool rejected=false;
                try{await Execute(scratch,tx,payload+change);await Apply(scratch,tx,apply);}
                catch(SqlException e)when(e.Number==error){rejected=true;}
                finally{if(tx.Connection is not null)await tx.RollbackAsync();}
                Require(rejected&&before.SequenceEqual(await FingerprintAllAsync(scratch)));
            });
        }
        finally
        {
            await suite.Check("All scratch data preserved after rollback",async()=>Require(before.SequenceEqual(await FingerprintAllAsync(scratch))));
            await suite.Check("All application data preserved during scratch tests",async()=>Require(appBefore.SequenceEqual(await FingerprintAllAsync(app))));
        }
    }
    private static async Task Exact(SqlConnection c,SqlTransaction tx,ViolationEdit[] records)
    {
        var repo=new SqlViolationRepository(c,tx);Require((await repo.SearchAsync(new("MTMO-REF-",Status:ViolationStatusFilter.All),default)).Total==52);
        foreach(var expected in records){var actual=await repo.FindCodeAsync(expected.ViolationCode,default);Require(actual is not null&&actual.Details==expected&&actual.IsActive&&actual.UpdatedAt is null);}
    }
    private static async Task Deployed(Suite suite,string root,ViolationEdit[] records)
    {
        await using var app=await OpenAsync("ManilaTMO");await VerifySchemaAsync(app,root);var before=await FingerprintAllAsync(app);
        await using var tx=(SqlTransaction)await app.BeginTransactionAsync();
        try
        {
            await suite.Check("Application has 52 exact active approved references",()=>Exact(app,tx,records));
            await suite.Check("Application Next and Previous show 50 then 2 then 50 exact rows",()=>CatalogImportTests.UiChecks(suite,app,tx,records,"expanded-application.png"));
            await suite.Check("Demos are absent from Active and retained inactive with original references",async()=>
            {
                var repo=new SqlViolationRepository(app,tx);
                Require((await repo.SearchAsync(new("DEMO-V",Status:ViolationStatusFilter.Active),default)).Total==0);
                var demos=await repo.SearchAsync(new("DEMO-V",Status:ViolationStatusFilter.Inactive),default);
                Require(demos.Total==3&&demos.Rows.All(r=>r.Category=="Fictional sample"));
                Require(demos.Rows.Single(r=>r.ViolationCode=="DEMO-V01").HasCharges&&demos.Rows.Single(r=>r.ViolationCode=="DEMO-V02").HasCharges);
                Require((await repo.SearchAsync(new(Status:ViolationStatusFilter.Active),default)).Total==52);
            });
            await suite.Check("Expanded application constraints pass",async()=>{await using var cmd=new SqlCommand("DBCC CHECKCONSTRAINTS WITH ALL_CONSTRAINTS;",app,tx);await using var r=await cmd.ExecuteReaderAsync();Require(!await r.ReadAsync());});
        }
        finally{if(tx.Connection is not null)await tx.RollbackAsync();await suite.Check("Deployed checks leave all application data unchanged",async()=>Require(before.SequenceEqual(await FingerprintAllAsync(app))));}
    }
}

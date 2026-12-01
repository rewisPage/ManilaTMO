using System.Data;
using ManilaTMO.WinForms.Data;
using ManilaTMO.WinForms.Infrastructure;
using ManilaTMO.WinForms.Models;
using ManilaTMO.WinForms.Services;
using Microsoft.Data.SqlClient;
using static ManilaTMO.SmokeTests.AuthenticationTests;
using static ManilaTMO.SmokeTests.AuthenticationSqlTests;
using static ManilaTMO.SmokeTests.DriverSqlTests;

namespace ManilaTMO.SmokeTests;

internal static class TrafficEnforcerSqlTests
{
    internal static async Task RunAsync(Suite suite, string root)
    {
        await using var app = await OpenAsync("ManilaTMO"); await using var scratch = await OpenAsync("ManilaTMO_P1A_Verification");
        await VerifySchemaAsync(app, root); await VerifySchemaAsync(scratch, root); await AssertDatabaseAsync(scratch, "ManilaTMO_P1A_Verification");
        var keys = new Dictionary<string, int>();
        foreach (var (table, key) in Tables) { await using var c = new SqlCommand($"SELECT COALESCE(MAX({key}),0) FROM dbo.{table}", scratch); keys[table] = Convert.ToInt32(await c.ExecuteScalarAsync()); }
        byte[] before = await FingerprintAllAsync(scratch), appBefore = await FingerprintAllAsync(app);
        try
        {
            await suite.Check("Existing demo enforcers read without changing application data", async () =>
            {
                var repo=new SqlTrafficEnforcerRepository(new());
                var rows=await repo.SearchAsync(new(Status:TrafficEnforcerStatusFilter.All),default);
                Require(rows.Count>=2);
                foreach(var row in rows) Require(await repo.ReadAsync(row.TrafficEnforcerID,default)==row && await repo.FindBadgeAsync(row.BadgeNumber,default)==row);
            });
            await using var tx = (SqlTransaction)await scratch.BeginTransactionAsync();
            try { await Fixtures(suite, scratch, tx, before, keys); }
            finally { if (tx.Connection is not null) await tx.RollbackAsync(); }
            await suite.Check("Unavailable SQL endpoint returns safe retry feedback", async () =>
            {
                string path = Path.Combine(suite.Directory, "unavailable.json");
                WriteSettings(path, "Server=tcp:127.0.0.1,1;Database=ManilaTMO;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;Connect Timeout=1;ConnectRetryCount=0");
                using var service = new TrafficEnforcerService(new SqlTrafficEnforcerRepository(new(path)), PersonnelTests.Session(), new FileExceptionLogger(Path.Combine(suite.Directory, "logs")));
                var result = await service.SearchAsync(new()); Require(!result.Success && !result.Message.Contains("SqlException"));
            });
        }
        finally
        {
            await suite.Check("Scratch rollback preserves every existing value in all ten tables", async () => Require(before.SequenceEqual(await FingerprintAllAsync(scratch))));
            await suite.Check("Application definitions and historical charges remain unchanged", async () => Require(appBefore.SequenceEqual(await FingerprintAllAsync(app))));
        }
    }
    private static async Task Fixtures(Suite suite,SqlConnection c,SqlTransaction tx,byte[] before,Dictionary<string,int> keys)
    {
        var (actor,driver)=await SeedContextAsync(c,tx,"P3D"); var repo=new SqlTrafficEnforcerRepository(c,tx);
        TrafficEnforcerService Service()=>new(repo,PersonnelTests.Session(actor.PersonnelID,actor.UserAccountID),new FileExceptionLogger(Path.Combine(suite.Directory,"logs")));
        string prefix="P3D"+Guid.NewGuid().ToString("N")[..8].ToUpperInvariant();
        var edit=TrafficEnforcerTests.Edit with {BadgeNumber=prefix+"-1"}; int id=0,ticket=0;
        await suite.Check("Create persists all names, optional nulls and timestamps",async()=>
        {
            using var service=Service(); var result=await service.CreateAsync(edit); Require(result.Success); id=result.Value;
            var row=(await service.LoadAsync(id)).Value!; Require(row.Details==edit && row.IsActive && row.UpdatedAt is null);
        });
        if(id==0) throw new InvalidOperationException("Required fictional fixture missing");
        await suite.Check("Duplicate badge and casing variants produce field feedback",async()=>
        {
            using var service=Service(); var result=await service.CreateAsync(edit with {BadgeNumber=edit.BadgeNumber.ToLowerInvariant()});
            Require(!result.Success && result.Errors!.ContainsKey("BadgeNumber"));
        });
        await suite.Check("Exact badge and literal individual/full-name combined searches",async()=>
        {
            using var service=Service();
            Require((await service.SearchAsync(new(edit.BadgeNumber,"Fictional Demo Enforcer"))).Value!.Any(r=>r.TrafficEnforcerID==id));
            Require((await service.SearchAsync(new(prefix,"Fictional"))).Value!.Count==0);
            Require((await service.SearchAsync(new(edit.BadgeNumber,"Absent"))).Value!.Count==0);
            Require((await service.SearchAsync(new(Name:"' OR 1=1 --"))).Value!.Count==0);
            var special=edit with {BadgeNumber=prefix+"%_[~",FirstName="Literal %_[~",MiddleName=null};
            Require((await service.CreateAsync(special)).Success);
            Require((await service.SearchAsync(new(special.BadgeNumber,"%_[~"))).Value!.Count==1);
        });
        await suite.Check("Corrections keep ID and normalize optional empty names to null",async()=>
        {
            using var service=Service(); await service.LoadAsync(id);
            edit=edit with {BadgeNumber=prefix+"-2",FirstName="José",MiddleName=null,LastName="O'Neil-李",Suffix=null};
            Require((await service.UpdateAsync(edit with {MiddleName=" ",Suffix=" "})).Success);
            var row=(await service.LoadAsync(id)).Value!; Require(row.Details==edit && row.UpdatedAt is not null);
            Require((await service.SearchAsync(new(edit.BadgeNumber,"José O'Neil-李"))).Value!.Count==1);
        });
        await suite.Check("Same timestamp concurrent case-only edit blocks stale update and deactivation",async()=>
        {
            using var service=Service(); var row=(await service.LoadAsync(id)).Value!;
            await using var change=new SqlCommand("UPDATE dbo.TrafficEnforcers SET FirstName=UPPER(FirstName) WHERE TrafficEnforcerID=@id",c,tx); change.Parameters.AddWithValue("@id",id); await change.ExecuteNonQueryAsync();
            Require((await repo.ReadAsync(id,default))!.UpdatedAt==row.UpdatedAt);
            Require((await service.UpdateAsync(edit)).RequiresReload && !await repo.DeactivateAsync(actor,row,default));
            edit=(await repo.ReadAsync(id,default))!.Details;
        });
        await suite.Check("Historical ticket fixture references enforcer's stable internal ID",async()=>
        {
            await using var create=new SqlCommand("""
                INSERT dbo.Tickets(TicketNumber,DriverID,VehicleID,TrafficEnforcerID,EncodedByPersonnelID,ViolationDateTime,GeographicLocationID,StreetLandmark)
                SELECT @number,MIN(d.DriverID),(SELECT MIN(VehicleID) FROM dbo.Vehicles),@id,@person,'2026-01-01',@geo,N'Fictional rollback test' FROM dbo.Drivers d;
                DECLARE @ticket int=CONVERT(int,SCOPE_IDENTITY());
                INSERT dbo.TicketViolations(TicketID,ViolationID,ViolationNameAtRecording,FineAmountAtRecording)
                SELECT @ticket,MIN(ViolationID),N'Original fictional charge',12.34 FROM dbo.Violations;
                SELECT @ticket;
                """,c,tx);
            create.Parameters.AddWithValue("@number","P3D"+Guid.NewGuid().ToString("N")); create.Parameters.AddWithValue("@id",id); create.Parameters.AddWithValue("@person",actor.PersonnelID); create.Parameters.AddWithValue("@geo",driver.Contact.GeographicLocationID);
            ticket=(int)(await create.ExecuteScalarAsync())!;
            using var service=Service(); await service.LoadAsync(id); edit=edit with {BadgeNumber=prefix+"-REFERENCED",LastName="Corrected"}; Require((await service.UpdateAsync(edit)).Success);
            await AssertHistory();
        });
        await suite.Check("Inactive and mismatched actors cannot write",async()=>
        {
            var row=(await repo.ReadAsync(id,default))!; Require(!await repo.UpdateAsync(actor with {PersonnelID=int.MaxValue},row,edit,default));
            await using var command=new SqlCommand("UPDATE dbo.UserAccounts SET IsActive=0 WHERE UserAccountID=@id",c,tx); command.Parameters.AddWithValue("@id",actor.UserAccountID); await command.ExecuteNonQueryAsync();
            Require(await repo.CreateAsync(actor,edit with {BadgeNumber=prefix+"-DENY"},default) is null && !await repo.DeactivateAsync(actor,row,default));
            command.CommandText="UPDATE dbo.UserAccounts SET IsActive=1 WHERE UserAccountID=@id"; await command.ExecuteNonQueryAsync();
        });
        await suite.Check("Soft-deleted ticket and charges survive enforcer deactivation",async()=>
        {
            await using var delete=new SqlCommand("UPDATE dbo.Tickets SET IsDeleted=1,DeletedAt=EncodedAt,DeletedByPersonnelID=@person WHERE TicketID=@ticket",c,tx); delete.Parameters.AddWithValue("@person",actor.PersonnelID); delete.Parameters.AddWithValue("@ticket",ticket); await delete.ExecuteNonQueryAsync();
            using var service=Service(); var row=(await service.LoadAsync(id)).Value!; Require((await service.DeactivateAsync(row)).Success);
            Require((await service.SearchAsync(new(edit.BadgeNumber))).Value!.Count==0);
            Require(!(await service.ActiveEnforcersAsync("Corrected")).Value!.Any(r=>r.TrafficEnforcerID==id));
            Require((await service.FindBadgeAsync(edit.BadgeNumber)).Value is {IsActive:false});
            Require((await service.SearchAsync(new(edit.BadgeNumber,Status:TrafficEnforcerStatusFilter.Inactive))).Value!.Count==1);
            Require(!(await service.CreateAsync(edit)).Success && !(await service.UpdateAsync(edit)).Success);
            await AssertHistory();
        });
        await suite.Check("Existing values unchanged even before rollback",async()=>Require(before.SequenceEqual(await FingerprintAllAsync(c,tx,keys))));
        async Task AssertHistory()
        {
            await using var check=new SqlCommand("SELECT COUNT(*) FROM dbo.Tickets t JOIN dbo.TicketViolations v ON v.TicketID=t.TicketID WHERE t.TicketID=@ticket AND t.TrafficEnforcerID=@id AND v.ViolationNameAtRecording=N'Original fictional charge' AND v.FineAmountAtRecording=12.34",c,tx);
            check.Parameters.AddWithValue("@ticket",ticket);check.Parameters.AddWithValue("@id",id);Require((int)(await check.ExecuteScalarAsync())! ==1);
        }
    }
}

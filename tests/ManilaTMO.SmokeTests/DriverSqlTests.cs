using System.Data;
using System.Security.Cryptography;
using System.Text;
using ManilaTMO.WinForms.Data;
using ManilaTMO.WinForms.Infrastructure;
using ManilaTMO.WinForms.Models;
using ManilaTMO.WinForms.Services;
using Microsoft.Data.SqlClient;
using static ManilaTMO.SmokeTests.AuthenticationTests;
using static ManilaTMO.SmokeTests.AuthenticationSqlTests;

namespace ManilaTMO.SmokeTests;

internal static class DriverSqlTests
{
    internal static readonly (string Table, string Key)[] Tables = [("Drivers","DriverID"),("Vehicles","VehicleID"),("Tickets","TicketID"),
        ("TicketViolations","TicketViolationID"),("LicenseTypes","LicenseTypeID"),("GeographicLocations","GeographicLocationID"),
        ("AgencyPersonnel","PersonnelID"),("UserAccounts","UserAccountID"),("Violations","ViolationID"),("TrafficEnforcers","TrafficEnforcerID")];
    internal static async Task RunAsync(Suite suite, string root)
    {
        await using var app = await OpenAsync("ManilaTMO");
        await using var scratch = await OpenAsync("ManilaTMO_P1A_Verification");
        await VerifySchemaAsync(app,root); await VerifySchemaAsync(scratch,root);
        var keys = new Dictionary<string,int>();
        foreach (var (table,key) in Tables)
        { await using var c = new SqlCommand($"SELECT COALESCE(MAX({key}),0) FROM dbo.{table}",scratch); keys[table] = Convert.ToInt32(await c.ExecuteScalarAsync()); }
        var appBefore = await FingerprintAllAsync(app); var before = await FingerprintAllAsync(scratch);
        try
        {
            await suite.Check("Real application driver records support license, surname and age reads",async () =>
            {
                var repo = new SqlDriverRepository(new()); var date = DateOnly.FromDateTime(DateTime.UtcNow.AddHours(8));
                var all = await repo.SearchAsync(new(Status: DriverStatusFilter.All),date,default);
                // Compare with current owner data, not the original two-row demonstration seed.
                await using var expectedCommand = new SqlCommand("SELECT DriverID FROM dbo.Drivers ORDER BY DriverID;", app);
                await using var expectedReader = await expectedCommand.ExecuteReaderAsync();
                var expectedIds = new List<int>();
                while (await expectedReader.ReadAsync()) expectedIds.Add(expectedReader.GetInt32(0));
                Require(all.Select(row => row.DriverID).OrderBy(id => id).SequenceEqual(expectedIds));
                foreach(var row in all)
                {
                    Require((await repo.SearchAsync(new(row.LicenseNumber,Status: DriverStatusFilter.All),date,default)).Single().DriverID == row.DriverID);
                    Require((await repo.SearchAsync(new(LastName: row.Details.LastName,Status: DriverStatusFilter.All),date,default)).Any(x => x.DriverID == row.DriverID));
                    Require((await repo.SearchAsync(new(Age: row.CurrentAge,Status: DriverStatusFilter.All),date,default)).Any(x => x.DriverID == row.DriverID));
                    Require(row.CurrentAge == DriverService.CalculateAge(row.Details.DateOfBirth!.Value,date));
                }
            });
            await AssertDatabaseAsync(scratch,"ManilaTMO_P1A_Verification");
            await using (var tx = (SqlTransaction)await scratch.BeginTransactionAsync())
            {
                try { await FixtureChecksAsync(suite,scratch,tx,keys,before); }
                finally { await tx.RollbackAsync(); }
            }
            await suite.Check("SQL immutable-license trigger rejects even case-only changes",async () =>
            {
                await using var tx = (SqlTransaction)await scratch.BeginTransactionAsync();
                try
                {
                    var (actor,edit) = await SeedContextAsync(scratch,tx);
                    var repo = new SqlDriverRepository(scratch,tx); int id = (await repo.CreateAsync(actor,edit,default))!.Value;
                    await using var c = new SqlCommand("UPDATE dbo.Drivers SET LicenseNumber=LOWER(LicenseNumber) WHERE DriverID=@id",scratch,tx);
                    c.Parameters.Add("@id",SqlDbType.Int).Value=id;
                    try { await c.ExecuteNonQueryAsync(); throw new InvalidOperationException("Expected immutable guard"); }
                    catch(SqlException e) when(e.Number==51104) { }
                }
                finally { if(tx.Connection is not null) await tx.RollbackAsync(); }
            });
            await suite.Check("Unavailable SQL endpoint returns safe feedback", async () =>
            {
                string path=Path.Combine(suite.Directory,"unavailable.json");
                WriteSettings(path,"Server=tcp:127.0.0.1,1;Database=ManilaTMO;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;Connect Timeout=1;ConnectRetryCount=0");
                var session=PersonnelTests.Session(); var geo=new DriverTests.FakeRepository();
                using var service=new DriverService(new SqlDriverRepository(new(path)),geo,session,new FileExceptionLogger(Path.Combine(suite.Directory,"logs")));
                var result=await service.SearchAsync(new()); Require(!result.Success && !result.Message.Contains("SqlException"));
            });
        }
        finally
        {
            await suite.Check("Scratch rollback preserves every existing value in all ten tables",async()=>Require(before.SequenceEqual(await FingerprintAllAsync(scratch))));
            await suite.Check("Application data in all ten tables remains unchanged",async()=>Require(appBefore.SequenceEqual(await FingerprintAllAsync(app))));
        }
    }
    private static async Task FixtureChecksAsync(Suite suite, SqlConnection connection, SqlTransaction tx, Dictionary<string,int> keys, byte[] before)
    {
        var (actor,edit) = await SeedContextAsync(connection,tx);
        var repo = new SqlDriverRepository(connection,tx); var geo = new SqlPersonnelRepository(connection,tx);
        var session=PersonnelTests.Session(actor.PersonnelID,actor.UserAccountID);
        DriverService Service(DateOnly? date=null) => new(repo,geo,session,new FileExceptionLogger(Path.Combine(suite.Directory,"logs")),()=>date??DriverTests.Today);
        int id=0;
        await suite.Check("SQL creates complete regular driver and maps optional fields/timestamps",async()=>
        {
            using var service=Service(); var result=await service.CreateAsync(edit); Require(result.Success); id=result.Value;
            var row=(await service.LoadAsync(id)).Value!; Require(row.Details==edit && row.IsActive && row.UpdatedAt is null && row.CreatedAt.Year>=2026);
        });
        if(id==0) throw new InvalidOperationException("Required driver fixture creation failed");
        await suite.Check("SQL rejects duplicate identifier including differently cased input",async()=>
        { using var service=Service(); var result=await service.CreateAsync(edit with {LicenseNumber=edit.LicenseNumber.ToLowerInvariant()}); Require(!result.Success && result.Message.Contains("already exists")); });
        await suite.Check("SQL stores Student and Conductor credentials under provisional type rules",async()=>
        {
            foreach(byte type in new byte[]{3,4})
            { using var service=Service(); var result=await service.CreateAsync(edit with {LicenseTypeID=type,LicenseNumber="PERMIT-"+type+Guid.NewGuid().ToString("N")[..12]}); Require(result.Success); }
        });
        await suite.Check("SQL searches combine exact license, literal wildcard surname and age",async()=>
        {
            using var service=Service();
            Require((await service.SearchAsync(new(edit.LicenseNumber,"%_[~",26))).Value!.Single().DriverID==id);
            Require((await service.SearchAsync(new(edit.LicenseNumber[..5]))).Value!.Count==0);
            Require((await service.SearchAsync(new(LastName:"' OR 1=1 --"))).Value!.Count==0);
            Require((await service.SearchAsync(new(edit.LicenseNumber,Age:25))).Value!.Count==0);
        });
        await suite.Check("SQL ages agree with C# across birthdays and leap days",async()=>
        {
            var birth=new DateOnly(2000,2,29);
            int leap=(await repo.CreateAsync(actor,edit with {LicenseTypeID=3,LicenseNumber="LEAP-"+Guid.NewGuid().ToString("N")[..14],DateOfBirth=birth},default))!.Value;
            foreach(var date in new[]{new DateOnly(2025,2,28),new(2025,3,1),new(2024,2,28),new(2024,2,29),new(2026,11,22),new(2026,11,23),new(2026,11,24)})
            {
                foreach(int rowId in new[]{id,leap})
                {
                    var row=(await repo.ReadAsync(rowId,date,default))!; int age=DriverService.CalculateAge(row.Details.DateOfBirth!.Value,date);
                    Require(row.CurrentAge==age);
                    Require((await repo.SearchAsync(new(row.LicenseNumber,Age:age),date,default)).Single().DriverID==rowId);
                    Require((await repo.SearchAsync(new(row.LicenseNumber,Age:age+1),date,default)).Count==0);
                }
            }
        });
        await suite.Check("Shared geography supports NCR, provincial and non-provincial city paths",async()=>
        {
            var provinces=await geo.ProvincesAsync(edit.RegionCode,default); Require(provinces.Any(p=>p.Code==""));
            Require((await geo.CitiesAsync(edit.RegionCode,null,default)).Any(c=>c.Code==edit.CityCode));
            await using var c=new SqlCommand("SELECT TOP(1) GeographicLocationID,RegionCode,ProvinceCode,CityMunicipalityCode FROM dbo.GeographicLocations WHERE ProvinceCode IS NOT NULL ORDER BY GeographicLocationID",connection,tx);
            await using var r=await c.ExecuteReaderAsync(); Require(await r.ReadAsync()); int location=r.GetInt32(0); string region=r.GetString(1),province=r.GetString(2),city=r.GetString(3); await r.CloseAsync();
            Require((await geo.ProvincesAsync(region,default)).Any(p=>p.Code==province));
            Require((await geo.CitiesAsync(region,province,default)).Any(p=>p.Code==city));
            Require(await geo.MatchesAsync(location,region,province,city,default));
            Require(!await geo.MatchesAsync(location,region,null,city,default));
        });
        await suite.Check("SQL hierarchy/FK/type validation rejects invalid writes",async()=>
        {
            using var service=Service(); await service.LoadAsync(id);
            Require(!(await service.UpdateAsync(edit with {CityCode="9999999999"})).Success);
            Require(!(await service.UpdateAsync(edit with {Contact=edit.Contact with {GeographicLocationID=int.MaxValue}})).Success);
            Require(await repo.CreateAsync(actor,edit with {LicenseTypeID=255},default) is null);
            Require((await repo.ReadAsync(id,DriverTests.Today,default))!.Details==edit);
        });
        await suite.Check("SQL updates permitted fields and preserves immutable identity",async()=>
        {
            using var service=Service(); await service.LoadAsync(id);
            var updated=edit with {FirstName="Updated",MiddleName="M",Suffix="Jr.",Contact=edit.Contact with {HouseNumber="12",MobileNumber="+63 900 1234567",Email="updated@example.test"}};
            Require((await service.UpdateAsync(updated)).Success);
            var row=(await service.LoadAsync(id)).Value!; Require(row.Details==updated && row.UpdatedAt is not null && row.LicenseNumber==edit.LicenseNumber);
            Require(!(await service.UpdateAsync(updated with {LicenseNumber="Z00-00-000000"})).Success);
        });
        await suite.Check("Deployed FK and ZIP constraints reject invalid fixture values",async()=>
        {
            foreach (string assignment in new[]{"GeographicLocationID=2147483647","ZipCode='ABCD'"})
            {
                await using var c=new SqlCommand("UPDATE dbo.Drivers SET "+assignment+" WHERE DriverID=@id",connection,tx);
                c.Parameters.Add("@id",SqlDbType.Int).Value=id;
                try {await c.ExecuteNonQueryAsync();throw new InvalidOperationException("Expected constraint rejection");}
                catch(SqlException e) when(e.Number==547) { }
            }
        });
        await suite.Check("SQL snapshot detects case-only concurrent changes and preserves nullable resets",async()=>
        {
            using var service=Service(); var old=(await service.LoadAsync(id)).Value!;
            Require(await repo.UpdateAsync(actor,old,old.Details with {FirstName="UPDATED"},default));
            Require((await service.UpdateAsync(old.Details)).RequiresReload);
            var current=(await service.LoadAsync(id)).Value!;
            Require((await service.UpdateAsync(current.Details with {Contact=current.Details.Contact with {HouseNumber=null,MobileNumber=null,Email=null}})).Success);
            Require((await repo.ReadAsync(id,DriverTests.Today,default))!.Details.Contact.Email is null);
        });
        await suite.Check("SQL writes reject mismatched and inactive actor identities",async()=>
        {
            var row=(await repo.ReadAsync(id,DriverTests.Today,default))!;
            Require(!await repo.UpdateAsync(actor with {PersonnelID=int.MaxValue},row,row.Details,default));
            await using var c=new SqlCommand("UPDATE dbo.UserAccounts SET IsActive=0 WHERE UserAccountID=@id",connection,tx); c.Parameters.Add("@id",SqlDbType.Int).Value=actor.UserAccountID; await c.ExecuteNonQueryAsync();
            Require(!await repo.DeactivateAsync(actor,row,default));
            c.CommandText="UPDATE dbo.UserAccounts SET IsActive=1 WHERE UserAccountID=@id"; await c.ExecuteNonQueryAsync();
        });
        await suite.Check("Deactivation preserves vehicle, ticket and historical charge relationships",async()=>
        {
            await using var c=new SqlCommand("""
                INSERT dbo.Vehicles(PlateNumber,VehicleType,VehicleColor,VehicleMake,OwnerLicenseNumber)
                VALUES(@plate,N'Test',N'Test',N'Test',@license);
                DECLARE @vehicle int=CONVERT(int,SCOPE_IDENTITY());
                INSERT dbo.Tickets(TicketNumber,DriverID,VehicleID,TrafficEnforcerID,EncodedByPersonnelID,ViolationDateTime,GeographicLocationID,StreetLandmark)
                SELECT @ticket,@driver,@vehicle,MIN(TrafficEnforcerID),@personnel,'2026-01-01',@geo,N'Rollback only' FROM dbo.TrafficEnforcers;
                DECLARE @ticketid int=CONVERT(int,SCOPE_IDENTITY());
                INSERT dbo.TicketViolations(TicketID,ViolationID,ViolationNameAtRecording,FineAmountAtRecording)
                SELECT TOP(1) @ticketid,ViolationID,N'Historical fixture',12.34 FROM dbo.Violations ORDER BY ViolationID;
                SELECT @ticketid;
                """,connection,tx);
            c.Parameters.AddWithValue("@plate","P3A"+Guid.NewGuid().ToString("N")[..12]); c.Parameters.AddWithValue("@ticket","P3A"+Guid.NewGuid().ToString("N"));
            c.Parameters.AddWithValue("@license",edit.LicenseNumber); c.Parameters.AddWithValue("@driver",id); c.Parameters.AddWithValue("@personnel",actor.PersonnelID); c.Parameters.AddWithValue("@geo",edit.Contact.GeographicLocationID);
            int ticket=(int)(await c.ExecuteScalarAsync())!;
            using var service=Service(); var original=(await service.LoadAsync(id)).Value!;
            Require((await service.DeactivateAsync(original)).Success);
            var inactive=(await service.LoadAsync(id)).Value!; Require(!inactive.IsActive && inactive.Details==original.Details);
            Require((await service.ActiveDriversAsync(edit.LicenseNumber)).Value!.Count==0);
            Require((await service.SearchAsync(new(edit.LicenseNumber,Status:DriverStatusFilter.Inactive))).Value!.Single().DriverID==id);
            Require(!(await service.CreateAsync(edit)).Success);
            await using var verify=new SqlCommand("SELECT COUNT(*) FROM dbo.Tickets t JOIN dbo.Drivers d ON d.DriverID=t.DriverID JOIN dbo.Vehicles v ON v.VehicleID=t.VehicleID JOIN dbo.TicketViolations tv ON tv.TicketID=t.TicketID WHERE t.TicketID=@id AND d.IsActive=0 AND v.OwnerLicenseNumber=d.LicenseNumber AND tv.FineAmountAtRecording=12.34 AND tv.ViolationNameAtRecording=N'Historical fixture'",connection,tx);
            verify.Parameters.AddWithValue("@id",ticket); Require((int)(await verify.ExecuteScalarAsync())! ==1);
        });
        await suite.Check("Existing rows in all ten tables remain unchanged before fixture rollback",async()=>Require(before.SequenceEqual(await FingerprintAllAsync(connection,tx,keys))));
    }
    internal static async Task<(AuthenticatedSession Actor,DriverEdit Edit)> SeedContextAsync(SqlConnection c,SqlTransaction tx, string prefix = "P3A")
    {
        string tag=prefix+Guid.NewGuid().ToString("N")[..14];
        await using var command=new SqlCommand("""
            INSERT dbo.AgencyPersonnel(PersonnelNumber,FirstName,LastName,StreetSubdivision,GeographicLocationID,ZipCode)
            SELECT @tag,N'Rollback',N'Only',N'Test',MIN(GeographicLocationID),'1000' FROM dbo.GeographicLocations WHERE CityMunicipalityCode='1380600000';
            DECLARE @person int=CONVERT(int,SCOPE_IDENTITY());
            INSERT dbo.UserAccounts(PersonnelID,Username,PasswordHash) VALUES(@person,@tag,N'Non-login rollback fixture');
            SELECT @person,CONVERT(int,SCOPE_IDENTITY());
            SELECT TOP(1) GeographicLocationID,RegionCode,ProvinceCode,CityMunicipalityCode FROM dbo.GeographicLocations WHERE CityMunicipalityCode='1380600000' ORDER BY GeographicLocationID;
            """,c,tx);
        command.Parameters.Add("@tag",SqlDbType.VarChar,20).Value=tag;
        await using var r=await command.ExecuteReaderAsync(); Require(await r.ReadAsync()); int person=r.GetInt32(0),account=r.GetInt32(1);
        Require(await r.NextResultAsync() && await r.ReadAsync());
        var edit=DriverTests.Edit with {LicenseNumber=$"Z99-99-{RandomNumberGenerator.GetInt32(100000,1000000)}", LastName="Literal%_[~Name",
            DateOfBirth=new(2000,11,23),RegionCode=r.GetString(1),ProvinceCode=r.IsDBNull(2)?null:r.GetString(2),CityCode=r.GetString(3),Contact=DriverTests.Edit.Contact with {GeographicLocationID=r.GetInt32(0)}};
        return(new(account,person,tag,tag,"Rollback only"),edit);
    }
    internal static async Task<byte[]> FingerprintAllAsync(SqlConnection c,SqlTransaction? tx=null,Dictionary<string,int>? maxKeys=null)
    {
        using var hash=IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        foreach(var (table,key) in Tables)
        {
            await using var command=new SqlCommand($"SELECT * FROM dbo.{table}"+(maxKeys is null ? "" : $" WHERE {key}<=@max")+$" ORDER BY {key} FOR JSON PATH, INCLUDE_NULL_VALUES",c,tx) {CommandTimeout=60};
            if(maxKeys is not null) command.Parameters.AddWithValue("@max",maxKeys[table]);
            await using var r=await command.ExecuteReaderAsync();
            while(await r.ReadAsync()) { byte[] bytes=Encoding.UTF8.GetBytes(r.GetString(0)); hash.AppendData(bytes); CryptographicOperations.ZeroMemory(bytes); }
        }
        return hash.GetHashAndReset();
    }
}

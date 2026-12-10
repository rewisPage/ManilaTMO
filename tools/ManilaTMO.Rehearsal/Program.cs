using System.Data;
using System.Globalization;
using System.Security.Cryptography;
using System.Text.Json;
using ManilaTMO.DatabaseSetup;
using Microsoft.Data.SqlClient;

// One approved P7-D fixture set. Never called by the regression runner.
// This helper seeds eight dependencies only; tickets and edits use the real EXE.
internal static class Program
{
    const string Target = "ManilaTMO_P4A_CommitVerification";
    const string Username = "p7d.rehearsal.a";
    static readonly string[] Databases = ["ManilaTMO", "ManilaTMO_P1A_Verification", Target];
    static readonly Dictionary<string, string> Tables = new()
    {
        ["AgencyPersonnel"]="PersonnelID", ["Drivers"]="DriverID", ["GeographicLocations"]="GeographicLocationID",
        ["LicenseTypes"]="LicenseTypeID", ["Tickets"]="TicketID", ["TicketViolations"]="TicketViolationID",
        ["TrafficEnforcers"]="TrafficEnforcerID", ["UserAccounts"]="UserAccountID", ["Vehicles"]="VehicleID", ["Violations"]="ViolationID"
    };
    static string Root = Directory.GetCurrentDirectory();
    static string Evidence = Path.Combine(Root, "tmp", "p7-d", "rehearsal-20261209-a");
    static readonly JsonSerializerOptions Json = new() { WriteIndented=true };
    sealed record State(long MaxKey, long Rows, string Hash);
    sealed record Lookup(int GeographicLocationID, string BarangayName, string BarangayCode);
    static void Require(bool condition, string reason) { if (!condition) throw new InvalidOperationException(reason); }
    static T Read<T>(string name) => JsonSerializer.Deserialize<T>(File.ReadAllText(Path.Combine(Evidence,name)))!;
    static void WriteNew<T>(string name, T value)
    {
        using var stream = new FileStream(Path.Combine(Evidence,name), FileMode.CreateNew);
        JsonSerializer.Serialize(stream,value,Json);
    }
    static SqlConnection Open(string database)
    {
        Require(Databases.Contains(database), "Unapproved database.");
        var c = new SqlConnection("Server=.\\SQLEXPRESS;Database="+database+";Integrated Security=True;Encrypt=True;TrustServerCertificate=True;Connect Timeout=5;ConnectRetryCount=0;Pooling=False");
        try {
            c.Open();
            using var cmd = new SqlCommand("SELECT DB_NAME(), DB_ID(), DATABASEPROPERTYEX(DB_NAME(),'Status');",c);
            using var r=cmd.ExecuteReader(); Require(r.Read() && r.GetString(0)==database && Convert.ToInt32(r.GetValue(1))>4 && r.GetString(2)=="ONLINE","Unexpected database identity/status.");
            return c;
        } catch { c.Dispose(); throw; }
    }
    static void Schema(SqlConnection c)
    {
        string sql=string.Join("\n",new[]{"expected_schema.sql","expected_indexes_and_guards.sql","assert_schema.sql"}.Select(n=>File.ReadAllText(Path.Combine(Root,"database","verification",n))));
        const string original="N'ManilaTMO', N'ManilaTMO_P1A_Verification'";
        Require(sql.Contains(original),"Schema assertion target guard not found.");
        // Fixed-target copy in memory only; original scripts and their guards are untouched.
        sql=sql.Replace(original,"N'"+c.Database+"'").Replace("$(SchemaStage)","COMPLETE");
        using var cmd=new SqlCommand(sql,c){CommandTimeout=60}; cmd.ExecuteNonQuery();
    }
    static State Fingerprint(SqlConnection c,string table,long? maximum=null, long? exact=null,string[]? omit=null)
    {
        string key=Tables[table];
        using var cmd=new SqlCommand($"SELECT * FROM dbo.[{table}] WHERE (@max IS NULL OR [{key}]<=@max) AND (@exact IS NULL OR [{key}]=@exact) ORDER BY [{key}];",c){CommandTimeout=120};
        cmd.Parameters.Add("@max",SqlDbType.BigInt).Value=(object?)maximum??DBNull.Value;
        cmd.Parameters.Add("@exact",SqlDbType.BigInt).Value=(object?)exact??DBNull.Value;
        using var memory=new MemoryStream(); using var writer=new BinaryWriter(memory); using var r=cmd.ExecuteReader();
        long rows=0,max=0;
        while(r.Read()) {
            rows++; max=Math.Max(max,Convert.ToInt64(r[key]));
            for(int i=0;i<r.FieldCount;i++) {
                if(omit?.Contains(r.GetName(i))==true) continue;
                writer.Write(r.GetName(i)); writer.Write(r.GetDataTypeName(i)); writer.Write(!r.IsDBNull(i));
                if(r.IsDBNull(i))continue;
                object v=r.GetValue(i);
                writer.Write(v is DateTime d?d.ToString("O",CultureInfo.InvariantCulture):v is byte[] b?Convert.ToBase64String(b):v is IFormattable f?f.ToString(null,CultureInfo.InvariantCulture):v.ToString()!);
            }
        }
        writer.Flush(); return new(max,rows,Convert.ToHexString(SHA256.HashData(memory.ToArray())));
    }
    static void NoCollisions(SqlConnection c,SqlTransaction? tx=null)
    {
        using var cmd=new SqlCommand("""
            SELECT (SELECT COUNT(*) FROM dbo.Drivers WITH(UPDLOCK,HOLDLOCK) WHERE LicenseNumber IN ('Z77-70-000001','Z77-70-000002'))
              +(SELECT COUNT(*) FROM dbo.Vehicles WITH(UPDLOCK,HOLDLOCK) WHERE PlateNumber='P7D-DEMO-A')
              +(SELECT COUNT(*) FROM dbo.TrafficEnforcers WITH(UPDLOCK,HOLDLOCK) WHERE BadgeNumber='P7D-ENFORCER-A')
              +(SELECT COUNT(*) FROM dbo.Violations WITH(UPDLOCK,HOLDLOCK) WHERE ViolationCode IN ('P7D-DEMO-A','P7D-DEMO-B'))
              +(SELECT COUNT(*) FROM dbo.AgencyPersonnel WITH(UPDLOCK,HOLDLOCK) WHERE PersonnelNumber='P7D-PERSON-A')
              +(SELECT COUNT(*) FROM dbo.UserAccounts WITH(UPDLOCK,HOLDLOCK) WHERE Username='p7d.rehearsal.a')
              +(SELECT COUNT(*) FROM dbo.Tickets WITH(UPDLOCK,HOLDLOCK) WHERE TicketNumber IN
                ('P7DEMO-20261209-A-SEARCH','P7DEMO-20261209-A-EDIT','P7DEMO-20261209-A-DELETE'));
            """,c,tx);
        Require(Convert.ToInt32(cmd.ExecuteScalar())==0,"Rehearsal key collision: stop without overwrite or suffix change.");
    }
    static void Preflight()
    {
        Require(!File.Exists(Path.Combine(Evidence,"baseline.json")),"Baseline already exists; do not replace it.");
        var baseline=new Dictionary<string,Dictionary<string,State>>();
        foreach(string db in Databases) {
            using var c=Open(db); Schema(c);
            baseline[db]=Tables.Keys.ToDictionary(t=>t,t=>Fingerprint(c,t));
            Console.WriteLine($"Read-only baseline: {db}; 10 tables; {baseline[db].Values.Sum(x=>x.Rows)} rows.");
        }
        using var target=Open(Target); NoCollisions(target);
        using var cmd=new SqlCommand("SELECT TOP(1) GeographicLocationID,BarangayName,BarangayCode FROM dbo.GeographicLocations WHERE CityMunicipalityCode='1380600000' ORDER BY BarangayCode;",target);
        Lookup lookup;
        using(var r=cmd.ExecuteReader()){Require(r.Read(),"No Manila lookup.");lookup=new(r.GetInt32(0),r.GetString(1),r.GetString(2));}
        using(var types=new SqlCommand("SELECT COUNT(*) FROM dbo.LicenseTypes WHERE LicenseTypeID IN (1,2) AND IsActive=1;",target))Require(Convert.ToInt32(types.ExecuteScalar())==2,"Required active types absent.");
        WriteNew("lookup.json",lookup); WriteNew("baseline.json",baseline);
        Console.WriteLine($"PASS schema, all key collisions and active types. Manila lookup: {lookup.GeographicLocationID}, {lookup.BarangayName} ({lookup.BarangayCode}). No SQL writes.");
    }
    static void Originals(bool noAdditions=false)
    {
        var baseline=Read<Dictionary<string,Dictionary<string,State>>>("baseline.json");
        foreach(string db in Databases) {
            using var c=Open(db);
            foreach(var (table,prior) in baseline[db]) {
                Require(Fingerprint(c,table,db==Target&&!noAdditions?prior.MaxKey:null)==prior,$"Original-row preservation failed: {db}/{table}.");
            }
            Console.WriteLine("PASS original rows: "+db);
        }
    }
    static int Insert(SqlConnection c,SqlTransaction tx,string sql,int geo,string? hash=null)
    {
        using var cmd=new SqlCommand(sql,c,tx);
        cmd.Parameters.Add("@geo",SqlDbType.Int).Value=geo;
        if(hash is not null)cmd.Parameters.Add("@hash",SqlDbType.NVarChar,255).Value=hash;
        return Convert.ToInt32(cmd.ExecuteScalar());
    }
    static void Seed()
    {
        Require(!Console.IsInputRedirected,"Private interactive terminal required; do not pass secrets in arguments/files.");
        Require(!File.Exists(Path.Combine(Evidence,"seed.started")),"Seed already attempted; inspect state; no automatic rerun.");
        Originals(true);
        char[] secret=PasswordHash.ReadConfirmed(Username);
        try {
            Originals(true);
            using var c=Open(Target); Schema(c); var lookup=Read<Lookup>("lookup.json");
            WriteNew("seed.started",new{Target,StartedUtc=DateTimeOffset.UtcNow});
            using var tx=c.BeginTransaction(IsolationLevel.Serializable);
            var ids=new Dictionary<string,int>();
            try {
                NoCollisions(c,tx);
                string hash=PasswordHash.Create(secret);
                ids["owner"]=Insert(c,tx,"INSERT dbo.Drivers(LicenseNumber,LicenseTypeID,FirstName,LastName,HouseNumber,StreetSubdivision,GeographicLocationID,ZipCode,DateOfBirth,Gender,CivilStatus) OUTPUT INSERTED.DriverID VALUES('Z77-70-000001',1,N'Alon',N'Rehearsal',N'1',N'FICTIONAL P7-D Rehearsal Street',@geo,'1000','19900115',N'Male',N'Single');",lookup.GeographicLocationID);
                ids["driver"]=Insert(c,tx,"INSERT dbo.Drivers(LicenseNumber,LicenseTypeID,FirstName,LastName,HouseNumber,StreetSubdivision,GeographicLocationID,ZipCode,DateOfBirth,Gender,CivilStatus) OUTPUT INSERTED.DriverID VALUES('Z77-70-000002',2,N'Bituin',N'Rehearsal',N'2',N'FICTIONAL P7-D Rehearsal Street',@geo,'1000','19950620',N'Female',N'Single');",lookup.GeographicLocationID);
                ids["vehicle"]=Insert(c,tx,"INSERT dbo.Vehicles(PlateNumber,VehicleType,VehicleColor,VehicleMake,OwnerLicenseNumber) OUTPUT INSERTED.VehicleID VALUES('P7D-DEMO-A',N'Sedan',N'Blue',N'Fictional Rehearsal Motors','Z77-70-000001');",lookup.GeographicLocationID);
                ids["enforcer"]=Insert(c,tx,"INSERT dbo.TrafficEnforcers(BadgeNumber,FirstName,LastName) OUTPUT INSERTED.TrafficEnforcerID VALUES('P7D-ENFORCER-A',N'Amihan',N'Rehearsal');",lookup.GeographicLocationID);
                ids["violationA"]=Insert(c,tx,"INSERT dbo.Violations(ViolationCode,ViolationName,ViolationDescription,Category,FineAmount) OUTPUT INSERTED.ViolationID VALUES('P7D-DEMO-A',N'Fictional Rehearsal Alpha',N'FICTIONAL P7-D rehearsal only; not an official penalty.',N'Traffic Signs and Signals',100.00);",lookup.GeographicLocationID);
                ids["violationB"]=Insert(c,tx,"INSERT dbo.Violations(ViolationCode,ViolationName,ViolationDescription,Category,FineAmount) OUTPUT INSERTED.ViolationID VALUES('P7D-DEMO-B',N'Fictional Rehearsal Beta',N'FICTIONAL P7-D rehearsal only; not an official penalty.',N'Parking and Road Use',250.00);",lookup.GeographicLocationID);
                ids["personnel"]=Insert(c,tx,"INSERT dbo.AgencyPersonnel(PersonnelNumber,FirstName,LastName,HouseNumber,StreetSubdivision,GeographicLocationID,ZipCode) OUTPUT INSERTED.PersonnelID VALUES('P7D-PERSON-A',N'Habagat',N'Rehearsal',N'3',N'FICTIONAL P7-D Office Street',@geo,'1000');",lookup.GeographicLocationID);
                ids["account"]=Insert(c,tx,"INSERT dbo.UserAccounts(PersonnelID,Username,PasswordHash) OUTPUT INSERTED.UserAccountID SELECT PersonnelID,N'p7d.rehearsal.a',@hash FROM dbo.AgencyPersonnel WHERE PersonnelNumber='P7D-PERSON-A';",lookup.GeographicLocationID,hash);
                tx.Commit();
            } catch {if(tx.Connection is not null)tx.Rollback();throw;}
            WriteNew("fixture-ids.json",ids);
            var protectedRows=new Dictionary<string,State>();
            foreach(var (label,table) in new[]{("owner","Drivers"),("driver","Drivers"),("vehicle","Vehicles"),("enforcer","TrafficEnforcers"),("violationA","Violations"),("violationB","Violations"),("personnel","AgencyPersonnel"),("account","UserAccounts")})
                protectedRows[label]=Fingerprint(c,table,exact:ids[label],omit:label=="violationA"?["FineAmount","UpdatedAt"]:null);
            WriteNew("fixture-protected.json",protectedRows);
            Originals();
            WriteNew("seed-complete.json",new{Target,Rows=8,CompletedUtc=DateTimeOffset.UtcNow,Ids=ids});
            Console.WriteLine("PASS: exactly eight dependencies committed. No tickets created; no original rows or photos changed.");
        } finally {Array.Clear(secret);}
    }
    static void Inspect()
    {
        Originals(); using var c=Open(Target);
        var baseline=Read<Dictionary<string,Dictionary<string,State>>>("baseline.json")[Target];
        var deltas=Tables.Keys.ToDictionary(t=>t,t=>Fingerprint(c,t).Rows-baseline[t].Rows);
        Console.WriteLine(JsonSerializer.Serialize(deltas,Json));
        using var cmd=new SqlCommand("SELECT TicketID,TicketNumber,IsDeleted,PhotoRelativePath,Remarks,(SELECT COUNT(*) FROM dbo.TicketViolations v WHERE v.TicketID=t.TicketID) Charges,(SELECT SUM(FineAmountAtRecording) FROM dbo.TicketViolations v WHERE v.TicketID=t.TicketID) Total FROM dbo.Tickets t WHERE TicketNumber IN ('P7DEMO-20261209-A-SEARCH','P7DEMO-20261209-A-EDIT','P7DEMO-20261209-A-DELETE') ORDER BY TicketID;",c);
        using var r=cmd.ExecuteReader(); while(r.Read())Console.WriteLine($"{r.GetInt32(0)} {r.GetString(1)} deleted={r.GetBoolean(2)} photoNull={r.IsDBNull(3)} remarks={r.GetValue(4)} charges={r.GetInt32(5)} total={r.GetDecimal(6):F2}");
    }
    static int Main(string[] args)
    {
        try {
            Require(File.Exists(Path.Combine(Root,"AGENTS.md"))&&Directory.Exists(Evidence),"Run from repository root after evidence preparation.");
            if(args.Length==0||args.SequenceEqual(new[]{"--scope"})) {Console.WriteLine("P7-D: fixed isolated target; --preflight and --inspect are SELECT-only; --seed-approved requires private interactive entry and inserts exactly eight new dependencies once. Three tickets and all changes are performed through the real EXE. No reset/cleanup/schema/photo/Git writes.");return 0;}
            Require(args.Length==1,"One exact mode required.");
            switch(args[0]) {case "--preflight":Preflight();break;case "--seed-approved":Seed();break;case "--inspect":Inspect();break;default:throw new InvalidOperationException("Unknown mode; no operation.");}
            return 0;
        } catch(SqlException e){Console.Error.WriteLine($"FAIL SQL {e.Number}. No raw row values or secrets printed; retain evidence and inspect before any retry.");return 1;}
        catch(Exception e){Console.Error.WriteLine("FAIL "+e.Message);return 1;}
    }
}

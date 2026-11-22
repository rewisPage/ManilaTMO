using System.Data;
using System.Security.Cryptography;
using ManilaTMO.WinForms.Data;
using ManilaTMO.WinForms.Infrastructure;
using ManilaTMO.WinForms.Models;
using ManilaTMO.WinForms.Services;
using Microsoft.Data.SqlClient;
using static ManilaTMO.SmokeTests.AuthenticationTests;
using static ManilaTMO.SmokeTests.AuthenticationSqlTests;

namespace ManilaTMO.SmokeTests;

internal static class PersonnelSqlTests
{
    internal static async Task RunAsync(Suite suite, string root)
    {
        await using var application = await OpenAsync("ManilaTMO");
        await using var scratch = await OpenAsync("ManilaTMO_P1A_Verification");
        await VerifySchemaAsync(application, root);
        await VerifySchemaAsync(scratch, root);
        byte[] appBefore = await FingerprintAsync(application), scratchBefore = await FingerprintAsync(scratch);
        try
        {
            await suite.Check("Production directory reads actual seeded personnel and both searches", async () =>
            {
                var repo = new SqlPersonnelRepository(new());
                var all = await repo.SearchAsync(PersonnelSearch.LastName, "", default);
                Require(all.Count == 2 && all.All(p => p.Address.Length > 0));
                foreach (var p in all)
                {
                    Require((await repo.SearchAsync(PersonnelSearch.PersonnelNumber, p.PersonnelNumber, default)).Single() == p);
                    Require((await repo.SearchAsync(PersonnelSearch.LastName, p.LastName, default)).Any(r => r.PersonnelID == p.PersonnelID));
                }
            });
            await AssertDatabaseAsync(scratch, "ManilaTMO_P1A_Verification");
            await using var transaction = (SqlTransaction)await scratch.BeginTransactionAsync();
            try
            {
                string suffix = Guid.NewGuid().ToString("N")[..14];
                var first = await CreateAsync(scratch, transaction, "C1" + suffix, "Literal%_[~Name");
                var second = await CreateAsync(scratch, transaction, "C2" + suffix, "OtherName");
                var repo = new SqlPersonnelRepository(scratch, transaction);
                var firstIdentity = new AuthenticatedSession(first.Account, first.Person, "C1" + suffix, "fixture", "Fixture");
                var secondIdentity = new AuthenticatedSession(second.Account, second.Person, "C2" + suffix, "fixture2", "Fixture Two");
                var otherBefore = await repo.ReadOwnAsync(secondIdentity, default);
                await using var accounts = new SqlCommand("SELECT * FROM dbo.UserAccounts ORDER BY UserAccountID FOR JSON PATH, INCLUDE_NULL_VALUES", scratch, transaction);
                string accountsBefore = (string)(await accounts.ExecuteScalarAsync())!;
                var session = PersonnelTests.Session(first.Person, first.Account);
                using var service = new PersonnelService(repo, repo, session, new FileExceptionLogger(Path.Combine(suite.Directory, "logs")));
                await suite.Check("SQL exact number, partial surname, literal wildcards and injection", async () =>
                {
                    Require((await repo.SearchAsync(PersonnelSearch.PersonnelNumber, "C1" + suffix, default)).Single().PersonnelID == first.Person);
                    Require((await repo.SearchAsync(PersonnelSearch.PersonnelNumber, "C1", default)).Count == 0);
                    foreach (string query in new[] { "%", "_", "[", "~", "literal" })
                        Require((await repo.SearchAsync(PersonnelSearch.LastName, query, default)).Single().PersonnelID == first.Person);
                    Require((await repo.SearchAsync(PersonnelSearch.LastName, "' OR 1=1 --", default)).Count == 0);
                });
                await suite.Check("SQL own profile and nullable fields map correctly", async () =>
                {
                    var result = await service.LoadOwnAsync();
                    Require(result.Success && result.Value!.PersonnelID == first.Person && result.Value.Contact.HouseNumber is null);
                    Require(result.Value!.Contact.Email is null && result.Value.MiddleName is null);
                });
                await suite.Check("Nationwide geography and province-less region load", async () =>
                {
                    var regions = await repo.RegionsAsync(default);
                    Require(regions.Count > 1);
                    var record = (await repo.ReadOwnAsync(firstIdentity, default))!;
                    Require((await repo.CitiesAsync(record.RegionCode, default)).Any(c => c.Code == record.CityCode));
                    Require((await repo.BarangaysAsync(record.RegionCode, record.CityCode, default)).Any(b => b.Code == record.Contact.GeographicLocationID.ToString()));
                    Require((await repo.BarangaysAsync("invalid", record.CityCode, default)).Count == 0);
                });
                await suite.Check("SQL saves all permitted fields and preserves identity and other personnel", async () =>
                {
                    var before = (await service.LoadOwnAsync()).Value!;
                    await using var find = new SqlCommand("SELECT TOP(1) GeographicLocationID FROM dbo.GeographicLocations WHERE CityMunicipalityCode <> '1380600000' AND GeographicLocationID<>@id ORDER BY GeographicLocationID", scratch, transaction);
                    find.Parameters.Add("@id", SqlDbType.Int).Value = before.Contact.GeographicLocationID;
                    int geo = (int)(await find.ExecuteScalarAsync())!;
                    var edit = new ProfileEdit(" 12 ", " New Street ", geo, "0100", "+63 (2) 123-4567", "02-1234567", " test@example.test ");
                    Require((await service.SaveOwnAsync(edit)).Success);
                    var after = (await repo.ReadOwnAsync(firstIdentity, default))!;
                    Require(after.Contact == PersonnelService.Validate(edit).Value);
                    Require(after.PersonnelID == before.PersonnelID && after.PersonnelNumber == before.PersonnelNumber
                        && after.FirstName == before.FirstName && after.LastName == before.LastName && after.IsActive == before.IsActive);
                    Require(await repo.ReadOwnAsync(secondIdentity, default) == otherBefore);
                    await using var timestamp = new SqlCommand("SELECT COUNT(*) FROM dbo.AgencyPersonnel WHERE PersonnelID=@id AND UpdatedAt IS NOT NULL", scratch, transaction);
                    timestamp.Parameters.Add("@id", SqlDbType.Int).Value = first.Person;
                    Require((int)(await timestamp.ExecuteScalarAsync())! == 1);
                });
                await suite.Check("SQL detects case-only concurrent edits without overwriting", async () =>
                {
                    var loaded = (await service.LoadOwnAsync()).Value!;
                    var changed = loaded.Contact with { StreetSubdivision = loaded.Contact.StreetSubdivision.ToUpperInvariant() };
                    Require(await repo.SaveOwnAsync(firstIdentity, loaded.Contact, changed, default));
                    Require(!(await service.SaveOwnAsync(loaded.Contact with { Email = "other@example.test" })).Success);
                    Require((await repo.ReadOwnAsync(firstIdentity, default))!.Contact == changed);
                });
                await suite.Check("SQL rejects missing geography without changing the record", async () =>
                {
                    var loaded = (await service.LoadOwnAsync()).Value!;
                    Require(!(await service.SaveOwnAsync(loaded.Contact with { GeographicLocationID = int.MaxValue })).Success);
                    Require((await repo.ReadOwnAsync(firstIdentity, default))!.Contact == loaded.Contact);
                });
                await suite.Check("SQL restores nullable contact fields", async () =>
                {
                    var loaded = (await service.LoadOwnAsync()).Value!;
                    Require((await service.SaveOwnAsync(loaded.Contact with { HouseNumber = " ", Email = "", MobileNumber = null, LandlineNumber = "" })).Success);
                    var after = (await repo.ReadOwnAsync(firstIdentity, default))!.Contact;
                    Require(after.HouseNumber is null && after.Email is null && after.MobileNumber is null && after.LandlineNumber is null);
                });
                await suite.Check("SQL account/personnel mismatch cannot read or write another person", async () =>
                {
                    var forged = firstIdentity with { PersonnelID = second.Person };
                    Require(await repo.ReadOwnAsync(forged, default) is null);
                    Require(!await repo.SaveOwnAsync(forged, otherBefore!.Contact, otherBefore.Contact with { Email = "x@example.test" }, default));
                    Require(await repo.ReadOwnAsync(secondIdentity, default) == otherBefore);
                });
                await suite.Check("Loaded SQL editor rejects another login and fresh editor uses new identity", async () =>
                {
                    await service.LoadOwnAsync(); session.Clear(); PersonnelTests.Establish(session, second.Person, second.Account);
                    Require(!(await service.SaveOwnAsync(otherBefore!.Contact)).Success);
                    using var fresh = new PersonnelService(repo, repo, session, new FileExceptionLogger(Path.Combine(suite.Directory, "logs")));
                    Require((await fresh.LoadOwnAsync()).Value!.PersonnelID == second.Person);
                    Require(await repo.ReadOwnAsync(secondIdentity, default) == otherBefore);
                });
                await suite.Check("Inactive fixture remains searchable but cannot read or save profile", async () =>
                {
                    await using var inactive = new SqlCommand("UPDATE dbo.AgencyPersonnel SET IsActive=0 WHERE PersonnelID=@id", scratch, transaction);
                    inactive.Parameters.Add("@id", SqlDbType.Int).Value = second.Person;
                    await inactive.ExecuteNonQueryAsync();
                    Require(!(await repo.SearchAsync(PersonnelSearch.PersonnelNumber, secondIdentity.PersonnelNumber, default)).Single().IsActive);
                    Require(await repo.ReadOwnAsync(secondIdentity, default) is null);
                    Require(!await repo.SaveOwnAsync(secondIdentity, otherBefore!.Contact, otherBefore.Contact, default));
                });
                await suite.Check("All account values remain unchanged even before rollback", async () =>
                    Require(accountsBefore == (string)(await accounts.ExecuteScalarAsync())!));
            }
            finally { await transaction.RollbackAsync(); }
        }
        finally
        {
            await suite.Check("Scratch rollback leaves all account/personnel values unchanged", async () =>
                Require(scratchBefore.SequenceEqual(await FingerprintAsync(scratch))));
            await suite.Check("Application account/personnel values remain unchanged", async () =>
                Require(appBefore.SequenceEqual(await FingerprintAsync(application))));
            CryptographicOperations.ZeroMemory(appBefore); CryptographicOperations.ZeroMemory(scratchBefore);
        }
    }

    private static async Task<(int Person, int Account)> CreateAsync(SqlConnection connection, SqlTransaction transaction, string number, string surname)
    {
        await using var command = new SqlCommand("""
            INSERT dbo.AgencyPersonnel(PersonnelNumber,FirstName,LastName,StreetSubdivision,GeographicLocationID,ZipCode)
            SELECT @number,N'P2C Fixture',@surname,N'Rollback only',MIN(GeographicLocationID),'1000' FROM dbo.GeographicLocations
            WHERE ProvinceName IS NULL;
            DECLARE @person int=CONVERT(int,SCOPE_IDENTITY());
            INSERT dbo.UserAccounts(PersonnelID,Username,PasswordHash) VALUES(@person,@number,N'Non-login rollback fixture');
            SELECT @person,CONVERT(int,SCOPE_IDENTITY());
            """, connection, transaction);
        command.Parameters.Add("@number", SqlDbType.VarChar, 20).Value = number;
        command.Parameters.Add("@surname", SqlDbType.NVarChar, 60).Value = surname;
        await using var reader = await command.ExecuteReaderAsync();
        Require(await reader.ReadAsync());
        return (reader.GetInt32(0), reader.GetInt32(1));
    }
}

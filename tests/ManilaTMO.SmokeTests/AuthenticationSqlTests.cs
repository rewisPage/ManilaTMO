using System.Data;
using System.Security.Cryptography;
using System.Text;
using ManilaTMO.DatabaseSetup;
using ManilaTMO.WinForms.Configuration;
using ManilaTMO.WinForms.Data;
using ManilaTMO.WinForms.Infrastructure;
using ManilaTMO.WinForms.Models;
using ManilaTMO.WinForms.Services;
using Microsoft.Data.SqlClient;
using static ManilaTMO.SmokeTests.AuthenticationTests;

namespace ManilaTMO.SmokeTests;

internal static class AuthenticationSqlTests
{
    private const string Scratch = "ManilaTMO_P1A_Verification";

    internal static async Task RunAsync(Suite suite, string root)
    {
        await using var application = await OpenAsync("ManilaTMO");
        await using var scratch = await OpenAsync(Scratch);
        await VerifySchemaAsync(application, root);
        await VerifySchemaAsync(scratch, root);
        byte[] applicationBefore = await FingerprintAsync(application);
        byte[] scratchBefore = await FingerprintAsync(scratch);
        try
        {
            foreach (string scenario in new[] { "valid", "wrong", "unknown", "inactive-account",
                "inactive-personnel", "malformed", "case", "accent", "injection" })
                await suite.Check("SQL fixture: " + scenario, () => FixtureAsync(scratch, suite.Directory, scenario));

            await suite.Check("Production connection path rejects an unknown username", async () =>
            {
                var session = new SessionContext();
                var service = Service(new SqlAuthenticationRepository(new()), session, suite.Directory);
                char[] secret = NewSecret();
                try
                {
                    var result = await service.LoginAsync("p2a.absent." + Guid.NewGuid().ToString("N"), secret);
                    Require(result.Status == AuthenticationStatus.InvalidCredentials && !session.IsAuthenticated);
                }
                finally { Array.Clear(secret); }
            });
            await suite.Check("Unavailable local SQL endpoint is safely logged", async () =>
            {
                string path = Path.Combine(suite.Directory, "unavailable.json");
                WriteSettings(path, "Server=tcp:127.0.0.1,1;Database=ManilaTMO;Integrated Security=True;" +
                    "Encrypt=True;TrustServerCertificate=True;Connect Timeout=1;ConnectRetryCount=0");
                var session = new SessionContext();
                string log = Path.Combine(suite.Directory, "unavailable-logs");
                var service = Service(new SqlAuthenticationRepository(new(path)), session, log);
                char[] secret = NewSecret();
                try
                {
                    var result = await service.LoginAsync("fixture.user", secret);
                    Require(result.Status == AuthenticationStatus.Unavailable && result.LogWritten && !session.IsAuthenticated);
                    Require(System.IO.Directory.GetFiles(log).Any());
                }
                finally { Array.Clear(secret); }
            });
        }
        finally
        {
            await suite.Check("All scratch account/personnel values unchanged after rollback", async () =>
                Require(scratchBefore.SequenceEqual(await FingerprintAsync(scratch))));
            await suite.Check("All application account/personnel values unchanged", async () =>
                Require(applicationBefore.SequenceEqual(await FingerprintAsync(application))));
            CryptographicOperations.ZeroMemory(applicationBefore);
            CryptographicOperations.ZeroMemory(scratchBefore);
        }
    }

    private static async Task FixtureAsync(SqlConnection connection, string directory, string scenario)
    {
        // Revalidate the live target immediately before each transaction, not just configuration.
        await AssertDatabaseAsync(connection, Scratch);
        string suffix = Guid.NewGuid().ToString("N");
        string personnel = "P2A" + suffix[..16];
        string username = "p2a.é." + suffix;
        char[] secret = NewSecret(), wrong = NewSecret();
        await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync();
        try
        {
            await using var createPerson = new SqlCommand("""
                INSERT dbo.AgencyPersonnel(PersonnelNumber,FirstName,MiddleName,LastName,Suffix,
                    StreetSubdivision,GeographicLocationID,ZipCode,IsActive)
                SELECT @number,N'Ana',N'María',N'Cruz',N'Jr.',N'Rollback fixture',
                    MIN(GeographicLocationID),'1000',@active FROM dbo.GeographicLocations;
                SELECT CONVERT(int,SCOPE_IDENTITY());
                """, connection, transaction);
            createPerson.Parameters.Add("@number", SqlDbType.VarChar, 20).Value = personnel;
            createPerson.Parameters.Add("@active", SqlDbType.Bit).Value = scenario != "inactive-personnel";
            int personnelId = (int)(await createPerson.ExecuteScalarAsync())!;
            await using var createAccount = new SqlCommand("""
                INSERT dbo.UserAccounts(PersonnelID,Username,PasswordHash,IsActive)
                VALUES(@personnel,@username,@hash,@active);
                SELECT CONVERT(int,SCOPE_IDENTITY());
                """, connection, transaction);
            createAccount.Parameters.Add("@personnel", SqlDbType.Int).Value = personnelId;
            createAccount.Parameters.Add("@username", SqlDbType.NVarChar, 50).Value = username;
            createAccount.Parameters.Add("@hash", SqlDbType.NVarChar, 255).Value = scenario == "malformed"
                ? "PBKDF2-SHA256$v1$600000$invalid$invalid" : PasswordHash.Create(secret);
            createAccount.Parameters.Add("@active", SqlDbType.Bit).Value = scenario != "inactive-account";
            int accountId = (int)(await createAccount.ExecuteScalarAsync())!;

            var session = new SessionContext();
            var service = Service(new SqlAuthenticationRepository(connection, transaction), session, directory);
            string candidate = scenario switch
            {
                "case" => " " + username.ToUpperInvariant() + " ",
                "accent" => username.Replace('é', 'e'),
                "unknown" => "absent." + suffix,
                "injection" => "' OR 1=1 --",
                _ => username
            };
            var result = await service.LoginAsync(candidate, scenario == "wrong" ? wrong : secret);
            if (scenario is "valid" or "case")
            {
                Require(result.IsAuthenticated && session.Current == new AuthenticatedSession(accountId,
                    personnelId, personnel, username, "Ana María Cruz Jr."));
                service.Logout(); service.Logout(); Require(!session.IsAuthenticated);
                Require((await service.LoginAsync(username, secret)).IsAuthenticated);
                service.Logout();
            }
            else Require(result == AuthenticationResult.Rejected() && !session.IsAuthenticated);
        }
        finally
        {
            Array.Clear(secret); Array.Clear(wrong);
            // No commit path, no existing-row updates/deletes, no identity reseed.
            await transaction.RollbackAsync();
            await using var residue = new SqlCommand("""
                SELECT (SELECT COUNT(*) FROM dbo.AgencyPersonnel WHERE PersonnelNumber=@number)
                     + (SELECT COUNT(*) FROM dbo.UserAccounts WHERE Username=@username);
                """, connection);
            residue.Parameters.Add("@number", SqlDbType.VarChar, 20).Value = personnel;
            residue.Parameters.Add("@username", SqlDbType.NVarChar, 50).Value = username;
            Require((int)(await residue.ExecuteScalarAsync())! == 0);
        }
    }

    internal static async Task<int> PrivateLoginAsync(string directory)
    {
        if (Console.IsInputRedirected || Console.IsOutputRedirected)
        {
            Console.WriteLine("FAIL: private login requires a local interactive terminal with hidden password input.");
            return 1;
        }
        var session = new SessionContext();
        var service = Service(new SqlAuthenticationRepository(new()), session, directory);
        char[] secret = [];
        try
        {
            await using var connection = await OpenAsync("ManilaTMO");
            byte[] before = await FingerprintAsync(connection);
            try
            {
                Console.Write("Predefined username: ");
                string username = Console.ReadLine() ?? "";
                secret = ReadSecret();
                var first = await service.LoginAsync(username, secret);
                if (!first.IsAuthenticated) { Console.WriteLine("FAIL: " + first.Message); return 1; }
                var identity = session.Current;
                Console.WriteLine($"Authenticated personnel: {identity!.PersonnelNumber} ({identity.DisplayName})");
                service.Logout(); Require(!session.IsAuthenticated);
                Require((await service.LoginAsync(username, secret)).IsAuthenticated && session.Current == identity);
                service.Logout(); Require(!session.IsAuthenticated);
            }
            finally
            {
                Require(before.SequenceEqual(await FingerprintAsync(connection)));
                CryptographicOperations.ZeroMemory(before);
            }
            const string success = "PASS: private predefined-account login, identity, logout, relogin and unchanged account/personnel data.";
            Console.WriteLine(success);
            File.WriteAllText(Path.Combine(directory, "private-result.txt"), success + Environment.NewLine);
            Console.WriteLine("Evidence: " + directory);
            return 0;
        }
        catch (Exception exception)
        {
            new FileExceptionLogger(directory).TryLog(exception, "Private authentication verification");
            Console.WriteLine("FAIL: private verification did not complete. No account was reset.");
            return 1;
        }
        finally { Array.Clear(secret); service.Logout(); }
    }

    private static char[] ReadSecret()
    {
        Console.Write("Password (hidden; Esc cancels): ");
        char[] buffer = new char[128];
        int length = 0;
        try
        {
            while (true)
            {
                var key = Console.ReadKey(intercept: true);
                if (key.Key == ConsoleKey.Escape) throw new OperationCanceledException();
                if (key.Key == ConsoleKey.Enter) { Console.WriteLine(); return buffer[..length]; }
                if (key.Key == ConsoleKey.Backspace) { if (length > 0) buffer[--length] = '\0'; continue; }
                if (!char.IsControl(key.KeyChar))
                {
                    if (length == buffer.Length) throw new InvalidOperationException("Input exceeds supported length.");
                    buffer[length++] = key.KeyChar;
                }
            }
        }
        finally { Array.Clear(buffer); }
    }

    private static AuthenticationService Service(IAuthenticationRepository repository, SessionContext session, string log) =>
        new(repository, new Pbkdf2PasswordVerifier(), session, new FileExceptionLogger(log));

    internal static async Task<SqlConnection> OpenAsync(string database)
    {
        if (database is not (Scratch or "ManilaTMO")) throw new InvalidOperationException("Unexpected target.");
        var builder = new SqlConnectionStringBuilder(new ConnectionSettingsProvider().ReadConnectionString());
        Require(builder.InitialCatalog == "ManilaTMO");
        builder.InitialCatalog = database; builder.Pooling = false;
        var connection = new SqlConnection(builder.ConnectionString);
        try
        {
            await connection.OpenAsync();
            await AssertDatabaseAsync(connection, database);
            return connection;
        }
        catch { await connection.DisposeAsync(); throw; }
    }

    internal static async Task AssertDatabaseAsync(SqlConnection connection, string expected)
    {
        await using var command = new SqlCommand("SELECT DB_NAME();", connection);
        Require(Equals(await command.ExecuteScalarAsync(), expected));
    }

    internal static async Task VerifySchemaAsync(SqlConnection connection, string root)
    {
        string sql = string.Join("\n", new[] { "expected_schema.sql", "expected_indexes_and_guards.sql", "assert_schema.sql" }
            .Select(file => File.ReadAllText(Path.Combine(root, "database", "verification", file))));
        await using var command = new SqlCommand(sql.Replace("$(SchemaStage)", "COMPLETE", StringComparison.Ordinal), connection)
            { CommandTimeout = 120 };
        await command.ExecuteNonQueryAsync();
    }

    internal static async Task<byte[]> FingerprintAsync(SqlConnection connection)
    {
        // Every column participates, including hashes/timestamps. Neither JSON nor digest is logged.
        await using var command = new SqlCommand("""
            SELECT (SELECT * FROM dbo.UserAccounts ORDER BY UserAccountID FOR JSON PATH, INCLUDE_NULL_VALUES),
                   (SELECT * FROM dbo.AgencyPersonnel ORDER BY PersonnelID FOR JSON PATH, INCLUDE_NULL_VALUES);
            """, connection);
        await using var reader = await command.ExecuteReaderAsync();
        Require(await reader.ReadAsync());
        byte[] data = Encoding.UTF8.GetBytes(reader.GetString(0) + "\n" + reader.GetString(1));
        try { return SHA256.HashData(data); }
        finally { CryptographicOperations.ZeroMemory(data); }
    }
}

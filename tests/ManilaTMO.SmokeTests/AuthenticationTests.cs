using System.Security.Cryptography;
using System.Text.Json;
using ManilaTMO.DatabaseSetup;
using ManilaTMO.WinForms.Data;
using ManilaTMO.WinForms.Infrastructure;
using ManilaTMO.WinForms.Models;
using ManilaTMO.WinForms.Services;

namespace ManilaTMO.SmokeTests;

internal static class AuthenticationTests
{
    internal static async Task<int> RunAsync(string[] args, string root)
    {
        // No raw arguments or exception messages: either can accidentally contain credentials.
        bool offline = args.SequenceEqual(new[] { "--auth" });
        bool sql = args.SequenceEqual(new[] { "--auth-sql", "--allow-scratch-writes" });
        bool privateLogin = args.SequenceEqual(new[] { "--auth-private" });
        if (!offline && !sql && !privateLogin)
        {
            Console.WriteLine("FAIL: use --auth, --auth-sql --allow-scratch-writes, or --auth-private only.");
            return 1;
        }
        string directory = Path.Combine(root, "tmp", "authentication-tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        if (privateLogin) return await AuthenticationSqlTests.PrivateLoginAsync(directory);
        var suite = new Suite(directory);
        try
        {
            if (sql) await AuthenticationSqlTests.RunAsync(suite, root);
            else await OfflineAsync(suite);
        }
        catch (Exception exception)
        {
            suite.Fail("Test setup or cleanup", exception);
        }
        return suite.Finish();
    }

    private static async Task OfflineAsync(Suite suite)
    {
        await suite.Check("Ticket commit admission respects cancellation, logout and same-account relogin", () =>
        {
            var session = PersonnelTests.Session(); var identity = session.Current!;
            Require(session.TryAuthorizeTicketCommit(identity, default));
            using var cancel = new CancellationTokenSource(); cancel.Cancel();
            Require(!session.TryAuthorizeTicketCommit(identity, cancel.Token));
            session.Clear(); Require(!session.TryAuthorizeTicketCommit(identity, default));
            PersonnelTests.Establish(session, identity.PersonnelID, identity.UserAccountID);
            Require(!session.TryAuthorizeTicketCommit(identity, default) && session.TryAuthorizeTicketCommit(session.Current!, default));
        });
        char[] secret = NewSecret();
        char[] wrong = NewSecret();
        var verifier = new Pbkdf2PasswordVerifier();
        try
        {
            string hash = PasswordHash.Create(secret);
            string second = PasswordHash.Create(secret);
            await suite.Check("Actual P1-B hashes verify with independent salts", () =>
                Require(hash != second && verifier.Verify(secret, hash) && verifier.Verify(secret, second)));
            await suite.Check("Wrong password and well-formed incorrect derived key rejected", () =>
            {
                Require(!verifier.Verify(wrong, hash));
                string[] parts = hash.Split('$');
                parts[4] = Convert.ToBase64String(new byte[32]);
                Require(!verifier.Verify(secret, string.Join('$', parts)));
            });
            await suite.Check("P1-B Unicode, spaces and 15/128-character boundaries", () =>
            {
                foreach (var candidate in new[] { new string('x', 15), new string('y', 128), "  Ññ秘密 passphrase  " })
                {
                    string encoded = PasswordHash.Create(candidate);
                    Require(verifier.Verify(candidate, encoded));
                    Require(!verifier.Verify(candidate.ToUpperInvariant(), encoded));
                }
            });
            await suite.Check("Malformed and unsupported hashes fail closed", () =>
            {
                string[] parts = hash.Split('$');
                string[] malformed = ["", "plaintext", hash + "$extra", hash.Replace("v1", "v2"),
                    hash.Replace("SHA256", "SHA512"), hash.Replace("600000", "1"),
                    hash.Replace("600000", "0600000"), hash.Replace("600000", "2147483647"),
                    "PBKDF2-SHA256$v1$600000$!$!", string.Join('$', parts[..4]),
                    "PBKDF2-SHA256$v1$600000$" + Convert.ToBase64String(new byte[15]) + "$" + parts[4],
                    "PBKDF2-SHA256$v1$600000$" + parts[3] + "$" + Convert.ToBase64String(new byte[31]),
                    hash.Replace(parts[3], " " + parts[3]), new string('x', 256)];
                Require(!verifier.Verify(secret, null));
                foreach (string value in malformed) Require(!verifier.Verify(secret, value));
                Require(!verifier.Verify(new string('x', 129), hash));
            });

            var repository = new FakeRepository { Account = Account(hash) };
            var session = new SessionContext();
            var logger = new TestLogger();
            var service = new AuthenticationService(repository, verifier, session, logger);
            await suite.Check("Valid login establishes exact personnel identity", async () =>
            {
                Require(!session.IsAuthenticated);
                var result = await service.LoginAsync("  fixture.user  ", secret);
                Require(result.IsAuthenticated && repository.LastUsername == "fixture.user");
                Require(session.Current == new AuthenticatedSession(21, 31, "TEST-P001", "fixture.user", "Ana Cruz"));
                Require(logger.Calls == 0);
            });
            await suite.Check("Wrong password clears previous identity", async () =>
            {
                Require((await service.LoginAsync("fixture.user", wrong)).Status == AuthenticationStatus.InvalidCredentials);
                Require(!session.IsAuthenticated && logger.Calls == 0);
            });
            foreach (var scenario in new (string Name, AuthenticationAccount? Value)[]
            {
                ("Unknown username or missing personnel association", null),
                ("Inactive account", Account(hash, accountActive: false)),
                ("Inactive personnel", Account(hash, personnelActive: false)),
                ("Malformed stored hash", Account("invalid"))
            })
                await suite.Check(scenario.Name, async () =>
                {
                    repository.Account = scenario.Value;
                    var result = await service.LoginAsync("fixture.user", secret);
                    Require(result == AuthenticationResult.Rejected() && !session.IsAuthenticated);
                });
            repository.Account = Account(hash);
            await suite.Check("Empty and oversized input never reaches SQL", async () =>
            {
                int calls = repository.Calls;
                foreach (string name in new[] { "", "   ", new string('x', 51) })
                    Require((await service.LoginAsync(name, secret)).Status == AuthenticationStatus.InvalidInput);
                Require((await service.LoginAsync("fixture.user", ReadOnlyMemory<char>.Empty)).Status == AuthenticationStatus.InvalidInput);
                Require((await service.LoginAsync("fixture.user", new char[129])).Status == AuthenticationStatus.InvalidInput);
                Require(repository.Calls == calls && !session.IsAuthenticated);
            });
            await suite.Check("Password whitespace preserved and caller buffer unchanged", async () =>
            {
                char[] spaced = "  a different passphrase  ".ToCharArray();
                char[] before = spaced.ToArray();
                try
                {
                    repository.Account = Account(PasswordHash.Create(spaced));
                    Require((await service.LoginAsync("fixture.user", spaced)).IsAuthenticated);
                    Require(spaced.SequenceEqual(before));
                    Require(!(await service.LoginAsync("fixture.user", "a different passphrase".AsMemory())).IsAuthenticated);
                }
                finally { Array.Clear(spaced); Array.Clear(before); }
            });
            repository.Account = Account(hash);
            await suite.Check("Logout is idempotent and another personnel can log in", async () =>
            {
                Require((await service.LoginAsync("fixture.user", secret)).IsAuthenticated);
                service.Logout(); service.Logout();
                Require(session.Current is null);
                repository.Account = Account(hash, id: 22);
                Require((await service.LoginAsync("fixture.user", secret)).IsAuthenticated);
                Require(session.Current?.UserAccountID == 22 && session.Current.PersonnelID == 32);
            });
            await suite.Check("Pre-cancelled login clears identity without logging", async () =>
            {
                using var cancellation = new CancellationTokenSource(); cancellation.Cancel();
                await RequireCancelled(() => service.LoginAsync("fixture.user", secret, cancellation.Token));
                Require(session.Current is null && logger.Calls == 0);
            });
            await suite.Check("Logout during pending login prevents late session restoration", async () =>
            {
                var pending = new TaskCompletionSource<AuthenticationAccount?>(TaskCreationOptions.RunContinuationsAsynchronously);
                repository.Pending = pending.Task;
                var attempt = service.LoginAsync("fixture.user", secret);
                service.Logout();
                pending.SetResult(Account(hash));
                Require(!(await attempt).IsAuthenticated && !session.IsAuthenticated);
                repository.Pending = null;
                Require((await service.LoginAsync("fixture.user", secret)).IsAuthenticated);
            });
            await suite.Check("Overlapping login rejected while original attempt completes", async () =>
            {
                var pending = new TaskCompletionSource<AuthenticationAccount?>(TaskCreationOptions.RunContinuationsAsynchronously);
                repository.Pending = pending.Task;
                int before = repository.Calls;
                var first = service.LoginAsync("fixture.user", secret);
                Require((await service.LoginAsync("other", wrong)).Status == AuthenticationStatus.Unavailable);
                Require(repository.Calls == before + 1 && !session.IsAuthenticated);
                pending.SetResult(Account(hash));
                Require((await first).IsAuthenticated);
                repository.Pending = null;
            });
            await suite.Check("Cancellation after SQL completion cannot establish a session", async () =>
            {
                var pending = new TaskCompletionSource<AuthenticationAccount?>(TaskCreationOptions.RunContinuationsAsynchronously);
                repository.Pending = pending.Task;
                using var cancellation = new CancellationTokenSource();
                var attempt = service.LoginAsync("fixture.user", secret, cancellation.Token);
                cancellation.Cancel(); pending.SetResult(Account(hash));
                await RequireCancelled(() => attempt);
                Require(!session.IsAuthenticated && logger.Calls == 0);
                repository.Pending = null;
            });
            await suite.Check("Repository failures and logger failures remain safe", async () =>
            {
                repository.Failure = new IOException("Synthetic private data");
                logger.CanWrite = false;
                var result = await service.LoginAsync("fixture.user", secret);
                Require(result.Status == AuthenticationStatus.Unavailable && !result.LogWritten && !session.IsAuthenticated);
                logger.Throws = true;
                Require(!(await service.LoginAsync("fixture.user", secret)).LogWritten);
                repository.Failure = null;
            });
            await suite.Check("Results and real logs omit password and hash sentinels", async () =>
            {
                string sentinel = "PRIVATE-SYNTHETIC-PASSWORD";
                var privacyRepo = new FakeRepository { Failure = new InvalidOperationException(sentinel + hash) };
                var safeLogger = new FileExceptionLogger(Path.Combine(suite.Directory, "privacy"));
                var privacyService = new AuthenticationService(privacyRepo, verifier, new(), safeLogger);
                var result = await privacyService.LoginAsync("fixture.user", sentinel.AsMemory());
                string output = result.ToString() + string.Join("", System.IO.Directory.GetFiles(safeLogger.LogDirectory).Select(File.ReadAllText));
                Require(result.Status == AuthenticationStatus.Unavailable && result.LogWritten);
                Require(!output.Contains(sentinel) && !output.Contains(hash));
                Require(!Account(hash).ToString()!.Contains(hash));
            });
            foreach (string mode in new[] { "missing", "malformed", "remote", "sql-password", "blocked-log" })
                await suite.Check("Configuration or log failure: " + mode, async () =>
                {
                    string path = Path.Combine(suite.Directory, mode + ".json");
                    string connection = mode == "remote" ? "Server=example.invalid;Integrated Security=True;Connect Timeout=1"
                        : "Server=.\\SQLEXPRESS;User ID=synthetic;Password=synthetic;Connect Timeout=1";
                    if (mode == "malformed") File.WriteAllText(path, "{");
                    else if (mode is "remote" or "sql-password") WriteSettings(path, connection);
                    string log = Path.Combine(suite.Directory, mode + "-logs");
                    if (mode == "blocked-log") File.WriteAllText(log, "blocked");
                    var configSession = new SessionContext();
                    var configService = new AuthenticationService(new SqlAuthenticationRepository(new(path)), verifier,
                        configSession, new FileExceptionLogger(log));
                    var result = await configService.LoginAsync("fixture.user", secret);
                    Require(result.Status == AuthenticationStatus.Unavailable && !configSession.IsAuthenticated);
                    Require(result.LogWritten == (mode != "blocked-log"));
                });
        }
        finally { Array.Clear(secret); Array.Clear(wrong); }
    }

    internal static char[] NewSecret() => Convert.ToBase64String(RandomNumberGenerator.GetBytes(32)).ToCharArray();
    internal static void Require(bool condition) { if (!condition) throw new InvalidOperationException("Authentication assertion failed."); }
    internal static async Task RequireCancelled(Func<Task<AuthenticationResult>> action)
    {
        try { await action(); }
        catch (OperationCanceledException) { return; }
        throw new InvalidOperationException("Expected cancellation.");
    }
    internal static void WriteSettings(string path, string connection) => File.WriteAllText(path,
        JsonSerializer.Serialize(new { ConnectionStrings = new { LocalSqlServer = connection } }));

    private static AuthenticationAccount Account(string hash, bool accountActive = true, bool personnelActive = true, int id = 21) => new()
    {
        UserAccountID = id, PersonnelID = id + 10, Username = "fixture.user", PasswordHash = hash,
        AccountIsActive = accountActive, PersonnelIsActive = personnelActive,
        PersonnelNumber = "TEST-P001", FirstName = "Ana", LastName = "Cruz"
    };

    private sealed class FakeRepository : IAuthenticationRepository
    {
        internal AuthenticationAccount? Account;
        internal Task<AuthenticationAccount?>? Pending;
        internal Exception? Failure;
        internal int Calls;
        internal string? LastUsername;
        public Task<AuthenticationAccount?> FindByUsernameAsync(string username, CancellationToken cancellationToken)
        {
            Calls++; LastUsername = username;
            if (Failure is not null) throw Failure;
            return Pending ?? Task.FromResult(Account);
        }
    }
    private sealed class TestLogger : IExceptionLogger
    {
        public string LogDirectory => "Unused";
        internal int Calls;
        internal bool CanWrite = true, Throws;
        public bool TryLog(Exception exception, string context)
        {
            Calls++;
            if (Throws) throw new IOException("Synthetic logger failure");
            return CanWrite;
        }
    }

    internal sealed class Suite(string directory, string label = "authentication")
    {
        internal string Directory { get; } = directory;
        private int _passed, _failed;
        internal Task Check(string name, Action action) => Check(name, () => { action(); return Task.CompletedTask; });
        internal async Task Check(string name, Func<Task> action)
        {
            try { await action(); _passed++; Record("PASS " + name); }
            catch (Exception exception) { Fail(name, exception); }
        }
        internal void Fail(string name, Exception exception)
        {
            _failed++;
            Record("FAIL " + name + " (" + exception.GetType().Name + ")");
            new FileExceptionLogger(Path.Combine(Directory, "diagnostics")).TryLog(exception, "Authentication test failure");
        }
        private void Record(string message)
        {
            Console.WriteLine(message);
            File.AppendAllText(Path.Combine(Directory, "results.txt"), message + Environment.NewLine);
        }
        internal int Finish()
        {
            Record($"{_passed}/{_passed + _failed} {label} checks passed.");
            Console.WriteLine("Test artifacts: " + Directory);
            return _failed == 0 ? 0 : 1;
        }
    }
}

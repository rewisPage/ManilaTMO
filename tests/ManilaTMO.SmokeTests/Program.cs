using System.Text.Json;
using ManilaTMO.WinForms.Configuration;
using ManilaTMO.WinForms.Data;
using ManilaTMO.WinForms.Forms;
using ManilaTMO.WinForms.Infrastructure;
using ManilaTMO.WinForms.Services;

namespace ManilaTMO.SmokeTests;

// Console smoke-test runner, with PdfPig for independent PDF inspection; no xUnit runner.
internal static class Program
{
    private const string ValidConnection =
        "Server=.\\SQLEXPRESS;Database=master;Integrated Security=True;Encrypt=True;" +
        "TrustServerCertificate=True;Connect Timeout=1;ConnectRetryCount=0";

    private static async Task<int> Main(string[] args)
    {
        string repository = FindRepository();
        if (args.Length > 0 && args[0] == "--published")
            return await PublishedDeploymentTests.RunAsync(args.Skip(1).ToArray(), repository);
        if (args.Any(a => a.StartsWith("--hardening", StringComparison.Ordinal)))
            return await HardeningTests.RunAsync(args, repository);
        if (args.Any(a => a.StartsWith("--reports-integration", StringComparison.Ordinal)))
            return await ReportIntegrationTests.RunAsync(args, repository);
        if (args.Any(a => a.StartsWith("--reports-pdf", StringComparison.Ordinal)))
            return await ReportPdfTests.RunAsync(args, repository);
        if (args.Any(a => a.StartsWith("--reports", StringComparison.Ordinal)))
            return await ReportTests.RunAsync(args, repository);
        if (args.Any(a => a.StartsWith("--ticket-delete", StringComparison.Ordinal)))
            return await TicketDeleteTests.RunAsync(args, repository);
        if (args.Any(a => a.StartsWith("--ticket-update", StringComparison.Ordinal)))
            return await TicketUpdateTests.RunAsync(args, repository);
        if (args.Any(a => a.StartsWith("--ticket-read", StringComparison.Ordinal)))
            return await TicketReadTests.RunAsync(args, repository);
        if (args.Any(a => a.StartsWith("--photos", StringComparison.Ordinal)))
            return await PhotoTests.RunAsync(args, repository);
        if (args.Any(a => a.StartsWith("--tickets-ui", StringComparison.Ordinal)))
            return await TicketUiTests.RunAsync(args, repository);
        if (args.Any(a => a.StartsWith("--tickets", StringComparison.Ordinal)))
            return await TicketTests.RunAsync(args, repository);
        if (args.Any(a => a.StartsWith("--catalog-expansion", StringComparison.Ordinal)))
            return await CatalogExpansionTests.RunAsync(args, repository);
        if (args.Any(a => a.StartsWith("--catalog", StringComparison.Ordinal)))
            return await CatalogImportTests.RunAsync(args, repository);
        if (args.Any(a => a.StartsWith("--enforcers", StringComparison.Ordinal)))
            return await TrafficEnforcerTests.RunAsync(args, repository);
        if (args.Any(a => a.StartsWith("--violations", StringComparison.Ordinal)))
            return await ViolationTests.RunAsync(args, repository);
        if (args.Any(a => a.StartsWith("--vehicles", StringComparison.Ordinal)))
            return await VehicleTests.RunAsync(args, repository);
        if (args.Any(a => a.StartsWith("--drivers", StringComparison.Ordinal)))
            return await DriverTests.RunAsync(args, repository);
        if (args.Any(a => a.StartsWith("--personnel", StringComparison.Ordinal)))
            return await PersonnelTests.RunAsync(args, repository);
        if (args.SequenceEqual(new[] { "--ui" })) return await P2BUiTests.RunAsync(repository);
        if (args.Length == 2 && args[0] == "--ui-exit-probe") return P2BUiTests.RunExitProbe(args[1]);
        if (args.Any(argument => argument.StartsWith("--auth", StringComparison.Ordinal)
            || argument == "--allow-scratch-writes"))
            return await AuthenticationTests.RunAsync(args, repository);
        string runDirectory = Path.Combine(repository, "tmp", "smoke-tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(runDirectory);
        var checks = new List<(string Name, Func<Task> Run)>();

        checks.Add(("Successful probe reports connected", async () =>
        {
            string path = WriteSettings(runDirectory, "success", ValidConnection);
            var probe = new FakeProbe();
            var logger = new RecordingLogger();
            var result = await new ConnectionCheckService(new(path), probe, logger).CheckAsync(default);
            Require(result.IsConnected && probe.CallCount == 1, "Success was not reported.");
            Require(logger.Exceptions.Count == 0, "Success unexpectedly logged an exception.");
        }));

        checks.Add(("Probe failure returns safe text and logs original exception", async () =>
        {
            string path = WriteSettings(runDirectory, "failure", ValidConnection);
            var exception = new InvalidOperationException("Synthetic secret password=DO-NOT-LOG");
            var probe = new FakeProbe { Failure = exception };
            var logger = new RecordingLogger();
            var result = await new ConnectionCheckService(new(path), probe, logger).CheckAsync(default);
            Require(!result.IsConnected && !string.IsNullOrWhiteSpace(result.Message), "Failure was not explained.");
            Require(!result.Message.Contains("DO-NOT-LOG", StringComparison.Ordinal), "Raw exception leaked to UI.");
            Require(logger.Exceptions.Count == 1 && ReferenceEquals(logger.Exceptions[0], exception),
                "Original exception did not reach the logger.");
        }));

        checks.Add(("Retry reads corrected configuration and makes a fresh probe", async () =>
        {
            string path = WriteSettings(runDirectory, "retry", ValidConnection);
            var probe = new FakeProbe { Failure = new InvalidOperationException("Simulated unavailable server") };
            var service = new ConnectionCheckService(new(path), probe, new RecordingLogger());
            Require(!(await service.CheckAsync(default)).IsConnected, "First attempt should fail.");
            WriteSettings(runDirectory, "retry", ValidConnection.Replace(".\\SQLEXPRESS", "localhost"));
            probe.Failure = null;
            Require((await service.CheckAsync(default)).IsConnected, "Retry did not recover.");
            Require(probe.CallCount == 2 && probe.ConnectionStrings[0] != probe.ConnectionStrings[1],
                "Retry reused stale configuration.");
        }));

        checks.Add(("Missing settings are recoverable before touching SQL", async () =>
        {
            await AssertSettingsFailure(Path.Combine(runDirectory, "missing.json"));
        }));

        checks.Add(("Malformed settings are recoverable before touching SQL", async () =>
        {
            string path = Path.Combine(runDirectory, "malformed.json");
            File.WriteAllText(path, "{ this is not JSON");
            await AssertSettingsFailure(path);
        }));

        checks.Add(("Remote server is rejected before touching SQL", async () =>
        {
            string path = WriteSettings(runDirectory, "remote", ValidConnection.Replace(".\\SQLEXPRESS", "example.invalid"));
            await AssertSettingsFailure(path);
        }));

        checks.Add(("SQL password authentication is rejected before touching SQL", async () =>
        {
            string path = WriteSettings(runDirectory, "password", ValidConnection.Replace("Integrated Security=True",
                "Integrated Security=False;User ID=synthetic;Password=DO-NOT-LOG"));
            await AssertSettingsFailure(path);
        }));

        checks.Add(("Unbounded connection timeout is rejected", async () =>
        {
            string path = WriteSettings(runDirectory, "timeout", ValidConnection.Replace("Connect Timeout=1", "Connect Timeout=0"));
            await AssertSettingsFailure(path);
        }));

        checks.Add(("Intentional cancellation propagates without error logging", async () =>
        {
            string path = WriteSettings(runDirectory, "cancel", ValidConnection);
            using var cancellation = new CancellationTokenSource();
            var logger = new RecordingLogger();
            var probe = new FakeProbe
            {
                OnCheck = token =>
                {
                    cancellation.Cancel();
                    token.ThrowIfCancellationRequested();
                    return Task.CompletedTask;
                }
            };
            bool cancelled = false;
            try
            {
                await new ConnectionCheckService(new(path), probe, logger).CheckAsync(cancellation.Token);
            }
            catch (OperationCanceledException)
            {
                cancelled = true;
            }

            Require(cancelled && logger.Exceptions.Count == 0, "Closing/cancellation was treated as an error.");
        }));

        checks.Add(("File logger keeps technical details and omits secret messages", () =>
        {
            string directory = Path.Combine(runDirectory, "logs");
            var logger = new FileExceptionLogger(directory);
            Exception exception = CapturedException();
            Require(logger.TryLog(exception, "Smoke test exception"), "Logger could not write.");
            string[] files = Directory.GetFiles(directory, "*", SearchOption.AllDirectories);
            string text = string.Join(Environment.NewLine, files.Select(File.ReadAllText));
            Require(files.Length > 0 && text.Contains(nameof(InvalidOperationException), StringComparison.Ordinal),
                "Exception type was missing from diagnostics.");
            Require(text.Contains(nameof(CapturedException), StringComparison.Ordinal), "Stack trace was missing.");
            Require(!text.Contains("DO-NOT-LOG", StringComparison.Ordinal), "Exception message leaked into diagnostics.");
            return Task.CompletedTask;
        }));

        checks.Add(("Blocked log folder does not throw", () =>
        {
            string blockedPath = Path.Combine(runDirectory, "existing-file");
            File.WriteAllText(blockedPath, "This file cannot be a log directory.");
            var logger = new FileExceptionLogger(blockedPath);
            Require(!logger.TryLog(CapturedException(), "Blocked log folder smoke test"),
                "Logger claimed success for a blocked folder.");
            return Task.CompletedTask;
        }));

        checks.Add(("Service exposes logger failure without replacing SQL failure", async () =>
        {
            string path = WriteSettings(runDirectory, "log-failure", ValidConnection);
            var probe = new FakeProbe { Failure = new InvalidOperationException("Synthetic SQL failure") };
            var logger = new RecordingLogger { CanWrite = false };
            var result = await new ConnectionCheckService(new(path), probe, logger).CheckAsync(default);
            Require(!result.IsConnected && !result.LogWritten, "Log write failure was concealed.");
        }));

        checks.Add(("Designer constructor and repeated form disposal are safe", () => RunOnSta(() =>
        {
            var form = new ConnectionCheckForm();
            form.Dispose();
            form.Dispose();
            Require(form.IsDisposed, "The connection form was not disposed.");
        })));

        if (args.Contains("--sql", StringComparer.OrdinalIgnoreCase))
        {
            checks.Add(("Real local SQL Server connection and SELECT 1", async () =>
            {
                var provider = new ConnectionSettingsProvider();
                await using var connection = new Microsoft.Data.SqlClient.SqlConnection(provider.ReadConnectionString());
                await connection.OpenAsync();
                await using var target = connection.CreateCommand();
                target.CommandText = "SELECT DB_NAME();";
                Require(Equals(await target.ExecuteScalarAsync(), "ManilaTMO"), "Startup configuration connected to the wrong database.");
                var logger = new FileExceptionLogger(Path.Combine(runDirectory, "real-sql-logs"));
                var result = await new ConnectionCheckService(provider, new SqlServerConnectionProbe(), logger).CheckAsync(default);
                Require(result.IsConnected, result.Message + " Diagnostics: " + logger.LogDirectory);
            }));
        }

        if (args.Contains("--sql-failure", StringComparer.OrdinalIgnoreCase))
        {
            checks.Add(("Unavailable local SQL endpoint returns safe failure and writes log", async () =>
            {
                string path = WriteSettings(runDirectory, "unavailable-sql", ValidConnection.Replace(".\\SQLEXPRESS", "tcp:127.0.0.1,1"));
                var directory = Path.Combine(runDirectory, "unavailable-sql-logs");
                var result = await new ConnectionCheckService(new(path), new SqlServerConnectionProbe(),
                    new FileExceptionLogger(directory)).CheckAsync(default);
                Require(!result.IsConnected && result.LogWritten, "Expected connection failure was not safely logged.");
                string text = string.Join(Environment.NewLine, Directory.GetFiles(directory, "*", SearchOption.AllDirectories).Select(File.ReadAllText));
                Require(text.Contains("SqlException", StringComparison.Ordinal), "The real SQL exception was not logged.");
            }));
        }

        int failures = 0;
        foreach (var check in checks)
        {
            try
            {
                await check.Run();
                Console.WriteLine($"PASS {check.Name}");
            }
            catch (Exception exception)
            {
                failures++;
                Console.WriteLine($"FAIL {check.Name}: {exception.GetType().Name}: {exception.Message}");
            }
        }

        Console.WriteLine($"{checks.Count - failures}/{checks.Count} checks passed.");
        Console.WriteLine($"Test artifacts: {runDirectory}");
        return failures == 0 ? 0 : 1;
    }

    private static async Task AssertSettingsFailure(string path)
    {
        var probe = new FakeProbe();
        var logger = new RecordingLogger();
        var result = await new ConnectionCheckService(new(path), probe, logger).CheckAsync(default);
        Require(!result.IsConnected && probe.CallCount == 0 && logger.Exceptions.Count == 1,
            "Invalid settings should fail safely before calling the database probe.");
        Require(!result.Message.Contains("DO-NOT-LOG", StringComparison.Ordinal), "Invalid settings leaked secrets.");
    }

    private static string WriteSettings(string directory, string name, string connectionString)
    {
        string path = Path.Combine(directory, name + ".json");
        File.WriteAllText(path, JsonSerializer.Serialize(new
        {
            ConnectionStrings = new { LocalSqlServer = connectionString }
        }));
        return path;
    }

    private static Exception CapturedException()
    {
        try
        {
            throw new InvalidOperationException("DO-NOT-LOG password=synthetic; driver=synthetic");
        }
        catch (Exception exception)
        {
            return exception;
        }
    }

    private static string FindRepository()
    {
        for (var directory = new DirectoryInfo(AppContext.BaseDirectory); directory is not null; directory = directory.Parent)
        {
            if (File.Exists(Path.Combine(directory.FullName, "src", "ManilaTMO.WinForms", "ManilaTMO.WinForms.csproj")))
            {
                return directory.FullName;
            }
        }

        throw new DirectoryNotFoundException("Run this smoke-check executable from its built location in the repository.");
    }

    private static void Require(bool condition, string message)
    {
        if (!condition)
        {
            throw new InvalidOperationException(message);
        }
    }

    private static Task RunOnSta(Action check)
    {
        var completion = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var thread = new Thread(() =>
        {
            try
            {
                check();
                completion.SetResult();
            }
            catch (Exception exception)
            {
                completion.SetException(exception);
            }
        })
        {
            IsBackground = true,
            Name = "P0 form lifecycle smoke check"
        };
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        return completion.Task;
    }

    private sealed class FakeProbe : IDatabaseConnectionProbe
    {
        public Exception? Failure { get; set; }
        public Func<CancellationToken, Task>? OnCheck { get; set; }
        public int CallCount => ConnectionStrings.Count;
        public List<string> ConnectionStrings { get; } = [];

        public Task CheckAsync(string connectionString, CancellationToken cancellationToken)
        {
            ConnectionStrings.Add(connectionString);
            if (Failure is not null)
            {
                return Task.FromException(Failure);
            }

            return OnCheck?.Invoke(cancellationToken) ?? Task.CompletedTask;
        }
    }

    private sealed class RecordingLogger : IExceptionLogger
    {
        public string LogDirectory => "Unused by fake logger";
        public bool CanWrite { get; set; } = true;
        public List<Exception> Exceptions { get; } = [];

        public bool TryLog(Exception exception, string context)
        {
            Exceptions.Add(exception);
            return CanWrite;
        }
    }
}

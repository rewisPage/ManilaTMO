using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using ManilaTMO.WinForms.Configuration;
using ManilaTMO.WinForms.Forms;
using ManilaTMO.WinForms.Services;
using static ManilaTMO.SmokeTests.AuthenticationTests;

namespace ManilaTMO.SmokeTests;

// Only a copied self-contained package may run these modes. No fixture SQL writes.
internal static class PublishedDeploymentTests
{
    private static void Require(bool value, string reason)
    { if (!value) throw new InvalidOperationException(reason); }

    internal static async Task<int> RunAsync(string[] args, string repository)
    {
        string directory = Path.Combine(repository, "tmp", "p7-c", "checks-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        var suite = new Suite(directory, "published deployment");
        try
        {
            // Fail closed before invoking a mode. The test host must load the deployed
            // production assembly and CLR, not a development or shared-runtime copy.
            AuditPackage();
            File.WriteAllText(Path.Combine(directory, "loaded-runtime.json"), JsonSerializer.Serialize(new
            {
                Runtime = RuntimeInformation.FrameworkDescription,
                Application = typeof(MainForm).Assembly.Location,
                CoreLibrary = typeof(object).Assembly.Location,
                DesktopLibrary = typeof(Form).Assembly.Location,
                PdfLibrary = typeof(QuestPDF.Settings).Assembly.Location,
                SqlLibrary = typeof(Microsoft.Data.SqlClient.SqlConnection).Assembly.Location
            }, new JsonSerializerOptions { WriteIndented = true }));
            if (args.SequenceEqual(new[] { "--deployment" }))
            {
                await suite.Check("Published assembly, managed dependencies and bundled CLR hashes/locations", AuditPackage);
                await suite.Check("Default configuration is adjacent to the deployed EXE, independent of CWD", () =>
                {
                    string original = Environment.CurrentDirectory;
                    try
                    {
                        Environment.CurrentDirectory = directory;
                        var settings = new ConnectionSettingsProvider().ReadConnectionString();
                        Require(settings == new ConnectionSettingsProvider(Path.Combine(AppContext.BaseDirectory, "appsettings.json")).ReadConnectionString(), "Adjacent configuration differs");
                        Require(new TicketPhotoOptions().Root == Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ManilaTMO", "TicketPhotos"), "Photo root changed");
                    }
                    finally { Environment.CurrentDirectory = original; }
                });
                await suite.Check("All ten published reports render/preview with bundled native libraries, fonts and embedded logo", () =>
                {
                    foreach (var id in Enum.GetValues<ManilaTMO.WinForms.Models.ReportId>())
                    {
                        var snapshot = ReportPdfTests.Snapshot(id);
                        string path = ReportPdfTests.Write(suite, snapshot);
                        ReportPdfTests.Inspect(path, snapshot);
                        var pages = ReportPdfDocument.PreviewPages(snapshot, ReportPdfTests.Time, default);
                        Require(pages.Length > 0 && pages.All(p => p.Length > 0), "Preview missing");
                    }
                    AuditLoadedNativeLibraries();
                });
                await suite.Check("Actual EXE: missing/malformed/unavailable SQL settings fail safely; Retry rereads adjacent settings", () => ExerciseExecutable(directory, sqlSuccess: false));
            }
            else if (args.SequenceEqual(new[] { "--deployment-readonly-sql" }))
                await suite.Check("Actual EXE reaches Login after successful SQL Retry using the bundled CLR", () => ExerciseExecutable(directory, sqlSuccess: true));
            else if (args.SequenceEqual(new[] { "--drivers-ui-sql" })) return await DriverTests.RunAsync(args, repository);
            else if (args.SequenceEqual(new[] { "--vehicles-ui-sql" })) return await VehicleTests.RunAsync(args, repository);
            else if (args.SequenceEqual(new[] { "--ticket-read-readonly-sql" })) return await TicketReadTests.RunAsync(args, repository);
            else if (args.SequenceEqual(new[] { "--reports-integration-readonly-sql" })) return await ReportIntegrationTests.RunAsync(args, repository);
            else if (args.SequenceEqual(new[] { "--ui" })) return await P2BUiTests.RunAsync(repository);
            else throw new ArgumentException("Unsupported published verification mode");
        }
        catch (Exception error) { suite.Fail("Published verification infrastructure", error); }
        return suite.Finish();
    }

    private static void AuditPackage()
    {
        string root = Path.GetFullPath(AppContext.BaseDirectory);
        string expected = Environment.GetEnvironmentVariable("MANILATMO_PUBLISHED_TEST_ROOT") ?? "";
        Require(root.TrimEnd(Path.DirectorySeparatorChar).Equals(Path.GetFullPath(expected).TrimEnd(Path.DirectorySeparatorChar), StringComparison.OrdinalIgnoreCase), "Not running in isolated published verification directory");
        Require(typeof(MainForm).Assembly.Location.Equals(Path.Combine(root, "ManilaTMO.dll"), StringComparison.OrdinalIgnoreCase), "Development application assembly loaded");
        using var manifest = JsonDocument.Parse(File.ReadAllText(Path.Combine(root, "SHA256.json")));
        foreach (var file in manifest.RootElement.EnumerateArray())
        {
            string path = Path.GetFullPath(Path.Combine(root, file.GetProperty("Path").GetString()!));
            Require(path.StartsWith(root, StringComparison.OrdinalIgnoreCase), "Manifest escapes package");
            using var stream = File.OpenRead(path);
            Require(Convert.ToHexString(SHA256.HashData(stream)) == file.GetProperty("SHA256").GetString(), "Published bytes changed: " + Path.GetFileName(path));
        }
        Require(typeof(object).Assembly.Location.Equals(Path.Combine(root, "System.Private.CoreLib.dll"), StringComparison.OrdinalIgnoreCase), "Shared .NET runtime loaded");
        Require(typeof(Form).Assembly.Location.Equals(Path.Combine(root, "System.Windows.Forms.dll"), StringComparison.OrdinalIgnoreCase), "Shared Desktop runtime loaded");
        Require(typeof(QuestPDF.Settings).Assembly.Location.Equals(Path.Combine(root, "QuestPDF.dll"), StringComparison.OrdinalIgnoreCase), "Nonpublished PDF dependency loaded");
        Require(typeof(Microsoft.Data.SqlClient.SqlConnection).Assembly.Location.Equals(Path.Combine(root, "Microsoft.Data.SqlClient.dll"), StringComparison.OrdinalIgnoreCase), "Nonpublished SQL dependency loaded");
        using var process = Process.GetCurrentProcess();
        Require(process.Modules.Cast<ProcessModule>().Any(m => m.ModuleName.Equals("coreclr.dll", StringComparison.OrdinalIgnoreCase) && m.FileName.Equals(Path.Combine(root, "coreclr.dll"), StringComparison.OrdinalIgnoreCase)), "Bundled coreclr not loaded");
    }

    private static void AuditLoadedNativeLibraries()
    {
        using var process = Process.GetCurrentProcess();
        var native = process.Modules.Cast<ProcessModule>().Where(m => m.ModuleName.Contains("QuestPdf", StringComparison.OrdinalIgnoreCase)).ToArray();
        Require(native.Length > 0, "PDF native library not observed");
        Require(native.All(m => m.FileName.StartsWith(AppContext.BaseDirectory, StringComparison.OrdinalIgnoreCase)), "PDF native library loaded outside package");
    }

    private static async Task ExerciseExecutable(string directory, bool sqlSuccess)
    {
        // A second disposable copy: never edit the hashed verification package/config.
        string application = Path.Combine(directory, "Executable with spaces");
        Directory.CreateDirectory(application);
        using var manifest = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "SHA256.json")));
        foreach (var file in manifest.RootElement.EnumerateArray())
        {
            string relative = file.GetProperty("Path").GetString()!;
            string destination = Path.GetFullPath(Path.Combine(application, relative));
            Require(destination.StartsWith(application + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase), "Unsafe package path");
            Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
            // Missing settings is the first negative test; the original stays untouched.
            if (relative != "appsettings.json") File.Copy(Path.Combine(AppContext.BaseDirectory, relative), destination);
        }
        string configuration = Path.Combine(application, "appsettings.json");
        using var process = Process.Start(new ProcessStartInfo(Path.Combine(application, "ManilaTMO.exe"))
        { WorkingDirectory = directory, UseShellExecute = false, WindowStyle = ProcessWindowStyle.Hidden }) ?? throw new InvalidOperationException("EXE did not start");
        try
        {
            nint retry = await WaitForControl(process, text => text.Replace("&", "") == "Retry");
            await WaitForControl(process, text => text.StartsWith("appsettings.json is missing beside the application.", StringComparison.Ordinal));
            Require(process.Modules.Cast<ProcessModule>().Any(m => m.ModuleName.Equals("coreclr.dll", StringComparison.OrdinalIgnoreCase) && m.FileName.Equals(Path.Combine(application, "coreclr.dll"), StringComparison.OrdinalIgnoreCase)), "EXE used shared runtime");
            File.WriteAllText(configuration, "{ invalid JSON");
            Click(retry);
            await WaitForControl(process, text => text.StartsWith("appsettings.json contains invalid JSON.", StringComparison.Ordinal));
            await WaitForControl(process, text => text.Replace("&", "") == "Retry");
            File.WriteAllText(configuration, JsonSerializer.Serialize(new { ConnectionStrings = new { LocalSqlServer = "Server=tcp:127.0.0.1,1;Database=ManilaTMO;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;Connect Timeout=1;ConnectRetryCount=0" } }));
            Click(retry);
            await WaitForControl(process, text => text.StartsWith("Could not connect to the local SQL Server.", StringComparison.Ordinal));
            await WaitForControl(process, text => text.Replace("&", "") == "Retry");
            if (sqlSuccess)
            {
                File.Copy(Path.Combine(AppContext.BaseDirectory, "appsettings.json"), configuration, overwrite: true);
                Click(retry);
                await WaitForControl(process, text => text.Replace("&", "") == "Username");
            }
        }
        finally
        {
            process.Refresh();
            if (!process.HasExited)
            {
                // Hidden test launches have no Process.MainWindowHandle. Close only
                // windows belonging to the child we started, through normal WM_CLOSE.
                EnumWindows((window, _) =>
                {
                    GetWindowThreadProcessId(window, out uint id);
                    if (id == process.Id) PostMessage(window, 0x0010, 0, 0);
                    return true;
                }, 0);
                using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(8));
                try { await process.WaitForExitAsync(timeout.Token); }
                catch (OperationCanceledException) { process.Kill(entireProcessTree: true); await process.WaitForExitAsync(); throw new InvalidOperationException("EXE failed to close normally"); }
            }
        }
        Require(process.ExitCode == 0, "EXE exited with an error");
    }

    private static void Click(nint window)
    {
        SendMessage(window, 0x00F5, 0, 0); // BM_CLICK: only this test process's Retry.
    }

    private static async Task<nint> WaitForControl(Process process, Func<string, bool> matches)
    {
        // Yield once after clicking so a previous enabled Retry is not mistaken for
        // completion of the next asynchronous connection check.
        await Task.Delay(250);
        var watch = Stopwatch.StartNew();
        while (watch.Elapsed < TimeSpan.FromSeconds(20))
        {
            Require(!process.HasExited, "EXE exited before expected UI");
            nint found = 0;
            EnumWindows((parent, _) =>
            {
                GetWindowThreadProcessId(parent, out uint id);
                if (id != process.Id) return true;
                EnumChildWindows(parent, (child, _) =>
                {
                    var text = new StringBuilder(512); GetWindowText(child, text, text.Capacity);
                    // Launch is deliberately hidden; this checks created control state,
                    // not a claim that the owner visually inspected the window.
                    if (IsWindowEnabled(child) && matches(text.ToString())) found = child;
                    return true;
                }, 0);
                return true;
            }, 0);
            if (found != 0) return found;
            await Task.Delay(100);
        }
        throw new TimeoutException("Expected published EXE state was not observed");
    }

    private delegate bool WindowCallback(nint window, nint state);
    [DllImport("user32.dll")] private static extern bool EnumWindows(WindowCallback callback, nint state);
    [DllImport("user32.dll")] private static extern bool EnumChildWindows(nint parent, WindowCallback callback, nint state);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] private static extern int GetWindowText(nint window, StringBuilder text, int count);
    [DllImport("user32.dll")] private static extern uint GetWindowThreadProcessId(nint window, out uint process);
    [DllImport("user32.dll")] private static extern bool IsWindowEnabled(nint window);
    [DllImport("user32.dll")] private static extern nint SendMessage(nint window, uint message, nint wParam, nint lParam);
    [DllImport("user32.dll")] private static extern bool PostMessage(nint window, uint message, nint wParam, nint lParam);
}

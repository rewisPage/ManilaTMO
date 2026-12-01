using System.Diagnostics;
using System.Drawing.Imaging;
using System.Security.Cryptography;
using ManilaTMO.DatabaseSetup;
using ManilaTMO.WinForms.Configuration;
using ManilaTMO.WinForms.Data;
using ManilaTMO.WinForms.Forms;
using ManilaTMO.WinForms.Infrastructure;
using ManilaTMO.WinForms.Services;

namespace ManilaTMO.SmokeTests;

internal static class P2BUiTests
{
    private static int _passed, _failed;
    private static string _directory = "";
    private static char[] _secret = [];
    private static string _hash = "";

    internal static Task<int> RunAsync(string root)
    {
        var completion = new TaskCompletionSource<int>(TaskCreationOptions.RunContinuationsAsynchronously);
        var thread = new Thread(() =>
        {
            try
            {
                Application.SetHighDpiMode(HighDpiMode.PerMonitorV2);
                Application.EnableVisualStyles();
                _directory = Path.Combine(root, "tmp", "p2-b", Guid.NewGuid().ToString("N"));
                Directory.CreateDirectory(_directory);
                _secret = AuthenticationTests.NewSecret();
                _hash = PasswordHash.Create(_secret);
                using var driver = new Form { ShowInTaskbar = false, Opacity = 0, Size = new Size(1, 1) };
                driver.Shown += async (_, _) =>
                {
                    try { await RunCases(); }
                    catch (Exception exception) { Fail("UI test setup", exception); }
                    finally { driver.Close(); }
                };
                Application.Run(driver);
                Array.Clear(_secret);
                Console.WriteLine($"{_passed}/{_passed + _failed} P2-B UI checks passed. Artifacts: {_directory}");
                completion.SetResult(_failed == 0 ? 0 : 1);
            }
            catch (Exception exception) { Console.WriteLine("FAIL UI runner: " + exception.GetType().Name); completion.SetResult(1); }
        }) { IsBackground = true };
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        return completion.Task;
    }

    private static async Task RunCases()
    {
        await Check("Designer constructors, resources and repeated disposal", () =>
        {
            var login = new LoginForm();
            var main = new MainForm();
            Require(Control<PictureBox>(login, "logoPictureBox").Image is not null && login.Icon is not null);
            Require(Control<PictureBox>(main, "logoPictureBox").Image is not null && main.Icon is not null);
            Require(Control<PictureBox>(login, "loginPosterPictureBox").Parent is not null);
            Require(Control<PictureBox>(main, "mainBannerPictureBox").Image is { Width: > 0, Height: > 0 });
            Require(Control<PictureBox>(main, "mainPosterPictureBox").Image is { Width: > 0, Height: > 0 });
            login.Dispose(); login.Dispose(); main.Dispose(); main.Dispose();
            return Task.CompletedTask;
        });
        await Check("Main rejects unauthenticated construction and parameterless runtime access", async () =>
        {
            bool denied = false;
            try { using var rejected = new MainForm(new SessionContext()); }
            catch (InvalidOperationException) { denied = true; }
            Require(denied);
            using var unbound = new MainForm();
            unbound.Show();
            await Until(() => unbound.IsDisposed || !unbound.Visible);
        });
        await Check("Connection failure retains Retry and Exit, corrected Retry opens Login", async () =>
        {
            var probe = new Probe { Fail = true };
            using var fixture = Create(probe);
            await Until(() => probe.Calls == 1 && fixture.Context.ActiveForm is ConnectionCheckForm form && Control<Button>(form, "retryButton").Enabled);
            var checker = (ConnectionCheckForm)fixture.Context.ActiveForm!;
            Require(Control<Button>(checker, "exitButton").Enabled);
            Require(Control<Label>(checker, "statusLabel").Text.Contains("Could not connect"));
            probe.Fail = false;
            Control<Button>(checker, "retryButton").PerformClick();
            await Until(() => fixture.Context.ActiveForm is LoginForm);
            Require(checker.IsDisposed && probe.Calls == 2);
        });
        await Check("Login validates empty input, masks passwords and rejects bad credentials", async () =>
        {
            using var fixture = Create();
            var login = await Login(fixture);
            Control<Button>(login, "loginButton").PerformClick();
            Require(Control<Label>(login, "statusLabel").Text.Contains("Enter your"));
            Require(fixture.Repository.Calls == 0 && !fixture.Session.IsAuthenticated);
            Require(Control<TextBox>(login, "passwordTextBox").UseSystemPasswordChar);
            await Submit(login, "incorrect synthetic password");
            await Until(() => Control<Button>(login, "loginButton").Enabled);
            Require(fixture.Context.ActiveForm == login && !fixture.Session.IsAuthenticated);
            Require(Control<TextBox>(login, "passwordTextBox").TextLength == 0);
            Require(Control<Label>(login, "statusLabel").Text.Contains("Unable to sign in"));
        });
        await Check("Valid login, exact identity, logout and second-account relogin", async () =>
        {
            using var fixture = Create();
            var login = await Login(fixture);
            Snapshot(login, "login-default");
            login.Size = login.MinimumSize;
            Snapshot(login, "login-minimum");
            await Submit(login, new string(_secret));
            await Until(() => fixture.Context.ActiveForm is MainForm);
            var main = (MainForm)fixture.Context.ActiveForm!;
            Require(login.IsDisposed && fixture.Session.IsAuthenticated);
            Require(Control<Label>(main, "identityLabel").Text == "Synthetic Person  |  UI-P001");
            Require(Control<TableLayoutPanel>(main, "navigationLayout").Controls.OfType<Button>().All(button => !button.Enabled));
            Snapshot(main, "main-default");
            main.Size = main.MinimumSize;
            Snapshot(main, "main-minimum");
            Control<Button>(main, "logoutButton").PerformClick();
            var next = await Login(fixture);
            Require(main.IsDisposed && !fixture.Session.IsAuthenticated);
            Require(Control<TextBox>(next, "usernameTextBox").TextLength == 0 && Control<TextBox>(next, "passwordTextBox").TextLength == 0);
            fixture.Repository.Second = true;
            await Submit(next, new string(_secret));
            await Until(() => fixture.Context.ActiveForm is MainForm);
            Require(Control<Label>(fixture.Context.ActiveForm!, "identityLabel").Text == "Another Person  |  UI-P002");
        });
        await Check("Worker-thread session invalidation disposes protected Main", async () =>
        {
            using var fixture = Create();
            await Submit(await Login(fixture), new string(_secret));
            await Until(() => fixture.Context.ActiveForm is MainForm);
            var old = fixture.Context.ActiveForm!;
            await Task.Run(fixture.Authentication.Logout);
            await Until(() => fixture.Context.ActiveForm is LoginForm);
            Require(old.IsDisposed && !fixture.Session.IsAuthenticated);
        });
        await Check("Closing Login during authentication cancels and prevents late navigation", async () =>
        {
            using var fixture = Create();
            fixture.Repository.Pending = new(TaskCreationOptions.RunContinuationsAsynchronously);
            var login = await Login(fixture);
            await Submit(login, new string(_secret));
            Require(!Control<Button>(login, "loginButton").Enabled);
            login.Close();
            fixture.Repository.Pending.SetResult(fixture.Repository.Account());
            await Task.Delay(200);
            Require(fixture.Context.ActiveForm is null && !fixture.Session.IsAuthenticated && login.IsDisposed);
        });
        await Check("Closing pending connection cancels without opening Login", async () =>
        {
            var probe = new Probe { Pending = true };
            using var fixture = Create(probe);
            await Until(() => probe.Calls == 1);
            fixture.Context.ActiveForm!.Close();
            await Until(() => probe.Cancelled);
            Require(fixture.Context.ActiveForm is null && !fixture.Session.IsAuthenticated);
        });
        await Check("Closing authenticated Main clears session and all forms", async () =>
        {
            using var fixture = Create();
            await Submit(await Login(fixture), new string(_secret));
            await Until(() => fixture.Context.ActiveForm is MainForm);
            fixture.Context.ActiveForm!.Close();
            Require(fixture.Context.ActiveForm is null && !fixture.Session.IsAuthenticated);
        });
        foreach (string phase in new[] { "connection", "login", "main" })
            await Check("Application message loop and process exit from " + phase, async () =>
            {
                var start = new ProcessStartInfo("dotnet") { UseShellExecute = false, CreateNoWindow = true };
                start.ArgumentList.Add(typeof(P2BUiTests).Assembly.Location);
                start.ArgumentList.Add("--ui-exit-probe"); start.ArgumentList.Add(phase);
                using var process = Process.Start(start)!;
                using var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(20));
                try { await process.WaitForExitAsync(deadline.Token); }
                catch (OperationCanceledException) { process.Kill(); throw; }
                Require(process.ExitCode == 0);
            });
    }

    internal static int RunExitProbe(string phase)
    {
        int result = 1;
        var thread = new Thread(() =>
        {
            Application.EnableVisualStyles();
            _directory = Path.Combine(Path.GetTempPath(), "ManilaTMO-ui-probe-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(_directory);
            _secret = AuthenticationTests.NewSecret(); _hash = PasswordHash.Create(_secret);
            using var fixture = Create(new Probe { Fail = phase == "connection" });
            using var timer = new System.Windows.Forms.Timer { Interval = 50 };
            bool submitted = false;
            timer.Tick += (_, _) =>
            {
                var form = fixture.Context.ActiveForm;
                if (phase == "main" && form is LoginForm login && !submitted)
                {
                    submitted = true;
                    Control<TextBox>(login, "usernameTextBox").Text = "ui.person";
                    Control<TextBox>(login, "passwordTextBox").Text = new string(_secret);
                    Control<Button>(login, "loginButton").PerformClick();
                }
                if (phase == "connection" && form is ConnectionCheckForm || phase == "login" && form is LoginForm || phase == "main" && form is MainForm)
                { timer.Stop(); form!.Close(); }
            };
            timer.Start();
            Application.Run(fixture.Context);
            result = fixture.Context.ActiveForm is null && !fixture.Session.IsAuthenticated && Application.OpenForms.Count == 0 ? 0 : 1;
            Array.Clear(_secret);
        });
        thread.SetApartmentState(ApartmentState.STA); thread.Start(); thread.Join();
        return result;
    }

    private static async Task<LoginForm> Login(Fixture fixture)
    { await Until(() => fixture.Context.ActiveForm is LoginForm); return (LoginForm)fixture.Context.ActiveForm!; }
    private static Task Submit(LoginForm login, string password)
    {
        Control<TextBox>(login, "usernameTextBox").Text = "ui.person";
        Control<TextBox>(login, "passwordTextBox").Text = password;
        Control<Button>(login, "loginButton").PerformClick();
        return Task.CompletedTask;
    }
    private static T Control<T>(Control parent, string name) where T : Control => (T)parent.Controls.Find(name, true).Single();
    private static async Task Until(Func<bool> condition)
    {
        var watch = Stopwatch.StartNew();
        while (!condition()) { if (watch.Elapsed > TimeSpan.FromSeconds(12)) throw new TimeoutException(); await Task.Delay(25); }
    }
    private static void Require(bool success) { if (!success) throw new InvalidOperationException("UI assertion failed."); }
    private static async Task Check(string name, Func<Task> check)
    { try { await check(); _passed++; Record("PASS " + name); } catch (Exception exception) { Fail(name, exception); } }
    private static void Fail(string name, Exception exception)
    {
        _failed++; Record("FAIL " + name + ": " + exception.GetType().Name);
        new FileExceptionLogger(Path.Combine(_directory, "diagnostics")).TryLog(exception, "P2-B UI verification");
    }
    private static void Record(string text) { Console.WriteLine(text); File.AppendAllText(Path.Combine(_directory, "results.txt"), text + Environment.NewLine); }
    private static void Snapshot(Form form, string name)
    {
        form.PerformLayout();
        using var bitmap = new Bitmap(form.Width, form.Height);
        form.DrawToBitmap(bitmap, new Rectangle(Point.Empty, form.Size));
        bitmap.Save(Path.Combine(_directory, name + ".png"), ImageFormat.Png);
        foreach (var box in Descendants(form).OfType<PictureBox>().Where(box => box.Name.Contains("Poster") || box.Name.Contains("Banner")))
            Require(box.Width >= 100 && box.Height >= 100 && (box.SizeMode == PictureBoxSizeMode.Zoom || box.SizeMode == PictureBoxSizeMode.StretchImage));
    }
    private static IEnumerable<Control> Descendants(Control control) => control.Controls.Cast<Control>().SelectMany(child => new[] { child }.Concat(Descendants(child)));
    private static Fixture Create(Probe? probe = null)
    {
        string settings = Path.Combine(_directory, Guid.NewGuid().ToString("N") + ".json");
        AuthenticationTests.WriteSettings(settings, "Server=.\\SQLEXPRESS;Database=ManilaTMO;Integrated Security=True;Connect Timeout=1");
        var logger = new FileExceptionLogger(Path.Combine(_directory, "logs"));
        var session = new SessionContext(); var repository = new Repository();
        var authentication = new AuthenticationService(repository, new(), session, logger);
        return new Fixture(new ManilaApplicationContext(new ConnectionCheckService(new(settings), probe ?? new(), logger),
            authentication, session, logger), session, repository, authentication);
    }
    private sealed record Fixture(ManilaApplicationContext Context, SessionContext Session, Repository Repository, AuthenticationService Authentication) : IDisposable
    { public void Dispose() => Context.Dispose(); }
    private sealed class Probe : IDatabaseConnectionProbe
    {
        internal bool Fail, Pending, Cancelled;
        internal int Calls;
        public async Task CheckAsync(string connectionString, CancellationToken cancellationToken)
        {
            Calls++;
            if (Fail) throw new InvalidOperationException("Synthetic connection failure");
            if (Pending)
            {
                try { await Task.Delay(Timeout.Infinite, cancellationToken); }
                catch (OperationCanceledException) { Cancelled = true; throw; }
            }
        }
    }
    private sealed class Repository : IAuthenticationRepository
    {
        internal int Calls;
        internal bool Second;
        internal TaskCompletionSource<AuthenticationAccount?>? Pending;
        public Task<AuthenticationAccount?> FindByUsernameAsync(string username, CancellationToken cancellationToken)
        { Calls++; return Pending?.Task ?? Task.FromResult<AuthenticationAccount?>(Account()); }
        internal AuthenticationAccount Account() => new()
        {
            UserAccountID = Second ? 2 : 1, PersonnelID = Second ? 12 : 11,
            PersonnelNumber = Second ? "UI-P002" : "UI-P001", Username = "ui.person", PasswordHash = _hash,
            AccountIsActive = true, PersonnelIsActive = true, FirstName = Second ? "Another" : "Synthetic", LastName = "Person"
        };
    }
}

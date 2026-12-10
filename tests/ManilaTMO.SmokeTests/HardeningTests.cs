using ManilaTMO.WinForms.Configuration;
using ManilaTMO.WinForms.Data;
using ManilaTMO.WinForms.Infrastructure;
using ManilaTMO.WinForms.Forms;
using System.Reflection;
using ManilaTMO.WinForms.Models;
using ManilaTMO.WinForms.Services;
using static ManilaTMO.SmokeTests.AuthenticationTests;

namespace ManilaTMO.SmokeTests;

internal static class HardeningTests
{
    internal static async Task<int> RunAsync(string[] args, string root)
    {
        if (!args.SequenceEqual(new[] { "--hardening" })) return 1;
        var directory = Path.Combine(root, "tmp", "p7-a", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        var suite = new Suite(directory, "P7-A hardening");
        foreach (string field in new[] { "FirstName", "MiddleName", "LastName", "Suffix" })
        {
            await suite.Check("Driver " + field + " rejects digits/symbols with field feedback before repository access", async () =>
            {
                foreach (string invalid in new[] { "123", "Ana2", "Ana\u0662", "Ana\uff12", "Ana\u00b2", "Ana😀", "@#$", ".-'", "Ana\u200b" })
                {
                    var edit = DriverTests.Edit;
                    edit = field switch { "FirstName" => edit with { FirstName = invalid }, "MiddleName" => edit with { MiddleName = invalid },
                        "LastName" => edit with { LastName = invalid }, _ => edit with { Suffix = invalid } };
                    var repo = new DriverTests.FakeRepository();
                    using var service = DriverTests.Service(repo, path: directory);
                    var result = await service.CreateAsync(edit);
                    Require(!result.Success && result.Errors?.ContainsKey(field) == true && repo.Calls == 0);
                }
            });
            await suite.Check("Enforcer " + field + " rejects digits/symbols before repository access", async () =>
            {
                foreach (string invalid in new[] { "123", "Ana2", "Ana\u0662", "Ana\uff12", "Ana\u00b2", "@#$", ".-'", "Ana\u200b" })
                {
                    var edit = TrafficEnforcerTests.Edit;
                    edit = field switch { "FirstName" => edit with { FirstName = invalid }, "MiddleName" => edit with { MiddleName = invalid },
                        "LastName" => edit with { LastName = invalid }, _ => edit with { Suffix = invalid } };
                    var repo = new TrafficEnforcerTests.FakeRepository();
                    using var service = TrafficEnforcerTests.Service(repo);
                    var result = await service.CreateAsync(edit);
                    Require(!result.Success && result.Errors?.ContainsKey(field) == true && repo.Calls == 0);
                }
            });
        }
        await suite.Check("Names retain Unicode letters, accents, initials, apostrophes, hyphens and optional fields", () =>
        {
            foreach (string name in new[] { "José", "Jose\u0301", "Dela Peña", "O'Neill", "O’Neill", "Anne-Marie", "J.", "李", "𐐀na" })
            {
                Require(DriverService.Validate(DriverTests.Edit with { FirstName = name, MiddleName = name, LastName = name, Suffix = "III" }, DriverTests.Today).Success);
                Require(TrafficEnforcerService.Validate(TrafficEnforcerTests.Edit with { FirstName = name, MiddleName = null, LastName = name, Suffix = "Jr." }).Success);
            }
            Require(DriverService.Validate(DriverTests.Edit with { MiddleName = " ", Suffix = null }, DriverTests.Today).Success);
        });
        await suite.Check("Existing driver and enforcer edits reject numeric names without modifying stored values", async () =>
        {
            var drivers = new DriverTests.FakeRepository(); using var driver = DriverTests.Service(drivers, path: directory);
            await driver.LoadAsync(1); var original = drivers.Row;
            Require(!(await driver.UpdateAsync(DriverTests.Edit with { LastName = "123" })).Success && drivers.Writes == 0 && drivers.Row == original);
            var enforcers = new TrafficEnforcerTests.FakeRepository(); using var enforcer = TrafficEnforcerTests.Service(enforcers);
            await enforcer.LoadAsync(1);
            Require(!(await enforcer.UpdateAsync(TrafficEnforcerTests.Edit with { FirstName = "A1" })).Success && enforcers.Writes == 0);
        });
        await suite.Check("Startup preserves Retry outcome when diagnostic sink throws", async () =>
        {
            string settings = Path.Combine(directory, "connection.json");
            AuthenticationTests.WriteSettings(settings, "Server=.\\SQLEXPRESS;Integrated Security=True;Connect Timeout=1");
            var result = await new ConnectionCheckService(new(settings), new FailedProbe(), new ThrowingLogger()).CheckAsync(default);
            Require(!result.IsConnected && !result.LogWritten && result.Message.Contains("Retry") && !result.Message.Contains("PRIVATE"));
        });
        await suite.Check("Nested real file diagnostics omit secrets, personal fields, connection strings and exception Data", () =>
        {
            var logger = new FileExceptionLogger(Path.Combine(directory, "privacy"));
            var error = new InvalidOperationException("PRIVATE-PASSWORD", new IOException("PRIVATE-HASH"));
            error.Data["ConnectionString"] = "PRIVATE-CONNECTION"; error.Data["Driver"] = "PRIVATE-PERSON";
            Require(logger.TryLog(error, "Synthetic privacy check"));
            string log = ReadLogs(logger);
            Require(!log.Contains("PRIVATE") && log.Contains(nameof(InvalidOperationException)) && log.Contains(nameof(IOException)));
        });
        await suite.Check("Missing photo retains diagnostic type without leaking its path", async () =>
        {
            var logger = new FileExceptionLogger(Path.Combine(directory, "photo-logs"));
            string photos = Path.Combine(directory, "PRIVATE-PHOTO-ROOT"); Directory.CreateDirectory(photos);
            var store = new TicketPhotoStore(new() { Root = photos }, () => "Synthetic", logger);
            var result = await store.LoadStoredAsync(new string('a', 32) + ".jpg", default);
            Require(result.Availability == TicketPhotoAvailability.Unavailable);
            string log = ReadLogs(logger);
            Require(log.Contains(nameof(FileNotFoundException)) && !log.Contains("PRIVATE-PHOTO-ROOT"));
        });
        await FieldBoundaries(suite);
        await suite.Check("Technical diagnostics retain type and stack without exception content, even when sink fails", () =>
        {
            var logger = new FileExceptionLogger(Path.Combine(directory, "technical"));
            Exception error;
            try { throw new IOException("PRIVATE-REPORT-PARAGRAPH"); } catch (Exception caught) { error = caught; }
            error.Data["Private"] = "PRIVATE-HASH";
            Require(logger.TryLogTechnical(error, "Synthetic PDF failure"));
            string log = ReadLogs(logger);
            Require(log.Contains(nameof(IOException)) && log.Contains(nameof(HardeningTests)) && !log.Contains("PRIVATE"));
            Require(!new ThrowingLogger().TryLogTechnical(error, "Synthetic PDF failure"));
        });
        await TicketUiTests.InUiAsync(async () =>
        {
            await suite.Check("Connection UI fallback survives a throwing logger and restores Retry", async () =>
            {
                string settings = Path.Combine(directory, "ui-connection.json");
                AuthenticationTests.WriteSettings(settings, "Server=.\\SQLEXPRESS;Integrated Security=True;Connect Timeout=1");
                var logger = new ThrowingLogger();
                using var form = new ConnectionCheckForm(new(new(settings), new SuccessfulProbe(), logger), logger);
                form.ConnectionSucceeded += (_, _) => throw new IOException("PRIVATE-CALLBACK");
                await Invoke(form, "CheckConnectionAsync");
                Require(form.Controls.Find("retryButton", true).OfType<Button>().Single().Enabled);
                Require(form.Controls.Find("statusLabel", true).OfType<Label>().Single().Text.Contains("Retry"));
            });
            await suite.Check("Login UI fallback survives a throwing logger and clears password input", async () =>
            {
                char[] password = "Synthetic P7-A password".ToCharArray();
                try
                {
                    var repository = new LoginRepository { Account = new AuthenticationAccount {
                        UserAccountID = 1, PersonnelID = 11, Username = "fixture.user", PersonnelNumber = "P7-SYNTHETIC",
                        FirstName = "Synthetic", LastName = "Tester", AccountIsActive = true, PersonnelIsActive = true,
                        PasswordHash = ManilaTMO.DatabaseSetup.PasswordHash.Create(password) } };
                    var session = new SessionContext(); var logger = new ThrowingLogger();
                    using var form = new LoginForm(new(repository, new(), session, logger), session, logger);
                    form.Controls.Find("usernameTextBox", true).OfType<TextBox>().Single().Text = "fixture.user";
                    var input = form.Controls.Find("passwordTextBox", true).OfType<TextBox>().Single(); input.Text = new(password);
                    form.Authenticated += (_, _) => throw new IOException("PRIVATE-CALLBACK");
                    await Invoke(form, "LoginAsync");
                    Require(input.Text == "" && form.Controls.Find("loginButton", true).OfType<Button>().Single().Enabled);
                    Require(form.Controls.Find("statusLabel", true).OfType<Label>().Single().Text == "Sign-in could not be completed. Please try again.");
                }
                finally { Array.Clear(password); }
            });
        });
        return suite.Finish();
    }
    private static async Task FieldBoundaries(Suite suite)
    {
        var d = DriverTests.Edit; var p = d.Contact;
        foreach (var (field, invalid) in new (string, DriverEdit)[] {
            ("LicenseNumber", d with { LicenseNumber = "123" }), ("LicenseTypeID", d with { LicenseTypeID = 0 }),
            ("FirstName", d with { FirstName = "" }), ("MiddleName", d with { MiddleName = new('a', 61) }),
            ("LastName", d with { LastName = "" }), ("Suffix", d with { Suffix = new('a', 16) }),
            ("DateOfBirth", d with { DateOfBirth = DriverTests.Today.AddDays(1) }), ("Gender", d with { Gender = "" }),
            ("CivilStatus", d with { CivilStatus = "" }), ("Region", d with { RegionCode = "bad" }),
            ("Province", d with { ProvinceCode = "bad" }), ("City", d with { CityCode = "bad" }) })
            await suite.Check("Driver boundary: " + field, () => Require(!DriverService.Validate(invalid, DriverTests.Today).Success));
        foreach (var (field, invalid) in new (string, ProfileEdit)[] {
            ("HouseNumber", p with { HouseNumber = new('a', 31) }), ("StreetSubdivision", p with { StreetSubdivision = " " }),
            ("Barangay", p with { GeographicLocationID = 0 }), ("ZIP", p with { ZipCode = "12A4" }),
            ("Mobile", p with { MobileNumber = "abc" }), ("Landline", p with { LandlineNumber = "---" }),
            ("Email", p with { Email = "Name <name@example.test>" }) })
            await suite.Check("Profile and driver contact boundary: " + field, () =>
            { Require(!PersonnelService.Validate(invalid).Success); Require(!DriverService.Validate(d with { Contact = invalid }, DriverTests.Today).Success); });
        var vehicle = new VehicleEdit("ABC 123", "4x4", "Blue", "Model 3", d.LicenseNumber);
        foreach (var (field, invalid) in new (string, VehicleEdit)[] {
            ("Plate", vehicle with { PlateNumber = "---" }), ("Type", vehicle with { VehicleType = "" }),
            ("Color", vehicle with { VehicleColor = "" }), ("Make", vehicle with { VehicleMake = new('a', 81) }),
            ("Owner", vehicle with { OwnerLicenseNumber = "" }) })
            await suite.Check("Vehicle boundary: " + field, () => Require(!VehicleService.Validate(invalid).Success));
        var violation = ViolationTests.Edit;
        foreach (var (field, invalid) in new (string, ViolationEdit)[] {
            ("Code", violation with { ViolationCode = "---" }), ("Name", violation with { ViolationName = "" }),
            ("Description", violation with { ViolationDescription = "\t" }), ("Category", violation with { Category = "unknown" }),
            ("Fine", violation with { FineAmount = 1.001m }) })
            await suite.Check("Violation boundary: " + field, () => Require(!ViolationService.Validate(invalid).Success));
        await suite.Check("Numbers remain valid in addresses, vehicle descriptions and violation titles", () =>
        {
            Require(PersonnelService.Validate(p with { HouseNumber = "12-B", StreetSubdivision = "123 4th Street" }).Success);
            Require(VehicleService.Validate(vehicle).Success);
            Require(ViolationService.Validate(violation with { ViolationName = "Section 12 violation" }).Success);
        });
        var ticket = TicketTests.Request;
        foreach (var (field, invalid) in new (string, TicketCreateRequest)[] {
            ("Number", ticket with { TicketNumber = "" }), ("Driver", ticket with { DriverID = 0 }),
            ("Vehicle", ticket with { VehicleID = 0 }), ("Enforcer", ticket with { TrafficEnforcerID = 0 }),
            ("Incident", ticket with { ViolationDateTime = TicketTests.Now.AddDays(1).DateTime }),
            ("Barangay", ticket with { GeographicLocationID = 0 }), ("Street", ticket with { StreetLandmark = " " }),
            ("Remarks", ticket with { Remarks = new('a', 501) }), ("Charges", ticket with { Charges = [] }),
            ("Duplicate charge", ticket with { Charges = [ticket.Charges[0], ticket.Charges[0]] }) })
            await suite.Check("Ticket creation boundary: " + field, () => Require(TicketService.Validate(invalid, TicketTests.Now, out _) is null));
        foreach (var (field, invalid) in new (string, ReportRequest)[] {
            ("Report", new((ReportId)99)), ("Status", new(ReportId.R01, Status: (ReportStatusFilter)99)),
            ("Age", new(ReportId.R01, Age: -1)), ("Gender", new(ReportId.R03, Gender: new('a', 31))),
            ("Color", new(ReportId.R04, Color: new('a', 51))), ("Make", new(ReportId.R05, Make: new('a', 81))),
            ("Surname", new(ReportId.R06, LastName: new('a', 61))), ("Catalog text", new(ReportId.R07, Text: new('a', 151))),
            ("Category", new(ReportId.R07, Category: new('a', 61))), ("Minimum fine", new(ReportId.R08, MinimumFine: -1)),
            ("Maximum fine", new(ReportId.R08, MaximumFine: 1.001m)), ("Reversed fines", new(ReportId.R08, MinimumFine: 2, MaximumFine: 1)),
            ("Date range", new(ReportId.R09, FromDate: new(2026, 2, 1), ToDate: new(2026, 1, 1))),
            ("Driver selection", new(ReportId.R09, DriverId: 0)), ("Barangay", new(ReportId.R10, BarangayId: 0)),
            ("Street", new(ReportId.R10, Street: new('a', 201))), ("Management search", new(ReportId.R01, Search: new('a', 151))) })
            await suite.Check("Report filter boundary: " + field, () => Require(ReportService.Normalize(invalid) is null));
    }
    private static string ReadLogs(FileExceptionLogger logger) => string.Join("\n", Directory.GetFiles(logger.LogDirectory).Select(File.ReadAllText));
    private static Task Invoke(object target, string method) => (Task)target.GetType().GetMethod(method, BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(target, null)!;
    private sealed class SuccessfulProbe : IDatabaseConnectionProbe
    {
        public Task CheckAsync(string connectionString, CancellationToken cancellationToken) => Task.CompletedTask;
    }
    private sealed class LoginRepository : IAuthenticationRepository
    {
        internal required AuthenticationAccount Account;
        public Task<AuthenticationAccount?> FindByUsernameAsync(string username, CancellationToken token) => Task.FromResult<AuthenticationAccount?>(Account);
    }
    private sealed class ThrowingLogger : IExceptionLogger
    {
        public string LogDirectory => "Unused";
        public bool TryLog(Exception error, string context) => throw new IOException("PRIVATE-LOGGER");
    }
    private sealed class FailedProbe : IDatabaseConnectionProbe
    {
        public Task CheckAsync(string connectionString, CancellationToken cancellationToken) => throw new IOException("PRIVATE-CONNECTION");
    }
}

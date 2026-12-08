using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.Text.Json;
using ManilaTMO.WinForms.Configuration;
using ManilaTMO.WinForms.Data;
using ManilaTMO.WinForms.Infrastructure;
using ManilaTMO.WinForms.Models;
using ManilaTMO.WinForms.Services;
using Microsoft.Data.SqlClient;
using static ManilaTMO.SmokeTests.AuthenticationTests;
using static ManilaTMO.SmokeTests.AuthenticationSqlTests;
using static ManilaTMO.SmokeTests.DriverSqlTests;

namespace ManilaTMO.SmokeTests;

internal static class ReportSqlTests
{
    // Independent source inventory: no production report SELECT, joins, grouping, age expression or paging.
    internal sealed class Inventory
    {
        internal readonly Dictionary<string, DataRow[]> Tables = new();
        internal DataRow[] this[string table] => Tables[table];
        internal static async Task<Inventory> Read(SqlConnection connection, SqlTransaction? tx = null)
        {
            var inventory = new Inventory();
            foreach (var table in new[] { "Drivers", "LicenseTypes", "GeographicLocations", "Vehicles", "AgencyPersonnel", "Violations", "Tickets", "TicketViolations" })
            {
                await using var command = new SqlCommand("SELECT * FROM dbo." + table, connection, tx) { CommandTimeout = 30 };
                await using var reader = await command.ExecuteReaderAsync(); var data = new DataTable(); data.Load(reader);
                inventory.Tables[table] = data.Rows.Cast<DataRow>().ToArray();
            }
            return inventory;
        }
    }
    private static string S(DataRow row, string key) => row.IsNull(key) ? "" : (string)row[key];
    private static string? N(DataRow row, string key) => row.IsNull(key) ? null : (string)row[key];
    private static int I(DataRow row, string key) => (int)row[key];
    private static bool B(DataRow row, string key = "IsActive") => (bool)row[key];
    private static string Name(DataRow row) => string.Join(" ", new[] { "FirstName", "MiddleName", "LastName", "Suffix" }.Select(k => S(row, k)).Where(s => s.Length > 0));
    private static readonly StringComparer TextOrder = StringComparer.Create(CultureInfo.GetCultureInfo("en-US"), true);
    private static bool Equal(string a, string b) => TextOrder.Equals(a, b);
    private static bool Contains(string a, string b) => CultureInfo.GetCultureInfo("en-US").CompareInfo.IndexOf(a, b, CompareOptions.IgnoreCase) >= 0;
    private static int Age(DateTime birth, DateOnly day)
    {
        // Deliberately independent birthday construction, including approved Mar 1 leap-day convention.
        DateOnly birthday = birth.Month == 2 && birth.Day == 29 && !DateTime.IsLeapYear(day.Year)
            ? new(day.Year, 3, 1) : new(day.Year, birth.Month, birth.Day);
        return day.Year - birth.Year - (day < birthday ? 1 : 0);
    }
    internal static ReportRow[] Expected(Inventory source, ReportRequest request, DateOnly day)
    {
        var r = ReportService.Normalize(request)!;
        bool Visible(DataRow row) => r.Status == ReportStatusFilter.All || B(row) == (r.Status == ReportStatusFilter.Active);
        var geo = source["GeographicLocations"].ToDictionary(x => I(x, "GeographicLocationID"));
        var drivers = source["Drivers"].ToDictionary(x => I(x, "DriverID"));
        if (r.ReportId == ReportId.R01)
        {
            var licenses = source["LicenseTypes"].ToDictionary(x => (byte)x["LicenseTypeID"]);
            return source["Drivers"].Where(Visible).Where(x => r.Age is null || Age((DateTime)x["DateOfBirth"], day) == r.Age)
                .Where(x => Contains(Name(x), r.Search) || Contains(S(x, "LicenseNumber"), r.Search))
                .OrderBy(x => Age((DateTime)x["DateOfBirth"], day)).ThenBy(x => S(x, "LastName"), TextOrder).ThenBy(x => S(x, "FirstName"), TextOrder).ThenBy(x => I(x, "DriverID"))
                .Select(x => new DriverAgeReportRow(I(x, "DriverID"), S(x, "LicenseNumber"), Name(x), S(licenses[(byte)x["LicenseTypeID"]], "TypeName"), DateOnly.FromDateTime((DateTime)x["DateOfBirth"]), Age((DateTime)x["DateOfBirth"], day), B(x))).ToArray();
        }
        if (r.ReportId == ReportId.R02)
            return source["Drivers"].Where(Visible).Select(x => geo[I(x, "GeographicLocationID")])
                .Where(x => Contains(S(x, "CityMunicipalityName"), r.Search))
                .GroupBy(x => S(x, "CityMunicipalityCode")).Select(g => g.First())
                .OrderBy(x => S(x, "CityMunicipalityName"), TextOrder).ThenBy(x => S(x, "RegionName"), TextOrder).ThenBy(x => N(x, "ProvinceName"), TextOrder).ThenBy(x => S(x, "CityMunicipalityCode"), TextOrder)
                .Select(x => new MunicipalityReportRow(S(x, "CityMunicipalityCode"), S(x, "CityMunicipalityName"), N(x, "ProvinceName"), S(x, "RegionName"))).ToArray();
        if (r.ReportId == ReportId.R03)
            return source["Drivers"].Where(Visible).Where(x => r.Gender.Length == 0 || Equal(S(x, "Gender"), r.Gender))
                .Where(x => Contains(Name(x), r.Search) || Contains(S(x, "LicenseNumber"), r.Search))
                .OrderBy(x => S(x, "Gender"), TextOrder).ThenBy(x => S(x, "LastName"), TextOrder).ThenBy(x => S(x, "FirstName"), TextOrder).ThenBy(x => I(x, "DriverID"))
                .Select(x => new DriverGenderReportRow(I(x, "DriverID"), S(x, "Gender"), S(x, "LicenseNumber"), Name(x), B(x))).ToArray();
        if (r.ReportId is ReportId.R04 or ReportId.R05)
            return source["Vehicles"].Where(Visible).Where(x => (r.Color.Length == 0 || Equal(S(x, "VehicleColor"), r.Color)) && (r.Make.Length == 0 || Equal(S(x, "VehicleMake"), r.Make)))
                .Where(x => Contains(S(x, "PlateNumber"), r.Search) || Contains(S(x, "OwnerLicenseNumber"), r.Search)
                    || Contains(Name(drivers.Values.Single(d => Equal(S(d, "LicenseNumber"), S(x, "OwnerLicenseNumber")))), r.Search))
                .OrderBy(x => S(x, r.ReportId == ReportId.R04 ? "VehicleColor" : "VehicleMake"), TextOrder).ThenBy(x => S(x, "PlateNumber"), TextOrder).ThenBy(x => I(x, "VehicleID"))
                .Select(x => new VehicleReportRow(I(x, "VehicleID"), S(x, "VehicleColor"), S(x, "PlateNumber"), S(x, "VehicleType"), S(x, "VehicleMake"), S(x, "OwnerLicenseNumber"),
                    Name(drivers.Values.Single(d => Equal(S(d, "LicenseNumber"), S(x, "OwnerLicenseNumber")))), B(x))).ToArray();
        if (r.ReportId == ReportId.R06)
            return source["AgencyPersonnel"].Where(Visible).Where(x => Contains(S(x, "LastName"), r.LastName))
                .Where(x => Contains(Name(x), r.Search) || Contains(S(x, "PersonnelNumber"), r.Search))
                .OrderBy(x => S(x, "LastName"), TextOrder).ThenBy(x => S(x, "FirstName"), TextOrder).ThenBy(x => S(x, "PersonnelNumber"), TextOrder).ThenBy(x => I(x, "PersonnelID"))
                .Select(x => new PersonnelReportRow(I(x, "PersonnelID"), S(x, "PersonnelNumber"), S(x, "LastName"), S(x, "FirstName"), N(x, "MiddleName"), N(x, "Suffix"), B(x))).ToArray();
        if (r.ReportId is ReportId.R07 or ReportId.R08)
        {
            var filtered = source["Violations"].Where(Visible).Where(x => (Contains(S(x, "ViolationCode"), r.Text) || Contains(S(x, "ViolationName"), r.Text))
                && (Contains(S(x, "ViolationCode"), r.Search) || Contains(S(x, "ViolationName"), r.Search))
                && (r.Category.Length == 0 || Equal(S(x, "Category"), r.Category)) && (r.MinimumFine is null || (decimal)x["FineAmount"] >= r.MinimumFine)
                && (r.MaximumFine is null || (decimal)x["FineAmount"] <= r.MaximumFine));
            var sorted = r.ReportId == ReportId.R08 ? filtered.OrderBy(x => (decimal)x["FineAmount"]).ThenBy(x => S(x, "ViolationName"), TextOrder)
                : filtered.OrderBy(x => S(x, "ViolationName"), TextOrder);
            return sorted.ThenBy(x => S(x, "ViolationCode"), TextOrder).ThenBy(x => I(x, "ViolationID"))
                .Select(x => new ViolationReportRow(I(x, "ViolationID"), S(x, "ViolationCode"), S(x, "ViolationName"), S(x, "ViolationDescription"), S(x, "Category"), (decimal)x["FineAmount"], B(x))).ToArray();
        }
        var tickets = source["Tickets"].Where(x => !B(x, "IsDeleted")).Where(x =>
            (r.FromDate is null || DateOnly.FromDateTime((DateTime)x["ViolationDateTime"]) >= r.FromDate)
            && (r.DriverId is null || I(x, "DriverID") == r.DriverId)
            && (r.ToDate is null || DateOnly.FromDateTime((DateTime)x["ViolationDateTime"]) <= r.ToDate)
            && (r.BarangayId is null || I(x, "GeographicLocationID") == r.BarangayId) && Contains(S(x, "StreetLandmark"), r.Street)).ToDictionary(x => I(x, "TicketID"));
        var vehicles = source["Vehicles"].ToDictionary(x => I(x, "VehicleID"));
        var personnel = source["AgencyPersonnel"].ToDictionary(x => I(x, "PersonnelID"));
        var charges = source["TicketViolations"].Where(x => tickets.ContainsKey(I(x, "TicketID")));
        IOrderedEnumerable<DataRow> order = r.ReportId == ReportId.R10
            ? charges.OrderBy(x => S(geo[I(tickets[I(x, "TicketID")], "GeographicLocationID")], "BarangayName"), TextOrder)
                .ThenBy(x => S(geo[I(tickets[I(x, "TicketID")], "GeographicLocationID")], "BarangayCode"), TextOrder)
                .ThenBy(x => S(tickets[I(x, "TicketID")], "StreetLandmark"), TextOrder).ThenBy(x => (DateTime)tickets[I(x, "TicketID")]["ViolationDateTime"])
            : charges.OrderBy(x => (DateTime)tickets[I(x, "TicketID")]["ViolationDateTime"]);
        return order.ThenBy(x => I(x, "TicketID")).ThenBy(x => I(x, "TicketViolationID")).Select(x =>
        {
            var ticket = tickets[I(x, "TicketID")]; var driver = drivers[I(ticket, "DriverID")]; var encoder = personnel[I(ticket, "EncodedByPersonnelID")];
            return new DriverViolationReportRow(I(x, "TicketViolationID"), I(x, "TicketID"), (DateTime)ticket["ViolationDateTime"], S(ticket, "TicketNumber"), I(x, "ViolationID"),
                S(x, "ViolationNameAtRecording"), (decimal)x["FineAmountAtRecording"], S(geo[I(ticket, "GeographicLocationID")], "BarangayName"), S(ticket, "StreetLandmark"),
                S(driver, "LicenseNumber"), Name(driver), S(vehicles[I(ticket, "VehicleID")], "PlateNumber"), S(encoder, "PersonnelNumber"), Name(encoder));
        }).ToArray();
    }

    internal static async Task RunAsync(Suite suite, string root, bool readOnly)
    {
        await using var app = await OpenAsync("ManilaTMO"); await VerifySchemaAsync(app, root);
        var appBefore = await FingerprintAllAsync(app);
        string photoRoot = new TicketPhotoOptions().Root;
        var originalPhotos = !readOnly && Directory.Exists(photoRoot) ? TicketReadTests.Manifest(photoRoot) : [];
        try
        {
            if (readOnly) await Live(suite, app);
            else
            {
                await using var scratch = await OpenAsync("ManilaTMO_P1A_Verification"); await VerifySchemaAsync(scratch, root);
                await AssertDatabaseAsync(scratch, "ManilaTMO_P1A_Verification");
                var before = await FingerprintAllAsync(scratch); var keys = new Dictionary<string, int>();
                foreach (var (table, key) in Tables)
                { await using var command = new SqlCommand($"SELECT COALESCE(MAX({key}),0) FROM dbo.{table}", scratch); keys[table] = Convert.ToInt32(await command.ExecuteScalarAsync()); }
                try
                {
                    await using var tx = (SqlTransaction)await scratch.BeginTransactionAsync();
                    try { await Scratch(suite, scratch, tx); Require(before.SequenceEqual(await FingerprintAllAsync(scratch, tx, keys))); }
                    finally { if (tx.Connection is not null) await tx.RollbackAsync(); }
                }
                finally { await suite.Check("Scratch rollback preserves every original value in ten tables", async () => Require(before.SequenceEqual(await FingerprintAllAsync(scratch)))); }
            }
        }
        finally
        {
            await suite.Check("All ten application tables preserved", async () => Require(appBefore.SequenceEqual(await FingerprintAllAsync(app))));
            if (!readOnly) await suite.Check("All original photographs preserved through rollback report integration", () =>
                Require(originalPhotos.SequenceEqual(Directory.Exists(photoRoot) ? TicketReadTests.Manifest(photoRoot) : [])));
        }
    }
    internal static async Task<AuthenticatedSession> Actor(SqlConnection c)
    {
        await using var command = new SqlCommand("SELECT TOP(1) u.UserAccountID,p.PersonnelID,p.PersonnelNumber FROM dbo.UserAccounts u JOIN dbo.AgencyPersonnel p ON p.PersonnelID=u.PersonnelID WHERE u.IsActive=1 AND p.IsActive=1 ORDER BY u.UserAccountID", c);
        await using var r = await command.ExecuteReaderAsync(); Require(await r.ReadAsync()); return new(r.GetInt32(0), r.GetInt32(1), r.GetString(2), "Read-only test", "Read-only test");
    }
    private static async Task<ReportSnapshot> Compare(Suite suite, IReportRepository repo, AuthenticatedSession actor, Inventory inventory, ReportRequest request, DateOnly day, bool export = false)
    {
        using var service = new ReportService(repo, PersonnelTests.Session(actor.PersonnelID, actor.UserAccountID), new FileExceptionLogger(Path.Combine(suite.Directory, "logs")),
            () => new DateTimeOffset(day.ToDateTime(new TimeOnly(12, 0)), TimeSpan.FromHours(8)));
        var timer = Stopwatch.StartNew(); var result = await service.LoadAsync(request); timer.Stop(); Require(result.Success && result.Value is not null);
        var snapshot = result.Value!; var expected = Expected(inventory, request, day);
        if (!snapshot.Rows.SequenceEqual(expected)) throw new InvalidOperationException("Independent report inventory mismatch: " + request.ReportId);
        foreach (var row in snapshot.Rows) foreach (var col in snapshot.Columns)
        { var value = col.GetValue(row); Require(value is null ? col.Nullable : col.DataType.IsInstanceOfType(value)); }
        var repeat = await service.LoadAsync(request); Require(repeat.Success && repeat.Value!.Rows.SequenceEqual(snapshot.Rows));
        if (export)
        {
            File.WriteAllText(Path.Combine(suite.Directory, snapshot.Definition.Identifier + "-dataset.json"), JsonSerializer.Serialize(new
            {
                snapshot.Title, snapshot.AppliedFilters, snapshot.FilterDescriptions, snapshot.ReferenceTime, snapshot.LoadedAt,
                snapshot.TotalCount, snapshot.IncludesAllMatchingRows, ElapsedMilliseconds = timer.Elapsed.TotalMilliseconds,
                Columns = snapshot.Columns.Select(c => new { c.Key, c.Header, DataType = c.DataType.Name, c.Nullable, c.Format }),
                Rows = snapshot.Rows.Select(row => snapshot.Columns.Select(c => c.GetValue(row)).ToArray())
            }, new JsonSerializerOptions { WriteIndented = true }));
            Console.WriteLine($"{snapshot.Definition.Identifier}: {snapshot.TotalCount} rows, {timer.Elapsed.TotalMilliseconds:F1} ms; full typed dataset verified.");
        }
        return snapshot;
    }
    private static async Task Live(Suite suite, SqlConnection app)
    {
        var actor = await Actor(app); var inventory = await Inventory.Read(app);
        var repo = new SqlReportRepository(new ConnectionSettingsProvider()); var day = DateOnly.FromDateTime(DateTime.UtcNow.AddHours(8));
        foreach (var id in Enum.GetValues<ReportId>())
            await suite.Check($"R-{(int)id:00} live fields, independent counts/order and complete snapshot", async () =>
            {
                await Compare(suite, repo, actor, inventory, new(id), day, true);
                if (id < ReportId.R09) foreach (var status in new[] { ReportStatusFilter.All, ReportStatusFilter.Inactive })
                    await Compare(suite, repo, actor, inventory, new(id, status), day);
            });
        await suite.Check("Every management search matches independent raw values, literal patterns and negative cases", async () =>
        {
            foreach (var id in Enum.GetValues<ReportId>().Where(id => id < ReportId.R09))
            {
                IEnumerable<string> values = id switch
                {
                    ReportId.R01 or ReportId.R03 => inventory["Drivers"].SelectMany(d => new[] { S(d, "LicenseNumber"), Name(d) }),
                    ReportId.R02 => inventory["GeographicLocations"].Where(g => inventory["Drivers"].Any(d => I(d, "GeographicLocationID") == I(g, "GeographicLocationID"))).Select(g => S(g, "CityMunicipalityName")),
                    ReportId.R04 or ReportId.R05 => inventory["Vehicles"].SelectMany(v => new[] { S(v, "PlateNumber"), S(v, "OwnerLicenseNumber"), Name(inventory["Drivers"].Single(d => Equal(S(d, "LicenseNumber"), S(v, "OwnerLicenseNumber")))) }),
                    ReportId.R06 => inventory["AgencyPersonnel"].SelectMany(p => new[] { S(p, "PersonnelNumber"), Name(p) }),
                    _ => inventory["Violations"].Take(3).SelectMany(v => new[] { S(v, "ViolationCode"), S(v, "ViolationName") })
                };
                foreach (string value in values.Distinct().Concat(new[] { "a", "%", "_", "[", "~", "' OR 1=1--", "NO-MATCH-" + Guid.NewGuid().ToString("N") }))
                    await Compare(suite, repo, actor, inventory, new(id, ReportStatusFilter.All, Search: value), day);
            }
        });
        await suite.Check("Exact driver history across both reports preserves charges, snapshots and inactive references", async () =>
        {
            foreach (var driver in inventory["Drivers"])
                foreach (var id in new[] { ReportId.R09, ReportId.R10 })
                {
                    var request = new ReportRequest(id, DriverId: I(driver, "DriverID"));
                    var snapshot = await Compare(suite, repo, actor, inventory, request, day);
                    Require(snapshot.Rows.Cast<DriverViolationReportRow>().All(r => r.DriverLicenseNumber == S(driver, "LicenseNumber")));
                    await Compare(suite, repo, actor, inventory, request with { FromDate = new(2026, 1, 1), ToDate = new(2026, 12, 31) }, day);
                }
            foreach (var id in new[] { ReportId.R09, ReportId.R10 })
                Require((await Compare(suite, repo, actor, inventory, new(id, DriverId: int.MaxValue), day)).TotalCount == 0);
        });
        await suite.Check("Live actor mismatch cannot read reports or lookups", async () =>
        {
            Require((await repo.LoadAsync(actor with { PersonnelID = int.MaxValue }, new(ReportId.R09), day, default)).Status == ReportLoadStatus.SessionEnded);
            Require((await repo.OptionsAsync(actor with { UserAccountID = int.MaxValue }, ReportLookup.Gender, default)).Status == ReportLoadStatus.SessionEnded);
        });
        await suite.Check("Live filter lookup values match raw source and only Manila barangays", async () =>
        {
            foreach (var (lookup, table, field) in new[] { (ReportLookup.Gender, "Drivers", "Gender"), (ReportLookup.Color, "Vehicles", "VehicleColor"), (ReportLookup.Make, "Vehicles", "VehicleMake"), (ReportLookup.Category, "Violations", "Category") })
            {
                var options = await repo.OptionsAsync(actor, lookup, default); Require(options.Success);
                Require(options.Value!.Select(o => o.Value).SequenceEqual(inventory[table].Select(x => S(x, field)).Distinct(TextOrder).Order(TextOrder)));
            }
            var locations = await repo.OptionsAsync(actor, ReportLookup.ManilaBarangay, default); Require(locations.Success);
            Require(locations.Value!.Select(o => int.Parse(o.Value, CultureInfo.InvariantCulture)).Order().SequenceEqual(inventory["GeographicLocations"].Where(x => S(x, "CityMunicipalityCode") == "1380600000").Select(x => I(x, "GeographicLocationID")).Order()));
        });
        await suite.Check("Actual SQL connection failure is recoverable with safe errors and a fresh retry", async () =>
        {
            string path = Path.Combine(suite.Directory, "failure-settings.json");
            var connection = new SqlConnectionStringBuilder(app.ConnectionString) { InitialCatalog = "ManilaTMO_P6_Missing_" + Guid.NewGuid().ToString("N"), ConnectTimeout = 1, Pooling = false };
            WriteSettings(path, connection.ConnectionString);
            using var service = new ReportService(new ConnectionSettingsProvider(path), PersonnelTests.Session(actor.PersonnelID, actor.UserAccountID), new FileExceptionLogger(Path.Combine(suite.Directory, "failure-logs")));
            var failure = await service.LoadAsync(new(ReportId.R01));
            Require(failure.Status == ReportLoadStatus.TechnicalFailure && !failure.Message.Contains(connection.InitialCatalog) && service.IsCurrent);
            WriteSettings(path, app.ConnectionString);
            Require((await service.LoadAsync(new(ReportId.R01))).Success);
        });
    }

    private static async Task Scratch(Suite suite, SqlConnection c, SqlTransaction tx)
    {
        var fixture = await TicketSqlTests.SeedAsync(c, tx); var viewer = (await SeedContextAsync(c, tx, "P6A")).Actor;
        var repo = new SqlReportRepository(c, tx); var write = new SqlTicketRepository(c, tx); var day = new DateOnly(2026, 12, 6);
        var third = (await new SqlViolationRepository(c, tx).CreateAsync(fixture.Actor,
            new("P6A" + Guid.NewGuid().ToString("N")[..12], "Fictional third charge", "Rollback only", "P6 test category", 9.50m), default))!.Value;
        var sameFine = (await new SqlViolationRepository(c, tx).CreateAsync(fixture.Actor,
            new("P6A" + Guid.NewGuid().ToString("N")[..12], "Fictional third charge", "Separate equal-fine definition", "P6 test category", 9.50m), default))!.Value;
        await using (var ownerCommand = new SqlCommand("SELECT LicenseNumber FROM dbo.Drivers WHERE DriverID=@id", c, tx))
        {
            ownerCommand.Parameters.AddWithValue("@id", fixture.OwnerID);
            string ownerLicense = (string)(await ownerCommand.ExecuteScalarAsync())!;
            Require(await new SqlVehicleRepository(c, tx).CreateAsync(fixture.Actor,
                new("P6V" + Guid.NewGuid().ToString("N")[..12], "Fictional sedan", "Blue", "Fictional", ownerLicense), default) is not null);
        }
        var firstRequest = fixture.Request with { StreetLandmark = "P6 literal%_[~ street", ViolationDateTime = new(2026, 1, 1) };
        var first = (await write.CreateAsync(fixture.Actor, firstRequest, () => true, default)).Receipt!;
        var secondRequest = firstRequest with { TicketNumber = firstRequest.TicketNumber + "B", ViolationDateTime = new(2026, 1, 1, 23, 59, 59),
            Charges = [.. firstRequest.Charges, new(third, "Fictional third charge", 9.50m)] };
        var second = (await write.CreateAsync(fixture.Actor, secondRequest, () => true, default)).Receipt!;
        var deleted = (await write.CreateAsync(fixture.Actor, firstRequest with { TicketNumber = firstRequest.TicketNumber + "C", ViolationDateTime = new(2026, 1, 2) }, () => true, default)).Receipt!;
        async Task Execute(string sql, params (string Name, object Value)[] parameters)
        {
            await using var command = new SqlCommand(sql, c, tx) { CommandTimeout = 30 };
            foreach (var (name, value) in parameters) command.Parameters.AddWithValue(name, value);
            await command.ExecuteNonQueryAsync();
        }
        await Execute("""
            UPDATE dbo.Drivers SET Gender=N'Non-binary',DateOfBirth='2000-02-29' WHERE DriverID=@driver;
            UPDATE dbo.Drivers SET DateOfBirth='2000-12-31' WHERE DriverID=@owner;
            UPDATE dbo.Tickets SET IsDeleted=1,DeletedAt=DATEADD(hour,8,SYSUTCDATETIME()),DeletedByPersonnelID=@viewer WHERE TicketID=@deleted;
            UPDATE dbo.Violations SET ViolationName=N'Changed catalog name',FineAmount=100,IsActive=0 WHERE ViolationID=@violation;
            UPDATE dbo.Violations SET FineAmount=80 WHERE ViolationID=@other;
            """, ("@driver", fixture.Request.DriverID), ("@owner", fixture.OwnerID), ("@viewer", viewer.PersonnelID), ("@deleted", deleted.TicketID),
            ("@violation", fixture.Request.Charges[0].ViolationID), ("@other", fixture.Request.Charges[1].ViolationID));
        var inventory = await Inventory.Read(c, tx);
        foreach (var id in Enum.GetValues<ReportId>())
            await suite.Check($"R-{(int)id:00} rollback fixture fields, row meaning, sorting and statuses", async () =>
            {
                await Compare(suite, repo, viewer, inventory, new(id), day);
                if (id < ReportId.R09) foreach (var status in new[] { ReportStatusFilter.All, ReportStatusFilter.Inactive }) await Compare(suite, repo, viewer, inventory, new(id, status), day);
            });
        await suite.Check("R-01 SQL birthday, leap-day, month and year boundaries with independent expected ages", async () =>
        {
            foreach (var date in new[] { new DateOnly(2024, 2, 28), new(2024, 2, 29), new(2024, 3, 1), new(2025, 2, 28), new(2025, 3, 1), new(2025, 3, 2), new(2025, 12, 30), new(2025, 12, 31), new(2026, 1, 1) })
            {
                var snapshot = await Compare(suite, repo, viewer, inventory, new(ReportId.R01, ReportStatusFilter.All), date);
                var age = snapshot.Rows.Cast<DriverAgeReportRow>().Single(x => x.DriverID == fixture.Request.DriverID).Age;
                Require(age == (date == new DateOnly(2024, 2, 28) ? 23 : date < new DateOnly(2025, 3, 1) ? 24 : 25));
                await Compare(suite, repo, viewer, inventory, new(ReportId.R01, Age: age), date);
            }
        });
        await suite.Check("R-03 through R-08 exact/literal and decimal filters including empty results", async () =>
        {
            foreach (var request in new[] { new ReportRequest(ReportId.R03, Gender: "Non-binary"), new(ReportId.R03, Gender: "absent"),
                new(ReportId.R04, Color: "Blue"), new(ReportId.R04, Color: "' OR 1=1--"), new(ReportId.R05, Make: "Fictional"), new(ReportId.R05, Make: "absent"),
                new(ReportId.R06, LastName: "Only"), new(ReportId.R06, LastName: "%_[~"), new(ReportId.R07, ReportStatusFilter.All, Text: "Changed catalog"),
                new(ReportId.R07, Text: "' OR 1=1--"), new(ReportId.R07, Category: "P6 test category"),
                new(ReportId.R08, ReportStatusFilter.All, MinimumFine: 9.50m, MaximumFine: 100m), new(ReportId.R08, MinimumFine: 9.50m, MaximumFine: 9.50m), new(ReportId.R08, Category: "absent") })
                await Compare(suite, repo, viewer, inventory, request, day);
        });
        await suite.Check("Repeated vehicle makes/colors and equal catalog names/fines keep separate identities", async () =>
        {
            foreach (var id in new[] { ReportId.R04, ReportId.R05 })
            {
                var snapshot = await Compare(suite, repo, viewer, inventory, new(id), day);
                Require(snapshot.Rows.Cast<VehicleReportRow>().Count(x => x.Color == "Blue" && x.Make == "Fictional") >= 2);
            }
            var fines = (await Compare(suite, repo, viewer, inventory, new(ReportId.R08, Category: "P6 test category"), day)).Rows.Cast<ViolationReportRow>().ToArray();
            Require(fines.Length == 2 && fines.All(x => x.FineAmount == 9.50m) && fines.Select(x => x.ViolationID).Order().SequenceEqual(new[] { third, sameFine }.Order()));
        });
        await suite.Check("R-09/R-10 two plus three charges, recorded names/fines and inclusive incident dates", async () =>
        {
            foreach (var id in new[] { ReportId.R09, ReportId.R10 })
            {
                var snapshot = await Compare(suite, repo, viewer, inventory, new(id, FromDate: new(2026, 1, 1), ToDate: new(2026, 1, 1)), day);
                var rows = snapshot.Rows.Cast<DriverViolationReportRow>().Where(x => x.TicketID == first.TicketID || x.TicketID == second.TicketID).ToArray();
                Require(rows.Length == 5 && rows.Count(x => x.TicketID == first.TicketID) == 2 && rows.Count(x => x.TicketID == second.TicketID) == 3);
                Require(rows.Where(x => x.ViolationID == fixture.Request.Charges[0].ViolationID).All(x => x.RecordedFine == 12.34m && x.RecordedName == "Fictional first charge"));
                Require(!snapshot.Rows.Cast<DriverViolationReportRow>().Any(x => x.TicketID == deleted.TicketID));
                await ReportIntegrationTests.FixtureGridPdf(suite, snapshot, id + "-two-and-three-charges");
                await Compare(suite, repo, viewer, inventory, new(id, FromDate: DateOnly.MaxValue, ToDate: DateOnly.MaxValue), day);
                DateOnly encodedDay = DateOnly.FromDateTime((DateTime)inventory["Tickets"].Single(x => I(x, "TicketID") == first.TicketID)["EncodedAt"]);
                var encoded = await Compare(suite, repo, viewer, inventory, new(id, FromDate: encodedDay, ToDate: encodedDay), day);
                Require(!encoded.Rows.Cast<DriverViolationReportRow>().Any(x => x.TicketID == first.TicketID));
            }
            await Compare(suite, repo, viewer, inventory, new(ReportId.R10, BarangayId: firstRequest.GeographicLocationID, Street: "%_[~"), day);
            await Compare(suite, repo, viewer, inventory, new(ReportId.R10, Street: "' OR 1=1--"), day);
            int outside = I(inventory["GeographicLocations"].First(x => S(x, "CityMunicipalityCode") != "1380600000"), "GeographicLocationID");
            Require((await repo.LoadAsync(viewer, new(ReportId.R10, BarangayId: outside), day, default)).Status == ReportLoadStatus.ValidationFailure);
        });
        await suite.Check("Inactive historical driver, owner, vehicle, enforcer and original encoder remain visible", async () =>
        {
            await Execute("UPDATE dbo.Drivers SET IsActive=0 WHERE DriverID IN(@driver,@owner); UPDATE dbo.Vehicles SET IsActive=0 WHERE VehicleID=@vehicle; UPDATE dbo.TrafficEnforcers SET IsActive=0 WHERE TrafficEnforcerID=@enforcer; UPDATE dbo.AgencyPersonnel SET IsActive=0 WHERE PersonnelID=@encoder;",
                ("@driver", fixture.Request.DriverID), ("@owner", fixture.OwnerID), ("@vehicle", fixture.Request.VehicleID), ("@enforcer", fixture.Request.TrafficEnforcerID), ("@encoder", fixture.Actor.PersonnelID));
            var changed = await Inventory.Read(c, tx);
            foreach (var id in new[] { ReportId.R09, ReportId.R10 })
            {
                var snapshot = await Compare(suite, repo, viewer, changed, new(id), day);
                Require(snapshot.Rows.Cast<DriverViolationReportRow>().Count(x => x.TicketID == first.TicketID || x.TicketID == second.TicketID) == 5);
                Require(snapshot.Rows.Cast<DriverViolationReportRow>().Where(x => x.TicketID == first.TicketID).All(x => x.EncoderPersonnelNumber == fixture.Actor.PersonnelNumber));
            }
            foreach (var id in new[] { ReportId.R01, ReportId.R02, ReportId.R03, ReportId.R04, ReportId.R05, ReportId.R06 })
                foreach (var status in Enum.GetValues<ReportStatusFilter>()) await Compare(suite, repo, viewer, changed, new(id, status), day);
            Require((await repo.LoadAsync(fixture.Actor, new(ReportId.R09), day, default)).Status == ReportLoadStatus.SessionEnded);
        });
        await suite.Check("P6-D inactive historical references and original encoder survive grid/PDF; catalog changes cannot alter an open preview or refreshed charge report", async () =>
        {
            foreach (var id in new[] { ReportId.R09, ReportId.R10 })
            {
                var inventoryBefore = await Inventory.Read(c, tx);
                var snapshot = await Compare(suite, repo, viewer, inventoryBefore, new(id), day);
                var charges = snapshot.Rows.Cast<DriverViolationReportRow>().Where(r => r.TicketID == first.TicketID || r.TicketID == second.TicketID).ToArray();
                Require(charges.Length == 5 && charges.All(r => r.EncoderPersonnelNumber == fixture.Actor.PersonnelNumber));
                await ReportIntegrationTests.FixtureGridPdf(suite, snapshot, id + "-inactive-and-frozen", async () =>
                {
                    await Execute("UPDATE dbo.Violations SET FineAmount=@fine,ViolationName=@name WHERE ViolationID=@id",
                        ("@fine", id == ReportId.R09 ? 777.77m : 999.99m), ("@name", "P6-D changed during preview " + id), ("@id", fixture.Request.Charges[0].ViolationID));
                    var refreshed = await Compare(suite, repo, viewer, await Inventory.Read(c, tx), new(id), day);
                    Require(refreshed.Rows.SequenceEqual(snapshot.Rows));
                    Require(refreshed.Rows.Cast<DriverViolationReportRow>().Where(r => r.ViolationID == fixture.Request.Charges[0].ViolationID)
                        .All(r => r.RecordedFine == 12.34m && r.RecordedName == "Fictional first charge"));
                });
            }
        });
        await suite.Check("Vehicle report retains active vehicle with inactive owner without ticket multiplication", async () =>
        {
            await Execute("UPDATE dbo.Vehicles SET IsActive=1 WHERE VehicleID=@vehicle", ("@vehicle", fixture.Request.VehicleID));
            var changed = await Inventory.Read(c, tx);
            var snapshot = await Compare(suite, repo, viewer, changed, new(ReportId.R04), day);
            Require(snapshot.Rows.Cast<VehicleReportRow>().Count(x => x.VehicleID == fixture.Request.VehicleID) == 1);
        });
        await suite.Check("R-02 residential municipality grouping spans barangays and distinguishes same-named cities", async () =>
        {
            var geographies = inventory["GeographicLocations"];
            var duplicates = geographies.GroupBy(x => S(x, "CityMunicipalityName")).First(g => g.Select(x => S(x, "CityMunicipalityCode")).Distinct().Count() > 1)
                .GroupBy(x => S(x, "CityMunicipalityCode")).Take(2).Select(g => g.First()).ToArray();
            await Execute("UPDATE dbo.Drivers SET GeographicLocationID=@geo,IsActive=1 WHERE DriverID=@driver; UPDATE dbo.Drivers SET GeographicLocationID=@other,IsActive=1 WHERE DriverID=@owner",
                ("@geo", I(duplicates[0], "GeographicLocationID")), ("@other", I(duplicates[1], "GeographicLocationID")), ("@driver", fixture.Request.DriverID), ("@owner", fixture.OwnerID));
            var changed = await Inventory.Read(c, tx); var snapshot = await Compare(suite, repo, viewer, changed, new(ReportId.R02), day);
            Require(snapshot.Rows.Cast<MunicipalityReportRow>().Count(x => x.City == S(duplicates[0], "CityMunicipalityName")) >= 2);
            var sameCity = geographies.First(x => S(x, "CityMunicipalityCode") == S(duplicates[0], "CityMunicipalityCode") && I(x, "GeographicLocationID") != I(duplicates[0], "GeographicLocationID"));
            await Execute("UPDATE dbo.Drivers SET GeographicLocationID=@geo WHERE DriverID=@owner", ("@geo", I(sameCity, "GeographicLocationID")), ("@owner", fixture.OwnerID));
            changed = await Inventory.Read(c, tx); snapshot = await Compare(suite, repo, viewer, changed, new(ReportId.R02), day);
            Require(snapshot.Rows.Cast<MunicipalityReportRow>().Count(x => x.CityCode == S(sameCity, "CityMunicipalityCode")) == 1);
        });
        await suite.Check("Full snapshots exceed 50 rows, retain independent values, and remain frozen after catalog changes", async () =>
        {
            // New fixtures only; 1,000 new tickets and 2,000 new charge rows, inside the outer rollback.
            await Execute("""
                DECLARE @i int=0;
                WHILE @i<1000 BEGIN
                    INSERT dbo.Tickets(TicketNumber,DriverID,VehicleID,TrafficEnforcerID,EncodedByPersonnelID,ViolationDateTime,GeographicLocationID,StreetLandmark)
                    SELECT CONCAT(@prefix,@i),DriverID,VehicleID,TrafficEnforcerID,EncodedByPersonnelID,ViolationDateTime,GeographicLocationID,StreetLandmark FROM dbo.Tickets WHERE TicketID=@source;
                    DECLARE @new int=CONVERT(int,SCOPE_IDENTITY());
                    INSERT dbo.TicketViolations(TicketID,ViolationID,ViolationNameAtRecording,FineAmountAtRecording)
                    SELECT @new,ViolationID,ViolationNameAtRecording,FineAmountAtRecording FROM dbo.TicketViolations WHERE TicketID=@source;
                    SET @i+=1;
                END;
                """, ("@prefix", "P6S" + Guid.NewGuid().ToString("N")[..20]), ("@source", first.TicketID));
            var changed = await Inventory.Read(c, tx);
            foreach (var id in new[] { ReportId.R09, ReportId.R10 })
            {
                var snapshot = await Compare(suite, repo, viewer, changed, new(id), day, true);
                Require(snapshot.TotalCount >= 2005 && snapshot.TotalCount == snapshot.Rows.Count);
                var originalRows = snapshot.Rows.ToArray();
                await Execute("UPDATE dbo.Violations SET FineAmount=888.88 WHERE ViolationID=@id", ("@id", third));
                Require(snapshot.Rows.SequenceEqual(originalRows));
            }
        });
        await suite.Check("Inactive current account rejects report and lookup without exposing data", async () =>
        {
            await Execute("UPDATE dbo.UserAccounts SET IsActive=0 WHERE UserAccountID=@id", ("@id", viewer.UserAccountID));
            Require((await repo.LoadAsync(viewer, new(ReportId.R01), day, default)).Status == ReportLoadStatus.SessionEnded);
            Require((await repo.OptionsAsync(viewer, ReportLookup.Category, default)).Status == ReportLoadStatus.SessionEnded);
        });
    }
}

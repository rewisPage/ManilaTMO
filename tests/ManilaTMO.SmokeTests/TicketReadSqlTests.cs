using System.Data;
using System.Diagnostics;
using ManilaTMO.WinForms.Configuration;
using ManilaTMO.WinForms.Data;
using ManilaTMO.WinForms.Forms;
using ManilaTMO.WinForms.Infrastructure;
using ManilaTMO.WinForms.Models;
using ManilaTMO.WinForms.Services;
using Microsoft.Data.SqlClient;
using static ManilaTMO.SmokeTests.AuthenticationTests;
using static ManilaTMO.SmokeTests.AuthenticationSqlTests;
using static ManilaTMO.SmokeTests.DriverSqlTests;
using static ManilaTMO.SmokeTests.TicketUiTests;

namespace ManilaTMO.SmokeTests;

internal static class TicketReadSqlTests
{
    internal static async Task RunAsync(Suite suite, string root, bool readOnly)
    {
        await using var app = await OpenAsync("ManilaTMO"); await VerifySchemaAsync(app, root);
        var appBefore = await FingerprintAllAsync(app);
        try
        {
            if (readOnly) await ReadOnly(suite, app);
            else
            {
                await using var scratch = await OpenAsync("ManilaTMO_P1A_Verification"); await VerifySchemaAsync(scratch, root);
                var before = await FingerprintAllAsync(scratch); var keys = new Dictionary<string, int>();
                foreach (var (table, key) in Tables)
                {
                    await using var cmd = new SqlCommand($"SELECT COALESCE(MAX({key}),0) FROM dbo.{table};", scratch);
                    keys[table] = Convert.ToInt32(await cmd.ExecuteScalarAsync());
                }
                await AssertDatabaseAsync(scratch, "ManilaTMO_P1A_Verification");
                await using (var tx = (SqlTransaction)await scratch.BeginTransactionAsync())
                {
                    try
                    {
                        await Scratch(suite, scratch, tx);
                        // A failed preservation assertion aborts the harness; never reset data.
                        Require(before.SequenceEqual(await FingerprintAllAsync(scratch, tx, keys)));
                    }
                    finally { if (tx.Connection is not null) await tx.RollbackAsync(); }
                }
                await suite.Check("Scratch rollback preserves every original value in ten tables", async () =>
                    Require(before.SequenceEqual(await FingerprintAllAsync(scratch))));
            }
        }
        finally { await suite.Check("All ten application tables remain unchanged", async () => Require(appBefore.SequenceEqual(await FingerprintAllAsync(app)))); }
    }
    private static async Task<AuthenticatedSession> Actor(SqlConnection c)
    {
        await using var cmd = new SqlCommand("SELECT TOP(1) u.UserAccountID,p.PersonnelID,p.PersonnelNumber FROM dbo.UserAccounts u JOIN dbo.AgencyPersonnel p ON p.PersonnelID=u.PersonnelID WHERE u.IsActive=1 AND p.IsActive=1 ORDER BY u.UserAccountID;", c);
        await using var r = await cmd.ExecuteReaderAsync(); Require(await r.ReadAsync());
        return new(r.GetInt32(0), r.GetInt32(1), r.GetString(2), "Read-only test identity", "Read-only test identity");
    }
    private static async Task ReadOnly(Suite suite, SqlConnection app)
    {
        var actor = await Actor(app); var settings = new ConnectionSettingsProvider(); var repo = new SqlTicketReadRepository(settings);
        var rows = new List<TicketListRow>();
        await suite.Check("Live SQL list pages contain one row per non-deleted ticket", async () =>
        {
            long page = 1, pages;
            do
            {
                var result = await repo.SearchAsync(actor, new(Page: page), default); Require(result.Success);
                rows.AddRange(result.Value!.Rows); pages = result.Value.Pages; page++;
            } while (page <= pages);
            await using var cmd = new SqlCommand("SELECT COUNT_BIG(*) FROM dbo.Tickets WHERE IsDeleted=0;", app);
            Require(rows.Count == (long)(await cmd.ExecuteScalarAsync())! && rows.Select(r => r.TicketID).Distinct().Count() == rows.Count);
        });
        await suite.Check("Actual required searches and SQL snapshots match existing records", async () =>
        {
            foreach (var row in rows)
            {
                var detail = (await repo.GetDetailsAsync(actor, row.TicketID, default)).Value!;
                await using var cmd = new SqlCommand("SELECT tv.ViolationID,tv.ViolationNameAtRecording,tv.FineAmountAtRecording FROM dbo.TicketViolations tv WHERE TicketID=@id ORDER BY TicketViolationID; SELECT g.BarangayName,t.StreetLandmark FROM dbo.Tickets t JOIN dbo.GeographicLocations g ON g.GeographicLocationID=t.GeographicLocationID WHERE t.TicketID=@id;", app);
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = row.TicketID;
                var expected = new List<(int ID, string Name, decimal Fine)>(); string barangay, street;
                await using (var r = await cmd.ExecuteReaderAsync())
                {
                    while (await r.ReadAsync()) expected.Add((r.GetInt32(0), r.GetString(1), r.GetDecimal(2)));
                    await r.NextResultAsync(); Require(await r.ReadAsync()); barangay = r.GetString(0); street = r.GetString(1);
                }
                Require(expected.SequenceEqual(detail.Charges.Select(c => (c.ViolationID, c.ViolationNameAtRecording, c.FineAmountAtRecording))));
                Require(detail.TotalFine == row.TotalRecordedFine && detail.Charges.Count == row.ChargeCount);
                foreach (var search in new[] { new TicketSearch(row.TicketNumber), new(IncidentDate: row.ViolationDateTime.Date), new(Location: barangay), new(Location: street) }
                    .Concat(expected.Select(e => new TicketSearch(ViolationID: e.ID)))
                    .Concat(expected.Select(e => new TicketSearch(row.TicketNumber, e.ID, row.ViolationDateTime.Date, street))))
                {
                    var found = await repo.SearchAsync(actor, search, default); Require(found.Success && found.Value!.Rows.Count(r => r.TicketID == row.TicketID) == 1);
                }
                if (row.EncodedAt.Date != row.ViolationDateTime.Date)
                    Require((await repo.SearchAsync(actor, new(row.TicketNumber, IncidentDate: row.EncodedAt.Date), default)).Value!.Total == 0);
            }
        });
        await suite.Check("Live forms bind actual populated ticket and charge cells", async () =>
        {
            await InUiAsync(async () =>
            {
                var session = PersonnelTests.Session(actor.PersonnelID, actor.UserAccountID);
                TicketReadService Service() => new(settings, session, new FileExceptionLogger(Path.Combine(suite.Directory, "logs")));
                using var list = new TicketsForm(Service(), Service); list.Show(); await TicketReadUiTests.Loaded(list);
                var grid = C<DataGridView>(list, "grid"); Require(grid.Rows.Count == Math.Min(50, rows.Count));
                if (rows.Count > 0)
                {
                    Require((string)grid.Rows[0].Cells[0].Value == rows[0].TicketNumber && (decimal)grid.Rows[0].Cells[8].Value == rows[0].TotalRecordedFine);
                    using var detail = new TicketDetailsForm(Service(), rows[0].TicketID); detail.Show();
                    await Until(() => C<Label>(detail, "totalLabel").Text.Length > 0);
                    Require(C<DataGridView>(detail, "chargesGrid").Rows.Count == rows[0].ChargeCount);
                }
                session.Clear(); await Until(() => list.IsDisposed);
            });
        });
        await suite.Check("Existing finalized media is read-only and stored references are retained", async () =>
        {
            string root = new TicketPhotoOptions().Root; var before = Directory.Exists(root) ? TicketReadTests.Manifest(root) : [];
            using var service = new TicketReadService(settings, PersonnelTests.Session(actor.PersonnelID, actor.UserAccountID), new FileExceptionLogger(Path.Combine(suite.Directory, "logs")));
            foreach (var row in rows)
            {
                var reference = await repo.GetPhotoReferenceAsync(actor, row.TicketID, default);
                var photo = await service.GetPhotoAsync(row.TicketID); Require(photo.Success);
                if (reference.Value!.RelativePath is null) Require(photo.Value!.Availability == TicketPhotoAvailability.None);
                else
                {
                    Require(photo.Value!.Availability == TicketPhotoAvailability.Available);
                    Console.WriteLine($"Read-only finalized photo: ticket ID {row.TicketID}, {photo.Value.Selection!.Width} x {photo.Value.Selection.Height}.");
                }
            }
            Require(before.SequenceEqual(Directory.Exists(root) ? TicketReadTests.Manifest(root) : []));
        });
        await suite.Check("SQL guard rejects mismatched actor without exposing tickets", async () =>
            Require((await repo.SearchAsync(actor with { PersonnelID = int.MaxValue }, new(), default)).Status == TicketReadStatus.SessionEnded));
    }
    private static async Task Scratch(Suite suite, SqlConnection c, SqlTransaction tx)
    {
        var fixture = await TicketSqlTests.SeedAsync(c, tx); var actor = fixture.Actor;
        var second = await SeedContextAsync(c, tx, "P5A"); var viewer = second.Actor;
        var request = fixture.Request with { StreetLandmark = "Literal%_[~ " + Guid.NewGuid().ToString("N"), ViolationDateTime = new(2026, 1, 2, 23, 59, 59) };
        var write = new SqlTicketRepository(c, tx);
        var save = await write.CreateAsync(actor, request, () => true, default);
        Require(save.Status == TicketSaveStatus.StagedForVerification); int id = save.Receipt!.TicketID;
        var repo = new SqlTicketReadRepository(c, tx);
        async Task<TicketPage> Search(TicketSearch s) { var r = await repo.SearchAsync(viewer, s, default); Require(r.Success); return r.Value!; }
        async Task Execute(string sql)
        {
            await using var cmd = new SqlCommand(sql, c, tx) { CommandTimeout = 30 };
            cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
            cmd.Parameters.Add("@driver", SqlDbType.Int).Value = request.DriverID;
            cmd.Parameters.Add("@owner", SqlDbType.Int).Value = fixture.OwnerID;
            cmd.Parameters.Add("@vehicle", SqlDbType.Int).Value = request.VehicleID;
            cmd.Parameters.Add("@enforcer", SqlDbType.Int).Value = request.TrafficEnforcerID;
            cmd.Parameters.Add("@person", SqlDbType.Int).Value = actor.PersonnelID;
            cmd.Parameters.Add("@account", SqlDbType.Int).Value = viewer.UserAccountID;
            cmd.Parameters.Add("@first", SqlDbType.Int).Value = request.Charges[0].ViolationID;
            cmd.Parameters.Add("@second", SqlDbType.Int).Value = request.Charges[1].ViolationID;
            await cmd.ExecuteNonQueryAsync();
        }
        await suite.Check("Required exact number, charged ID, incident date, literal location and combined SQL searches", async () =>
        {
            foreach (var s in new[] { new TicketSearch(request.TicketNumber), new(ViolationID: request.Charges[0].ViolationID),
                new(IncidentDate: request.ViolationDateTime.Date, Location: request.StreetLandmark), new(Location: request.StreetLandmark),
                new(request.TicketNumber, request.Charges[1].ViolationID, request.ViolationDateTime.Date, request.StreetLandmark) })
            { var page = await Search(s); Require(page.Rows.Count(r => r.TicketID == id) == 1 && page.Rows.Single(r => r.TicketID == id).TotalRecordedFine == 69.12m); }
            Require((await Search(new(request.TicketNumber + "' OR 1=1--"))).Total == 0);
            Require((await Search(new(request.TicketNumber, IncidentDate: DateTime.MaxValue.Date))).Total == 0);
        });
        await suite.Check("Every charge and independent driver/owner map correctly", async () =>
        {
            var d = (await repo.GetDetailsAsync(viewer, id, default)).Value!;
            Require(d.Charges.Select(x => x.ViolationID).SequenceEqual(request.Charges.Select(x => x.ViolationID)));
            Require(d.Charges.Count == 2 && d.TotalFine == 69.12m && d.Header.LicenseNumber != d.OwnerLicenseNumber);
            Require(d.EncoderPersonnelID == actor.PersonnelID && d.PlateConfiscated && !d.Towed && d.Impounded);
        });
        await suite.Check("Full-day boundaries use incident time, not encoding date", async () =>
        {
            var midnight = await write.CreateAsync(actor, request with { TicketNumber = request.TicketNumber + "M", ViolationDateTime = new(2026, 1, 2) }, () => true, default);
            var next = await write.CreateAsync(actor, request with { TicketNumber = request.TicketNumber + "N", ViolationDateTime = new(2026, 1, 3) }, () => true, default);
            Require(midnight.Receipt is not null && next.Receipt is not null);
            var page = await Search(new(IncidentDate: new(2026, 1, 2), Location: request.StreetLandmark));
            Require(page.Total == 2 && page.Rows.All(r => r.TicketID != next.Receipt!.TicketID));
        });
        await suite.Check("Inactive historical references and repriced catalog preserve all snapshots", async () =>
        {
            await Execute("UPDATE dbo.Drivers SET IsActive=0 WHERE DriverID IN(@driver,@owner); UPDATE dbo.Vehicles SET IsActive=0 WHERE VehicleID=@vehicle; UPDATE dbo.TrafficEnforcers SET IsActive=0 WHERE TrafficEnforcerID=@enforcer; UPDATE dbo.AgencyPersonnel SET IsActive=0 WHERE PersonnelID=@person; UPDATE dbo.Violations SET IsActive=0,ViolationName=N'Changed catalog',FineAmount=999 WHERE ViolationID IN(@first,@second);");
            var d = (await repo.GetDetailsAsync(viewer, id, default)).Value!;
            Require(d.TotalFine == 69.12m && d.Charges.All(ch => ch.ViolationNameAtRecording != "Changed catalog" && !ch.IsActive));
            Require((await Search(new(request.TicketNumber, request.Charges[0].ViolationID))).Total == 1);
        });
        await suite.Check("Equal recorded fines are counted twice, never SUM DISTINCT", async () =>
        {
            await Execute("UPDATE dbo.TicketViolations SET FineAmountAtRecording=12.34 WHERE TicketID=@id;");
            Require((await Search(new(request.TicketNumber, request.Charges[0].ViolationID))).Rows.Single().TotalRecordedFine == 24.68m);
            Require((await repo.GetDetailsAsync(viewer, id, default)).Value!.TotalFine == 24.68m);
        });
        await suite.Check("Cross-personnel SQL photo viewing reads only the final file", async () =>
        {
            string relative = Guid.NewGuid().ToString("N") + ".png"; string photoRoot = Path.Combine(suite.Directory, "scratch-photos");
            PhotoTests.FixtureImage(photoRoot, relative);
            await using var cmd = new SqlCommand("UPDATE dbo.Tickets SET PhotoRelativePath=@path WHERE TicketID=@id;", c, tx);
            cmd.Parameters.Add("@path", SqlDbType.NVarChar, 500).Value = relative; cmd.Parameters.Add("@id", SqlDbType.Int).Value = id; await cmd.ExecuteNonQueryAsync();
            var before = TicketReadTests.Manifest(photoRoot);
            using var service = new TicketReadService(repo, PhotoTests.Store(photoRoot), PersonnelTests.Session(viewer.PersonnelID, viewer.UserAccountID), new FileExceptionLogger(Path.Combine(suite.Directory, "logs")));
            var result = await service.GetPhotoAsync(id);
            Require(result.Success && result.Value!.Availability == TicketPhotoAvailability.Available && TicketReadTests.Manifest(photoRoot).SequenceEqual(before));
        });
        await suite.Check("Soft-deleted tickets disappear from search, direct details and media reference while history remains", async () =>
        {
            await Execute("UPDATE dbo.Tickets SET IsDeleted=1,DeletedAt=EncodedAt,DeletedByPersonnelID=EncodedByPersonnelID WHERE TicketID=@id;");
            Require((await Search(new(request.TicketNumber))).Total == 0);
            Require((await repo.GetDetailsAsync(viewer, id, default)).Status == TicketReadStatus.NotFound);
            Require((await repo.GetPhotoReferenceAsync(viewer, id, default)).Status == TicketReadStatus.NotFound);
            Require(await TicketSqlTests.ScalarAsync(c, tx, "SELECT COUNT(*) FROM dbo.TicketViolations tv JOIN dbo.Tickets t ON t.TicketID=tv.TicketID WHERE t.TicketID=@id AND t.IsDeleted=1 AND t.PhotoRelativePath IS NOT NULL;", id) == 2);
        });
        await suite.Check("SQL paging handles 0, 1, 50, 51 and 1000 rows, stable ties and page shrink", async () =>
        {
            string tag = "P5PAGE" + Guid.NewGuid().ToString("N")[..12];
            Require((await Search(new(Location: tag))).Total == 0);
            int inserted = 0;
            foreach (int count in new[] { 1, 49, 1, 949 })
            {
                await using var cmd = new SqlCommand("""
                    DECLARE @created TABLE(ID int);
                    INSERT dbo.Tickets(TicketNumber,DriverID,VehicleID,TrafficEnforcerID,EncodedByPersonnelID,ViolationDateTime,GeographicLocationID,StreetLandmark)
                    OUTPUT inserted.TicketID INTO @created
                    SELECT CONCAT(@tag,'-',@base,'-',n.n),t.DriverID,t.VehicleID,t.TrafficEnforcerID,t.EncodedByPersonnelID,'2026-01-01',t.GeographicLocationID,@tag
                    FROM dbo.Tickets t CROSS JOIN (SELECT TOP(@count) ROW_NUMBER() OVER(ORDER BY object_id) n FROM sys.all_objects) n WHERE t.TicketID=@id;
                    INSERT dbo.TicketViolations(TicketID,ViolationID,ViolationNameAtRecording,FineAmountAtRecording)
                    SELECT x.ID,tv.ViolationID,tv.ViolationNameAtRecording,tv.FineAmountAtRecording FROM @created x CROSS JOIN dbo.TicketViolations tv WHERE tv.TicketID=@id;
                    """, c, tx) { CommandTimeout = 30 };
                cmd.Parameters.Add("@tag", SqlDbType.VarChar, 30).Value = tag; cmd.Parameters.Add("@base", SqlDbType.Int).Value = inserted;
                cmd.Parameters.Add("@count", SqlDbType.Int).Value = count; cmd.Parameters.Add("@id", SqlDbType.Int).Value = id; await cmd.ExecuteNonQueryAsync();
                inserted += count; long expected = inserted;
                var page = await Search(new(Location: tag)); Require(page.Total == expected && page.Rows.Count == Math.Min(50, expected));
            }
            var watch = Stopwatch.StartNew(); var ids = new List<int>();
            for (int p = 1; p <= 20; p++) ids.AddRange((await Search(new(Location: tag, Page: p))).Rows.Select(r => r.TicketID));
            watch.Stop(); Require(ids.Count == 1000 && ids.Distinct().Count() == 1000 && ids.SequenceEqual(ids.OrderDescending()));
            Console.WriteLine($"1000-row paging: 20 queries completed in {watch.ElapsedMilliseconds} ms.");
            Require((await Search(new(Location: tag, Page: long.MaxValue))).Page == 20);
            await using var shrink = new SqlCommand("UPDATE dbo.Tickets SET IsDeleted=1,DeletedAt=EncodedAt,DeletedByPersonnelID=EncodedByPersonnelID WHERE StreetLandmark=@tag AND TicketID<>(SELECT MIN(TicketID) FROM dbo.Tickets WHERE StreetLandmark=@tag);", c, tx);
            shrink.Parameters.Add("@tag", SqlDbType.NVarChar, 200).Value = tag; await shrink.ExecuteNonQueryAsync();
            var last = await Search(new(Location: tag, Page: 20)); Require(last.Page == 1 && last.Total == 1 && last.Rows.Count == 1);
        });
        await suite.Check("Inactive current account is rejected even while historic encoder is permitted", async () =>
        {
            await Execute("UPDATE dbo.UserAccounts SET IsActive=0 WHERE UserAccountID=@account;");
            Require((await repo.SearchAsync(viewer, new(), default)).Status == TicketReadStatus.SessionEnded);
            Require((await repo.GetDetailsAsync(viewer, id, default)).Status == TicketReadStatus.SessionEnded);
            Require((await repo.GetPhotoReferenceAsync(viewer, id, default)).Status == TicketReadStatus.SessionEnded);
        });
    }
}

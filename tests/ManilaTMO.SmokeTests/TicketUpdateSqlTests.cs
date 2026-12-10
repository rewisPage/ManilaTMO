using System.Data;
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

internal static class TicketUpdateSqlTests
{
    private static Task<int> Exec(SqlConnection c, SqlTransaction tx, string sql, int id)
        => TicketSqlTests.ScalarAsync(c, tx, sql + "; SELECT 1;", id);
    internal static async Task RunAsync(Suite suite, string root, bool readOnly)
    {
        await using var app = await OpenAsync("ManilaTMO"); await VerifySchemaAsync(app, root);
        var appBefore = await FingerprintAllAsync(app);
        string mediaRoot = new TicketPhotoOptions().Root;
        var mediaBefore = Directory.Exists(mediaRoot) ? TicketReadTests.Manifest(mediaRoot) : [];
        try
        {
            if (readOnly) { await ReadOnly(suite, app); return; }
            await using var scratch = await OpenAsync("ManilaTMO_P1A_Verification"); await VerifySchemaAsync(scratch, root);
            var before = await FingerprintAllAsync(scratch); var keys = new Dictionary<string, int>();
            foreach (var (table, key) in Tables)
            {
                await using var cmd = new SqlCommand($"SELECT COALESCE(MAX({key}),0) FROM dbo.{table};", scratch);
                keys[table] = Convert.ToInt32(await cmd.ExecuteScalarAsync());
            }
            async Task Case(string name, Func<SqlConnection, SqlTransaction, TicketSqlTests.Fixture, TicketEditSnapshot, SqlTicketUpdateRepository, Task> action)
            {
                await suite.Check(name, async () =>
                {
                    await AssertDatabaseAsync(scratch, "ManilaTMO_P1A_Verification");
                    await using var tx = (SqlTransaction)await scratch.BeginTransactionAsync();
                    try
                    {
                        var f = await TicketSqlTests.SeedAsync(scratch, tx);
                        var created = await new SqlTicketRepository(scratch, tx).CreateAsync(f.Actor, f.Request, () => true, default);
                        Require(created.Status == TicketSaveStatus.StagedForVerification);
                        var repo = new SqlTicketUpdateRepository(scratch, tx);
                        var loaded = await repo.LoadAsync(f.Actor, created.Receipt!.TicketID, default);
                        Require(loaded.Status == TicketUpdateStatus.Success);
                        await action(scratch, tx, f, loaded.Snapshot!, repo);
                        Require(before.SequenceEqual(await FingerprintAllAsync(scratch, tx, keys)));
                    }
                    finally { if (tx.Connection is not null) await tx.RollbackAsync(); }
                });
            }
            await Case("SQL remarks update preserves metadata and every retained charge row", async (_, _, f, o, repo) =>
            {
                var r = TicketUpdateRequest.From(o); r = r with { Fields = r.Fields with { Remarks = "Changed remarks" } };
                var saved = await repo.UpdateAsync(f.Actor, o, r, () => true, default);
                Require(saved.Status == TicketUpdateStatus.StagedForVerification && saved.Snapshot!.IsVerificationOnly);
                Require(saved.Snapshot!.Header == o.Header with { Fields = r.Fields, UpdatedAt = saved.Snapshot.Header.UpdatedAt }
                    && saved.Snapshot.Header.UpdatedAt is not null && saved.Snapshot.Charges.SequenceEqual(o.Charges));
            });
            await Case("SQL flags, incident and active driver/vehicle/enforcer replacements", async (c, tx, f, o, repo) =>
            {
                var replacement = await TicketSqlTests.SeedAsync(c, tx);
                int otherBarangay = await TicketSqlTests.ScalarAsync(c, tx, "SELECT TOP(1) GeographicLocationID FROM dbo.GeographicLocations WHERE CityMunicipalityCode='1380600000' AND GeographicLocationID<>@id ORDER BY GeographicLocationID;", o.Header.Fields.GeographicLocationID);
                var r = TicketUpdateRequest.From(o); r = r with { Fields = r.Fields with
                { DriverID = replacement.Request.DriverID, VehicleID = replacement.Request.VehicleID, TrafficEnforcerID = replacement.Request.TrafficEnforcerID,
                    ViolationDateTime = new(2026, 2, 2, 12, 30, 0), GeographicLocationID = otherBarangay,
                    StreetLandmark = "Another fictional street", PlateConfiscated = false, Towed = true, Impounded = false } };
                var saved = await repo.UpdateAsync(f.Actor, o, r, () => true, default);
                Require(saved.Status == TicketUpdateStatus.StagedForVerification && saved.Snapshot!.Header.Fields == r.Fields);
            });
            await Case("SQL unchanged inactive references and repriced charges remain legal", async (c, tx, f, o, repo) =>
            {
                await Exec(c, tx, "UPDATE dbo.Drivers SET IsActive=0 WHERE DriverID=@id", o.Header.Fields.DriverID);
                await Exec(c, tx, "UPDATE dbo.Vehicles SET IsActive=0 WHERE VehicleID=@id", o.Header.Fields.VehicleID);
                await Exec(c, tx, "UPDATE dbo.TrafficEnforcers SET IsActive=0 WHERE TrafficEnforcerID=@id", o.Header.Fields.TrafficEnforcerID);
                foreach (var charge in o.Charges) await Exec(c, tx, "UPDATE dbo.Violations SET IsActive=0,ViolationName=N'New catalog name',FineAmount=999 WHERE ViolationID=@id", charge.ViolationID);
                var r = TicketUpdateRequest.From(o); r = r with { Fields = r.Fields with { Remarks = "Harmless edit" } };
                var saved = await repo.UpdateAsync(f.Actor, o, r, () => true, default);
                Require(saved.Status == TicketUpdateStatus.StagedForVerification && saved.Snapshot!.Charges.SequenceEqual(o.Charges));
            });
            foreach (string kind in new[] { "driver", "vehicle", "enforcer" })
                await Case("SQL rejects inactive new " + kind, async (c, tx, f, o, repo) =>
                {
                    var replacement = await TicketSqlTests.SeedAsync(c, tx); var fields = o.Header.Fields;
                    if (kind == "driver") { await Exec(c, tx, "UPDATE dbo.Drivers SET IsActive=0 WHERE DriverID=@id", replacement.Request.DriverID); fields = fields with { DriverID = replacement.Request.DriverID }; }
                    if (kind == "vehicle") { await Exec(c, tx, "UPDATE dbo.Vehicles SET IsActive=0 WHERE VehicleID=@id", replacement.Request.VehicleID); fields = fields with { VehicleID = replacement.Request.VehicleID }; }
                    if (kind == "enforcer") { await Exec(c, tx, "UPDATE dbo.TrafficEnforcers SET IsActive=0 WHERE TrafficEnforcerID=@id", replacement.Request.TrafficEnforcerID); fields = fields with { TrafficEnforcerID = replacement.Request.TrafficEnforcerID }; }
                    Require((await repo.UpdateAsync(f.Actor, o, TicketUpdateRequest.From(o) with { Fields = fields }, () => true, default)).Status == TicketUpdateStatus.Conflict);
                    Require(o.SameState((await repo.LoadAsync(f.Actor, o.Header.TicketID, default)).Snapshot!));
                });
            await Case("SQL add/remove/re-add uses catalog snapshots and preserves kept row identity", async (c, tx, f, o, repo) =>
            {
                var first = o.Charges[0]; var kept = o.Charges[1];
                await Exec(c, tx, "UPDATE dbo.Violations SET ViolationName=N'Current approved name',FineAmount=123.45 WHERE ViolationID=@id", first.ViolationID);
                var extra = await TicketSqlTests.SeedAsync(c, tx); var extraCharge = extra.Request.Charges[0];
                var r = TicketUpdateRequest.From(o) with { Charges = [new(first.ViolationID, "Current approved name", 123.45m),
                    new(kept.ViolationID, kept.ViolationNameAtRecording, kept.FineAmountAtRecording, kept.TicketViolationID),
                    new(extraCharge.ViolationID, extraCharge.ExpectedName, extraCharge.ExpectedFine)] };
                var saved = await repo.UpdateAsync(f.Actor, o, r, () => true, default);
                Require(saved.Status == TicketUpdateStatus.StagedForVerification && saved.Snapshot!.Charges.Count == 3);
                Require(saved.Snapshot!.Charges.Single(x => x.ViolationID == first.ViolationID).TicketViolationID != first.TicketViolationID);
                Require(saved.Snapshot.Charges.Contains(kept) && saved.Snapshot.TotalFine == 123.45m + kept.FineAmountAtRecording + extraCharge.ExpectedFine);
                var next = saved.Snapshot; var remove = TicketUpdateRequest.From(next) with { Charges = [new(kept.ViolationID, kept.ViolationNameAtRecording, kept.FineAmountAtRecording, kept.TicketViolationID)] };
                var removed = await repo.UpdateAsync(f.Actor, next, remove, () => true, default);
                Require(removed.Status == TicketUpdateStatus.StagedForVerification && removed.Snapshot!.Charges.Single() == kept);
            });
            await Case("SQL rejects catalog changed after selection", async (c, tx, f, o, repo) =>
            {
                var r = TicketUpdateRequest.From(o); r = r with { Charges = r.Charges.Select(x => x with { RetainedRowID = null }).ToArray() };
                await Exec(c, tx, "UPDATE dbo.Violations SET FineAmount=987 WHERE ViolationID=@id", o.Charges[0].ViolationID);
                Require((await repo.UpdateAsync(f.Actor, o, r, () => true, default)).Status == TicketUpdateStatus.Conflict);
                Require(o.SameState((await repo.LoadAsync(f.Actor, o.Header.TicketID, default)).Snapshot!));
            });
            await Case("SQL rejects empty/duplicate/forged retained charges", async (_, _, f, o, repo) =>
            {
                var r = TicketUpdateRequest.From(o);
                foreach (var bad in new[] { r with { Charges = [] }, r with { Charges = [r.Charges[0], r.Charges[0]] },
                    r with { Charges = [r.Charges[0] with { Name = "Forged" }] } })
                    Require((await repo.UpdateAsync(f.Actor, o, bad, () => true, default)).Status == TicketUpdateStatus.ValidationFailure);
            });
            foreach (var stage in new[] { TicketUpdateStage.AfterHeader, TicketUpdateStage.AfterRemoval, TicketUpdateStage.AfterCharge })
                await Case("SQL fault at " + stage + " rolls back complete edit", async (c, tx, f, o, repo) =>
                {
                    var faulty = new SqlTicketUpdateRepository(c, tx, new TicketUpdateHooks { AtStage = (at, _, _, _) => at == stage ? throw new IOException("Injected fault") : Task.CompletedTask });
                    var r = TicketUpdateRequest.From(o); r = r with { Fields = r.Fields with { Remarks = "Must roll back" }, Charges = r.Charges.Select(x => x with { RetainedRowID = null }).ToArray() };
                    Require((await faulty.UpdateAsync(f.Actor, o, r, () => true, default)).Status == TicketUpdateStatus.TechnicalFailure);
                    Require(o.SameState((await repo.LoadAsync(f.Actor, o.Header.TicketID, default)).Snapshot!));
                });
            await Case("P7-A real command timeout after charge removal restores the complete original edit", async (c, tx, f, o, repo) =>
            {
                var faulty = new SqlTicketUpdateRepository(c, tx, new TicketUpdateHooks { AtStage = async (stage, connection, transaction, token) =>
                {
                    if (stage != TicketUpdateStage.AfterRemoval) return;
                    await using var command = new SqlCommand("WAITFOR DELAY '00:00:03';", connection, transaction) { CommandTimeout = 1 };
                    await command.ExecuteNonQueryAsync(token);
                }});
                var request = TicketUpdateRequest.From(o);
                request = request with { Fields = request.Fields with { Remarks = "Must roll back timeout" }, Charges = request.Charges.Skip(1).ToArray() };
                Require((await faulty.UpdateAsync(f.Actor, o, request, () => true, default)).Status == TicketUpdateStatus.TechnicalFailure);
                Require(o.SameState((await repo.LoadAsync(f.Actor, o.Header.TicketID, default)).Snapshot!));
            });
            foreach (string kind in new[] { "same-second-header", "child-only", "case", "nullable" })
                await Case("SQL stale " + kind + " without relying on UpdatedAt", async (c, tx, f, o, repo) =>
                {
                    string sql = kind switch
                    {
                        "child-only" => "UPDATE dbo.TicketViolations SET FineAmountAtRecording=888 WHERE TicketID=@id",
                        "case" => "UPDATE dbo.Tickets SET StreetLandmark=LOWER(StreetLandmark) WHERE TicketID=@id",
                        "nullable" => "UPDATE dbo.Tickets SET Remarks=NULL WHERE TicketID=@id",
                        _ => "UPDATE dbo.Tickets SET Towed=1 WHERE TicketID=@id"
                    };
                    await Exec(c, tx, sql, o.Header.TicketID);
                    var current = (await repo.LoadAsync(f.Actor, o.Header.TicketID, default)).Snapshot!;
                    Require(current.Header.UpdatedAt == o.Header.UpdatedAt);
                    Require((await repo.UpdateAsync(f.Actor, o, TicketUpdateRequest.From(o), () => true, default)).Status == TicketUpdateStatus.Conflict);
                    Require(current.SameState((await repo.LoadAsync(f.Actor, o.Header.TicketID, default)).Snapshot!));
                });
            await Case("SQL deleted target cannot load or update", async (c, tx, f, o, repo) =>
            {
                await Exec(c, tx, "UPDATE dbo.Tickets SET IsDeleted=1,DeletedAt=DATEADD(hour,8,SYSUTCDATETIME()),DeletedByPersonnelID=EncodedByPersonnelID WHERE TicketID=@id", o.Header.TicketID);
                Require((await repo.LoadAsync(f.Actor, o.Header.TicketID, default)).Status == TicketUpdateStatus.Conflict);
                Require((await repo.UpdateAsync(f.Actor, o, TicketUpdateRequest.From(o), () => true, default)).Status == TicketUpdateStatus.Conflict);
            });
            await Case("SQL no-op leaves UpdatedAt and charge identities untouched", async (_, _, f, o, repo) =>
            {
                Require((await repo.UpdateAsync(f.Actor, o, TicketUpdateRequest.From(o), () => true, default)).Status == TicketUpdateStatus.NoChanges);
                Require(o.SameState((await repo.LoadAsync(f.Actor, o.Header.TicketID, default)).Snapshot!));
            });
            await Case("SQL inactive actor and cancelled commit admission roll back", async (c, tx, f, o, repo) =>
            {
                var r = TicketUpdateRequest.From(o); r = r with { Fields = r.Fields with { Remarks = "Do not save" } };
                Require((await repo.UpdateAsync(f.Actor, o, r, () => false, default)).Status == TicketUpdateStatus.SessionEnded);
                Require(o.SameState((await repo.LoadAsync(f.Actor, o.Header.TicketID, default)).Snapshot!));
                await Exec(c, tx, "UPDATE dbo.UserAccounts SET IsActive=0 WHERE UserAccountID=@id", f.Actor.UserAccountID);
                Require((await repo.UpdateAsync(f.Actor, o, r, () => true, default)).Status == TicketUpdateStatus.SessionEnded);
            });
            await Case("SQL non-Manila, missing replacement and future incident reject", async (c, tx, f, o, repo) =>
            {
                int outside = await TicketSqlTests.ScalarAsync(c, tx, "SELECT TOP(1) GeographicLocationID FROM dbo.GeographicLocations WHERE CityMunicipalityCode<>'1380600000';");
                var r = TicketUpdateRequest.From(o);
                Require((await repo.UpdateAsync(f.Actor, o, r with { Fields = r.Fields with { GeographicLocationID = outside } }, () => true, default)).Status == TicketUpdateStatus.Conflict);
                Require((await repo.UpdateAsync(f.Actor, o, r with { Fields = r.Fields with { DriverID = int.MaxValue } }, () => true, default)).Status == TicketUpdateStatus.Conflict);
                Require((await repo.UpdateAsync(f.Actor, o, r with { Fields = r.Fields with { ViolationDateTime = DateTime.MaxValue } }, () => true, default)).Status == TicketUpdateStatus.ValidationFailure);
            });
            await Case("SQL rollback failure is uncertain; outer transaction still rolls back", async (c, tx, f, o, _) =>
            {
                var repo = new SqlTicketUpdateRepository(c, tx, new TicketUpdateHooks
                {
                    AtStage = (at, _, _, _) => at == TicketUpdateStage.AfterHeader ? throw new IOException() : Task.CompletedTask,
                    Rollback = (_, _, _) => throw new IOException()
                });
                var r = TicketUpdateRequest.From(o); r = r with { Fields = r.Fields with { Remarks = "Uncertain inside outer transaction" } };
                Require((await repo.UpdateAsync(f.Actor, o, r, () => true, default)).Status == TicketUpdateStatus.Uncertain);
            });
            await Case("SQL add/replace/remove staging never promotes uncommitted photo", async (c, tx, f, o, repo) =>
            {
                string photoRoot = Path.Combine(suite.Directory, "sql-photos"); var store = PhotoTests.Store(photoRoot);
                using var service = new TicketUpdateService(repo, PersonnelTests.Session(f.Actor.PersonnelID, f.Actor.UserAccountID), new FileExceptionLogger(suite.Directory), store);
                await service.LoadAsync(o.Header.TicketID);
                var r = TicketUpdateRequest.From(o) with { PhotoAction = TicketPhotoAction.Add, Photo = await PhotoTests.Selection(suite.Directory, "sql-add.png") };
                var result = await service.SaveAsync(r); Require(result.Status == TicketUpdateStatus.StagedForVerification && result.Snapshot!.Header.PhotoRelativePath is not null);
                Require((await service.CheckAsync()).Status == TicketUpdateStatus.StagedForVerification && Directory.GetFiles(photoRoot, "*.png").Length == 0);
                var next = (await repo.LoadAsync(f.Actor, o.Header.TicketID, default)).Snapshot!;
                var replacement = TicketUpdateRequest.From(next) with { PhotoAction = TicketPhotoAction.Replace, PhotoRelativePath = Guid.NewGuid().ToString("N") + ".png" };
                var replaced = await repo.UpdateAsync(f.Actor, next, replacement, () => true, default); Require(replaced.Status == TicketUpdateStatus.StagedForVerification);
                var removed = await repo.UpdateAsync(f.Actor, replaced.Snapshot!, TicketUpdateRequest.From(replaced.Snapshot!) with { PhotoAction = TicketPhotoAction.Remove }, () => true, default);
                Require(removed.Status == TicketUpdateStatus.StagedForVerification && removed.Snapshot!.Header.PhotoRelativePath is null);
            });
            await suite.Check("Scratch rollback preserves all original ten-table values", async () => Require(before.SequenceEqual(await FingerprintAllAsync(scratch))));
        }
        finally
        {
            await suite.Check("All application table values remain unchanged", async () => Require(appBefore.SequenceEqual(await FingerprintAllAsync(app))));
            await suite.Check("All pre-existing application media remain unchanged", () => Require(mediaBefore.SequenceEqual(Directory.Exists(mediaRoot) ? TicketReadTests.Manifest(mediaRoot) : [])));
        }
    }
    private static async Task ReadOnly(Suite suite, SqlConnection app)
    {
        AuthenticatedSession actor;
        await using (var cmd = new SqlCommand("SELECT TOP(1) u.UserAccountID,p.PersonnelID,p.PersonnelNumber FROM dbo.UserAccounts u JOIN dbo.AgencyPersonnel p ON p.PersonnelID=u.PersonnelID WHERE u.IsActive=1 AND p.IsActive=1 ORDER BY u.UserAccountID;", app))
        await using (var r = await cmd.ExecuteReaderAsync())
        { Require(await r.ReadAsync()); actor = new(r.GetInt32(0), r.GetInt32(1), r.GetString(2), "Read-only verifier", "Read-only verifier"); }
        var settings = new ConnectionSettingsProvider(); var repo = new SqlTicketUpdateRepository(settings); var ids = new List<int>();
        await using (var cmd = new SqlCommand("SELECT TicketID FROM dbo.Tickets WHERE IsDeleted=0 ORDER BY TicketID;", app))
        await using (var r = await cmd.ExecuteReaderAsync()) { while (await r.ReadAsync()) ids.Add(r.GetInt32(0)); }
        await suite.Check("Live snapshots match SQL immutable header, references and charge values", async () =>
        {
            foreach (int id in ids)
            {
                var result = await repo.LoadAsync(actor, id, default); Require(result.Status == TicketUpdateStatus.Success);
                var s = result.Snapshot!;
                await using var cmd = new SqlCommand("SELECT TicketNumber,EncodedByPersonnelID,EncodedAt,DriverID,VehicleID,TrafficEnforcerID,GeographicLocationID,UpdatedAt,PhotoRelativePath FROM dbo.Tickets WHERE TicketID=@id; SELECT TicketViolationID,ViolationID,ViolationNameAtRecording,FineAmountAtRecording FROM dbo.TicketViolations WHERE TicketID=@id ORDER BY TicketViolationID;", app);
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id; await using var r = await cmd.ExecuteReaderAsync(); Require(await r.ReadAsync());
                Require(s.Header.TicketNumber == r.GetString(0) && s.Header.EncodedByPersonnelID == r.GetInt32(1) && s.Header.EncodedAt == r.GetDateTime(2)
                    && s.Header.Fields.DriverID == r.GetInt32(3) && s.Header.Fields.VehicleID == r.GetInt32(4) && s.Header.Fields.TrafficEnforcerID == r.GetInt32(5)
                    && s.Header.Fields.GeographicLocationID == r.GetInt32(6) && s.Header.UpdatedAt == (r.IsDBNull(7) ? null : r.GetDateTime(7))
                    && s.Header.PhotoRelativePath == (r.IsDBNull(8) ? null : r.GetString(8)));
                await r.NextResultAsync(); var charges = new List<TicketStoredCharge>();
                while (await r.ReadAsync()) charges.Add(new(r.GetInt32(0), id, r.GetInt32(1), r.GetString(2), r.GetDecimal(3)));
                Require(charges.SequenceEqual(s.Charges));
            }
        });
        await suite.Check("Live editor binds real immutable header and populated historical charge cells", async () =>
        {
            await InUiAsync(async () =>
            {
                foreach (int id in ids)
                {
                    var session = PersonnelTests.Session(actor.PersonnelID, actor.UserAccountID);
                    var snapshot = (await repo.LoadAsync(actor, id, default)).Snapshot!;
                    using var form = new TicketUpdateForm(new TicketUpdateService(settings, session, new FileExceptionLogger(suite.Directory)), id);
                    form.Show(); await TicketUpdateUiTests.Loaded(form); Tab(form, 2);
                    Require(C<TextBox>(form, "historyTextBox").ReadOnly && C<TextBox>(form, "historyTextBox").Text.Contains(snapshot.Header.TicketNumber));
                    var grid = C<DataGridView>(form, "chargesGrid"); Require(grid.Rows.Count == snapshot.Charges.Count);
                    for (int i = 0; i < snapshot.Charges.Count; i++) Require((string)grid.Rows[i].Cells[1].Value == snapshot.Charges[i].ViolationNameAtRecording
                        && (decimal)grid.Rows[i].Cells[2].Value == snapshot.Charges[i].FineAmountAtRecording);
                    Capture(form, suite.Directory, "live-update-" + id); session.Clear();
                }
            });
        });
        await suite.Check("Mismatched live actor cannot retrieve a ticket", async () =>
            Require((await repo.LoadAsync(actor with { PersonnelID = int.MaxValue }, ids.FirstOrDefault(), default)).Status == TicketUpdateStatus.SessionEnded));
    }
}

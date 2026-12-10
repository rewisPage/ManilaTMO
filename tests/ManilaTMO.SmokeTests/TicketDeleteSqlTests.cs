using System.Data;
using ManilaTMO.DatabaseSetup;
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

internal static class TicketDeleteSqlTests
{
    private sealed class Context : IDisposable
    {
        internal required SqlConnection C;
        internal required SqlTransaction Tx;
        internal required TicketSqlTests.Fixture Fixture;
        internal required TicketEditSnapshot Original;
        internal required SessionContext Session;
        internal required TicketPasswordConfirmationService Confirmation;
        internal required char[] Secret;
        internal readonly TicketDeleteTests.Clock Clock = new();
        internal AuthenticatedSession Actor => Session.Current!;
        internal SqlTicketDeleteRepository Repo(TicketDeleteHooks? hooks = null) => new(C, Tx, hooks);
        internal async Task<TicketPasswordConfirmationService.Permit> Permit(TicketEditSnapshot? original = null)
        {
            var v = await Confirmation.VerifyAsync(Actor, original ?? Original, Secret, default);
            Require(v.Permit is not null); return v.Permit!;
        }
        internal async Task<TicketDeleteResult> Delete(TicketDeleteHooks? hooks = null, Func<bool>? authorize = null,
            CancellationToken token = default)
        {
            using var p = await Permit();
            return await Repo(hooks).DeleteAsync(Actor, Original, p, authorize ?? (() => true), token);
        }
        internal async Task<TicketEditSnapshot> Read() => (await Repo().LoadAsync(Actor, Original.Header.TicketID, default)).Snapshot!;
        internal Task Exec(string sql, int id) => TicketSqlTests.ScalarAsync(C, Tx, sql + "; SELECT 1;", id);
        public void Dispose() { Confirmation.Dispose(); Array.Clear(Secret); }
    }
    internal static async Task RunAsync(Suite suite, string root, bool readOnly)
    {
        await using var app = await OpenAsync("ManilaTMO"); await VerifySchemaAsync(app, root);
        var appBefore = await FingerprintAllAsync(app);
        string mediaRoot = new TicketPhotoOptions().Root;
        var media = Directory.Exists(mediaRoot) ? TicketReadTests.Manifest(mediaRoot) : [];
        try
        {
            if (readOnly) { await ReadOnly(suite, app); return; }
            await using var scratch = await OpenAsync("ManilaTMO_P1A_Verification"); await VerifySchemaAsync(scratch, root);
            var before = await FingerprintAllAsync(scratch);
            var keys = new Dictionary<string, int>();
            foreach (var (table, key) in Tables)
            {
                await using var cmd = new SqlCommand($"SELECT COALESCE(MAX({key}),0) FROM dbo.{table};", scratch);
                keys[table] = Convert.ToInt32(await cmd.ExecuteScalarAsync());
            }
            async Task Case(string name, Func<Context, Task> action)
            {
                await suite.Check(name, async () =>
                {
                    await AssertDatabaseAsync(scratch, "ManilaTMO_P1A_Verification");
                    await using var tx = (SqlTransaction)await scratch.BeginTransactionAsync();
                    char[] secret = NewSecret();
                    try
                    {
                        var f = await TicketSqlTests.SeedAsync(scratch, tx);
                        var editor = (await SeedContextAsync(scratch, tx, "P5C")).Actor;
                        await using (var cmd = new SqlCommand("UPDATE dbo.UserAccounts SET PasswordHash=@hash WHERE UserAccountID=@id;", scratch, tx))
                        {
                            cmd.Parameters.Add("@hash", SqlDbType.NVarChar, 255).Value = PasswordHash.Create(secret);
                            cmd.Parameters.Add("@id", SqlDbType.Int).Value = editor.UserAccountID;
                            Require(await cmd.ExecuteNonQueryAsync() == 1);
                        }
                        var created = await new SqlTicketRepository(scratch, tx).CreateAsync(f.Actor, f.Request, () => true, default);
                        Require(created.Status == TicketSaveStatus.StagedForVerification);
                        var original = (await new SqlTicketDeleteRepository(scratch, tx).LoadAsync(editor, created.Receipt!.TicketID, default)).Snapshot!;
                        var session = PersonnelTests.Session(editor.PersonnelID, editor.UserAccountID);
                        using var x = new Context { C = scratch, Tx = tx, Fixture = f, Original = original, Session = session,
                            Secret = secret, Confirmation = null! };
                        x.Confirmation = new(new SqlAuthenticationRepository(scratch, tx), new(), session, x.Clock);
                        await action(x);
                        Require(before.SequenceEqual(await FingerprintAllAsync(scratch, tx, keys)));
                    }
                    finally { Array.Clear(secret); await tx.RollbackAsync(); }
                });
            }
            await Case("Correct password stages only deletion metadata for current actor, preserving original history", async x =>
            {
                using var service = new TicketDeleteService(x.Repo(), x.Confirmation, x.Session, new FileExceptionLogger(suite.Directory));
                Require((await service.LoadAsync(x.Original.Header.TicketID)).Status == TicketDeleteStatus.Loaded);
                var result = await service.VerifyAndDeleteAsync(x.Secret);
                Require(result.Status == TicketDeleteStatus.StagedForVerification && !result.Confirmed);
                var after = await x.Read();
                Require(TicketDeletionState.Preserved(x.Original, after) && after.Header.DeletedByPersonnelID == x.Actor.PersonnelID
                    && after.Header.EncodedByPersonnelID != x.Actor.PersonnelID && after.TotalFine == 69.12m);
                await using var cmd = new SqlCommand("SELECT DATEDIFF(second,DeletedAt,DATEADD(hour,8,SYSUTCDATETIME())) FROM dbo.Tickets WHERE TicketID=@id;", x.C, x.Tx);
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = after.Header.TicketID;
                Require(Math.Abs(Convert.ToInt32(await cmd.ExecuteScalarAsync())) < 10);
            });
            await Case("Wrong password prevents SQL mutation using actual credential read", async x =>
            {
                using var s = new TicketDeleteService(x.Repo(), x.Confirmation, x.Session, new FileExceptionLogger(suite.Directory));
                await s.LoadAsync(x.Original.Header.TicketID); var wrong = NewSecret();
                try { Require((await s.VerifyAndDeleteAsync(wrong)).Status == TicketDeleteStatus.PasswordRejected); }
                finally { Array.Clear(wrong); }
                Require(x.Original.SameState(await x.Read()));
            });
            foreach (string kind in new[] { "account", "personnel", "hash" })
            await Case("Write-time credential guard rejects changed " + kind, async x =>
            {
                using var p = await x.Permit();
                string sql = kind switch
                {
                    "account" => "UPDATE dbo.UserAccounts SET IsActive=0 WHERE UserAccountID=@id",
                    "personnel" => "UPDATE dbo.AgencyPersonnel SET IsActive=0 WHERE PersonnelID=@id",
                    _ => "UPDATE dbo.UserAccounts SET PasswordHash=N'Rotated fixture hash' WHERE UserAccountID=@id"
                };
                await x.Exec(sql, kind == "personnel" ? x.Actor.PersonnelID : x.Actor.UserAccountID);
                var result = await x.Repo().DeleteAsync(x.Actor, x.Original, p, () => true, default);
                Require(result.Status == (kind == "hash" ? TicketDeleteStatus.Expired : TicketDeleteStatus.SessionEnded));
                var stored = await TicketSnapshotReader.Read(x.C, x.Tx, x.Original.Header.TicketID, false, default);
                Require(x.Original.SameState(stored!));
            });
            await Case("Expired confirmation after SQL wait does not update", async x =>
            {
                var hooks = new TicketDeleteHooks { AtStage = (stage, _, _, _) =>
                { if (stage == TicketDeleteStage.BeforeEligibility) x.Clock.Seconds += 61; return Task.CompletedTask; } };
                Require((await x.Delete(hooks)).Status == TicketDeleteStatus.Expired && x.Original.SameState(await x.Read()));
            });
            foreach (string stage in new[] { "after", "before", "expiry", "session", "cancel" })
            await Case("Rollback restores metadata on " + stage + " failure", async x =>
            {
                using var cancel = new CancellationTokenSource();
                var hooks = new TicketDeleteHooks { AtStage = (at, _, _, _) =>
                {
                    if (at == TicketDeleteStage.AfterMetadata && stage == "after") throw new IOException("controlled");
                    if (at == TicketDeleteStage.BeforeCommit)
                    {
                        if (stage == "before") throw new IOException("controlled");
                        if (stage == "expiry") x.Clock.Seconds += 61;
                        if (stage == "cancel") cancel.Cancel();
                    }
                    return Task.CompletedTask;
                } };
                int checks = 0;
                var result = await x.Delete(hooks, () => stage != "session" || ++checks < 2, cancel.Token);
                Require(result.Status == (stage == "expiry" ? TicketDeleteStatus.Expired : stage == "session" ? TicketDeleteStatus.SessionEnded
                    : stage == "cancel" ? TicketDeleteStatus.Cancelled : TicketDeleteStatus.TechnicalFailure));
                Require(x.Original.SameState(await x.Read()));
            });
            await Case("P7-A real command timeout after deletion metadata restores all original history", async x =>
            {
                var hooks = new TicketDeleteHooks { AtStage = async (stage, connection, transaction, token) =>
                {
                    if (stage != TicketDeleteStage.AfterMetadata) return;
                    await using var command = new SqlCommand("WAITFOR DELAY '00:00:03';", connection, transaction) { CommandTimeout = 1 };
                    await command.ExecuteNonQueryAsync(token);
                }};
                Require((await x.Delete(hooks)).Status == TicketDeleteStatus.TechnicalFailure);
                Require(x.Original.SameState(await x.Read()));
            });
            foreach (string change in new[] { "header", "child", "null", "case" })
            await Case("Full-state comparison rejects stale " + change + " without deleting newer state", async x =>
            {
                string sql = change switch
                {
                    "child" => "UPDATE dbo.TicketViolations SET FineAmountAtRecording=FineAmountAtRecording+1 WHERE TicketID=@id",
                    "null" => "UPDATE dbo.Tickets SET Remarks=NULL WHERE TicketID=@id",
                    "case" => "UPDATE dbo.Tickets SET StreetLandmark=LOWER(StreetLandmark) WHERE TicketID=@id",
                    _ => "UPDATE dbo.Tickets SET Towed=1 WHERE TicketID=@id"
                };
                await x.Exec(sql, x.Original.Header.TicketID); var newer = await x.Read();
                Require((await x.Delete()).Status == TicketDeleteStatus.Conflict && newer.SameState(await x.Read()));
            });
            await Case("Inactive historical references and repriced catalog do not block deletion or reprice charges", async x =>
            {
                await x.Exec("UPDATE dbo.Drivers SET IsActive=0 WHERE DriverID=@id", x.Original.Header.Fields.DriverID);
                await x.Exec("UPDATE dbo.Vehicles SET IsActive=0 WHERE VehicleID=@id", x.Original.Header.Fields.VehicleID);
                await x.Exec("UPDATE dbo.TrafficEnforcers SET IsActive=0 WHERE TrafficEnforcerID=@id", x.Original.Header.Fields.TrafficEnforcerID);
                await x.Exec("UPDATE dbo.Violations SET IsActive=0,FineAmount=999 WHERE ViolationID=@id", x.Original.Charges[0].ViolationID);
                Require((await x.Delete()).Status == TicketDeleteStatus.StagedForVerification);
                Require(TicketDeletionState.Preserved(x.Original, await x.Read()));
            });
            await Case("Repeated deletion preserves first timestamp and actor; permit cannot replay", async x =>
            {
                using var p = await x.Permit(); var repo = x.Repo();
                Require((await repo.DeleteAsync(x.Actor, x.Original, p, () => true, default)).Status == TicketDeleteStatus.StagedForVerification);
                var deleted = await x.Read();
                Require((await repo.DeleteAsync(x.Actor, x.Original, p, () => true, default)).Status == TicketDeleteStatus.Expired);
                using var second = await x.Permit();
                Require((await repo.DeleteAsync(x.Actor, x.Original, second, () => true, default)).Status == TicketDeleteStatus.AlreadyDeleted);
                Require(deleted.SameState(await x.Read()));
            });
            await Case("Deleted ticket hidden from all normal searches/details and number cannot be reused", async x =>
            {
                Require((await x.Delete()).Status == TicketDeleteStatus.StagedForVerification);
                var read = new SqlTicketReadRepository(x.C, x.Tx);
                foreach (var search in new[] { new TicketSearch(TicketNumber: x.Original.Header.TicketNumber),
                    new TicketSearch(ViolationID: x.Original.Charges[0].ViolationID),
                    new TicketSearch(IncidentDate: x.Original.Header.Fields.ViolationDateTime.Date),
                    new TicketSearch(Location: "Fictional") })
                {
                    var page = await read.SearchAsync(x.Actor, search, default);
                    Require(page.Success && page.Value!.Rows.All(t => t.TicketID != x.Original.Header.TicketID));
                }
                Require((await read.GetDetailsAsync(x.Actor, x.Original.Header.TicketID, default)).Status == TicketReadStatus.NotFound);
                Require((await read.GetPhotoReferenceAsync(x.Actor, x.Original.Header.TicketID, default)).Status == TicketReadStatus.NotFound);
                var create = await new SqlTicketRepository(x.C, x.Tx).CreateAsync(x.Fixture.Actor, x.Fixture.Request, () => true, default);
                Require(create.Status == TicketSaveStatus.Conflict && create.Errors?.ContainsKey("TicketNumber") == true);
            });
            await Case("Integrated create-read-edit-delete lifecycle preserves snapshots and rejects stale confirmation", async x =>
            {
                var read = new SqlTicketReadRepository(x.C, x.Tx);
                var id = x.Original.Header.TicketID;
                Require((await read.GetDetailsAsync(x.Actor, id, default)).Success);
                using var stale = await x.Permit();
                var request = TicketUpdateRequest.From(x.Original);
                request = request with { Fields = request.Fields with { Remarks = "P5-D integrated edit" } };
                var update = await new SqlTicketUpdateRepository(x.C, x.Tx).UpdateAsync(x.Actor, x.Original, request, () => true, default);
                Require(update.Status == TicketUpdateStatus.StagedForVerification);
                var edited = await x.Read();
                Require(edited.Header.Fields.Remarks == request.Fields.Remarks && edited.Charges.SequenceEqual(x.Original.Charges));
                Require((await x.Repo().DeleteAsync(x.Actor, x.Original, stale, () => true, default)).Status == TicketDeleteStatus.Conflict);
                using var fresh = await x.Permit(edited);
                Require((await x.Repo().DeleteAsync(x.Actor, edited, fresh, () => true, default)).Status == TicketDeleteStatus.StagedForVerification);
                Require(TicketDeletionState.Preserved(edited, await x.Read()));
                var page = await read.SearchAsync(x.Actor, new TicketSearch(TicketNumber: edited.Header.TicketNumber), default);
                Require(page.Success && page.Value!.Rows.All(row => row.TicketID != id));
                Require((await read.GetDetailsAsync(x.Actor, id, default)).Status == TicketReadStatus.NotFound);
                Require((await new SqlTicketRepository(x.C, x.Tx).CreateAsync(x.Fixture.Actor, x.Fixture.Request, () => true, default)).Status == TicketSaveStatus.Conflict);
            });
            await Case("Delete-before-edit rejects stale editor and preserves every charge", async x =>
            {
                Require((await x.Delete()).Status == TicketDeleteStatus.StagedForVerification);
                var update = new SqlTicketUpdateRepository(x.C, x.Tx);
                var request = TicketUpdateRequest.From(x.Original);
                request = request with { Fields = request.Fields with { Remarks = "Do not save" } };
                Require((await update.UpdateAsync(x.Actor, x.Original, request, () => true, default)).Status == TicketUpdateStatus.Conflict);
                Require(TicketDeletionState.Preserved(x.Original, await x.Read()));
            });
            await Case("Failed rollback is uncertain and never falsely confirms a deletion", async x =>
            {
                var hooks = new TicketDeleteHooks { AtStage = (stage, _, _, _) =>
                    stage == TicketDeleteStage.AfterMetadata ? throw new IOException("controlled") : Task.CompletedTask,
                    Rollback = (_, _, _) => throw new IOException("controlled rollback") };
                Require((await x.Delete(hooks)).Status == TicketDeleteStatus.Uncertain);
                // Harness finally rolls back the outer transaction even when the repository's injected rollback fails.
            });
            foreach (string kind in new[] { "png", "jpg", "missing", "corrupt" })
            await Case("Photo path/bytes and pending evidence untouched: " + kind, async x =>
            {
                string directory = Path.Combine(suite.Directory, Guid.NewGuid().ToString("N")); Directory.CreateDirectory(directory);
                string relative = Guid.NewGuid().ToString("N") + (kind == "jpg" ? ".jpg" : ".png");
                if (kind is "png" or "jpg") await PhotoTests.Selection(directory, relative);
                else if (kind == "corrupt") File.WriteAllBytes(Path.Combine(directory, relative), [1, 2, 3]);
                Directory.CreateDirectory(Path.Combine(directory, ".updates"));
                File.WriteAllText(Path.Combine(directory, ".updates", "retained.marker"), "fixture evidence");
                var photos = TicketReadTests.Manifest(directory);
                await using (var cmd = new SqlCommand("UPDATE dbo.Tickets SET PhotoRelativePath=@photo WHERE TicketID=@id;", x.C, x.Tx))
                {
                    cmd.Parameters.Add("@photo", SqlDbType.NVarChar, 500).Value = relative;
                    cmd.Parameters.Add("@id", SqlDbType.Int).Value = x.Original.Header.TicketID;
                    await cmd.ExecuteNonQueryAsync();
                }
                x.Original = await x.Read();
                Require((await x.Delete()).Status == TicketDeleteStatus.StagedForVerification);
                Require((await x.Read()).Header.PhotoRelativePath == relative && photos.SequenceEqual(TicketReadTests.Manifest(directory)));
            });
            await suite.Check("All original scratch values remain unchanged after rollback", async () => Require(before.SequenceEqual(await FingerprintAllAsync(scratch))));
        }
        finally
        {
            await suite.Check("All ten application tables remain unchanged", async () => Require(appBefore.SequenceEqual(await FingerprintAllAsync(app))));
            await suite.Check("All original application media remain unchanged", () => Require(media.SequenceEqual(Directory.Exists(mediaRoot) ? TicketReadTests.Manifest(mediaRoot) : [])));
        }
    }
    private static async Task ReadOnly(Suite suite, SqlConnection app)
    {
        AuthenticatedSession actor;
        await using (var cmd = new SqlCommand("SELECT TOP(1) u.UserAccountID,p.PersonnelID,p.PersonnelNumber,u.Username FROM dbo.UserAccounts u JOIN dbo.AgencyPersonnel p ON p.PersonnelID=u.PersonnelID WHERE u.IsActive=1 AND p.IsActive=1 ORDER BY u.UserAccountID;", app))
        await using (var r = await cmd.ExecuteReaderAsync())
        { Require(await r.ReadAsync()); actor = new(r.GetInt32(0), r.GetInt32(1), r.GetString(2), r.GetString(3), "Read-only verifier"); }
        var repo = new SqlTicketDeleteRepository(new ConnectionSettingsProvider()); var ids = new List<int>();
        await using (var cmd = new SqlCommand("SELECT TicketID FROM dbo.Tickets ORDER BY TicketID;", app))
        await using (var r = await cmd.ExecuteReaderAsync()) { while (await r.ReadAsync()) ids.Add(r.GetInt32(0)); }
        await suite.Check("Read-only deletion snapshot exactly matches SQL header/charges", async () =>
        {
            foreach (int id in ids)
            {
                var actual = await repo.LoadAsync(actor, id, default); Require(actual.Status == TicketDeleteStatus.Loaded);
                await using var tx = (SqlTransaction)await app.BeginTransactionAsync();
                try { var expected = await TicketSnapshotReader.Read(app, tx, id, false, default); Require(expected!.SameState(actual.Snapshot!)); }
                finally { await tx.RollbackAsync(); }
            }
        });
        await suite.Check("Session-keyed credential query rejects mismatched personnel without verification or writes", async () =>
        {
            var auth = new SqlAuthenticationRepository(new());
            Require(await auth.FindBySessionAsync(actor with { PersonnelID = int.MaxValue }, default) is null);
            Require((await repo.LoadAsync(actor with { PersonnelID = int.MaxValue }, ids.FirstOrDefault(), default)).Status == TicketDeleteStatus.SessionEnded);
        });
    }
}

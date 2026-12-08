using ManilaTMO.WinForms.Data;
using ManilaTMO.WinForms.Infrastructure;
using ManilaTMO.WinForms.Models;
using ManilaTMO.WinForms.Services;
using static ManilaTMO.SmokeTests.AuthenticationTests;

namespace ManilaTMO.SmokeTests;

internal static class TicketUpdateTests
{
    internal static TicketEditSnapshot Original => new(new(71, "EDIT-71", 91, new(2026, 1, 3),
        new(1, 2, 3, new(2026, 1, 2, 10, 0, 0), 1, "Recorded street", true, false, true, null), null, null, false, null, null),
        [new(501, 71, 401, "Recorded first name", 12.5m), new(502, 71, 402, "Recorded second name", 12.5m)],
        new("Old driver (inactive)", "PLATE | owner: Different Owner", "Old enforcer (inactive)", "Original encoder", "Barangay 1"));
    internal static TicketUpdateService Service(FakeRepository repo, SessionContext? session = null, ITicketUpdatePhotoStore? photos = null, ITicketEntryService? choices = null)
        => new(repo, session ?? PersonnelTests.Session(), new FileExceptionLogger(Path.GetTempPath()), photos, choices);
    internal static async Task<int> RunAsync(string[] args, string root)
    {
        if (args.FirstOrDefault() == "--ticket-update-recover-probe") return await TicketUpdateCommitTests.ProbeAsync(args, root);
        if (args.FirstOrDefault() == "--ticket-update-photo-probe") return await TicketUpdateCommitTests.PhotoProbeAsync(args, root);
        bool offline = args.SequenceEqual(new[] { "--ticket-update" });
        bool ui = args.SequenceEqual(new[] { "--ticket-update-ui" });
        bool readOnly = args.SequenceEqual(new[] { "--ticket-update-readonly-sql" });
        bool scratch = args.SequenceEqual(new[] { "--ticket-update-sql", "--allow-scratch-writes" });
        bool durable = args.SequenceEqual(new[] { "--ticket-update-commit-sql", "--allow-isolated-writes" });
        bool resume = args.SequenceEqual(new[] { "--ticket-update-resume-sql", "--allow-isolated-resume" });
        if (!offline && !ui && !readOnly && !scratch && !durable && !resume) { Console.WriteLine("FAIL: select an explicit ticket-update mode and its separately approved write flag."); return 1; }
        string directory = Path.Combine(root, "tmp", "p5-b", Guid.NewGuid().ToString("N")); Directory.CreateDirectory(directory);
        var suite = new Suite(directory, "ticket-update");
        try
        {
            if (offline) { await Checks(suite); await PhotoChecks(suite); }
            else if (ui) await TicketUiTests.InUiAsync(() => TicketUpdateUiTests.RunAsync(suite));
            else if (durable) await TicketUpdateCommitTests.RunAsync(suite, root);
            else if (resume) await TicketUpdateCommitTests.ResumeAsync(suite, root);
            else await TicketUpdateSqlTests.RunAsync(suite, root, readOnly);
        }
        catch (Exception e) { suite.Fail("Ticket update infrastructure", e); }
        return suite.Finish();
    }
    internal sealed class FakeRepository : ITicketUpdateRepository
    {
        internal TicketEditSnapshot Current = Original;
        internal int Loads, Writes;
        internal TicketUpdateRequest? Last;
        internal Func<Task<TicketUpdateResult>>? Load;
        internal Func<TicketEditSnapshot, TicketUpdateRequest, Func<bool>, Task<TicketUpdateResult>>? Write;
        public Task<TicketUpdateResult> LoadAsync(AuthenticatedSession actor, int id, CancellationToken token)
        { Loads++; return Load?.Invoke() ?? Task.FromResult(new TicketUpdateResult(TicketUpdateStatus.Success, "Loaded", Current)); }
        public Task<TicketUpdateResult> UpdateAsync(AuthenticatedSession actor, TicketEditSnapshot original,
            TicketUpdateRequest request, Func<bool> authorizeCommit, CancellationToken token)
        {
            Writes++; Last = request;
            if (Write is not null) return Write(original, request, authorizeCommit);
            if (!authorizeCommit()) return Task.FromResult(new TicketUpdateResult(TicketUpdateStatus.SessionEnded, "Ended"));
            Current = Persist(original, request);
            return Task.FromResult(new TicketUpdateResult(TicketUpdateStatus.Success, "Saved", Current));
        }
    }
    internal static TicketEditSnapshot Persist(TicketEditSnapshot original, TicketUpdateRequest request)
    {
        var desired = request.Desired(original); int id = 900;
        return desired with { Header = desired.Header with { UpdatedAt = new(2026, 2, 1) },
            Charges = desired.Charges.Select(c => c.TicketViolationID == 0 ? c with { TicketViolationID = ++id } : c).ToArray() };
    }
    private static TicketUpdateRequest Edit(TicketEditSnapshot? original = null)
    { var r = TicketUpdateRequest.From(original ?? Original); return r with { Fields = r.Fields with { Remarks = "Edited remarks" } }; }
    private static async Task Checks(Suite suite)
    {
        await suite.Check("Remarks edit carries exact retained prices and preserved NULL/immutable history", async () =>
        {
            var repo = new FakeRepository(); using var s = Service(repo); await s.LoadAsync(71);
            var result = await s.SaveAsync(Edit()); Require(result.Confirmed && repo.Last!.Charges.All(c => c.RetainedRowID.HasValue));
            Require(result.Snapshot!.Header.EncodedByPersonnelID == 91 && result.Snapshot.Header.TicketNumber == "EDIT-71"
                && result.Snapshot.Charges.SequenceEqual(Original.Charges) && result.Snapshot.TotalFine == 25m);
        });
        await suite.Check("Empty, duplicate, forged and negative-price charge requests never dispatch", async () =>
        {
            var repo = new FakeRepository(); using var s = Service(repo); await s.LoadAsync(71); var r = Edit();
            foreach (var bad in new[] { r with { Charges = [] }, r with { Charges = [r.Charges[0], r.Charges[0]] },
                r with { Charges = [r.Charges[0] with { Fine = 999m }] }, r with { Charges = [new(999, "Invalid", -1)] },
                r with { Charges = [r.Charges[0] with { RetainedRowID = 999 }] } })
                Require((await s.SaveAsync(bad)).Status == TicketUpdateStatus.ValidationFailure);
            Require(repo.Writes == 0);
        });
        await suite.Check("Bounds, future time and incompatible photo actions reject before writes", async () =>
        {
            var repo = new FakeRepository(); using var s = Service(repo); await s.LoadAsync(71); var r = Edit();
            foreach (var bad in new[] { r with { Fields = r.Fields with { StreetLandmark = "" } },
                r with { Fields = r.Fields with { Remarks = new string('a', 501) } },
                r with { Fields = r.Fields with { ViolationDateTime = DateTime.MaxValue } },
                r with { PhotoAction = TicketPhotoAction.Replace }, r with { PhotoAction = (TicketPhotoAction)99 } })
                Require((await s.SaveAsync(bad)).Status == TicketUpdateStatus.ValidationFailure);
            Require(repo.Writes == 0);
        });
        await suite.Check("Original child list is copied before a caller can mutate it", async () =>
        {
            var mutable = Original.Charges.ToList(); var repo = new FakeRepository { Current = Original with { Charges = mutable } };
            using var s = Service(repo); await s.LoadAsync(71); mutable.Clear();
            Require((await s.SaveAsync(Edit())).Confirmed && repo.Last!.Charges.Count == 2);
        });
        await suite.Check("Deliberate re-add retains new-price intent; unchanged text and dates round-trip", () =>
        {
            var r = TicketUpdateRequest.From(Original);
            var readd = r with { Charges = [r.Charges[0] with { RetainedRowID = null, Fine = 99 }, r.Charges[1]] };
            var clean = TicketUpdateRules.Normalize(Original, readd, DateTimeOffset.UtcNow, out _)!;
            Require(clean.Charges[0].RetainedRowID is null && clean.Charges[0].Fine == 99);
            Require(r.Desired(Original).SameState(Original));
            Require(!readd.Matches(Original, Original));
        });
        await suite.Check("Full snapshot detects same-second, child-only, case and NULL changes", () =>
        {
            var s = Original;
            Require(!s.SameState(s with { Header = s.Header with { Fields = s.Header.Fields with { StreetLandmark = "recorded street" } } }));
            Require(!s.SameState(s with { Header = s.Header with { Fields = s.Header.Fields with { Remarks = "" } } }));
            Require(!s.SameState(s with { Charges = [s.Charges[0] with { FineAmountAtRecording = 99 }, s.Charges[1]] }));
        });
        await suite.Check("Uncertain writes freeze save/load and reconcile matching stored result", async () =>
        {
            var repo = new FakeRepository(); repo.Write = (o, r, _) => { repo.Current = Persist(o, r); return Task.FromResult(new TicketUpdateResult(TicketUpdateStatus.Uncertain, "Injected acknowledgement loss")); };
            using var s = Service(repo); await s.LoadAsync(71);
            Require((await s.SaveAsync(Edit())).Status == TicketUpdateStatus.Uncertain && s.RequiresReconciliation);
            Require((await s.SaveAsync(Edit())).Status == TicketUpdateStatus.Busy && (await s.LoadAsync(71)).Status == TicketUpdateStatus.Busy && repo.Writes == 1);
            Require((await s.CheckAsync()).Status == TicketUpdateStatus.Matching && !s.RequiresReconciliation);
        });
        await suite.Check("Unchanged reconciliation enables explicit retry; third state stays frozen", async () =>
        {
            var repo = new FakeRepository { Write = (_, _, _) => Task.FromResult(new TicketUpdateResult(TicketUpdateStatus.Uncertain, "Unknown")) };
            using var s = Service(repo); await s.LoadAsync(71); await s.SaveAsync(Edit());
            Require((await s.CheckAsync()).Status == TicketUpdateStatus.Unchanged && !s.RequiresReconciliation);
            await s.SaveAsync(Edit()); repo.Current = Original with { Header = Original.Header with { Fields = Original.Header.Fields with { Remarks = "Someone else" } } };
            Require((await s.CheckAsync()).Status == TicketUpdateStatus.Conflict && s.RequiresReconciliation && repo.Writes == 2);
        });
        await suite.Check("Thrown dispatch and failed reads retain uncertainty", async () =>
        {
            var repo = new FakeRepository { Write = (_, _, _) => throw new IOException("Injected provider failure") };
            using var s = Service(repo); await s.LoadAsync(71); Require((await s.SaveAsync(Edit())).Status == TicketUpdateStatus.Uncertain);
            repo.Load = () => throw new IOException("Offline"); Require((await s.CheckAsync()).Status == TicketUpdateStatus.Uncertain && s.RequiresReconciliation);
        });
        await suite.Check("Session loss rejects late loads and before-commit admission", async () =>
        {
            var session = PersonnelTests.Session(); var done = new TaskCompletionSource<TicketUpdateResult>();
            var repo = new FakeRepository { Load = () => done.Task }; using var s = Service(repo, session);
            var load = s.LoadAsync(71); session.Clear(); done.SetResult(new(TicketUpdateStatus.Success, "Late", Original));
            Require((await load).Status == TicketUpdateStatus.SessionEnded && (await s.SaveAsync(Edit())).Status == TicketUpdateStatus.SessionEnded);
            var secondSession = PersonnelTests.Session(); var second = new FakeRepository();
            using var secondService = Service(second, secondSession); await secondService.LoadAsync(71);
            second.Write = (_, _, admit) => { secondSession.Clear(); Require(!admit()); return Task.FromResult(new TicketUpdateResult(TicketUpdateStatus.SessionEnded, "Ended")); };
            Require((await secondService.SaveAsync(Edit())).Status == TicketUpdateStatus.SessionEnded);
        });
        await suite.Check("Busy guard prevents concurrent submit; acknowledged commit survives logout", async () =>
        {
            var session = PersonnelTests.Session(); var done = new TaskCompletionSource<TicketUpdateResult>();
            var repo = new FakeRepository { Write = (_, _, admit) => { Require(admit()); return done.Task; } };
            using var s = Service(repo, session); await s.LoadAsync(71); var save = s.SaveAsync(Edit());
            Require((await s.SaveAsync(Edit())).Status == TicketUpdateStatus.Busy); session.Clear();
            done.SetResult(new(TicketUpdateStatus.Success, "Saved", Persist(Original, Edit())));
            Require((await save).Confirmed && repo.Writes == 1);
        });
        await suite.Check("Cancellation before dispatch writes nothing", async () =>
        {
            var repo = new FakeRepository(); using var s = Service(repo); await s.LoadAsync(71);
            using var cancelled = new CancellationTokenSource(); cancelled.Cancel();
            Require((await s.SaveAsync(Edit(), cancelled.Token)).Status == TicketUpdateStatus.Cancelled && repo.Writes == 0);
        });
    }
    private static async Task PhotoChecks(Suite suite)
    {
        await suite.Check("Separate-process P5-B finalized-photo probe accepts its own root and rejects other roots", async () =>
        {
            string photoRoot = Path.Combine(suite.Directory, "final-probe");
            string relative = Guid.NewGuid().ToString("N") + ".jpg"; PhotoTests.FixtureImage(photoRoot, relative);
            var before = TicketReadTests.Manifest(photoRoot);
            await TicketUpdateCommitTests.FinalPhotoProbe(photoRoot, relative);
            Require(before.SequenceEqual(TicketReadTests.Manifest(photoRoot)));
            string repositoryRoot = Path.GetFullPath(Path.Combine(suite.Directory, "..", "..", ".."));
            Require(await TicketUpdateCommitTests.PhotoProbeAsync(["--ticket-update-photo-probe", Path.GetTempPath(), relative], repositoryRoot) == 1);
        });
        await suite.Check("A missing existing image never blocks a non-photo edit or creates storage", async () =>
        {
            string root = Path.Combine(suite.Directory, "missing-image");
            var original = Original with { Header = Original.Header with { PhotoRelativePath = Guid.NewGuid().ToString("N") + ".png" } };
            var repo = new FakeRepository { Current = original }; using var service = Service(repo, photos: PhotoTests.Store(root));
            await service.LoadAsync(71); Require((await service.SaveAsync(Edit(original))).Confirmed);
            Require(repo.Current.Header.PhotoRelativePath == original.Header.PhotoRelativePath && !Directory.Exists(root));
        });
        foreach (string extension in new[] { ".png", ".jpg" })
            await suite.Check("Update " + extension + " capture, unique promotion and replacement retain old bytes", async () =>
            {
                string root = Path.Combine(suite.Directory, "replace" + extension); var store = PhotoTests.Store(root);
                string old = Guid.NewGuid().ToString("N") + extension; PhotoTests.FixtureImage(root, old);
                byte[] oldBytes = File.ReadAllBytes(Path.Combine(root, old)); var original = Original with { Header = Original.Header with { PhotoRelativePath = old } };
                var request = Edit(original) with { PhotoAction = TicketPhotoAction.Replace, Photo = await PhotoTests.Selection(suite.Directory, "replace-source" + extension) };
                var actor = PersonnelTests.Session().Current!; Require(actor.PersonnelID != original.Header.EncodedByPersonnelID);
                using var attempt = await store.PrepareUpdateAsync(request.Photo!, actor, original, request, default);
                var saved = Persist(original, request with { PhotoRelativePath = attempt.RelativePath });
                Require((await store.FinishUpdateAsync(attempt, saved)).Availability == TicketPhotoAvailability.Available);
                Require(oldBytes.SequenceEqual(File.ReadAllBytes(Path.Combine(root, old))) && old != attempt.RelativePath);
            });
        await suite.Check("Keep/remove update paths never delete old finalized photo or P4 markers", async () =>
        {
            string root = Path.Combine(suite.Directory, "keep-remove"); string old = Guid.NewGuid().ToString("N") + ".png"; PhotoTests.FixtureImage(root, old);
            Directory.CreateDirectory(Path.Combine(root, ".pending")); File.WriteAllText(Path.Combine(root, ".pending", "sentinel.json"), "P4 evidence");
            var before = TicketReadTests.Manifest(root); var repo = new FakeRepository { Current = Original with { Header = Original.Header with { PhotoRelativePath = old } } };
            using var s = Service(repo, photos: PhotoTests.Store(root)); await s.LoadAsync(71); Require((await s.SaveAsync(Edit(repo.Current))).Confirmed);
            Require((await s.SaveAsync(Edit(repo.Current) with { PhotoAction = TicketPhotoAction.Remove })).Confirmed);
            Require(repo.Current.Header.PhotoRelativePath is null && before.SequenceEqual(TicketReadTests.Manifest(root)));
        });
        await suite.Check("Confirmed rollback removes only attempt temp files; uncertain/staged retains them", async () =>
        {
            foreach (var status in new[] { TicketUpdateStatus.TechnicalFailure, TicketUpdateStatus.Uncertain, TicketUpdateStatus.StagedForVerification })
            {
                string root = Path.Combine(suite.Directory, status.ToString()); var store = PhotoTests.Store(root);
                var repo = new FakeRepository { Write = (_, _, _) => Task.FromResult(new TicketUpdateResult(status, "Injected outcome")) };
                using var s = Service(repo, photos: store); await s.LoadAsync(71);
                var r = await s.SaveAsync(Edit() with { PhotoAction = TicketPhotoAction.Add, Photo = await PhotoTests.Selection(suite.Directory, status + ".png") });
                Require(r.Status == status && Directory.GetFiles(root, "*.png").Length == 0);
                Require(Directory.GetFiles(Path.Combine(root, ".updates"), "*.json").Length == (status == TicketUpdateStatus.TechnicalFailure ? 0 : 1));
            }
        });
        await suite.Check("Promotion fault preserves acknowledged SQL result and supports reopened-store recovery", async () =>
        {
            string root = Path.Combine(suite.Directory, "recover"); var store = PhotoTests.Store(root, stage => { if (stage == PhotoStoreStage.BeforePromote) throw new IOException("Injected promotion failure"); });
            var repo = new FakeRepository(); var session = PersonnelTests.Session(); using var s = Service(repo, session, store); await s.LoadAsync(71);
            var r = await s.SaveAsync(Edit() with { PhotoAction = TicketPhotoAction.Add, Photo = await PhotoTests.Selection(suite.Directory, "recover.png") });
            Require(r.Confirmed && r.Photo!.Availability == TicketPhotoAvailability.Pending);
            Require((await PhotoTests.Store(root).RecoverUpdateAsync(session.Current!, repo.Current, default)).Availability == TicketPhotoAvailability.Available);
            Require((await PhotoTests.Store(root).LoadStoredAsync(repo.Current.Header.PhotoRelativePath, default)).Availability == TicketPhotoAvailability.Available);
        });
        await suite.Check("Recovery rejects wrong actor/database, third state, deleted and verification-only receipts", async () =>
        {
            string root = Path.Combine(suite.Directory, "reject-recovery"); var store = PhotoTests.Store(root); var actor = PersonnelTests.Session().Current!;
            var request = Edit() with { PhotoAction = TicketPhotoAction.Add, Photo = await PhotoTests.Selection(suite.Directory, "reject.png") };
            TicketEditSnapshot saved;
            using (var attempt = await store.PrepareUpdateAsync(request.Photo!, actor, Original, request, default))
                saved = Persist(Original, request with { PhotoRelativePath = attempt.RelativePath });
            var before = TicketReadTests.Manifest(root);
            Require((await store.RecoverUpdateAsync(actor with { UserAccountID = actor.UserAccountID + 1 }, saved, default)).Availability == TicketPhotoAvailability.Unavailable);
            Require((await PhotoTests.Store(root, database: "OTHER").RecoverUpdateAsync(actor, saved, default)).Availability == TicketPhotoAvailability.Unavailable);
            foreach (var invalid in new[] { saved with { Header = saved.Header with { IsDeleted = true } }, saved with { IsVerificationOnly = true },
                saved with { Header = saved.Header with { Fields = saved.Header.Fields with { Remarks = "Third state" } } } })
                Require((await store.RecoverUpdateAsync(actor, invalid, default)).Availability == TicketPhotoAvailability.Unavailable);
            Require(before.SequenceEqual(TicketReadTests.Manifest(root)));
        });
        await suite.Check("Existing mismatched final file is never overwritten; malformed marker stays retained", async () =>
        {
            string root = Path.Combine(suite.Directory, "collision"); var store = PhotoTests.Store(root); var actor = PersonnelTests.Session().Current!;
            var request = Edit() with { PhotoAction = TicketPhotoAction.Add, Photo = await PhotoTests.Selection(suite.Directory, "collision-source.png") };
            TicketEditSnapshot saved; string marker;
            using (var attempt = await store.PrepareUpdateAsync(request.Photo!, actor, Original, request, default))
            {
                saved = Persist(Original, request with { PhotoRelativePath = attempt.RelativePath });
                File.WriteAllText(Path.Combine(root, attempt.RelativePath), "Existing unrelated bytes");
                marker = Path.Combine(root, ".updates", attempt.Marker.Attempt + ".json");
            }
            var before = TicketReadTests.Manifest(root);
            Require((await store.RecoverUpdateAsync(actor, saved, default)).Availability == TicketPhotoAvailability.Unavailable);
            Require(before.SequenceEqual(TicketReadTests.Manifest(root)));
            File.WriteAllText(marker, "malformed test marker");
            Require((await store.RecoverUpdateAsync(actor, saved, default)).Availability == TicketPhotoAvailability.Unavailable && File.Exists(marker));
        });
        await suite.Check("Preparation failure never dispatches SQL; cleanup failure preserves original result", async () =>
        {
            var request = Edit() with { PhotoAction = TicketPhotoAction.Add, Photo = await PhotoTests.Selection(suite.Directory, "prepare.png") };
            var repo = new FakeRepository(); using var s = Service(repo, photos: PhotoTests.Store(Path.Combine(suite.Directory, "prepare-failure"), stage => { if (stage == PhotoStoreStage.BeforeMarker) throw new IOException(); }));
            await s.LoadAsync(71); Require((await s.SaveAsync(request)).Status == TicketUpdateStatus.TechnicalFailure && repo.Writes == 0);
            var second = new FakeRepository { Write = (_, _, _) => Task.FromResult(new TicketUpdateResult(TicketUpdateStatus.Conflict, "Stale")) };
            using var s2 = Service(second, photos: PhotoTests.Store(Path.Combine(suite.Directory, "cleanup-failure"), stage => { if (stage == PhotoStoreStage.BeforeCleanup) throw new IOException(); }));
            await s2.LoadAsync(71); var r = await s2.SaveAsync(request); Require(r.Status == TicketUpdateStatus.Conflict && r.Photo!.Availability == TicketPhotoAvailability.Pending);
        });
    }
}

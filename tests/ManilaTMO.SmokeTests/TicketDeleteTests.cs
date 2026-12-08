using ManilaTMO.DatabaseSetup;
using ManilaTMO.WinForms.Data;
using ManilaTMO.WinForms.Infrastructure;
using ManilaTMO.WinForms.Models;
using ManilaTMO.WinForms.Services;
using static ManilaTMO.SmokeTests.AuthenticationTests;
namespace ManilaTMO.SmokeTests;

internal static class TicketDeleteTests
{
    internal sealed class Clock : TimeProvider
    {
        internal long Seconds;
        public override long TimestampFrequency => 1;
        public override long GetTimestamp() => Seconds;
    }
    internal sealed class Credentials : IAuthenticationRepository
    {
        internal AuthenticationAccount? Account;
        internal Func<Task<AuthenticationAccount?>>? Read;
        public Task<AuthenticationAccount?> FindByUsernameAsync(string username, CancellationToken token)
            => Read?.Invoke() ?? Task.FromResult(Account);
    }
    internal sealed class Repository : ITicketDeleteRepository
    {
        internal TicketEditSnapshot Current = TicketUpdateTests.Original;
        internal int Writes;
        internal Func<AuthenticatedSession, TicketEditSnapshot, TicketPasswordConfirmationService.Permit, Func<bool>, Task<TicketDeleteResult>>? Write;
        internal Func<Task<TicketDeleteResult>>? Read;
        public Task<TicketDeleteResult> LoadAsync(AuthenticatedSession actor, int id, CancellationToken token)
            => Read?.Invoke() ?? Task.FromResult(new TicketDeleteResult(TicketDeleteStatus.Loaded, "Loaded", Current));
        public Task<TicketDeleteResult> DeleteAsync(AuthenticatedSession actor, TicketEditSnapshot original,
            TicketPasswordConfirmationService.Permit permit, Func<bool> authorize, CancellationToken token)
        {
            Writes++;
            if (Write is not null) return Write(actor, original, permit, authorize);
            if (!permit.Consume(actor, original) || !authorize()) return Task.FromResult(new TicketDeleteResult(TicketDeleteStatus.Expired, "Expired"));
            Current = Deleted(original, actor.PersonnelID);
            return Task.FromResult(new TicketDeleteResult(TicketDeleteStatus.Committed, "Deleted", Current));
        }
    }
    internal static TicketEditSnapshot Deleted(TicketEditSnapshot original, int person) => original with
    { Header = original.Header with { IsDeleted = true, DeletedAt = new(2026, 12, 5, 12, 0, 0), DeletedByPersonnelID = person } };
    internal sealed class Rig : IDisposable
    {
        internal readonly char[] Secret = NewSecret(), Wrong = NewSecret();
        internal readonly SessionContext Session = PersonnelTests.Session();
        internal readonly Credentials Auth = new();
        internal readonly Repository Repo = new();
        internal readonly Clock Time = new();
        internal readonly TicketPasswordConfirmationService Confirmation;
        internal readonly TicketDeleteService Service;
        internal Rig(string logs)
        {
            Auth.Account = Account(PasswordHash.Create(Secret));
            Confirmation = new(Auth, new(), Session, Time);
            Service = new(Repo, Confirmation, Session, new FileExceptionLogger(logs));
        }
        internal static AuthenticationAccount Account(string hash, bool account = true, bool person = true, int id = 11) => new()
        {
            UserAccountID = id, PersonnelID = 1, Username = "fixture", PasswordHash = hash,
            AccountIsActive = account, PersonnelIsActive = person, PersonnelNumber = "P5C", FirstName = "Test", LastName = "Only"
        };
        public void Dispose() { Service.Dispose(); Confirmation.Dispose(); Array.Clear(Secret); Array.Clear(Wrong); }
    }
    internal static async Task<int> RunAsync(string[] args, string root)
    {
        if (args.FirstOrDefault() == "--ticket-delete-commit-probe") return await TicketDeleteCommitTests.ProbeAsync(args, root);
        bool offline = args.SequenceEqual(new[] { "--ticket-delete" });
        bool ui = args.SequenceEqual(new[] { "--ticket-delete-ui" });
        bool readOnly = args.SequenceEqual(new[] { "--ticket-delete-readonly-sql" });
        bool sql = args.SequenceEqual(new[] { "--ticket-delete-sql", "--allow-scratch-writes" });
        bool durable = args.SequenceEqual(new[] { "--ticket-delete-commit-sql", "--allow-isolated-writes" });
        if (!offline && !ui && !readOnly && !sql && !durable) { Console.WriteLine("FAIL: select an exact ticket-delete mode and its approved write flag."); return 1; }
        string directory = Path.Combine(root, "tmp", "p5-c", Guid.NewGuid().ToString("N")); Directory.CreateDirectory(directory);
        var suite = new Suite(directory, "ticket-delete");
        try
        {
            if (offline) await Checks(suite);
            else if (ui) await TicketUiTests.InUiAsync(() => TicketDeleteUiTests.RunAsync(suite));
            else if (durable) await TicketDeleteCommitTests.RunAsync(suite, root);
            else await TicketDeleteSqlTests.RunAsync(suite, root, readOnly);
        }
        catch (Exception e) { suite.Fail("Ticket delete infrastructure", e); }
        return suite.Finish();
    }
    private static async Task Checks(Suite suite)
    {
        await suite.Check("Current password deletes another encoder's ticket without replacing session", async () =>
        {
            using var r = new Rig(suite.Directory); var identity = r.Session.Current;
            await r.Service.LoadAsync(71); var result = await r.Service.VerifyAndDeleteAsync(r.Secret);
            Require(result.Confirmed && ReferenceEquals(identity, r.Session.Current) && r.Repo.Current.Header.EncodedByPersonnelID == 91
                && TicketDeletionState.Preserved(TicketUpdateTests.Original, r.Repo.Current));
            Require((await r.Service.VerifyAndDeleteAsync(r.Secret)).Status == TicketDeleteStatus.Busy && r.Repo.Writes == 1);
        });
        await suite.Check("Wrong/another account password and empty/oversized input never write", async () =>
        {
            using var r = new Rig(suite.Directory); await r.Service.LoadAsync(71);
            Require((await r.Service.VerifyAndDeleteAsync(r.Wrong)).Status == TicketDeleteStatus.PasswordRejected);
            r.Time.Seconds += 2;
            Require((await r.Service.VerifyAndDeleteAsync(Array.Empty<char>())).Status == TicketDeleteStatus.ValidationFailure);
            Require((await r.Service.VerifyAndDeleteAsync(new char[129])).Status == TicketDeleteStatus.ValidationFailure);
            Require(r.Repo.Writes == 0);
        });
        await suite.Check("Inactive/missing/malformed/mismatched accounts reject without writes", async () =>
        {
            using var r = new Rig(suite.Directory); await r.Service.LoadAsync(71);
            foreach (var account in new[] { Rig.Account("bad"), Rig.Account("bad", false), Rig.Account("bad", person: false), Rig.Account("bad", id: 99), null })
            {
                r.Auth.Account = account; r.Time.Seconds += 31;
                var result = await r.Service.VerifyAndDeleteAsync(r.Secret);
                Require(result.Status is TicketDeleteStatus.PasswordRejected or TicketDeleteStatus.SessionEnded);
            }
            Require(r.Repo.Writes == 0);
        });
        await suite.Check("Retry cooldown is shared across ticket services and cleared by success", async () =>
        {
            using var r = new Rig(suite.Directory); await r.Service.LoadAsync(71);
            using var second = new TicketDeleteService(r.Repo, r.Confirmation, r.Session, new FileExceptionLogger(suite.Directory));
            await second.LoadAsync(71);
            for (int i = 0; i < 5; i++)
            {
                Require((await r.Service.VerifyAndDeleteAsync(r.Wrong)).Status == TicketDeleteStatus.PasswordRejected);
                Require((await second.VerifyAndDeleteAsync(r.Wrong)).Status == TicketDeleteStatus.Cooldown);
                r.Time.Seconds++;
            }
            r.Time.Seconds += 28;
            Require((await second.VerifyAndDeleteAsync(r.Secret)).Status == TicketDeleteStatus.Cooldown);
            r.Time.Seconds++;
            Require((await second.VerifyAndDeleteAsync(r.Secret)).Confirmed);
        });
        await suite.Check("Confirmation is single use and bound to snapshot, ticket and exact session", async () =>
        {
            using var r = new Rig(suite.Directory); var actor = r.Session.Current!;
            var verified = await r.Confirmation.VerifyAsync(actor, r.Repo.Current, r.Secret, default);
            using var p = verified.Permit!; Require(p is not null);
            Require(!p!.Consume(actor with { }, r.Repo.Current));
            Require(!p.Consume(actor, r.Repo.Current with { Header = r.Repo.Current.Header with { TicketID = 72 } }));
            Require(p.Consume(actor, r.Repo.Current) && !p.Consume(actor, r.Repo.Current));
            r.Time.Seconds = 60; Require(!p.Fresh);
        });
        await suite.Check("Logout/same-account relogin invalidates a pending password check", async () =>
        {
            using var r = new Rig(suite.Directory); await r.Service.LoadAsync(71);
            var gate = new TaskCompletionSource<AuthenticationAccount?>(TaskCreationOptions.RunContinuationsAsynchronously);
            r.Auth.Read = () => gate.Task;
            var operation = r.Service.VerifyAndDeleteAsync(r.Secret);
            r.Session.Clear(); PersonnelTests.Establish(r.Session, 1, 11);
            gate.SetResult(r.Auth.Account); var result = await operation;
            Require(!result.Confirmed && r.Repo.Writes == 0);
        });
        await suite.Check("Cancel during credential read and cancelled entry never delete", async () =>
        {
            using var r = new Rig(suite.Directory); await r.Service.LoadAsync(71);
            using var cancel = new CancellationTokenSource();
            var gate = new TaskCompletionSource<AuthenticationAccount?>(TaskCreationOptions.RunContinuationsAsynchronously);
            r.Auth.Read = () => gate.Task; var operation = r.Service.VerifyAndDeleteAsync(r.Secret, cancel.Token);
            cancel.Cancel(); gate.SetResult(r.Auth.Account);
            Require((await operation).Status == TicketDeleteStatus.Cancelled && r.Repo.Writes == 0);
            Require((await r.Service.VerifyAndDeleteAsync(r.Secret, cancel.Token)).Status == TicketDeleteStatus.Cancelled);
        });
        await suite.Check("Duplicate clicks and shared overlapping verification are blocked", async () =>
        {
            using var r = new Rig(suite.Directory); await r.Service.LoadAsync(71);
            var gate = new TaskCompletionSource<AuthenticationAccount?>(TaskCreationOptions.RunContinuationsAsynchronously);
            r.Auth.Read = () => gate.Task; var first = r.Service.VerifyAndDeleteAsync(r.Secret);
            Require((await r.Service.VerifyAndDeleteAsync(r.Secret)).Status == TicketDeleteStatus.Busy);
            using var second = new TicketDeleteService(r.Repo, r.Confirmation, r.Session, new FileExceptionLogger(suite.Directory));
            await second.LoadAsync(71); Require((await second.VerifyAndDeleteAsync(r.Secret)).Status == TicketDeleteStatus.Busy);
            gate.SetResult(r.Auth.Account); Require((await first).Confirmed && r.Repo.Writes == 1);
        });
        foreach (string state in new[] { "matching", "original", "third", "other-actor", "no-receipt", "verification" })
        await suite.Check("Uncertain outcome classification: " + state, async () =>
        {
            using var r = new Rig(suite.Directory); await r.Service.LoadAsync(71);
            r.Repo.Write = (actor, original, permit, authorize) =>
            {
                Require(permit.Consume(actor, original) && authorize());
                var receipt = Deleted(original, actor.PersonnelID);
                r.Repo.Current = state switch
                {
                    "original" => original,
                    "third" => original with { Header = original.Header with { Fields = original.Header.Fields with { Remarks = "Concurrent" } } },
                    "other-actor" => Deleted(original, 99),
                    "verification" => receipt with { IsVerificationOnly = true },
                    _ => receipt
                };
                return Task.FromResult(new TicketDeleteResult(TicketDeleteStatus.Uncertain, "Unknown", state == "no-receipt" ? null : receipt));
            };
            Require((await r.Service.VerifyAndDeleteAsync(r.Secret)).Status == TicketDeleteStatus.Uncertain);
            Require((await r.Service.VerifyAndDeleteAsync(r.Secret)).Status == TicketDeleteStatus.Busy);
            Require((await r.Service.LoadAsync(72)).Status == TicketDeleteStatus.Busy);
            var found = await r.Service.CheckAsync();
            var expected = state switch
            {
                "matching" => TicketDeleteStatus.ConfirmedDeleted, "original" => TicketDeleteStatus.Unchanged,
                "third" => TicketDeleteStatus.Conflict, "verification" => TicketDeleteStatus.StagedForVerification,
                _ => TicketDeleteStatus.AlreadyDeleted
            };
            Require(found.Status == expected && r.Repo.Writes == 1);
            Require(r.Service.RequiresReconciliation == (state is "third" or "verification"));
        });
        await suite.Check("Read failure retains uncertain evidence and never retries", async () =>
        {
            using var r = new Rig(suite.Directory); await r.Service.LoadAsync(71);
            r.Repo.Write = (_, _, _, _) => throw new IOException("controlled");
            Require((await r.Service.VerifyAndDeleteAsync(r.Secret)).Status == TicketDeleteStatus.Uncertain);
            r.Repo.Read = () => throw new IOException("controlled");
            Require((await r.Service.CheckAsync()).Status == TicketDeleteStatus.Uncertain && r.Service.RequiresReconciliation && r.Repo.Writes == 1);
        });
        await suite.Check("Already deleted load and staged test results never claim a new commit", async () =>
        {
            using var r = new Rig(suite.Directory);
            r.Repo.Current = Deleted(r.Repo.Current, 9);
            Require((await r.Service.LoadAsync(71)).Status == TicketDeleteStatus.AlreadyDeleted);
            Require(!(await r.Service.VerifyAndDeleteAsync(r.Secret)).Confirmed && r.Repo.Writes == 0);
        });
        await suite.Check("Diagnostic logging never contains entered credentials or hashes", async () =>
        {
            using var r = new Rig(suite.Directory); await r.Service.LoadAsync(71);
            r.Auth.Read = () => throw new InvalidOperationException(new string(r.Secret) + r.Auth.Account!.PasswordHash);
            Require((await r.Service.VerifyAndDeleteAsync(r.Secret)).Status == TicketDeleteStatus.TechnicalFailure);
            foreach (string path in Directory.GetFiles(suite.Directory, "*.log", SearchOption.AllDirectories))
            {
                string log = File.ReadAllText(path);
                Require(!log.Contains(new string(r.Secret)) && !log.Contains(r.Auth.Account!.PasswordHash));
            }
        });
        await suite.Check("Caller may clear its password immediately after dispatch without corrupting verification", async () =>
        {
            using var r = new Rig(suite.Directory); await r.Service.LoadAsync(71);
            var gate = new TaskCompletionSource<AuthenticationAccount?>(TaskCreationOptions.RunContinuationsAsynchronously);
            r.Auth.Read = () => gate.Task;
            var input = r.Secret.ToArray();
            var operation = r.Service.VerifyAndDeleteAsync(input);
            Array.Clear(input); gate.SetResult(r.Auth.Account);
            Require((await operation).Confirmed && input.All(c => c == '\0'));
        });
        await suite.Check("Technical verification failure does not consume a wrong-password retry", async () =>
        {
            using var r = new Rig(suite.Directory); await r.Service.LoadAsync(71);
            r.Auth.Read = () => throw new IOException("controlled");
            Require((await r.Service.VerifyAndDeleteAsync(r.Secret)).Status == TicketDeleteStatus.TechnicalFailure);
            r.Auth.Read = null;
            Require((await r.Service.VerifyAndDeleteAsync(r.Secret)).Confirmed);
        });
    }
}

# P2-A verification - authentication services and session management

Date: **20 November 2026 (Asia/Manila)**.

**P2-A is complete. Implementation, automated verification and the private
owner-password demonstration passed. P2-B has not been started and is not authorized.**

The owner explicitly approved `P2_A_PLAN.md` and requested P2-A implementation
only, including necessary Markdown updates. This authorizes the planned new,
rollback-only scratch fixtures. The owner subsequently approved staging, committing
and publishing all reviewed new/edited files on a new checkpoint branch named
`P2-A`. P2-B forms/navigation and P2-C personnel/profile work remain unauthorized.

## Implemented behavior

- `SqlAuthenticationRepository` reloads the existing validated settings, opens a
  fresh local Windows-authenticated connection asynchronously, and performs the
  approved UserAccounts/AgencyPersonnel join with an explicit `NVARCHAR(50)`
  username parameter and a five-second command timeout. Cancellation propagates.
- `Pbkdf2PasswordVerifier` accepts exactly the P1-B `PBKDF2-SHA256$v1$600000$...`
  format: SHA-256, 600,000 iterations, 16-byte salt and 32-byte key, canonical
  Base64, constant-time key comparison. Malformed/unsupported values fail closed.
  Hash creation/provisioning remains outside the application and unchanged.
- `AuthenticationService.LoginAsync` trims only the username, enforces username
  1-50/password 1-128 character bounds, and preserves password case/whitespace/
  Unicode. It rejects nonexistent accounts, incorrect passwords and either
  inactive flag with one credentials-rejected message.
- Password input is copied into a short-lived owned character buffer, cleared
  in `finally`. Derivation runs on a worker task; cancellation is checked after
  completion before establishing identity. PBKDF2 cannot itself be interrupted;
  its input remains valid until the worker completes. Derived byte arrays are
  cleared. Caller-owned inputs must also be cleared by their caller; managed
  strings returned from SQL are not guaranteed to be physically erased from memory.
- `SessionContext` exposes an immutable identity containing account/personnel
  IDs, personnel number, stored username and display name. It holds no password,
  hash, role, profile contact details or persistent token. One context is intended
  to be shared when the application is wired in P2-B.
- Overlapping attempts return an unavailable/retry result without querying SQL.
  A fresh attempt clears any previous identity. Logout is idempotent and changes
  an attempt generation so pending work cannot restore a cleared session. The
  original attempt must finish before another login can begin after logout.
- SQL/configuration failures return safe outcomes. Existing technical logging is
  reused with fixed labels; no raw exception messages, passwords or hashes are
  exposed. Logger failures cannot replace the safe result. Ordinary rejected
  credentials do not generate exception logs.

No production database writes, LastLoginAt update, schema migration, new package,
production assembly, account-registration/reset/admin/RBAC feature, or enforcer
login was added. Production Program.cs and Forms are unchanged: startup still
shows the P0 connection checker. P2-A does not yet gate the running UI behind login.

## Changed files

Eight production files were added under existing folders:

- `Data/AuthenticationAccount.cs`, `Data/IAuthenticationRepository.cs`,
  `Data/SqlAuthenticationRepository.cs`.
- `Infrastructure/Pbkdf2PasswordVerifier.cs`.
- `Models/AuthenticatedSession.cs`, `Models/AuthenticationResult.cs`.
- `Services/AuthenticationService.cs`, `Services/SessionContext.cs`.

The production project file adds only test-assembly internal access. The existing
smoke project adds `AuthenticationTests.cs` and `AuthenticationSqlTests.cs`, a
test-only source link to the unchanged P1-B PasswordHash.cs, strict authentication
mode dispatch, and README instructions. No production dependency on setup tooling.
PROJECT_STATUS, CHANGELOG, P2_A_PLAN and this verification file carry the handoff.

## Commands actually executed and results

Run from `C:\Users\A. Alberto\Documents\ManilaTMO`. Live SQL commands below
ran with normal Windows authentication outside the restricted sandbox, consistent
with the already established local SQL access requirement. No approval rejection
or unexpected failing implementation test occurred in this implementation run.

| Command | Actual result |
|---|---|
| `dotnet build ManilaTMO.sln --no-restore --no-incremental -c Debug` | Exit 0. Full build succeeded, **4 warnings / 0 errors**. All warnings are the preserved CS8600 Designer casts at lines 188, 189, 208, 229. No new warnings. |
| `dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --auth` | Exit 0, **24/24 offline authentication groups passed**. |
| `dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --auth-sql --allow-scratch-writes` | Exit 0, **13/13 SQL authentication groups passed**; nine new-fixture transactions rolled back without residue. |
| `dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --sql --sql-failure` | Exit 0, existing **15/15 P0/P1 smoke checks passed**, including actual ManilaTMO connection, failure endpoint, Retry/configuration/cancellation, logging and repeated form disposal. |
| `dotnet run --project tools/ManilaTMO.DatabaseSetup --no-build -- self-test` | Exit 0, existing **20/20 offline setup checks passed**. |
| `powershell.exe -NoProfile -ExecutionPolicy Bypass -File database/verification/Test-SchemaDictionary.ps1` | Exit 0. All **107 columns**, 10 tables, 10 PKs, 13 NO ACTION FKs and 11 UQs match the approved dictionary. |
| `powershell.exe -NoProfile -ExecutionPolicy Bypass -File database/verification/Test-SqlSyntax.ps1` | Exit 0. **16 SQL files**, 93 complete embedded batches, two parser self-checks; SQL Server 2017 grammar. Static parsing does not establish dynamic SQL/runtime correctness. |
| `sqlcmd -S '.\SQLEXPRESS' -E -C -b -i database/verification/003_seeded_scratch_behavior.sql -v AllowDatabaseChanges=ALLOW` | Exit 0, existing **4/4 P1 populated-scratch rollback cases passed**. |
| `sqlcmd -S '.\SQLEXPRESS' -E -C -b -i database/p1-b/030_verify.sql -v DatabaseName=ManilaTMO_P1A_Verification` | Exit 0. COMPLETE schema, exact seeds, two-charge total 350.00 and DBCC integrity passed; 42,030 rows. |
| Same SQL command with `DatabaseName=ManilaTMO` | Exit 0. Same acceptance checks passed; 42,030 rows. |
| `dotnet run --project tools/ManilaTMO.DatabaseSetup --no-build -- verify ManilaTMO_P1A_Verification` | Exit 0. Complete geographic data matches pinned CSV; both accounts have the supported hash format. |
| Same setup command with `verify ManilaTMO` | Exit 0. Same checks passed. This is format verification, not owner-password authentication. |
| `dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --auth-sql` | **Expected exit 1**: refused missing scratch-write opt-in before connecting/writing. |
| `dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --auth-private` through the agent's redirected command runner | **Expected exit 1**: refused redirected private credential entry. No password requested or supplied. This precedes the successful owner-run check below. |
| Same `--auth-private` command in the owner's local PowerShell terminal | **PASS**, confirmed by supplied screenshot and saved private-result.txt. `demo.encoder01` authenticated as `DEMO-P001 (Amihan Demo)`; logout, relogin and unchanged account/personnel data passed. The screenshot does not separately show `$LASTEXITCODE`; no numeric shell exit code is claimed. |
| Owner repeated `--auth-private` for the second predefined account | **PASS**, confirmed by the second screenshot and saved private-result.txt. `demo.encoder02` authenticated as `DEMO-P002 (Habagat Demo)`; logout, relogin and unchanged account/personnel data passed. No numeric shell exit code was displayed. |
| `git diff --check` | Exit 0; line-ending conversion notices only. |
| SHA-256 comparison with planning baseline | 62 existing protected files checked: 58 unchanged, four expected project/test integration files changed; **zero unexpected changes**. |
| Final source/diff inspection | First combined inspection command exited 1 before execution because PowerShell rejected a Bash-style brace-expanded path. Reissued with four explicit directory paths: exit 0, no production write statements and no whitespace errors in new source/docs. This was an inspection-command error, not a build/test failure. |

No restore was necessary. No schema deployment, provision/import/seed rerun,
empty-scratch 85-case harness, database service stop, or data cleanup was run.
The earlier planning-stage Git/SQL sandbox failures remain recorded in P2_A_PLAN;
they were not repeated as implementation failures.

Retained local evidence (ignored by Git):

- Offline authentication: `tmp/authentication-tests/5b164e489f224cad9f710b273ffcd471/results.txt`.
- SQL authentication: `tmp/authentication-tests/2755092ef6fc41a2b606753691ac8ca6/results.txt`.
- Existing smoke artifacts: `tmp/smoke-tests/2345c261e21b47b9a66f4bad164a23d4/`.
- Protected-file baseline: `tmp/p2-a-planning/protected.json`.
- Owner-run private login: `tmp/authentication-tests/7e0d3682115e462da75a12b9ddfa9d3a/private-result.txt`.
- Second-account private login: `tmp/authentication-tests/86c67c7ecb394874b85aa5b8be8115cc/private-result.txt`.

## Coverage and data preservation

Offline groups cover actual P1-B-generated independent salts, correct/wrong
passwords, Unicode/spaces and provisioning boundaries, invalid/noncanonical Base64,
algorithm/version/work-factor/key-size changes, identity association, inactive
records, missing account/association, malformed stored hash, input bounds before
SQL, caller-buffer preservation, logout/relogin, cancellation, overlapping attempts,
logout during pending login, repository/configuration/logger failures and log privacy.

SQL groups use the exact production query/mapper through an internal connection/
transaction seam. They cover valid/incorrect/unknown credentials, inactive account,
inactive personnel, malformed hash, case-insensitive/accent-sensitive matching,
SQL-injection-shaped input, full identity mapping, logout and relogin. A separate
unknown-username check exercises the production fresh-connection path on ManilaTMO;
the unavailable loopback endpoint verifies actual SqlClient failure handling.

Every scratch fixture was new, uniquely named and rolled back. The application
database received only reads. Complete ordered account/personnel fingerprints
before/after matched on both databases, covering all columns including hashes,
IDs, active flags and timestamps; no fingerprint or credential value was logged.
Both databases still contain two personnel and two accounts with 42,030 total rows.
Scratch identity counters may advance, as disclosed in the approved plan.

The original PDF/approved plan, P1 reports, database scripts, provisioning source,
startup/configuration, Forms/resources and all assets are unchanged from the planning
baseline. The earlier local Designer/resource edits and app icon remain intact.

## Completed owner check and remaining limits

The owner ran the read-only local terminal command on 20 November:

```powershell
dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --auth-private
```

The screenshot shows username `demo.encoder01`, hidden password input, identity
`DEMO-P001 (Amihan Demo)`, and the complete PASS message. The agent separately read
the saved `private-result.txt` and confirmed that it reports successful predefined
account login, identity, logout, relogin and unchanged account/personnel data.
This completes the pending demonstration using an actual P1-B-provisioned account.
The password was not exposed, requested in chat, reset or overwritten.

The owner then repeated the command for `demo.encoder02`. The second screenshot
shows `DEMO-P002 (Habagat Demo)` and the same complete PASS message. The agent read
its saved result separately and checked the predefined username/personnel mapping
against setup source and the approved fictional seed. Both predefined accounts
now have successful private password demonstrations. Automated tests additionally
cover rejection scenarios with temporary accounts and the actual P1-B hasher.
No further P2-A implementation work is pending.

Evidence inspection used `Get-Content` and `Get-Item` on the saved result, plus
`rg` against the provisioning mappings and seed fixture to confirm the identity.
Only documentation was updated for this follow-up; no build or tests were rerun
and no database commands were issued. The previous automated results still apply.

No new visual UI, Visual Studio Designer interaction or full login/navigation flow
was tested. Existing form construction/disposal regression passed. P2-B will own
startup login integration and protected-form lifecycle after separate authorization.
The session is a login-time snapshot; continuous monitoring of external account
changes and cross-process login enforcement are not part of this phase.

## Git and next boundary

The owner authorized publication on the exact new branch `P2-A`, starting from
`P1-C` at `6656950`, with all reviewed implementation/test/documentation changes
and the previously local Designer/resource/icon files. Local and remote checks
confirmed that `P2-A` did not already exist. Publication completed successfully:

- `git switch -c P2-A`: exit 0.
- Explicit `git add -- <21 reviewed paths>`: exit 0. Included P2-A implementation,
  tests, documentation and the preserved branding files; no ignored test evidence,
  generated output or database files were staged.
- `git diff --cached --check`: exit 0. Staged-content review found no stored
  credential hashes; protected-file comparison found no unexpected changes.
- `git check-ignore` confirmed the second private-result.txt remains ignored.
- `git commit -m "Complete P2-A authentication and session management checkpoint"`:
  exit 0, **554c62a88e442b10184a2e080e5c92141d436b23**, 21 files.
- `git push --set-upstream origin P2-A`: exit 0; created the remote branch and
  established tracking. `git ls-remote --heads origin refs/heads/P2-A` returned the
  exact local commit hash. `git status --short --branch` then showed a clean tree.

This publication record is saved in a follow-up documentation commit on `P2-A`.
No source changed or build/test/SQL run was repeated during publication; prior
successful implementation checks and both owner-run demonstrations remain the
applicable evidence. No merge was performed or authorized.
**Stop here. Do not begin P2-B planning or implementation without explicit approval.**

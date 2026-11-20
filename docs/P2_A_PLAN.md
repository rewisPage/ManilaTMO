# P2-A authentication and session plan

Date: **20 November 2026 (Asia/Manila)**.

**Approved for P2-A implementation on 20 November 2026.** The owner stated:
"I approve the P2-A implementation plan. Implement P2-A only. Do not begin P2-B."
Implementation and the planned rollback-only scratch tests are authorized.
The owner subsequently authorized staging, committing and GitHub publication on
the exact new checkpoint branch `P2-A`. P2-B/P2-C and merging remain unauthorized.
The review evidence below records the earlier planning stage; actual implementation
results belong in `P2_A_VERIFICATION.md`.

## P1 checkpoint and preserved work

- Current branch: `P1-C`; HEAD `66569507b89c535d901950b6ceb5722b2425ac63`.
  The live GitHub `refs/heads/P1-C` tip matches. P1-C implementation is committed
  at `fc53feb408bb7a62934b3f5e5395a432be0f9d7f`; HEAD contains its handoff updates.
- No approved P1-C integration changes remain uncommitted. Nothing was staged
  at the start of this review. Earlier user branding edits remain local:
  - `src/ManilaTMO.WinForms/Forms/ConnectionCheckForm.Designer.cs`: adds the form
    icon assignment and changes three `Image?` casts to `Image`.
  - `src/ManilaTMO.WinForms/Forms/ConnectionCheckForm.resx`: adds `$this.Icon`.
    XML comparison confirmed every existing resource entry is retained unchanged.
  - `assets/ManilaTMO-App-Icon.ico`: untracked, 4,286 bytes.
- The three tracked logo/image assets remain present. The earlier Designer changes
  account for four CS8600 warnings in the recorded P1-C build; no fresh build was
  performed during planning.
- Proposed checkpoint, requiring separate owner approval: commit exactly those
  three branding files on `P1-C` as `Preserve connection form branding and app icon`.
  Review/build the exact checkpoint before committing. Do not fold P2 documentation
  into that commit. Then, if approved, create `codex/p2-a-authentication` from the
  checkpoint for P2-A. No merge or push is proposed as an implicit part of either action.

## Reviewed requirements and existing contract

Read root AGENTS.md, PROJECT_STATUS, CODEX_START_HERE, CHANGELOG, the complete
System Planning Analysis, both case-study PDF pages, P1-A/P1-B/P1 verification,
production source/configuration, setup hashing/provisioning code, smoke tests,
schema definitions, and verification scripts.

The case study requires personnel data, ID/last-name search, personnel reporting,
and attribution of recorded violations. Authentication is the approved [AG]
adaptation, not a separate [CS] mandate. P2-A covers FR-001, the login association
part of FR-002, and the service/session portion of FR-005. Forms/navigation remain
P2-B; directory/profile remain P2-C; ticket operations remain their later phases.

`UserAccounts` has `UserAccountID INT`, unique `PersonnelID INT` referencing
`AgencyPersonnel`, unique `Username NVARCHAR(50)`, `PasswordHash NVARCHAR(255)`,
`IsActive BIT`, nullable `LastLoginAt DATETIME2(0)`, and `CreatedAt`.
`AgencyPersonnel` provides `PersonnelID`, unique `PersonnelNumber VARCHAR(20)`,
name components, `IsActive`, and the approved contact/address fields.
The username collation is `Latin1_General_100_CI_AS_SC` (case-insensitive,
accent-sensitive); no additional application case-folding is needed.

A read-only live query confirmed the application database name, UserAccounts
column types/nullability/collation, and **two accounts linked to active personnel**.
It did not return passwords or hashes. A complete new schema/data verification
and actual owner-password login have not been performed in this planning review.

P1-B's `tools/ManilaTMO.DatabaseSetup/PasswordHash.cs` is the compatibility authority:

```text
PBKDF2-SHA256$v1$600000$<canonical Base64 salt>$<canonical Base64 derived key>
```

Exactly five components, 600,000 iterations, SHA-256, a 16-byte salt and a 32-byte
derived key. Existing code uses `Rfc2898DeriveBytes.Pbkdf2` with character input
and `CryptographicOperations.FixedTimeEquals`. Provisioning accepts 15-128
characters; its verification method permits candidates up to 128 characters.
P2-A will reuse that format and verification logic without changing provisioning,
introducing another algorithm, upgrading hashes, or referencing the setup executable
from the production app. The planning baseline's example hashers are illustrative;
the owner's current explicit P1-B compatibility requirement controls this phase.

## Proposed files and APIs

Keep the single production .NET 8 WinForms project and its current folder separation.
No new runtime package, production assembly, database table, index, or SQL migration.
Paths below are relative to `src/ManilaTMO.WinForms/` unless stated otherwise.

| File | Responsibility / proposed members |
|---|---|
| `Data/AuthenticationAccount.cs` | Repository/service-only credential projection: account/personnel IDs, stored username/hash, both active flags, personnel number and name components. Ordinary class with no generated credential-bearing `ToString`. |
| `Data/IAuthenticationRepository.cs` | `Task<AuthenticationAccount?> FindByUsernameAsync(string username, CancellationToken cancellationToken)`; no password argument. |
| `Data/SqlAuthenticationRepository.cs` | Parameterized joined read using existing `ConnectionSettingsProvider`; async open/read/dispose, five-second command timeout, cancellation. Internal transaction-bound test seam reuses the exact query/mapper for scratch integration tests. |
| `Infrastructure/Pbkdf2PasswordVerifier.cs` | `bool Verify(ReadOnlySpan<char> password, string? encodedHash)`; reuse P1-B parsing/derivation/comparison behavior, with null/malformed input rejected safely. No hash creation or rehash operation. |
| `Models/AuthenticatedSession.cs` | Immutable `UserAccountID`, `PersonnelID`, `PersonnelNumber`, stored `Username`, display name. No password, hash, contact/address data, or role. |
| `Models/AuthenticationResult.cs` | Typed success, invalid-input, invalid-credentials, and unavailable outcomes; safe fixed message and diagnostic-log status. No credential projection. Cancellation propagates separately. |
| `Services/SessionContext.cs` | Instance-based `Current` / `IsAuthenticated`; internal begin-attempt, conditional establish, and clear operations. Atomic generation checks prevent stale attempts from restoring a cleared session. |
| `Services/AuthenticationService.cs` | `LoginAsync(string username, ReadOnlyMemory<char> password, CancellationToken cancellationToken)` and `Logout()`. Own validation, verification, failure handling and session lifecycle. |

One session context will be shared by the application in P2-B. P2-A exercises it
through tests; `Program.cs`, startup wiring, Forms, Designer files, resources,
configuration, and existing connection-check behavior are not changed in P2-A.
Expose session reads to future forms; only the authentication service may establish
identity. Logout clears identity and invalidates pending attempts. No session is
persisted or restored on process restart; no cross-process single-instance feature.

Additional affected files after implementation approval:

- `src/ManilaTMO.WinForms/ManilaTMO.WinForms.csproj`: test-assembly internal access
  for the transaction seam if needed; preserve dependencies and resource settings.
- `tests/ManilaTMO.SmokeTests/AuthenticationTests.cs`: service, validation, hash,
  session, privacy and cancellation tests with a fake repository and actual verifier.
- `tests/ManilaTMO.SmokeTests/AuthenticationSqlTests.cs`: scratch fixture runner,
  real SQL failure test and read-only private owner-login mode.
- Existing smoke `Program.cs`, `.csproj`, and `README.md`: opt-in authentication
  modes, safe result reporting, and a **test-only source link** to the unchanged
  P1-B `PasswordHash.cs`. This tests the production verifier against hashes generated
  by the actual provisioning implementation without adding a production dependency.
- `docs/P2_A_VERIFICATION.md` after implementation: actual commands, outcomes,
  failed/blocked checks, owner demonstration evidence and limitations.
- `docs/PROJECT_STATUS.md`, `docs/CHANGELOG.md`, and this plan as needed for handoff.

## Proposed production query

```sql
SELECT u.UserAccountID, u.PersonnelID, u.Username, u.PasswordHash,
       u.IsActive AS AccountIsActive,
       p.PersonnelNumber, p.FirstName, p.MiddleName, p.LastName, p.Suffix,
       p.IsActive AS PersonnelIsActive
FROM dbo.UserAccounts AS u
INNER JOIN dbo.AgencyPersonnel AS p ON p.PersonnelID = u.PersonnelID
WHERE u.Username = @username;
```

Bind `@username` explicitly as `SqlDbType.NVarChar, 50`; never interpolate input or
use a password in SQL. The existing unique constraint ensures at most one result.
The service checks both active flags. An absent association yields no result and
cannot authenticate. Select only identity fields needed for login, not the entire
personnel profile. Reload settings for each attempt, using existing local-only,
Windows-authentication validation and bounded connection timeout.

This phase performs **no production INSERT/UPDATE/DELETE**. In particular,
`LastLoginAt` stays unchanged: it is not needed to meet the P2-A requirements,
and modifying provisioned account data has not been authorized.

## Validation, errors and session behavior

1. Begin an attempt with no authenticated identity. Reject overlapping attempts
   or serialize them; use a generation check so logout/new attempts invalidate
   stale completions. A failed login must never leave an earlier identity active.
2. Trim surrounding username whitespace; reject empty or more than 50 UTF-16 code
   units before SQL. Preserve case and let SQL's existing collation match names.
   No hard-coded allowlist of the two demo usernames: other externally provisioned
   valid accounts must work too.
3. Reject empty or over-128-character passwords. Preserve password case,
   whitespace and Unicode exactly; no trimming or normalization and no new
   minimum-length/password-creation policy at login.
4. Keep the password in a short-lived owned character buffer during async work,
   clear that buffer in `finally`, and never put it in a field, result, session,
   exception message, configuration, command-line argument or log. Hash material
   stays inside the repository/service/verifier and is not returned to future UI.
5. Verify supported hashes exactly; reject invalid Base64, noncanonical encoding,
   unsupported versions/work factors/algorithms and wrong decoded sizes without
   exceptions reaching the caller. Clear derived byte buffers after comparison.
   Password derivation runs away from the UI thread; await its completion before
   clearing buffers, then recheck cancellation and attempt validity before login.
6. Wrong password, unknown username, either inactive flag, missing personnel and
   malformed hash all return the same safe credentials-rejected message. Do not
   disclose account existence or stored hash details.
7. Only after a complete successful verification, atomically establish the
   immutable session from database values. Cancelled or superseded work cannot
   establish one. `Logout()` is idempotent and immediately invalidates the session.
8. Reuse `IExceptionLogger` / `FileExceptionLogger` for operational exceptions
   with fixed context labels. Existing logging excludes exception messages/Data
   and records technical type/code/stack information. Expected bad credentials
   are not technical exceptions. SQL/configuration failure returns a safe retryable
   result; logging failure cannot replace the authentication failure.

No role hierarchy, registration, reset, account-management screen, audit table,
automatic timeout, or ticket password-confirmation workflow is introduced.

## Tests and data protection

Extend the existing console smoke harness rather than introducing a test framework.
Preserve its P0 checks and their original command. Proposed additional modes:

- `--auth`: database-free authentication tests.
- `--auth-sql --allow-scratch-writes`: explicitly gated tests against only
  `ManilaTMO_P1A_Verification`, plus an unavailable loopback endpoint check.
- `--auth-private`: owner-run interactive, read-only login to `ManilaTMO`.
  Reject redirected input; password entry is hidden through `Console.ReadKey(true)`.
  Never accept a password via arguments, environment variables, files, pipes, or chat.

| Test group | Required evidence |
|---|---|
| Credentials | Correct password succeeds with exact account/personnel association; wrong password and absent username fail. |
| Eligibility | Inactive account and inactive personnel each fail; absent linked personnel fails closed in service tests. |
| Hash compatibility | Generate fresh random test secrets/hashes with the actual source-linked P1-B hasher; verify correct/incorrect candidates with the production verifier. Test Unicode, spaces, 15/128-character provisioned boundaries and independent salts. |
| Malformed hashes | Null/empty/plaintext, bad component count, algorithm/version/iteration changes, invalid/noncanonical Base64, wrong salt/key lengths and well-formed incorrect derived key all fail. |
| Input/SQL | Empty/oversized inputs fail before repository access; username case behavior matches SQL; SQL-injection-shaped input is treated as a parameter and grants no access. |
| Session lifecycle | Initial empty state, successful identity, logout twice, relogin as another fixture, failed login after success, cancellation, overlapping attempts and logout while verification is pending. No late session restoration. |
| Operational failures | Missing/malformed configuration, simulated repository failure, real unavailable SQL endpoint, logging destination failure; no authenticated session and safe outcomes. |
| Privacy | Capture result/log output using synthetic secret/hash sentinels; neither appears. Authentication failures print fixed test labels rather than raw exception messages. |

Scratch tests will check `DB_NAME()` and the complete schema before writes, then
insert uniquely named **new** personnel/account fixtures using an existing valid
geographic reference. Secrets and P1-B-generated hashes exist only in memory/SQL
parameters. Set inactive flags or malformed hash values on these new fixtures only.
Run the production repository query on the same connection/transaction through
its internal test seam so it can see uncommitted fixtures. Every case rolls back
in `finally`; there is no commit path or cleanup DELETE of existing records.
Check no fixture residue after rollback. Identity counters may advance; never
reseed them. Compare existing account/personnel values before/after in memory,
including hashes and timestamps, returning only an unchanged/changed outcome.

Application-database tests use reads only. Owner-entered demo-password verification
remains a separate local demonstration and must be reported pending until actually
performed; hash format validation alone is not proof of password knowledge/login.

After approval/implementation, run and record:

```powershell
dotnet build ManilaTMO.sln --no-restore --no-incremental -c Debug
dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --auth
dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --auth-sql --allow-scratch-writes
dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --sql --sql-failure
dotnet run --project tools/ManilaTMO.DatabaseSetup --no-build -- self-test
powershell.exe -NoProfile -ExecutionPolicy Bypass -File database/verification/Test-SchemaDictionary.ps1
powershell.exe -NoProfile -ExecutionPolicy Bypass -File database/verification/Test-SqlSyntax.ps1
sqlcmd -S '.\SQLEXPRESS' -E -C -b -i database/verification/003_seeded_scratch_behavior.sql -v AllowDatabaseChanges=ALLOW
```

Also run the read-only `database/p1-b/030_verify.sql` and setup-tool `verify` for
both named databases using the exact P1_VERIFICATION commands. Do not run the
old 85-case harness: it requires an empty scratch database and scratch is populated.
Do not rerun provisioning/import or seed mutation scripts for these regressions.
If restore is needed, use the existing lockfiles; report any blocked feed access.

## Planning checks actually executed

- `git status --short --branch`, `git branch -vv`, `git log -6 --oneline`,
  `git diff --stat`, `git diff --cached --stat`, `git show --stat fc53feb`,
  targeted Designer/resource diffs, `git ls-files assets`: inspected checkpoint
  and the three pre-existing local changes described above.
- `Get-Content` / `rg` reviewed the listed requirements, code and scripts.
  Bundled Python/pypdf read both PDF pages successfully. Initial broad tool output
  was truncated; relevant documents/source were re-read in bounded chunks.
- `git ls-remote --heads origin refs/heads/P1-C`: initial restricted-network attempt
  failed to connect to GitHub; read-only retry outside the sandbox succeeded,
  exit 0, returning the exact HEAD hash above.
- Live SQL command below: initial sandbox attempt failed with ODBC encryption/SSPI
  credential/connection errors; normal Windows-authentication retry succeeded,
  exit 0. No SQL services, account values, or database settings were changed.

```powershell
sqlcmd -S '.\SQLEXPRESS' -E -C -d ManilaTMO -l 5 -b -Q "SET NOCOUNT ON; SELECT DB_NAME() AS DatabaseName; SELECT c.name, TYPE_NAME(c.user_type_id) AS SqlType, c.max_length, c.is_nullable, c.collation_name FROM sys.columns c WHERE c.object_id=OBJECT_ID(N'dbo.UserAccounts') ORDER BY c.column_id; SELECT COUNT(*) AS Accounts, SUM(CASE WHEN u.IsActive=1 AND p.IsActive=1 THEN 1 ELSE 0 END) AS ActiveLinkedAccounts FROM dbo.UserAccounts u JOIN dbo.AgencyPersonnel p ON p.PersonnelID=u.PersonnelID;"
```

- Python XML comparison of HEAD/current form resources: all original entries
  unchanged, only `$this.Icon` added. SHA-256 baseline covers 62 protected source,
  test, tooling, database, asset, original-plan and prior-verification files;
  retained at ignored `tmp/p2-a-planning/protected.json`.
- `git diff --check`: passed before and after documentation edits; Git reported
  LF-to-CRLF notices for the edited handoff/changelog and existing Designer file.
  Final SHA-256 comparison found **all 62 protected files unchanged**. Final
  status showed only the three pre-existing branding paths plus the new plan and
  edited PROJECT_STATUS/CHANGELOG; no unexpected source or asset modifications.
- No new build, smoke test, authentication test, live password check, visual UI
  check or Designer interaction was run. P1 report results are historical evidence,
  not rerun results. The commands in the test plan are future commands.

## Decisions and approval gate

No schema incompatibility was found. The plan proposes keeping LastLoginAt
unchanged, preserving SQL username collation, keeping password verification
compatible with P1-B, and using rollback-only scratch fixtures. These choices
are included in the requested P2-A plan approval; they require no scope expansion.

Implementation and scratch-only rollback tests were explicitly approved and
executed; see `P2_A_VERIFICATION.md` for actual outcomes and the successful private
owner-password checks for both predefined accounts. P2-A is complete. The owner
subsequently approved publication of all reviewed new/edited files on `P2-A`,
including the preserved branding files; this supersedes the earlier branch proposal.
The plan's overlapping-attempt choice was resolved by rejecting additional attempts
until the active attempt finishes; logout invalidates that attempt's session result.
**Stop for explicit permission to begin P2-B planning.**

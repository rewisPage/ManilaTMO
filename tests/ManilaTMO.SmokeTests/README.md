# P0 smoke checks

## Current P4-C photo checks

The rebuilding regression gate now has **25 entries** with read-only SQL enabled,
including all previous module checks and `--photos` / `--photos-ui`. It never runs
SQL mutation suites. The owner has authorized the combined P4 checkpoint commit/push.

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File tools/Test-ImplementedModules.ps1 -IncludeReadOnlySql
dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --photos
dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --photos-ui
dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --photos-sql --allow-scratch-writes
```

The last command requires the approved P4-C rollback fixture contract. It changes
only new fictional rows in ManilaTMO_P1A_Verification, always rolls back and checks
full application/scratch fingerprints. File/UI modes generate isolated files only
under unique `tmp/p4-c/<run-id>` directories. Fault fixtures are retained, including
uncertain staging files and a test junction; do not recursively clean test roots.
New-process photo loading is read-only. The owner reviewed the updated form and
successfully attached a photo; its stored ticket/media were verified read-only.
Actual Visual Studio close/reopen actions were not independently observed. Rerun
the full gate after any future Designer save.

Current results: 15/15 file/service, 3/3 UI, 6/6 rollback SQL, full gate 25/25,
24 existing warnings/zero errors. See [P4-C evidence](../../docs/P4_C_VERIFICATION.md).
Prior ticket suites remain 33/33 rollback backend and 6/6 rollback UI on this tree.

`tools/Test-TicketPhotoCommit.ps1` without switches only describes the prepared
package. Its `-ExecuteApproved` switch requires **separate approval** of
[P4_C_COMMIT_TEST_PLAN](../../docs/P4_C_COMMIT_TEST_PLAN.md): five durable cases in
the retained isolated database, 23 new rows, four stored photographs and two source
images, all retained. The owner approved one execution on 4 December 2026:
**7/7 passed**, with all original rows preserved and no pending/staging files.
This approval is consumed; do not automatically repeat the durable suite.

## P4-A ticket backend checks

After building, run from the repository root:

```powershell
dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --tickets
dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --tickets-readonly-sql
dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --tickets-sql --allow-scratch-writes
powershell.exe -NoProfile -ExecutionPolicy Bypass -File tools/Test-ImplementedModules.ps1 -IncludeReadOnlySql
```

The current suites have 16 offline groups, six read-only application groups and
33 rollback-only scratch groups. The last requires approval of the documented
scratch contract; it verifies DB_NAME, changes only newly inserted fictional
fixtures in ManilaTMO_P1A_Verification and always rolls back. Existing application
data remains read-only, with all-ten-table fingerprints before/after. Scratch
identity allocations may advance; nothing is reseeded. The internal repository
reports StagedForVerification rather than falsely reporting a committed save.

The P4-A checkpoint's 21-entry runner included ticket offline/read-only checks but never
mutation suites. Exact evidence and limitations: [P4-A verification](../../docs/P4_A_VERIFICATION.md).
No ticket UI or actual Visual Studio check is part of P4-A.

Production commit/concurrency tests require **separate approval** of
[the isolated execution plan](../../docs/P4_A_COMMIT_TEST_PLAN.md). Preparation only:

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File tools/Test-TicketCommit.ps1
```

Default preparation does not connect to SQL. The ExecuteApproved switch creates
the fixed, previously absent ManilaTMO_P4A_CommitVerification database and runs
the separately gated isolated suite. It retains that database and test fixtures;
no deletion/reset is performed. Do not run the execution switch without approval.

The owner approved this execution on 3 December: all **11/11 isolated checks passed**.
Initial setup failed on the shared verifier's target allowlist; the isolated-only
adapter was corrected and setup resumed after verifying zero user objects. The
ResumeEmptyApproved recovery switch refuses any populated/partially installed
target. The now-populated test database is retained; do not rerun setup or delete
its fixtures. See the verification record before any further isolated execution.

## Original P0 runner

This small console executable verifies P0 behavior without a separate test-framework package. It is **not** a `dotnet test` project. From the repository root:

```powershell
dotnet run --project tests/ManilaTMO.SmokeTests
```

The default 13 checks use a fake database probe. They exercise safe failure handling, configuration reload on Retry, cancellation, missing/malformed configuration, local integrated-authentication restrictions, and exception logging including an unwritable destination and message privacy. A separate STA thread also constructs and disposes the connection form twice to check its designer constructor and repeated cleanup without displaying a window.

To also exercise the real SQL client:

```powershell
dotnet run --project tests/ManilaTMO.SmokeTests -- --sql --sql-failure
```

`--sql` loads the built `appsettings.json` through the default settings provider, asserts that `DB_NAME()` returns `ManilaTMO`, then runs the production `SELECT 1` probe. `--sql-failure` attempts loopback TCP port 1 with a one-second connection timeout and checks that the failure becomes a safe result with a diagnostic log. Neither check changes a database or stops a SQL service.

Each run prints its actual pass count, exits with code 1 if any check failed, and retains temporary JSON/log files in `tmp/smoke-tests/<run-id>/` for inspection. These checks do not verify the visual appearance or button interaction of the Windows Forms screen; record those separately.

## P2-A authentication checks

The existing P0 command and checks remain unchanged. Authentication has separate,
strict modes; unknown/extra arguments are rejected without echoing their values.
Run from the repository root after building:

```powershell
dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --auth
dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --auth-sql --allow-scratch-writes
```

`--auth` runs 25 offline groups: actual P1-B provisioning hash compatibility,
malformed hashes, input limits, eligibility, session/logout/relogin, overlapping
attempts, cancellation, operational failures, and credential privacy. The P1-B
hasher is source-linked into this test assembly only; provisioning code is unchanged.

`--auth-sql --allow-scratch-writes` runs 13 groups with normal Windows authentication.
The built configuration must target ManilaTMO. It checks both complete schemas,
then creates new synthetic personnel/accounts only inside transactions in
`ManilaTMO_P1A_Verification`. All nine fixture transactions roll back and check
for residue. No existing row is updated/deleted and no fixture is committed.
Scratch identity counters can advance. Complete account/personnel fingerprints
(including hashes/timestamps) are compared in memory on both databases; values
and fingerprints are never printed. Tests include username collation/injection,
actual SQL lookup/mapping and a safe unavailable loopback endpoint. No service
is stopped. Only reads are issued to ManilaTMO.

Results and safe diagnostics are retained under `tmp/authentication-tests/<run-id>/`.
Failures print fixed labels and exception types, never raw exception messages or
credential material. Do not run provisioning or change account passwords for tests.

### Private predefined-account check (owner-run)

Open a normal local PowerShell terminal in this repository, then run:

```powershell
dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --auth-private
```

Enter a predefined username and its existing password at the hidden prompt.
This is a read-only console verification tool, not the P2-B Login Form. It checks
successful login, displayed personnel identity, logout, relogin and preservation
of all account/personnel data. Repeat for the other account if desired.
Escape cancels; Backspace edits; passwords are limited to 128 characters.
Input/output redirection and additional arguments are rejected. Never paste the
password into chat, a command, file or environment variable, or enable terminal
transcription. Share only the PASS/FAIL outcome and whether the identity was correct.
Successful private verification saves a credential-free `private-result.txt` and
prints its local evidence directory. A format-only database check does not count
as successful password authentication. On 20 November 2026, the owner completed this
check for both `demo.encoder01` / `DEMO-P001 (Amihan Demo)` and `demo.encoder02` /
`DEMO-P002 (Habagat Demo)`. Screenshots and saved PASS evidence for both are
recorded in `docs/P2_A_VERIFICATION.md`.

## P2-B interface and navigation checks

```powershell
dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --ui
```

Runs 12 groups on a real STA WinForms message loop with synthetic in-memory
credentials and fake SQL probes/repositories; it performs no database operations.
Checks include connection failure/Retry, empty/incorrect/valid login, identity,
logout/relogin, session invalidation, pending-operation cancellation, unauthenticated
Main rejection, repeated disposal and process exit from all three screens. The
runner opens temporary test windows and closes them; three child processes use
the internal `--ui-exit-probe` mode and must exit within 20 seconds.

Safe results/diagnostics and Login/Main default/minimum PNGs are saved under ignored
`tmp/p2-b/<run-id>/`. The initial Retry test timing failure and final 12/12 pass are
recorded in `docs/P2_B_VERIFICATION.md`. Existing P0/P1 and P2-A modes are unchanged.

Manual checks: open both new forms in Visual Studio Designer; verify the named
poster PictureBoxes can accept images; run the app and privately exercise wrong
and valid credentials, identity, logout/relogin, keyboard traversal, resize and
exit. Never share passwords. The owner confirmed all three forms working on
20 November; other DPI/monitor and screen-reader cases remain unverified.

## P2-C personnel checks

After building, run from the repository root:

```powershell
dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --personnel
dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --personnel-ui
dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --personnel-sql --allow-scratch-writes
```

`--personnel` runs 15 service groups with synthetic data: session-derived ownership,
search/field validation, immutable identity API, optimistic conflicts, failure,
cancellation, overlapping operations and old-editor rejection after another login.

`--personnel-ui` runs eight groups on an STA message loop. Checks include Designer
construction, unauthorized-window closure, read-only grid/searches, profile identity,
validation/save/reload, geographic cascades, child reuse, directory refresh and
logout with dirty editors. It uses only synthetic in-memory data; it saves default/
minimum PNG captures and closes the temporary windows.

`--personnel-sql --allow-scratch-writes` runs 14 groups. The real application
database is read-only. The live target must be `ManilaTMO_P1A_Verification` before
creating two new personnel/account fixtures within one transaction. All fixture
changes roll back, and complete account/personnel fingerprints on both databases
must match their pre-test values. Scratch identity counters may advance. Tests
exercise actual SQL search escaping, own saves, nullable fields, case-only conflicts,
invalid geography, inactive personnel, mismatched account/personnel IDs and session
switches. All account values must also match before rollback. No existing seeded
row is modified and no provisioning/password change is performed.

Artifacts go under ignored `tmp/p2-c/<run-id>/`. Logs omit raw SQL exceptions and
profile inputs. Unknown personnel-mode arguments fail closed. The SQL tests reuse
existing authentication-test schema/fingerprint helpers; authentication behavior
and credentials are unchanged.

Manual checks: open PersonnelDirectoryForm and MyProfileForm in Visual Studio
Designer, then privately sign in as each predefined account. Verify directory
searches, correct own identity, address cascades, keyboard/resizing, logout with
child windows open and preserved Main poster controls. Avoid saving demo-data
changes for verification; persistence is tested with rollback-only fixtures.
The owner confirmed opening/checking both new forms and that they work on
21 November. This is overall confirmation, not individual results for every
checklist item; see `docs/P2_C_VERIFICATION.md` for verification limits.

## P3-A driver checks

After building the solution, run from the repository root:

```powershell
dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --drivers
dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --drivers-ui
dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --drivers-sql --allow-scratch-writes
```

The service mode runs 16 groups covering all credential types, required/length/
contact validation, exact field errors, ordinary/leap birthdays, normalization,
geographic/type eligibility, immutable license, optimistic conflicts, deactivation,
active-only lookup, sessions, overlap/cancellation and safe diagnostics.

The UI mode runs 10 groups on an STA message loop using fake repositories and
synthetic data. It covers named Designer controls, unauthorized closure, grid
search/clear, edit/new validation and save, province cascades, inactive view,
owned-child reuse/logout, late results and retry. It saves default/minimum PNGs.

The SQL mode runs 18 groups against the existing schema. ManilaTMO is read-only.
New scratch driver/actor/vehicle/ticket/charge fixtures are created only inside
rollback-only transactions after asserting ManilaTMO_P1A_Verification. Existing
rows in all ten tables are fingerprinted before and after, including before fixture
rollback, without printing private values or hashes. Scratch identity counters
may advance. Actual SQL coverage includes all required searches, birthday/leap
boundaries, type-aware identifiers, duplicates, geography, FK/ZIP rejection,
immutable license trigger, conflicts, actor checks, deactivation retaining historical
links and unavailable-endpoint handling. Missing --allow-scratch-writes exits 1
before database access. No provisioning, password reset, seed changes or commits.

Evidence is retained under ignored tmp/p3-a/<run-id>/. The report is
docs/P3_A_VERIFICATION.md. Existing P0/P1/P2 test modes remain available unchanged.

The owner confirmed overall form review on 24 November and approved the local
P3-A checkpoint commit. Individual manual checklist outcomes were not enumerated.
For future reviews, open both driver forms in Visual Studio Designer,
verify ordinary layout/control editing, privately sign in, check all searches,
address cascades, validation/confirmations, resizing/tab order and logout with an
editor open. Cancel mutations against demo records; SQL persistence is already
tested on rolled-back scratch fixtures. Constructor tests do not establish an
actual Visual Studio Designer round-trip. P3-B was subsequently approved as recorded below.

### P3-A read-only grid check

P3-A follow-up (27 November): the driver UI suite now checks the typed Designer
BindingSource, exact column bindings and displayed license/name/age cells. UI
exceptions fail the test instead of waiting on a modal exception dialog. Close
and logout tests cover BindingSource teardown. For a read-only live-data check:

```powershell
dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --drivers-ui-sql
```

This separate mode opens the real driver list against the configured application
database and checks Active/All/Inactive row counts and displayed cell values. It
uses a test in-memory session, does not log in or modify records, and prints only
counts. It is not a password/authentication test. Normal Windows SQL access is
required. See the 27 November P3-A verification follow-up for actual results.

## P3-B vehicle checks

```powershell
dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --vehicles
dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --vehicles-ui
dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --vehicles-sql --allow-scratch-writes
```

The service mode runs 15 groups: plate normalization/character rules, required
fields, fixed owner, protected plates, legacy plate casing, inactive-owner edits,
status/search semantics, snapshots, session isolation, cancellation and safe errors.
The UI mode runs 12 groups on a real STA message loop with synthetic repositories.
It checks named Designer controls and eight column bindings before/after loading,
exact owner lookup and invalidation, search/Clear, read-only modes, save freezing,
uncertain registration reconciliation, stale edits, retry, child reuse and logout.
Default/minimum PNGs and safe logs are saved in ignored `tmp/p3-b/<run-id>/`.

The SQL mode runs 20 groups, using the production queries and only new synthetic
scratch fixtures. It checks `ManilaTMO_P1A_Verification` before writes and rolls
back all fixtures. It never commits or updates existing demo rows. All ten tables
are fingerprinted before/after, including existing rows before rollback. Application
reads use `ManilaTMO`; scratch identity counters may advance. Missing the explicit
write gate exits 1 before database access. Shared driver SQL fixture/fingerprint
helpers retain their original default behavior.

SQL coverage includes registration, duplicate active/inactive plates, missing and
newly inactive owners, both exact searches, literal injection/wildcard inputs,
permitted corrections, immutable owner, case-only conflicts, actor eligibility,
late/deleted ticket references, independent owner/violating driver, preserved
charges and safe failure. A separate scratch connection verifies owner-lock
contention through an exclusive SELECT; it changes no existing owner values.
The late-ticket test inserts a reference after loading the editor snapshot, within
the rollback transaction. It is not a simultaneous two-session committed race.

Owner review is pending for actual Designer edit/save/reopen and interactive
confirmation, keyboard, resizing and logout behavior. Constructor/binding tests
alone do not establish a Designer round-trip. Cancel changes to existing demo data.
Full evidence and the pre-existing application seed-value discrepancy are in
`docs/P3_B_VERIFICATION.md`. P3-C was subsequently approved as recorded below.

## P3-C violation checks

```powershell
dotnet build ManilaTMO.sln --no-restore --no-incremental -c Debug
dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --violations
dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --violations-ui
dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --violations-sql --allow-scratch-writes
```

Service: 14 groups for normalization, fields/categories, decimal precision,
referenced code, conflict/deactivation, paging, session/cancellation and safe errors.
UI: 10 groups with a real STA message loop and synthetic repositories, including
1,000-row/20-page binding, legacy/inactive editors, validation, uncertain create
reconciliation, Main reuse and logout. Default/minimum captures are in `tmp/p3-c`.
SQL: 17 groups using production repository queries; existing demos are read-only.
New fictional scratch rows/charges and 1,000 scale records always roll back; identity
counters can advance. Both databases' existing values across all ten tables are
fingerprinted; no existing sample is modified, committed or re-seeded. The exact
database name and explicit write flag guard mutation access. No PDF data is used.

Historical snapshot tests change only a new fixture's current name/fine and verify
the fixture ticket's recorded name/fine/sum remain unchanged, including a deleted
ticket. Late-reference checks add a charge after loading the editor snapshot;
these are not simultaneous committed two-session race tests. SQL count and page
queries show a live catalog rather than a frozen snapshot across navigation.

Actual Designer save/reopen and interactive confirmation remain owner-review steps;
constructor tests cannot establish an IDE round-trip. See `docs/P3_C_VERIFICATION.md`
for executed commands, evidence and the pre-existing application seed discrepancy.
Do not begin P3-D or import the compiled reference PDF without separate approval.

Run all implemented modules after form/module changes: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File tools/Test-ImplementedModules.ps1 -IncludeReadOnlySql`. The SQL option checks driver/vehicle displayed values without mutation suites. Logs/results are saved under ignored tmp/regression-* directories.

P3-D: use --enforcers, --enforcers-ui, or --enforcers-sql --allow-scratch-writes with the existing dotnet run command. SQL uses new rollback-only scratch fixtures and fingerprints existing rows. The full gate now includes enforcer service/UI checks. See docs/P3_D_VERIFICATION.md.

## P3.5 catalog verification addition

`--catalog` checks the approved five-record snapshot against the reviewed manifest
and existing service validation. It is included in the full regression runner.
`--catalog-sql --allow-scratch-writes` validates the import against
ManilaTMO_P1A_Verification using rollback-only transactions; it checks exact SQL
payload values, duplicates/conflicts, partial and matching reruns, boundaries,
all-ten-table preservation and real list/editor bindings. It requires no existing
MTMO-REF- records in scratch and never removes them to satisfy that precondition.
See [P3.5 import instructions](../../database/p3-5/README.md).

After the separately approved application import, `--catalog-deployed-sql` checks
all exact active references in both approved datasets, real list/editor bindings, SQL constraints and
all-ten-table preservation without writing application data. It requires the
imported references to exist; no SQL mutation permission flag is needed.

The expanded catalog adds `--catalog-expansion` to the offline full gate.
`--catalog-expansion-sql --allow-scratch-writes` runs rollback-only scratch checks
for 47 additions, matching/partial/conflicting imports, exact data and Next/Previous
navigation across 50 + 2 rows. `--catalog-expansion-deployed-sql` verifies all 52
active application references, the three inactive demos and their historical links,
actual list/editor bindings and data preservation. Neither deployed mode saves or
deactivates records. Screenshots of both pages are saved in each test evidence folder.
## P4-B Ticket Entry checks

The regression runner includes `--tickets-ui` and, with `-IncludeReadOnlySql`,
`--tickets-ui-readonly-sql`. UI checks run in an STA message loop and exercise
actual controls, explicit grid cell bindings, paging, review, save guards,
reconciliation, stale async results, owned-window reuse and logout. Screenshots
at normal/minimum sizes are saved under `tmp/p4-b/<run-id>/`; they do not prove
a successful Visual Studio Designer save/reopen.

```powershell
dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --tickets-ui
dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --tickets-ui-readonly-sql
dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --tickets-ui-sql --allow-scratch-writes
```

The last command is the approved P4-B rollback-only contract: unique fictional
fixtures inside an outer transaction in `ManilaTMO_P1A_Verification`, no durable
ticket, original row fingerprints checked, unconditional rollback. It checks
changed catalog fines, a two-charge UI submission and duplicate-number handling.
StagedForVerification must never be displayed as a confirmed saved ticket.

The separate `--tickets-ui-commit-sql --allow-isolated-writes` package was approved
and executed once: **6/6 passed**. See
[the bounded contract and results](../../docs/P4_B_COMMIT_TEST_PLAN.md). Its guarded wrapper is
`tools/Test-TicketUiCommit.ps1 -ExecuteApproved`; neither durable nor rollback
mutation modes run inside the general regression gate. Retain existing isolated
fixtures; never rerun database creation/reset or delete them as cleanup. Do not
automatically repeat this fixture-creating package under the consumed approval.

See [P4-B verification](../../docs/P4_B_VERIFICATION.md) for actual commands,
results, corrected failures and the owner's reported successful form review.

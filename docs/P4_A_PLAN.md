# P4-A plan - ticket recording services and SQL transactions

3 December 2026 (Asia/Manila). **Plan approved; backend implementation and verification
complete, including the separately approved isolated commit/concurrency tests.**

The owner approved this plan in the current chat. See [actual verification](P4_A_VERIFICATION.md)
and the [completed isolated execution contract](P4_A_COMMIT_TEST_PLAN.md). The original
proposal and planning evidence below are retained as the implementation contract;
their planning-stage approval statements are historical.

The owner's attached Phase P4 brief divides the work into independently approved
P4-A backend, P4-B interface and P4-C photographs/integration. This plan authorizes
nothing by itself. No Ticket Entry Form, navigation change, photograph handling,
P5 maintenance/search screen or P6 report is included in P4-A.

## Reviewed basis and current checkpoint

Reviewed AGENTS.md, PROJECT_STATUS.md, CODEX_START_HERE.md, CHANGELOG.md, the approved
System_Planning_Analysis.md, text from both Case_Study_7.pdf pages, P3 consolidated,
P3-D and P3.5 verification, the expansion review and relevant earlier P3 evidence.
Inspected the actual schema/guards, repository/service/session/lookup contracts,
logging, existing SQL fixtures, smoke-test dispatch and regression runner.

The professor's five modules, mandatory searches and ten lists remain the course
requirements. Multiple charges, paper ticket identity, separate enforcers,
Manila-only incidents and photographs are approved adaptations. Ticket retrieval,
editing/deletion and reports remain later phases. National coursework catalog
references are not certified Manila ordinance rates; offense tiers remain manual.

- Current branch: clean `main` at `de5066be36664688426911b44eaaa0d50bc03926`.
- Live origin/main matches that hash. Live origin/P3-D is
  `eccd75deed67f9daadf6a600821f13314cc0195f`.
- The P3.5 expansion and owner UI/resources/assets are included. Only three
  documentation files differ between that P3-D checkpoint and current HEAD.
- Proposed implementation branch: `codex/p4-a-ticket-recording`, starting from
  verified main after approval and another working-tree/remote check. Not created.
- Fresh read-only application inspection: 10 tables, 55 definitions, 52 active,
  3 inactive demos, 897 Manila barangays, one ticket and two historical charges.
  `DEMO-T001` retains incident time 2026-09-15 10:30:00, EncodedAt
  2026-11-17 20:57:41 and snapshots PHP 100.00/250.00, total PHP 350.00.
- Full deployed schema verification passed: 10 PKs, 13 FKs, 11 UQs, 26 CHECKs,
  18 defaults and COMPLETE guard/index contract. Total rows: 42,083;
  TrafficEnforcers currently has 3 rows. Do not assume older overall row counts.
- Fresh full build: 22 warnings, zero errors. Warnings are 11 CS8600, 9 CS0414
  and 2 CS8602 in existing Designer files. No source corrections were made.
- Known historical application Drivers seed mismatch remains a limitation;
  seed acceptance was not rerun and no reset was attempted.

## Proposed types and boundaries

Keep the existing single .NET 8 WinForms project with Models/Services/Data folders
and Microsoft.Data.SqlClient. No packages, tables, constraints or schema changes.

| Proposed type | Responsibility |
|---|---|
| `TicketCreateRequest` | Immutable copy of physical number, driver/vehicle/enforcer IDs, incident timestamp, location ID, street/landmark, three independent flags, optional remarks and selected charges |
| `TicketChargeSelection` | ViolationID and the name/fine reviewed by the caller; expected values detect stale selection, never supply persisted snapshots |
| `TicketChargeSnapshot` | Saved ViolationID, exact recorded name and decimal fine |
| `TicketSaveReceipt` | Saved ID/number, encoder ID, incident and encoding times, charge snapshots and computed total |
| `TicketSaveStatus` / `TicketSaveResult` | Success, validation failure, conflict, session ended, busy, confirmed cancellation, technical failure and uncertain outcome; field errors and reconciliation requirement |
| `TicketReconciliationResult` | Matching stored ticket, conflicting existing number, confirmed absence after synchronization, or unresolved result |
| `TicketService` | Session-bound validation, lookup composition, one-save-at-a-time guard, save/reconciliation orchestration and safe error mapping |
| `ITicketRepository` / `SqlTicketRepository` | Transactional eligibility checks, header/charge insert, persisted receipt and narrow number reconciliation |

The public request excludes EncodedByPersonnelID, EncodedAt, TotalFine, deletion
metadata and an arbitrary photo path. P4-A stores PhotoRelativePath as NULL.
Save results represent actual persistence state; a later logout must not relabel
an acknowledged commit as a confirmed rollback.

## Validation and lookup reuse

- Propose ticket normalization as trim plus invariant uppercase, 1-40 printable
  ASCII characters containing at least one letter/digit, with no control characters.
  This follows existing identifier conventions, not an invented official ticket mask.
  Preserve internal spaces/punctuation. This application policy needs plan approval;
  SQL itself permits a wider VARCHAR character set. Do not normalize existing rows.
- Required street/landmark: trimmed, nonblank, maximum 200 UTF-16 code units.
  Remarks: optional, maximum 500; empty becomes NULL. Reject inappropriate control
  characters; permit normal line breaks in remarks. Reject invalid/nonpositive IDs.
- Require at least one distinct positive ViolationID; reject duplicates explicitly,
  rather than silently deduplicating. Copy the input collection before awaiting.
- Reuse DriverService.ActiveDriversAsync for exact license lookup and
  VehicleService.SearchAsync with active status and exact plate lookup.
  Vehicle results already display owner name/status. Do not test owner IsActive
  when validating an active ticket vehicle. The violating driver must independently
  be active and can differ from that owner.
- Reuse enforcer badge/name search, explicitly filtering active rows. FindBadgeAsync
  can return an inactive record, so exact lookup alone is not eligibility evidence.
- Reuse ViolationService.SearchAsync/ActiveViolationsAsync and ViolationPage.
  Expose page and total through the ticket lookup contract; never return only the
  default first page as if it were the complete catalog. Test all 52 current active
  definitions, including page 2, plus more than 100 synthetic matches. Preserve full
  descriptions, names, manual offense tiers and national coursework labels.
- Reuse IGeographyRepository through SqlPersonnelRepository. Ticket lookup fixes
  Manila city code `1380600000`; SQL rechecks the chosen row by ID and city code.
  Existing nationwide residential lookups remain unchanged. No runtime network API.
- Treat incident DateTime as a Manila wall-clock value, explicitly normalize to
  the deployed DATETIME2(0) precision, and reject inappropriate DateTime kinds
  rather than silently applying the workstation timezone. Use an injectable UTC
  clock plus eight hours for service validation. The SQL transaction rechecks
  against server UTC plus eight hours; EncodedAt comes from the existing SQL default.
  Test second boundaries, host timezone independence and client/server clock skew.
  No arbitrary minimum incident year beyond SQL representability is introduced.

## Authenticated attribution and logout

Capture the exact AuthenticatedSession instance at service creation, as existing
master-data services do. Obtain both account and personnel IDs from that instance;
never accept a form-supplied encoder. Subscribe to SessionEnded and link its
cancellation token to every operation. Check session identity before work and
before commit admission. The SQL transaction checks the account-to-personnel link
and both active flags while holding locks through completion.

Add a small internal SessionContext operation/commit-admission mechanism, using
its existing gate/generation, so invalidation and permission to start commit have
a defined order. Do not hold its monitor across an awaited SQL operation. A service
created for one session cannot be reused after logout, including relogin to the
same account with a new session instance. Extend authentication regression tests.

If logout wins before commit admission, cancel and roll back. Once commit has
been admitted/dispatched, cancellation cannot promise that the server did not
commit. Resolve that case as acknowledged success or uncertain outcome, always
attributed to the original actor; suppress stale UI completion in P4-B. No operation
may obtain the replacement session's identity midway through a save.

## Transaction and SQL query plan

All statements use explicitly typed parameters and one connection/SqlTransaction.
Do not reuse master repository write methods that start independent transactions.
Use bounded connection/command timeouts and explicit rollback/disposal.

1. Validate/copy input and capture the actor before connecting. Open the configured
   local database; begin the transaction before authoritative eligibility reads.
2. Read/check account and personnel, driver, vehicle, enforcer and geography.
   Use HOLDLOCK for eligibility/name/fine reads; use UPDLOCK/HOLDLOCK for geography
   to match the existing ticket-location trigger. Hold protection until transaction
   end. Use a fixed acquisition sequence, and read selected violations in ascending
   ID order. Do not lock every catalog row or filter by vehicle-owner activity.
3. Check every selected active catalog row and compare its current name/fine with
   the reviewed expectation. If changed, return a conflict for refresh/review with
   no ticket. Expected values are never inserted into historical columns.
4. Optionally precheck the normalized number across ALL tickets, including deleted.
   This is only helpful feedback; `UQ_Tickets_TicketNumber` remains the final race
   protection. No hard-coded prefix or generated replacement number.
5. Insert the header with server-default EncodedAt, NULL photo, and default deletion
   metadata. Because Tickets has enabled triggers, use `OUTPUT ... INTO` a local
   table variable followed by SELECT (not bare OUTPUT to the client).
6. Insert each charge with `INSERT ... SELECT` from its locked active catalog row.
   Copy ViolationName/FineAmount directly into the recorded fields. Verify every
   expected insert and the final count; fail the entire save if any row is absent.
7. Read receipt values and `SUM(FineAmountAtRecording)` inside the transaction.
   Keep the receipt private until commit acknowledgement. Check cancellation and
   session commit admission, then commit once. Publish success only after acknowledgement.
8. On error before a confirmed commit, explicitly roll back where possible. A
   rollback failure does not replace the original error; it increases uncertainty.
   Never use a cancelled request token as the sole means of executing cleanup.

Existing immutable-number, Manila-location and hard-delete guards stay enabled.
SQL uniqueness covers case-insensitive variants and soft-deleted rows. The composite
charge UQ provides a second duplicate-charge defense. Names/fines are decimal
snapshots, never joined back to the live catalog to recalculate old tickets.

Eligibility reads held until commit prevent a concurrent deactivation or fine
edit from slipping between validation and persistence. A change that commits first
is observed and rejected/refreshed; a change attempted after the locks must wait.
Earlier repositories and triggers do not all acquire locks in the same order,
so deadlocks remain possible even with consistent new-ticket ordering. Treat a
deadlock victim as a rolled-back failure, use bounded waits, and require an explicit
review/retry rather than automatic write retries. Verify this with actual SQL tests.

## Failure, cancellation and uncertain completion

- Known validation/eligibility failures: field-specific feedback, no save.
- SQL 2601/2627: distinguish ticket-number uniqueness from any unexpected constraint
  violation; do not label every uniqueness failure a duplicate physical number.
- SQL 547 or existing trigger rejection: safe rule/conflict feedback and rollback.
- Connection failure before transaction work: known technical failure, safe to retry
  after connectivity is restored. Do not expose raw provider exception text.
- Cancellation before commit plus confirmed rollback: cancelled, not saved.
- Lost connection/timeout/cancellation during commit, or inability to establish the
  final outcome: uncertain, requiring number reconciliation. No automatic retry.
- Reconciliation uses a fresh authenticated read and the original normalized number,
  including deleted tickets. Use normal locking, never NOLOCK, so an in-flight
  transaction cannot be mistaken for confirmed absence. A blocked/timed-out lookup
  remains unresolved. Retain the pending attempt's immutable request and captured
  charge values; compare actor, header fields and complete charge set/snapshots.
- Matching evidence can report the complete ticket as present. A differing existing
  row is a conflict, not permission to edit/delete it or claim this attempt saved it.
  Without a new durable request-ID column, an identical competing request cannot
  always be distinguished; report matching persistence, not invented provenance.
  Only confirmed absence allows a deliberate retry using the SAME number; SQL
  uniqueness still arbitrates races. Reconciliation is a P4 save-recovery method,
  not a P5 search/history UI.
- Reuse FileExceptionLogger with fixed technical context. Its existing omission of
  exception messages/Data protects against credential and personal-data leakage.

## Test contract proposed for approval

No mutation tests have run in this planning task. Code approval must explicitly
cover the following rollback-only contract, or test execution will wait separately:

- Target only `ManilaTMO_P1A_Verification`, verified through DB_NAME immediately
  before writes; require the existing `--allow-scratch-writes` gate and complete
  schema validation. ManilaTMO remains read-only.
- Insert uniquely named fictional fixtures inside a harness-owned transaction.
  Modify only those newly inserted fixtures, never the existing demonstration
  ticket, imported definitions, staff accounts or password hashes.
- Use a repository test seam sharing the real transactional SQL body, with rollback
  to a savepoint where the transaction remains committable. If SQL dooms the outer
  transaction, roll it all back and start a fresh fixture transaction.
- Always roll back in finally; compare all ten tables' pre-existing values before
  and after, plus the application baseline. Hash privately; do not output credentials.
  Identity allocations can advance under rollback; do not reseed to conceal this.
- Add deterministic service/transaction fault injection internal to the test
  assembly, not public production switches. Exercise failure after the header and
  after the first charge, not merely failures before any insert.

| Coverage | Expected acceptance evidence |
|---|---|
| Valid two-charge creation | Exactly one header/two distinct details; exact names/decimal fines and summed total; independent incident/encoding timestamps; flags/remarks/null photo |
| Ticket identity | Missing/overlength/control input rejected; normalization consistent; duplicate and case variants rejected, including a new soft-deleted fixture; immutable-number guard retained |
| Charge validation | Empty/duplicate/nonexistent/inactive selections rejected; no header or details left on failure |
| Master eligibility | Each missing/inactive driver, vehicle and enforcer rejected independently; different driver/owner accepted; active vehicle with inactive owner accepted |
| Catalog change/history | Changed reviewed name/fine requires refresh; new snapshots use locked catalog values; editing/deactivating only fixture definitions leaves fixture historical snapshots unchanged |
| Geography/time | Outside-Manila and missing location rejected; 897 deployed Manila choices available read-only; second boundaries/future dates/timezone independence checked |
| Session | No session, inactive account/personnel, mismatched link, logout/relogin, delayed completion and repeated submissions cannot misattribute/create duplicates |
| Atomicity | Failure after header or first charge leaves zero attempted ticket rows; prerequisite change before eligibility check causes full rollback; locks prevent later interleaving |
| Cancellation/errors | Pre-connect, mid-transaction, pre-commit and commit-boundary cases; connection refusal, timeout, deadlock and rollback failure mapped without crashing |
| Reconciliation | Matching, conflicting, deleted, absent, still-blocked and unavailable outcomes; no blind retries or false success |
| Full catalog | Real read-only 52 active/3 inactive check; second page reachable; synthetic >100 definitions and filters do not silently truncate |
| Preservation | Existing application and scratch rows unchanged; demo snapshots remain 100/250; schema and owner assets preserved |

**Commit/concurrency evidence boundary:** An injected outer rollback transaction
does not exercise the real production COMMIT path or prove cross-connection races.
Prepare a separately reviewable isolated test contract for actual committed fixtures,
production commit acknowledgement and simultaneous connections. Prefer a dedicated
disposable database with exactly the existing schema, with its creation and narrowly
scoped teardown explicitly approved. No such database is authorized or created now.
Do not commit fixtures into either existing database and attempt hard-delete cleanup:
Tickets correctly prevents that. If this additional execution is not approved,
record real-commit/concurrency verification as outstanding, not a pass.

## Files proposed after approval

Create under `src/ManilaTMO.WinForms/`:

- `Models/TicketRecord.cs` (request, selections, receipt, result/status types).
- `Data/ITicketRepository.cs` and `Data/SqlTicketRepository.cs`.
- `Services/TicketService.cs` (lookup composition, validation and recovery).

Modify `Services/SessionContext.cs` only for the additive session/commit admission
contract; extend existing authentication tests to prove old behavior remains intact.
Use existing lookup repositories without altering their management forms. No Main,
Designer, resource, asset, settings, package or original planning-document edit.
Composition into application navigation belongs to P4-B.

Create `tests/ManilaTMO.SmokeTests/TicketTests.cs` and `TicketSqlTests.cs`; add test
dispatch in its Program.cs and offline/read-only modes to tools/Test-ImplementedModules.ps1.
The regression runner must never invoke mutation suites. Add test/run instructions
to tests/ManilaTMO.SmokeTests/README.md and the root README as appropriate.

Create docs/P4_A_VERIFICATION.md only after implementation, recording actual evidence
and limitations. Update this plan's status, PROJECT_STATUS.md and CHANGELOG.md.
Any isolated commit-test support will be concretely scoped and separately reviewed
before database-changing execution. No schema migration is proposed.

## Commands to run after implementation (not current results)

From the repository root:

```powershell
dotnet build ManilaTMO.sln --no-restore --no-incremental -c Debug
dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --tickets
dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --tickets-readonly-sql
powershell.exe -NoProfile -ExecutionPolicy Bypass -File tools/Test-ImplementedModules.ps1 -IncludeReadOnlySql
```

The ticket modes are proposed, not existing commands. After scratch execution
approval, run `--tickets-sql --allow-scratch-writes` and the relevant existing auth,
personnel, driver, vehicle, violation and enforcer rollback SQL suites, separately.
Run the existing dictionary, SQL syntax and complete live schema checks; compare
the full warning baseline and all preservation evidence. Record every failure and
rerun, not just final success. No P4-A UI/Designer acceptance is possible because
the new form belongs to P4-B.

## Actual planning commands and results

- `Get-Content` / `rg` reads inspected the attached brief and repository sources;
  large combined outputs were truncated, followed by narrower targeted reads.
- Bundled Python `-X utf8 -c` with `pypdf.PdfReader` extracted both case-study pages,
  exit 0. This was text review, not a new PDF render or visual-layout verification.
- `git status --short --branch`, `git log -5 --oneline --decorate`, `git remote -v`:
  clean main and recorded checkpoint. `git diff --name-status eccd75d HEAD` showed
  only CHANGELOG.md, P3_5_VERIFICATION.md and PROJECT_STATUS.md.
- `git ls-remote origin refs/heads/main refs/heads/P3-D`: restricted attempt failed
  to connect to GitHub, exit 1; normal-access read-only retry exit 0, hashes above.
- `sqlcmd -S '.\SQLEXPRESS' -E -C -b -l 5 -t 15 -d ManilaTMO -Q <SELECT-only inspection>`:
  restricted attempt exit 1 (ODBC encryption/SSPI/connection errors); identical
  normal-access retry exit 0. Read sys.tables, ticket column metadata, ticket
  indexes/triggers, catalog counts, Manila count, ticket timestamps and snapshots.
  No passwords/account hashes were queried or printed by this inspection.
- `sqlcmd -S '.\SQLEXPRESS' -E -C -b -l 5 -t 30 -i database/verification/001_schema_metadata.sql -v DatabaseName=ManilaTMO SchemaStage=COMPLETE`:
  exit 0; full deployed schema/guard contract and exact counts above. This existing
  read-only verifier uses SQL-local table variables, not persistent data writes.
- `dotnet build ManilaTMO.sln --no-restore --no-incremental -c Debug`: exit 0,
  22 existing warnings / zero errors. Build output is not a regression-test pass.
- Before documentation, `git diff --check` exit 0 and status remained clean.
- Final documentation `git diff --check` passed; `git diff --stat` and
  `git status --short --branch` showed only the status/changelog updates and new
  P4_A_PLAN.md. Bundled Python checked the new plan's whitespace and local Markdown
  links in all three documents: PASS, exit 0.

No regression suite, mutation test, SQL import, seed reset, UI/Designer interaction,
branch creation, staging, commit, push or merge was performed. No source/SQL/assets
changed. P3.5's 19/19 gate remains historical; it was not rerun here.

## Approval boundary

Approve P4-A implementation against this plan before coding. State whether approval
also covers the rollback-only scratch contract above; otherwise those executions
remain gated. Actual commit/concurrency database tests require their separately
prepared execution approval. Publication needs separate approval. After P4-A
verification, stop for owner review and explicit P4-B authorization.

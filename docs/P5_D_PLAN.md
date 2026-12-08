# P5-D — Final integration, regression testing and handoff

**Execution authorized, 6 December 2026:** owner stated, "I approve executing
the P5-D plan." This supersedes approval-pending wording below and includes the
specified ordinary rollback-only test contract. Durable packages, publication
and P6 remain excluded. Original planning text is preserved.

Prepared **6 December 2026 (Asia/Manila)**. **Planning only; implementation and
test execution await owner approval.** The owner requested: "Great, start creating
the P5-D implementation plan." This authorizes this plan after finalized P5-C.
It does not authorize P6 or publication. Preserve all P5-A/B/C files uncommitted
and unpushed for the owner's later combined publication.

## Authority, scope and baseline

[Case_Study_7.pdf](Case_Study_7.pdf) remains the course authority.
[System_Planning_Analysis.md](System_Planning_Analysis.md) is the approved scope;
retain its [CS], [AG], [DES] and [DEF] distinctions. This phase integrates and
verifies FR-001/002/005, FR-020–031, the ticket-list portion of FR-042, and
FR-050–052. It adds no business module. Reports/PDF export (FR-040/041), dashboard,
audit log, payments, account provisioning, roles, restoration and hard deletion
remain outside this phase. No schema, table, column or password-format change.

The uploaded P5 brief requires "My approval of its implementation plan before
coding" and acceptance of verification before the next sub-phase. Its P5-D
requirements are the integration and evidence contract below. Existing plans
and phase evidence remain preserved:
[P5-A](P5_A_VERIFICATION.md), [P5-B](P5_B_VERIFICATION.md),
[P5-C](P5_C_VERIFICATION.md).

- Branch: `codex/p5-a-ticket-retrieval`. HEAD:
  `a5efa7e002ae41b588e83f9494b22b25f40392c6` (P4).
- Planning entry: all **218** source/test/tool/database files in
  `tmp/p5-c/post-durable-source-manifest.json` matched. Pending owner Designer,
  resource, asset and P5 implementation changes are the starting tree.
- Latest actual rebuilding gate: **34/34**, no timeouts, **24 existing warnings,
  zero errors**, `tmp/regression-20261206-120150-201813c5/`.
  These are earlier P5-C results, not P5-D verification.
- P5-C durable package passed **8/8 in one run** on 6 December. Retain tickets
  19–21 and all 19 new isolated rows, four generated images and
  `tmp/p5-c/durable-20261206.started`. Its execution approval is consumed.
- P5-B durable evidence includes an initial **5/7** run interrupted by a helper
  path guard failure and a corrected retained-fixture continuation **4/4**.
  Do not relabel these as a single 7/7 or 9/9 run.
- Earlier owner reviews are recorded as reported. They do not establish an
  independently observed Visual Studio Designer save/close/reopen round trip.

## Implementation sequence after approval

1. Inspect Git status/diff, current source and all prior verification reports.
   Capture a fresh file manifest and actual local database/media baseline.
   Resolve any change since this plan before interpreting it as a regression.
2. Run the existing full rebuilding gate with read-only SQL to establish current
   results and warnings. Retain every log and failure; do not weaken assertions,
   reset owner files or change Designers to hide warnings.
3. Map existing test coverage to the matrix below. Add only missing integration
   scenarios and the safe orchestration needed to reproduce them. Retain the
   WinForms .NET 8 Forms/Services/Data/Models separation.
4. Reproduce any integration defect, apply a minimal repair within existing
   P5 behavior, and validate it. Broader features or schema changes require a
   revised proposal. Do not rewrite working modules speculatively.
5. Run the complete applicable verification package below on the final tree.
   The general gate remains free of SQL mutation modes. Run approved scratch
   suites separately and sequentially, with before/after preservation checks.
6. Prepare actual results and the final manual-review checklist. Record only
   the owner's reported actions. If a Designer is saved, closed and reopened,
   rerun the full rebuilding gate against the resulting tree.
7. Produce P5-D and consolidated P5 verification, update handoff/test docs, and
   prepare a checkpoint proposal. Stop for owner acceptance; do not start P6.

## Integration scenarios and evidence

| Requirement | Scenario and acceptance | Evidence |
| --- | --- | --- |
| Authenticated navigation | Main → Tickets → New, Details, Edit, Delete routes use the current session; repeated actions reuse the intended window. Different ticket windows retain their own identity. | Automated STA UI tests of actual navigation/form lifecycle, plus manual interaction |
| P4 creation preserved | Required inputs, active selectors, duplicate ticket numbers including deleted tickets, atomic header/charges, optional photo and uncertain outcomes retain P4 behavior. Confirmed create refreshes the open list. | Existing P4 suites; integrated create/read scratch case; simulated confirmed UI callback explicitly labelled |
| Create/edit/delete refresh | Preserve applied filters rather than unsent filter edits. Preserve valid selection, clamp an emptied final page, remove records that no longer match, close a deleted ticket's details, refresh matching details after edit. A refresh failure must not imply a successful write failed or invite repetition. | UI tests with controlled completion/failure and final manual search/paging review |
| Window ownership and drafts | Closing/reopening the list does not discard a separately owned editor or pending outcome. Repeated edit/delete actions follow existing per-ticket window policy; an open editor is not silently discarded to delete. | MainForm lifecycle and cross-window tests |
| Logout and late callbacks | Logout invalidates/closes every protected ticket window. Delayed search/detail/save/delete/password callbacks cannot repopulate disposed forms or act for a later login. Test cancellation, close, logout and relogin with controlled async completion. | Session/service tests and actual form tests; manual logout with an open window |
| Historical references and fines | Inactive historical master records remain readable; new selections enforce eligibility. Unchanged charges keep original names/fines; new charges use validated current values; totals sum snapshots. TicketNumber stays immutable. | Existing P4/P5-B suites and one integrated scratch lifecycle |
| Password-confirmed deletion | Current account/session and current password, expiry/single use/cooldown, intention, stale snapshot conflict and uncertain-result reconciliation retain P5-C behavior. Only deletion metadata changes; charges, original encoding, UpdatedAt and photo remain. | Existing P5-C service/UI/rollback suites; integrated edit→delete snapshot test |
| Default retrieval | Ordinary searches exclude deleted tickets; historical details do not lose inactive references. Required ticket/violation/date/location filters, paging and selected identity remain correct. | P5-A tests and integrated read after deletion |
| Photographs | Preview is readable; keep/replace/remove preserves existing-file protections. Cancellation, failure and uncertain outcomes do not remove prior media. Soft deletion retains stored media. | Existing photo/P5-B/P5-C tests, protected-file hashes and manual preview |
| Prior modules and Designer | Auth, personnel, drivers, vehicles, violations, enforcers and catalog retain behavior. Explicit grid columns, DataPropertyName and typed Designer BindingSources initialize/dispose correctly and display populated driver/vehicle cells. | Full regression gate with read-only SQL; actual IDE review recorded separately |

Use deterministic completion controls instead of timing-only assertions.
Retain the existing distinction between cancellation before write admission and
an already admitted operation; do not promise logout reverses a committed write.
Exact snapshot comparison retains its documented ABA limitation; no RowVersion
or other schema extension is introduced.

### New integrated SQL scenario

Use only newly inserted fictional scratch dependencies and tickets. Within an
outer transaction, create header/charges, retrieve/search, edit fields/charges,
retrieve updated snapshots, password-confirm and soft-delete, then assert ordinary
search exclusion and exact preservation of historical fields/charges/photo path.
Include stale pre-edit delete evidence rejection and duplicate ticket-number
rejection after soft deletion. Use existing transaction-aware repository seams.
Always rollback, including on failure.

`StagedForVerification` means transactionally staged, **not committed**. Never
convert it into a real commit result or finalize a photograph on that basis.
UI confirmed-save/refresh tests may use explicitly identified fake services.
Those tests establish UI orchestration, not durable SQL or filesystem atomicity.
Existing separately approved durable evidence establishes its documented cases;
new durable coverage, if necessary, requires a separate concrete execution plan.

## Proposed files

| Area | Planned change |
| --- | --- |
| `tests/ManilaTMO.SmokeTests/TicketIntegrationTests.cs` | New missing session/navigation/refresh scenarios, using existing helpers where suitable |
| `tests/ManilaTMO.SmokeTests/TicketIntegrationSqlTests.cs` | New guarded rollback lifecycle and read-only preservation checks |
| `tests/ManilaTMO.SmokeTests/Program.cs` | Strict proposed `--ticket-integration`, `--ticket-integration-ui`, `--ticket-integration-readonly-sql` and `--ticket-integration-sql --allow-scratch-writes` dispatch; reject unknown/extra flags |
| `tools/Test-ImplementedModules.ps1` | Add implemented safe integration modes; retain all existing modes and build-first behavior; no mutation suites |
| `tools/Test-P5Regression.ps1` | Proposed sequential wrapper with no writes by default; explicit scratch-execution switch, exact target guard, per-command logs, exit codes/timeouts and preservation result |
| Existing Forms/Services/Data/Models | Only reproduced P5 integration defects; likely touch points are MainForm, application session lifecycle and ticket forms/services. Record actual changed files and reasons. Preserve Designer/resources unless a demonstrated defect requires a focused repair. |
| Test README/setup documentation | Current invocation matrix and authorization, replacing misleading current-status wording while retaining dated historical evidence |
| Phase documentation | New `P5_D_VERIFICATION.md` and `P5_VERIFICATION.md` after execution; update status, changelog and handoff |

Names above are proposed, not existing implemented modes. Avoid adding redundant
test classes if an existing suite expresses a scenario more clearly. Report the
final structure and exact executed commands.

## Verification package

### Full build, P0 and all implemented modules

Run from repository root:

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File tools/Test-ImplementedModules.ps1 -IncludeReadOnlySql
```

The existing runner performs `dotnet build ManilaTMO.sln --no-restore
--no-incremental -c Debug`, default P0 startup checks, safe P2–P5-C service/UI
modes, populated driver/vehicle read-only SQL UI checks, ticket read-only suites
and `--sql --sql-failure`. Extend it for implemented P5-D safe modes.
Record the actual new total, warnings, errors and timeout status; 34 is the
current baseline, not a prescribed final pass count.

These are executable smoke suites, not an xUnit project. Do not substitute an
empty `dotnet test` success for actual suites.

### P1 offline and schema integrity

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File database/verification/Test-SchemaDictionary.ps1
powershell.exe -NoProfile -ExecutionPolicy Bypass -File database/verification/Test-SqlSyntax.ps1
dotnet run --project tools/ManilaTMO.DatabaseSetup --no-build -- self-test
```

Use `database/verification/001_schema_metadata.sql` with `SchemaStage=COMPLETE`
against each supported target, `ManilaTMO` and `ManilaTMO_P1A_Verification`,
using the existing integrated-authentication configuration and SQLCMD error exit.
Record the resolved invocation without secrets. Verify ten tables, columns,
keys, indexes, checks and guards, not merely table counts. Run read-only
`DBCC CHECKCONSTRAINTS WITH ALL_CONSTRAINTS, ALL_ERRORMSGS` and fail on returned
violations; capture results using session-local temporary storage, with no repair.

The original `002_constraint_behavior.sql` requires an **empty** scratch database
and must not be run against the populated current database or weakened to pass.
Use `003_seeded_scratch_behavior.sql` for its applicable four rollback constraint/
history cases after read-only checks of required seed references and fixture-name
availability. Supply `AllowDatabaseChanges=ALLOW` only under this plan's approved
scratch contract. Missing prerequisites are blocked checks, not permission to
clear data, recreate a seed or reseed identities. Cover remaining applicable
constraints through current repository rollback suites; record the exact gap
if an original empty-only case cannot be safely exercised.

Do not rerun seed/import/provisioning scripts, `Test-SeedRerun.ps1` or old
fixed-seed acceptance commands as automatic regression tests. Current owner data
may validly differ from their historical assumptions.

### Ordinary rollback SQL suites

After approval, run each existing mode below separately using:

```powershell
dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- <mode> --allow-scratch-writes
```

| Coverage | Existing modes |
| --- | --- |
| P2 | `--auth-sql` |
| P3 | `--personnel-sql`, `--drivers-sql`, `--vehicles-sql`, `--violations-sql`, `--enforcers-sql` |
| P3.5 | `--catalog-sql`, `--catalog-expansion-sql` |
| P4 | `--tickets-sql`, `--tickets-ui-sql`, `--photos-sql` |
| P5-A/B/C | `--ticket-read-sql`, `--ticket-update-sql`, `--ticket-delete-sql` |
| P5-D, after implementation | Proposed `--ticket-integration-sql` |

Inspect each suite's actual guard/fixture behavior before execution. Run
sequentially so fingerprints and retained evidence are attributable. Fresh runs
are needed for P5-D's final tree; earlier results remain historical evidence.

### Database and media preservation contract

Approval to implement **this plan** is requested to include the ordinary scratch
tests just specified. Their only mutation target is the existing
`ManilaTMO_P1A_Verification` database, using new fictional fixtures and unconditional
rollback. Identity counters can advance despite rollback; do not reseed them.
No persisted fixture writes, database creation/drop, reset, imports, provisioning,
or modifications to existing owner/retained rows are included.

Application `ManilaTMO` and retained `ManilaTMO_P4A_CommitVerification` remain
read-only. Capture current all-ten-table values/fingerprints in all three databases
before/after, comparing row values as well as counts. Keep account/hash comparisons
private/in memory or as aggregate digests; never print credentials or stored hashes.
Inspect original demonstration and owner P4 tickets and their charge/photo
references, imported catalog definitions and retained P5 fixtures. Compare existing
media paths/content hashes and verify relevant stored photos decode without writing
to them. New test images/logs live only in unique repository `tmp` directories.
Preserve them; no recursive cleanup, photo purge or overwriting existing paths.

Use the observed entry state, not old fixed row counts, as preservation baseline.
Distinguish owner changes made before testing from test effects, including any
manually deleted ticket. Report unresolved differences; never automatically
restore/rewrite owner data. Coordinate concurrent owner changes before asserting
causality. Retained isolated tickets 19–21 are read-only evidence, not new fixtures.

Do not invoke any P4/P5-B/P5-C durable package, continuation, child mutation mode
or execution switch. Do not remove or replace a consumed approval marker.

## Manual review and acceptance

After automated results are ready, request the owner's final integration review:

- Tickets layout, required searches/filters, paging and selection.
- Read-only details, historical fine totals and stored photograph preview.
- Edit layout, immutable TicketNumber, charge editing and photo keep/replace/remove.
- PasswordConfirmDialog, intention and deletion confirmation.
- Navigation, resizing, keyboard interaction and logout with ticket windows open.
- Actual Visual Studio Designer save/close/reopen for ticket forms, followed by
  a fresh full rebuilding gate.

Use disposable fictional review records only under an explicitly agreed write
scope; do not direct the owner to delete or replace an existing valuable record
just to complete a checklist. Clearly mark any review that creates durable data.
Record which steps the owner actually reports, carrying forward prior review
statements without inventing individual actions or requiring needless repetition.
Automated constructors are not proof of IDE Designer compatibility.

## Completion, handoff and stop

Create P5-D verification as `docs/P5_D_VERIFICATION.md` and consolidated
`docs/P5_VERIFICATION.md` only when there are actual results. Include feature
coverage, command/exit/count/artifact matrix, failures and fixes, warning baseline,
read-only versus rollback SQL operations, preservation comparisons, manual
reported checks, unverified behavior and limitations. Preserve original plans
and dated earlier results. Note that local process tests do not establish real
power-loss recovery; pending editor state remains subject to existing limitations.

P5-D is ready for owner acceptance when the final-tree gate and applicable
verification package pass, preservation comparisons are accounted for, manual
review status is explicit, and no required failure is hidden. A blocked check
or unperformed manual step remains open; do not label it passed or silently waive
it. Overall P5 acceptance remains the owner's decision.

Prepare a **proposal only** for a P5 checkpoint: scope P5-A through P5-D,
candidate title, actual file inventory, validation and remaining limits.
Preserve everything on the current branch, uncommitted and unpushed. No staging,
branch switch, commit, merge, push or publication is part of approval of this plan.
Describe technical readiness for P6 without starting it; the owner's instruction
to publish all phases together remains controlling.

## Planning-turn record

This turn reads source, prior evidence and test contracts and edits documentation
only. No build, test execution, SQL connection or SQL mutation is a P5-D result
yet. Source preservation and documentation checks are recorded in the handoff.
Planning checks: `git diff --check` passed (existing LF/CRLF normalization
warnings only); PowerShell SHA-256 comparison found **218/218 unchanged** against
the post-P5-C manifest; local-link validation across the four planning/status
documents resolved **87/87** links; the new plan has no trailing whitespace.
Exploratory reads encountered a nonexistent presumed P3.5 report filename and
an unsupported Windows wildcard path to rg; corrected file discovery/searches
succeeded. These were inspection errors, not executed application-test failures.

**Await approval of this implementation plan, including its explicit ordinary
rollback-only test contract. Durable testing and Git publication are excluded.**

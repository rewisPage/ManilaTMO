# P5-A verification - ticket retrieval, searching and read-only details

4 December 2026 (Asia/Manila). **Implementation and authorized automated checks
complete; owner reports form and Designer review.** See the owner-review addendum
below for the exact report and subsequent regression results.

## Authorization and checkpoint

The owner stated "I approve starting the P5-A Implementation" and then answered
"Approve branch and rollback tests" to the explicit branch/scratch-execution
question. Implemented [P5_A_PLAN.md](P5_A_PLAN.md) only. Created
`codex/p5-a-ticket-retrieval` from local/live P4
`a5efa7e002ae41b588e83f9494b22b25f40392c6`, preserving the pending plan/status/
changelog/handoff edits. No staging, commit, push, merge or durable SQL test run.
P5-B, P5-C, P5-D and P6 remain unstarted and separately gated.

## Implemented behavior

- Main's existing Driver Violations button opens one TicketsForm with explicit
  Search/Clear/Refresh, four filters, a typed read-only grid, 50-row Previous/Next
  paging, View Details and New Ticket. Main artwork/Designer/resources are intact.
- Exact physical TicketNumber; positive charged ViolationID; whole Manila incident
  calendar day; literal contains matching of barangay or street/landmark. Filters
  combine with AND, location alternatives with OR. No SQL per keystroke. Search
  resets page 1; Refresh uses applied filters and indicates unapplied input edits.
- Parameterized SQL uses EXISTS against TicketViolations for charged membership.
  One row per non-deleted ticket; totals/counts include ALL recorded charges.
  Deterministic incident-descending/TicketID-descending order, count/page within
  a bounded serializable SELECT-only transaction, clamping after page shrink.
- TicketDetailsForm has Ticket & people, Incident & charges and Photograph tabs.
  Original encoder/time, separate driver/registered owner, vehicle/enforcer,
  incident/place/flags/remarks, every charge snapshot and decimal total are shown.
  No edit/delete/photo-changing actions. Current master names are explicitly
  distinguished from recorded charge snapshots. Inactive references remain visible.
- Separate ITicketPhotoReader loads only a finalized generated filename from the
  configured root with the existing bounded decode/path/handle guards. An eligible
  current personnel account can view another encoder's stored photo. Service
  accepts TicketID, looks up the database reference and rechecks visibility/path
  after decoding. NULL, unavailable and corrupt media leave ticket details valid.
  Viewing never promotes, leases, consumes markers, cleans staging or changes SQL.
- Captured-session guards, active current-actor checks, cancellation/generation
  tracking and teardown protect search/details/photos against stale callbacks.
  Deactivated current actors invalidate the session; historical inactive encoders
  are still readable by eligible personnel. Logout closes protected windows.
- Main retains the original single TicketEditForm and its service. New Ticket
  resumes hidden unresolved drafts; closing the list cannot discard them. A narrow
  confirmed-ticket event refreshes the current list after acknowledged saves or
  matching non-deleted reconciliation. No notification for uncertain/deleted/
  verification-only results; original P4 outcome wording and recovery checks remain.

## Commands actually executed and results

Commands ran from `C:\Users\A. Alberto\Documents\ManilaTMO`.

| Command/check | Observed result |
|---|---|
| `git status --short --branch`, source/docs inspection, `git rev-parse HEAD`, `git ls-remote origin refs/heads/P4` | Entry had only the four planning documents pending; local/live P4 matched a5efa7e. Read-only remote call used normal access. |
| `git switch -c codex/p5-a-ticket-retrieval` | Exit 0 after explicit approval; all pending work retained. |
| `dotnet build ManilaTMO.sln --no-restore -c Debug` | Initial implementation build exit 0, 24 baseline warnings/zero errors (`tmp/p5-a/build-initial.log`). First test build passed with one new CS8602 in a test assertion; corrected it. Follow-up incremental build zero warnings/errors. Full gate below establishes actual total. |
| `dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --ticket-read` | Initial 13/13; final expanded gate 14/14, exit 0. Includes direct junction-root rejection. |
| Same command, `--ticket-read-ui` | Initial 9/9; final expanded gate 10/10, exit 0. Added valid detached preview and logout during delayed photo refresh, plus explicit keyboard order. |
| Same command, `--ticket-read-readonly-sql` | Initial and final 6/6, exit 0. Actual application searches, cells, snapshots, photo read and all-ten-table preservation. |
| Same command, `--ticket-read-sql --allow-scratch-writes` | 11/11, exit 0. Fictional scratch fixtures always rolled back; existing all-column values preserved. 1,000-row traversal across 20 pages took 296 ms in this run; not a general performance guarantee. |
| Same command, `--ticket-read-sql` without write flag | Expected exit 1 before SQL: explicit mode/approved scratch flag required. This is a successful fail-closed check, not a passing mutation run. |
| `powershell.exe -NoProfile -ExecutionPolicy Bypass -File tools/Test-ImplementedModules.ps1 -IncludeReadOnlySql` | First full gate 28/28; final rebuilding gate after Designer initialization, keyboard and additional coverage: **28/28**, exit 0, no timeouts. **24 existing warnings, zero errors**, full rebuild 6.12 seconds. |
| `dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --tickets-sql --allow-scratch-writes` | P4 backend rollback regression 33/33, exit 0. |
| Same command, `--photos-sql --allow-scratch-writes` | P4 photo rollback regression 6/6, exit 0. |
| Same command, `--tickets-ui-sql --allow-scratch-writes` | P4 real-control-to-SQL rollback regression 6/6, exit 0. StagedForVerification never claims durable success. |
| `git diff --check`, baseline SHA-256 comparison, new-file whitespace and local Markdown-link checks | Exit 0; 163/172 original files unchanged and exactly nine planned edits. All 17 new files pass whitespace checks; six updated/new Markdown documents pass local-link checks. Git emitted ordinary LF-to-CRLF notices for four touched files; no owner-file normalization or assertion weakening. |

SQL test commands ran with normal Windows Integrated Security access. No automated
approval rejection occurred. Planning-stage restricted Git/SQL/Python-alias
failures are retained in P5_A_PLAN.md, not represented as implementation failures.
No build or ordinary test suite failed during implementation; the temporary new
test nullability warning and deliberate missing-flag exit are reported above.

## Evidence

| Evidence | Local ignored location |
|---|---|
| Final full gate, per-command logs and results.csv | `tmp/regression-20261204-190501-089f8cfd/` |
| First full gate (before final coverage/Designer refinements) | `tmp/regression-20261204-190235-166542f3/` |
| Final 14/14 service/media | `tmp/p5-a/e7ea407766bb4f488a1c4e80381f5d8d/` |
| Final 10/10 UI and synthetic screenshots | `tmp/p5-a/a0ef39aa9e4a4e398d01184c6c20a68d/` |
| Final 6/6 read-only SQL | `tmp/p5-a/46005901a05a44909da998e6146a52bf/` |
| 11/11 rollback SQL | `tmp/p5-a/43ef65bf636c45f39d357e59ff1ed9b6/` |
| P4 backend 33/33 | `tmp/p5-a/tickets-sql-regression.log`, `tmp/p4-a/2ee1a826287e4bdcb058c6d4791aef85/` |
| P4 photo 6/6 | `tmp/p5-a/photos-sql-regression.log`, `tmp/p4-c/ef1d139b41814e8f83a00091f6365a2c/` |
| P4 UI SQL 6/6 | `tmp/p5-a/tickets-ui-sql-regression.log`, `tmp/p4-b/7d55670eff4d4af38ae734bde0875a50/` |
| Protected original files | `tmp/p5-a/implementation-baseline.json`, `tmp/p5-a/changed-baseline-files.json` |

Runtime captures were inspected for default/minimum list layout, all detail tabs,
minimum-size charge display and a synthetic photo preview. Labels/actions were
readable, grids populated, scrolling available and previews fit their area.
This is runtime visual inspection, not an observed Visual Studio Designer round trip.

## Acceptance coverage and data preservation

All 18 P5-A acceptance categories have automated coverage: four SQL searches and
combined filters; unique multi-charge list rows; complete detail charges; exact
snapshot values/totals; inactive historical links; deleted exclusion; JPEG/PNG
reading and unavailable/corrupt handling; session requirements/logout; preserved
P4 creation; data preservation; and paging/empty results. Additional checks cover
equal-priced charges, incident-day boundaries, distinct incident/encoding dates,
SQL-sensitive literal inputs, overflow/invalid IDs, maximum date handling,
reference changes during photo reading, junctions, locked/oversized media,
stale async results, component teardown and populated grid cell values.

The read-only application checks dynamically inspect actual records rather than
requiring old fixed counts. They verified the three existing tickets and six
charge snapshots, including inactive demonstration definitions and distinct
incident/encoding dates. Ticket ID 3's finalized photo loaded at **1200 x 675**.
Media file hashes/names remained unchanged, as did all columns of all ten
application tables, including accounts and imported catalog records. No production
photo was overwritten, deleted, locked for negative testing or copied into Git.

New SQL fixtures were restricted to the existing `ManilaTMO_P1A_Verification`
database, checked before writes. Tests deactivated/repriced/soft-deleted only new
fictional rows inside their harness-owned transaction. The 1,000-row scale set,
dependency rows and charge rows were rolled back. Existing row values were checked
before rollback by original primary-key ranges and again afterward. Identity
allocation may advance on rollback; no reseeding is performed. P4 regression
suites also retained their existing rollback/preservation assertions.

Media negative tests used unique injected tmp roots and synthetic files. Generated
files, pending/staging examples and junction fixtures are retained as local test
evidence. No automatic orphan purge or cleanup of existing data was introduced.
The retained P4 isolated database and previously approved durable execution
packages were not rerun or modified.

The initial preservation manifest covers 172 source/database/test/tool files.
Only nine existing files change: five production integration/photo-reader files,
two smoke entry/navigation test files, the regression runner and test README.
The other **163 original files match SHA-256**, including every pre-existing
Designer/resx, artwork asset, database script and P4 repository/service contract
outside the additive photo-store method. Original course PDF and approved analysis
remain unchanged in Git. New implementation files are additive.

## Git review and remaining limits

New production files: TicketReadModels; ITicketReadRepository/SqlTicketReadRepository;
ITicketReadService/TicketReadService/ITicketPhotoReader; TicketsForm and
TicketDetailsForm with Designer/resx companions. New tests: TicketReadTests,
TicketReadUiTests and TicketReadSqlTests. Existing production changes are limited
to Program/Main/application-context wiring, TicketEditForm notification/navigation
wording and the additive final-photo reader. No schema/packages/password changes.

Documentation includes this verification, the approved plan, current status,
changelog/handoff and test instructions. All changes are uncommitted on the P5-A
branch; HEAD remains the P4 checkpoint. No push/merge or P5-B work occurred.

Limits:

- Person names and vehicle descriptions are current master values; the schema
  snapshots only charge name/fine. Inactive references do not disappear.
- Contains-location matching can scan; short serializable reads can wait behind
  writers. Five-second command timeouts return a safe retry message. Paging is
  consistent within a request, live between requests, not a retained snapshot.
- Date picker uses the native WinForms supported date range; the repository/service
  handle SQL-representable date boundaries without host-timezone conversion.
- A missing final photo is unavailable here even if staged bytes exist. Recovery
  remains P4's original-actor/request-validated workflow. Windows-profile storage,
  decoder and local-path protection retain the limits documented in P4-C.
- Refresh/reopen rechecks deleted visibility. Already displayed pixels are not a
  continuously revoked view; future edit/delete broadcasts are not implemented.
- Existing P4 create/recovery paths passed regression; no new durable ticket or
  physical network-loss test ran. Fake delayed callbacks and rollback fixtures
  do not prove every possible external failure.

## Original owner review checklist

The owner subsequently reported reviewing the forms and checking them in Designer.
The individual steps below were not itemized in that report; do not infer that
every step or a save/close/reopen cycle was completed.

1. Run the app and open Driver Violations. Check Ticket Number, charged Violation
   ID, incident date, location, combinations, Clear, Refresh and selection.
2. Inspect details, independent driver/owner, all charges and recorded totals.
   VIOLATION-0022 is an existing read-only example: charged IDs 45/52, incident
   3 December 2026, encoded 4 December, two charges totaling PHP 3,500.
3. Inspect the stored photo and confirm viewing from another predefined personnel
   account. No edits or deletions of existing tickets are needed for review.
4. Check New Ticket opens the original five-tab form; Cancel without saving to
   avoid adding review data. Check resizing, keyboard order, list reopening and
   logout while list/details are open. Paging scale is automated scratch evidence;
   the three-row application dataset cannot manually demonstrate page 2.
5. Open both new forms in Visual Studio Designer; save, close and reopen. Report
   the actual outcome. Then rerun the full gate with -IncludeReadOnlySql on the
   resulting tree. Automated constructor tests cannot guarantee Designer behavior.

Await owner acceptance of P5-A verification and separate publication approval.
**Stop before P5-B.** Do not infer progression approval from this implementation.

## Owner-reported form and Designer review - 4 December 2026

The owner stated: "I reviewed the forms and checked the it on the designer."
Recorded as owner-reported form and Designer review. No issue was reported.
Specific searches, cross-account photo viewing, logout interactions and an IDE
save/close/reopen sequence were not separately confirmed or observed. Earlier
pending-review wording describes the pre-review implementation checkpoint.

Reinspected the current Git tree and new Designer bindings without changing source.
TicketsForm retains its 11 explicit columns and typed TicketListRow BindingSource;
TicketDetailsForm retains four charge columns and typed TicketChargeDetail source.
Both retain AutoGenerateColumns=false and component initialization/disposal.
Captured current source/database/test/tool hashes under
`tmp/p5-a-owner-review/baseline.json` to preserve owner changes during verification.

This report does not authorize staging, committing, pushing, merging or P5-B.

Post-review command:

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File tools/Test-ImplementedModules.ps1 -IncludeReadOnlySql
```

Exit **0**, **28/28 entries**, no timeouts. Full rebuild **24 existing warnings,
zero errors** (10.13 seconds). P5-A UI **10/10** and read-only SQL **6/6** passed;
the current populated ticket/charge cells and earlier implemented modules passed.
Read-only checks preserved all application table values and stored media files.
Evidence: `tmp/regression-20261204-221338-2491a74c/results.csv` and per-check logs.

All **187** captured source/database/test/tool files match the post-review hash
baseline. No source fix, test assertion change, SQL mutation suite or durable
package was needed or run. `git diff --check` passed (exit 0), with ordinary
LF-to-CRLF notices on previously touched files. This follow-up changes only
documentation; owner code, Designer files and resources are preserved.

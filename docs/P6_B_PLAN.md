# P6-B — approved ReportsForm implementation plan

Approval: owner explicitly approved implementing the P6-B plan on 7 December
2026 (Asia/Manila), after the read-only plan review. This records that approved
scope; it does not authorize P6-C, publication or SQL mutation.

## Scope and layout

- One authenticated, resizable, Designer-compatible ReportsForm with the ten
  exact P6-A report titles. Initial selection is R-01; report data loads only
  after Load Report. Protected lookup choices may load on report selection.
- Report selector/title/description; report-specific named filter controls;
  Load Report, Clear/Reset, Refresh, Cancel Loading, disabled Export PDF and
  Close; applied-filter/loaded-time metadata; results grid; complete selected
  cell text; row count and loading/empty/error/pending-input status.
- Reuse Segoe UI, the existing green title color and MainForm's icon resource.
  Preserve all existing MainForm Designer layout, resources and artwork.
  Standard controls remain editable in Designer. Minimum size accommodates
  four filters and the action row; overflow text and report columns can scroll.

## Filters and immutable presentation

| Report | Controls |
|---|---|
| R-01 | Status, optional exact age |
| R-02 | Driver status |
| R-03 | Status, recorded gender |
| R-04 | Status, vehicle color |
| R-05 | Status, vehicle make |
| R-06 | Status, last-name contains |
| R-07 | Status, code/name contains, category |
| R-08 | Status, optional minimum/maximum current fine, category |
| R-09 | Optional inclusive incident dates |
| R-10 | Optional inclusive incident dates, Manila barangay, street contains |

Defaults come from ReportDefinition: Active for R-01–R-05/R-07/R-08, All for
R-06, no status selector for charged history. Invalid date/fine bounds remain
local; the P6-A service retains authoritative filter validation.

Capture one normalized request at load time and publish one complete snapshot.
Build explicit runtime grid columns from its ordered descriptors; virtual mode
serves typed values with the shared snapshot formatter. Disable column sorting,
reordering and editing so displayed/export-ready order remains unambiguous.
Keep all matching rows and distinguish charge counts from ticket counts.

Editing filters retains the displayed snapshot and marks inputs pending.
Refresh uses the applied request and is disabled while inputs differ. Reset or
report selection cancels work, clears obsolete columns/results and restores
defaults. Failed/cancelled loads do not retain misleading previous success.
Capture the selected barangay label into a new immutable snapshot whose rows,
IDs, columns and timestamps are unchanged. Export PDF remains disabled.

## Navigation and dependencies

Program supplies a report-service factory through ManilaApplicationContext to
MainForm. Enable the existing Reports button in code; reuse one owned window,
create a fresh service after close, and dispose it on close/logout. Request
versions and cancellation reject late load/lookup completions. Constructors
perform no SQL access. Existing optional factory parameters remain compatible.

Use existing .NET 8 WinForms, IReportService/ReportService, ReportDefinition,
ReportSnapshot, SQL connection configuration and diagnostics. No new package,
schema, query semantics, table, database fixture or PDF dependency.

## Files

- Add Forms/ReportsForm.cs, ReportsForm.Designer.cs, ReportsForm.resx.
- Update Forms/MainForm.cs, Forms/ManilaApplicationContext.cs and Program.cs.
- Enrich Models/ReportSnapshot.cs with a validated immutable barangay label.
- Add ReportUiTests.cs and ReportUiSqlTests.cs. Extend ReportTests dispatch and
  reuse the independent inventory helpers in ReportSqlTests. Extend the existing
  rebuilding regression runner and smoke-test README.
- Add this approval record and P6_B_VERIFICATION.md; update PROJECT_STATUS,
  CODEX_START_HERE and CHANGELOG. Preserve original planning/requirements files.

Paths above are relative to src/ManilaTMO.WinForms, tests/ManilaTMO.SmokeTests,
tools or docs as applicable.

## Verification and unresolved acceptance

Run a fresh pre-change full gate. Test actual controls for all ten column sets,
every typed/formatted cell, leading zeros, nulls, Unicode/long text, two/three
charge tickets, complete 2,003-row virtual data, pending inputs, refresh/reset,
lookup retries, errors, cancellation, stale results, navigation and logout.
Capture/review normal and minimum layouts. Read-only live SQL tests compare rows
and order with the independent P6-A raw-table inventory and verify all-ten-table
and photograph fingerprints. Exercise an actual SQL connection failure/retry.

Finish with the full rebuilding gate including read-only SQL and both new UI
modes. No rollback/durable suites or database writes are needed for P6-B.
Check Git and source/asset hashes before and after implementation. Keep the P5
checkpoint and current codex/p6-a-report-services branch unchanged; no commit,
push, merge or worktree is required.

Actual Visual Studio Designer save/close/reopen acceptance requires owner review;
automated constructors and screenshots do not prove that IDE round trip. After
an owner Designer save, rebuild and rerun the full gate before accepting the
new tree. P6-C and commit/push require separate explicit approval.

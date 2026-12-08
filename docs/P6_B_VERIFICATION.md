# P6-B — ReportsForm verification

**Historical first-layout verification.** The owner subsequently reviewed the
interface and approved a tabbed redesign with management searches. Current
implementation and results are recorded in
[P6_B_REDESIGN_VERIFICATION.md](P6_B_REDESIGN_VERIFICATION.md); the original
receipts below remain intact and do not verify the redesigned tree.

Date: 7 December 2026 (Asia/Manila).
Authorization: owner approved implementing the previously presented P6-B plan.
See [P6_B_PLAN.md](P6_B_PLAN.md). P6-C and publication remain outside scope.

## Implemented behavior

The authenticated MainForm Reports button opens one owned ReportsForm. All ten
P6-A reports use their exact titles, appropriate filters and ordered explicit
typed columns. The virtual read-only grid displays the entire snapshot without
paging, row aggregation, header sorting or column reordering. Shared formatting
retains PHP decimals, incident dates/times, leading zeros, null placeholders,
status, gender and Unicode values. A scrollable selected-cell textbox exposes
long values; columns remain resizable and horizontally scrollable.

Displayed metadata and count belong to the loaded snapshot. Changed inputs are
marked pending; Refresh is unavailable until they match or Load applies them.
Reset/report change clear old results. Load failure/cancellation clears previous
success. Immutable barangay-label enrichment retains the exact applied ID, rows,
ordering and timestamps. R-09/R-10 remain one row per charge, with recorded
name/fine and current linked identity/geographic labels. Export PDF is disabled.

Async lookup/load operations carry cancellation and request-generation guards.
Late completions cannot publish into a changed, closed or logged-out form.
Service factories are supplied at the composition root, and closed windows
dispose their service. Existing Designer resources and navigation layout are
untouched; the new form reuses MainForm's icon resource.

## Commands and evidence

Pre-change rebuilding baseline:

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File tools/Test-ImplementedModules.ps1 -IncludeReadOnlySql
```

Passed **36/36**, no timeouts, **24 existing warnings, zero errors**.
Evidence: `tmp/regression-20261207-002212-c3abd802/`.

Development builds used:

```powershell
dotnet build ManilaTMO.sln --no-restore -c Debug
dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --reports-ui
dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --reports-ui-readonly-sql
```

- Initial Designer-generation helper could not launch the WindowsApps Python
  executable. The following incomplete-tree build failed with 119 missing-control
  errors. No existing source was overwritten by that helper. Generated the new
  explicit Designer code through the patch tool instead; first complete build
  passed with 25 warnings. Added the missing nullable directive in the new
  Designer; later builds returned to the baseline 24 warnings/zero errors.
- First offline UI run: **10/12**. Both failures exposed the selected-cell preview
  lagging behind CurrentCell because SelectionChanged fires too early. Changed
  the binding to CurrentCellChanged; rerun **12/12**. Initial failure evidence:
  `tmp/p6-b/59bdfb85f2a14ab5b750e087922f0e87/`.
- Screenshot review exposed a duplicate status-label use in the filter panel.
  Separated the filter label from the footer, added a control-parent assertion,
  reduced unused filter space and reused the existing icon. Final targeted UI
  run **12/12**: `tmp/p6-b/fe8203e3cdfb4c14bad176964419bc6b/`.
- First sandboxed SQL/UI invocation failed before testing with SqlException
  (**0/1 infrastructure check**). Retried with the approved local SQL access;
  **14/14 passed**: `tmp/p6-b/41e87c6da0ef436eb7b69ded863518c1/`.
  No SQL write operation ran in either invocation.

Build logs retained in `tmp/p6-b/build-first.log`, `build-ui.log`,
`build-selection.log` and `build-layout.log`. The first failed helper/build
output is also retained in the chat tool record.

Final command:

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File tools/Test-ImplementedModules.ps1 -IncludeReadOnlySql
```

**38/38 passed**, no timeouts; non-incremental build **24 existing warnings,
zero errors**. Evidence: `tmp/regression-20261207-003501-7e5634db/results.csv`
and per-mode logs in that directory. Final report service **21/21**, report UI
**12/12**, report read-only SQL **14/14**, report SQL/UI **14/14**. Earlier
authentication, personnel, driver, vehicle, violation, enforcer, catalog, ticket,
photo, read/update/delete UI/service and read-only SQL checks all passed.
No source changed after this gate started; documentation-only handoff updates
followed it. No new rollback or durable test execution is claimed.

## Coverage

- Offline controls: SQL-free construction/runtime authentication, all ten
  selections, exact columns and every typed/formatted cell; status defaults,
  applicable filter visibility, optional filters, decimal/date validation,
  normalized input/metadata consistency and immutable matching barangay label.
- Loading lifecycle: empty/validation/technical/cancelled outcomes, retry,
  late provider results even when cancellation is ignored, late lookup choices,
  report switch/reset, logout/close and one-window navigation/service recreation.
- Synthetic two- and three-charge tickets retain five rows. A 2,003-row report
  reaches its final charge without pagination/truncation. These are memory-only
  fake-service fixtures, not database fixtures.
- Live SQL/UI: all ten datasets and active/inactive/all variants, each raw and
  formatted grid cell, independent full row values/count/order, all lookup
  filters, age, surname/text, decimal fine, incident dates and empty location
  results. An actual missing-database connection error clears displayed success;
  restoring a test settings file allows the same form to load again.
- Preservation: complete ten-table fingerprints and original photograph-tree
  byte hashes before/after read-only UI checks; existing regression suites remain
  in the expanded gate.

## Visual review and owner acceptance

Generated and inspected actual WinForms bitmap captures, including corrected
[R-07 minimum layout](../tmp/p6-b/fe8203e3cdfb4c14bad176964419bc6b/R07-minimum.png).
Normal/minimum R-07 and R-10 captures are in that same directory. Actions fit at
the minimum size, status is visible in the footer, long Unicode text remains
accessible in the selected-cell preview and columns scroll. Automated layout
checks verify action bounds and usable grid dimensions. Synthetic snapshots use
a fixed test clock; live SQL tests use the real service clock in Manila time.

**Owner inspection of the actual form in Visual Studio remains pending.**
Open ReportsForm in Designer, inspect filters/layout and existing MainForm,
save/close/reopen, then run the application and check report switching, filters,
Refresh/Reset, horizontal scrolling and logout. No independent IDE operation or
Designer round-trip pass is claimed. After any Designer save, rerun:

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File tools/Test-ImplementedModules.ps1 -IncludeReadOnlySql
```

The virtual grid intentionally has runtime report-dependent columns rather than
ten static Designer column sets. Earlier Drivers/Vehicles/Violations typed
BindingSources and explicit Designer columns are unchanged. Complete snapshots
still consume memory proportional to result size; 2,003 rows do not establish
an unlimited-volume performance guarantee. Mixed-DPI/other-resolution rendering
and a real IDE save/close/reopen remain unverified.

No new NuGet dependency, schema, database fixture, SQL mutation, photograph
mutation, PDF output or P6-C work. Keep work uncommitted/unpushed until separate
owner approval; stop after P6-B automated implementation and owner handoff.

## Final preservation receipt

Entry manifest: `tmp/p6-b/baseline.json`, **298** existing tracked/untracked
source, database, test and documentation files. **287 remain byte-identical**.
The eleven changed existing files are MainForm.cs, ManilaApplicationContext.cs,
Program.cs, ReportSnapshot.cs, ReportTests.cs, ReportSqlTests.cs (helper access
only), the gate, test README, PROJECT_STATUS, CODEX_START_HERE and CHANGELOG.
Seven P6-B files are additive: three form files, two test files and two phase
documents. Earlier pending P6-A/P5 documentation changes were retained.

Every existing Designer/resx/asset, project/package file, database script and
original planning document matches its entry hash. P6-A query/service code is
unchanged. All **231** entries in `tmp/p6-b/final-source-manifest.json` match
after the final gate. Current branch remains `codex/p6-a-report-services`; HEAD
and P5 both remain `35b376ff1abc12d14df698d9affca62b2d5ec31a`.

`git diff --check` passed (ordinary LF/CRLF notices only); new files have no
trailing whitespace. Local documentation-link check passed **118/118** before
the final receipt. No source reset, Git publication or new branch was performed.

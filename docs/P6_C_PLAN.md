# P6-C — PDF export implementation plan

Date: 7 December 2026 (Asia/Manila).
Status: **planning only; awaiting owner approval of implementation and packages**.

## Authorization and preserved baseline

The owner reports that the redesigned report form works correctly and authorized
P6-B finalization and preparation of this P6-C plan. This is not authorization to
implement P6-C, install packages, publish the repository or start P6-D. The pasted
P6-C brief explicitly requires presenting library/licensing, layout, snapshot,
file handling and tests, then stopping for approval. Its package approval is a
separate explicit requirement satisfied by approving the named packages below.

Read alongside the authoritative Case_Study_7.pdf, System_Planning_Analysis.md,
P6_A_PLAN.md, P6_A_VERIFICATION.md, P6_B_REDESIGN_PLAN.md and
P6_B_REDESIGN_VERIFICATION.md. Original plans and verification history remain.
Keep the C# .NET 8 Windows Forms Forms/Services/Data/Models architecture and the
accepted five-tab layout. No new report, database table, schema, query semantics,
photo operation, catalog update or historical fine recalculation is proposed.

Stay on `codex/p6-a-report-services`. P5 and HEAD remain
`35b376ff1abc12d14df698d9affca62b2d5ec31a`; pending P6 files remain uncommitted.
The existing final P6-B gate passed 38/38 with 24 existing warnings and no errors
at `tmp/regression-20261207-140808-743b1c71/`. All 232 final source-manifest
entries were rechecked unchanged during this planning turn. That is preservation
evidence, not a newly executed build/test or a Visual Studio Designer check.

## Dependency recommendation and licensing

Recommend **QuestPDF 2026.9.2** for generation. It supports .NET 8 and declarative
C# document composition. Pin the version and review the restored lock-file diff;
do not upgrade SqlClient or other existing dependencies incidentally. Its .NET 8
dependency group lists no additional NuGet dependencies, although the package
includes native rendering components which must be copied with the application.
Verify native loading on this Windows application's actual architecture after
approval. [Package and release notes](https://www.nuget.org/packages/QuestPDF/2026.9.2).

QuestPDF Community v3.0 is **source-available commercial licensing, not MIT**.
The published terms include individual learning/evaluation, which fits this
coursework use without a paid license. Configure Community explicitly and retain
required notices. This is not approval for an operational government deployment:
public-sector entities generally do not qualify under Community, apart from the
qualifying academic category. Reassess eligibility if the project's use changes.
[Community agreement](https://www.questpdf.com/license/community.html) and
[eligibility guide](https://www.questpdf.com/license/guide.html).

Add **PdfPig 0.1.16 to the smoke-test project only**, for independently reading
generated PDFs and checking actual text, pages and positions. It uses Apache-2.0;
the net8.0 dependency group lists no additional packages. It is not part of the
production export service. [Package/license/dependencies](https://www.nuget.org/packages/PdfPig/0.1.16).

Use QuestPDF's bundled **Lato 2.015**, licensed under SIL Open Font License 1.1,
with deterministic font selection and glyph checking. Keep its notices; do not
copy restricted Windows fonts into the repository. Confirm Filipino Latin
characters and the peso sign in generated samples. Coverage of every world
script is not assumed; missing required glyphs must be resolved with an approved
licensed fallback before acceptance, never silently replaced.
[Font documentation](https://www.questpdf.com/api-reference/text/font-management.html).

Restore requires access to the pinned packages or a populated offline cache/feed.
After restoration/deployment, export must work locally without network access,
Office, a browser engine, a PDF printer or a paid cloud service. Keep native
libraries and font/license resources in deployment output. Existing Poppler
`pdftoppm` is available locally for development visual checks; it is not a new
application dependency. Do not install the QuestPDF Companion app.

## Export behavior and snapshot contract

1. Enable the active management tab's existing Export PDF button only when there
   is a valid applied snapshot, the captured session remains current, inputs have
   no pending changes and no report load, driver lookup or export is running.
   Empty successful snapshots are exportable. Failed/unloaded results are not.
2. Label the scope next to the action or in its existing status area:
   **Export includes all N matching rows**, with an accessible tooltip. The grid's
   50-row pages are display pages; export includes the complete filtered snapshot,
   regardless of the current page. Do not add current-page-only export.
3. Capture the active immutable ReportSnapshot once. Take title, report ID,
   ordered columns, applied filter descriptions, selected driver identity, rows,
   reference date and load time from that same object. Do not scrape grid cells,
   use unsubmitted textbox text or query SQL again. No repository dependency is
   needed in the PDF generator.
4. Preserve the current canonical row order and every report column. The accepted
   UI has no interactive sorting/column selection; column-width adjustments do
   not change the PDF's logical column order. Do not introduce sorting/hiding in
   this phase. Preserve one-charge-per-row meaning for R-09/R-10.
5. For a selected driver's history, retain the applied DriverID and displayed
   name/license in filter metadata. Export only the already-filtered charge rows.
   Never identify the driver again by ambiguous name or current search text.
6. Reuse ReportColumn.FormatValue for money, dates, status and nulls. Keep decimal
   money and the current `PHP 1,234.56` display convention; do not change only the
   PDF to a different currency format. Preserve leading-zero identifiers and
   recorded historical names/fines, even if catalog data has since changed.
7. Capture one export generation timestamp in Manila time. Label it separately
   from snapshot load time and, when relevant, the age-reference date. Do not
   recalculate ages or relabel old data as freshly queried results.
8. A snapshot may be exported while SQL is unavailable, provided the session is
   still valid and the UI has no pending inputs. PDF creation performs no SQL.

## Document layout

Use a restrained printable report: Manila-TMO heading, the exact snapshot report
title and report ID, Manila generation time with UTC+08:00 label, applied filters,
snapshot/reference metadata and total matching rows. Include a compact repeated
report identity, repeated table headings and `Page X of Y` footers. A zero-row
report retains its title, filters and column headings, followed by an explicit
no-matching-records message. No large logo or driver photograph is proposed.

| Reports | Tab / content | Initial A4 layout |
| --- | --- | --- |
| R-01 | Drivers / age, six columns | Portrait |
| R-02 | Drivers / residential cities or municipalities, four columns | Portrait |
| R-03 | Drivers / gender, four columns | Portrait |
| R-04, R-05 | Vehicles / color or make, seven columns | Landscape |
| R-06 | Agency Personnel / surname, six columns | Portrait |
| R-07, R-08 | Violation Catalog / name or current fine, seven columns including description | Landscape |
| R-09, R-10 | Driver Violations / date or location, twelve columns | Landscape |

Start with 10–12 mm margins, approximately 9-point table text and a minimum target
of 8.5 points. Allocate widths by column meaning: more room for names,
descriptions and locations; less for IDs/status/age. Preserve full headings and
values with wrapping rather than ellipses. Multi-page text must flow without
cutting off exceptionally long descriptions or requiring an entire oversized row
to fit on one page. Repeated header/footer space must be reserved by the layout.
Continuing a row across pages must not count as an additional logical record.

Validate the twelve-column charge reports and very long unbroken text early.
If a narrow report needs landscape for readability, use landscape and document
it; do not silently remove columns, truncate text or shrink below the readable
target. Any substantially different table arrangement requires owner review.
Rendered-page inspection, not font-size configuration alone, decides readiness.

## Save, cancellation and recovery

Use an owned SaveFileDialog with PDF filter, default extension, a sanitized
report-ID/timestamp filename, destination validation and overwrite confirmation.
Recheck session/snapshot eligibility after the modal dialog closes. Canceling
the dialog creates neither a PDF nor a temporary output.

After a destination is accepted, render asynchronously to an exclusively created,
uniquely named temporary file in that same directory. Dispose/flush completed
output before final publication. New destinations use a non-overwriting atomic
move; confirmed replacements use a same-volume atomic replacement supported by
the destination. Never delete/truncate the existing PDF before successful
generation. Capture the confirmed destination state and recheck before publishing;
if it changed or a new file appeared, stop and request renewed confirmation.
Do not silently fall back to copying over the destination when atomic publication
is unsupported. Report that limitation and allow another location.

Cleanup only this operation's owned temporary file on cancellation/failure.
Preserve existing PDFs on generation/publication errors. If cleanup itself fails,
report/log the leftover temporary output truthfully; do not label it successful
or delete unrelated files. Do not claim perfect concurrent replacement detection
on every filesystem; test supported Windows-local behavior and reject unsupported
cases safely.

Allow only one export per form. Keep the UI responsive with background generation
and an indeterminate progress message; disable duplicate exports and report/filter
changes during export. Reuse the form's cancellation interaction with clear export
wording. Logout/form close cancels pending work, disposes subscriptions and blocks
late updates to disposed controls. Use a separate export cancellation lifetime
from the existing report-load lifetime.

Check cancellation during composition and immediately before publication. Native
rendering may not stop immediately: cancellation can wait for that call to return,
then discard its temporary result. Do not promise immediate native interruption.
Define final publication admission against the captured session using the existing
SessionContext synchronization pattern: logout/cancellation before admission wins;
an already-admitted filesystem commit may finish. A completed export is not
deleted retrospectively on logout. Test both sides of this boundary explicitly.

Success names the saved file and exported row count. Errors distinguish locked or
inaccessible destinations, rendering/font problems and cancellation, with a retry
path. Log report ID, operation/error category and technical stack information with
sensitive message/path values redacted as needed; avoid logging report rows,
driver names/licenses, search terms or credentials. No email/upload/sharing.

## Proposed files after approval

All paths in the first six rows are under `src/ManilaTMO.WinForms/`.

| File(s) | Proposed responsibility |
| --- | --- |
| `Models/ReportPdfExportModels.cs` (new) | Immutable export metadata/options and explicit result/cancellation states |
| `Services/IReportPdfExportService.cs`, `Services/ReportPdfExportService.cs` (new) | Session-bound orchestration, cancellation, temporary output and publication |
| `Services/ReportPdfDocument.cs` (new) | QuestPDF layout over the captured snapshot and shared column formatters |
| `Services/AtomicPdfFilePublisher.cs` (new) | Testable destination-state checks and safe final file publication |
| `Forms/ReportExportDialog.cs` (new); `Forms/ReportsForm.cs`, `Forms/ReportsForm.Designer.cs`, possibly `Forms/ReportTabState.cs` | Testable SaveFileDialog adapter, existing export-button wiring, status/cancel state; preserve accepted layout and typed grids |
| `Program.cs`, `Forms/ManilaApplicationContext.cs`, `Forms/MainForm.cs`, `Services/SessionContext.cs` (only where needed) | Dependency composition, lifetime and narrowly scoped export publication admission; preserve ticket admission and owner Designer files |
| App `.csproj` and `packages.lock.json` | Approved pinned QuestPDF dependency and deployment resources |
| `tests/ManilaTMO.SmokeTests/ReportPdfTests.cs`, `ReportPdfUiTests.cs`, `ReportPdfSqlTests.cs` (new) | Real PDF content/layout, UI/file/session and read-only SQL snapshot checks |
| Smoke-test `.csproj`, lock file, `Program.cs`, `README.md`; `tools/Test-ImplementedModules.ps1` | Test-only PdfPig, new suite dispatch and full rebuilding regression integration |
| `docs/THIRD_PARTY_NOTICES.md` (new) | Exact package/font versions, eligibility basis and preserved notice references |
| `docs/P6_C_VERIFICATION.md` (after execution), status, handoff and changelog | Actual results/failures, evidence paths, preservation and manual-review status |

Do not modify original P6 plans to make them appear to have approved new work.
Existing report query/model changes are not expected; if needed, keep them narrowly
justified by this snapshot export contract and rerun their relevant tests.

## Implementation and verification sequence after approval

1. Recheck Git status, P5/HEAD and source/assets manifests before edits. Run a fresh
   baseline full gate with read-only SQL if available. Preserve unrelated pending
   work. Inspect/pin approved packages, keep license notices, restore and build.
2. Implement the snapshot-only document generator and test the widest/longest
   layouts first. Then add atomic publication and session cancellation. Integrate
   existing tab buttons without changing report/filter behavior.
3. Generate all ten reports from deterministic in-memory snapshots under ignored
   `tmp/p6-c/<run-id>/`. Independently parse actual PDFs with PdfPig: exact titles,
   ordered column headings, actual row values/counts, date/PHP formatting and
   metadata. Check logical rows using unique fixture identifiers and cell content,
   not only the printed total or file existence. Check first/middle/last pages,
   page dimensions/numbers, repeated headings and text bounds. Handle wrapped text
   using positions/content ordering rather than assuming raw extraction order.
4. Cover each management search and exact-driver filter, pending edits, zero rows,
   nulls, leading-zero codes, decimal edge cases, accented Filipino names, peso
   glyphs, long descriptions and long unbroken values. Use at least 2,003 synthetic
   charge rows and export while the grid is beyond page one; verify every logical
   row in order, with no 50-row cap or missing final row. Include a row spanning
   pages and detect clipped/overlapping content and unintended blank pages.
5. Verify historical recorded name/fine differs from the current catalog without
   changing SQL: use synthetic fixtures and available existing historical records.
   Assert no repository call occurs during export and that the grid still holds
   the same snapshot after success/failure. Distinguish charge counts from tickets.
6. Test dialog cancel, extension/invalid path, denied and locked destination,
   overwrite declined/confirmed, destination changed after confirmation, renderer
   and final-publication failures, cleanup failure, retry and duplicate submissions.
   Use only newly created scratch files/directories. Do not change permissions on
   owner files. Use deterministic fault injection plus real Windows locked-file
   checks; record separately any real permissions test unavailable in the runner.
7. Test cancel/close/logout during rendering and before publication admission,
   admitted-publication completion, obsolete completion callbacks, session changes
   during SaveFileDialog and form reopening. Assert UI responsiveness and no late
   success message/file publication from work canceled before admission.
8. Load all ten snapshots through the real read-only SQL path, export and compare
   their PDF values to those snapshots and existing independent SQL expectations.
   Capture before/after table and photo fingerprints. No SQL mutation, fixture
   insertion, database setup or rollback/durable package is needed or proposed.
9. Render generated PDF pages with local Poppler and inspect representative normal,
   empty, long-text and multi-page outputs, including every page of adversarial
   layout fixtures. Open PDFs in a normal reader. Record rendering commands and
   findings, retain ignored artifacts and fix defects before calling them passed.
10. Extend/run the mandatory rebuilding gate on the final tree:

    ```powershell
    powershell.exe -NoProfile -ExecutionPolicy Bypass -File tools/Test-ImplementedModules.ps1 -IncludeReadOnlySql
    ```

    Include new PDF suites along with all existing implemented-module checks.
    Record actual build warnings/errors, suite counts and any blocked SQL checks.
    Do not weaken tests or replace fresh results with the old 38/38 receipt.
    After any actual Visual Studio Designer save/close/reopen, rebuild and rerun
    this gate; label automated constructor tests separately from IDE inspection.
11. Recheck all preservation manifests and Git changes; write P6_C_VERIFICATION,
    update status/handoff/changelog, and provide representative PDF paths for owner
    manual review. Stop before P6-D and before any commit/push/merge.

## Open decisions and practical limits

- Owner approval is required for this implementation plan and the two named
  packages. No package has been installed and no PDF export code was written in
  the planning turn. Eligibility is based on the stated coursework use.
- Native loading, precise twelve-column widths, very long text flow, complete
  required glyph coverage and large-report timing need actual package-backed
  tests after approval. Measure elapsed time and responsiveness; do not assume a
  fixed export duration or impose a hidden row cap.
- Save atomicity depends on the chosen filesystem. The supported local Windows
  path must preserve existing PDFs on failure; unsupported replacement behavior
  should yield a useful error instead of an unsafe fallback.
- The owner must manually open representative generated PDFs before final P6-C
  acceptance. Prior report-form acceptance does not satisfy PDF visual review.
- Owner-reported P6-B UI acceptance is recorded; a specific Visual Studio Designer
  save/close/reopen remains unreported. This does not invent an IDE pass or prevent
  preparation of the authorized P6-C plan.

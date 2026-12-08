# P6-C — Custom PDF preview verification

Date: 8 December 2026 (Asia/Manila).

## Authorization and scope

The owner requested preview before export, paused the work to discuss using the
standard PrintPreviewDialog, and then explicitly approved continuing and finalizing
the custom preview already implemented. The current implementation is an owned
custom WinForms preview, not PrintPreviewDialog. This is an authorized P6-C
refinement; no P6-D, new package, database mutation or publication is included.
The original P6-C plan and export verification remain historical records.

## Implemented workflow

Each management tab's existing export control now reads **Preview PDF**. It first
prepares the complete applied snapshot in memory, then opens a resizable preview
with report title, matching-row count, page count, Previous/Next, a direct page
selector, Fit page, Fit width, 100%, 150% and 200% zoom. **Save PDF...** opens the
existing destination/overwrite dialog. **Close**, Escape or the window close
button closes the preview without saving. Cancelled/failed saves keep the preview
open for retry. The existing export success/failure notification is retained.

The PDF and compressed PNG preview pages share the same document definition,
immutable snapshot and frozen Manila timestamp. The screen renders one decoded
page at a time at a 120-DPI source resolution. Saving copies the prepared PDF
bytes; it does not regenerate the document, change its timestamp or query SQL.
The saved PDF retains vector text. This is a rendering of the common document
definition, not an embedded PDF-reader engine or an HTML approximation.

All matching rows remain included, including every 50-row display page and the
selected driver's historical charges. Existing filters, columns, row ordering,
logo/header, pagination, currency, recorded fines and empty-state output remain.
Preparation runs off the UI thread. Preview data is memory-only and released on
close; no preview PDF/image is written to disk by the application. Only an
explicit Save action reaches the existing atomic file publisher.

Duplicate actions and filter changes are blocked during preparation/preview.
Cancel, close and session end cancel pending work. Closing during a save requests
cancellation and waits for that save to settle before disposing the preview.
Publication already admitted before cancellation may finish, as documented in
the original P6-C contract. Stale sessions, foreign-service previews and disposed
previews cannot be saved. Save still protects changed/locked/read-only files and
uses owned temporary files with no unsafe replacement fallback.

No additional dependencies were installed. Image rendering uses the already
approved QuestPDF version and its documented
[image output API](https://www.questpdf.com/concepts/generating-output.html).

## Files

- Added `Forms/ReportPdfPreviewForm.cs`, `Models/ReportPdfPreview.cs` and
  `tests/ManilaTMO.SmokeTests/ReportPdfPreviewTests.cs`.
- Extended ReportsForm and ReportExportDialog for preview-first interaction.
- Extended the PDF interface/service for preparation and saving cached bytes;
  extracted the existing document composition into one shared factory.
- Extended existing PDF/UI test modes and documentation. The rebuilding runner
  already includes both modes, so it needs no additional entry.
- No Designer/resx, project, package-lock, report query, schema or asset changes
  are part of this refinement.

## Executed targeted checks

Commands ran from the repository root. Logs are retained under the ignored
`tmp/p6-c-preview/` directory, and unique PDF/test artifacts under `tmp/p6-c/`.

| Command | Observed result |
| --- | --- |
| `git status --short`; entry SHA-256 manifest | Inspected pending P5/P6 work; captured 351 existing non-ignored files in `entry-manifest.json`. |
| `dotnet build ManilaTMO.sln --no-restore -c Debug` | Initial production build: zero errors, 25 warnings (24 existing plus an unassigned test flag before its test was added). Initial new-test build: two ambiguous FakeService errors, corrected with an explicit alias. Refined build: zero errors, 24 existing warnings. Logs retained rather than replaced. |
| `dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --reports-pdf` | **27/27**. `tmp/p6-c/2a9c45acea4f4517a55d629f8abba5e3/`. Includes ten preview/PDF page comparisons, all values/order, identical repeated-save bytes and frozen render/time counts; cancellation/render failure, foreign/disposed/ended preview rejection. |
| `dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --reports-pdf-ui` | Initial **10/10** at `tmp/p6-c/57acadb0214a48debc543af98c56e2e5/`. Visual inspection found an unnecessary horizontal scrollbar after switching from 200% to Fit width; corrected the layout extent reset and added an explicit assertion. |
| Same PDF UI command after refinement | **11/11** at `tmp/p6-c/7772400b32ba4ca4afebebf6bc9b4040/`. Includes real custom-window navigation/zoom/minimum size, cancellation/retry, close/owner close/logout, delayed-save cancellation, native SaveFileDialog cancel, all ten report buttons and the complete 2,003-row report from grid page 41. |
| Read-only process inspection during tests | `Get-CimInstance Win32_Process` was denied by the sandbox; no process state was changed. Test results were obtained from their normal logs. |

The refined targeted scale test measured **21,792 ms** for preparation plus save
of all 2,003 rows. This is a synthetic 287-page report, not a typical-report timing
guarantee. Cancellation/UI responsiveness is tested with deterministic delays.

## Final rebuilding gate

Executed the required full gate on the final implementation, with the necessary
read-only local SQL access:

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File tools/Test-ImplementedModules.ps1 -IncludeReadOnlySql
```

**41/41 passed; zero timeouts.** The non-incremental build reported **24 existing
warnings and zero errors**. Evidence is in
`tmp/regression-20261208-063714-6de063a0/results.csv` and its per-mode logs.

| Suite | Result | Final artifact directory under `tmp/` |
| --- | --- | --- |
| PDF rendering/content/files/session/preview | 27/27 | `p6-c/791e689017804e2cb1738fc2f7cdc7c7/` |
| Preview and export UI/lifecycle | 11/11 | `p6-c/e2cc9ce1db584e628e6abe821b681937/` |
| Read-only SQL/grid/preview/PDF | 13/13 | `p6-c/27040e4bec404eac8cbd20cd48fb22b6/` |
| Report service | 23/23 | `p6-a/3c916415bd394a6d90d4115e79a3d44f/` |
| Report UI | 15/15 | `p6-b-redesign/7593ce16713a4a0fae4e1b035ddbb734/` |
| Independent report SQL | 16/16 | `p6-a/c344cdd6f72b496981ea6ae1d5b3af1f/` |
| Report SQL/UI | 16/16 | `p6-b-redesign/a892e27053c34fffb0d9100f8fb8f5cc/` |

Final scale measurement: **21,798 ms** for 2,003-row preview preparation and save
from grid page 41. The separate PDF generation plus complete content-inspection
test took **5,382 ms**, with 287 pages. These measure different operations. All
rows/order are checked; neither is a universal duration guarantee.

### Preservation

Entry inventory: **351 files**. At completion, **339 byte-identical**, **12 changed
within scope**, **4 additive**, **zero removed**. Changes are seven report/PDF
source/test files and five documentation files. Additions are the preview form,
model, tests and this receipt. All **270/270** source-manifest entries match the
tested tree (`tmp/p6-c-preview/final-source-manifest.json`). No implementation
changes were made after the final rebuilding gate.

Existing Designer/resx files, logos/resources/assets, dependency versions and
locks, report models/query semantics, database scripts, previous P6 plans and
prior P6-A/B verification, unrelated pending P5 documents and photographs remain
preserved. All-ten-table and photo fingerprints passed in the read-only suites.
The original P6-C verification gains only a pointer to this refinement; its
historical content remains. HEAD/P5 remain
`35b376ff1abc12d14df698d9affca62b2d5ec31a` on `codex/p6-a-report-services`.
No commit, push, merge, branch switch, SQL mutation or P6-D execution occurred.

## Visual review and limits

Executed the bundled Python interpreter with
`tmp/p6-c-preview/visual_review.py`; Poppler rendered **16 document selections,
51 pages**, exit 0, from this final gate's actual PDFs. Output and the page
inventory are in `tmp/p6-c-preview/review/`. Inspected all ten first-page contact
views, all 12 pages of each live catalog, all five long-text pages, all seven
whole-entry pages, empty output and first/second/middle/last scale pages. No
clipping, collisions, missing logo, separated ordinary records or unintended
blank pages were observed in these views. This is bounded visual sampling, not
a claim of manually inspecting all 287 scale pages. Every scale row/value/order
is independently checked by the automated PDF suite.

Also inspected final-gate custom-window captures in
`tmp/p6-c/e2cc9ce1db584e628e6abe821b681937/`, including minimum-size Fit width and
the final landscape page. Existing earlier review artifacts remain intact.
`git diff --check` passed with ordinary LF/CRLF notices.

Inspected real custom-window captures for portrait, landscape and minimum size,
including Fit width after 200% zoom. The final refined images show the common
logo header, readable pages and visible controls without an unwanted horizontal
scrollbar in Fit width. Representative captures are retained in the refined UI
test directory above. Independent PDF tests check page count, A4 aspect ratio,
all columns/ordered values, and cached-byte equality across saves.

Preview generation keeps compressed pages in memory, so time/memory increase
with report size; there is no hidden row/page cap. Native rendering may finish
before a cancellation takes effect. Zoom enlarges the 120-DPI screen preview;
saved vector PDF quality is unaffected. Physical printing, every Windows scaling
configuration and a Visual Studio Designer save/close/reopen were not tested.
Owner approval to finish this approach is not recorded as a completed hands-on
review of the final preview. Stop before P6-D and commit/push/merge.

## Subsequent owner review — 8 December 2026

The owner reports: "all report types are looking fine when viewed in pdf format."
Record all ten reports' PDF appearance as accepted by the owner. This is reported
acceptance, not independent observation of their session. It does not separately
establish physical printing, each page/formatting edge case, grid counts/filters,
logout/navigation or a Visual Studio Designer save/close/reopen.

The owner authorized preparing the P6-D implementation plan. See
[P6_D_PLAN.md](P6_D_PLAN.md); implementation and its rollback-only scratch tests
await explicit approval. All 270 final source-manifest entries still match.
No fresh build/test, SQL work or application change occurred in this planning
turn. The final 41/41 P6-C receipt above remains the latest executed gate.

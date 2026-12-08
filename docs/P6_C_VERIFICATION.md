# P6-C — PDF export verification

**8 December preview refinement:** the owner subsequently approved continuing
the custom preview before saving. See
[P6_C_PREVIEW_VERIFICATION.md](P6_C_PREVIEW_VERIFICATION.md) for the current
workflow and fresh verification. The export-only receipts below are preserved
as history and are not substituted for checks of the revised tree.

Implementation: 7–8 December 2026. Handoff: 8 December 2026 (Asia/Manila).
Authorization: owner explicitly approved P6_C_PLAN and its packages, then required
a professional, consistent header including the existing logo for every report.
The subsequent instruction to continue retains this scope. No P6-D or publication.

## Implemented behavior

All ten report variants export through the accepted Report Center's existing
buttons. The PDF captures the active immutable snapshot, all applied filters,
exact columns and row order, all matching rows across display pages, historical
recorded names/fines, selected-driver identity and snapshot time. No query occurs
during generation. Pending inputs, driver searches and active loads block export.
An applied empty snapshot can be exported with an explicit empty-result message.

Every page uses the same compact owner-provided Manila-TMO logo, organization
heading, report identifier, exact report title, green rule, Manila generation
timestamp and page footer. Portrait serves R-01/02/03/06; landscape serves
R-04/05/07/08/09/10. Repeated column headings, weighted column widths, alternating
rows and shared PHP/date/null formatting keep the table printable. Ordinary
multi-line entries paginate as complete records. Exceptionally long descriptions
can continue across pages without clipping or counting as extra records.

The unchanged `assets/ManilaTMO-Logo.png` is embedded as an application resource.
QuestPDF 2026.9.2 generates PDFs locally; test-only PdfPig 0.1.16 independently
reads them. Lato is bundled; system fonts are disabled for deterministic output,
and missing glyphs fail rather than silently corrupting text. The approved
coursework licensing basis and 16 retained/deployed upstream notice files are
documented in [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md).

SaveFileDialog captures the destination before explicit replacement confirmation.
A uniquely created same-directory temporary file is fully generated and flushed
before a non-overwriting move or confirmed atomic replacement. Changed, locked,
read-only or inaccessible destinations fail without replacing the original.
There is no delete/copy fallback. Cleanup failure is reported explicitly.
Generation runs off the UI thread. Duplicate submission/filter/tab changes are
blocked while Cancel/close/logout remain available. Publication admission is
ordered against the captured session; an already-admitted rename can complete
after logout. Native rendering may finish before cancellation cleanup completes.
Diagnostic logging retains safe type/stack details and omits report content.

## Commands actually executed and failures retained

Commands below were run from the repository root. Evidence is ignored under
`tmp/p6-c/` and `tmp/regression-*/`; none is a SQL mutation suite.

| Command/check | Observed result |
| --- | --- |
| `git status --short`, `git branch --show-current`, `git rev-parse HEAD P5`; SHA-256 entry manifest | Pending owner/prior P6 work inspected and preserved. Entry inventory: 323 non-ignored files. Same branch and P5/HEAD. |
| `powershell.exe -NoProfile -ExecutionPolicy Bypass -File tools/Test-ImplementedModules.ps1 -IncludeReadOnlySql` (restricted baseline) | 28/38 passed; ten SQL modes failed with local encryption/access restrictions. Build had 24 existing warnings, zero errors. `tmp/regression-20261207-212119-eca6b4ab/`. |
| `dotnet restore ManilaTMO.sln` | Restricted attempt failed NU1301/socket access; interrupted after collecting failure. Retried with approved external access and restored both approved packages successfully. Existing SqlClient/transitive versions did not change. |
| `dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --sql --sql-failure` (required access) | 15/15, including real local SQL connection/SELECT 1. `tmp/smoke-tests/21346201c6584aed8eb10400ebb59454/`. No encryption configuration was weakened. |
| `dotnet build ManilaTMO.sln --no-restore -c Debug` (iterative builds) | Initial production build: zero errors, two added obsolete-API warnings corrected to current APIs. Initial test build: ten errors from an ambiguous FakeService import and overloaded extraction method groups; corrected explicitly. Final build receipts retain only the 24 existing warnings. Logs: `build-first.log`, `build-tests.log`, `build-tests-fixed.log` and subsequent named logs in `tmp/p6-c/`. |
| `dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --reports-pdf` | First 20/22: a row continuation disturbed whole-page text comparison, and one replacement attempt returned a handled I/O error. Later unchanged replacement logic passed repeatedly; that first I/O cause was not conclusively isolated. Ordinary-row pagination and independent per-column extraction were strengthened. Final targeted 25/25 at `tmp/p6-c/7699a29303c94ea7bb8665eda97dceeb/`. |
| `dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --reports-pdf-ui` | Expanded 7/7, including native Windows SaveFileDialog cancellation. `tmp/p6-c/6b425e7f8f3c491e8291ffcb624f003b/`; final full-gate receipts supersede targeted evidence. |
| `dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --reports-pdf-readonly-sql` (required access) | Initial 10/13: whole-page extraction misidentified catalog cells spanning pages. Per-column extraction then verified all values/order across continuations: 13/13. Latest targeted whole-record layout: `tmp/p6-c/2ff15ae85296462f8eafa34db4e9575c/`. SQL/photo preservation passed even in the initial failed-content run. |
| Full gate before final visual refinement | 41/41, no timeouts, 24 existing warnings/zero errors: `tmp/regression-20261207-213842-139845fa/`. Not substituted for the final revised-layout gate. |
| Intermediate visual refinement/gate | Individual-cell page prevention separated short and long cells of one record. Visual inspection caught it despite text equality. The in-progress gate `tmp/regression-20261208-013906-974da28a/` was intentionally interrupted, not counted as a pass. Pagination was moved to a complete-record container; a new test asserts IDs/names/description endpoints remain on the same page. |
| Local PDF tools | `pdftotext.exe` was absent at the guessed bundled path; that read failed and created no text output. Course PDF was instead rendered with available `pdftoppm.exe` and both pages read visually. Source-PDF Symbol/ArialUnicode substitution warnings were observed. Generated reports were rendered successfully using their embedded fonts. |
| `git diff --check` | An added blank EOF line in test README was found and corrected. Final result recorded below; ordinary LF/CRLF notices are not hidden. |

One patch attempt targeted a logger line in the wrong file and did not apply;
it was corrected with separate targeted patches. No reset/revert discarded owner
changes. Initial failures remain in their logs instead of being overwritten by
later pass claims.

## Verification coverage

- Actual PDF parsing verifies exact title, applied filters, each column's ordered
  concatenated cell values/count, logo presence on every page, A4 dimensions,
  page numbering, repeated headings and printable text bounds. Extraction uses
  physical column positions so continued cells remain comparable across pages.
- All ten non-empty and ten empty reports; Filipino accented names and peso glyph;
  nulls, leading-zero identifiers, decimal PHP values, historical/current fine
  distinction and exact-driver/location/date metadata.
- 2,003 unique charge rows, every row in exact order with no duplicates; actual
  UI export from display page 41 retains all rows and the unchanged grid snapshot.
  The deliberately wide scale fixture produces 287 pages. Measured generation plus
  independent inspection is retained in each run's `scale.txt`; no hidden row cap.
- A five-page single description retains all 700 unique terms and a 600-character
  unbroken token. Ordinary long catalog entries have a separate same-page identity/
  description regression test. Very long records are allowed to continue.
- Native SaveFileDialog cancel; injected dialog cancel/session/input changes;
  pending filters, empty export, duplicate calls, UI responsiveness and close/logout.
- New file/confirmed replacement, changed destination before and during render,
  real Windows file lock and read-only attribute denial, retry, injected access/
  render/publication/cleanup failures, pre-cancel and unsupported glyph rejection.
  Only newly created test files have their read-only attribute changed/restored.
- Cancel/logout before publication, delayed renderer ignoring cancellation,
  and successful completion after publication admission; no late disposed-form
  success notification. No email, upload or sharing integration.
- Real SQL -> grid -> PDF for every report and selected searches/drivers, with
  independent raw-table expectations and before/after all-ten-table/photo hashes.
  No inserts, updates, deletes, fixture packages, rollback suites or database setup.

## Final gate and preservation receipt

Executed the final mandatory command with the required local SQL access:

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File tools/Test-ImplementedModules.ps1 -IncludeReadOnlySql
```

**41/41 passed; zero timeouts.** Non-incremental build: **24 existing warnings,
zero errors**. Evidence: `tmp/regression-20261208-014156-3e3c00ba/results.csv`
and per-mode logs. This run follows the last layout change and the new
whole-record pagination regression test. No production/test/runner changes were
made afterward; only documentation and ignored review artifacts were updated.

| Suite | Final result | Artifact directory under `tmp/` |
| --- | --- | --- |
| PDF generation/content/files/session | 25/25 | `p6-c/7544d8b8d00345aaa7404f2ce17b4dfe/` |
| PDF UI/native Save dialog/lifecycle | 7/7 | `p6-c/fef733a573e64d54881ae1d5ff96d7a8/` |
| Read-only SQL/grid/PDF/preservation | 13/13 | `p6-c/d0a63311fb2c4424b9d35c9605b9154c/` |
| Report service | 23/23 | `p6-a/349e7c0e7f9041ecbad59058a88605b6/` |
| Report Center UI | 15/15 | `p6-b-redesign/0e99ac35b9864311bcbb8d9d1551ca37/` |
| Independent read-only SQL reports | 16/16 | `p6-a/0a70b10588dc41f3867f4fec801e6f7f/` |
| Read-only SQL/Report Center UI | 16/16 | `p6-b-redesign/bfda4895e3f14b71b22b896fef0debf6/` |

The 2,003-charge generation plus complete PDF inspection took **5,481 ms** in the
final PDF suite and produced **287 pages**. This is a combined test measurement,
not a promise that every export takes that duration. UI responsiveness was tested
separately with delayed generation and message-loop work.

All **267/267** entries in `tmp/p6-c/final-source-manifest.json` match the final
tested tree. Of **323** entry files, **308** remain byte-identical; **15** changed
within approved PDF integration, project/lock/test/runner and status/handoff/
changelog scope. **28** files are additive (PDF implementation/tests, test lock,
16 upstream notices and two documentation files); no entry file was removed.
Original P6 plans and prior verification documents, report models/queries/services,
all non-report management Designers/resx, the report resx, existing assets/logo,
database scripts and unrelated pending P5 files remain byte-identical.
The report Designer changes are limited to five obsolete status-label strings.
Existing package versions are unchanged apart from adding approved PDF packages.
All 16 vendored notices match their package originals and appear in build output.

`git diff --check` passed with ordinary LF/CRLF notices. Current branch remains
`codex/p6-a-report-services`; HEAD and P5 remain
`35b376ff1abc12d14df698d9affca62b2d5ec31a`. No commit, push, merge, branch switch,
SQL mutation, catalog/history change, photo write or P6-D execution occurred.

## Rendered review artifacts

The final generated PDFs are rendered by the ignored helper
`tmp/p6-c/visual_review.py` using the bundled `pdftoppm.exe`, with Pillow contact
sheets and pypdf page inventory. It reads final-gate artifact paths, so the review
copies correspond to the final tested application. Output, full-size PNGs and
`render-evidence.json` are in `tmp/p6-c/review/`.

Executed the bundled Python interpreter with `tmp/p6-c/visual_review.py`: **16
document selections, 51 rendered pages**, exit 0. Inspected final contact sheets
for all ten report first pages, every page of both 12-page catalog reports, all
five long-description pages, all seven whole-entry pages, the scale samples and
the empty report. Also inspected full-size representative portrait, catalog and
twelve-column pages. Shared headers/footers, row grouping, wrapping, margins,
empty state and continuation pages showed no observed clipping, collisions,
missing logos or unintended blank pages. These findings are bounded to the
rendered artifacts; owner normal-reader and print review remains pending.

Local representative review copies:

- `tmp/p6-c/review/Drivers-by-Age.pdf` — portrait, actual applied SQL snapshot.
- `tmp/p6-c/review/Violation-Catalog.pdf` — landscape, full active catalog.
- `tmp/p6-c/review/Driver-Violations-by-Location.pdf` — twelve-column historical charges.
- `tmp/p6-c/review/Empty-Report.pdf` — synthetic empty report with explicit message.

Automated content/bounds checks cover every page of the scale report; visual
inspection samples first, second, middle and last scale pages rather than claiming
manual inspection of all 287 pages. Catalog and adversarial long-description/
whole-entry fixtures are rendered in full. Normal-reader/physical-print owner
acceptance is still required and is not inferred from these rendered checks.

## Owner review and limits

Owner manual PDF-reader/print review remains pending. Inspect portrait driver,
landscape catalog and twelve-column driver-violation samples, plus empty output.
Confirm the common logo header, all columns, wrapped values, continued pages,
record counts and applied filters. This is distinct from the already accepted
P6-B UI and from automated PNG review. No actual Visual Studio Designer
save/close/reopen is claimed; rerun the mandatory gate after such a save.

The bundled font covers the required tested Latin characters, not every script;
unsupported CJK is explicitly tested to fail without publishing a damaged PDF.
Network/nonstandard filesystem atomic replacement was not verified; unsupported
operations fail without an unsafe overwrite fallback. Rendering cancellation may
wait for native work to return. No physical print or universal large-data timing
guarantee is claimed. Stop before P6-D and before commit/push/merge.

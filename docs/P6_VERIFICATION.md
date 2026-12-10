# P6 — Mandatory reports, PDF preview and export

## Owner-reported final P6 acceptance — 8 December 2026

In the P7 request, the owner confirmed completing the final P6 manual checklist
and reported that Reports, PDF previews/exports and relevant interface checks
work correctly. Recorded during approved P7-A implementation as **owner-reported
P6 manual acceptance**, not independently observed testing. Earlier pending
manual-check wording below describes the historical stage. Later Designer edits
still require a fresh full regression gate; P7-A records those actual checks.

Date: 8 December 2026 (Asia/Manila).
Status: **P6-D implementation and automated verification complete**; remaining
manual acceptance is tracked separately below. **Published on branch `P6` and
merged into `main` by owner authorization.** P7 is not authorized.

## GitHub publication receipt — 8 December 2026

- Checkpoint [ef9557c](https://github.com/rewisPage/ManilaTMO/commit/ef9557c5b6185003b5422fff4044b2c992507147):
  74 reviewed files, all P6 implementation/tests/docs/licenses and P6-A's P5
  acceptance notes. `git switch -c P6`, explicit `git add`, `git commit` and
  `git push -u origin P6` succeeded. [P6 branch](https://github.com/rewisPage/ManilaTMO/tree/P6).
- GitHub connector PR creation returned HTTP 403 (resource not accessible by
  integration); no PR was created. Native Git completed the authorized merge:
  `git fetch origin`, `git switch main`, `git merge --ff-only origin/main`,
  `git merge --no-ff P6`, then `git push origin main` all succeeded.
- Merge [b7320d9](https://github.com/rewisPage/ManilaTMO/commit/b7320d9dd3649b699fc8fbf46072bec6b023c60a)
  preserves the existing P4/P5 ancestry because remote main was still at P3-D.
  `git diff --quiet P6 main` confirmed the merge tree equals the checkpoint.
  P5 remains `35b376ff1abc12d14df698d9affca62b2d5ec31a`; no history rewrite.
- `git ls-remote origin refs/heads/P6 refs/heads/main` confirmed checkpoint and
  merge refs after publication. Initial sandboxed fetch/remote verification
  failed for filesystem/network access; elevated retries succeeded. GitHub
  reported no push-triggered workflow runs for the checkpoint; no remote CI pass
  is claimed. Existing local P6-D gate remains 42/42, with 24 warnings/zero errors.
- No source edits or new tests during publication; 272/272 tested source hashes
  matched before staging. Staged whitespace findings are recorded below and
  preserved. Runtime PDFs, SQL data, photographs and local settings are excluded.
  This documentation-only receipt follows the merge on main. Remaining manual
  checks are unchanged; no P7 work was started.

## Requirements and implementation

The ten mandatory lists in [Case_Study_7.pdf](Case_Study_7.pdf) are implemented
within the existing .NET 8 WinForms/SQL Server architecture. Approved adaptations
and deferred scope remain as defined by
[System_Planning_Analysis.md](System_Planning_Analysis.md), especially residential
municipality interpretation D-07 and the current-versus-recorded fine distinction.

| Requirement | Implementation/evidence |
| --- | --- |
| FR-040: all ten report lists | P6-A typed read-only queries/snapshots; P6-B five-tab Report Center; independent SQL/grid/PDF matrix |
| FR-041: matching PDF export | P6-C common logo header, all applied snapshot rows/columns/order, Manila timestamp, A4 pagination; P6-D exact value/column comparisons |
| FR-042: ordinary reports exclude deleted tickets, retain historical references | R-09/R-10 charge-level queries; deterministic rollback history/grid/PDF scenarios |
| Calculated ages and residential municipalities | Captured Manila reference date and approved leap-day convention; geographic reference grouping by residential city code |
| Search/filter and snapshot consistency | Management-specific searches; exact DriverID selection; pending inputs block export; immutable complete snapshot across display pages |
| Authentication/lifecycle | Session-protected ReportsForm/preview, cancellation/retry, duplicate suppression and logout/disposal checks |
| NFR-09 responsiveness | Per-report first/repeated service and grid timings; separate preview/save timings, bounded observations rather than guarantees |
| NFR-12 valid/readable PDF and file recovery | All ten/empty/long/large PDFs, shared logo, repeat headings, historical fines; confirmed replacement, atomic publication, cancellation/error preservation |

No bonus analytics, payment/accounting, registration/RBAC, cloud/Excel export,
automated backup, new schema or packaging was added. No new dependency in P6-D;
approved pinned QuestPDF/PdfPig and their licenses remain unchanged. Coursework
licensing and deployment limitations are retained in
[THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md).

## All ten definitions

Columns are explicit and governed by the shared ReportDefinition, so preview and
PDF do not build a different report. R-01–05 and R-07/08 default Active, R-06
defaults All; All/Inactive are explicit choices for master lists. R-09/10 omit
deleted tickets without filtering out deactivated historical references.

| Report | Source tables / row meaning | Implemented order and filters |
| --- | --- | --- |
| R-01 List of Drivers by Age | Drivers + LicenseTypes; one driver, DOB-derived age | Age, surname, first name, DriverID; status, exact age, name/license search |
| R-02 List of City or Municipality | Drivers + GeographicLocations; one qualifying residential city code | City, region, province, city code; driver status and city-name search |
| R-03 List of Drivers by Gender | Drivers; one driver, stored gender | Gender, surname, first name, DriverID; status, gender, name/license search |
| R-04 List of Vehicles by Color | Vehicles + owner Drivers; one vehicle | Color, plate, VehicleID; vehicle status, color, plate/owner search |
| R-05 List of Vehicles by Make | Vehicles + owner Drivers; one vehicle | Make, plate, VehicleID; vehicle status, make, plate/owner search |
| R-06 List of Agency Personnel by Last Name | AgencyPersonnel; one personnel record, no account credentials | Surname, first name, personnel number, PersonnelID; status, surname/name/number search |
| R-07 List of Violations by Name | Violations; one current definition | Name, code, ViolationID; status, category, name/code search |
| R-08 List of Violations by Fine Amount | Violations; one current definition and decimal fine | Current fine, name, code, ViolationID; status, category, inclusive min/max fine, name/code search |
| R-09 List of Driver Violations by Date | TicketViolations + Tickets + Drivers + Vehicles + AgencyPersonnel + GeographicLocations; one recorded charge | Incident date/time, TicketID, charge ID; inclusive incident dates and selected DriverID |
| R-10 List of Driver Violations by Location | Same six tables and charge meaning as R-09 | Barangay name/code, street, incident time, TicketID, charge ID; dates, barangay, literal street and selected DriverID |

R-09/10 show the charge's recorded name/fine and the ticket's original encoder,
not current catalog replacements or the viewing user. Residence is used only by
R-02; R-09/10 use incident location. Vehicle joins do not multiply vehicles.

## Final ten-report acceptance matrix

The matrix is populated from the final read-only integration run's independently
verified SQL, all grid pages/cells and saved PDF column values. Counts describe
the applied default report on current demonstration data, not fixed application
expectations. Grid pages contain at most 50 rows; preview/PDF include all rows.

Final evidence: `tmp/p6-d/41790a6011c041c08c75d5fd0bd2b7fa/acceptance-matrix.json`.
All rows below passed independent SQL, every grid cell and exact ordered PDF
column/value checks. All ten PDF appearances are owner-accepted. Shared remaining
manual limitations are listed in the acceptance section below; R-02 additionally
retains the explicit D-07 interpretation, and R-09/10 retain charge-level meaning.

| Report | Independent SQL / observed grid / PDF verified rows | Preview / PDF pages | Automated accuracy | Owner PDF appearance |
| --- | --- | --- | --- | --- |
| R-01 | 2 / 2 / 2 | 1 / 1 | Passed | Accepted |
| R-02 | 2 / 2 / 2 | 1 / 1 | Passed | Accepted |
| R-03 | 2 / 2 / 2 | 1 / 1 | Passed | Accepted |
| R-04 | 2 / 2 / 2 | 1 / 1 | Passed | Accepted |
| R-05 | 2 / 2 / 2 | 1 / 1 | Passed | Accepted |
| R-06 | 2 / 2 / 2 | 1 / 1 | Passed | Accepted |
| R-07 | 52 / 52 / 52 | 12 / 12 | Passed | Accepted |
| R-08 | 52 / 52 / 52 | 12 / 12 | Passed | Accepted |
| R-09 | 5 / 5 / 5 | 1 / 1 | Passed | Accepted |
| R-10 | 5 / 5 / 5 | 1 / 1 | Passed | Accepted |

These rows are linked by report ID to the definitions/sources/order/filter table
above. The JSON also contains actual applied filters, reference/load timestamps,
column identities, PDF file paths, row meaning and per-report limitations.
PDF verified row counts are supported by complete column-value/order comparison,
not merely the printed total. Empty/filtered/selected-driver and scale cases are
additional tests, not conflated with these default live counts.

## Commands, results and corrections

Fresh baseline full gate **41/41**, 24 existing warnings/zero errors:
`tmp/regression-20261208-065720-9d9f9925/`.
Targeted P6-D integration **14/14**; approved scratch rollback **23/23**.
Final full gate **42/42**, **zero failures/timeouts**, **24 existing warnings and
zero errors**, at `tmp/regression-20261208-125056-d4cd8e67/`. Final integration
**14/14**, report service **23/23**, report UI **15/15**, report SQL and SQL/UI
**16/16** each, PDF **27/27**, preview/UI **11/11**, SQL/PDF **13/13**. All earlier
P0–P5 gate entries passed as well. The approved **23/23** rollback suite is a
separate execution, not an automatically run mutation mode of the full gate.

Exact commands, artifact paths, scenario results and retained evidence-script
failures are in [P6_D_VERIFICATION.md](P6_D_VERIFICATION.md). Production code
needed no correction. Changes are integration/benchmark tests, expanded existing
rollback assertions, test helper/dispatch/runner and documentation. The preview
resource that appeared during the pause is preserved in the final rebuild.

Previous receipts remain intact: [P6-A](P6_A_VERIFICATION.md),
[P6-B initial](P6_B_VERIFICATION.md), [P6-B redesign](P6_B_REDESIGN_VERIFICATION.md),
[P6-C PDF](P6_C_VERIFICATION.md), and
[P6-C custom preview](P6_C_PREVIEW_VERIFICATION.md). Their prior results and
failures are historical evidence, not substitutes for the P6-D final gate.

## Performance and PDF review

The integration matrix separates service load, grid-ready, preview preparation,
cached-file save and independent PDF inspection. First observations are not
forced cold caches. Three repeated loads per report provide warm median/range.
Final observations below are in milliseconds, on .NET 8.0.19, 64-bit process,
Windows 10.0.19045, 12 logical processors. All 40 service-load observations were
below the approximate 3,000 ms demonstration target. That is evidence for this
data/run, not a general performance guarantee.

| Report | First service load | Warm service median (3 repeats) | First grid ready | Preview preparation | Cached PDF save |
| --- | --- | --- | --- | --- | --- |
| R-01 | 49.1 | 6.2 | 156.6 | 346.1 | 6.9 |
| R-02 | 11.0 | 5.4 | 45.3 | 141.7 | 4.2 |
| R-03 | 7.0 | 5.3 | 85.8 | 154.1 | 4.3 |
| R-04 | 10.5 | 5.3 | 117.2 | 144.1 | 3.9 |
| R-05 | 9.2 | 5.2 | 66.5 | 136.3 | 4.0 |
| R-06 | 7.5 | 5.2 | 75.7 | 154.2 | 4.2 |
| R-07 | 8.7 | 6.0 | 146.9 | 1,047.8 | 2.9 |
| R-08 | 8.0 | 5.0 | 114.6 | 994.0 | 4.0 |
| R-09 | 17.2 | 4.7 | 129.7 | 138.4 | 4.5 |
| R-10 | 13.0 | 4.8 | 133.4 | 149.2 | 3.6 |

Grid-ready timings include UI/tab/lookup work and differ from service-only
measurements. Preview includes PDF preparation plus screen images; saving copies
prepared bytes and excludes destination-dialog user time. Inspection is measured
separately in JSON. Warm ranges and raw samples remain in that artifact.

Final synthetic 2,003-row/page-41 preview preparation and save: **22,225 ms**;
separate PDF generation plus full content inspection: **5,509 ms**, 287 pages.
These differ in scope and must not be compared as if they measured the same work.
Rollback scale queries independently verified 2,007 rows per report on the
scratch baseline plus fixtures; they are not the same synthetic data set.

Current demonstration data is small for drivers, vehicles and personnel and
larger for the 52-definition catalogs. Existing tests additionally cover 2,003
charge rows across 41 display pages and 287 PDF pages, plus oversized descriptions,
whole-entry pagination and empty reports. Preview remains asynchronous, but large
outputs take longer and retain compressed page images in memory. Font coverage,
native cancellation and nonstandard-filesystem replacement limits remain.

## Owner manual acceptance

Final agent-rendered inspection covered 55 distinct pages from 18 PDFs: all ten
reports, both full catalogs, all long-text/whole-entry pages, empty/scale samples
and historical fixtures. No clipping/overlap was observed in those pages; common
logo headers, repeated headings, page numbers and PHP amounts remained visible.
See the P6-D receipt and `tmp/p6-d/review/render-evidence.json`. This inspection
does not replace the owner checks below or establish physical print behavior.

| Check | Owner-reported status |
| --- | --- |
| Redesigned P6-B Report Center working | Accepted in prior conversation |
| All ten report types look fine as PDFs | Accepted 8 December 2026 |
| Logout with Reports/preview open | Completed: explicit answer **3** to P6-D checklist |
| MainForm navigation | Completed: explicit answer **4** to P6-D checklist |
| Grid columns/counts, filters/sorting, two-/three-charge row counts | Not yet reported; automated evidence is separate |
| Multi-page PDF output and PHP formatting as a specific manual check | Not yet reported; general PDF appearance acceptance retained |
| ReportsForm in Visual Studio Designer, including save/close/reopen | Not yet reported; a new resource file is not a substitute for confirmation |
| Physical printing / every display scaling | Not reported or independently performed |

If the owner edits/saves Designer files, rebuild and rerun the full gate on that
resulting tree. Do not reset owner edits or treat automated constructors as an IDE
round-trip guarantee.

## Preservation, checkpoint proposal and P7 readiness

**Subsequent publication authorization — 8 December 2026:** the owner approved
staging/committing all P6 work, pushing the exact branch name `P6` and merging it
into `main`. The following proposal records the earlier completion state; its
publication restriction is superseded by this instruction. Before publication,
272/272 tested source hashes still match and remote main is an ancestor of P5.
P6-A's pending P5 acceptance notes belong to this checkpoint; no data/test artifacts
are staged. Confirmed commit/merge references will be recorded after publication.

Publication staging includes 74 files. `git diff --cached --check` reports
pre-existing whitespace in the preserved preview resx and upstream licenses,
plus final blank lines in ReportTabState, ReportsForm/Designer and ReportUiTests.
These previously untracked files were outside the earlier ordinary diff check.
Preserved their tested bytes; do not interpret the earlier diff receipt as a
passing staged-whitespace check. No new source change or test rerun was needed.

Preserve P5 and all prior P6 files, owner forms/resources/assets, the ten-table
schema, accounts, drivers/vehicles, catalog, ticket/charge history and photographs.
Only newly created scratch fixtures were mutated and rolled back; no durable
fixture package, application SQL write, photo change or schema change occurred.
Final preservation manifest results are recorded in the P6-D receipt.

Branch remains `codex/p6-a-report-services`; HEAD and P5 remain
`35b376ff1abc12d14df698d9affca62b2d5ec31a`. The combined P6-A/B/C/D work remains
uncommitted. Proposed checkpoint: one reviewed P6 commit (suggested subject:
`Complete P6 mandatory reports, PDF preview/export and verification`) on the
current branch. Review the pending owner resource and earlier P5 documentation
changes as part of the final diff; do not silently discard or stage unrelated
work. Commit, push, merge, branch/tag creation all require separate authorization.

P7 may be proposed only after final P6 results and remaining manual acceptance
are reviewed and the owner authorizes that phase. No packaging, publishing or P7
implementation is performed here. **Stop after P6.**

# P6-D — Final integration and verification plan

Date: 8 December 2026 (Asia/Manila).
Status: **Planning only. Await owner approval before implementation/test execution.**

## Authorization and starting evidence

The owner reports: "all report types are looking fine when viewed in pdf format"
and authorizes preparation of the P6-D implementation plan. Record PDF appearance
acceptance for all ten reports as owner-reported, not independently observed.
This does not establish a Designer save/close/reopen, physical print, logout or
individual grid/filter/count acceptance check.

Reviewed the P6-D section and global P6 rules in the original attached Pasted
text.txt, the two course-PDF pages, System_Planning_Analysis sections 2.3 and 2.4,
P6-A/B/C plans/verification, current report SQL/models/tests, and the rebuilding
runner. This phase verifies the completed application; no further report-screen
redesign, new report, table, package or feature is planned.

Current branch: `codex/p6-a-report-services`. HEAD and P5 both remain
`35b376ff1abc12d14df698d9affca62b2d5ec31a`. All **270/270** P6-C final source
manifest entries still match during this planning turn. Latest executed gate is
**41/41**, 24 existing warnings/zero errors, at
`tmp/regression-20261208-063714-6de063a0/`. No fresh build/test or SQL execution
is claimed for planning. The pasted brief's older 34/34 checkpoint is historical.

## Implementation approach

1. Inspect pending Git changes, capture source/asset hashes and retain owner edits.
   Run the existing full rebuilding gate with read-only SQL as the fresh P6-D
   baseline before changing test code. Compare warnings/results to P6-C receipts.
2. Reuse the current independent table inventory, report/grid assertions, PDF
   inspector, preview lifecycle checks, schema checks and preservation helpers.
   Add one integration suite that records the complete live SQL -> applied
   snapshot -> grid -> preview -> saved-PDF evidence and timings for all ten
   reports. Do not duplicate production queries in the expected-data oracle.
3. Verify the historical scenarios below. Use existing application records only
   through read-only checks. For deterministic catalog/deactivation/deletion
   transitions, propose the existing new-fixture rollback suite under the bounded
   contract below; its execution requires explicit approval as part of this plan.
   Extend its assertions to pass selected fixture snapshots through grid/PDF
   inspection without adding persistent fixtures.
4. Measure normal report loading, preview preparation and cached-PDF saving
   separately. Exercise existing empty/long-text/large-data tests. Correct only
   demonstrated in-scope defects, preserving the accepted UI/design. A new feature
   or wider change requires a separate scope decision.
5. Extend the runner with the read-only integration mode. Run relevant targeted
   checks after any correction, then the complete final rebuilding gate. Record
   failures and corrections without reducing existing assertions.
6. Produce P6-D and consolidated P6 verification, preserve all earlier receipts,
   record owner review accurately, and provide a checkpoint proposal. Stop before
   P7 and before commit, push or merge.

## Ten-report acceptance matrix

This is the verification inventory, not a new definition of these reports.
Columns/formatting remain those in ReportDefinition and the approved P6-A/B plans.

| Report | Management / data sources | One row means | Existing sort and report-specific filters |
| --- | --- | --- | --- |
| R-01 Drivers by Age | Drivers; Drivers + LicenseTypes | One driver; age computed at captured Manila reference date | Age, surname, first name, DriverID; exact age and name/license search |
| R-02 City or Municipality | Drivers; Drivers + GeographicLocations | One distinct residential city/municipality code among qualifying drivers | City, region, province, city code; city-name search |
| R-03 Drivers by Gender | Drivers; Drivers | One driver with stored gender | Gender, surname, first name, DriverID; gender and name/license search |
| R-04 Vehicles by Color | Vehicles; Vehicles + owner Drivers | One vehicle | Color, plate, VehicleID; color and plate/owner search |
| R-05 Vehicles by Make | Vehicles; Vehicles + owner Drivers | One vehicle | Make, plate, VehicleID; make and plate/owner search |
| R-06 Agency Personnel by Last Name | Agency Personnel; AgencyPersonnel | One personnel record, without account credentials | Surname, first name, personnel number, PersonnelID; surname and name/number search |
| R-07 Violations by Name | Violation Catalog; Violations | One current catalog definition | Name, code, ViolationID; category and name/code text/search |
| R-08 Violations by Fine Amount | Violation Catalog; Violations | One current catalog definition with decimal current fine | Fine, name, code, ViolationID; category, inclusive fine range and name/code search |
| R-09 Driver Violations by Date | Driver Violations; TicketViolations + Tickets + Drivers + Vehicles + AgencyPersonnel + GeographicLocations | One charge of a non-deleted ticket, with recorded name/fine | Incident date/time, TicketID, charge ID; inclusive dates and selected DriverID |
| R-10 Driver Violations by Location | Driver Violations; same six sources as R-09 | One charge of a non-deleted ticket at its incident location | Barangay name/code, street, incident time, TicketID, charge ID; dates, barangay, street and selected DriverID |

R-01–05 and R-07/08 default Active; R-06 defaults All. Explicit All/Inactive
master filters remain. R-09/10 do not suppress charges because a historical
reference is inactive, and do not join current catalog prices into recorded fines.
Sorting stays deterministic, including tie-breakers; no interactive grid sort is
introduced. R-02 remains the approved residential-location interpretation D-07.
AgencyPersonnel/UserAccounts also participate in authentication guards, distinct
from the report data sources above.

For **each row** of the final matrix record: source tables, row meaning, actual
sort/applied filters, total snapshot/grid rows (distinct from the 50-row display
page), independent expected count/order/values, PDF generation status, PDF page
and logical-row counts, exact column/value comparisons, owner visual acceptance
and remaining limitations. Include actual run/path references, never infer Pass
from a report option's existence. Emit an ignored machine-readable evidence file
as well as the documentation table. Do not commit real report datasets.

## Essential historical scenarios

| Scenario | Required evidence |
| --- | --- |
| Two-charge and three-charge tickets | Exactly two and three rows respectively in R-09 and R-10, retained through snapshot/grid/PDF |
| Soft-deleted ticket | Its charge IDs absent from ordinary report output; original ticket/history retained |
| Inactive catalog definition or historical references | Existing valid charges and original encoder remain visible |
| Changed current fine/name | New report reads still show recorded values; an already captured preview saves identical bytes |
| Original encoder | EncodedByPersonnelID links to the correct personnel identity, not the current viewer |
| Residential municipality | R-02 follows driver residence, not ticket incident location; shared/same-named cities remain correctly distinguished |
| DOB-derived age | Birthday, leap-day (approved March 1 convention), month/year boundaries and fixed reference date |
| Vehicle joins | Exactly one row per vehicle, including an active vehicle with inactive owner; repeated makes/colors stay separate |

Existing read-only SQL tests supply independent live expectations; existing
synthetic tests cover large/empty/text edge cases without database writes. Do not
claim a fixture scenario is present in live data unless its IDs/conditions have
actually been verified.

## Proposed rollback-only SQL contract — approval required

Command, **not executed in this planning turn**:

```powershell
dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --reports-sql --allow-scratch-writes
```

- Use only the existing `ManilaTMO_P1A_Verification` database for writes; validate
  its exact name/schema before any mutation. `ManilaTMO` is read/fingerprinted only.
- Reuse the inspected ReportSqlTests.Scratch fixture sequence. Per run it creates
  two personnel/accounts, two drivers, two vehicles, one enforcer, four violation
  definitions, three initial tickets/seven charges, then 1,000 additional
  tickets/2,000 charges for scale. All use new test identities; reference tables
  are read only. No increased fixture volume is proposed.
- All inserts and fixture-only updates occur in the harness-owned transaction;
  always roll back in finally. No commit, reseed, database reset, import, schema
  change, original-row update/delete or photo-file write. Identity counters may
  advance despite rollback; do not restore them by reseeding.
- Fingerprint all original rows in all ten tables before/after, and original key
  ranges inside the transaction. Retain original photo manifests. Stop/report on
  a preservation mismatch rather than attempting automatic cleanup or repair.
- Test PDF/screenshot artifacts use unique ignored directories. No earlier P4/P5
  durable package is rerun. Previously consumed durable approvals are not reused.
- If declined, run the read-only/synthetic portions and explicitly leave fresh
  SQL mutation-transition verification incomplete. Any persistent fixtures would
  require a separate bounded plan; none are proposed here.

## Full regression and performance strategy

Baseline and final gate command:

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File tools/Test-ImplementedModules.ps1 -IncludeReadOnlySql
```

Reuse all 41 current entries: build, P0 connection/offline startup, P2 auth and
personnel, P3 masters and typed grids, P3.5 catalog, P4 tickets/photos, P5
read/edit/password-confirmed deletion, P6 reports/UI/PDF/preview and session
lifecycle. Existing read-only SQL suites call the P1 complete-schema/index/guard
verification; add read-only integrity/orphan checks where missing. Catalog
assertions use session-local table variables, not application-row writes.
Earlier P4/P5 committed-operation receipts remain historical evidence; the gate
does not repeat durable SQL mutations. If a newly found repository/write defect
needs another mutation suite, scope its rollback execution separately.

Proposed added mode: `--reports-integration-readonly-sql`, included only under
`-IncludeReadOnlySql`; expected gate size 42 if exactly one mode is added. Actual
counts and failures must be recorded after execution, not assumed now.

Record initial-load and three repeated-load timings per report on unchanged
demonstration data, with row counts, timing boundaries and environment. Report
the first observation separately from warm median/range; do not claim an OS/SQL
cold cache without controlling it. Measure grid-ready time, preview preparation
and cached-PDF save separately from independent PDF parsing. Compare ordinary
report loads to the approximate three-second planning target; report overruns
and investigate, without inventing a guaranteed threshold or hiding failures.

Repeat the existing 2,003-row/page-41, multi-page, whole-record, very long text,
empty report, selected-driver, pending-filter, cancel/retry and logout tests.
Recheck message-loop responsiveness, duplicate suppression and close during a
pending save. Record preview memory/size observations if measurable without a
new dependency; no unsupported constant-memory claim. P6-C's prior 21,798 ms
large-preview result is context, not this phase's benchmark. Render representative
final PDFs with existing local tools; inspect all pages of the long-text fixtures
and representative scale pages. Keep automated versus manual evidence separate.

## Proposed files and dependencies

| File | Proposed work after approval |
| --- | --- |
| `tests/ManilaTMO.SmokeTests/ReportIntegrationTests.cs` (new) | Consolidated per-report evidence, timings, read-only integrity and integration checks using existing helpers |
| `tests/ManilaTMO.SmokeTests/Program.cs` | Dispatch the new mode before generic report dispatch |
| `tests/ManilaTMO.SmokeTests/ReportSqlTests.cs` | Extend bounded fixture assertions to verify charge snapshots through grid/PDF; no new durable writes |
| Existing report/PDF/UI test files | Small helper reuse or missing regression assertions only, as required |
| `tools/Test-ImplementedModules.ps1` | Add the read-only integration mode; preserve all existing entries/assertions |
| `tests/ManilaTMO.SmokeTests/README.md` | Commands, scopes, fixture guard, evidence and timing interpretation |
| `docs/P6_D_VERIFICATION.md` (new) | Actual execution, matrix, failures/corrections, benchmarks and preservation receipts |
| `docs/P6_VERIFICATION.md` (new) | Consolidated P6 requirements/results, all report definitions, owner status, limits and checkpoint/P7-readiness proposal |
| `docs/PROJECT_STATUS.md`, `CODEX_START_HERE.md`, `CHANGELOG.md` | Current authorization, results and handoff |

No production UI/service/repository change is planned unless a demonstrated P6
defect needs correction. No new NuGet package, Windows component, PDF engine,
font, data table or setup/deployment work. Preserve all owner-designed forms,
resources/logos and existing PDF/preview behavior. Setup documentation changes
only if verification exposes a missing instruction; P7 packaging is excluded.

## Manual acceptance and unresolved items

Already reported: redesigned P6-B report form works; all ten report types look
fine as PDFs. Record these statements without expanding them into other passes.
At final review, ask only for remaining or materially changed checks: correct
grid columns/counts, applied filters/fixed sorting, R-09/R-10 charge counts,
multi-page behavior and PHP formatting if not specifically confirmed, logout
with ReportsForm/preview open, Main navigation, and actual Visual Studio
Designer save/close/reopen. Rerun the build/full gate after any Designer edit.
Physical printing has not been reported and must not be implied by PDF viewing.

The substantive approval item is the bounded rollback-only scratch run above.
No remaining report-definition redesign is proposed. Access or missing baseline
records may block individual checks; report those limitations, not invented
passes. Runtime resource/font/filesystem limits from P6-C remain documented.

The final consolidated report will propose a P6 checkpoint on the current branch
and state readiness or blockers for P7. It will not create a commit, tag, branch,
push or merge without later authorization. **Stop after P6; do not start P7.**

## Planning-turn receipt

Only this plan and phase status/handoff/changelog/owner-review documentation are
changed. Read Git status/branch/HEAD/P5, relevant local source/tests and the
provided brief; rechecked all 270 source hashes unchanged. No build, test suite,
SQL connection/mutation, package install or application/Designer edit was run.
No P6-D implementation has begun. Await approval of execution and the explicitly
described rollback-only contract before dependent work.

`git diff --check` passed with ordinary LF/CRLF notices. One documentation patch
initially failed because its context omitted the remainder of an existing line;
the file was reread and the corrected patch applied successfully. No owner edit
was reset or replaced to resolve that mismatch.

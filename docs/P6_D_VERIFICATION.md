# P6-D — Final integration and verification

Date: 8 December 2026 (Asia/Manila).
Authorization: owner approved executing [P6_D_PLAN.md](P6_D_PLAN.md), including
its bounded new-fixture rollback-only tests, then instructed continuation to
completion. No publication or P7 authorization is inferred.

## Scope and implementation

Production C# forms/services/repositories, report definitions and PDF layout were
not changed in P6-D. Added `ReportIntegrationTests.cs`, its explicit read-only
dispatch and a 42nd full-gate entry. Reused the independent SQL inventory, existing
grid/PDF inspectors, production preview/export services and preservation helpers.
The grid helper now returns the actual visited row count and accepts an explicit
expected export-button state; existing callers still assert the disabled state.
No old assertions were removed or weakened.

The integration suite checks all thirteen foreign-key relationships for orphans,
rejects disabled/untrusted foreign keys, and uses the existing complete
schema/index/guard verification. For each report it compares independent SQL
expectations, every raw/formatted grid cell on every page, preview/PDF page counts
and complete ordered PDF column values. It asserts that preparation/saving do not
reload the report or replace its snapshot/page. A final completeness assertion
requires all ten reports in `acceptance-matrix.json`.

Timing wrappers distinguish initial/repeated service loads, grid-ready time,
preview preparation, saving cached bytes and independent PDF parsing. No timing
assertion was relaxed. Managed-memory before/after samples and compressed preview
image sizes are observations, not peak, native-memory or retained-allocation
measurements. Test artifacts and data remain ignored under `tmp/`.

Extended the existing scratch suite to carry two-/three-charge snapshots and
inactive historical references through a real grid and PDF export. While a
prepared preview is open, the test changes only a new fixture's current catalog
fine/name, then checks a fresh query and the saved file. Recorded fine PHP 12.34
and recorded name remain intact; saved bytes equal the bytes prepared before
the catalog change. The new current fine is PHP 777.77 then PHP 999.99.

## Executed commands and receipts

Commands ran from the repository root. SQL-enabled runs used the required local
Windows SQL access; no SQL settings were weakened and no package was installed.

| Command/check | Actual outcome |
| --- | --- |
| `git status --short`, branch/HEAD/P5 checks, entry SHA-256 inventory | Preserved pending P5/P6 work; captured 356 existing non-ignored files in `tmp/p6-d/entry-manifest.json`. |
| `powershell.exe -NoProfile -ExecutionPolicy Bypass -File tools/Test-ImplementedModules.ps1 -IncludeReadOnlySql` before test edits | Fresh baseline **41/41**, zero timeouts, **24 existing warnings/zero errors**. `tmp/regression-20261208-065720-9d9f9925/`. |
| `dotnet build ManilaTMO.sln --no-restore -c Debug` | Targeted incremental build passed, zero warnings/errors in that incremental output. Existing projects were not rebuilt; this does not erase the 24 warnings in the full non-incremental build. `tmp/p6-d/build-first.log`. |
| `dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --reports-integration-readonly-sql` | **14/14**. `tmp/p6-d/8eb3a77e05ac411aaf7daae1900833cd/`; log `tmp/p6-d/integration-first.log`. No application data/photo change. |
| `dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --reports-sql --allow-scratch-writes` | **23/23**. `tmp/p6-a/a2ce08db667149578a5a4450a3d0bd97/`; log `tmp/p6-d/rollback-first.log`. Outer transaction rolled back; all original scratch/application rows and photos preserved. |
| Final full rebuilding gate, same command as baseline | **42/42**, zero timeouts, **24 existing warnings/zero errors**. `tmp/regression-20261208-125056-d4cd8e67/`. Includes the new resource file and read-only integration mode. |

No test or application compile assertion failed in the targeted P6-D checks.
One evidence-script attempt passed a string's nonexistent `.Path` to Get-FileHash
and failed to create the source manifest. A subsequent attempt to archive that
nonexistent output also failed. Corrected the evidence script with the actual
path string and terminating error handling; verified 272 populated hashes in
`tmp/p6-d/final-source-manifest.json`. These were evidence-script failures, not
test passes, database operations or source changes.

## Approved rollback contract and results

The only SQL mutations in P6-D were the explicitly approved report fixture run
against `ManilaTMO_P1A_Verification`, after exact database/schema guards. The
existing fixture volume was retained: two personnel and two accounts, two
drivers, two vehicles, one enforcer, four definitions, three initial tickets and
seven charges, followed by 1,000 tickets and 2,000 charges. Original/reference
rows were never mutated. All inserts and fixture updates were under the existing
outer transaction with rollback in finally; no commit, reset, import, reseed,
photo write or P4/P5 durable-package rerun occurred. Identity counters can advance
despite rollback and were not reset.

Before/after full ten-table fingerprints and original-key-range checks passed,
as did application-table and original-photo preservation. The scale query
returned 2,007 active rows in each charge report in this scratch dataset, with
independent ordered values checked. Read times were 42.5 ms and 68.4 ms for R-09
and R-10 respectively; these do not include UI/PDF preparation.

| Essential scenario | Evidence/result |
| --- | --- |
| Two-charge ticket, three-charge ticket | Exactly two and three target rows in both R-09/R-10; grid and PDF verified |
| Soft-deleted ticket | Deleted fixture's charges excluded; original rows/history preserved |
| Inactive catalog and historical references | Charges retained with inactive driver/owner/vehicle/enforcer/encoder; grid/PDF verified |
| Current catalog name/fine changes | Fresh charge reports keep recorded values; open preview saves identical prepared bytes |
| Original encoder linkage | Original encoding personnel number retained instead of the viewer |
| Residential municipality | Same-city barangays group once; same-named cities remain distinct; uses residence |
| DOB-derived age | Birthday/leap-day/month/year boundaries match independent calculation |
| Vehicle join multiplicity | Active vehicle with inactive owner appears once; equal make/color identities stay separate |
| Full results | Snapshot remains complete above 50 rows; independent scale order/count preserved |

Four historical review PDFs and grid captures are in the rollback artifact
directory: R09/R10 `two-and-three-charges` and `inactive-and-frozen`.

## Rendered PDF inspection

Executed the bundled Python interpreter on `tmp/p6-d/visual_review.py`, using
existing Poppler/Pillow/pypdf tooling. Evidence is in
`tmp/p6-d/review/render-evidence.json`: 20 render selections across 18 distinct
PDFs, 57 page renders (55 distinct PDF pages). Inspected the ten-report contact
sheet, all 12 pages of each catalog, all five long-text pages, all seven
whole-entry pages, the empty report, scale pages 1/2/143/287, and all six pages
of the four historical PDFs. Consistent logo headers, repeated headings, page
numbers and PHP amounts are visible; no clipping/overlap was observed in these
reviewed pages. Historical examples visibly retain PHP 12.34 and the two-/three-
charge rows. This is agent-rendered inspection, not physical printing or an
additional owner acceptance. The other scale pages were content-tested, not
individually visually inspected.

A continuation poll of the completed render session returned an unknown process
ID. Its completed JSON and all output images were subsequently read and verified;
no test or render success was inferred from that failed poll.

## Final gate and preservation

Final rebuilding gate: `tmp/regression-20261208-125056-d4cd8e67/`.
`results.csv` records **42 entries, zero failures, zero timeouts**. All previous
gate entries remain. Final suite receipts:

| Suite | Result | Artifact directory under `tmp/` |
| --- | --- | --- |
| P6-D integration/read-only integrity/timings | 14/14 | `p6-d/41790a6011c041c08c75d5fd0bd2b7fa/` |
| Report services | 23/23 | `p6-a/1cfe3b1981e440de9789d1c121b2d541/` |
| Report UI | 15/15 | `p6-b-redesign/dd928121839e4bb88ca126faf89b9296/` |
| Report SQL | 16/16 | `p6-a/723a5030ff654e95ac8ad4f97c4d026f/` |
| Report SQL/UI | 16/16 | `p6-b-redesign/0f6c142306a94c8983a11ce747ece717/` |
| PDF files/content/session/preview | 27/27 | `p6-c/f8a679ded6064996ba29bc9fa3476a81/` |
| Custom preview and export UI | 11/11 | `p6-c/ab78a324f1b24709b960fface58fd0d8/` |
| SQL/grid/preview/PDF | 13/13 | `p6-c/b46d5cd6bb9c440288de7700e95f9a83/` |

The approved rollback receipt remains **23/23** at the separate path above; it
is deliberately not part of the read-only regression runner. No rollback rerun
was needed after the final build: no test/application code changed after its
successful run; the additive empty resource and README were included in the gate.

All **272/272** final source-manifest entries match the tested tree. Of 356 entry
files, **348 remain byte-identical**, **8 changed within test/runner/README and
status/handoff/changelog scope**, **zero removed**. Four files are additive:
integration tests, two verification documents and the separately appearing
preview resource. All entry production source, existing Designer/resx, packages,
assets/logos, database scripts, original P6 plans/prior verification and unrelated
P5 documents remain unchanged. No production fix was required. Git remains on
`codex/p6-a-report-services`; HEAD/P5 are still
`35b376ff1abc12d14df698d9affca62b2d5ec31a`. `git diff --check` passes with the
existing LF/CRLF notices.

A new `Forms/ReportPdfPreviewForm.resx` appeared between entry and continuation.
It has zero data entries and was not created, removed or edited by this P6-D
work. Preserved SHA-256:
`4363CD7D5B8671C72442CE1A1BFC10D64EBD24B2D718B54BD4FCD025E4967298`.
The final gate rebuild includes it. Its presence does not establish an owner
Designer save/close/reopen pass; only explicitly reported checks are accepted.

## Owner review, handoff and limits

Owner-reported completed checks: redesigned ReportsForm working (P6-B), all ten
PDF appearances, logout with Reports/preview open, and MainForm navigation. In
response to the five-item P6-D checklist, the owner explicitly answered **3 and
4**. Grid columns/counts/filters/sorting including two-/three-charge rows,
multi-page/PHP-format review and ReportsForm Designer save/close/reopen remain
unreported as manual checks, although relevant automated checks run here.
No physical print or universal display-scaling result is claimed.

Large preview preparation stores compressed pages in memory and its duration
scales with report size. Screen preview uses 120-DPI pages; saved PDF text remains
vector. Unsupported script coverage, native cancellation latency and unsupported
filesystem replacement limits remain as documented in P6-C. Benchmarks describe
this machine/data/run, not an unconditional performance guarantee.

See [P6_VERIFICATION.md](P6_VERIFICATION.md) for the consolidated requirements,
report matrix, timings, manual acceptance and checkpoint/P7 readiness proposal.
Remain on the current branch; no commit, push, merge or P7 execution.

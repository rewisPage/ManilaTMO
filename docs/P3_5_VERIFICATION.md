# P3.5 verification

## Git publication - 2 December 2026

Owner explicitly authorized committing/pushing all edited and added project files
under P3-D and merging into main. Fetched origin; both local branches were current.
After verifying P3-D was an ancestor of main, advanced its local pointer to main,
switched to P3-D, and staged all 45 non-ignored project changes. This preserved the
previous main merge history; no remote history was rewritten or force-pushed.

Commit eccd75d was pushed to origin/P3-D. `git merge --no-ff P3-D` created
conflict-free main merge 56d88c4; `git push origin main` succeeded. Remote head
inspection confirmed both hashes. `git diff --exit-code P3-D HEAD` passed after
merge. Current data/artifact checks and all 49 form/asset hashes passed before
staging. No implementation changed relative to the existing passing regression
evidence, so no redundant test run or SQL operation was performed. Scoped staged
whitespace checks passed; owner Designer whitespace remains preserved.

Publication documentation is recorded in a subsequent documentation-only main
commit. Ignored temporary evidence/build artifacts were not force-added. P4 is
not authorized. Earlier statements withholding publication describe prior gates.

## Current final result - 2 December 2026: expanded catalog complete

The owner requested enough candidate data to exercise pagination and removal of
demos, then approved (1) explicit verified offense-tier variants, (2) the exact
47-record dataset, and (3) application execution of 030_expand_catalog.sql.
Commit/push was expressly withheld and remains unperformed.

**Current database: 52 active national coursework references + 3 inactive demos =
55 definitions.** The expansion inserted 47 rows, IDs 9-55. Matching rerun inserted
zero and matched 47. The existing page size remains 50; actual deployed navigation
passed **Next: 50 -> 2 rows; Previous: 2 -> 50 rows**. No production form change.

### Expansion evidence and approved data

[Expansion review](P3_5_EXPANSION_REVIEW.md) and
[approved snapshot](p3-5-review/approved-expansion.json) contain the exact 47 additions,
SHA-256 `6F6A3BA76173665788571C7ADC8E7EBA1E918C680468448AA7BAB7E4A81020B9`.
Thirty-six Part 6 subjects now have individually priced official LETAS rows
1j1-1j36; amounts were not inherited from the generic catch-all. Four reckless,
three driver-seatbelt and four helmet tiers are explicit manually selected
definitions, not an automatic history/fine engine. Thirty-nine held subjects map
to 47 records; 19 candidates remain held and 34 excluded.

Official LETAS indexed pages 2-7 (printed 207-212) supplied row/driver-column
evidence. Both official-host full PDF downloads returned HTTP 403; full-document
rendering/visual review is not claimed. Full saved official LTMS driving text and
official Supreme Court legislative HTML supplied tier/context corroboration.
The manifest explicitly carries indexed-evidence limits and national coursework
labels. No assertion of current legal effectivity or Manila ordinance rates.

### Demo removal, application execution and preservation

Read-only inspection found one ticket reference each for DEMO-V01 and DEMO-V02;
DEMO-V03 has none. To fulfill removal from the active catalog without breaking
history, all three were deactivated using 020_retire_demonstrations.sql. They
remain accessible through Inactive/All. No definition or ticket was physically
deleted. Only the demos' IsActive and UpdatedAt fields changed.

Each command below used
`sqlcmd -S '.\SQLEXPRESS' -E -C -b -l 5 -t 120 -i <script> -v <variables> -o <log>`
from the repository root, with normal Windows SQL access. All exited 0.

| Script / variables | Actual result | Log under tmp/p3-5-expansion |
|---|---|---|
| 020_retire_demonstrations.sql; DatabaseName=ManilaTMO_P1A_Verification ImportMode=VALIDATE ExecutionApproval=SCRATCH_APPROVED | 3 deactivated, rollback | demo-scratch.log |
| 020_retire_demonstrations.sql; DatabaseName=ManilaTMO ImportMode=APPLY ExecutionApproval=DEMO_REMOVAL_APPROVED | 3 deactivated, committed | demo-application.log |
| 030_expand_catalog.sql; DatabaseName=ManilaTMO_P1A_Verification ImportMode=VALIDATE ExecutionApproval=SCRATCH_APPROVED | 47 inserted, rollback | expansion-scratch.log |
| 030_expand_catalog.sql; DatabaseName=ManilaTMO ImportMode=APPLY ExecutionApproval=APPLICATION_EXPANSION_APPROVED | 47 inserted / 0 matching, committed | expansion-application.log |
| Same application expansion command | 0 inserted / 47 matching, committed | expansion-rerun.log |

Every entry point asserted the existing complete ten-table schema. No identity
reset, definition overwrite, extra table or destructive cleanup occurred. The
read-only Inspect-Application.ps1 helper captured demo-before/demo-after,
expansion-before/expansion-after/expansion-final evidence under tmp/p3-5-final.
Post-expansion checks used `-ExpectedAdded 47 -RequireApproved -IncludeExpansion`;
final rerun/regression comparison used `-ExpectedAdded 0`. Exact 52-record values
matched both approved manifests. Ordered all-column table fingerprints proved
that unrelated rows and historical charges were unchanged. Separate demo-delta
comparison permits only the three status/timestamp changes. The original two
snapshot rows, their references and PHP 100/250 fines are preserved.

### Actual UI and regression checks

- `dotnet build ManilaTMO.sln --no-restore -c Debug`: exit 0, incremental build
  zero warnings/errors. The full rebuild below remains the warning baseline.
- `dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --catalog-expansion-sql --allow-scratch-writes`:
  **15/15**, exit 0. Scratch first/matching/partial import, exact field checks,
  conflicts, duplicate/length/fine rejection, constraints, pagination and
  pre-existing-data preservation passed. Evidence:
  `tmp/p3-5-expansion/7e2d0def47c0494aaa5a99360a0a9f0d/results.txt`.
- `dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --catalog-expansion-deployed-sql`:
  **6/6**, exit 0. Verified 52 exact active references, all three demos inactive,
  preserved demo ticket links, constraints and all-ten-table read-only preservation.
  Real list controls were clicked through Next and Previous; every bound row and
  all 52 editor values matched the approved records. Evidence:
  `tmp/p3-5-expansion/7297417222044092985e512498beb71a/results.txt`.
  Both `expanded-application-page1.png` and `expanded-application-page2.png` were
  opened and visually inspected. Page 1 has Next enabled / Previous disabled;
  page 2 has Previous enabled / Next disabled. Long list text retains existing
  ellipsis and is verified in full through editor controls.
- `dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --catalog-deployed-sql`:
  **5/5**, exit 0, after extending the existing deployed check to both approved
  datasets. Evidence: `tmp/p3-5-b/cec8e0d73837461aa373197e05009b4d/results.txt`.
  All 52 values, paged list/editor controls, constraints and read-only preservation
  passed through the existing command as well.
- `powershell.exe -NoProfile -ExecutionPolicy Bypass -File tools/Test-ImplementedModules.ps1 -IncludeReadOnlySql`:
  **19/19**, exit 0, no timeouts. Evidence:
  `tmp/regression-20261202-125102-73470d31/results.csv`. The added offline expansion
  manifest check joins the existing gate; no assertions were weakened. Full build:
  **22 existing warnings / 0 errors**. The gate used the current source tree and
  completed during the deployment workflow; deployed UI and SQL suites followed.
- `powershell.exe -NoProfile -ExecutionPolicy Bypass -File database/verification/Test-SqlSyntax.ps1`:
  exit 0; 23 SQL files, 93 embedded batches and two parser self-checks passed.
- Existing suites ran sequentially with `dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --<mode> --allow-scratch-writes`:

| Mode | Passed | Log under tmp/p3-5-expansion |
|---|---:|---|
| catalog-sql | 23/23 | catalog-sql.log |
| auth-sql | 13/13 | auth-sql.log |
| personnel-sql | 14/14 | personnel-sql.log |
| drivers-sql | 18/18 | drivers-sql.log |
| vehicles-sql | 20/20 | vehicles-sql.log |
| violations-sql | 17/17 | violations-sql.log |
| enforcers-sql | 13/13 | enforcers-sql.log |

All exited 0. Mutation fixtures were scratch-only and rolled back. Application
checks did not alter imported definitions. The new partial-import test deletes
only its newly created transaction-local fixture before restoring it and rolling
back; no existing user row is removed.

### Final review and limits

All 49 current form/asset files match the fresh expansion baseline. Owner Designer,
MainForm resource and image changes remain intact and documented. No production
form, page-size, schema or automatic penalty feature changed. The existing catalog
read-only check now includes the approved expansion, and shared UI assertions
verify exact contents across all pages rather than assuming five rows.

An initial model-file search used a nonexistent ViolationModels.cs path; the
actual ViolationRecord.cs was read. An incomplete patch-context attempt failed
without changes and was corrected. Full LTO PDF retrieval failed with 403; no
successful download or render is claimed. Scoped Git whitespace checks passed;
whole-tree findings remain in preserved owner Designer comments. Final exact-data,
demo-delta, source/asset-hash and artifact checks are captured in
[expansion-verification.json](p3-5-review/expansion-verification.json).
No actual Visual Studio Designer round trip was performed. No staging, commit,
push or P4. P3.5 expansion is complete; publication remains withheld.

## Historical final result - 2 December 2026: initial P3.5 import complete

The owner separately approved application execution with "I approve" in reply to
the explicit ManilaTMO execution request. The unchanged scratch-verified script
committed **five new records**, IDs **4-8**, on ManilaTMO. A matching rerun committed
**zero inserts / five matches**. There are now eight definitions: three preserved
fictional demonstrations and five labeled national coursework references. This
completion does not certify current legal rates or Manila ordinance applicability.

### Deployed execution and data preservation

Before execution, Git status and current instructions/reports were read. SHA-256
checks proved all three SQL files still matched the prior scratch-verification
artifact hashes. All 49 current form/asset files were baselined separately.

Executed with normal Windows SQL access from the repository root:

```powershell
sqlcmd -S '.\SQLEXPRESS' -E -C -b -l 5 -t 120 -i database/p3-5/010_import.sql -v DatabaseName=ManilaTMO ImportMode=APPLY ExecutionApproval=APPLICATION_IMPORT_APPROVED -o tmp/p3-5-final/application-import.log
```

Exit 0; schema COMPLETE passed; five inserted / zero matching; transaction
committed. The identical matching rerun, with output
`tmp/p3-5-final/application-rerun.log`, exited 0 and reported zero inserted / five
matching. Defaults produced active records without resetting identities. All five
codes, names, descriptions, categories and decimal fines exactly match the approved
dataset. No permanent schema, table, existing definition or ticket change.

Read-only evidence helper `tmp/p3-5-final/Inspect-Application.ps1` was executed
using `powershell.exe -NoProfile -ExecutionPolicy Bypass -File` with these arguments:

| Arguments | Actual result |
|---|---|
| `-Name before` | Ten-table baseline; 3 definitions, 2 historical charges |
| `-Name after-import -Baseline tmp/p3-5-final/before.json -ExpectedAdded 5 -RequireApproved` | Existing rows preserved; 8 definitions; exact approved records verified |
| `-Name after-rerun -Baseline tmp/p3-5-final/after-import.json -ExpectedAdded 0 -RequireApproved` | Every table fingerprint and count unchanged |
| `-Name final -Baseline tmp/p3-5-final/after-import.json -ExpectedAdded 0 -RequireApproved` | Same preservation after all regression runs |

Each corrected invocation exited 0. The helper hashes ordered JSON containing
every column, checks old primary-key ranges and total counts, and verifies exact
approved values. Only Violations gained five rows. Both complete historical rows
are byte-equivalent under the fingerprint comparison: ticket 1, violations 1/2,
original names and fine snapshots PHP 100/250. Existing demo IDs 1/2/3 retain
PHP 100/250/500. Rerun and regression fingerprints include imported timestamps.
The helper is local evidence collection, not an application backup feature.

### Deployed interface and regression results

- `dotnet build ManilaTMO.sln --no-restore -c Debug`: exit 0, 22 warnings/0 errors.
- `dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --catalog-deployed-sql`:
  **5/5**, exit 0. Evidence:
  `tmp/p3-5-b/f84a86e6519b4e09988771cb4c9192b2/results.txt`.
  The production repository/service and real Violations list/editor controls read
  the five exact deployed records. SQL constraints passed and the test left all
  application data unchanged. The captured `application-imported-catalog.png`
  was opened and visually inspected: IDs 4-8, five codes, categories, active status
  and PHP 3,000/3,000/1,000/1,000/1,000 display correctly. Existing ellipsis for long
  list text remains; full editor text equality passes. No Save/Deactivate was
  applied to an approved application row.
- `powershell.exe -NoProfile -ExecutionPolicy Bypass -File tools/Test-ImplementedModules.ps1 -IncludeReadOnlySql`:
  **18/18**, exit 0, no timeouts. Evidence:
  `tmp/regression-20261202-122452-a7bb7c77/results.csv` and corresponding logs.
  Full rebuild: **22 warnings / 0 errors** (11 CS8600, nine CS0414, two CS8602).
  Existing warnings were not hidden or repaired in owner files.
- Existing SQL regression suites ran sequentially with
  `dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --<mode> --allow-scratch-writes`:

| Mode | Passed | Evidence under tmp/p3-5-final |
|---|---:|---|
| catalog-sql | 23/23 | catalog-sql.log |
| auth-sql | 13/13 | auth-sql.log |
| personnel-sql | 14/14 | personnel-sql.log |
| drivers-sql | 18/18 | drivers-sql.log |
| vehicles-sql | 20/20 | vehicles-sql.log |
| violations-sql | 17/17 | violations-sql.log |
| enforcers-sql | 13/13 | enforcers-sql.log |

All exited 0. CRUD mutation checks used new fictional scratch fixtures and rolled
back, while application access remained read-only. Scratch identity allocations
may advance normally; no reseed occurred. The deployed UI was tested automatically
and its screenshot inspected, not through a claimed operator login or an actual
Visual Studio Designer save/close/reopen cycle.

### Owner changes and final Git review

The prior nine modified UI source files remain owner work. DriverEditForm.Designer.cs
changed again between the 1 and 2 December baselines; that newer version was
preserved. MainForm.resx and two newly supplied assets were also present before
execution: `assets/ManilaTMO-Main-Image-JPEG.jpg` and
`assets/ManilaTMO-Main-Image-JPEG-with-TEXT.jpg`. All **49** files under Forms and
assets match the fresh pre-execution hashes. No production form, service, resource
or image was edited by Codex. These owner changes are recorded in CHANGELOG.md and
PROJECT_STATUS.md rather than silently attributed to P3.5 code changes.

The initial local evidence helper wrapped parsed JSON arrays one level too deeply
and printed catalog/snapshot counts of 1/1. Before any import, that local reporting
bug was corrected and the baseline recaptured as 3/2; the original table hashes
were unaffected. The final Python evidence check also initially rejected the
Windows PowerShell JSON `value`/`Count` array wrapper; its reader was corrected to
unwrap that representation and passed without changing the captured baseline.
Neither local reporting issue modified database data. No import or regression
command failed. Final review includes SQL/test/documentation diffs, owner file hashes and
new assets. Scoped `git diff --check -- database docs tests tools` passes; the
whole-tree check reports preserved owner Designer whitespace (exit 2). Git CRLF
notices are informational. Artifact JSON/link/whitespace checks and exact approved
dataset equality are retained in
[deployment-verification.json](p3-5-review/deployment-verification.json).

No staging, commit, push, identity reset, schema expansion or P4 work. P3.5 is
complete; Git publication remains subject to the owner's requested approval.

## Historical result - P3.5-B prepared and scratch verified

1 December 2026 (Asia/Manila). The owner stated, "I reviewed the records and I
approve." This approves the five exact records for script preparation and scratch
verification. **ManilaTMO application-database execution is still awaiting the
separate approval required by the phase instructions.** No durable catalog import
has occurred. P3.5 is not yet complete; no P4, staging, commit or push.

### Approved artifact and insertion behavior

The [approved snapshot](p3-5-review/approved-dataset.json) preserves the exact five
records, with canonical dataset SHA-256
`B6C933AA3EF9728036AEB7194152812E6A16A233CF397B6361A2EA99ED555BED`.
The [SQLCMD entry point](../database/p3-5/010_import.sql) uses a wide temporary
payload, complete ten-table schema assertion, target-specific execution gate and
serializable transaction. Exact active matches are retained; differing fields,
case-only code conflicts or inactive definitions abort. Missing codes are inserted
with existing defaults. No existing definitions are updated or deleted; no
identity reset, automatic fine engine or permanent schema additions.

### Actual P3.5 checks

- `dotnet build ManilaTMO.sln --no-restore -c Debug`: exit 0, incremental build
  reported zero warnings/errors. The later full rebuild below is the current
  warning baseline; the incremental result does not erase existing warnings.
- `dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --catalog-sql --allow-scratch-writes`:
  exit 0, **23/23**. Evidence:
  `tmp/p3-5-b/cc084f2086ec4981b594dd6252fc0f5d/results.txt`.
  The real SQL payload inserted five exact rows; matching rerun inserted zero;
  partial matching import inserted four. Tests rejected existing fine/case/inactive
  conflicts, duplicate code, overlength code/name/description, invalid category,
  null/zero/negative/overprecision/overflow fines and a missing staged record.
  Scratch fixtures were always rolled back. All-ten-table fingerprints proved
  pre-existing scratch rows and every application row unchanged.
- Actual command:

  ```powershell
  sqlcmd -S '.\SQLEXPRESS' -E -C -b -l 5 -t 120 -i database/p3-5/010_import.sql -v DatabaseName=ManilaTMO_P1A_Verification ImportMode=VALIDATE ExecutionApproval=SCRATCH_APPROVED -o tmp/p3-5-b/sqlcmd-scratch-validation.log
  ```

  Exit 0: schema COMPLETE passed, 5 inserted/0 matching inside the transaction,
  five active rows displayed, then rollback. Ten tables, 10 PKs, 13 FKs, 11 UQs,
  26 CHECK constraints and 18 defaults remain intact. This exercises the real
  wrapper and shared insertion code. The production COMMIT branch has not run.
- Negative entry-point commands used the same `sqlcmd` invocation with
  `ExecutionApproval=NOT_APPROVED` and then `DatabaseName=tempdb`. Each correctly
  exited 1 before import (SQL 51359 and 51357). Logs:
  `tmp/p3-5-b/rejected-approval.log`, `tmp/p3-5-b/rejected-target.log`.
- `powershell.exe -NoProfile -ExecutionPolicy Bypass -File database/verification/Test-SqlSyntax.ps1`:
  exit 0, 19 SQL files with expanded includes, 93 embedded SQL batches and two
  parser self-checks passed (TSql140). Parser coverage is not execution proof.
- `powershell.exe -NoProfile -ExecutionPolicy Bypass -File database/verification/Test-SchemaDictionary.ps1`:
  exit 0, 107 columns across ten tables, 10 PKs, 13 NO ACTION FKs and 11 UQs match.

### P3-C interface and P0-P3 regressions

The SQL suite loaded the five scratch records through the production repository,
service, ViolationsForm and ViolationEditForm. All grid-bound field values matched
the approved records; each editor loaded its complete code, name, description,
category and fine. No editor Save or Deactivate was applied to an approved row.
The captured `scratch-imported-catalog.png` in the catalog evidence directory was
opened and visually inspected: five rows, codes, categories, expected PHP fines
and active status display correctly. Long text uses existing grid ellipsis; editor
full-text equality passed. This is a staged scratch UI check, not an application
database import or a Visual Studio Designer round-trip claim.

`powershell.exe -NoProfile -ExecutionPolicy Bypass -File tools/Test-ImplementedModules.ps1 -IncludeReadOnlySql`:
exit 0, **18/18**, no timeouts. Evidence:
`tmp/regression-20261201-194334-cd07607e/results.csv` and per-check logs. The new
offline `catalog` check joins the existing 17 checks. Full rebuild: **0 errors,
22 warnings** (11 CS8600, nine CS0414, two CS8602 at the previously recorded owner
Designer locations). No assertion was weakened and no owner source file changed.

The following existing rollback SQL suites ran sequentially, each using
`dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --<mode> --allow-scratch-writes`:

| Mode | Result | Log |
|---|---|---|
| auth-sql | 13/13, exit 0 | tmp/p3-5-b/auth-sql.log |
| personnel-sql | 14/14, exit 0 | tmp/p3-5-b/personnel-sql.log |
| drivers-sql | 18/18, exit 0 | tmp/p3-5-b/drivers-sql.log |
| vehicles-sql | 20/20, exit 0 | tmp/p3-5-b/vehicles-sql.log |
| violations-sql | 17/17, exit 0 | tmp/p3-5-b/violations-sql.log |
| enforcers-sql | 13/13, exit 0 | tmp/p3-5-b/enforcers-sql.log |

These exercise real CRUD writes using new fictional scratch fixtures and rollback,
including current-fine edits versus historical ticket snapshots. No existing
demonstration records were reset. Scratch identity counters can advance under
rollback and were not reseeded. Application identities were not allocated.

### Failures, preservation and remaining gate

Initial scratch inspection under the restricted process failed with ODBC encryption/
SSPI credentials errors; the same SELECT-only command with normal Windows access
passed. Subsequent authorized SQL tests used normal Windows access. Initial file
discovery referenced nonexistent `sql`, `database/p1-a` and `020_seed_demo.sql`
paths; the actual database inventory and `020_seed_demonstration.sql` were then
read. No application/data modifications resulted from those failed reads.

The nine owner files listed in the earlier review were hash-compared before work
and remain unchanged. New work is confined to import scripts, test infrastructure
and documentation. Whole-tree whitespace findings in owner Designer comments are
preserved, not normalized. Final Git/whitespace and artifact checks are recorded
in the continuation below. Application execution must be approved separately;
after that, record actual inserted/duplicate counts, exact deployed/UI values and
unchanged historical snapshots before declaring P3.5 complete.

Final read-only `sqlcmd` inspection (`-d ManilaTMO`, SELECT-only catalog and
TicketViolations queries plus scratch catalog counts) exited 0. Evidence:
`tmp/p3-5-b/final-read-only.log`. Both databases retain three demonstration
definitions and zero MTMO-REF- rows. Application IDs 1/2/3 retain fines 100/250/500;
historical rows 1/2 retain fines 100/250 and their original references.

Final tracked/untracked change review covered the new SQL, catalog tests, approval
snapshot and documentation, plus the four small tracked test-infrastructure edits.
`git diff --check -- database docs tests tools` passed after removing a new README
EOF blank line; the initial scoped check had reported that formatting issue.
Whole-tree `git diff --check` still exits 2 for owner Designer whitespace, left
untouched. Independent Python validation passed exact dataset equality/digest,
nine owner-file hashes, all test summaries, JSON syntax, new-artifact whitespace
and local Markdown links. Results and artifact hashes are retained in
[scratch-verification.json](p3-5-review/scratch-verification.json).

## Historical result - 1 December 2026, detailed P3.5-A review

**P3.5-A complete; exact five-record dataset awaiting owner approval. P3.5-B not
started.** The owner approved review preparation and national LTO references with
clear labels. No database/application writes, import script, migration, staging,
commit, push or P4 work occurred. Earlier planning-only results below are historical.

### Extraction and data validation

The ignored review helper was run with bundled Python:

```powershell
& 'C:/Users/A. Alberto/.cache/codex-runtimes/codex-primary-runtime/dependencies/python/python.exe' -X utf8 tmp/pdfs/p3-5-a/prepare_review.py
& 'C:/Users/A. Alberto/.cache/codex-runtimes/codex-primary-runtime/dependencies/python/python.exe' -X utf8 tmp/pdfs/p3-5-a/finalize_review.py
```

Final runs exited 0. Source PDF hash remains the value recorded below. Assertions
reconciled all 115 occurrences across six parts, all 12 page texts, 18 repeated
occurrences, 97 candidate IDs and 92 non-proposed entries (58 held, 34 excluded).
All five exact proposed records pass category membership, control-character,
UTF-16 length, ASCII code uniqueness and decimal(12,2) checks. Maximum field
lengths are code 13, name 66, description 433 and category 21. All evidence IDs
resolve. No null, zero or invented import fine is used. Full results and the
proposed-dataset digest are in
[validation-results.json](p3-5-review/validation-results.json).

The validation helper initially failed because ViolationService.cs contains a
Windows-1252 byte and was read as UTF-8. Reading its existing encoding corrected
the check; the service file itself was not converted or edited. A documentation
patch with an unmatched plan heading also failed before changes were applied;
the corrected patch succeeded.

### Fresh read-only deployed inspection

Executed `sqlcmd -S '.\SQLEXPRESS' -E -C -b -l 5 -t 10 -d ManilaTMO -y 0 -u`
with `-o tmp/pdfs/p3-5-a/live-catalog.json` and a SELECT-only JSON query over
sys.tables, sys.columns, sys.indexes, dbo.Violations and dbo.TicketViolations.
It returned all definitions and snapshots, not a filtered code sample. An initial
attempt combined `-h -1` with `-y 0`; sqlcmd rejected incompatible options before
connection. Removing `-h` succeeded (exit 0). UTF-16 output and sqlcmd line
wrapping were normalized only in the local JSON reader.

Confirmed ten tables, nine Violations columns, identity primary key, unique
ViolationCode index, Latin1_General_100_CI_AS_SC code collation and documented
field limits. No proposed code conflicts with the three deployed definitions.
DEMO-V01/V02/V03 remain fictional amounts PHP 100/250/500; ticket 1 retains two
snapshot rows for violations 1/2 at PHP 100/250. These match the prior review
baseline. This is inspection before import, not proof of a completed import or
idempotent SQL execution. No SQL mutation suite or scratch import was run.

### Official evidence retrieval

Four full LTMS pages were retrieved with urllib (HTTP 200) and compared with
source rows: driving, registration, dimensions/load and franchise. Their hashes,
URLs and caveats are in [evidence-register.json](p3-5-review/evidence-register.json).
Official Supreme Court E-Library HTML supplied legislative/context comparisons.
Senate RA 12209 and LTO electronic-license material have indexed-only evidence
and are labeled accordingly. No claim of complete legal-currentness review or
confirmed Manila adoption is made.

Failures/limits: `requests` was not installed; urllib was used without installing
packages. A restricted-network attempt returned WinError 10013; a normal-access
read-only retry reached the site but the LTO PDF returned HTTP 403. JAO/newer LTO
fine PDFs and full Senate retrieval returned 403; MMDA material was inaccessible.
Some web-tool LTMS requests failed while direct official HTML retrieval succeeded.
A temporary inline Python quoting/regex syntax error was corrected using
PowerShell Select-String. These failures did not become verified-source claims.

### Owner UI changes after interruption

Git status was inspected before resumed work. The owner reported UI redesigns;
the following pre-existing modified files were recorded and SHA-256 baselined:

- src/ManilaTMO.WinForms/Forms/DriverEditForm.Designer.cs
- src/ManilaTMO.WinForms/Forms/DriversForm.Designer.cs
- src/ManilaTMO.WinForms/Forms/LoginForm.Designer.cs
- src/ManilaTMO.WinForms/Forms/MainForm.Designer.cs
- src/ManilaTMO.WinForms/Forms/MyProfileForm.Designer.cs
- src/ManilaTMO.WinForms/Forms/MyProfileForm.cs (using-order change)
- src/ManilaTMO.WinForms/Forms/PersonnelDirectoryForm.Designer.cs
- src/ManilaTMO.WinForms/Forms/TrafficEnforcerEditForm.Designer.cs
- src/ManilaTMO.WinForms/Forms/TrafficEnforcersForm.Designer.cs

All nine compare unchanged against that resumed-work baseline after review work.
Hashes are retained in validation-results.json. These are owner edits, not P3.5
implementation by Codex; they have not been reverted, reformatted or committed.
No separate visual design acceptance or Visual Studio Designer save/reopen check
was performed. Automated checks cannot guarantee a future Designer round trip.

### Regression on the owner's current UI tree

Executed with normal Windows SQL access:

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File tools/Test-ImplementedModules.ps1 -IncludeReadOnlySql
```

Exit 0; **17/17 checks passed with no timeouts**. Evidence:
`tmp/regression-20261201-192433-b3ec99cb/results.csv` and corresponding logs.
Checks: build, auth, ui, personnel, personnel-ui, drivers, drivers-ui, vehicles,
vehicles-ui, violations, violations-ui, enforcers, enforcers-ui, startup-offline,
drivers-ui-sql, vehicles-ui-sql and connection-sql. This includes constructor
binding checks and populated driver/vehicle cell checks. It does not test an
imported catalog because no import was performed.

Build: **0 errors, 22 warnings**: 11 CS8600, nine CS0414 and two CS8602.
The CS8602 locations are PersonnelDirectoryForm.Designer.cs:590 and
TrafficEnforcersForm.Designer.cs:759. The prior 21-warning historical tree is not
used as the result for this changed tree. Warnings are reported, not silently
fixed in owner files. No assertions were weakened.

### Git review and boundaries

Reviewed status, diff statistics and documentation changes. Whole-tree
`git diff --check` exited 2 for trailing whitespace in owner Designer-generated
comment lines; those files remain untouched. `git diff --check -- docs` exited 0.
The independent final Python check passed Markdown/JSON whitespace, JSON syntax
and local P3.5 document-link validation, including untracked artifacts. Final
status contains only the nine owner source files and P3.5 documentation/review
data. Git's LF-to-CRLF notice for CHANGELOG.md was informational. No staging,
commit, push, reset or branch change. Original PDFs, planning analysis, assets,
schema and SQL scripts are preserved. P3.5-B dataset approval and later application
database execution approval remain separate gates.

## Historical initial planning review

1 December 2026 (Asia/Manila). P3.5-A planning only; extraction manifest incomplete.
P3.5-B is not authorized, implemented, or verified.

## PDF review

- `pdfinfo docs/Fines_and_Penalties_for_Violations_List.pdf`: exit 0, 12 A4 pages.
- `pdfinfo docs/Case_Study_7.pdf`: exit 0, two pages.
- Bundled Python with `-X utf8`, pypdf.PdfReader and per-page extract_text:
  exit 0; page-delimited text saved under ignored `tmp/pdfs/p3-5-a/`.
- `pdftoppm -scale-to 1400 -png docs/Fines_and_Penalties_for_Violations_List.pdf tmp/pdfs/p3-5-a/fines`
  and the same command for Case_Study_7.pdf with output prefix `case`: process
  exit 0. Poppler emitted missing-display-font diagnostics for Symbol and
  ArialUnicode. All 12 fines PNGs and both case-study PNGs were opened and
  inspected; text extraction was cross-checked with visible tables and headings.
- 115 source-level violation blocks counted under the explicit counting rules
  in P3_5_A_PLAN.md. No finalized distinct-record or import count is claimed.

## Schema and existing-data check

Read AGENTS, status, start-here, changelog, approved system planning, P3-C plan and
verification, consolidated P3 and latest P3-D verification; inspected violation
model/service/repository, schema and demonstration SQL. No source files changed.

Executed this read-only query with sqlcmd:

```powershell
sqlcmd -S '.\SQLEXPRESS' -E -C -b -l 5 -t 10 -d ManilaTMO -Q "SET NOCOUNT ON; SELECT c.name, TYPE_NAME(c.user_type_id) AS SqlType,c.max_length,c.precision,c.scale,c.is_nullable,c.is_identity,c.collation_name FROM sys.columns c WHERE c.object_id=OBJECT_ID(N'dbo.Violations') ORDER BY c.column_id; SELECT ViolationID,ViolationCode,ViolationName,Category,FineAmount,IsActive FROM dbo.Violations ORDER BY ViolationCode; SELECT TicketViolationID,TicketID,ViolationID,ViolationNameAtRecording,FineAmountAtRecording FROM dbo.TicketViolations ORDER BY TicketViolationID;"
```

Sandbox attempt exited 1 with ODBC 13 encryption/security-package/connection
errors. The identical read-only command retried with normal Windows access exited
0. Returned nine catalog columns with the expected types/lengths/precision,
three fictional catalog rows and two historical fine/name snapshot rows.
Only SELECT/SET NOCOUNT statements ran; no mutation suite, seed, migration, import,
identity reset, update or database setting change was executed.

This is a narrow read-only metadata/catalog inspection, not a fresh full-schema,
all-table preservation, constraint, or application-interface verification.

## Official-source check

Web searches found LTO-indexed schedule evidence; direct LTO schedule and RA 10586
IRR PDF opens returned HTTP 403. Official Supreme Court IRR HTML and LTMS portal
material opened. Sources and evidence limits are recorded in P3_5_A_PLAN.md.
No complete legal-currentness or Manila-applicability verification is claimed.

## Git and implementation checks

Initial `git status --short` returned no changes; `git branch --show-current`
returned main. Documentation-only work adds P3_5_A_PLAN.md and this report, plus
dated status/changelog entries. Original plans/PDFs, assets, source, tests and SQL
scripts are preserved. Final status/diff and whitespace checks are recorded below
after the documentation review.

Final `git status --short` showed only the four named documentation files.
`git diff --stat` and the full tracked documentation diff matched the planned
additions. `git diff --check` passed; Git emitted an informational LF-to-CRLF
notice for CHANGELOG.md. A separate Python trailing-whitespace check covers the
two new untracked Markdown files, which ordinary git diff does not include.
Source PDF SHA-256 from `Get-FileHash ... -Algorithm SHA256`:
`B59D70724446F3C248D7C34227070FDC1B62F797B0A0897355BDA8A049ADA339`.

No build, regression runner, SQL write tests, CRUD interaction or Designer round
trip was run: this task changes no implementation and imports no data. Historical
P3 test results remain historical. No staging, commit, push or branch change.

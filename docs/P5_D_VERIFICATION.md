# P5-D integration verification

## Subsequent owner-reported acceptance - 6 December 2026

The owner has now confirmed all seven final P5 manual checks worked correctly:
ticket search, read-only details, editing, password confirmation, navigation,
logout and Visual Studio Designer checks. This is **owner-reported acceptance**,
not independent Codex observation. Earlier pending-review statements below are
historical. Recorded during the next authorized documentation update (P6-A).

6 December 2026 (Asia/Manila). Owner approved execution of
[P5_D_PLAN.md](P5_D_PLAN.md), including ordinary rollback-only tests.
Automated verification is complete; final owner integration/Designer review
remains pending. No commit, push, branch change, durable-package rerun or P6.

## Implementation

No production behavior, Designer, schema or asset changes were needed.
Extended existing suites rather than duplicating their dispatch and helpers:

- TicketReadUiTests: applied versus unsent filters, retained selected identity
  after edit, and empty-list state after confirmed deletion.
- TicketDeleteSqlTests: actual repository create/read/edit/password-confirm/delete
  within an outer rollback transaction; stale pre-edit confirmation rejects,
  fresh confirmation permits deletion, historical snapshots remain, ordinary
  retrieval excludes the deleted ticket and ticket-number reuse rejects.
- DriverSqlTests: replaced obsolete two-driver seed expectation with an independent
  SQL ID inventory compared against actual repository results. Current owner
  database contains three drivers. Existing field/search assertions remain.
- Test-P5Regression.ps1: no-write default; explicit scratch execution, validated
  suite selection, per-process timeout/logs, all-ten-table fingerprints for app,
  scratch and retained isolated databases, and hashes of existing images.
  Includes guarded P1 rollback preflight/cases. Never calls durable packages.

The new scenarios execute through existing gate entries, so the gate remains
34 entries. No new module or standalone integration CLI modes were necessary.
SQL results marked StagedForVerification are never described as durable commits.

## Actual commands and results

| Command/check | Actual result |
| --- | --- |
| Test-ImplementedModules.ps1 -IncludeReadOnlySql, initial sandbox run | Exit 1; 26 entries passed and eight SQL entries failed on unavailable Windows SQL encryption/authentication. Evidence: `tmp/regression-20261206-135255-7d20498b/`. |
| Same gate outside sandbox | Exit 0, 34/34, no timeouts; build 24 existing warnings/zero errors. Includes new UI scenario, 11/11 retrieval UI. Evidence: `tmp/regression-20261206-135549-e063d611/`. Driver SQL test correction was subsequently added; final gate recorded below. |
| Test-SchemaDictionary.ps1 | Passed: 107 columns, ten tables, ten PKs, 13 NO ACTION FKs, 11 unique constraints. |
| Test-SqlSyntax.ps1 | Passed: 23 SQL files, 93 embedded batches, two parser self-checks, TSql140. Static parsing only. |
| dotnet run --project tools/ManilaTMO.DatabaseSetup --no-build -- self-test | Exit 0, 20/20; no SQL connection/write. |
| sqlcmd -S .\SQLEXPRESS -E -b -i database/verification/001_schema_metadata.sql -v DatabaseName=TARGET SchemaStage=COMPLETE | Initial sandbox attempts failed authentication. Outside sandbox both ManilaTMO and ManilaTMO_P1A_Verification passed full metadata: ten tables, ten PKs, 13 FKs, 11 UQs, 26 CHECKs, 18 defaults. |
| DBCC CHECKCONSTRAINTS WITH ALL_CONSTRAINTS, ALL_ERRORMSGS | Both application and scratch passed: zero returned violations, captured in session-local #Failures; no repair or persisted write. |
| Test-P5Regression.ps1 -ExecuteApprovedScratch | Exit 1: 13/14 suites passed; driver suite 17/18 because of obsolete seed count. All four preservation checks passed. Evidence: `tmp/p5-d/77be73c990294d8ab81823ee530a90f7/`. |
| Test-P5Regression.ps1 -ExecuteApprovedScratch -Modes drivers | Exit 0: corrected drivers 18/18, P1 rollback 4/4 and all four preservation checks passed. Evidence: `tmp/p5-d/92d05137020b46979d4285109009093a/`. |
| Test-P5Regression.ps1 without execution switch | Exit 0, preparation message only; no SQL. |
| Final Test-ImplementedModules.ps1 -IncludeReadOnlySql | Exit 0, **34/34**, no timeouts, **24 existing warnings/zero errors**. Final-tree evidence: `tmp/regression-20261206-140003-a67609c3/`. |

Rollback counts in that package: auth 13/13, personnel 14/14, vehicles 20/20,
violations 17/17, enforcers 13/13, catalog 23/23, catalog expansion 15/15,
P4 backend 33/33, P4 UI 6/6, photos 6/6, P5-A 11/11, P5-B 25/25,
P5-C including integrated lifecycle **28/28**. Driver correction requires its
fresh result, not a relabelling of the initial 17/18.

The follow-up package compared all three databases unchanged and preserved
**2,003** images present at its entry (including files created by intervening
safe test runs). All entries reported no timeout. The earlier package was not
rerun wholesale: only the corrected driver suite and newly included P1 cases
needed execution after the test-only correction.

The original empty-only P1 constraint suite was not executed against populated
scratch. No setup/import/provisioning or seed-rerun command was executed.
An exploratory PowerShell search using brace expansion failed parsing; corrected
rg discovery succeeded. This was not a product-test failure.

## Preservation and historical evidence

Entry comparison: 218/218 post-P5-C source-manifest hashes matched. First rollback
package preserved all values across all ten tables in all three databases and
**1,901** pre-existing image files. Test-generated images/logs are retained.
Private account/hash data is compared as aggregate digests, not printed.
Identity allocations may advance despite rollback; no reseed is performed.

Application baseline: four tickets/eight charges, three drivers, two vehicles,
55 violations, two personnel/accounts. Scratch: one ticket/two charges. These
are observed current counts, not hardcoded acceptance requirements.
Read-only P5-A checks compare current searches/details/fine snapshots and load
actual stored photos. Owner activity before this baseline is not attributed to
this verification. No application ticket was changed by automated mutation tests.

Earlier durable evidence remains historical, unrepeated: P5-B initial 5/7 and
corrected retained-fixture continuation 4/4; P5-C 8/8, including actual lock races,
rollback, acknowledgement loss and separate-process confirmation. Retained
isolated tickets 19–21, files and consumed approval markers remain.

## Coverage and limits

Existing UI suites cover Main navigation/window reuse, independent P4 entry,
editor drafts, details, delete dialog, late search/detail/password/save callbacks,
logout, typed columns/bindings and minimum layouts. SQL suites cover paging/page
shrink, inactive historical references, exact fine snapshots, transactional edits,
current password/session guards, deletion metadata and photo protection.

Automated constructors do not prove IDE save/close/reopen compatibility. Prior
owner reports of P5-A forms/Designer, P5-B forms and P5-C forms/delete review are
retained as reported; individual unreported steps are not inferred.
Real power interruption, snapshot ABA and memory-only pending state retain
their previously documented limitations.

## Final review pending

Final preservation inventory: of the 218 original manifest files, only three
test classes and the test README changed; all production source, Designers,
database scripts and assets remained unchanged. Added one regression wrapper.
New 219-file manifest: `tmp/p5-d/post-implementation-source-manifest.json`.
Full pending P5 Git inventory: `tmp/p5-d/git-status.txt`. Branch/HEAD remain
`codex/p5-a-ticket-retrieval` / `a5efa7e002ae41b588e83f9494b22b25f40392c6`.
Git whitespace check passed with existing LF/CRLF normalization warnings.
Documentation link validation passed; no application behavior is inferred from
documentation checks. No automatic approval-review rejection occurred.

Owner review should cover list filters/paging/selection; details/fines/photos;
immutable ticket number, charges and photo actions; password/deletion confirmation;
navigation/resizing/keyboard/logout; actual Designer save/close/reopen.
Do not alter valuable owner records to satisfy the checklist. After a Designer
save, rerun the full rebuilding gate. Overall P5 acceptance remains pending.

# P3-C — Violations Catalog verification

27 November 2026 (Asia/Manila).

## Authorization and outcome

Owner approved: **"I approve implementing the P3-C only."** Implemented the
approved P3_C_PLAN.md on `codex/p3-c-violations-catalog` from published P3-B
`60103ca`. Code and automated checks are complete; owner Designer/runtime review
remains pending. No staging, commit, push or merge. P3-D/P3.5/P4 were not begun.

The compiled fines PDF was not parsed, imported or treated as verified penalties.
It remains untracked and byte-for-byte preserved. P3.5 review/import stays after
P3-D and before P4, subject to separate approval. No production package, schema,
seed, account or configuration changes. Existing Main artwork and resources remain.
Owner edits to DriversForm.Designer.cs and PersonnelDirectoryForm.Designer.cs were
present before work and were preserved byte-for-byte (SHA-256 comparison).

## Delivered behavior

- Main enables/reuses an authenticated catalog list; the list reuses one editor.
  Session invalidation cancels pending work and closes protected nested forms.
- Standard named Designer controls, explicit seven-column grid and typed
  violationsBindingSource preserve the P3-A binding lesson. Ordinary partial
  .cs/.Designer.cs/.resx files keep appearance editable separately from behavior.
- Literal code/name contains search (OR), combined with category/status (AND).
  Search applies filters and starts at page one; Clear restores Active/all
  categories. SQL returns 50 rows per page ordered by code/ID, plus count.
  Previous/Next expose the whole matching catalog; invalidated last pages refetch.
  Legacy categories appear in filters without loading all catalog rows.
- Add/view/edit/deactivate; required Unicode name/description, length and code
  validation; multiline descriptions; explicit decimal parsing and DECIMAL(12,2)
  parameters. PHP values from zero through 9,999,999,999.99; no silent rounding.
- Five approved project categories for new definitions; existing `Fictional sample`
  and other legacy categories can be retained unchanged, not silently reclassified.
- Referenced codes are read-only and byte-sensitive SQL guards recheck at save.
  Unreferenced active codes can be corrected. Existing codes retain exact casing
  on unrelated edits; inactive entries are view-only, with scrollable/selectable
  description text. No physical deletion or reactivation action.
- Catalog writes touch only Violations. Current name/fine changes and deactivation
  preserve TicketViolations recorded name/fine and snapshot-based totals.
- Typed SQL parameters, active-actor checks, original-value conflict detection,
  transactional code locking, safe errors and uncertain-write reload reconciliation.
  An uncertain create resolves the exact code across all statuses before retry.
- Technical exception logs omit input values. UI identifies the fictional nature
  of demonstration definitions and does not certify catalog amounts as legal rates.

## Commands actually executed

Commands ran from the repository root. This is a console verification harness,
not a dotnet-test project. SQL execution used normal Windows authentication outside
the sandbox. Mutation suites ran sequentially with new scratch fixtures only.

| Command | Actual result |
|---|---|
| `git switch -c codex/p3-c-violations-catalog` | Created from 60103ca; local edits carried forward |
| `dotnet build ManilaTMO.sln --no-restore --no-incremental -c Debug` | Baseline and final: 21 warnings, zero errors |
| `dotnet build ManilaTMO.sln --no-restore -c Debug` | Implementation and test builds passed; test-only incremental build had zero warnings |
| `dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --violations` | 14/14 |
| Same command with `--violations-ui` | Initial and final 10/10 |
| Same command with `--violations-sql --allow-scratch-writes` | 17/17 |
| Same command with `--drivers` / `--drivers-ui` / `--drivers-sql --allow-scratch-writes` | 16/16, 10/10, 18/18 |
| Same command with `--vehicles` / `--vehicles-ui` / `--vehicles-sql --allow-scratch-writes` | 15/15, 12/12, 20/20 |
| Same command with `--personnel` / `--personnel-ui` / `--personnel-sql --allow-scratch-writes` | 15/15, 8/8, 14/14 |
| Same command with `--auth` / `--auth-sql --allow-scratch-writes` | 24/24, 13/13 |
| Same command with `--ui` | 12/12 |
| Same command with `--sql --sql-failure` | 15/15 |
| `powershell.exe -NoProfile -ExecutionPolicy Bypass -File database/verification/Test-SchemaDictionary.ps1` | 107 columns, 10 tables, 10 PKs, 13 NO ACTION FKs, 11 unique constraints match |
| Same PowerShell invocation for `Test-SqlSyntax.ps1` | 16 files, 93 embedded batches and two parser checks pass |
| `dotnet run --project tools/ManilaTMO.DatabaseSetup --no-build -- self-test` | 20/20 |
| `sqlcmd -S '.\SQLEXPRESS' -E -C -b -i database/p1-b/030_verify.sql -v DatabaseName=ManilaTMO` | Exit 1, SQL 51120: existing Drivers seed conflict; no reset |
| Same seed verifier with `DatabaseName=ManilaTMO_P1A_Verification` | Exit 0: seed values/counts and DBCC pass |
| `dotnet run --project tools/ManilaTMO.DatabaseSetup --no-build -- verify ManilaTMO` | Passed schema/geography/account-format checks |
| Same CLI verifier for `ManilaTMO_P1A_Verification` | Passed |
| `sqlcmd -S '.\SQLEXPRESS' -E -C -b -d <database> -Q 'DBCC CHECKCONSTRAINTS WITH ALL_CONSTRAINTS; SELECT SUM(row_count) AS TotalRows FROM sys.dm_db_partition_stats WHERE index_id IN (0,1) AND object_id IN (SELECT object_id FROM sys.tables WHERE is_ms_shipped=0);'` for both named databases | No constraint failures printed; each 42,030 rows |

The 21 full-build warnings are the baseline: eleven CS8600 resource casts across
ConnectionCheckForm/LoginForm/MainForm and ten CS0414 unused personnel-grid fields.
No new violation compiler warnings. No test failures occurred in the new suites.
Initial visual inspection identified LF-only text not rendering on separate lines;
display now uses Windows line endings. Inactive description controls now remain
read-only rather than disabled so text can be scrolled/copied. Final UI 10/10 and
default/minimum captures were inspected after these refinements.

Application seed mismatch is the previously documented existing driver-data
difference, not a violation import or P3-C mutation. Before/after all-ten-table
fingerprints matched; no existing row or credential was overwritten. Complete
schema metadata also passed inside SQL suites. Identity counters may advance from
rolled-back synthetic inserts; no fixture rows remain committed.

## Evidence and limits

Ignored local artifacts beneath `tmp/`:

- `p3-c-baseline.log`, `p3-c-build.log`, `p3-c-tests-build.log`, `p3-c-final-build.log`.
- Service: `p3-c/b92069c762ae4c44b4f7324f43ee164f`.
- SQL: `p3-c/a527f8e7b2d04ae0908f07de08b25cc1`.
- Initial UI: `p3-c/2f9d900f672240f39e682bbaf809909e`.
- Final UI/screenshots: `p3-c/377bc73b35924dbc9db3abde60501ef8`.
- Regression logs `p3-c-regression--<mode>.log` contain results and artifact paths;
  `p3-c-p0.log` records connectivity checks.
- Seed/CLI/integrity logs: `p3-c-seed-<database>.log`, `p3-c-cli-<database>.log`,
  `p3-c-integrity-<database>.log` for both named databases.
- Preserved-file hash baseline: `p3-c-preserved.json`.

SQL tests use the actual repository and existing demo records for read-only checks.
New fictional actors/definitions/tickets/charges exercise writes in scratch
transactions. Existing values are fingerprinted before rollback as well as after.
Scale coverage includes 1,000 synthetic UI records and 1,000 new rollback-only SQL
definitions across 20 pages, full-length descriptions, literal wildcard filters,
legacy categories and inactive status. This is bounded paging evidence, not a
production-scale latency guarantee. Count/page queries and navigation are live;
concurrent external changes are not frozen into a multi-page snapshot.

The late-reference test inserts a charge after the editor snapshot and before
Save. It is not a simultaneous committed two-connection race. Production commits
were not exercised against existing application data. Active lookup is provided
for later consumers, but no P4 ticket-entry behavior is claimed.

Whole-tree `git diff --check` reports trailing comment spaces in the two pre-existing
owner Designer edits. They remain untouched. P3-C-only changed/new files receive
separate whitespace checks; Git LF-to-CRLF notices are informational.

## Owner manual review before checkpoint approval

1. Open ViolationsForm and ViolationEditForm in Visual Studio Designer; refine a
   small layout detail, save/close/reopen, then rebuild and run `--violations-ui`.
   Keep control names, typed BindingSource, column bindings and event wiring.
2. Sign in privately, open Violations, search the fictional demo definitions, test
   category/status/Clear and read full descriptions. Empty categories/results must
   remain understandable. Large-data paging is covered by the synthetic suites.
3. View a referenced definition: verify protected code, retained Fictional sample
   category, decimal feedback and snapshot-preservation explanation. Cancel edits
   and deactivation on existing demonstration records; persistence was tested on scratch.
4. Check keyboard order, resizing/scrolling, unsaved-change/deactivation dialogs
   and logout with a dirty editor. Confirm both forms remain easy to edit manually.

Actual Visual Studio save/reopen, manual confirmation clicks, high-DPI/multi-monitor
and screen-reader behavior remain unverified. Constructor/binding tests do not
replace that review. Do not start P3-D or P3.5, commit or push without owner approval.

## 2026-11-30 - P3-C checkpoint approval and grid regression protection

Owner requested committing and pushing all edited/new project files to new branch
P3-C, reported Vehicles working, and restored DriversForm.Designer.cs from P3-B.
The restored Driver Designer matches HEAD and is preserved. This approval supersedes
historical publication restrictions. No P3-D, P3.5 import, P4 or merge is authorized.
The compiled fines PDF is included as a reference only, without importing records
or claiming its amounts are verified government penalties.

Vehicle repair restored eight explicit columns removed by Designer serialization,
added a typed Designer BindingSource, and guarded selection during disposal.
The original query returned records but AutoGenerateColumns=false and absent column
initialization made the grid blank. Baseline vehicle UI was 9/12; repaired UI 12/12.
Added populated cell-value checks across implemented grids and the reusable
Test-ImplementedModules.ps1 gate; AGENTS.md requires it after future form/module work.
The first runner attempt incorrectly lost the PowerShell process ExitCode; retaining
the process handle fixed it. The 29 November full gate then passed all 15 entries.

An agent IDE save/reopen check was interrupted by conflicting unsaved buffers.
Automatic approval review blocked overwriting repaired files with stale IDE contents.
Owner later authorized reload and now reports Vehicles working; an agent-completed
Designer round trip is not claimed. Preserve the owner's current files for publication.

Checkpoint verification (30 November):
`powershell.exe -NoProfile -ExecutionPolicy Bypass -File tools/Test-ImplementedModules.ps1 -IncludeReadOnlySql`
completed exit 0: all 15 build/test entries passed, no timeouts; full build 21 existing
warnings, zero errors. Evidence: tmp/regression-20261130-114116-2096fb37/results.csv.
No SQL mutation suites were run for this publication. Earlier SQL write checks
remain historical. `git diff --check` reports only preserved Personnel Designer
comment whitespace; no behavioral edits were made to normalize owner output.
Initial sandboxed git ls-remote failed connectivity; elevated retry succeeded and
confirmed P3-C absent. Publication uses ordinary push, without force or merge.

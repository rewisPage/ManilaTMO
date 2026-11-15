# Phase P1-A verification record

Date: **15 November 2026 (Asia/Manila)**.

## Current outcome after execution approval

The owner explicitly approved execution: **"I approve, execute P1-A scripts."**
P1-A is deployed and verified. P1-B/P1-C remain unauthorized. Both databases
contain the expected ten-table schema and zero rows in every table.

### Actual execution results

Logs: `tmp/p1-a/execution-20261115-171755/` (ignored local evidence).
Commands ran against `.\SQLEXPRESS`, Windows authentication, from the repo root.

| Command / operation | Actual result |
|---|---|
| `sqlcmd -S '.\SQLEXPRESS' -E -C -d master -l 5 -b -i database/000_preflight.sql -v DatabaseName="<target>"` for both named targets | Passed; both initially absent and visible to the account. |
| Initial `001_create_database.sql` for ManilaTMO with `AllowDatabaseChanges="ALLOW"` | Created database successfully. |
| Initial `002_create_schema.sql`, then diagnostic retry | Both failed with 51018; table transactions rolled back. A read-only query confirmed zero user tables afterward. SQL Server's stored NOT LIKE syntax differed from the expected manifest. Corrected expected formatting, preserving constraint logic, and added mismatch diagnostics. |
| Existing-database `001` retries | Failed 51004 because auto-closed Express database catalog properties returned NULL. Read-only diagnostics isolated collation comparison; opening the target before inspecting properties fixed reruns. No database settings were altered. |
| `sqlcmd -S '.\SQLEXPRESS' -E -C -d master -l 5 -b -i database/<script>.sql -v DatabaseName="<target>" AllowDatabaseChanges="ALLOW"` for scripts 001–003, both targets | Final deployment **6/6 passed**, exit 0. Targets: ManilaTMO and ManilaTMO_P1A_Verification. |
| Same six commands repeated against matching schemas | **6/6 reruns passed**, exit 0; no replacement or reset. |
| `sqlcmd -S '.\SQLEXPRESS' -E -C -d master -l 5 -b -y 0 -i database/verification/002_constraint_behavior.sql -v DatabaseName="ManilaTMO_P1A_Verification" AllowDatabaseChanges="ALLOW"` | **85/85 passed**, zero failures, exit 0. Each fixture rolled back; all scratch tables empty. |
| `sqlcmd -S '.\SQLEXPRESS' -E -C -d master -l 5 -b -i database/verification/001_schema_metadata.sql -v DatabaseName="<target>" SchemaStage="COMPLETE"` for both targets | Both passed: 10 tables, 107 columns, 10 PKs, 13 FKs, 11 UQs, 26 CHECKs, 18 defaults, 8 search indexes, 6 guards. Each of all 20 table counts = 0. |
| Offline syntax and dictionary commands recorded below, rerun after fixes | Both passed; 9 SQL files / 93 complete embedded batches / 2 parser checks; 107 dictionary columns. |
| `dotnet build ManilaTMO.sln --configuration Debug --no-restore --no-incremental` | Passed: **0 warnings, 0 errors**. |
| `dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --sql --sql-failure` with normal Windows authentication | **15/15 passed**, exit 0. Artifacts: `tmp/smoke-tests/cb4d58a4d246411f9470ae4a60b9ebc7/`. |

All SQL execution output was retained using `-o` in the evidence directory;
deployment loops stopped on the first nonzero exit code. Diagnostic catalog
queries were read-only. No pre-existing records were deleted or overwritten.
The scratch database is retained; identity counters advanced through testing.
The app still targets `master`, and no usable accounts or reference/demo data
were provisioned. No commit or push was made.

Deliberate schema-corruption rejection was not tested. The initial metadata
mismatch did demonstrate fail-closed validation and transactional rollback.
Service-only rules and UI limitations listed below remain outside P1-A.
**Stop here: await explicit P1-B approval.**

## Historical artifact-stage authorization and status

The owner approved P1-A artifact implementation after reviewing the schema plan.
This authorizes SQL scripts, verification scripts and handoff documentation only.
**Database-changing SQL has not been approved or executed.** P1-A deployment and
acceptance remain pending. P1-B and P1-C are not authorized.

**Final artifact status: ready for owner review and execution approval.**

The application still targets `master`; P0 production code, assets, resources,
solution and smoke tests are preserved, including the pre-existing uncommitted
nullable-warning fixes. Original planning documents remain unchanged.

## Interrupted-work audit and continuation

Before resuming, inspected the working directory, Git status, staged diff,
untracked files, all modified-file diffs and the existing database artifacts.

- Workspace: `C:\Users\A. Alberto\Documents\ManilaTMO`, branch `main`, HEAD
  `75e086a`; nothing staged. No commit or push was made.
- The three pre-existing modified files were `docs/CHANGELOG.md`,
  `docs/PROJECT_STATUS.md`, and the form designer's nullable fixes.
- The ten-table DDL, schema manifest, index/trigger manifest, catalog assertion
  helper and behavioral harness existed as populated files, not empty stubs.
- Missing pieces were the preflight, database creation, index/trigger application
  and standalone metadata entry scripts, plus this verification report.
- The status update and database README were partial. The dictionary checker
  existed but had not passed its first run.
- Saved SHA-256 comparisons found zero changes in the 35 protected tracked files,
  including application code, assets, original plans and P0 tests.

Continuation reused the existing schema and verification work. It did not restart
P1-A or duplicate tables. The last confirmed runtime evidence before interruption
was the successful full build and the normal-authentication 15/15 P0 smoke run.

## Implemented artifact scope

The scripts preserve all 107 dictionary columns across exactly ten tables,
10 primary keys, 13 `NO ACTION` foreign keys, 11 unique constraints,
26 CHECK constraints, 18 defaults, eight search indexes and six proposed guards.
These are source-artifact declarations, **not counts from a deployed database**.

The approved guard additions enforce Manila-only tickets and protect geographic
reclassification, ticket-number immutability, driver-license immutability,
referenced violation codes, and physical ticket deletion. They introduce no new
tables or columns. The script contract uses `Latin1_General_100_CI_AS_SC` and
Manila local `DATETIME2(0)` values derived from UTC plus eight hours.

The application database receives no seed or test rows. Behavioral tests are
restricted to an explicitly approved empty `ManilaTMO_P1A_Verification` database,
use synthetic fixtures, and roll each case back. They do not provision usable
accounts. Rollback can consume scratch identity values; no reseeding or database
deletion is performed. Scripts and commands are documented in
[database/README.md](../database/README.md).

## Commands actually executed

All commands below ran from the repository root unless otherwise indicated.

| Command/check | Actual result |
|---|---|
| `git status --short --branch`, `git diff --stat`, `git diff --cached --stat`, `git ls-files --others --exclude-standard` | Inspected existing and interrupted changes; no staged files. |
| `git diff -- docs/PROJECT_STATUS.md docs/CHANGELOG.md src/ManilaTMO.WinForms/Forms/ConnectionCheckForm.Designer.cs` | Existing P0 maintenance preserved; partial P1-A handoff update identified. |
| `Get-Content`, `rg --files`, targeted `rg -n` | Read requirements/source/artifacts and checked for incomplete files. An early `rg --files database` reported the directory absent before the first SQL files were written; no existing content was removed. |
| `dotnet build ManilaTMO.sln --configuration Debug --no-restore --no-incremental` | Passed, exit 0: **0 warnings, 0 errors**. |
| `dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --sql --sql-failure` inside sandbox | Exit 1: **14/15 passed**. The real Windows-authenticated SQL connection failed; all other checks passed. |
| Same smoke command with normal Windows authentication outside sandbox | Exit 0: **15/15 passed**, including local read-only `SELECT 1` and unavailable-endpoint handling. |
| Initial read-only SQL Server version/catalog query | Exit 0: SQL Server 2017 Express, version `14.0.1000.169`; desired collation available; no target database rows. An incorrectly scoped permission expression returned NULL and was not treated as a pass. |
| Corrected read-only server permission query | Exit 0: `IsSysadmin=1`, database creation permission=1, database visibility permission=1. This confirms target absence was visible to the account, not hidden by permissions. |
| Initial offline checker invocations without process execution-policy override | Blocked by local PowerShell execution policy. No policy setting was changed. |
| Offline SQL parser during resumed audit, with process-only `-ExecutionPolicy Bypass` | Passed the five SQL files then present, 79 distinct embedded SQL batches, and two parser self-checks using SQL Server 2017 grammar. This was an intermediate artifact set. |
| Initial dictionary comparison during resumed audit | Failed at `Drivers.CreatedAt`: the checker regex matched `DATE` before `DATETIME2`. This was a checker defect, not a SQL column mismatch. |
| Dictionary comparison after the first correction | Found another checker defect: optional fields described as `NULL;` were not recognized as nullable. Fixed the Markdown nullability parsing without changing the dictionary or SQL column definitions. |
| `powershell -NoProfile -ExecutionPolicy Bypass -File database/verification/Test-SchemaDictionary.ps1` | Passed after fixes: all **107 columns**, types, order, nullability and identity declarations match; 10 PKs, 13 NO ACTION FKs, 11 UQs. |

Final entry-script verification:

| Command/check | Actual result |
|---|---|
| Full offline parser after missing files were saved | Initially misclassified the permission string `CREATE ANY DATABASE` as SQL. Fixed detection to parse complete statement literals; composed fragments remain explicitly outside coverage. |
| Next full parser run | Found `RowCount` used unquoted as a reserved keyword in the metadata entry script. Quoted it consistently. |
| `powershell -NoProfile -ExecutionPolicy Bypass -File database/verification/Test-SqlSyntax.ps1` | Final pass, exit 0: **9 SQL files**, **93 complete embedded batches**, **2 self-checks**, TSql140 / ScriptDom 17.0.0.0. |
| `sqlcmd -S '.\SQLEXPRESS' -E -C -d master -l 5 -b -i database/000_preflight.sql -v DatabaseName="ManilaTMO"` | Passed, exit 0 outside sandbox. Target absent; visibility/creation permissions and required collation available. |
| Same preflight with `DatabaseName="ManilaTMO_P1A_Verification"` | Passed, exit 0 outside sandbox. Scratch target absent. No mutations. |
| Final `git diff --check` | Passed, exit 0; LF-to-CRLF notices only. |
| Final SHA-256 comparison against the saved baseline | All **35 protected tracked files unchanged**. |
| Final targeted `rg` for unfinished-code markers | No matches (rg exit 1 means no matches). |

Smoke artifacts are retained in ignored directories:

- Sandboxed failure: `tmp/smoke-tests/626b143ec09144f7bb9fbbbaf76ba1a6/`.
- Normal-authentication success: `tmp/smoke-tests/2a043a93741247b88aea1a17ba8f28e3/`.
- Protected-file hash baseline: `tmp/p1-a/protected-before.json`.

The behavioral harness contains **85 prepared cases**. No case has been executed
against SQL Server. Its extra resumed checks cover fixed-width padding, province
pairing, future dates, and defaults. It validates the complete metadata contract
before fixture writes, uses Manila-local timestamps, and checks exact opt-in/target
values. Offline PowerShell runs used a process-only execution-policy override;
no persistent execution policy was changed.

The read-only inspection used this command (no SQL objects or records changed):

```powershell
sqlcmd -S '.\SQLEXPRESS' -E -C -d master -l 5 -b -Q "SET NOCOUNT ON; SELECT CAST(SERVERPROPERTY('ProductVersion') AS nvarchar(128)) AS ProductVersion, CAST(SERVERPROPERTY('Edition') AS nvarchar(128)) AS Edition, CAST(SERVERPROPERTY('Collation') AS nvarchar(128)) AS ServerCollation, HAS_PERMS_BY_NAME(NULL, 'SERVER', 'CREATE ANY DATABASE') AS CanCreateDatabase; SELECT name, state_desc, user_access_desc, collation_name FROM sys.databases WHERE name IN (N'ManilaTMO', N'ManilaTMO_P1A_Verification'); SELECT name FROM sys.fn_helpcollations() WHERE name = N'Latin1_General_100_CI_AS_SC';"
```

The corrected permission query was:

```powershell
sqlcmd -S '.\SQLEXPRESS' -E -C -d master -l 5 -b -Q "SET NOCOUNT ON; SELECT IS_SRVROLEMEMBER('sysadmin') AS IsSysadmin, HAS_PERMS_BY_NAME(NULL, NULL, 'CREATE ANY DATABASE') AS CanCreateDatabase, HAS_PERMS_BY_NAME(NULL, NULL, 'VIEW ANY DATABASE') AS CanViewDatabases; SELECT permission_name FROM sys.fn_my_permissions(NULL, 'SERVER') WHERE permission_name IN ('CREATE ANY DATABASE','VIEW ANY DATABASE','CONTROL SERVER');"
```

## Historical checks pending at artifact handoff (completed above unless noted)

At artifact handoff the following had not been executed:

- Creation of `ManilaTMO` or `ManilaTMO_P1A_Verification`.
- Application of table, constraint, index or trigger scripts.
- Live metadata/definition checks against those databases.
- Behavioral constraint, trigger, snapshot, deactivation or rollback tests.
- Matching setup rerun/idempotence and incompatible-schema rejection tests.
- Verification of zero application rows after deployment.

Offline parsing does not check composed dynamic SQL, SQL name binding, catalog formatting, real
transactions, trigger behavior, SQL permissions or execution results. Runtime
failures must be reported and corrected within P1-A after authorized execution;
they cannot be inferred away from a parser pass.

## Boundaries and remaining limitations

- The regular license adaptation `A00-00-000000` differs from the case study's
  12 numeric characters. SQL does not apply that mask to all credential types.
  Student/Conductor exact masks remain unresolved; future type-aware service
  validation must preserve this distinction.
- At-least-one charge, active-record selection, authentication/password
  re-verification, photo safety and application workflow validation remain later
  service responsibilities. Do not claim FK/check coverage for those rules.
- Official PSGC release selection, provenance/import, reference/demo seeding and
  secure account provisioning remain P1-B. No official fine values were invented.
- Application connection integration remains P1-C. No login, CRUD, ticket UI,
  report, dashboard or Activity Log was implemented.
- Existing P0 visual/high-DPI/mouse/designer limitations remain; the console
  smoke harness does not verify displayed layout.

## Historical execution approval request (now granted)

Present the completed artifact diff and request approval to execute scripts
`001` through `003` for the two named databases, plus the scratch-only behavioral
verification. Recheck read-only preflight immediately before execution. Keep
`ManilaTMO` empty, retain the scratch database without destructive cleanup, record
actual results, and then stop for explicit P1-B approval. No commit or push is
authorized by the P1-A artifact approval.

# P4-A verification - ticket recording backend

3 December 2026 (Asia/Manila).

## Authorization and current outcome

The owner replied **"I approve the P4-A plan."** to the plan/rollback-contract
approval request. Implemented the backend and executed its approved rollback-only
scratch tests. The owner subsequently stated **"I approve executing the prepared
isolated test package."** That execution is complete: **11/11 isolated checks
passed**, including actual commits and simultaneous connections. P4-A backend
verification is complete. The owner subsequently deferred committing until all
P4 subphases are finished and requested [P4-B planning](P4_B_PLAN.md).
See [the execution contract and result](P4_A_COMMIT_TEST_PLAN.md).

Branch `codex/p4-a-ticket-recording`, created from verified main
`de5066be36664688426911b44eaaa0d50bc03926`. Existing planning-document changes were
preserved. No staging, commit, push or merge. The owner subsequently approved
P4-B implementation; see its separate [verification](P4_B_VERIFICATION.md).
P4-C remains gated.

## Delivered behavior

- Immutable copied ticket requests, manual normalized numbers, field/length/date
  validation, three independent flags and optional remarks; NULL photo path.
- Session-bound TicketService obtains encoder identity itself. An additive
  SessionContext method orders commit admission against invalidation. Captured
  identity never changes to a replacement account; late acknowledged success is
  not changed to a claimed rollback. Same-account relogin uses a new identity.
- Reused active driver/vehicle/enforcer services, full paged active-violation
  searches (including category), and local fixed-Manila barangay selection.
  Active vehicles with inactive owners remain eligible; violating drivers are
  checked independently. No automatic offense-tier selection or penalty engine.
- One SQL transaction rechecks account/personnel/reference eligibility, holds
  eligibility and snapshot locks, inserts the header through OUTPUT INTO, and
  inserts every charge directly from current catalog values. Reviewed name/fine
  changes cause a conflict. Final checks prevent a partial/ineligible ticket.
- Required explicit rollback, safe duplicate/constraint/technical failures,
  cancellation handling and uncertain-outcome reconciliation. A known SQL deadlock
  victim is treated as aborted. No automatic write retry. Cleanup uses its own
  bounded cancellation period and cannot erase acknowledged commit results.
- Reconciliation uses locking reads including deleted numbers, compares header,
  original encoder and complete recorded charges, and distinguishes matching,
  conflicting, absent and unresolved outcomes. Unresolved recovery in a fresh
  service also blocks further saves. No P5 search/maintenance screen was added.
- The internal scratch repository constructor returns **StagedForVerification**,
  never Success: the harness owns and rolls back that transaction. This explicitly
  avoids calling scratch staging evidence a real committed ticket.

All SQL stays in Data. No new packages, production tables, constraints, schema
changes, form/navigation changes, account management, photograph handling or reports.

## Actual commands and results

Commands ran from `C:\Users\A. Alberto\Documents\ManilaTMO`.

| Command | Actual result |
|---|---|
| `git ls-remote origin refs/heads/main refs/heads/P3-D` | Exit 0; main de5066b and P3-D eccd75d matched planning inspection |
| `git switch -c codex/p4-a-ticket-recording` | Exit 0; branch created, planning files retained |
| `dotnet build ManilaTMO.sln --no-restore -c Debug` | Initial backend build: 23 warnings/0 errors; one new CS9107 corrected. Initial test build: 27 warnings/0 errors; five new test nullability warnings corrected |
| `dotnet build ManilaTMO.sln --no-restore --no-incremental -c Debug` | Final full build: 22 existing warnings/0 errors, exit 0 |
| `dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --tickets` | Initial 15/15, exit 0; final expanded suite 16/16 through the final regression gate |
| Same command, `--tickets-sql --allow-scratch-writes` | Initial and final 33/33, exit 0; scratch fixtures rolled back |
| Same command, `--tickets-readonly-sql` | 6/6, exit 0; repeated in final gate |
| `powershell.exe -NoProfile -ExecutionPolicy Bypass -File tools/Test-ImplementedModules.ps1 -IncludeReadOnlySql` | Initial and final 21/21 build/test entries, exit 0, no timeouts; final tree rebuilt |
| `powershell.exe -NoProfile -ExecutionPolicy Bypass -File database/verification/Test-SchemaDictionary.ps1` | Exit 0; 107 columns, ten tables, PK/FK/UQ contract matches |
| Same invocation, `database/verification/Test-SqlSyntax.ps1` | Exit 0; 23 SQL files, 93 embedded batches, two parser self-checks |
| `powershell.exe -NoProfile -ExecutionPolicy Bypass -File tools/Test-TicketCommit.ps1` | Exit 0, PREPARE ONLY; generated isolated execution artifacts; no SQL connection |
| `dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --tickets-sql` | Expected exit 1 before SQL: scratch-write flag missing |
| Same command, `--tickets-commit-sql` | Expected exit 1 before SQL: isolated-write flag missing |

The final gate includes 25/25 authentication groups, including the new commit
admission/logout/relogin check. It retains all prior module, grid-constructor,
populated driver/vehicle cell, catalog and startup checks. It contains no SQL
mutation suite. No assertions were weakened or owner Designer edits normalized.

Existing approved rollback suites ran sequentially with:

```powershell
dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --<mode> --allow-scratch-writes
```

| Mode | Final pass count | Log under tmp/p4-a |
|---|---:|---|
| tickets-sql | 33/33 | tickets-sql-final.log |
| auth-sql | 13/13 | auth-sql-final.log |
| personnel-sql | 14/14 | personnel-sql-final.log |
| drivers-sql | 18/18 | drivers-sql-final.log |
| vehicles-sql | 20/20 | vehicles-sql-final.log |
| violations-sql | 17/17 | violations-sql-final.log |
| enforcers-sql | 13/13 | enforcers-sql-final.log |

All exited 0. These use new scratch fixtures and roll back; existing accounts,
catalog rows and the demonstration ticket were not modified for testing.

## Live schema and data preservation

Before implementation and after all SQL regressions, ran the existing read-only
metadata verifier (final command for both named existing databases):

```powershell
sqlcmd -S '.\SQLEXPRESS' -E -C -b -l 5 -t 30 -i database/verification/001_schema_metadata.sql -v DatabaseName=ManilaTMO SchemaStage=COMPLETE
sqlcmd -S '.\SQLEXPRESS' -E -C -b -l 5 -t 30 -i database/verification/001_schema_metadata.sql -v DatabaseName=ManilaTMO_P1A_Verification SchemaStage=COMPLETE
```

Both exit 0: ten tables, 10 PKs, 13 FKs, 11 UQs, 26 CHECKs, 18 defaults and COMPLETE
index/guard contract. Baseline/final logs are under tmp/p4-a. Initial SELECT-only
inspection also reconfirmed 55 catalog definitions/52 active, 897 Manila barangays,
one ticket and two snapshots at PHP 100.00/250.00. The read-only selector checks
verified all 52 active IDs across 50+2 rows and excluded the inactive demos.

Ticket SQL tests fingerprint every column of all ten existing tables in both
databases before/after. Each scratch case checks pre-existing primary-key ranges
before its final rollback. All comparisons passed. Newly allocated scratch
identity counters can advance on rollback; no reseeding is performed. The known
historical application Drivers seed mismatch was not repaired; full seed acceptance
was not rerun and is not claimed to pass.

SHA-256 baseline `tmp/p4-a/preserved.json` covers **84 files** under Forms, assets
and database. All match after implementation/tests. Original course PDF and approved
planning analysis are unchanged in Git. No actual Visual Studio round trip or
manual ticket interface check occurred; P4-A adds no form.

Before the separate execution approval, a read-only DB_ID check confirmed
`ManilaTMO_P4A_CommitVerification` was absent. It has now been created under that
approval, as recorded below; neither original database was replaced or reset.

## Approved isolated execution - 3 December

First command:

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File tools/Test-TicketCommit.ps1 -ExecuteApproved
```

**Exit 1**, SQL 51011: the original shared metadata verifier refused the new
database name. Creation of the isolated database succeeded, but its schema
transaction rolled back. Read-only inspection confirmed **zero user objects and
zero tables**, so no test fixtures had been inserted. Log:
`tmp/p4-a/isolated-execution.log`. This deployment failure was not a test pass.

Corrected only the isolated package/test adapter: prepare a copy of assert_schema.sql
with the fixed isolated target, redirect the copied setup scripts to it, and use
the same fixed-target substitution in the isolated C# verifier. Every actual
schema/index/constraint/trigger assertion remains intact. Original database scripts
are unchanged. Added ResumeEmptyApproved recovery, which requires the exact target,
the expected collation and zero user objects; it cannot reset a populated/partial
database. Inspected the empty target before invoking it under the existing approval.

`dotnet build ManilaTMO.sln --no-restore -c Debug` exited 0 (incremental: zero
warnings/errors). Resumed with:

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File tools/Test-TicketCommit.ps1 -ExecuteApproved -ResumeEmptyApproved
```

**Exit 0.** Complete ten-table schema/guards passed. Inserted four license-type
references and two geographical references into the isolated database. The command
then ran `dotnet run --project tests/ManilaTMO.SmokeTests --no-build --
--tickets-commit-sql --allow-isolated-writes`: **11/11 passed**.

Verified production commit/fresh-connection receipt, production rollback after a
charge, simultaneous duplicate-number arbitration, earlier committed deactivation,
vehicle/violation/account locking, blocked reconciliation, simulated lost commit
acknowledgement after a real commit, and actual deadlock-victim rollback. The
diagnostic log explicitly records **SQL 1205, state 51, class 13** for the deadlock;
this was not inferred from a generic timeout. The lost-acknowledgement case is
controlled fault injection, not a physical network outage claim.

All-ten-table fingerprints of ManilaTMO and ManilaTMO_P1A_Verification matched
before/after. The 84 protected file hashes still match. Final SELECT-only inspection
found **7 isolated tickets, 14 charge rows, zero incomplete tickets and 11 fictional
fixture accounts**. Application data still has one ticket and 55 definitions/52
active. The isolated database and all fixtures are retained; no DROP, hard delete,
account copying, identity reset or original-data overwrite occurred.

Execution evidence: `tmp/p4-a/isolated-execution-resumed.log` and
`tmp/p4-a/a668c312442b4dbca55d42574d452419/results.txt`, with diagnostics under its
logs directory. After the test-package correction, reran:

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File tools/Test-ImplementedModules.ps1 -IncludeReadOnlySql
```

Exit 0, **21/21 entries**, no timeouts; full rebuild **22 existing warnings/zero
errors**. Evidence: `tmp/regression-20261203-141635-77b903fe/results.csv`.
Corrected PowerShell syntax and all four generated SQL files also passed offline
parsing. Production code did not change during this execution; the preceding
33/33 scratch suite and earlier six SQL suites still describe that same backend.

## Evidence directories

- Final full gate after isolated execution: `tmp/regression-20261203-141635-77b903fe/results.csv` and per-check logs.
- Pre-execution full gate: `tmp/regression-20261203-140600-98190b30/results.csv`.
- Earlier gate: `tmp/regression-20261203-140251-cb06ce93/results.csv`.
- Final service groups: `tmp/p4-a/b7522f70aa494f81a57aa3969352adb6/results.txt`.
- Final rollback SQL groups: `tmp/p4-a/5740fd7a58bf45aeadb20f4034bf7eb9/results.txt`.
- Initial live lookup groups: `tmp/p4-a/040d075e60ad46f2a1b72c15249e73e3/results.txt`;
  final repeated results in the final gate's tickets-readonly-sql.out.log.
- Full build: `tmp/p4-a/build-final.log`, plus final gate build.out.log.
- Isolated review artifacts: `tmp/p4-a/isolated-package/` SQL files/manifest.

## Failures, warnings and limits

The isolated setup initially failed with SQL 51011 and was corrected as documented
above; all 11 isolated test groups then passed. Earlier service/rollback/regression
test runs passed. The two missing-execution-flag commands intentionally failed
closed. Initial builds passed with new warnings; those were
corrected, and final full builds match the 22-warning baseline: 11 CS8600 resource
casts, nine CS0414 unused Personnel fields, two CS8602 dereferences in existing
PersonnelDirectoryForm and TrafficEnforcersForm Designer code. Those owner files
remain unchanged. Planning-stage restricted Git/SQL failures are recorded in the
plan; this implementation used approved normal Windows access for Git/SQL.

The initial package passed offline syntax checks but still had the runtime target
allowlist mismatch described above; parsing did not prove successful deployment.
Actual production COMMIT, simultaneous duplicate requests, cross-connection locks,
real deadlock and simulated lost acknowledgement now have passing execution
evidence. Rollback-only checks cover late SQL failure, timeout/cancellation,
eligibility change and snapshot preservation inside the harness transaction.
These controlled tests do not prove every possible SQL/network/process failure.

Without a durable request-ID column, reconciliation can establish matching stored
content but cannot always distinguish two identical competing requests. No new
column is proposed. Once commit is admitted, logout cannot guarantee a server
rollback; attribution remains the captured original personnel.

Final Git review contains only the documented P4-A source/tests, runner/isolated
package and documentation. `git diff --check` passed. New-file whitespace and
local Markdown links are checked independently because untracked files are not
included in ordinary git diff. No publication is authorized. P4-A backend work and
verification are complete. The owner's subsequent instruction defers commits
until all P4 subphases are finished. The later approved P4-B interface has its
own [verification record](P4_B_VERIFICATION.md); this P4-A report does not claim
interface or photograph verification.

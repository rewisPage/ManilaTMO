# P1-B verification — reference data and database seeding

Date: **17 November 2026 (Asia/Manila)**.

**P1-B is complete.** Approved execution, local account provisioning, integrity
verification and matching reruns passed for **both `ManilaTMO_P1A_Verification`
and `ManilaTMO`** on 17 November. Each contains **42,030 rows**. P1-C was not started.
Earlier checkpoint and artifact-only records below are historical.

## GitHub publication

After P1-B completion, the owner requested a new **`P1-B`** branch and GitHub
upload. Implementation commit `4b51a871a288a79f2b2c37cca77e329789ab252c`
contains 27 P1-B files and was pushed to
[rewisPage/ManilaTMO, branch P1-B](https://github.com/rewisPage/ManilaTMO/tree/P1-B).
`git push --set-upstream origin P1-B` and the subsequent `git ls-remote` comparison
passed. The staged CSV bytes match the checksum-verified working file. This
publication record is saved in a follow-up documentation commit.
Earlier user form/resource edits and the untracked icon remain local, unchanged.
No credentials, live database files or ignored execution logs were published.
No implementation changes or additional SQL execution occurred in this publication
step; the recorded P1-B tests remain the applicable evidence. P1-C was not started.

## Final execution acceptance

The owner completed local hidden passphrase entry for `demo.encoder01` and
`demo.encoder02` in each database using Windows PowerShell. The interactive run's
14 recorded steps all exited 0; `completed.txt` confirms both targets passed.
This agrees with the supplied terminal screenshot and subsequent live verification.

| Table | Scratch actual | ManilaTMO actual |
|---|---:|---:|
| GeographicLocations | 42,010 | 42,010 |
| LicenseTypes | 4 | 4 |
| Drivers | 2 | 2 |
| Vehicles | 2 | 2 |
| Violations | 3 | 3 |
| AgencyPersonnel | 2 | 2 |
| TrafficEnforcers | 2 | 2 |
| Tickets | 1 | 1 |
| TicketViolations | 2 | 2 |
| UserAccounts | 2 | 2 |
| **Total** | **42,030** | **42,030** |

The first application-target import inserted 42,010 geographic rows. Account
provisioning inserted two accounts per target. SQL acceptance checked the complete
P1-A schema, exact fictional seed values, account mappings, two ticket charges,
sample total 350.00 and **zero DBCC constraint failures**. CLI acceptance compared
all 42,010 geographic rows field-by-field with the pinned CSV and checked both
account hash formats. Each target retains **897 City of Manila barangays**.

Added and executed `database/p1-b/Test-SeedRerun.ps1` under Windows PowerShell 5.1.
It requires a complete dataset and accounts before rerunning the approved import,
both seed scripts and provisioning. It computes ordered SHA-256 table fingerprints
before/after on SQL Server and compares them only in process memory. Every stored
column participates, including identity values, creation/update times, NULLs and
account hashes. No account hashes, passwords or table fingerprints are logged.
Both targets reported **0 new geographic rows / 0 new accounts**, all ten table
counts and fingerprints stayed unchanged, and final SQL/CLI acceptance passed.
Thus the matching reruns neither duplicated records nor reset passwords.

Commands actually executed for final verification (both exit 0):

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File database/p1-b/Test-SeedRerun.ps1 -DatabaseName ManilaTMO_P1A_Verification -AllowDatabaseChanges ALLOW
powershell.exe -NoProfile -ExecutionPolicy Bypass -File database/p1-b/Test-SeedRerun.ps1 -DatabaseName ManilaTMO -AllowDatabaseChanges ALLOW
dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --sql --sql-failure
```

Final P0 smoke: **15/15 passed**; artifact directory
`tmp/smoke-tests/72604eabff3447caab6d040c88a820ea/`. The most recent full build in
this execution sequence passed with **4 preserved designer warnings / 0 errors**;
no application source changed afterward. Offline setup tests passed 20/20 and
converter tests 8/8 as recorded below. No commit or push was made.

Execution evidence:

- `tmp/p1-b/interactive-20261117-125700/`: owner-run step exit codes, per-target
  preflight/seed/acceptance results and completion marker. Filename time is UTC.
- `tmp/p1-b/execution-20261117-approved/rerun-scratch.txt` and
  `rerun-ManilaTMO.txt`: live matching-rerun preservation and integrity results.
- `tmp/p1-b/execution-20261117-approved/final-p0-smoke.txt`: final regression output.

No execution failure occurred after the corrected Windows PowerShell launch.
Passwords were entered locally and not exposed in chat or tracked files. Hash
format and retention were verified; application login/password knowledge was not
tested because authentication is later work. Deliberate concurrent writers,
incompatible existing-data injection and forced mid-import interruption were not
tested. No claim is made for those additional scenarios. There are no pending
P1-B execution steps; retain the databases and await explicit P1-C authorization.

## Historical checkpoint — scratch seeded, before local account entry

The owner approved the proposed scratch-first, then `ManilaTMO` sequence with
"I approve, continue P1-B". Preflight confirmed both complete P1-A schemas and
zero rows in all ten tables before execution. Current executed steps:

| Command / check | Actual result |
|---|---|
| `dotnet build ManilaTMO.sln -c Debug --no-restore --no-incremental --nologo` | Exit 0; four preserved designer CS8600 warnings, no errors |
| `dotnet run --project tools/ManilaTMO.DatabaseSetup --no-build -- validate-psgc` | Passed pinned 42,010-row dataset validation |
| `dotnet run --project tools/ManilaTMO.DatabaseSetup --no-build -- import-psgc ManilaTMO_P1A_Verification --execute` | Exit 0; **42,010 inserted**, all geographic fields compared successfully before commit |
| `sqlcmd -S '.\SQLEXPRESS' -E -C -d master -l 5 -b -i database/p1-b/010_seed_license_types.sql -v DatabaseName=ManilaTMO_P1A_Verification AllowDatabaseChanges=ALLOW` | Exit 0; four license types verified and committed |
| Same SQLCMD options with `020_seed_demonstration.sql` | Exit 0; all fictional seeds verified and committed; ticket total **350.00** |
| P1-A COMPLETE metadata and exact counts after scratch seed | Passed; **42,028 total rows**, accounts still zero |
| Read-only DBCC capture after scratch seed | **0 constraint failures** |
| Read-only location queries | **897 Manila barangays**, **1 driver residence outside Manila**, **0 tickets outside Manila** |
| `dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --sql --sql-failure` | **15/15 passed**, normal Windows authentication |
| `dotnet run --project tools/ManilaTMO.DatabaseSetup --no-build -- self-test` | **20/20 passed** again, no database connection |
| PowerShell AST parse of `Invoke-ApprovedSetup.ps1` | Passed; interactive execution still awaits local passphrase entry |

Exact scratch counts: geography 42,010; license types 4; drivers 2; vehicles 2;
violations 3; personnel 2; enforcers 2; tickets 1; charges 2; accounts 0.
`ManilaTMO` was confirmed empty at preflight and has not yet been seeded by this agent.
No source workbook, production code, existing user edits or application settings
were changed. No records were deleted, reset or overwritten.

Evidence: `tmp/p1-b/execution-20261117-approved/` contains preflight results,
import/seed output, post-seed metadata/integrity results, P0 smoke output, offline
self-tests and protected-file hashes. Latest P0 artifacts:
`tmp/smoke-tests/71a5bf511f1b468a9e2e8d7db0496176/`.

The approved execution is awaiting **credential entry, not another approval**.
`database/p1-b/Invoke-ApprovedSetup.ps1 -AllowDatabaseChanges ALLOW` coordinates
the existing commands in an interactive local terminal: retains matching scratch
rows, prompts privately for both accounts, verifies scratch, then imports/seeds/
provisions/verifies `ManilaTMO`. It stops immediately on failure and records only
step labels/exit codes and non-secret SQL reports under ignored `tmp/p1-b/interactive-*`.
Passwords are not accepted through chat, files or redirected input. After local
completion, inspect both targets and run the final insertion-only rerun checks.

### Local launch correction

The owner's screenshot showed `pwsh` was not recognized. That attempt never
started the setup script, and `tmp/p1-b/latest-interactive.txt` does not exist.
Inspection found `pwsh.exe` only in the agent's bundled runtime, outside the
persisted user/machine PATH. `dotnet` and `sqlcmd` are installed and their folders
are present in the persisted PATH.

Corrected the interactive runbook to use `powershell.exe`, installed at
`C:\Windows\System32\WindowsPowerShell\v1.0\powershell.exe`. Ran that executable
with `-NoProfile -Command` to report its version and invoke
`System.Management.Automation.Language.Parser.ParseFile` on
`database/p1-b/Invoke-ApprovedSetup.ps1`: **5.1.19041.6456, zero parse errors,
exit 0**. This checks shell syntax compatibility; the password workflow still
requires local interactive execution. No script/application implementation or
database records changed during this launch correction; no rebuild was needed.

## Historical artifact handoff before execution approval

## Resume baseline and preserved work

Inspected working directory, branch, staged/unstaged/untracked files, requirements,
original PDF/plan, handoff and prior verification before implementation. Branch
`P1-A`, HEAD `7b6ac66` already contained the completed P1-A schema. No P1-B files
were present. The last confirmed successful step was P1-A deployment and its
85/85 rollback-isolated tests on 15 November; it was not repeated from scratch.

Pre-existing user changes were `ConnectionCheckForm.Designer.cs`,
`ConnectionCheckForm.resx`, and untracked `assets/ManilaTMO-App-Icon.ico`.
These are preserved. No production Forms/Services/Data/Models/configuration code
was edited for P1-B. The existing source, assets, P1-A SQL, original PDF and plan
were compared against the initial hash baseline. Only P1-B documentation updates
intentionally change `database/README.md` among baseline-protected paths.
No commit, push or database-changing command was executed.

## Requirements mapped to artifacts

| Approved requirement | Prepared implementation |
|---|---|
| Official nationwide PSGC, version/source | Pinned `reference/psgc-2026-q3.csv`, provenance manifest, standard-library Python converter |
| City of Manila identification | 897 barangays resolved through all 14 SubMun districts to `1380600000` |
| Four license/permit types | `010_seed_license_types.sql`; exact approved names |
| Fictional drivers, vehicles, catalog, personnel and enforcers | `020_seed_demonstration.sql`; two of each except three sample violations |
| Demonstration ticket and multiple snapshots | One fictional ticket/two charges; driver differs from registered owner; sample total 350.00 |
| Multiple predefined salted-hash accounts | Standalone .NET 8 setup tool; two fixed personnel/username mappings; masked interactive passphrases; no plaintext credentials |
| Non-destructive setup/reruns | Target/approval gates, complete schema check, insertion-only serializable transactions; exact conflict rejection |
| Counts/duplicate/integrity verification | Offline dataset tests, read-only SQL verification and complete CSV/database comparison; live post-seed checks pending |

The setup utility is a third **tooling** project in the solution, not a new
application layer. It pins the same Microsoft.Data.SqlClient 6.1.7 dependency
and has a package lockfile. There are still exactly ten persistent database tables.

## Source evidence and mapping

The [PSA release index](https://psa.gov.ph/classification/psgc) links the
[2026-Q3 publication workbook](https://psa.gov.ph/system/files/scd/PSGC-3Q-2026-Publication-Datafile.xlsx).
Automated acquisition failed: restricted socket access, TLS ProtocolVersion error,
curl Schannel error 35, then Python urllib HTTP 403. The owner supplied
`E:\Downloads\PSGC-3Q-2026-Publication-Datafile.xlsx`, resolving the blocker.

The file's metadata states PSA and 30 September 2026. Observed PSGC levels:
18 Reg, 82 Prov, 149 City, 1,493 Mun, 14 SubMun, 42,010 Bgy. All 18 regional
barangay totals agree with National Summary; all codes are unique. Some cells
store codes numerically; ten-character leading zeroes are restored. Two blank-level
grouping rows (Isabela / Special Geographic Area) are not treated as provinces.
Manila districts resolve to the city, retaining 897 barangays. Province fields
are NULL where the release has no actual Prov parent.

The workbook contains a stale **Prov Sum (June 2020)** sheet; it is excluded.
Names are trimmed but published annotations such as `City of Lucenaa/` remain.
This inconsistency is documented, not silently repaired. See the full mapping,
SHA-256 values and runbook in [database/p1-b/README.md](../database/p1-b/README.md).
Source identity relies on the owner's downloaded file plus metadata/published
count checks; no independently published cryptographic checksum was available.

## Commands actually executed and results

Run from `C:\Users\A. Alberto\Documents\ManilaTMO`. Python below refers to
`C:\Users\A. Alberto\.cache\codex-runtimes\codex-primary-runtime\dependencies\python\python.exe`.

| Command / check | Actual result |
|---|---|
| `git status --short`, `git diff`, staged/untracked/history inspection | P1-A completed at HEAD; user form/resource/icon changes identified and preserved |
| `Get-FileHash -LiteralPath 'E:\Downloads\PSGC-3Q-2026-Publication-Datafile.xlsx' -Algorithm SHA256` | Source hash recorded in manifest; no source workbook edit |
| `python database/p1-b/prepare_psgc.py 'E:\Downloads\PSGC-3Q-2026-Publication-Datafile.xlsx'` | Exit 0; 42,010 normalized rows, 18 regional totals, 897 Manila; CSV checksum recorded |
| `python database/p1-b/test_prepare_psgc.py 'E:\Downloads\PSGC-3Q-2026-Publication-Datafile.xlsx'` | **8/8 passed**; complete normalized CSV equality, district mapping, special groupings, zeroes, duplicate/missing-parent/missing-row rejection |
| Initial `dotnet build tools/ManilaTMO.DatabaseSetup/ManilaTMO.DatabaseSetup.csproj -c Debug --nologo` | Built; NU1900 sandbox vulnerability-feed warnings and four new test nullability warnings. Test casts corrected; normal-auth restore resolved NU1900 |
| `dotnet restore ManilaTMO.sln --locked-mode --nologo` (normal environment) | Exit 0; all three projects restored with existing pinned versions |
| `dotnet build ManilaTMO.sln -c Debug --no-restore --nologo`, then final `--no-incremental` rebuild | Both exit 0; **4 warnings / 0 errors**, all CS8600 in pre-existing user designer changes at lines 188, 189, 208, 229. Setup code compiles without warnings |
| `dotnet run --project tools/ManilaTMO.DatabaseSetup --no-build -- self-test` | **20/20 passed**, no database connection; hash format, salt randomness, correct/wrong password, malformed hash/work factor, input lengths, execution/target gates and dataset checks |
| `dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --sql --sql-failure` (normal Windows authentication) | **15/15 passed**, including real read-only SELECT 1, failure/retry logic and form disposal |
| `pwsh -NoProfile -ExecutionPolicy Bypass -File database/verification/Test-SqlSyntax.ps1` | Final **15 SQL files / 93 embedded batches / two parser self-checks passed**, TSql140 (SQL Server 2017); includes import batch and amended DBCC check |
| `pwsh -NoProfile -ExecutionPolicy Bypass -File database/verification/Test-SchemaDictionary.ps1` | All 107 columns, 10 tables, 10 PKs, 13 NO ACTION FKs and 11 UQs match unchanged plan |
| P1-A read-only metadata command below, for both targets | COMPLETE schema passes; all ten row counts **0 in each database** |
| `dotnet run --project tools/ManilaTMO.DatabaseSetup --no-build -- verify ManilaTMO` | Expected exit **1**, `Database geography is incomplete.` New tool's schema check passed; empty database correctly rejected |
| `sqlcmd ... -i database/p1-b/030_verify.sql -v DatabaseName=ManilaTMO` | Expected exit **1**, SQL 51121: required LicenseTypes missing. No application rows written; negative check passed |
| Isolated read-only DBCC capture batch below | Exit 0; zero constraint failures in the still-empty database. This validates capture mechanics, not post-seed integrity |
| `git diff --check` | Passed; Git reported existing form line-ending conversion notices |
| Final `self-test` and `validate-psgc` commands after rebuild | 20/20 checks passed again; 42,010 rows and 897 Manila verified; no connection |
| Baseline SHA-256 comparison and `git check-attr text eol -- database/p1-b/reference/psgc-2026-q3.csv` | 36 of 37 protected baseline files unchanged; only the intentional database README update differs. CSV checkout is pinned to LF; source workbook hash unchanged |
| `rg` scan for TODO/FIXME/NotImplementedException/NotSupportedException in new implementation | No unfinished implementation markers found (rg exit 1 means no matches) |

Exploratory inspection also encountered an integer-code string-operation error
and a PDF console-encoding error; normalization and ASCII-safe display respectively
resolved these. Neither was a database or source-file change. Both PDF pages were read.

Read-only metadata command actually used (substitute each of the two allowlisted names):

```powershell
sqlcmd -S '.\SQLEXPRESS' -E -C -d master -l 5 -b -i database/verification/001_schema_metadata.sql -v DatabaseName=ManilaTMO SchemaStage=COMPLETE -o tmp/p1-b/metadata-before-ManilaTMO.txt
sqlcmd -S '.\SQLEXPRESS' -E -C -d master -l 5 -b -i database/verification/001_schema_metadata.sql -v DatabaseName=ManilaTMO_P1A_Verification SchemaStage=COMPLETE -o tmp/p1-b/metadata-before-scratch.txt
```

The isolated DBCC capture check actually executed was:

```powershell
sqlcmd -S '.\SQLEXPRESS' -E -C -d ManilaTMO -l 5 -b -Q "SET NOCOUNT ON; CREATE TABLE #ConstraintFailures ([Table] nvarchar(max), [Constraint] nvarchar(max), [Where] nvarchar(max)); INSERT #ConstraintFailures EXEC (N'DBCC CHECKCONSTRAINTS WITH ALL_CONSTRAINTS, ALL_ERRORMSGS;'); IF EXISTS (SELECT 1 FROM #ConstraintFailures) THROW 51126, 'Constraint failures found.', 1; SELECT COUNT(*) AS ConstraintFailures FROM #ConstraintFailures;"
```

Evidence: `tmp/p1-b/metadata-before-*.txt`,
`tmp/p1-b/expected-empty-verification-failure.txt`, `tmp/p1-b/protected-before.json`,
and P0 smoke artifacts in `tmp/smoke-tests/0ecab922a4e14a1eb553317d1f6d904b/`.
Temporary artifacts are ignored by Git. No password or account hash was logged.

## Historical pending acceptance at artifact handoff (completed above)

Expected final counts from an empty database: geography 42,010; license types 4;
drivers 2; vehicles 2; violations 3; personnel 2; enforcers 2; tickets 1; charges 2;
accounts 2 (total **42,030**). At artifact handoff these were expected counts and
both live databases were empty. Final observed counts now match, as recorded above.

After separate approval: execute on scratch first, run SQL/CLI verification, rerun
to prove zero duplicate insertion and retained accounts, then repeat for the approved
application target. Owner supplies passphrases locally to the console; never in chat.
Record actual counts, transaction outcomes, DBCC results, account format checks and
rerun results here. SQL parsing does not establish runtime binding, rollback,
concurrency, provisioning or idempotence. At artifact handoff these P1-B behaviors
were unexecuted; final live results and remaining test limitations appear above.

No P1-C connection integration, login, CRUD, report, dashboard or Activity Log work
was started. Visual layout/designer/high-DPI limitations from P0 remain unverified.
Existing designer warnings are preserved rather than folded into P1-B edits.

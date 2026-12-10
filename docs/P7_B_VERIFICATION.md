# P7-B database setup, backup and demonstration readiness

Date: 9 December 2026 (Asia/Manila).
Status: **approved documentation and verification work complete; owner review pending**.
Backup creation/copy, fresh installation and restore rehearsal were not executed.

## Authorization and scope

The owner approved executing the presented P7-B plan and deferred further UI
refinement. This supersedes the previous stop-before-P7-B instruction for this
sub-phase only. See [approved plan](P7_B_PLAN.md). It does not claim completion of
unreported P7-A manual acceptance checks.

Created setup, paired backup/restore and fictional demo-data guides; corrected
obsolete README statements and linked the guides. No application, Designer,
resource, asset, SQL schema/seed, dependency, test assertion or runner change.
No database write/provisioning, backup creation, photo copying, restore, service
interruption, configuration change, durable-fixture rerun or Git mutation.
P7-C/D/P8 remain separately gated.

## Current Git and entry baseline

Branch remains `codex/p7-a-hardening`, HEAD `864c404` (P6 publication receipt).
Entry state: 29 modified and five untracked files, with nothing staged. These
include P7-A work and owner UI customizations; none were reset or reformatted.
Captured 365 existing non-ignored files and four runtime image files under
`tmp/p7-b/entry-files.json` and `entry-photos.json` before this execution's changes.

Planning compared the retained P7-A manifest: 274/275 entries and 8/9 owner UI
entries matched. TicketsForm.Designer.cs had changed since the old gate. This
execution preserves those newer bytes and tests the current tree afresh. The prior
43/43 result was not treated as proof for that changed file. A prior planning
`git ls-remote origin refs/heads/main refs/heads/P6` failed shell connectivity;
remote refs were not revalidated or changed in this execution.

## Commands and actual results

Commands ran from the repository root. Evidence below is retained under ignored
`tmp/p7-b/` and the runner's own unique output folders. No test is described as
passing merely because a combined shell command exited successfully; each exit
and the relevant output were checked.

| Command/check | Actual result |
| --- | --- |
| `git status --short --branch`, `git branch --show-current`, `git rev-parse --short HEAD`, `git diff --numstat`, file/source inspections | Current branch and owner/P7-A pending work identified; no Git write. Read-only `Get-Content`/`rg` inspections checked setup, provisioning, config, photo lifecycle and test dispatch. |
| Entry `Get-FileHash` inventories | 365 existing files; four runtime images (three JPEG, one PNG); no copy/move. |
| `powershell.exe -NoProfile -ExecutionPolicy Bypass -File tools/Test-ImplementedModules.ps1 -IncludeReadOnlySql`, restricted context | **31/43** passed, exit 1; all build/offline modes passed, all twelve SQL modes failed connection/authentication infrastructure; zero timeouts. `tmp/regression-20261209-100921-f7dce839/`. Build 26 warnings/zero errors. |
| Same rebuilding gate, normal Windows authentication | **43/43**, exit 0, zero timeouts; **26 warnings/zero errors**. `tmp/regression-20261209-101459-69bbdf34/results.csv`. No source/settings/test changes between attempts. |
| `powershell.exe -NoProfile -ExecutionPolicy Bypass -File database/verification/Test-SchemaDictionary.ps1` | Exit 0; 107 columns, ten tables/PKs, thirteen NO ACTION FKs, eleven unique constraints. `schema-dictionary.log`. |
| `powershell.exe -NoProfile -ExecutionPolicy Bypass -File database/verification/Test-SqlSyntax.ps1` | Exit 0; 23 SQL files, 93 distinct embedded batches, two parser self-checks; TSql140. `sql-syntax.log`. Offline only. |
| `sqlcmd -S '.\SQLEXPRESS' -E -C -d master -l 5 -b -i database/000_preflight.sql -v DatabaseName=ManilaTMO` | Restricted attempt exit 1: ODBC encryption/security-package failure before connection. Normal-authentication retry exit 0. `preflight.log`, `preflight-normal-access.log`. Settings unchanged. |
| `sqlcmd -S '.\SQLEXPRESS' -E -C -d master -l 5 -b -i database/verification/001_schema_metadata.sql -v DatabaseName=ManilaTMO SchemaStage=COMPLETE` | Exit 0; complete expected structure, 26 CHECKs/18 defaults, current counts below. `schema-metadata.log`. |
| `dotnet run --project tools/ManilaTMO.DatabaseSetup --no-build -- validate-psgc` | Exit 0; pinned CSV/checksums/hierarchy, 42,010 barangays, 897 Manila. `validate-psgc.log`. |
| `dotnet run --project tools/ManilaTMO.DatabaseSetup --no-build -- self-test` | Exit 0; **20/20** offline hash/input/target/geography checks. No SQL connection. `setup-self-test.log`. |
| `dotnet run --project tools/ManilaTMO.DatabaseSetup --no-build -- verify ManilaTMO` | Exit 0; every geographic field and both active predefined account hash formats verified. Password knowledge/login not tested. `setup-verify.log`. |
| `dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --catalog-deployed-sql` | Exit 0; **5/5**, exact references, populated list/editor, constraints and all-ten-table preservation. `catalog-deployed.log`; suite `tmp/p3-5-b/928ad3210b5b47e480dc127e0e4d4c49/`. |
| `dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --catalog-expansion-deployed-sql` | Exit 0; **6/6**, 52 references, pagination 50/2/50, three inactive retained demos, constraints and preservation. `catalog-expansion-deployed.log`; suite `tmp/p3-5-expansion/4ad69ed426ed4bff9dd6e820106e0105/`. |
| `sqlcmd -S '.\SQLEXPRESS' -E -C -d ManilaTMO -l 5 -b -i tmp/p7-b/readiness.sql` | Exit 0; aggregate scenario inventory below; DBCC CHECKCONSTRAINTS returned no violation rows. `readiness.log`. No application-row mutation. |
| `powershell.exe -NoProfile -ExecutionPolicy Bypass -File tmp/p7-b/Check-PhotoReferences.ps1` | Exit 0; **4/4** SQL photo references, including deleted-ticket references, have valid relative names and readable/decodable files. No copy, promotion or cleanup. `photo-reference-check.log`. |
| `powershell.exe -NoProfile -ExecutionPolicy Bypass -File tmp/p7-b/Capture-ReadOnlyState.ps1 -Label before`, then `-Label after` | Both exit 0; identical full-column ordered fingerprints of all ten tables/42,098 rows around the normal-authentication gate and subsequent SQL checks. `database-before.log`, `database-after.log`, `before-database.json`, `after-database.json`. No row contents/account hashes emitted. |
| `git ls-files` for backup/data/log/credential/runtime-photo names; `git check-ignore --no-index` probe paths; scoped config credential-field search | No tracked runtime backup/data/log/credential files found by those name patterns; standard backup/data/log/tmp/local-secret probes ignored; default configuration contains no SQL password/User ID. Arbitrary PNG is deliberately not ignored. No files were created by these path probes. This is scoped inspection, not a universal secrets scan. |
| Scoped `git diff --check` | P7-B tracked documentation passes; final local-link/fence/whitespace checks are recorded in `documentation-checks.json`. |
| Bundled `python.exe -B -X utf8 tmp/p7-b/Check-Documentation.py` | Exit 0; twelve documents, 178 local links, balanced code fences, new-document whitespace and exact approved file scope pass. All 275 tested-manifest entries still match. |
| Whole-tree `git diff --check` | Exit 2, **674 preserved owner-file whitespace findings**; ordinary LF/CRLF notice on pre-existing ConnectionCheckService.cs. `whole-tree-whitespace.log`. No owner cleanup. |

The runner rebuilds with `dotnet build ManilaTMO.sln --no-restore --no-incremental
-c Debug`. No restore/package download was needed. Normal authentication was an
execution-context retry, not an encryption downgrade or application fix.

Additional inspection errors: initial guessed source paths
`Data/SqlUserAccountRepository.cs`, `Services/TicketPhotoPath.cs` and
`Models/TicketPhotoModels.cs` were absent. Source discovery located the actual
photo contract in Models/TicketPhoto.cs and composition in TicketService and
TicketUpdateService. These were inspection failures, not test failures. The
readiness query's sql_variant output was overly wide; the saved log was retained
and the relevant line read with whitespace normalized, without changing data.

## Full-gate evidence and warning comparison

The final gate includes all previous implemented modules and read-only SQL modes.
Representative actual results: hardening **73/73**, reports UI **15/15**, PDF
**27/27**, PDF UI **11/11**, and report integration **14/14**. The latter compares
all ten reports against independent SQL, populated grids and PDF values, and
checks all thirteen FK relationships plus source-row/photo preservation. Its
evidence is `tmp/p6-d/b03bca356ebb408087feeaca7eb3410e/`.

Warnings remain **26**, the same documented owner-tree baseline: no new warnings
were introduced by these documentation changes. No suppression, Designer rewrite
or assertion weakening. An actual Visual Studio save/close/reopen, physical print,
private owner login and every DPI setting are not claimed by these automated tests.

## Observed current data and readiness

SQL Server: local 2017 Express, version 14.0.1000.169. Application database ONLINE,
compatibility 140, `Latin1_General_100_CI_AS_SC`. The initial master-context preflight
reported NULL collation; the direct database-context query confirmed the expected
collation. No configuration repair or engine upgrade was performed.

| Table | Observed rows |
| --- | ---: |
| GeographicLocations | 42,010 |
| LicenseTypes | 4 |
| Drivers | 3 |
| Vehicles | 2 |
| Violations | 55 |
| AgencyPersonnel | 2 |
| TrafficEnforcers | 3 |
| Tickets | 6 |
| TicketViolations | 11 |
| UserAccounts | 2 |
| **Total** | **42,098** |

- Six tickets include two soft-deleted tickets and four photo references.
- Five tickets have at least two charges; four have a driver different from the
  registered vehicle owner. Zero tickets lack charges; zero incidents are outside
  the imported Manila geography.
- DEMO-T001 still has two recorded charges totaling PHP 350.00 and the intended
  driver/owner difference. The imported catalog has 52 active references and
  three inactive demos, preserving their historical charge relationships.
- All four referenced images decode; the four-file source inventory is unchanged.
  No pending/staging file was present in that inventory; future backups must still
  include those directories/files if they exist.

These are observations, not permanent seed-count expectations. The third driver,
third enforcer and fourth photograph were already present at P7-B entry and were
not created by this work. P7-B does not label every owner-added record fictional.

## Deliverables and operational limits

| Item | Result / execution extent |
| --- | --- |
| [Setup guide](DATABASE_SETUP_GUIDE.md) | Actual guarded entry points and dependencies documented, fresh versus existing paths separated; no clean-install or matching-write rerun performed |
| [Demo readiness](DEMO_DATA_READINESS.md) | Fictional source and current read-only scenario coverage mapped; future isolated search/edit/delete/photo records use unique run identifiers; none created now |
| Secure provisioning | Source contract, offline hashing tests and live format verification passed; no password collection, provisioning or reset |
| [Database/photo backup guide](BACKUP_RESTORE_GUIDE.md) | Manual SSMS full copy-only/checksum procedure, quiet-window photo-tree copy and count/hash verification documented; **no backup/copy created** |
| Restore | Disposable-target/file-path checks, SQL integrity and isolated-profile photo/application validation documented; **no restore/DBCC CHECKDB rehearsal executed** |
| Privacy | Scoped config/provisioning/ignore/tracked-name inspection completed; runtime media/backup sets stay outside source publication; no Git publication |

Source seeds reproduce the original fictional baseline plus reviewed P3.5 catalog,
not exact later owner rows/photos. The P1-B CLI fixes .\SQLEXPRESS and two database
names; the old helper writes to both targets. Original exact-seed verification can
reject later driver edits/retired demo flags. No guard was widened or original
seed verifier weakened. A pending photo marker binds configured server alias,
database and operation identity; renamed-target recovery is not automatically valid.

## Preservation and handoff

All **41 Designer/resource files** match the P7-B entry hashes, including the
newer TicketsForm Designer and all nine owner-customized files. All **four runtime
images** retain paths/lengths/SHA-256; `photos-preservation.json` records zero
differences. Full ten-table fingerprints match around authorized SQL verification,
including accounts, soft-deletion metadata and recorded fine/name snapshots.

`tested-source-manifest.json` has 275 entries inherited from the P7-A manifest's
path set. Its only three entry differences are the deliberately updated database
README files; the other 272 entries are unchanged. Final entry-file comparison
confirms 358/365 original files unchanged; only the seven approved existing
documentation files differ, plus the five new P7-B Markdown deliverables. Original planning documents and all production,
test, SQL, package and asset bytes remain unchanged. No rebuild is needed solely
for the subsequent documentation handoff; rerun the gate after future Designer or
implementation changes.

P7-B is ready for owner document review. Actual fresh setup, backup creation,
photo copy and disposable restore require their own concrete operation approvals.
Do not infer them from acceptance of this documentation. Preserve all pending P7-A
and owner work on the current branch. No commit/push/merge is authorized.
**Stop before P7-C, P7-D and P8.**

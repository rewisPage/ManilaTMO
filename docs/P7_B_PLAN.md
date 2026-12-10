# P7-B approved execution plan

Date: 9 December 2026 (Asia/Manila).

The owner approved executing the P7-B plan after choosing to defer further UI
refinement. This authorizes documentation changes, build/test artifacts and
read-only database verification. It does not authorize database writes, provisioning,
backup creation, photo backup copying, restore, service interruption, configuration
changes for a rehearsal, or Git operations. P7-A's individual manual checks are not
inferred from this progression approval.

## Roadmap and boundary

1. P7-A: reliability, security review and negative testing; implemented previously.
2. **P7-B: database setup, backup and demonstration-data readiness; current scope.**
3. P7-C: executable publishing and installation validation; separately gated.
4. P7-D: final acceptance, documentation and live demonstration rehearsal; separately gated.

P8 remains optional and unauthorized. The original Case Study and
System_Planning_Analysis remain unchanged. Preserve their requirements, adaptations
and deferred-work distinctions, the ten tables, Forms/Services/Data/Models architecture,
owner layouts/assets, records, account hashes, photographs and historical charges.

## Work and affected files

| Deliverable | Work |
| --- | --- |
| DATABASE_SETUP_GUIDE.md | Supported dependencies and exact sequence; separate fresh installation from populated-database inspection; secure provisioning and configuration |
| BACKUP_RESTORE_GUIDE.md | Manual SSMS database backup, paired whole-photo-tree copy, integrity evidence and explicitly isolated restore procedure |
| DEMO_DATA_READINESS.md | Fictional baseline, catalog qualifications, scenario coverage and repeatability without resetting owner data |
| P7_B_VERIFICATION.md | Commands/exits, current-tree regression, preservation evidence, limits and unexecuted operations |
| PROJECT_STATUS.md, CHANGELOG.md, CODEX_START_HERE.md | Current authorization and handoff |
| README.md and database READMEs | Focused obsolete-status corrections and guide links |

No production code, Designer/resource, schema, seed, dependency or test assertion
change is planned. No new helper or mutation package is needed. A demonstrated
defect requiring wider changes receives a separate bounded proposal.

## Verification strategy

Capture an entry file/photo inventory and inspect Git before work. The planning
comparison found TicketsForm.Designer.cs differs from the P7-A final manifest;
preserve the current bytes and establish fresh evidence rather than claiming the
old gate covers this tree. Run:

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File tools/Test-ImplementedModules.ps1 -IncludeReadOnlySql
powershell.exe -NoProfile -ExecutionPolicy Bypass -File database/verification/Test-SchemaDictionary.ps1
powershell.exe -NoProfile -ExecutionPolicy Bypass -File database/verification/Test-SqlSyntax.ps1
dotnet run --project tools/ManilaTMO.DatabaseSetup --no-build -- validate-psgc
dotnet run --project tools/ManilaTMO.DatabaseSetup --no-build -- self-test
dotnet run --project tools/ManilaTMO.DatabaseSetup --no-build -- verify ManilaTMO
dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --catalog-deployed-sql
dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --catalog-expansion-deployed-sql
```

Also run existing read-only preflight/schema checks. Read-only scenario inventories
and integrity queries may supplement existing tests without exposing passwords,
hashes or personal record contents. Check guide commands against source, local links,
Git exclusions and preservation hashes. The runner rebuilds first; no need to repeat
it for subsequent documentation-only edits if the tested source remains identical.

Expected: working existing modules, exact schema/reference/catalog checks, preserved
data/photos and truthful warnings/results. These are expectations, not promised
passes. Record initial failures and normal-authentication retries separately; do not
weaken encryption, reset data or change assertions to make checks pass.

## Operational risks and approval boundaries

- Setup accepts two fixed database names; the P1-B CLI fixes .\SQLEXPRESS. Do not
  silently widen guards. The historical helper writes to both targets in sequence.
- Baseline seeds may conflict with intentionally edited data and retired demos.
  Use original exact-seed verification before P3.5 on a fresh target, not as a
  reset recipe for the evolved application database.
- Source rebuilds the fictional baseline and catalog, not the exact current owner
  records/photos. Exact-state recovery requires a paired backup.
- Database/photo backups require a quiet application window and unique destinations.
  Pending markers are bound to database and operation identity; preserve them.
- A successful backup verification is not a successful restore test. Fresh setup,
  backup creation/copying and restore are documented-only unless separately approved.
- No Git branch change, staging, commit, push, merge or cleanup is included.

After verification, request owner review and stop before P7-C.

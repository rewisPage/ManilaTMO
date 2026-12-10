# P3.5 approved catalog import

For installation order and current-state checks use the
[P7-B setup guide](../../docs/DATABASE_SETUP_GUIDE.md). Commands below retain their
historical approvals; future APPLY or rollback-only VALIDATE runs still need
separate authorization. No catalog write or demo reactivation is included in P7-B.

## Current expanded catalog

On 2 December the owner separately approved the 47-record expansion after dataset
and scratch review. `030_expand_catalog.sql` inserted 47 rows; matching rerun
inserted zero. There are now **52 active references** and **3 inactive demos**.
`020_retire_demonstrations.sql` deactivated the demos at the owner's request;
historical references remain intact. No rows were physically deleted.

The exact additions are in [approved-expansion.json](../../docs/p3-5-review/approved-expansion.json)
and the [expanded review](../../docs/P3_5_EXPANSION_REVIEW.md). These use explicit
offense-tier variants and individually corroborated LETAS row amounts. No fine
calculation or page-size change: Next/Previous operates on 50 and 2 rows.

```powershell
# Approved commands actually executed (future changes still need authorization).
sqlcmd -S '.\SQLEXPRESS' -E -C -b -l 5 -t 120 -i database/p3-5/020_retire_demonstrations.sql -v DatabaseName=ManilaTMO ImportMode=APPLY ExecutionApproval=DEMO_REMOVAL_APPROVED
sqlcmd -S '.\SQLEXPRESS' -E -C -b -l 5 -t 120 -i database/p3-5/030_expand_catalog.sql -v DatabaseName=ManilaTMO ImportMode=APPLY ExecutionApproval=APPLICATION_EXPANSION_APPROVED
dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --catalog-expansion-sql --allow-scratch-writes
dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --catalog-expansion-deployed-sql
```

Both entry points also support scratch `VALIDATE` with
`DatabaseName=ManilaTMO_P1A_Verification ExecutionApproval=SCRATCH_APPROVED`.
The expansion uses `expansion_catalog.sql` and `apply_expansion.sql`; original
five-row SQL files are preserved. All scripts use complete existing-schema checks,
transactions and explicit target gates. Matching import reruns skip exact records;
conflicts abort. Demo-retirement reruns change only still-active exact demos.

## Original five-record import

Dataset approved by the owner on 1 December 2026: five exact records in
[approved-dataset.json](../../docs/p3-5-review/approved-dataset.json), matching the
[review manifest](../../docs/P3_5_REVIEW_MANIFEST.md). Codes MTMO-REF-0001 through
MTMO-REF-0005 are project-defined. These are labeled national LTO coursework
references, not certified current Manila ordinance rates.

**The owner separately approved application execution on 2 December 2026.**
The initial import committed five rows (IDs 4-8); a matching rerun inserted zero
and matched five. That historical checkpoint contained eight definitions. Evidence is in
[P3_5_VERIFICATION.md](../../docs/P3_5_VERIFICATION.md). Approval tokens are
operator safeguards, not proof of permission for future changed datasets.

## Behavior

- `catalog.sql` holds the exact five rows in wide temporary staging fields.
  It records the approved dataset SHA-256. No source values are calculated.
- `apply_catalog.sql` is an internal include, not a standalone entry point.
  It requires a transaction, validates count, lengths, category, positive currency
  precision and unique codes, and locks code keys/gaps during conflict checks.
- `010_import.sql` validates target, execution mode and the complete existing
  ten-table schema, then performs the atomic insertion. Missing codes are inserted;
  exact active matches are retained. A conflicting field, case change or inactive
  match aborts the entire transaction. Existing definitions are never updated.
- Existing IDs, timestamps, fictional demos and historical TicketViolations are
  retained. New IDs, active flags and creation timestamps use current SQL defaults.
  No identity value is reset. Rollback tests can advance scratch identity counters;
  gaps are expected and are not repaired.
- `VALIDATE` is scratch-only and always rolls back. `APPLY` commits only after
  checks. Matching reruns insert zero. No automatic schema deployment or reseeding.

Run from the repository root using SQLCMD (Windows integrated authentication):

```powershell
sqlcmd -S '.\SQLEXPRESS' -E -C -b -l 5 -t 120 -i database/p3-5/010_import.sql -v DatabaseName=ManilaTMO_P1A_Verification ImportMode=VALIDATE ExecutionApproval=SCRATCH_APPROVED
```

The following command was executed with the owner's separate approval:

```powershell
sqlcmd -S '.\SQLEXPRESS' -E -C -b -l 5 -t 120 -i database/p3-5/010_import.sql -v DatabaseName=ManilaTMO ImportMode=APPLY ExecutionApproval=APPLICATION_IMPORT_APPROVED
```

Expected first application result with the inspected baseline: 5 inserted, 0
matching; total 8 definitions (3 fictional + 5 references). An unchanged rerun
should report 0 inserted, 5 matching. The script reports actual counts. If any
conflict appears, stop and review it; do not overwrite or delete to force a match.
Record before/after data fingerprints, exact fields, historical snapshots and UI
results in [P3_5_VERIFICATION.md](../../docs/P3_5_VERIFICATION.md).

## Verification commands

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File tools/Test-ImplementedModules.ps1 -IncludeReadOnlySql
dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --catalog-sql --allow-scratch-writes
dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --catalog-deployed-sql
dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --violations-sql --allow-scratch-writes
powershell.exe -NoProfile -ExecutionPolicy Bypass -File database/verification/Test-SqlSyntax.ps1
powershell.exe -NoProfile -ExecutionPolicy Bypass -File database/verification/Test-SchemaDictionary.ps1
```

The catalog SQL suite requires the designated scratch database to have no
MTMO-REF- records. It refuses an already imported scratch catalog; it does not
clear existing records. It exercises new fixtures inside rollback transactions:
fresh/partial/matching imports, conflicting definitions, input boundaries,
constraints, list/editor binding and all-ten-table preservation fingerprints.
Application access in this suite is read-only. The full runner includes the
offline `--catalog` manifest/service check; it never runs SQL mutation suites.
Mutation suites must be run separately and sequentially.

The deployed check is read-only: it verifies exact approved records, constraints,
populated list/editor controls and unchanged application data. Actual CRUD mutation
regressions use new fictional fixtures in scratch and roll back.

Dataset/execution approval did not authorize later phases or Git publication.
P4-P6 have since completed under separate approvals; consult current project status.

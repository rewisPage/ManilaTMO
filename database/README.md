# P1-A database foundations

Status: **P1-A deployed and verified after explicit execution approval**.
The 85 scratch behavioral cases passed during P1-A, when both databases were empty.
**P1-B execution and matching reruns completed with 42,030 rows per database at
that historical checkpoint. Later phases and owner edits changed current counts.** Do not rerun the empty-scratch P1-A harness
against these populated databases. Instructions below retain execution gates for
future runs. See
[p1-b/README.md](p1-b/README.md) for the verified source, seeds, account tool and
execution sequence. The application now connects to ManilaTMO.
No script in this directory is run by application startup, build, or
the existing smoke harness.

For current P7-B operation, start with the
[consolidated setup guide](../docs/DATABASE_SETUP_GUIDE.md),
[paired SQL/photo backup guide](../docs/BACKUP_RESTORE_GUIDE.md) and
[execution evidence](../docs/P7_B_VERIFICATION.md). The P1 phase descriptions below
are historical. Use read-only inspection on the existing owner database; the
historical two-target deployment block is not permission to run it now.

## Source and implementation contract

The professor's `docs/Case_Study_7.pdf` controls course requirements. Section 3 of
`docs/System_Planning_Analysis.md` supplies the approved ten-table dictionary.
The owner's P1-A approval also accepts database guards for Manila locations,
immutable identifiers, and ticket hard-deletion prevention. Original planning
files remain unchanged; this document records implementation decisions.

- Exactly ten `dbo` tables, ten primary keys, thirteen foreign keys, eleven unique
  constraints, and eight secondary search indexes. No migration-history table.
- `Vehicles.OwnerLicenseNumber` references the unique driver license number.
  A ticket's offending driver may differ from the registered owner.
- All FK update/delete actions are `NO ACTION`. Master deactivation retains
  references. Ticket deletion uses `IsDeleted`, `DeletedAt`, and
  `DeletedByPersonnelID`; physical ticket deletion is rejected.
- Ticket numbers remain unique after soft deletion and cannot be edited.
  Driver license numbers are immutable; no correction procedure is introduced.
  Referenced violation codes cannot change.
- Charges have independent required fine/name snapshots. Catalog edits do not
  propagate to historical charges. Total fine is their sum, not a ticket column.
- Geographic rows represent barangays with denormalized nationwide hierarchy.
  Ticket guards require `CityMunicipalityCode = '1380600000'`; geography changes
  cannot reclassify an existing ticket outside Manila. Residential references
  remain nationwide. Province fields may be absent together.
- Use the specified `VARCHAR`/`CHAR` identifiers, Unicode `NVARCHAR` names, and
  `DECIMAL(12,2)` money. ZIP and PSGC digit checks preserve leading zeroes.
- Database collation is explicitly `Latin1_General_100_CI_AS_SC`, providing
  case-insensitive, accent-sensitive comparisons. FK strings use matching types
  and collations. Required strings reject blank values.
- All `DATETIME2(0)` values represent **Asia/Manila local time (UTC+08:00)**.
  Automatic creation/encoding defaults derive from UTC plus eight hours,
  independent of the Windows timezone. `UpdatedAt`, `DeletedAt`, and
  `LastLoginAt` have no automatic-update trigger. Future services must supply
  them in the same convention. DOB is `DATE`; age is never stored.
- There are no catalog fines, PSGC imports, license-type seeds, usable accounts,
  or application demonstration rows in deployment scripts.

The Manila code is corroborated by the
[PSA City of Manila reference](https://psa.gov.ph/classification/psgc/barangays/1380600000).
P1-B obtained and validated the pinned release, hierarchy, source/version and
checksums; the normalized CSV and manifest are checked in. A syntactically valid code
does not prove that a geographic row is official. Do not infer a dataset release
from a documentation example.

## Deliberate validation boundaries

| Rule | P1-A boundary |
|---|---|
| Regular license `A00-00-000000` | Preserved project adaptation; differs from the case study's 12 numeric characters. Per-type mask belongs to future services. SQL enforces required/nonblank, length, unique number and valid type FK. |
| Student Permit / Conductor identifiers | Exact masks remain unresolved. The regular-license regex is not imposed. No fixed numeric lookup-ID contract is invented. |
| At least one charge | Future ticket service validates and commits header/children together. Ordinary FKs do not ensure a parent has a child. |
| Active selections | Future services reject newly selected inactive records. FKs preserve existence while allowing later deactivation. |
| Future incident/DOB rejection | SQL checks reject future DOB/incident values using Manila local time. Future services must also validate before writing and provide friendly errors. |
| Password-confirmed deletion | SQL validates deletion metadata; authentication/password verification is not implemented in P1-A. |
| Password hashing | Required storage is defined. No hash algorithm, usable credentials, or provisioning workflow is implemented here. |
| Photos and contacts | SQL stores approved fields. File type, safe path resolution, phone and email validation remain future application work. |
| Gender/civil status/category choices | Required text with approved lengths; no invented closed list. |

## Files and safe reruns

| File | Purpose |
|---|---|
| `000_preflight.sql` | Read-only server, permission, collation and target inspection |
| `001_create_database.sql` | Explicit database creation; existing targets are inspected, never replaced |
| `002_create_schema.sql` | Tables, PK/FK/UQ/default/CHECK constraints; schema verification |
| `003_indexes_and_guards.sql` | Search indexes and approved multirow trigger guards |
| `verification/001_schema_metadata.sql` | Read-only structural verification |
| `verification/002_constraint_behavior.sql` | Rollback-isolated behavioral tests; scratch target only |
| `verification/Test-SqlSyntax.ps1` | Offline ScriptDom syntax checking; no SQL connection |
| `verification/Test-SchemaDictionary.ps1` | Compare SQL columns against the unchanged approved dictionary |

Shared SQL include files are implementation support, not additional execution
steps. Run entry scripts from the repository root so SQLCMD include paths resolve.

Deployment creates missing approved objects only under the scripts' validated
starting-state rules. Matching definitions are retained; incompatible definitions
cause failure. Do not repair drift with `DROP`, `TRUNCATE`, identity reseeding,
constraint disabling, or edits to existing records. Inspect any failure before
continuing. There is no automatic schema or data reset.

Database creation runs separately in autocommit mode. Schema/index/guard work
uses explicit transactions and failure rollback. A later script failure does not
erase the database or earlier successfully committed setup steps. Never assume
an entire multi-script setup is one transaction.

## Prerequisites and authorization

The inspected instance is SQL Server **2017 Express 14.0.1000.169** on
`.\SQLEXPRESS`; scripts target SQL Server 2017 syntax. SSMS is the client, not
the database engine. Use Windows Integrated Security. No passwords belong in
commands, configuration, source, or logs.

SQLCMD mode is required (`sqlcmd`, or **Query > SQLCMD Mode** in SSMS). The scripts
require explicit variables. An undefined variable is an error; any mutation
requires `AllowDatabaseChanges=ALLOW`. Do not add a default ALLOW setting.
This technical flag is a guard, **not evidence of owner approval**.

Only two exact target names are supported:

- `ManilaTMO`: the populated application database (kept empty only during P1-A).
- `ManilaTMO_P1A_Verification`: a dedicated scratch database with the same ten
  tables; behavioral tests accept only this target.

Read-only checks may precede approval. Database creation, schema application,
and test fixture writes require explicit approval naming their targets/scripts.
Do not execute the mutation commands below until that approval has been given.

## Read-only preflight

Run from `C:\Users\A. Alberto\Documents\ManilaTMO`:

```powershell
sqlcmd -S '.\SQLEXPRESS' -E -C -d master -l 5 -b -i database/000_preflight.sql -v DatabaseName="ManilaTMO"
sqlcmd -S '.\SQLEXPRESS' -E -C -d master -l 5 -b -i database/000_preflight.sql -v DatabaseName="ManilaTMO_P1A_Verification"
```

Check the exit code and results. Recheck immediately before an approved deployment:
the database state can change between review and execution. If a database already
exists, inspect it; do not assume it is disposable or empty. Ordinary permission
to create a database does not replace the separate owner approval.

## Deployment commands -- approval required

The following runs creation, base schema, then indexes/guards for both explicit
targets. It stops on the first nonzero SQLCMD exit code. Do not substitute a
system database or change the target allowlist to bypass a failure.

```powershell
$p1aTargets = @('ManilaTMO', 'ManilaTMO_P1A_Verification')
$p1aScripts = @(
    'database/001_create_database.sql',
    'database/002_create_schema.sql',
    'database/003_indexes_and_guards.sql'
)
foreach ($p1aTarget in $p1aTargets) {
    foreach ($p1aScript in $p1aScripts) {
        sqlcmd -S '.\SQLEXPRESS' -E -C -d master -l 5 -b -i $p1aScript -v DatabaseName="$p1aTarget" AllowDatabaseChanges="ALLOW"
        if ($LASTEXITCODE -ne 0) {
            throw "P1-A stopped: $p1aScript failed for $p1aTarget (exit $LASTEXITCODE)."
        }
    }
}
```

For SSMS, open one entry script at a time and enable **Query > SQLCMD Mode**.
In the unsaved editor buffer, prepend `:setvar DatabaseName "ManilaTMO"` (or the
explicit scratch name), and, only after execution approval,
`:setvar AllowDatabaseChanges "ALLOW"`. For the metadata entry, also supply
`:setvar SchemaStage "COMPLETE"`. Replace the relative paths on its `:r` lines
with quoted absolute paths under `C:\Users\A. Alberto\Documents\ManilaTMO` so
SSMS's working directory does not affect includes. For example:
`:r "C:\Users\A. Alberto\Documents\ManilaTMO\database\verification\expected_schema.sql"`.
The shared include files do not require separate execution. Do not save the
ALLOW setting into the tracked scripts. The command-line sequence above is the
canonical reproducible path and requires no editor substitutions.

## Verification after approved deployment

Read-only final schema inspection for each target:

```powershell
sqlcmd -S '.\SQLEXPRESS' -E -C -d master -l 5 -b -i database/verification/001_schema_metadata.sql -v DatabaseName="ManilaTMO" SchemaStage="COMPLETE"
sqlcmd -S '.\SQLEXPRESS' -E -C -d master -l 5 -b -i database/verification/001_schema_metadata.sql -v DatabaseName="ManilaTMO_P1A_Verification" SchemaStage="COMPLETE"
```

Scratch behavioral execution additionally writes temporary test fixtures and
must be included in the owner's execution approval:

```powershell
sqlcmd -S '.\SQLEXPRESS' -E -C -d master -l 5 -b -i database/verification/002_constraint_behavior.sql -v DatabaseName="ManilaTMO_P1A_Verification" AllowDatabaseChanges="ALLOW"
```

The fixtures are synthetic structural test inputs, not official geography,
legal fines, demonstration records, or provisioned login accounts. Account-shaped
fixtures are inactive and contain deliberately unusable hash markers, never
plaintext passwords. No fixture is written to `ManilaTMO`.

Each behavioral case creates its own fixture transaction and rolls it back,
including after an expected error. Expected failures must match the intended
error/constraint; an unrelated SQL/permission error fails the case. The scratch
database must start and finish empty. Identity counters can advance despite
rollback; do not reseed them or describe the scratch database as byte-for-byte
unchanged. The scratch database is retained; deletion requires separate approval.

Afterward, rerun the metadata verifier and record actual counts/results. Exercise
matching setup reruns within the authorized execution scope; never claim
idempotence from reading the scripts alone. Runtime mismatch/rollback behavior
remains unverified until executed.

## Offline and P0 checks

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File database/verification/Test-SqlSyntax.ps1
powershell -NoProfile -ExecutionPolicy Bypass -File database/verification/Test-SchemaDictionary.ps1
dotnet build ManilaTMO.sln --configuration Debug --no-restore --no-incremental
dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --sql --sql-failure
git diff --check
```

The execution-policy argument applies only to the launched process; it does not
change a user or machine policy. Review these local scripts before running them.
The offline checker uses a locally installed Microsoft ScriptDom assembly; pass
its path through `-ScriptDomPath` if the default SSMS 22 path is unavailable. It parses SQL
without connecting to SQL Server. Syntax success cannot prove object binding,
engine execution, constraint behavior, or transaction correctness.

The smoke executable checks P0 behavior. Its live check confirms `DB_NAME()` returns `ManilaTMO` and runs the startup probe (`SELECT 1`).
Its `--sql` flag does not deploy or validate the P1-A schema. A restricted Windows
authentication environment may fail that check; record both the failed context
and any authorized retry using normal Windows authentication.

See the [P1-A schema results](../docs/P1_A_VERIFICATION.md) and [final P1 verification](../docs/P1_VERIFICATION.md) for the completed checks and populated-scratch test instructions.

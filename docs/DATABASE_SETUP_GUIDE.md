# Database setup and existing-installation checks

P7-B, 9 December 2026 (Asia/Manila). This guide documents existing scripts; it is
not permission to execute writes. See [P7-B verification](P7_B_VERIFICATION.md)
for what was actually executed. No fresh installation was performed during P7-B.

## Choose the correct path

| Situation | Procedure |
| --- | --- |
| Existing owner ManilaTMO installation | Read-only checks below. Preserve current values; do not rerun seeds to force agreement with the original demo. |
| Fresh coursework installation | Obtain approval naming the environment, target and write steps. Use the ordered installation sequence below. |
| Exact recovery of current owner state | Use an approved paired database/photo backup and the [restore guide](BACKUP_RESTORE_GUIDE.md). Source seeds cannot reconstruct later owner edits. |

The scripts accept only `ManilaTMO` and `ManilaTMO_P1A_Verification`. Both already
contain valuable data on the development computer; neither is disposable by name.
The setup CLI is fixed to `.\SQLEXPRESS`. A clean-install rehearsal with unchanged
scripts needs a separately approved isolated Windows/SQL environment with that
instance/name, not deletion of either existing local database. Arbitrary new names
or instances require a separately reviewed tooling change.

## Prerequisites and configuration

- Windows, the .NET SDK capable of building this .NET 8 WinForms solution, and
  restored pinned packages. The solution also builds the setup and smoke-test tools.
- Local SQL Server Database Engine. Existing scripts use SQL Server 2017 syntax;
  the inspected development engine is SQL Server 2017 Express 14.0.1000.169.
  This records compatibility evidence, not a current patch/security certification.
- SSMS is a management client; installing it alone does not create a running engine.
  `sqlcmd` is used by the documented command-line sequence. Offline syntax checks
  need the installed ScriptDom assembly described in database/README.md.
- Windows authentication with the required database permissions. A fresh setup
  needs object/database creation permissions; runtime access and a new machine's
  Windows-login mapping must be reviewed separately. Do not grant permissions or
  change services automatically after a failure.
- Run every command from the repository root so SQLCMD `:r` includes resolve.
  Use SQLCMD mode for SSMS scripts and resolve all nested includes correctly;
  the command-line route avoids SSMS working-directory ambiguity.

Build prerequisites, only when building is authorized:

```powershell
dotnet restore ManilaTMO.sln --locked-mode
dotnet build ManilaTMO.sln --no-restore -c Debug
```

Restore can need a populated package cache or network access. Do not upgrade
packages to work around an unavailable feed. Publishing the application is P7-C.

The application's `src/ManilaTMO.WinForms/appsettings.json` is copied beside the
executable. It uses `ConnectionStrings:LocalSqlServer` with
`Server=.\SQLEXPRESS;Database=ManilaTMO;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;Connect Timeout=5;ConnectRetryCount=0;Application Name=ManilaTMO`.
JSON escapes each backslash as `\\`. The runtime reads the adjacent file on each
connection Retry; source changes require rebuilding/copying through the normal
build workflow. There is no automatic loading of `appsettings.local.json` or an
environment override. Do not put SQL usernames/passwords into either copy.

The provider allows local aliases only, rejects attach/user-instance mode and
requires a 1-30 second connection timeout. Preserve the existing encrypted local
connection policy; do not disable encryption to hide an authentication failure.
Startup checks connectivity but does not create, migrate, seed or repair SQL.

## Read-only inspection of the existing installation

These are inspection commands, not schema deployment or account provisioning:

```powershell
sqlcmd -S '.\SQLEXPRESS' -E -C -d master -l 5 -b -i database/000_preflight.sql -v DatabaseName=ManilaTMO
sqlcmd -S '.\SQLEXPRESS' -E -C -d master -l 5 -b -i database/verification/001_schema_metadata.sql -v DatabaseName=ManilaTMO SchemaStage=COMPLETE
dotnet run --project tools/ManilaTMO.DatabaseSetup --no-build -- validate-psgc
dotnet run --project tools/ManilaTMO.DatabaseSetup --no-build -- self-test
dotnet run --project tools/ManilaTMO.DatabaseSetup --no-build -- verify ManilaTMO
dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --catalog-deployed-sql
dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --catalog-expansion-deployed-sql
```

Inspect each exit immediately; stop on a failure. The setup `verify` checks the
pinned geography and supported active predefined account hash format, not password
knowledge/login. Catalog checks compare the reviewed values and exercise populated
grids without changing application rows. Later intentional catalog edits may cause
an exact-value check to fail; preserve and investigate them.

Schema acceptance checks ten tables, 107 columns, ten PKs, thirteen FKs, eleven
unique constraints, twenty-six CHECKs, eighteen defaults, indexes and trigger
definitions. Counts are observed, not required to remain at historical seed totals.
The all-module gate also independently checks report data and FK integrity.

## Fresh installation: ordered write steps, not executed in P7-B

**Separate approval required for the exact target and commands.** Do not paste the
whole sequence against the owner's existing databases. Example target below is
`ManilaTMO` in an approved fresh environment. Inspect it first; if it already exists,
stop for state review. Replace no data and do not assume it is empty.

Every command is a separate step. After each external command use
`if ($LASTEXITCODE -ne 0) { throw 'Setup stopped; inspect the failed step.' }`.
Successful earlier transactions remain committed if a later step fails.

1. Run the read-only preflight above. Apply the three P1-A entry scripts in order:

   ```powershell
   sqlcmd -S '.\SQLEXPRESS' -E -C -d master -l 5 -b -i database/001_create_database.sql -v DatabaseName=ManilaTMO AllowDatabaseChanges=ALLOW
   sqlcmd -S '.\SQLEXPRESS' -E -C -d master -l 5 -b -i database/002_create_schema.sql -v DatabaseName=ManilaTMO AllowDatabaseChanges=ALLOW
   sqlcmd -S '.\SQLEXPRESS' -E -C -d master -l 5 -b -i database/003_indexes_and_guards.sql -v DatabaseName=ManilaTMO AllowDatabaseChanges=ALLOW
   ```

   Run complete schema metadata verification before continuing. Database creation
   is separate from transactional schema/index work; no script resets drift.

2. Validate the pinned CSV, then import and seed in dependency order:

   ```powershell
   dotnet run --project tools/ManilaTMO.DatabaseSetup --no-build -- validate-psgc
   dotnet run --project tools/ManilaTMO.DatabaseSetup --no-build -- import-psgc ManilaTMO --execute
   sqlcmd -S '.\SQLEXPRESS' -E -C -d master -l 5 -b -i database/p1-b/010_seed_license_types.sql -v DatabaseName=ManilaTMO AllowDatabaseChanges=ALLOW
   sqlcmd -S '.\SQLEXPRESS' -E -C -d master -l 5 -b -i database/p1-b/020_seed_demonstration.sql -v DatabaseName=ManilaTMO AllowDatabaseChanges=ALLOW
   ```

   `database/p1-b/reference/psgc-2026-q3.csv` and its manifest are checked in.
   It supplies 42,010 barangays, including 897 Manila rows, from the pinned
   30 September 2026 PSA release. The original downloaded workbook's local
   `E:\Downloads` path is provenance, not an installation dependency. No live API
   or replacement geography is required. The fixture includes four license types,
   two drivers, two vehicles, two personnel, two enforcers, three fictional
   violations and DEMO-T001 with two charges. It is insertion-only and refuses
   conflicting existing values.

3. Provision the two predefined accounts in the owner's interactive terminal:

   ```powershell
   dotnet run --project tools/ManilaTMO.DatabaseSetup --no-build -- provision ManilaTMO --execute
   ```

   DEMO-P001 maps to `demo.encoder01`; DEMO-P002 to `demo.encoder02`. Each missing
   account requires a privately entered, confirmed 15-128 character passphrase.
   No echo, redirected stdin, password argument/file or transcript is supported.
   Escape cancels before account changes. Compatible existing accounts are retained;
   collisions/inactive accounts are not reset. Stored PBKDF2-SHA256 v1 uses 600,000
   iterations, a random 16-byte salt and 32-byte key; do not copy hash values into
   documentation. No in-app provisioning or general password-reset tool exists.

4. Verify the original baseline **before** catalog retirement or UI edits:

   ```powershell
   sqlcmd -S '.\SQLEXPRESS' -E -C -d master -l 5 -b -i database/p1-b/030_verify.sql -v DatabaseName=ManilaTMO
   dotnet run --project tools/ManilaTMO.DatabaseSetup --no-build -- verify ManilaTMO
   ```

   The original total is 42,030 rows after accounts. `030_verify.sql` compares exact
   seed values and runs constraint checks. It is not the acceptance definition for
   an evolved owner database: driver edits and demo retirement legitimately diverge.

5. Reproduce the separately reviewed P3.5 catalog state in its documented order:

   ```powershell
   sqlcmd -S '.\SQLEXPRESS' -E -C -b -l 5 -t 120 -i database/p3-5/010_import.sql -v DatabaseName=ManilaTMO ImportMode=APPLY ExecutionApproval=APPLICATION_IMPORT_APPROVED
   sqlcmd -S '.\SQLEXPRESS' -E -C -b -l 5 -t 120 -i database/p3-5/020_retire_demonstrations.sql -v DatabaseName=ManilaTMO ImportMode=APPLY ExecutionApproval=DEMO_REMOVAL_APPROVED
   sqlcmd -S '.\SQLEXPRESS' -E -C -b -l 5 -t 120 -i database/p3-5/030_expand_catalog.sql -v DatabaseName=ManilaTMO ImportMode=APPLY ExecutionApproval=APPLICATION_EXPANSION_APPROVED
   ```

   Tokens are technical guards, not permission. These steps import five plus
   forty-seven reviewed references and deactivate the three original demo
   definitions, retaining their ticket snapshots. See the checked-in approved JSON
   and SQL in [P3.5 documentation](../database/p3-5/README.md). They are coursework
   references, not certified current Manila ordinance rates. No PDF extraction or
   new source acquisition is necessary to reproduce the approved dataset.

6. Run complete metadata, setup `verify`, both deployed-catalog checks and the full
   rebuilding gate. After approved setup, the owner starts the application, signs
   in privately, confirms Main navigation and views a saved ticket/report. Record
   this manual result separately; a valid hash format is not proof of login.

## Rerun and recovery limitations

Matching imports retain exact rows; conflicts fail. P3.5 retirement changes the
original demo active flags, so an original P1-B seed rerun may now reject that state.
Do not reorder the sequence or reactivate demos merely to satisfy a seed check.
Rerun safety demonstrated in a historical phase is not permission to run it now.

`database/p1-b/Invoke-ApprovedSetup.ps1` is a historical helper that writes to
**both** the verification database and the application database. It is not the
single-target fresh-install procedure above. `Test-SeedRerun.ps1`, scratch behavior
suites and catalog VALIDATE modes also perform writes, even when rolled back.
P4/P5 durable test packages have consumed approvals and are not demo seed scripts.

The repository does not contain a deterministic import of every later owner
record, current account secret, or current runtime photograph. Do not invent these
missing records. Preserve them with the paired-backup procedure. Do not reset
identities, delete rows, disable constraints or overwrite files to force success.

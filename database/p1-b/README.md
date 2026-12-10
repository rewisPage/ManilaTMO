# P1-B reference data and fictional demonstration setup

**Execution and verification completed on 17 November 2026 with 42,030 rows per
database at that checkpoint; matching reruns preserved every stored value and
both accounts. Current counts and edited values differ.** Run setup commands from the repository root. The WinForms startup probe connects to `ManilaTMO`.

For new operations use the [P7-B setup guide](../../docs/DATABASE_SETUP_GUIDE.md).
Do not rerun this historical two-target setup against evolved owner data: the
original exact-value seed verification can reject later driver edits and P3.5
retirement of demo violations. The helper writes to both databases; flags and old
approval text do not authorize a new run. Current read-only verification and
unexecuted setup/backup/restore limits are in
[P7_B_VERIFICATION.md](../../docs/P7_B_VERIFICATION.md).

## Release and provenance

Source: Philippine Statistics Authority (PSA),
[PSGC release index](https://psa.gov.ph/classification/psgc),
[30 September 2026 workbook](https://psa.gov.ph/system/files/scd/PSGC-3Q-2026-Publication-Datafile.xlsx).
The owner's downloaded workbook was supplied on 17 November 2026 at
`E:\Downloads\PSGC-3Q-2026-Publication-Datafile.xlsx`. Automated downloads failed
(TLS errors, then HTTP 403); the supplied file resolved that acquisition blocker.
We did not obtain an independent server-side checksum. Its metadata, levels and
regional totals were checked against the published release and workbook summary.

- Workbook SHA-256: `8aad47f84e4f6317dc4222b9fe35d36b5d71f2b74ad8f0c7622289c131dc9a59`.
- Normalized CSV SHA-256: `ab4c7fba62d365f7ccaf6bfde17223d929a95532ab0d94d7e5f587a5dab06877`.
- 42,010 distinct barangays, 18 regions, 82 provinces, 149 cities and 1,493 municipalities.
- 897 Manila barangays resolve to `CityMunicipalityCode='1380600000'`.
- `reference/manifest.json` records source, version, acquisition and both checksums.
  `reference/psgc-2026-q3.csv` is tracked, UTF-8 with LF endings pinned by `.gitattributes`.
  SQL stores `PSA PSGC 2026-Q3 (2026-09-30)` in every geographic row's `SourceVersion`.
  Attribution to PSA is retained; fictional records are not PSA content.

The converter reads **PSGC columns B/C/E** (10-digit code/name/level). It restores
leading zeroes for numeric Excel codes, trims outer name whitespace, and resolves
parents from actual level rows. All 14 Manila `SubMun` districts map to the City
of Manila, without adding district rows/tables. Where no `Prov` parent exists,
both province fields are NULL: this includes NCR, independent city codes and
special groupings. The Isabela and BARMM Special Geographic Area grouping labels
are not provinces. No province is invented from row order or a code prefix alone.

The workbook's **Prov Sum sheet still says 30 June 2020** and has obsolete totals;
it is excluded. All 18 barangay totals are cross-checked against the current
National Summary. Published name annotations, including `City of Lucenaa/`, are
retained rather than silently corrected. No streets, postal codes or population
figures are imported as PSGC fields. A future release needs a reviewed converter,
new checksums and a separately approved migration; this is not an automatic updater.

## Prepared records

| Table | Expected rows in a previously empty database |
|---|---:|
| GeographicLocations | 42,010 |
| LicenseTypes | 4 |
| Drivers | 2 |
| Vehicles | 2 |
| Violations | 3 |
| AgencyPersonnel | 2 |
| TrafficEnforcers | 2 |
| Tickets | 1 |
| TicketViolations | 2 |
| UserAccounts | 2 |
| **Total** | **42,030** |

License IDs 1–4 are Professional, Non-Professional, Student Permit and Conductor's
License. This setup mapping is explicit; later application code should not infer
vehicle authorization from these IDs. Fictional regular licenses `Z00-00-000001`
and `Z00-00-000002` follow the approved `A00-00-000000` adaptation, which differs
from the professor's 12-numeric-character requirement. No Student/Conductor
identifier mask is invented.

All people have surname `Demo`; plates, personnel, enforcer, violation and ticket
identifiers use `DEMO-` prefixes. Streets and vehicle makes are explicitly fictional;
contact emails use reserved `example.invalid` and phone fields remain NULL.
Postal codes are sample residential values, not extracted from PSA. Residence
references use actual imported Manila and Caloocan barangays, chosen deterministically
by lowest barangay code. The whole geographic release supports nationwide residences.

`DEMO-T001` demonstrates a driver who differs from the registered owner and two
charges. Its immutable snapshots are **fictional** amounts 100.00 and 250.00,
total 350.00. The third catalog amount is 500.00. None is an official offense/fine
schedule. No photo, payment, deletion, authentication screen or CRUD flow is added.

## Safe setup behavior

- SQLCMD entry points allow only `ManilaTMO` or `ManilaTMO_P1A_Verification`, verify
  the complete existing P1-A schema, and require `AllowDatabaseChanges=ALLOW` for writes.
- The setup tool fixes the server to `.\SQLEXPRESS`, uses Windows authentication,
  and accepts the same two explicit database names. `--execute` is required for
  import/provisioning; it is not a substitute for the owner's separate approval.
- All operations are insertion-only. Matching rows are retained; conflicting
  rows cause failure. No UPDATE/DELETE/TRUNCATE/reset or constraint disabling is used.
  String conflict checks compare binary values, including case and trailing bytes.
- Import validates the pinned file before connecting, stages it in a session-local
  temporary table, inserts missing rows in one serializable transaction, and compares
  every stored geographic field before committing. Extra or conflicting geography
  prevents import; importing another release cannot silently overwrite existing rows.
- Each seed entry point is transactional. Identity and creation timestamps are
  supplied by SQL defaults; later edits/deactivation under a seed key cause rerun
  rejection. Import, seed and account provisioning are separate transactions. A
  later failure does not erase successful earlier steps; fix the cause, then rerun.
- `fixtures/` and `import_geography.sql` are internal includes/batches, not independent
  entry points. No eleventh persistent table or migration service is introduced.

## Password provisioning contract

Only these predefined accounts can be provisioned:

| Personnel | Username |
|---|---|
| DEMO-P001 | demo.encoder01 |
| DEMO-P002 | demo.encoder02 |

Use the console locally after execution approval. Each missing account prompts
twice for a 15–128 character passphrase with no echo. Password arguments, files
and redirected stdin are refused. Escape cancels before account changes. Both
missing accounts are inserted in one transaction only after all prompts succeed.
No passwords or hashes are printed, checked into source, or written to log files.
Existing compatible accounts are kept without a password reset. A collision,
inactive account or unsupported hash requires review, not automatic repair.

The stored format is `PBKDF2-SHA256$v1$600000$<base64 salt>$<base64 key>`:
PBKDF2-HMAC-SHA256, 600,000 iterations, a fresh 16-byte cryptographic salt and
a 32-byte derived key. It uses the .NET
[static PBKDF2 API](https://learn.microsoft.com/en-us/dotnet/api/system.security.cryptography.rfc2898derivebytes.pbkdf2?view=net-8.0),
`RandomNumberGenerator` and constant-time comparison. This versioned format fits
`NVARCHAR(255)`; it is not ASP.NET Identity's format. Later authorized authentication
work must support this documented format. The setup-only verifier tests hashing;
it does not add login/session functionality or prove a user knows a stored password.

## Offline commands (no database mutation)

```powershell
dotnet restore ManilaTMO.sln --locked-mode
dotnet build ManilaTMO.sln -c Debug --no-restore
dotnet run --project tools/ManilaTMO.DatabaseSetup --no-build -- validate-psgc
dotnet run --project tools/ManilaTMO.DatabaseSetup --no-build -- self-test
pwsh -NoProfile -ExecutionPolicy Bypass -File database/verification/Test-SqlSyntax.ps1
pwsh -NoProfile -ExecutionPolicy Bypass -File database/verification/Test-SchemaDictionary.ps1
```

Reproduce the checked-in CSV using Python 3's standard library (no Excel install,
openpyxl or network access required):

```powershell
python database/p1-b/prepare_psgc.py 'E:\Downloads\PSGC-3Q-2026-Publication-Datafile.xlsx' --output tmp/p1-b/reproduced
python database/p1-b/test_prepare_psgc.py 'E:\Downloads\PSGC-3Q-2026-Publication-Datafile.xlsx'
```

The workbook path is a local provenance record, not a runtime dependency. The
checked-in CSV is sufficient for approved import. `--output` can keep regeneration
outside tracked files. A different source checksum stops preparation for review.

## Execution sequence — approved on 17 November 2026

First use the existing scratch database, review results, then repeat only for
the explicitly approved application database. Recheck read-only metadata before
starting. Every command below must exit 0; stop immediately on any failure.
Both targets have completed import, reference/demo seeds, local account entry and
acceptance. The following helper documents the approved setup sequence; **no
additional local password entry is required now**. On a matching rerun it retains
all existing rows/accounts. It stops on any failed command.

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File database/p1-b/Invoke-ApprovedSetup.ps1 -AllowDatabaseChanges ALLOW
```

Use the installed Windows PowerShell executable above. `pwsh` is available only
through the agent's bundled runtime on this machine and is not on the owner's
normal PATH. Windows PowerShell **5.1.19041.6456** successfully parsed this helper;
no PowerShell 7 installation is needed for the interactive setup.

The helper inherits the terminal directly for password prompts. Its ignored
`tmp/p1-b/interactive-*` output contains only step labels/exit codes and non-secret
SQL reports. It never captures a terminal transcript or password input. Each new
account requires confirmation of a 15–128 character passphrase. A matching existing
account needs no input and is retained. The equivalent individual steps are:

```powershell
$p1bDatabase = 'ManilaTMO_P1A_Verification'
sqlcmd -S '.\SQLEXPRESS' -E -C -d master -l 5 -b -i database/verification/001_schema_metadata.sql -v DatabaseName=$p1bDatabase SchemaStage=COMPLETE
dotnet run --project tools/ManilaTMO.DatabaseSetup --no-build -- import-psgc $p1bDatabase --execute
sqlcmd -S '.\SQLEXPRESS' -E -C -d master -l 5 -b -i database/p1-b/010_seed_license_types.sql -v DatabaseName=$p1bDatabase AllowDatabaseChanges=ALLOW
sqlcmd -S '.\SQLEXPRESS' -E -C -d master -l 5 -b -i database/p1-b/020_seed_demonstration.sql -v DatabaseName=$p1bDatabase AllowDatabaseChanges=ALLOW
# Owner enters both passphrases locally; never send them in chat.
dotnet run --project tools/ManilaTMO.DatabaseSetup --no-build -- provision $p1bDatabase --execute
sqlcmd -S '.\SQLEXPRESS' -E -C -d master -l 5 -b -i database/p1-b/030_verify.sql -v DatabaseName=$p1bDatabase
dotnet run --project tools/ManilaTMO.DatabaseSetup --no-build -- verify $p1bDatabase
```

`020` also ensures the four license rows, so a previously interrupted `010` can
be completed without restarting P1-A. For SSMS, enable SQLCMD mode, set the
working/include paths to the repository root (or use absolute `:r` paths), and
provide the same variables. The bulk import and password prompts use the CLI.

After successful execution, repeat import, both seed entry points and provisioning
with the same gates to test idempotence. The importer/provisioner must report zero
new rows on rerun; expected counts remain unchanged. `030_verify.sql` checks exact
seed values, two charges, account mappings, complete schema, and DBCC integrity;
the CLI compares all 42,010 geographic rows field-by-field and validates hash format.
Unexpected extra application records are reported in total counts and preserved.
Record actual first-run and rerun results in `docs/P1_B_VERIFICATION.md`.

The following dedicated rerun check was executed successfully for each target.
It first requires complete geography/accounts, then reruns the insertion-only
steps and compares counts and ordered SHA-256 fingerprints of all stored columns.
Fingerprints and account hashes remain in memory and are never logged. Both targets
passed with zero new geographic/account rows and unchanged IDs, timestamps and hashes.

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File database/p1-b/Test-SeedRerun.ps1 -DatabaseName ManilaTMO_P1A_Verification -AllowDatabaseChanges ALLOW
powershell.exe -NoProfile -ExecutionPolicy Bypass -File database/p1-b/Test-SeedRerun.ps1 -DatabaseName ManilaTMO -AllowDatabaseChanges ALLOW
```

Do not rerun the P1-A empty-scratch behavioral harness after seeding: its empty
database precondition no longer holds. Do not clear data to make a test pass.
See [final P1 verification](../../docs/P1_VERIFICATION.md) for the application integration results.

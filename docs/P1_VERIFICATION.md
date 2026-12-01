# P1 final verification, 20 November 2026

| Phase | Acceptance evidence | Result |
|---|---|---|
| P1-A | Ten tables, 13 foreign keys, 85 rollback cases at deployment. Complete schema checked again on both targets today. [Schema report](P1_A_VERIFICATION.md) | Passed |
| P1-B | Both targets contain 42,030 rows, including 42,010 barangays (897 Manila), two personnel accounts and a two-charge fictional ticket totaling 350.00. All geographic fields, seed values, account format and DBCC constraints passed again today. [Seed report](P1_B_VERIFICATION.md) | Passed |
| P1-C | The default settings provider loaded the built configuration, a live connection returned ManilaTMO from DB_NAME(), and the production connection service and SQL probe succeeded. Retry, unavailable endpoint, cancellation and form disposal checks passed. | Passed |

## Configuration and reproduction

Startup uses Windows authentication on local SQL Express, database ManilaTMO,
encryption with trust for the local certificate, and a five-second connection
timeout. Retry reloads appsettings.json beside the executable. Use a Windows
account with access to the provisioned database. For a fresh installation, follow
the [schema setup](../database/README.md), then the [reference data and account setup](../database/p1-b/README.md).

Run the following from the repository root. These commands ran successfully on
20 November. The full build had zero errors and four existing CS8600 warnings
in ConnectionCheckForm.Designer.cs. The smoke harness passed 15/15.

```powershell
dotnet build ManilaTMO.sln --no-restore --no-incremental -c Debug
dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --sql --sql-failure
sqlcmd -S '.\SQLEXPRESS' -E -C -b -i database/verification/003_seeded_scratch_behavior.sql -v AllowDatabaseChanges=ALLOW
foreach ($db in 'ManilaTMO_P1A_Verification','ManilaTMO') {
    sqlcmd -S '.\SQLEXPRESS' -E -C -b -i database/p1-b/030_verify.sql -v DatabaseName=$db
    if ($LASTEXITCODE) { throw "SQL verification failed for $db" }
    dotnet run --project tools/ManilaTMO.DatabaseSetup --no-build -- verify $db
    if ($LASTEXITCODE) { throw "Seed verification failed for $db" }
}
```

The scratch script passed four independent transactions. SQL Server rejected a
duplicate charge, a missing driver reference and an outside-Manila incident.
The fourth case confirmed that a soft-deleted ticket still referenced its
deactivated violation and retained its original name and fine after a catalog
edit. Each case inserted its own fixtures, rolled back and checked for residue.
Scratch identity counters may advance. The application database received only reads.

For SSMS, connect to local SQL Express with Windows authentication, select
Query → SQLCMD Mode, and open a new query. Run the following with the working
directory set to the repository root (the SQL scripts also use root-relative includes).

```sql
:setvar DatabaseName "ManilaTMO"
:r database/p1-b/030_verify.sql
```

Repeat with ManilaTMO_P1A_Verification. In a separate scratch query use
`:setvar AllowDatabaseChanges "ALLOW"` and `:r database/verification/003_seeded_scratch_behavior.sql`.
The four PASS messages and final SQL acceptance output identify successful runs.
The CLI commands above were exercised directly. Interactive SSMS, visual layout
and mouse interaction were outside this run. Smoke artifacts are under
`tmp/smoke-tests/6d33861a94ed4511a32d0fb863cc318b/`.

The next planned phase, P2, covers predefined personnel login and session handling.
It requires separate approval. The verified integration was published on [branch P1-C](https://github.com/rewisPage/ManilaTMO/tree/P1-C) in commit `fc53feb`.

# P4-A isolated commit/concurrency execution - completed

3 December 2026 (Asia/Manila). **Owner approved execution; 11/11 checks passed.**

The original execution contract below is retained. First setup failed with SQL
51011 because the shared verifier still restricted the target to the original two
databases. Schema creation rolled back; inspection confirmed zero user objects.
Corrected only the isolated copies/test adapter and resumed using:

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File tools/Test-TicketCommit.ps1 -ExecuteApproved -ResumeEmptyApproved
```

The recovery flag requires an existing exact-name database with the expected
collation and zero user objects; it never deletes objects or resets rows. This
recovery succeeded under the same approved execution scope. The isolated schema
passed the complete unchanged contract; all 11 tests passed. See
[P4_A_VERIFICATION.md](P4_A_VERIFICATION.md) for commands, failure, diagnostics and
evidence. The retained database contains seven tickets/fourteen charges, zero
incomplete tickets and eleven fictional fixture accounts. Both original databases
are unchanged. No cleanup or publication was performed.

P4-A implementation and the rollback-only scratch tests are approved. The accepted
P4-A plan explicitly reserves actual committed-fixture/concurrent SQL testing for
a separate execution approval. The owner granted that approval and this package
has now been executed. Planning-stage statements below describe its original review.

## Exact proposed action

From the repository root, after approval:

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File tools/Test-TicketCommit.ps1 -ExecuteApproved
```

The script will:

1. Prepare copies of the existing schema/index scripts and metadata verifier under
   `tmp/p4-a/isolated-package/`, changing only their target allowlist to
   `ManilaTMO_P4A_CommitVerification`. Original scripts remain unchanged.
2. Connect to local `.\SQLEXPRESS` with Windows authentication, verify database
   visibility, and **refuse if that exact target already exists**. It cannot accept
   an arbitrary database name and will not replace/reset either existing database.
3. Create this one isolated database with the existing collation and exact ten-table
   schema/constraints/guards. No extra application table or schema redesign.
4. Copy only four LicenseTypes rows and two geographical reference rows from the
   application into the new database (one Manila, one outside Manila). No application
   account, password hash, driver, vehicle, ticket or catalog data is copied.
5. Run the compiled `--tickets-commit-sql --allow-isolated-writes` mode. It checks
   DB_NAME and the complete schema, then inserts new fictional fixture rows into
   this isolated database. Its synthetic account strings cannot authenticate.
6. Compare all values in both original databases before and after test execution.
   Those databases are read-only throughout. Credential values are not printed.
7. Retain the isolated database and its test rows, including on failure, for review.
   **No DROP, hard-delete cleanup, identity reset or existing-data overwrite.**
   Any later disposal requires a separate explicit instruction.

## Prepared checks

- Real production COMMIT, followed by a fresh-connection read: one header/two
  snapshots and total, with correct encoder and separate timestamps.
- Production rollback after the first charge, checked using another connection.
- Two simultaneous submissions of the same number: one successful complete save,
  one conflict, and one persisted header.
- A committed fixture deactivation before save causes rejection.
- Concurrent attempts to deactivate the selected vehicle, violation and account
  must time out while the save holds their locks; the save can then finish.
- Reconciliation while an uncommitted header is locked must remain unresolved,
  then find the complete ticket after commit; never misreport absence.
- Simulated lost acknowledgement *after an actual commit*: uncertain result,
  blocked retry and fresh SQL reconciliation. This is deterministic fault injection,
  not a claim of an actual network outage.
- A real two-connection deadlock with ticket transaction priority LOW: SQL aborts
  the victim transaction, no ticket remains, safe technical-failure result.
- Original application/scratch data fingerprints remain identical.

Run artifacts go under `tmp/p4-a/<run-id>/`. The full regression gate never calls
this mode. The script refuses to rerun setup against an existing isolated database;
any follow-up testing against retained fixtures must first be reviewed.

## What has actually been checked

- Default `Test-TicketCommit.ps1` (without ExecuteApproved) exited 0: prepare only;
  no SQL connection. Generated SQL and SHA-256 manifest are ready for local review.
- Windows PowerShell parser: passed.
- Microsoft TSql140Parser: all three generated SQL files passed offline syntax
  after include expansion. This is not deployment, permission or execution proof.
- The isolated C# suite compiled in the final full build (22 existing warnings,
  zero errors). The suite itself has not run.
- `--tickets-commit-sql` without its explicit execution flag correctly exited 1
  before database access. The equivalent scratch missing-flag check also exited 1.
- Read-only SQL DB_ID check confirmed the proposed database is absent.

The approved execution is complete. The owner subsequently deferred committing
until all P4 subphases are finished and requested [P4-B planning](P4_B_PLAN.md).
That request authorizes planning only. P4-B implementation, P4-C, Git publication
and deletion of the retained isolated database are not authorized by this execution.

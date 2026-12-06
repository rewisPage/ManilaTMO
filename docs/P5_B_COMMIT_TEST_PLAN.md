# P5-B isolated durable execution package

Prepared and executed **5 December 2026 (Asia/Manila)** under the owner's explicit
package approval after reported form review. **Complete; approval consumed.**
Do not automatically repeat the fixture-creating package or its continuation.
Prior P4 approvals were not used. The original package contract below is retained.

## Execution outcome

The original command ran once and stopped at a test-helper failure: **5/7**.
P4's extra read-only image probe rejected P5-B's temporary root after JPEG commit
and separate-process recovery had already succeeded. Added a guarded P5-B probe;
both retained image probes passed. The full regression gate then passed **31/31**
(24 existing warnings, zero errors; P5-B service/photo 22/22, UI 12/12, SQL 5/5).

`tools/Resume-TicketUpdateCommit.ps1 -ExecuteApproved` completed only the two
remaining operations on the exact retained ticket: **4/4** including preconditions
and preservation. It created no SQL rows and added only the final approved PNG.
No fresh-fixture rerun occurred. Original and continuation all-column preservation
checks passed; final SELECT-only enumeration found the expected 13 fixture rows.
The original delta assertion was not reached, so no single-run 9/9 pass is claimed.

Ticket 18 (`P5B-E9869ADF4FFF47F38F92B0B55AFE6A3C`) retains encoder 14, two
charges totaling PHP 69.12 and a NULL photo association. Three finalized photos
and two source images remain; temporary marker folders are empty. Application/
scratch data and both existing application photos are preserved.
See [P5_B_VERIFICATION.md](P5_B_VERIFICATION.md) for commands, failure diagnosis,
artifact paths and limitations. Owner form review is recorded as reported,
not an independently observed IDE round trip. No P5-C or Git publication.

## Command and target

The wrapper `tools/Test-TicketUpdateCommit.ps1` defaults to preparation-only
output and exits without connecting to SQL. Only after separate approval:

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File tools/Test-TicketUpdateCommit.ps1 -ExecuteApproved
```

That switch rebuilds and invokes
`--ticket-update-commit-sql --allow-isolated-writes`. Neither the general regression
gate nor a rollback mode invokes this durable mode.

Target is hard-coded to local `.\SQLEXPRESS`, existing database
**ManilaTMO_P4A_CommitVerification**. It must already exist and pass the COMPLETE
schema/guard verifier. This package adds its own new fixtures; it never edits
retained P4 fixtures. No database creation/reset, schema change, reseed, old-row
deletion or prior-media cleanup is included. Application `ManilaTMO` and scratch
`ManilaTMO_P1A_Verification` remain SELECT-only.

## Exact changes on success

One new set adds ten dependencies: two AgencyPersonnel, two UserAccounts with
deliberately unusable password hashes, two Drivers, one Vehicle, one TrafficEnforcer
and two Violations. One new ticket with two recorded charges is created and edited
by the second account. Its original encoder remains the first account.

| Table | New retained rows |
|---|---:|
| AgencyPersonnel | 2 |
| UserAccounts | 2 |
| Drivers | 2 |
| Vehicles | 1 |
| TrafficEnforcers | 1 |
| Violations | 2 |
| Tickets | 1 |
| TicketViolations | 2 |

The final retained delta is **13 rows**. Only the new ticket and its new charge
rows are edited. Deliberate removal/re-addition replaces one fixture charge row;
the net final charge count remains two. Rolled-back attempts may advance identity
counters. Every pre-existing row is protected by all-column fingerprints and
captured maximum keys; final per-table deltas are checked.

Seven operation groups plus two preservation/count checks are prepared:

1. Commit one new two-charge PNG ticket through the existing P4 create service.
2. Commit remarks and a deliberate charge re-add using the second account;
   preserve original encoding metadata and the retained charge row.
3. Use two real connections with a bounded lock barrier. The first writer commits;
   the second waits and rejects its stale original state.
4. Inject failure after charge removal in a real transaction; verify full original
   header/charge restoration through a fresh connection.
5. Commit a JPEG replacement with injected promotion failure. A separate process
   loads the committed ticket and recovers its matching update marker.
6. Commit a PNG replacement, then inject lost acknowledgement after COMMIT.
   Repeat Save remains blocked. A separate process recovers its photo, then the
   original service reconciles the matching committed state.
7. Commit removal of the association. Retain all three finalized images and both
   charges, totaling PHP 69.12.

No physical network interruption or operating-system crash is caused. These are
controlled faults around real commits plus genuine separate-process recovery;
they do not prove every external failure mode.

## File ownership and retention

Use a new ignored `tmp/p5-b/<run-id>/` directory. Successful execution retains
**two generated source images** (PNG/JPEG) and **three finalized photos** (two PNG,
one JPEG). Production LocalAppData photos are never used. Superseded and removed
images stay on disk. Each attempt has its own staging/marker/lease paths;
successful promotion removes only its resolved marker and closes its lease.
Assert zero remaining `.staging`, `.pending` and `.updates` files after success.
Failures retain evidence.

Other artifacts are Windows-authentication settings without a password, retained
ticket JSON, test results and optional logs. Child recovery accepts settings/photo
paths confined under this repository's `tmp/p5-b`, checks the exact isolated SQL
target and editing account, and promotes only a validated matching attempt.
An additional finalized-photo child probe only reads/decodes the image.
No recursive cleanup is included.

Stop on the first failed operation group and record preservation results. Do not
automatically rerun a partial package; another run creates another fixture set
and requires a new instruction. Leave created rows/files available for review.

## Original preparation evidence and approval contract

The package compiled in the final full build. Running its wrapper **without**
ExecuteApproved returned exit 0 and preparation-only scope. Calling its mode
without `--allow-isolated-writes` returned expected exit 1 before SQL. These are
guard/preparation checks, not durable test passes. No durable fixture was created.

Approval must explicitly cover this once-only 13-row package, fixture-only charge
replacement/rollback operations and retention of all five generated image files.
It would not authorize publication, changes to existing owner/P4 fixtures, or P5-C.

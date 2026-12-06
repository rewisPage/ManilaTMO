# P5-C isolated durable verification package

Prepared **5 December 2026 (Asia/Manila)**; separately approved and executed
**6 December 2026** after the owner reported reviewing the forms/delete function.
**8/8 passed in one run; approval consumed.** No prior P4/P5-B approval was reused.
The original scope below is retained; pending-approval language is historical.

## Completed execution

`powershell.exe -NoProfile -ExecutionPolicy Bypass -File tools/Test-TicketDeleteCommit.ps1 -ExecuteApproved`
ran once, exit 0. Its incremental build had zero warnings/errors; the preceding
full package build had 24 existing warnings and zero errors.
Both race orders observed an actual SQL lock wait through sys.dm_exec_requests
on distinct connection IDs. Rollback, lost acknowledgement after real COMMIT,
blocked repeat, fresh read reconciliation and separate-process read-only receipt
verification all passed. All original ten-table values and 847 pre-existing image/
media entries were preserved. Exact per-table delta: **19 new retained rows**.

Tickets **19, 20 and 21** are soft-deleted with original encoder **16** and
deleting personnel **17**. Each retains two charges totaling **PHP 69.12**.
Tickets 19/20 retain their PNG/JPEG associations and files; ticket 21 has no photo.
Both source images also remain; pending/staging/update folders contain no files.
The only deliberate non-deletion edit was ticket 19's remarks/UpdatedAt in the
edit-first race, followed by fresh review/password confirmation.

Evidence: `tmp/p5-c/f9430fc44acd4279b89dff1eee1ae17b/` and
`tmp/p5-c/durable-execution-20261206.log`. Full command/results and final regression
are in [P5_C_VERIFICATION.md](P5_C_VERIFICATION.md).

The wrapper defaults to scope-only/no SQL. The durable mode requires the exact
approval flag and creates `tmp/p5-c/durable-20261206.started` with CreateNew;
the wrapper also checks it before rebuilding. Preserve this marker and all
fixtures/evidence. **Do not rerun the completed package or remove its guard.**

## Target and changes proposed for approval

Use only the existing local `.\SQLEXPRESS / ManilaTMO_P4A_CommitVerification`
database after read-only identity/schema verification. Do not create/reset/reseed
it, alter its schema, modify a previous fixture or touch owner application tickets.
Application `ManilaTMO` and scratch `ManilaTMO_P1A_Verification` stay SELECT-only.

Create exactly one new fixture set:

| Table | New retained rows |
|---|---:|
| AgencyPersonnel | 2 |
| UserAccounts | 2 |
| Drivers | 2 |
| Vehicles | 1 |
| TrafficEnforcers | 1 |
| Violations | 2 |
| Tickets | 3 |
| TicketViolations | 6 |

The final retained delta is **19 rows**. One account encodes and the other deletes.
Create random test passwords only in process memory, hash with the existing
provisioning implementation, never print/store plaintext, and clear buffers.
The two retained fixture hashes are unrelated to real accounts. No account
provisioning/password modification outside these newly created fixtures.

Create two generated source images (PNG/JPEG) and two finalized photo copies
under a unique ignored `tmp/p5-c/<run-id>/` root. Tickets 1/2 reference these
photos; ticket 3 has no photo. Retain all four images and photo associations after
soft deletion. No photo replacement, filesystem deletion or cleanup is included.
Final state is three retained soft-deleted tickets, six unchanged charge rows and
the ten new dependencies. No ticket/charge row is physically deleted.

## Required operations and assertions

1. Through the P4 create repository/service, commit three distinct physical
   ticket numbers with two charges each. Read back full state and generated photo
   bytes; confirm original encoder differs from the deleting actor.
2. Ticket 1: two real SQL connections and a bounded barrier. Hold the P5-B edit
   transaction before commit; start the already-reviewed/password-confirmed
   deletion while the edit is held. Prove it waits, release the edit to commit,
   then require stale-delete rejection and exact edited state preservation.
   Reload/review ticket 1 and reverify password for its explicit soft deletion.
3. Ticket 2: hold deletion before commit, start a stale P5-B edit on another
   connection, prove it waits, then release deletion and require the edit to
   reject without changing any stored value. A second deletion attempt by the
   other fixture actor must preserve the first timestamp/actor.
4. Ticket 3: first inject failure after deletion metadata is written but before
   commit; fresh-connection read must prove complete rollback. Then use a fresh
   password confirmation, commit, and inject acknowledgement loss after the real
   COMMIT. Require Uncertain and blocked repeat submission. Check Result through
   a new connection must confirm the stored receipt; a separate read-only process
   must independently confirm the same full header/charges/deletion metadata.
   Never send passwords to a child process or command line.
5. Assert all three ticket numbers remain reserved, ordinary search/details
   exclude the tickets, all charge row identities/names/fines and encoding
   metadata/UpdatedAt/photo paths remain exact except the deliberately edited
   field of ticket 1. Each ticket total remains the sum of its original charges.
6. Recount per-table deltas, fingerprint all pre-existing rows in all ten tables
   of all three databases and compare all pre-existing photo bytes. Require zero
   pending photo files for the newly created photographs.

Use controlled faults around real transactions and bounded lock timeouts. No
physical network interruption, server shutdown or power-loss experiment.
Stop after the first failed operation group, record preservation checks, and
retain evidence. Do not rerun a partial package or create another fixture set
automatically. A proposed continuation must stay within the approved fixture
scope and be reviewed against the actual stopped state.

## Original execution and reporting boundary

At preparation time no executable durable mode or wrapper existed. Following
the 6 December approval, the guarded package was implemented, compiled and executed
once as recorded above. The original requirement was to default to scope-only
output with no SQL and require an explicit ExecuteApproved switch. Its mode must
check the exact isolated target and approval flag before any mutation. The general
regression gate must never call it.

Record the command, build warnings/errors, individual results, retained IDs,
metadata/counts, file hashes and artifact directory in
[P5_C_VERIFICATION.md](P5_C_VERIFICATION.md). Do not claim these real committed/
cross-connection/separate-process checks passed based on rollback tests or doubles.
Preserve all P5-A/P5-B/P5-C files uncommitted and unpushed; no P5-D/P6 progression.

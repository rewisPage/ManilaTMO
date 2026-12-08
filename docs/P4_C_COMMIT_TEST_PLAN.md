# P4-C isolated durable photo execution package

Prepared **4 December 2026 (Asia/Manila)**. **Owner separately approved execution;
executed once on 4 December: 7/7 passed, exit 0.** Evidence:
`tmp/p4-c/050797a3b9d047bbb937f57f4aac6293/`. Exact 23 new SQL rows, four final
photos and two source images retained; no staging/pending files remain. All original
rows passed preservation checks. See P4_C_VERIFICATION for the execution record.
The preparation contract below is retained as approved; this approval is consumed
and does not authorize another fixture-producing run.

P4-C implementation approval covers bounded temporary files
and rollback-only scratch SQL tests. Earlier P4-A/P4-B durable approvals are consumed.

## Exact target and changes

`tools/Test-TicketPhotoCommit.ps1` defaults to preparation-only output, without a SQL
connection. The approved-execution switch rebuilds and invokes only
`--photos-commit-sql --allow-isolated-writes` in the smoke executable.

The execution target is hard-coded to local `.\SQLEXPRESS`, database
**ManilaTMO_P4A_CommitVerification**. It must already exist and pass the full
ten-table schema/guard verifier. No database creation, schema change, reset, reseed,
update/delete of old rows, or cleanup of prior fixtures occurs. Application
`ManilaTMO` and scratch `ManilaTMO_P1A_Verification` are read-only in this mode.

One fictional fixture set adds exactly eight dependency rows: one AgencyPersonnel,
one UserAccount with a deliberately unusable password hash, two Drivers, one
Vehicle, one TrafficEnforcer and two Violations. Five ticket attempts use that set:

| Case | Expected durable result |
|---|---|
| No photo | One header, two snapshots, NULL photo; no photo-folder access for this save. |
| JPEG | One header, two snapshots, generated `.jpg` path and original file bytes. |
| PNG | One header, two snapshots, generated `.png` path and original file bytes. |
| Promotion failure | SQL commits; injected file-promotion failure returns Success with Pending media; a fresh service reconciles and promotes without another insert. |
| Lost acknowledgement | SQL commits, then injected acknowledgement loss returns Uncertain; repeated Save is blocked; fresh-service reconciliation identifies and promotes the exact retained attempt. |

Successful execution adds **23 SQL rows total: eight dependencies, five Tickets
and ten TicketViolations**. Each ticket has two exact snapshots totaling PHP 69.12,
the original encoder, and unique generated physical fixture number. Every case
reconciles through a new production repository/service; a fresh connection verifies
exactly one complete stored ticket. Each finalized attachment is then read/decoded
in a separate smoke-test process using only the generated relative path and isolated
root. The child probe reads files, not SQL; fresh-connection SQL evidence is separate.

## Files, ownership and retention

One unique `tmp/p4-c/<run-id>/` directory contains exactly **two generated source
images** and **four final managed photographs** on a successful run (one JPEG,
three PNG). The managed root is its `photos/` child; production LocalAppData storage
is not used. There are four unique staging/marker/lease paths over the run, one
attempt at a time; recovery can reopen the same lease path. Marker `.writing` files are
atomically renamed; leases close automatically. Finalization moves staging bytes
and removes only its own resolved marker. Successful completion asserts zero
remaining staging/marker/lease files. Failure/uncertainty evidence is retained.

Additional non-image artifacts are the isolated connection-settings JSON (Windows
authentication, no password), retained receipt JSON, results and optional diagnostic
logs. No screenshot or production image is copied. No recursive file deletion,
database cleanup or replacement of existing files is included. All new SQL fixture
rows, source images, final photographs and diagnostics remain for owner review.
Do not rerun automatically after a partial failure: another run creates another set.

Original-row fingerprints are checked for all ten isolated tables using captured
maximum keys, with exact per-table row deltas. Full application/scratch fingerprints
must remain identical. Identity allocations can advance and are never reseeded.
The isolated SQL tests use injected failures only on their new attempts.

## Review and execution

Inspect `PhotoSqlTests.cs`, `PhotoTests.cs`, and the script with this contract.
Seven groups are expected: five lifecycle cases, isolated preservation/counts, and
application/scratch preservation. They are **prepared expectations**, not passes.
The regression runner includes no SQL mutation mode.

After the owner separately approves this package:

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File tools/Test-TicketPhotoCommit.ps1 -ExecuteApproved
```

Record actual output and artifact directory in P4_C_VERIFICATION and P4_VERIFICATION,
then rerun the full regression gate. Actual Visual Studio Designer save/close/reopen
review of the five-tab form remains a separate owner check. Keep all work on
`codex/p4-a-ticket-recording`; do not stage/commit/push/merge or start P5.

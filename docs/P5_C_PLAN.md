# P5-C — Password-confirmed ticket soft deletion

Prepared **5 December 2026 (Asia/Manila)**. **Owner approved implementation:
"I approve implementing the P5-C plan."** This includes the specified password/
session/deletion policies and new-fixture rollback tests below. Historical
approval-pending wording is preserved as the approved contract, superseded by
this authorization. Durable execution remains separately gated. Preserve every
P5-A/P5-B/P5-C file uncommitted and unpushed. See
[P5_C_VERIFICATION.md](P5_C_VERIFICATION.md) for actual implementation results.

**6 December finalization:** owner reports reviewing forms/delete functionality
and explicitly approved the durable package. It passed 8/8 in one run; P5-C is
finalized with that evidence recorded in verification. Earlier separate-approval/
unverified statements below describe the original plan. Approval is consumed;
retain all fixtures/evidence and stop before P5-D.

## Authorization, requirements and checkpoint

The owner requested starting the P5-C implementation plan after accepting the
P5-B verification explanation. This supersedes the previous stop-before-P5-C
instruction for planning only. The uploaded brief separates planning from coding:
"Present the proposed password-confirmation, session binding, database update, and
testing design first." Then: **"STOP and wait for my approval before implementation."**
This document supplies that design. No P5-D, P6 or Git publication is authorized.

[Case_Study_7.pdf](Case_Study_7.pdf) remains the course authority.
[System_Planning_Analysis.md](System_Planning_Analysis.md) FR-030, BR-10, BR-14,
section 4.5 and AT-17/18 define the approved password-confirmed soft-deletion
adaptation [AG]. Retrying, exact session/snapshot binding and conflict handling
below are implementation decisions [DES], not additional course requirements.
FR-020/BR-01 preserve ticket-number uniqueness even for deleted tickets.
No new role, account-management screen, password scheme, schema/table/column,
restoration, hard deletion, photo purge, reporting or audit-log module is proposed.

Current branch: `codex/p5-a-ticket-retrieval`; HEAD:
`a5efa7e002ae41b588e83f9494b22b25f40392c6` (P4). All **203** files in
`tmp/p5-b/post-durable-source-manifest.json` match at planning entry. Existing
pending P5-A/P5-B implementation, owner Designers/resources/assets and evidence
must remain. Do not stage/reset/switch branches, commit, push or merge.

Read [P5_B_VERIFICATION.md](P5_B_VERIFICATION.md),
[P5_A_VERIFICATION.md](P5_A_VERIFICATION.md) and
[P2_A_VERIFICATION.md](P2_A_VERIFICATION.md) alongside this plan.
Latest actual full gate is **31/31**, 24 existing warnings/zero errors at
`tmp/regression-20261205-184612-777e5209/`. P5-B's initial durable run stopped
5/7; corrected probes and the same-fixture continuation passed (4/4). These are
separate results, not an uninterrupted 7/7 or 9/9. All prior durable approvals
are consumed; never rerun their fixture packages automatically.

## Existing contracts and proposed boundaries

- `Pbkdf2PasswordVerifier` accepts exactly `PBKDF2-SHA256$v1$600000$...`:
  600,000 iterations, SHA-256, canonical Base64, 16-byte salt, 32-byte key and
  constant-time comparison. Reuse this class unchanged; no rehash/provisioning.
- `AuthenticationService.LoginAsync` clears/replaces the session. Do not call
  it for confirmation. Reuse credential repository/verifier infrastructure in
  a separate re-verification path that cannot establish or replace a session.
- `SessionContext` identifies the exact session by object identity and orders
  commit admission against logout. Preserve its existing P4/P5-B semantics.
  It currently has no timed login expiry. Reject ended/replaced sessions; expire
  the proposed confirmation without adding a global login-expiry feature.
- `TicketEditSnapshot` already contains all persisted header values and ordered
  child identities/names/fines. Reuse its frozen full-state comparison rather than
  reconstructing an original state from grid text or UpdatedAt alone.
- P5-B locks the actor, then ticket header and child range before comparison.
  Use the same lock order to serialize delete versus edit.
- The schema already has IsDeleted, DeletedAt and DeletedByPersonnelID, a deletion
  metadata constraint, nonfiltered unique TicketNumber and NO ACTION relationships.
  Normal P5-A queries already exclude deleted rows; P4 detects reused numbers.
  No schema migration or existing query broadening is necessary.

## User interface and navigation

Add **Delete Selected** beside the existing ticket actions. It is disabled for
no selection, loading, a closed/invalid session or an operation already in flight.
Selection is captured by TicketID; later grid changes cannot retarget an operation.
Double-click remains View Details.

1. Load a fresh, immutable full ticket snapshot through the service.
2. Present an intention confirmation naming the ticket, driver, incident date,
   charge count/total and retained-history policy; default to Cancel.
3. Open Designer-compatible `PasswordConfirmDialog` with read-only ticket number
   and current account identity, a masked password box and **Verify and Delete**,
   Cancel and status controls. Explain that the ticket leaves normal searches,
   its records/photo remain stored, and the number cannot be reused.
4. Verify and delete as one service operation. Do not return a reusable
   "password confirmed" Boolean or password to the list/Main form.
5. After a confirmed commit/read-back, refresh applied filters and page bounds;
   clear stale selection and reload/clear an open detail view of that ticket.
   If deletion succeeds but refresh fails, report those outcomes separately.

Use normal .cs/.Designer.cs/.resx files, a SQL-free parameterless constructor,
standard layout/controls, labels, tab order, accessible names, error/status text
and minimum-size layout. Password MaxLength is 128, UseSystemPasswordChar is true;
no reveal toggle, autofill persistence or logged password. Cancel/Escape is the
safe default before submission; Enter submits only from the deliberate dialog
flow. No SQL or hash verification in control event handlers.

Main owns at most one deletion operation/dialog per ticket, independent of list
lifetime. Closing/hiding a list does not drop an unresolved delete. Prevent local
edit/delete overlap: if that ticket's existing editor is open, activate it and ask
the user to close it through its existing Save/Cancel rules before deletion.
Hidden busy/uncertain editors also block local deletion; do not discard drafts or
pending photo evidence. Opening an editor while that ticket's delete is busy or
unresolved is blocked. Other tickets and the P4 New Ticket draft remain usable.
Remote processes remain protected by database comparisons/locks.

Logout invalidates the service/dialog and closes protected windows. Ignore late
callbacks after closure/session replacement. A running SQL result never restores
a session or opens a window. A lost-acknowledgement dialog offers **Check Result**
and Hide, not another Delete. Keep its nonsecret evidence in the Main-owned
service until resolved or session/application termination.

## Password, confirmation and repeated-attempt policy

Proposed policy for approval:

- Re-read credentials for the captured session's **UserAccountID and PersonnelID**,
  not the original encoder or a user-entered account. Require both active flags
  and matching linkage. Add a session-keyed credential lookup alongside existing
  username login; preserve the current login contract.
- Reject empty/>128 input; preserve exact password case, spaces and Unicode.
  Copy to owned char buffers before awaiting, immediately clear the input control,
  and clear all owned buffers in finally. Await PBKDF2 completion before clearing
  its input; cancellation cannot interrupt its derivation safely.
- A successful verification creates internal, single-use evidence bound to the
  exact session object, account/personnel IDs, ticket ID, frozen original snapshot,
  checked credential hash/version and a **60-second monotonic deadline**.
  The service immediately consumes it in the repository operation. No token,
  password/hash, constructor for a forged permit or authorization flag is exposed
  through Form-facing DTOs. It cannot be transferred to another dialog/ticket.
- Check identity/cancellation after each await and again at commit admission.
  Expired evidence, changed ticket, changed credential hash, missing/inactive
  account/personnel or replacement session requires a new review/password.
  Do not rely on verification before a database wait alone.
- Use one shared in-memory confirmation coordinator for the current session:
  one password verification at a time, a **one-second minimum interval** between
  failed attempts, and **30-second cooldown after five consecutive wrong
  passwords**. Reopening dialogs or switching tickets does not reset it. Success
  resets failures; session end discards the state. Test time via an injected
  monotonic clock, not real sleeps.
- This is a local UI/service deterrent, not a persisted or cross-process account
  lockout. No account fields, password hashes or login behavior are changed.
  Technical/cancellation failures do not count as wrong-password attempts.
- Wrong password receives a generic failure; no credential data in results,
  exceptions, diagnostics or screenshots. Use the existing safe logger with a
  fixed context. Do not serialize credential-bearing objects or generated
  ToString output. Keep the hash only within the authentication/write boundary.
  Managed TextBox/SQL strings cannot be guaranteed physically erased; document
  that limitation instead of promising complete memory erasure.

An account's password is checked against that account's hash. The distinct-password
test rejects another account's password. If two accounts happen to share the same
password text, the application cannot distinguish whose text was typed; identity
and deletion attribution still come exclusively from the current session.

## Transaction and conflict design

The delete repository opens a fresh connection with retries disabled, begins a
transaction, and uses explicitly typed SQL parameters. Proposed sequence:

1. Lock/recheck the UserAccounts/AgencyPersonnel linkage and active flags with
   HOLDLOCK, in the same order as existing writes. Compare the currently stored
   hash exactly to the credential value just verified. A password rotation during
   the attempt fails closed. No credential update occurs.
2. Read the ticket header with UPDLOCK,HOLDLOCK and its ordered charge range with
   corresponding locks. Recheck exact ticket identity and IsDeleted=0.
3. Compare every persisted original header value and charge ID/ViolationID/name/
   fine to the service-held snapshot, including null and ordinal string values.
   Reject same-second header edits and child-only changes. No silent refresh,
   automatic merge or deletion of a newer unreviewed version.
4. Check evidence deadline, session identity and cancellation; update exactly one
   active row with parameterized TicketID and current actor:

   `IsDeleted=1, DeletedAt=DATEADD(hour,8,SYSUTCDATETIME()),
   DeletedByPersonnelID=@currentPersonnelID`.

   Use the existing Manila wall-clock convention for DATETIME2(0). **Leave
   UpdatedAt unchanged**: this operation uses dedicated deletion metadata.
   Only the three deletion columns change; the original ticket, all references,
   encoding metadata, charge rows/snapshots and PhotoRelativePath stay exact.
5. Read the resulting full snapshot inside the transaction for a receipt.
   Obtain final session/evidence commit admission immediately before COMMIT.
   On rejection/cancellation/failure before admission, roll back. Report
   acknowledged commit only after COMMIT completes successfully.

Never execute DELETE, restore metadata, touch the photo store, or change the
unique number constraint. Already-deleted rows return an AlreadyDeleted outcome
without modifying the first deletion timestamp/actor.

If edit commits first, its changed snapshot causes the delete to conflict.
If delete commits first, the P5-B edit's IsDeleted/original-state checks reject.
Two deleters serialize; the second cannot rewrite attribution. Full comparison
shares the existing limitation: an exact same-second change-and-revert to every
compared field is indistinguishable without a new version column.

Prefer a small shared **internal** snapshot reader extracted from the existing
update repository, retaining its lock modes, ordering and mapping unchanged.
It must support internal reads of deleted snapshots for reconciliation while
normal load/details APIs retain their IsDeleted=0 guard. Cover P5-B behavior with
its existing rollback and safe gate tests after any extraction.

## Cancellation, uncertain results and recovery

Results distinguish validation/password failure, cooldown, cancelled, expired,
session ended, conflict/missing, already deleted, busy, technical failure,
staged-for-verification, committed, unchanged and uncertain.

- Cancel before dispatch/admission prevents deletion. The UI must not promise
  cancellation after COMMIT has been admitted: it may complete after Cancel/logout.
  This preserves the existing session admission contract rather than pretending
  a server commit can always be undone.
- A definite rolled-back failure is not success; discard its permit. Any retry
  requires new intent/password verification. If rollback or COMMIT acknowledgement
  is uncertain, freeze deletion and retain only the original snapshot, intended
  actor, attempted receipt if available and uncertainty state. Never retry writes
  automatically, reuse the password/permit or infer success from a timeout.
- **Check Result** uses a fresh authenticated read, including the internal deleted
  state. It performs no mutation and cannot authorize another delete.
  A deleted row with unchanged original fields/charges and the matching expected
  attribution/receipt confirms the stored outcome. Another actor's deletion is
  reported as already deleted by another action, never as this attempt's success.
  An exact original active state permits a fresh reviewed attempt with a new
  password. A third state/missing row remains a conflict. Unavailable SQL remains
  uncertain. Always preserve the original deletion metadata.
- No operation ID exists in the schema: a matching receipt confirms stored state,
  not unique writer provenance. Wording should say "Ticket is confirmed deleted."
  Without a captured receipt, report observed deletion/attribution without
  asserting that this attempt performed it.
- On app restart/logout no password, permit or write is replayed. Normal searches
  hide deleted tickets; no restoration/history screen or disk recovery ledger is
  added. Exact abandoned-attempt attribution may require read-only diagnostic
  inspection. A previously pending photo marker is retained; deletion neither
  promotes nor removes it or any finalized photo.

Harness-owned outer transactions use savepoints, return StagedForVerification
and cannot be presented as a committed deletion or resolved through uncommitted
read-back. Rollback is unconditional in the harness.

## Proposed files and implementation order

| Layer/files | Planned change |
|---|---|
| Models/TicketDeleteModels.cs | Safe result/receipt and deletion-state types; no password/hash in public DTOs. Reuse frozen TicketEditSnapshot. |
| Data/IAuthenticationRepository.cs, SqlAuthenticationRepository.cs | Add current-session-keyed credential read; retain existing username login semantics. Adjust test doubles. |
| Services/TicketPasswordConfirmationService.cs | Shared session-bound verification/coordinator, PBKDF2 reuse, private evidence, expiry/throttle and secret lifetime. |
| Services/ITicketDeleteService.cs, TicketDeleteService.cs | Load target, verify-and-delete once, reconcile, cancel/logout lifecycle; no bare authorization Boolean. |
| Data/ITicketDeleteRepository.cs, SqlTicketDeleteRepository.cs | Locked atomic metadata update, credential-state guard, internal read-back/reconciliation and rollback hooks. |
| Data/TicketSnapshotReader.cs and SqlTicketUpdateRepository.cs | Minimal internal extraction of complete snapshot reads; retain P5-B contracts and normal deleted-record rejection. |
| Forms/PasswordConfirmDialog.cs/.Designer.cs/.resx | New dialog with intention/password stages, safe status, cancel and uncertain-result controls. |
| Forms/TicketsForm.cs/.Designer.cs, MainForm.cs | Delete action, per-ticket ownership, editor exclusion and refresh; preserve explicit columns/typed BindingSources. |
| Program.cs, Forms/ManilaApplicationContext.cs | Compose shared coordinator and delete-service factory with existing session/settings/logger. |
| tests/ManilaTMO.SmokeTests/TicketDeleteTests.cs, TicketDeleteSqlTests.cs, TicketDeleteUiTests.cs, Program.cs | Offline, runtime UI, read-only SQL and separately guarded rollback modes; existing auth/update doubles as required. |
| tools/Test-ImplementedModules.ps1, test README | Append only safe P5-C modes to the full gate; retain every prior module and assertion. |
| docs/P5_C_VERIFICATION.md, status/changelog/handoff | Actual commands/results, data preservation, manual review and limits after implementation. |

Implement models/credential boundary first; then repository and service, targeted
tests, Designer dialog/navigation, full regression and preservation checks.
Inspect Git/owner edits before each form change. Do not redesign existing
master forms, edit the P4 create form, change branding/assets or suppress baseline
warnings. No production SQL setup scripts or schema edits.

## Proposed verification contract

Approval of this plan should explicitly include **new fictional, rollback-only
fixtures** in existing local `.\SQLEXPRESS / ManilaTMO_P1A_Verification`:

- Create only new fixture personnel/accounts with random ephemeral passwords
  hashed using the existing provisioning format, drivers/vehicle/enforcer/catalog
  dependencies and tickets with at least two historical charges.
- Modify/soft-delete only these new fixtures. Allow their account/personnel
  inactivation, credential rotation, header/charge changes and repeated deletion
  solely to test rejection and conflicts. All writes remain in an outer
  transaction and roll back in finally. Identity allocation can advance.
- Use new generated images in unique ignored `tmp/p5-c/<run-id>/` roots. Compare
  all bytes before/after deletion; missing-photo cases must also succeed without
  storage writes. Retain fixtures/evidence files; no automatic cleanup of old data.
- Fingerprint all original values across ten scratch/application tables and
  existing application media before/after. No owner ticket, password/account,
  imported catalog or retained durable fixture is modified. Never reset/reseed
  a database, run setup scripts or print secrets/hashes.

Planned commands after approval/implementation:

`powershell.exe -NoProfile -ExecutionPolicy Bypass -File tools/Test-ImplementedModules.ps1 -IncludeReadOnlySql`

New modes under `dotnet run --project tests/ManilaTMO.SmokeTests --no-build --`:
`--ticket-delete`, `--ticket-delete-ui`, `--ticket-delete-readonly-sql` and the
separate `--ticket-delete-sql --allow-scratch-writes`. The gate rebuilds first
and runs only the first three safe modes. Rerun applicable existing rollback
`--auth-sql`, `--tickets-sql`, `--tickets-ui-sql`, `--photos-sql`,
`--ticket-read-sql` and `--ticket-update-sql`, each with
`--allow-scratch-writes` as confirmed in the existing test instructions/dispatch.
Recheck those contracts before execution. No durable mode belongs in
the regression gate.

| Brief cases | Required evidence |
|---|---|
| 1–2 Correct/wrong password | Actual PBKDF2 fixture hash; current-account match permits only fixture deletion, wrong/empty/malformed hash rejects with zero mutation. |
| 3 Cancel | Cancel before verification, during PBKDF2 and before commit admission rolls back/prevents dispatch; after admission never falsely reports cancellation. |
| 4 Invalid session | Logout/re-login with same account but new identity rejects old confirmation; inactive/missing account/personnel, expired evidence and credential rotation reject. |
| 5 Other account | Distinct current/editor/encoder credentials; another account's distinct password rejects; current account can delete another encoder's ticket. |
| 6 Attribution | Database time/current PersonnelID set exactly once; compare before/after values and retain timestamp on repeated calls. |
| 7 Original history | TicketID/number/encoder/EncodedAt, UpdatedAt, incident/reference/flag/remarks fields and photo association remain exact. |
| 8–9 Charges/fines | Child row IDs, ViolationIDs, names, fines, counts and summed total unchanged, including inactive references and repriced catalog. |
| 10 Photos | PNG/JPEG, absent/missing/corrupt optional photo, superseded files and pending evidence all unchanged; no file-store mutation invoked. |
| 11 Normal searches | Deleted fixture disappears from number/violation/date/location search and details; retained SQL row remains; refresh keeps filters/page bounds. |
| 12 Number reuse | P4 create rejects a deleted fixture's TicketNumber; no extra header/charges inserted. |
| 13 Repeat/delete replay | Busy gate, double click, two dialogs, expired/consumed/wrong-ticket evidence, already-deleted metadata preservation. |
| 14 Edit/delete conflict | Same-second header/child-only changes, edit-before-delete/delete-before-edit and two deleters; no stale overwrite. Distinguish simulated ordering from a real two-connection race. |
| 15 SQL failures | Fault before update/after metadata/before commit; rollback restores exact state; controlled lost acknowledgement/rollback failure freezes writes; fresh reads classify matching/original/third state accurately. |
| 16 Earlier modules | All-module gate including real populated driver/vehicle/ticket cells, P2 authentication and P4/P5-A/P5-B rollback regressions. |

Also test throttle shared across dialogs/tickets, monotonic expiry under wall-clock
changes, cleared input/buffers and secret-free logs/results, stale callback guards,
default Cancel/keyboard behavior, normal/minimum-size screenshots, protected
window lifecycle and P4 draft reuse. Automated constructors do not certify a
Visual Studio Designer save/close/reopen; request and record owner manual review.
Rebuild/rerun the gate after any actual Designer save.

Rollback transactions and doubles do **not** prove real committed deletion,
cross-connection contention or lost acknowledgement after a real COMMIT. Prepare
a separate bounded durable execution package if those checks need execution,
listing exact new rows/photo files and retained soft-deleted fixture outcomes,
and obtain explicit approval first. Do not reuse the P5-B ticket 18 or its
completed approval. Report these tests as unverified until actually executed;
do not silently declare full verification based on simulations.

## Planning checks actually executed

Read the uploaded P5-C brief, AGENTS, current status/handoff/changelog, P5-A/P5-B
verification and relevant P2 evidence, approved analysis, available local text
extract of the course PDF, schema/guard sources, authentication/session/credential
code, ticket readers/updater, forms and regression runner. This is source
inspection, not live deployed-schema or UI verification.

- `git status --short`, `git branch --show-current` and `git rev-parse HEAD`
  succeeded; existing pending P5-A/P5-B work and checkpoint above confirmed.
- `Get-Content tmp/p5-b/post-durable-source-manifest.json -Raw | ConvertFrom-Json`
  plus Test-Path/Get-FileHash: **203 files, zero differences** at entry.
- One search named nonexistent `database/003_create_indexes.sql` and reported
  a path error. `rg --files database` found `003_indexes_and_guards.sql`;
  the corrected source read succeeded. Get-Command found only the WindowsApps
  Python alias, not pdftotext/py; existing local PDF text was read instead.
  Large combined read outputs were truncated; targeted reads supplied relevant
  contracts. No build/test failure is implied by these inspection issues.
- No build, test suite, live SQL connection, SQL/photo mutation, IDE operation
  or implementation change was performed for planning. Prior test counts remain
  historical; planning edits do not constitute fresh regression verification.
- Final source hash comparison: **203 checked, zero differences**. Branch/HEAD
  unchanged. `git diff --check` exited 0 with existing LF/CRLF notices; the new
  untracked plan has zero whitespace/conflict-marker issues. All **76** local
  Markdown links in the plan/status/handoff/changelog resolve. No earlier phase
  plan or verification report was edited.

## Approval and stop point

Approve this P5-C implementation plan including the exact-session/ticket/full-state
binding, 60-second single-use confirmation, shared one-second retry interval and
five-failure/30-second cooldown, three-column-only deletion with retained photos,
commit/cancellation/uncertainty semantics, and new-fixture rollback test scope.
Implementation approval does not authorize any durable package or Git publication.
After approved implementation/testing, document actual results and request manual
review. **Stop before P5-D.**

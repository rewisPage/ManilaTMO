# P5-C verification — password-confirmed ticket soft deletion

**5 December 2026 (Asia/Manila).** The owner explicitly approved implementing
[P5_C_PLAN.md](P5_C_PLAN.md), including its new-fixture rollback-only test contract.
**P5-C finalized on 6 December 2026.** Owner reports reviewing the forms and delete
function, then explicitly approved durable testing and phase finalization.
The durable package passed **8/8 in one run**. Owner review is recorded as reported;
individual manual checklist items and an IDE save/close/reopen were not independently
observed. Historical implementation-era limits below are superseded by this addendum.

Work remains uncommitted/unpushed on `codex/p5-a-ticket-retrieval`, HEAD P4
`a5efa7e002ae41b588e83f9494b22b25f40392c6`. Preserve all P5-A/P5-B/P5-C work.
No staging, reset, branch switch, commit, push, merge, P5-D or P6 work occurred.

## Finalization — 6 December 2026

The owner instructed: "I reviewed the forms and the delete function. Proceed with
the durability test and finalized the P5-C." All **216** files in the previous
handoff manifest matched at entry; no owner source/Designer edits were overwritten.
Implemented only the previously scoped test package, dispatch and guarded wrapper.
No production code, form, credential verifier, schema or asset changes were needed.

The approved package executed once:

`powershell.exe -NoProfile -ExecutionPolicy Bypass -File tools/Test-TicketDeleteCommit.ps1 -ExecuteApproved`

**Exit 0, 8/8 checks passed.** No partial run, failure, continuation or new-fixture
rerun was needed. Initial package build:
`dotnet build ManilaTMO.sln --no-restore -c Debug`, 24 existing warnings/zero errors.
Wrapper incremental build: zero warnings/errors, 5.21 seconds.

| Durable check | Actual result |
|---|---|
| Create three two-charge tickets with distinct encoder/deleting accounts and two photos | PASS: one new fixture set, original encoder 16 versus deleting personnel 17. |
| Edit first, delete waits | PASS: SQL DMV confirmed lock blocking on distinct sessions; edit commits, stale delete rejects, fresh review/password permits deletion. |
| Delete first, edit waits | PASS: actual SQL lock wait, delete commits, stale edit rejects; another actor cannot overwrite original deletion metadata. |
| Rollback and lost acknowledgement | PASS: real precommit failure restores full state; actual COMMIT followed by injected acknowledgement loss returns Uncertain; repeat blocked; fresh connection confirms receipt. |
| Separate process | PASS: independent SELECT-only child reads and compares all three committed deletion receipts. No password passed on the command line. |
| Search/number/history/photos | PASS: normal searches/details exclude deleted fixtures, duplicate numbers reject, exact charge IDs/name/fine/encoding fields/photo associations retained. |
| Original data/media | PASS: all pre-existing isolated/application/scratch values across ten tables and all 847 recorded image/media entries match; application media inventory unchanged. |
| Exact fixture delta | PASS: 19 rows, including three retained soft-deleted tickets and six charge rows. |

Retained tickets:

| TicketID | TicketNumber | Charges/total | Photo |
|---|---|---|---|
| 19 | P5C-709686F5A694416DB058034055F34AD9 | 2 / PHP 69.12 | PNG retained |
| 20 | P5C-C198D6569BA14D078C56163999F9A33B | 2 / PHP 69.12 | JPEG retained |
| 21 | P5C-E40641AA38B3484B8771A9B9AE932F00 | 2 / PHP 69.12 | None |

DeletedAt is 6 December 2026 **12:01:09**, **12:01:09**, **12:01:10** respectively
using the existing database Manila-time convention. Original encoder is 16 for all;
DeletedByPersonnelID is 17 for all. Ticket 19's intended concurrent remarks edit
also changed UpdatedAt before deletion; deletion itself preserved that reviewed
state. Tickets 20/21 retain their initial UpdatedAt. All finalized files and both
generated source images remain; no staging/pending/update marker files remain.

Evidence: `tmp/p5-c/f9430fc44acd4279b89dff1eee1ae17b/` contains baseline counts,
original/retained ticket snapshots, prior-image hashes, isolated Windows-auth
settings, results, logs and images. Execution log:
`tmp/p5-c/durable-execution-20261206.log`.

Additional guard checks actually executed: the wrapper without ExecuteApproved
exited 0 with no SQL; `--ticket-delete-commit-sql` without its write flag exited
1 before SQL as expected. The fixed approval marker prevents repeat fixture runs.
No approval review rejection or package/test failure occurred.

Final post-review/post-durable command:
`powershell.exe -NoProfile -ExecutionPolicy Bypass -File tools/Test-ImplementedModules.ps1 -IncludeReadOnlySql`.
**Exit 0, 34/34**, no timeouts; full build **24 existing warnings, zero errors**,
8.64 seconds. Evidence: `tmp/regression-20261206-120150-201813c5/` and
`tmp/p5-c/post-durable-gate-20261206.log`. P5-C service **19/19**, UI **9/9** and
read-only SQL **4/4** passed on this final tree. Earlier rollback suites were not
rerun during finalization: production repository/service code is unchanged; their
5 December results below remain accurately dated historical evidence.

This consumed the separate durable approval. Keep all retained fixture rows/files
and `tmp/p5-c/durable-20261206.started`; do not automatically rerun the package.
No physical server/network interruption or power-loss experiment was performed.
Existing ABA, writer-provenance, in-memory session and managed-string limitations
remain documented below; they do not imply an unperformed durable check passed.

Finalization preservation/checks: of the **216** entry source/database/test/tool
files, **214** are unchanged; only TicketDeleteTests dispatch and test README
changed. The durable test class and wrapper are additive. All production code,
Designers/resources/assets and database scripts remain identical. The new
**218-file** snapshot is `tmp/p5-c/post-durable-source-manifest.json`; the earlier
manifest remains intact. Git branch/HEAD are unchanged. `git diff --check` exited
0 (existing LF/CRLF notices), untracked text checks found no whitespace/conflict
issues, and all **102** local links in the seven updated documents resolve.

## Delivered behavior

- TicketsForm now exposes Delete Selected. Main owns one PasswordConfirmDialog
  per ticket, excludes concurrent local edit/delete windows and retains unresolved
  dialogs when hidden. The existing P4 New Ticket workflow/draft remains separate.
  Confirmed deletion refreshes the applied list filters and clears its open detail
  view. A refresh failure is distinguished from a successful deletion.
- The Designer dialog loads a complete snapshot and displays ticket number,
  driver, incident, charge count/total, original encoder/time and current account.
  Continue confirms intention; Verify and Delete requires masked password input.
  Default action is Cancel before intention. No SQL/hash logic lives in handlers.
- Session-keyed credential lookup reuses the existing UserAccounts/personnel
  infrastructure and strict P2 PBKDF2 verifier. It never calls LoginAsync or
  replaces a session. Both active flags and exact account/personnel linkage are
  required. No administrator password, new hash scheme or credential write path.
- Internal single-use evidence binds the exact session object, ticket and frozen
  state, verified hash and 60-second monotonic deadline. A shared coordinator
  permits one verification at a time, spaces failed attempts by one second and
  applies a 30-second cooldown after five consecutive failures. It persists
  across dialogs/tickets and resets on success/session end.
- Password controls clear immediately; each caller buffer clears immediately
  after synchronous copying into the next boundary. The derivation buffer remains
  valid until PBKDF2 completes and clears in finally. No entered password/hash is
  returned in Form DTOs, exceptions/diagnostics or reconciliation evidence.
- The delete repository rechecks active credentials/hash under locks, locks the
  complete ticket/header/child range in the P5-B order and compares every original
  persisted value. A shared internal snapshot reader preserves existing P5-B load
  semantics while allowing deletion-only internal read-back of tombstones.
- The only production UPDATE assigns IsDeleted, DeletedAt (database Manila time)
  and DeletedByPersonnelID. UpdatedAt, number/encoder/time, references, incident
  fields, charges/name/fine snapshots and PhotoRelativePath remain unchanged.
  No hard-delete statement, photo-store call, file deletion or restoration exists
  in the delete path. TicketNumber uniqueness remains global, including deleted.
- Repeated deletion does not rewrite original attribution. Same-second header or
  child changes reject stale confirmation. Final session/expiry/cancellation checks
  occur before commit admission; all pre-admission failures roll back.
- Unknown COMMIT/rollback outcomes freeze another delete. Check Result performs a
  fresh read; matching receipt, unchanged original, other deletion and third-state
  conflict are distinct. It never automatically retries or replays a password.
  Test outer transactions return StagedForVerification, never confirmed commits.

## Implementation commands actually executed — 5 December

The full gate rebuilds and retains every earlier module. Only safe service/UI/
SELECT-only SQL modes are included; rollback suites run separately.

| Command | Actual result / evidence |
|---|---|
| `dotnet build ManilaTMO.sln --no-restore -c Debug` | Initial implementation: **24 existing warnings, zero errors**. `tmp/p5-c/build-initial.log`. |
| Same build after adding tests | Initial test compile failed with CS0117: test expected nonexistent TicketSaveStatus.Duplicate. Corrected assertion to actual Conflict plus TicketNumber error. Incremental rebuild **0 warnings/0 errors**. `build-tests.log` and `build-tests-fixed.log` under tmp/p5-c. |
| `powershell.exe -NoProfile -ExecutionPolicy Bypass -File tools/Test-ImplementedModules.ps1 -IncludeReadOnlySql` | Final **34/34**, exit 0, no timeouts. Full build **24 existing warnings, zero errors**, 6.49 seconds. `tmp/regression-20261205-234919-9b55b8ea/`; `tmp/p5-c/final-gate.log`. |
| `dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --ticket-delete` (also in gate) | Final **19/19**. `tmp/p5-c/1288fc7fb03645429cb5f5666231be6a/`. |
| `--ticket-delete-ui` with the same dotnet run prefix | **9/9**. `tmp/p5-c/6ee43e6e461a4f979a07b0c1b10d211c/`. |
| `--ticket-delete-readonly-sql` with the same prefix | **4/4**. `tmp/p5-c/f058e999475c4cd78a7703971ba0dfda/`. |
| `--ticket-delete-sql --allow-scratch-writes` with the same prefix | Final **27/27**, exit 0. `tmp/p5-c/86acb7a00fcf4db381e9c7d9ac84189a/`; `tmp/p5-c/sql-final.log`. |
| `--auth-sql --allow-scratch-writes` | **13/13**; `tmp/authentication-tests/6b86a00b575e474aa83e1010ed401be9/`. |
| `--tickets-sql --allow-scratch-writes` | **33/33**; `tmp/p4-a/bc7f55d57d87468ea72dc78bd5a28d02/`. |
| `--tickets-ui-sql --allow-scratch-writes` | **6/6**; `tmp/p4-b/b7b2fbc0eed24c27b7472e9cca916947/`. |
| `--photos-sql --allow-scratch-writes` | **6/6**; `tmp/p4-c/2e28a07dfd984f1281eaa0620d84a61e/`. |
| `--ticket-read-sql --allow-scratch-writes` | **11/11**; `tmp/p5-a/7eb7b14028a94cf6a12c45e8c2736079/`. |
| `--ticket-update-sql --allow-scratch-writes` | **25/25**; `tmp/p5-b/8a46602493e64480b14735b0950754cf/`. |
| `--ticket-delete-sql` without its approval flag | Expected **exit 1 before SQL**; `tmp/p5-c/missing-approval-flag.log`. Not a mutation-suite pass. |

Earlier initial P5-C service/UI/SQL runs passed 17/17, 9/9 and 27/27. The first
full gate also passed 34/34 at `tmp/regression-20261205-234612-b2feefcc/`. Final
review then shortened caller password-buffer lifetime and added two service
regressions, so the full gate and P5-C SQL suite were rerun on the final tree.
The earlier-phase rollback results above exercise unchanged repository/authentication
contracts; the later change affected only P5-C buffer lifetime and its tests.
Per-suite logs remain `tmp/p5-c/<mode>-regression.log`.

No test suite failed. The corrected compile error above is a real failed build,
not a passing run. A multi-file patch initially failed because one file appeared
twice in the patch; no edits were applied by that failed call, and the corrected
patch succeeded. An exploratory search named nonexistent TicketModels.cs; the
actual TicketRecord.cs supplied its enum. Some large read outputs were truncated
and replaced by targeted reads. No approval review rejected an operation.

## Acceptance coverage and limits

| Brief cases | Evidence obtained |
|---|---|
| 1–2 Password accepted/rejected | Actual existing-format PBKDF2 verification in service and scratch SQL; wrong/empty/oversized/malformed values never write. |
| 3 Cancellation | Pending credential read/UI Cancel and SQL cancellation before commit prevent deletion; metadata rollback verified. |
| 4 Invalid sessions | Logout/same-account new session, inactive account/personnel, changed credentials, expired permit and final admission rejection covered. |
| 5 Other account | Distinct wrong password rejected; current actor differs from original encoder and owns attribution. |
| 6–9 Metadata/history | SQL read-back checks timestamp/current PersonnelID, immutable fields/UpdatedAt, exact child IDs/name/fine and total; inactive references/catalog repricing do not block deletion. |
| 10 Photos | PNG, JPEG, missing/corrupt optional media, retained marker and exact photo association/bytes preserved; production code has no photo-store dependency. |
| 11–12 Search/number reuse | Fixture disappears from all four searches, details/photo lookup; P4 rejects reused deleted number without committing a new ticket. |
| 13 Repeat protection | Single-use ticket/session/state binding, duplicate clicks, shared attempt gate/cooldown, repeated SQL deletion preserves first metadata. |
| 14 Edit/delete | Full-state header/child/null/case changes reject stale delete; delete-before-edit rejects old P5-B draft. Both real concurrent orders passed in the 6 December durable package. |
| 15 Failures | SQL faults after metadata/before commit restore state; failed rollback reports uncertain; service doubles cover matching/original/third/other-actor/no-receipt/uncommitted reads and repeat-write blocking. Real COMMIT acknowledgement loss/reconciliation passed on 6 December. |
| 16 Prior modules | Final 34-entry gate plus six existing rollback suites above; earlier grid bindings and P4 create/photo/draft behavior passed. |

UI tests exercise actual controls and event handlers, explicit intention,
masked/cleared input, selected TicketID, refresh/detail handling, pending
hide/reopen, logout/late callbacks, Main ownership and editor exclusion.
Normal/minimum-size screenshots were generated; the minimum review and final
password-stage captures were visually inspected. This is runtime verification,
**not** an actual Visual Studio Designer save/close/reopen or owner review.

Real durable deletion, two-connection contention, lost acknowledgement after a
real COMMIT and separate-process confirmation were subsequently approved and
passed on 6 December; see the finalization addendum and
[P5_C_COMMIT_TEST_PLAN.md](P5_C_COMMIT_TEST_PLAN.md). No consumed P4/P5-B package
was run. No physical network/power-loss test is claimed.

Commit admission is the cancellation boundary: a server commit may finish after
Cancel/logout once admitted; the UI must not falsely report it rolled back.
Exact same-second change-and-revert (ABA) cannot be detected with the existing
schema. Matching stored state does not prove unique writer provenance without
an operation ID. After restart/logout no deletion is replayed and no recovery
ledger or deleted-ticket screen is introduced. Cooldown is in-process/session
only, not a cross-process lockout. Managed strings cannot be guaranteed erased.

## Implementation data, files and Git preservation — 5 December

All mutation tests used new fictional fixtures in existing
`ManilaTMO_P1A_Verification` under outer transactions with unconditional rollback.
Fixtures alone received temporary password hashes, inactive flags, conflict
changes or deletion metadata. No demonstration ticket/account/password/imported
catalog value was modified. All-column original-row fingerprints across all ten
application and scratch tables matched after testing; existing application photo
manifests matched. Current application media inventory contains two files.
Identity counters may advance despite rollback. No schema/setup/reset/reseed or
durable fixture creation/deletion was executed.

All 203 post-P5-B baseline files matched before implementation. Changes to existing
files are limited to planned credential lookup, internal snapshot extraction,
composition/navigation/list action and test dispatch/gate; test README is updated
separately. New deletion models/repository/services/dialog/tests are additive.
The original P4 TicketEditForm, P5-B editor/services/photo recovery, master-module
Designers, source assets and database scripts remain preserved. The only existing
Designer edit is the planned TicketsForm action, retaining its eleven explicit
columns and typed BindingSource. The enumerated 71 earlier Designer/resx/project-user/
database/image files excluding TicketsForm.Designer.cs all match their baseline.
Original planning documents and prior verification reports remain intact.

Final handoff checks: `git diff --check` exited 0 (existing LF/CRLF notices);
untracked text checks found zero whitespace/conflict-marker issues; all **98**
local links across the seven updated phase/status/handoff/test documents resolve.
Final source manifest and Git inventory are retained under `tmp/p5-c/` for
comparison after owner Designer review. No earlier test result is a substitute
for rebuilding and rerunning the gate after a future source/Designer change.

## Owner review and stop point

Owner reported reviewing the forms/delete function on 6 December and authorized
finalization. The following remains the reference checklist, not a claim that
each individual item or a Designer save/close/reopen was independently observed.

1. Main → Driver Violations → select a ticket → Delete Selected. Inspect ticket
   identity, summary, retention message and current account. **Use Cancel for
   existing demonstration records; no real-ticket deletion is needed for review.**
2. Continue to password stage; verify masking, tab/keyboard order, resize and
   Cancel behavior. Do not send a password through chat or store it in screenshots.
3. Check local editor/delete exclusion and logout with a confirmation open.
4. Open PasswordConfirmDialog and TicketsForm in Visual Studio Designer. If saved,
   close/reopen, rebuild and rerun the full gate with -IncludeReadOnlySql.
   Record what was actually done; automation cannot certify this IDE round trip.
5. The separately approved durable package is complete (8/8). Preserve its
   fixtures and evidence; no automatic rerun or deletion of prior fixtures.

Keep all P5-A/P5-B/P5-C work uncommitted and unpushed for the owner's later
publication instruction. **Stop before P5-D.**

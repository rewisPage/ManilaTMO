# P5-B — Ticket editing and transactional updates

Prepared **5 December 2026 (Asia/Manila)**. **Owner approved execution on 5 December;
P5-B implemented.** See [P5_B_VERIFICATION.md](P5_B_VERIFICATION.md).

The owner stated: "I approve executing the P5-B plan." This covers the reference/
charge rules, photo-retention policy and bounded rollback tests below. Historical
proposal/approval wording remains as the approved contract and is superseded by
this execution authorization. Durable execution is separately gated in
[P5_B_COMMIT_TEST_PLAN.md](P5_B_COMMIT_TEST_PLAN.md); the owner subsequently approved
that package after form review. Execution is complete with an initial helper
failure, corrected probes and a bounded continuation on the same fixture, all
recorded in P5_B_VERIFICATION. No new fixture run is authorized automatically.
Keep P5-A/P5-B uncommitted and unpushed. Stop before P5-C.

## Authorization and preserved checkpoint

The owner reports reviewing P5-A forms and Designer, and now requests progression
to the P5-B implementation plan. The latest instruction explicitly preserves
P5-A and defers committing/pushing until the phases are completed together. Keep
all work uncommitted on `codex/p5-a-ticket-retrieval`, HEAD
`a5efa7e002ae41b588e83f9494b22b25f40392c6` (P4). No branch change is proposed.
Completion of later phases is not automatic permission to publish.

The uploaded P5 brief requires: **“Present the complete update and photo-lifecycle
plan first.”** and **“STOP and wait for my approval before implementation.”** It
also requires approval of the historical-reference validation and photo-retention
policy. This document supplies those concrete decisions. Progression into
planning supersedes the previous stop-before-P5-B handoff; coding awaits approval
of this plan. P5-C, P5-D and P6 remain outside this authorization.

Authority remains [Case_Study_7.pdf](Case_Study_7.pdf) for course requirements and
[System_Planning_Analysis.md](System_Planning_Analysis.md) for approved scope.
FR-029 and section 6's edit flow define editable tickets with immutable numbers;
FR-027 and the charge schema preserve recorded name/fine snapshots. Transaction,
session and local-photo details below are implementation decisions [DES], not new
course requirements. No schema, table, RowVersion, audit-log, role, payment,
restoration, export or automatic cleanup feature is proposed.

Read alongside [P5_A_PLAN.md](P5_A_PLAN.md),
[P5_A_VERIFICATION.md](P5_A_VERIFICATION.md), and the P4 A/B/C verification reports.
Keep the existing C# .NET 8 WinForms project and Forms/Services/Data/Models layers.
Preserve all owner Designer/resources/assets and original planning documents.

## Starting evidence and design implications

- All **187** files in `tmp/p5-a-owner-review/baseline.json` currently match their
  recorded SHA-256 values. Git shows the existing uncommitted P5-A tree; no reset,
  staging, commit, push, merge or checkout was performed.
- The most recent regression result remains the **4 December** post-review gate:
  **28/28**, **24 existing warnings/zero errors**, no timeouts, in
  `tmp/regression-20261204-221338-2491a74c/`. This planning session does not claim
  a new build/test run, live database inventory or independent IDE round trip.
- `TicketDetails` is a display DTO. It omits original driver/vehicle/enforcer/
  geographic IDs, UpdatedAt, photo path and deletion metadata needed to compare
  an edit. Add a dedicated complete edit snapshot; do not reconstruct one from
  grid labels or reuse this DTO as a concurrency token.
- `SqlTicketRepository` and `TicketService` implement create/reconcile, including
  P4 commit admission and verification-only transactions. Keep that contract.
- `Tickets.UpdatedAt` is nullable `datetime2(0)`; it cannot be the sole edit token.
  TicketViolations has stable row IDs, snapshot columns and unique TicketID +
  ViolationID. Retained rows must stay intact.
- P4 photo recovery requires the original encoder and a create-request digest.
  An editing personnel account may differ from the original encoder. P5-B needs
  an update-specific receipt, marker and recovery contract.
- Main already owns the P4 entry form, including hidden unresolved drafts.
  TicketsForm closure must continue to preserve that workflow.

## Editable values and exact validation policy

Allow DriverID, VehicleID, TrafficEnforcerID, incident date/time, Manila barangay,
street/landmark, the three flags, remarks, charge selection and optional photo.
Keep TicketID, TicketNumber, EncodedAt, EncodedByPersonnelID, IsDeleted, DeletedAt
and DeletedByPersonnelID out of editable controls and update assignments.
Display the original encoder and encoding time as read-only history.

For each driver, vehicle and enforcer, compare the submitted ID with the original
snapshot ID. An **unchanged ID may remain inactive**, provided its referenced row
still exists. A **different ID must exist and be active** when saved, even if the
user selected it while it was active. Selecting an inactive replacement is not
allowed. This rule is independent for the three references; a vehicle's registered
owner is not silently substituted for the violating driver. Do not update master
records through this form. Current display names are joined master data, not new
historical snapshots.

Recheck every final location against City of Manila (`1380600000`) under the
existing database guard contract. Apply existing P4 street/remarks limits and
normalization to edited text, preserve untouched raw values, and validate incident
time as a Manila local `DateTimeKind.Unspecified` value, truncated to seconds and
not in the future. Server time revalidation remains authoritative at save.
Missing referenced records, invalid location, invalid fields or ended sessions
return useful field errors; an unchanged inactive reference alone is not an error.

### Charge intent and pricing

Load the exact stored row ID, ViolationID, recorded name and decimal fine. The
service retains an immutable original snapshot; UI-supplied retained names/fines
are never trusted as replacements for that snapshot.

| Final selection | Persistence and visible explanation |
|---|---|
| Keep an existing row | Keep its TicketViolationID, ViolationID, recorded name and fine exactly, even if the catalog is inactive or repriced. Label it “Recorded price”. |
| Remove an existing row | Delete only that selected ticket-charge row inside the update transaction. Its removal is part of the approved edit, not ticket deletion. |
| Add an active violation | Capture its current reviewed name/fine; recheck both against the active catalog under transaction locks and insert SQL-derived snapshots. Label it “Current catalog price”. |
| Remove, then deliberately re-add the same ViolationID | Treat as removal plus a new row at the current active catalog price, with a new row ID. Do not silently convert this to Keep. Explain this before adding. |
| Catalog changed after selection | Reject and require a refreshed review of the new price; never silently accept a different fine. |

Require at least one final charge and distinct ViolationIDs. A removed inactive
violation cannot be added back from the catalog; Cancel/reload can abandon the
whole draft. Do not expose arbitrary fine editing. Calculate preview totals from
the final retained/new snapshots and confirmed totals from persisted rows, using
decimal arithmetic. Do not delete and recreate every charge during a harmless edit.

## Complete snapshot and atomic update

Add `TicketEditSnapshot` with every persisted Tickets column and every child
TicketViolations column, ordered by TicketViolationID, plus separate display and
eligibility data. Preserve NULL distinctly from empty text. Load a consistent
header/charge snapshot in a short read transaction; no transaction stays open
while a user edits. The service captures the session and original snapshot.

Use a dedicated `ITicketUpdateRepository` / `SqlTicketUpdateRepository` and
`ITicketUpdateService` / `TicketUpdateService`. The update sequence is:

1. Validate field lengths, charge intent and photo action before opening SQL;
   capture any selected image bytes using the existing safe validation rules.
2. Prepare an update-specific staged photo and recovery marker only for Add or
   Replace, before SQL. Preparation failure leaves SQL and the old photo intact.
3. Begin a short SQL transaction. Recheck the captured account/personnel and
   active session. Use consistent lock ordering compatible with existing guards;
   acquire `UPDLOCK,HOLDLOCK` on the ticket and its indexed child-key range so
   competing header edits and charge insertion/removal cannot interleave.
4. Read the full current header and children under those locks. Reject missing or
   deleted tickets. Compare **all original persisted fields**, including nullable
   UpdatedAt, deletion fields, original encoding metadata and photo path, and
   exact child IDs/names/fines/counts. Use ordinal .NET string comparisons on the
   typed SQL values (not case-insensitive SQL collation or grid text). Compare
   decimals/dates/NULL exactly. Any mismatch returns Conflict without writing.
5. Lock/recheck final references, Manila location, actor eligibility, incident
   time and newly selected catalog values. Unchanged inactive references and
   retained inactive charges remain legal under the rules above.
6. For a genuine change, update only editable header columns and set UpdatedAt
   using SQL's existing Manila timestamp expression. Remove only requested
   original child rows; insert only additions/re-additions. Check affected counts.
   Keep retained rows untouched. No immutable/deletion field is assigned.
7. Read back the complete result and persisted sum, verify the intended changes
   and preserved metadata, and recheck eligibility before commit admission.
   Reuse the captured-session `TryAuthorizeTicketCommit` boundary.
8. Commit header and charges together. Return the persisted receipt; after
   acknowledged commit, attempt new-photo promotion separately. Emit a confirmed
   update event only for an acknowledged or explicitly reconciled stored result.

A submission with no effective change still checks freshness/session, then
returns NoChanges without advancing UpdatedAt or touching files/rows. Deliberate
charge re-addition remains a change even if its current price happens to match.
Never merge a stale draft automatically. Reload requires the user to discard or
review their unsaved changes; no force-overwrite button is proposed.

The full comparison detects changed content even within the same timestamp second.
Without a version or audit token, an exact change-and-revert of every compared
value in that same second (ABA) cannot be proven to have happened. This design
prevents overwriting a different current state; it does not claim to detect every
intervening historical event. Do not add a schema token to conceal that limitation.

### Cancellation, failure and uncertain commit

Distinguish Success, NoChanges, ValidationFailure, Conflict, SessionEnded, Busy,
Cancelled, TechnicalFailure, Uncertain and internal StagedForVerification.
Rollback every precommit failure using the established bounded cleanup pattern.
Cancellation is “not saved” only when rollback/non-dispatch is confirmed. A
commit exception or unconfirmed rollback is Uncertain unless SQL explicitly
proves transaction abortion. Logout after commit admission cannot promise rollback.

Freeze the pending request and block another Save while unresolved. Reconciliation
uses a fresh guarded transaction that waits for writer locks; a timeout or network
failure remains unresolved. Compare the original state and desired logical state,
including retained charge IDs and all final snapshot values. Newly generated
charge IDs and server UpdatedAt are learned from the persisted result, not guessed.

- Desired state present: report “Stored ticket matches this update” and show the
  verified result. Matching content is not proof of which writer produced it;
  without a durable operation ID, do not claim such provenance.
- Original state present after the writer has resolved: report that the current
  state is unchanged. Permit an explicit retry only after revalidation and the
  same transactional compare; do not automatically replay a write.
- Third state, deleted/missing ticket, unresolved writer or lost session: retain
  uncertainty evidence, require review, and do not overwrite, retry or promote.

Non-photo drafts/reconciliation are session-memory state. After restart, load
fresh stored data and require deliberate new input; never replay an old request.
Photo attempts have the bounded on-disk recovery evidence described next.

## Photo lifecycle policy requiring approval

**Retain every superseded finalized file indefinitely.** Removing an association
sets PhotoRelativePath to NULL; it does not delete the image. Replacement uses a
new generated filename, never overwrites the previous file, and never purges an
orphan automatically. This intentionally consumes additional local disk space.
No owner photograph, source upload or pre-existing pending attempt is cleanup data.

| Action/outcome | SQL association | Files and recovery |
|---|---|---|
| Keep | Original path, including NULL | Read-only preview; no preparation, deletion, promotion or marker cleanup. Missing/corrupt photo does not block a non-photo edit. |
| Add / Replace | New generated path only in the atomic update | Validate/capture JPEG or PNG, create unique staged bytes and update marker, then promote after confirmed SQL. Keep previous final file forever. |
| Remove | NULL only after atomic update | Keep old final file before and after commit. Cancel/rollback preserves its original association. |
| Confirmed rollback / cancelled before SQL | Original association | May remove **only new temporary files and marker owned exclusively by this failed attempt**. Never remove any finalized file. Cleanup failure leaves evidence and a warning. |
| Uncertain SQL or rollback failure | Unknown until reconciliation | Retain old final file and every new attempt artifact; no cleanup, automatic retry or promotion. |
| SQL confirmed, promotion fails | New path remains committed | Report “Changes saved; photo finalization pending”. Keep staged bytes/marker for explicit recovery. Do not revert SQL or pretend the ticket save failed. |
| Final path already exists | No change | Verify length/hash and decode; accept only exact matching content, otherwise report unavailable and never overwrite. |

Reuse the existing 5 MiB, 25-million-pixel, 10,000-dimension limits, actual-content
JPEG/PNG decoding, GUID basename, restricted root, reparse/resolved-handle checks
and read-only finalized-image loader. User-selected source files remain untouched.

Add an update-specific photo interface and implementation alongside P4. A partial
`TicketPhotoStore.Updates.cs` may reuse private path/decode helpers with a minimal
`partial` declaration change; keep P4 version-1 marker parsing and its tests intact.
Use a separate `.updates` namespace for update staging/markers/leases so P4 recovery
cannot interpret them as create attempts. Final images remain in the existing root.

Persist a bounded, versioned marker before SQL containing operation kind, unique
attempt ID, server/database identity, TicketID/immutable number, **acting** personnel
and account IDs, original-state digest, canonical desired-state digest, generated
photo path, byte length and SHA-256. The desired digest excludes SQL-generated
UpdatedAt and newly generated child IDs but includes retained row IDs and the
exact final logical snapshots. Use deterministic encoding with explicit NULLs and
types. Store no credentials or arbitrary source path. Acquire an exclusive lease;
write markers atomically and reject malformed, mismatched or oversized evidence.

“Check saved result / photo” rechecks the current session and active account,
ticket existence/non-deletion, database/target identity, desired state and exact
new path, then verifies bytes before promotion. Restrict recovery to the original
**editing account**, not the ticket's original encoder. Another eligible account
can view finalized photos but cannot claim another account's pending attempt.
Reopening the ticket after restart can locate its matching update marker under
these checks. Multiple attempts are never guessed between. Third-state changes,
deletion, missing marker or mismatched digest retain files and report unavailable.
No background scan/purge or automatic SQL repair is proposed. Finalization never
changes SQL, so a subsequent edit cannot be overwritten by a late photo callback.

## Designer-compatible editing interface and navigation

Add a separate `TicketUpdateForm.cs`, `.Designer.cs`, and `.resx`. Preserve the
verified create-only TicketEditForm. Provide a parameterless Designer constructor,
normal initialized/disposed components, explicit grid columns and typed
BindingSources. Reuse suitable lookup services and layout conventions, not the
create form's recovery state machine.

Show a read-only ticket/encoder/time header and familiar driver/vehicle, incident,
charges, review and photo sections. Show historical inactive selections with an
inactive label; lookup replacements offer active choices. The charge grid visibly
distinguishes Recorded price from Current catalog price. Review shows final
snapshot total, changes and explicit Keep/Add/Replace/Remove photo selection;
default to Keep. Provide Save Changes, Cancel, Reload and a pending-outcome check
when needed. Disable dependent controls during I/O; retain a dirty draft after
validation errors and block duplicate submits. Dispose replaced preview images.

Add Edit Selected to TicketsForm without changing its four filters/paging or
New Ticket behavior. Main owns one update editor/service per TicketID and
reactivates it on repeated selection. Closing/reopening the list preserves dirty
or unresolved editors and P4's hidden entry draft. Normal dirty cancellation asks
before discard; unresolved close hides the editor with its service retained.
Logout invalidates callbacks and closes session-owned windows; persisted photo
evidence remains. UI callbacks use generation, session and disposed-window guards.

An acknowledged/reconciled update refreshes the open ticket list using its applied
filters/page and refreshes an open detail window for that ticket. Preserve selection
where still visible; explain when an edited ticket leaves the filter. Do not
populate a stale cached detail object. Broader P5-D consistency work and P5-C
delete/password controls are not included.

## Proposed files and execution sequence after approval

1. Capture fresh Git/source/media preservation baselines; re-read owner changes.
   Do not reset files or create/switch branches.
2. Add `Models/TicketUpdateModels.cs`, update repository/service interfaces and
   implementations, complete snapshots, validation, locking and result handling.
   Keep original snapshot ownership internal to the service/repository contract.
3. Add update photo contracts/markers and `TicketPhotoStore.Updates.cs` with
   narrowly scoped shared helper access. Test P4 create/recovery compatibility.
4. Add the Designer-compatible editor and narrow TicketsForm/Main/composition
   wiring in ManilaApplicationContext/Program as needed. Preserve all owner edits.
5. Add `TicketUpdateTests.cs`, `TicketUpdateSqlTests.cs`, `TicketUpdateUiTests.cs`
   and focused update-photo tests to the existing smoke harness; extend Program,
   README and Test-ImplementedModules.ps1 with safe modes. No new test framework.
6. Execute the approved checks, inspect captures, review diffs/preservation,
   correct findings and rerun affected gates. Record all failures and limitations.
7. Create `P5_B_VERIFICATION.md`; update status/changelog/handoff with actual
   evidence. Request owner UI and Designer review. After an IDE save/close/reopen,
   rebuild and rerun the full gate on that tree. Stop before P5-C. No commit/push.

## Proposed verification and bounded SQL permission

Offline service/photo and real STA-control checks cover validation, stale async
responses, session changes, duplicate Save, pending-close behavior, filtering,
populated grid cells, preview disposal and photo safety. Use unique ignored test
directories and synthetic JPEG/PNG files; never owner media. Extend the full gate
with safe update service/UI and SELECT-only SQL checks; it must never invoke a
mutation suite. Planned command after implementation:

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File tools/Test-ImplementedModules.ps1 -IncludeReadOnlySql
```

The following **proposed** new modes are not implemented/executed yet:

```powershell
dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --ticket-update
dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --ticket-update-ui
dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --ticket-update-readonly-sql
dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --ticket-update-sql --allow-scratch-writes
```

Approval requested for the last mode and relevant existing P4/P5-A rollback
regressions: use only **new fictional fixtures** inside an outer transaction in
`ManilaTMO_P1A_Verification`, with exact database guard and explicit write flag.
Allow fixture-only reference/catalog deactivation, repricing, stale header/charge
changes and soft-deletion setup to exercise rejection paths. Existing rows across
all ten tables must be fingerprinted before/after and never edited; every fixture
transaction rolls back in finally. Identity counters may advance despite rollback.
External-transaction repositories use savepoints and StagedForVerification; this
must never count as a committed success or trigger production photo finalization.

Rerun relevant existing `--tickets-sql`, `--tickets-ui-sql`, `--photos-sql` and
`--ticket-read-sql` modes with `--allow-scratch-writes`. Keep application database
checks SELECT-only; do not mutate owner demonstration tickets or retained P4
isolated fixtures. Compare stored media hashes and original row fingerprints.

| Brief acceptance | Required evidence |
|---|---|
| 1–2 Remarks, flags, incident details | Atomic persisted values, correct location/time rejection, UpdatedAt/no-op behavior. |
| 3–6 References | Active replacements accepted; inactive retained IDs allowed; inactive/missing new IDs rejected, including change after selection. |
| 7 Immutable history | TicketID/number, original encoder/time and deletion metadata unchanged; malformed direct calls cannot assign them. |
| 8 Retained snapshots | Catalog renamed/repriced/deactivated after load; unchanged charge IDs, names and fines remain exact. |
| 9–11 Add/remove/re-add | Current active catalog snapshot, removal, explicit re-add with new row ID; correct persisted totals and catalog-race rejection. |
| 12–13 Invalid selections | Empty/duplicate/forged retained selection rejected in service and repository. |
| 14 Atomic rollback | Inject failure after header, after removal and during multiple inserts; full original header/children restored. |
| 15 Stale edit | Header-only, child-only, NULL/case/space differences and same-second changes rejected; no blind merge. |
| 16 Deleted ticket | Edit loading, save, reconciliation and photo recovery refuse deleted target; rows/files retained. |
| 17 Photo actions | Keep/add/replace/remove/cancel; old bytes preserved for every path; no overwrite or non-photo cleanup. |
| 18 Failures/uncertainty | Preparation/promotion/cleanup faults, commit acknowledgement loss, failed rollback, bounded lock wait, restart marker checks, editing account different from encoder. |
| 19 Unrelated data | All-ten-table existing-row and media preservation; no mutation outside new scratch fixtures. |
| 20 P4/earlier modules | Full rebuilding gate, relevant P4/P5-A rollback modes, explicit grids and New Ticket draft/recovery regression. |

Also check actor deactivation, logout before/after admission, duplicate submission,
reload/discard, missing/corrupt images and conflicting recovery evidence. UI tests
must inspect displayed values and both standard/minimum sizes, not only row counts.

Rollback fixtures and fake faults cannot prove real committed cross-connection
races, durable acknowledgement loss or crash/restart recovery. Prepare a separate
bounded durable execution package if needed, with exact new fixture/database/media
scope and retention policy, and obtain approval before executing it. Do not reuse
consumed P4 durable approvals or reset an existing isolated database. Record these
cases as unverified until actually run; never substitute simulated results for
durable evidence or declare full acceptance with required checks outstanding.

## Planning checks actually executed

Read the uploaded P5-B requirements, project status/handoff/changelog, P5-A plan
and verification, approved analysis, current models/repositories/services/forms,
photo recovery and test instructions. Inspected schema/guard source; no live SQL
connection or database/photo mutation was performed for this plan.

- `git status --short`, `git branch --show-current`, `git rev-parse HEAD`: confirmed
  the uncommitted P5-A tree and branch/checkpoint above (exit 0).
- `Get-Content tmp/p5-a-owner-review/baseline.json -Raw | ConvertFrom-Json` followed
  by Test-Path/Get-FileHash comparisons: **187 checked, zero changed** before
  documentation edits. Repeat after planning edits to verify preservation.
- `rg --files -g '*P5*' -g 'AGENTS.md'`: only P5-A phase documents existed when
  planning began; no approved P5-B implementation plan was present.
- `rg ... database/*` failed with Windows path error 123 (exit 1). Retried against
  directory `database` with `-g '*.sql'`; source search succeeded. Several combined
  read outputs were truncated; targeted reads/searches supplied the relevant
  contracts. These were inspection-output limits, not build/test failures.
- A mode-name search in Program.cs had no matches; dispatch is by prefix. A
  subsequent search named a nonexistent TicketPhotoSqlTests.cs, and another put
  `-g` after `--`, producing path errors. Corrected command
  `rg -n -g '*.cs' -- '--photos-sql|--tickets-sql' tests/ManilaTMO.SmokeTests`
  succeeded and confirmed the modes in PhotoTests.cs and TicketTests.cs.
- Final `git diff --check` exited 0, with ordinary LF/CRLF notices on previously
  touched files. All **187** protected files still match; **67** local Markdown
  links across the four changed documents resolve. The new untracked plan is
  additionally checked for trailing whitespace/conflict markers. No fresh build,
  regression, SQL suite or manual Designer exercise is claimed by this plan.

## Approval requested before coding

Approve this P5-B implementation plan, including (1) retained inactive references
versus active replacements, (2) original/full-state concurrency comparison and
charge intent, (3) permanent retention of superseded finalized photos plus cleanup
only of this attempt's new temporary files after a confirmed failure, and (4) the
bounded rollback-only SQL verification contract above. Keep all P5-A/P5-B work
uncommitted and unpushed; durable fixture execution requires a separate reviewed
package. After implementation/verification, stop for owner review before P5-C.

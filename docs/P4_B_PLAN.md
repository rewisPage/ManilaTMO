# P4-B implementation plan — Ticket Encoding Interface

3 December 2026 (Asia/Manila). **Plan approved; interface implemented.**

The owner approved implementation with the instruction to preserve previous
implementations. The owner subsequently reported successful form review and
approved durable UI test execution, which passed 6/6. See
[actual verification](P4_B_VERIFICATION.md) for current results and limits.
The proposal below is retained as the implementation contract; its future-tense
approval statements are historical. All work remains uncommitted.

## Authorization and starting point

The owner requested the P4-B implementation plan after P4-A verification and
explicitly deferred committing until all P4 subphases are finished. Keep the
existing `codex/p4-a-ticket-recording` branch and all pending P4-A work. Do not
stage, commit, push or merge. This instruction supersedes the earlier request
for a separate P4-A checkpoint commit; it does not authorize P4-C implementation.

The owner's supplied three-subphase brief governs this split. Follow
`System_Planning_Analysis.md` sections 4.4, 4.6 and 4.7 for ticket entry, with the
photo step reserved for P4-C. Preserve the authoritative course requirements in
`Case_Study_7.pdf`. Do not modify those original requirements/planning documents.

P4-A has a verified transactional service, session attribution, active lookups,
Manila geography, catalog paging, reviewed fine snapshots and reconciliation.
Its latest full gate passed 21/21 with 22 existing build warnings and zero errors;
the separately approved isolated suite passed 11/11. These are recorded prior
results, not evidence that the proposed interface has been implemented or tested.
See [P4-A verification](P4_A_VERIFICATION.md).

## Proposed interface

Create `TicketEditForm.cs`, `TicketEditForm.Designer.cs` and `TicketEditForm.resx`.
Its window title is **Ticket Entry**. Use a normal Designer-owned TabControl,
TableLayoutPanels, labels, text boxes, selection controls, DateTimePickers,
DataGridViews, buttons, ErrorProvider and BindingSource components. Provide a
parameterless constructor that initializes controls without querying SQL; the
runtime constructor receives the authenticated service dependencies.

Use four tabs, a persistent status area and Cancel/Close control. Save belongs to
the Review & Save tab. Previous/Next controls and ordinary tab headers allow
navigation without discarding input. Required fields have visible labels, and
errors select the relevant tab and focus the first invalid field. Set a usable
minimum size, anchor/dock controls, allow scrolling where needed, and provide
logical TabIndex/access keys. Long violation names and descriptions must remain
readable in a wrapping details panel even when grid cells are truncated.

| Tab | Controls and behavior |
|---|---|
| Ticket & persons | Manual physical ticket number; explicit license search and driver selection; plate search and vehicle selection; badge/name search and enforcer selection; read-only encoding personnel identity. Show driver name/license separately from vehicle plate/type/make/model/color and registered owner name/license. |
| Place & time | Separate incident date and time pickers; fixed NCR and City of Manila labels; searchable local barangay selector; required street/road/landmark; independent Plate Confiscated, Towed and Impounded checkboxes; optional multiline remarks. |
| Charges | Code/name search, active catalog results, Previous/Next and page/total indicator; full selected code/name/description/current fine; Add Violation; chosen-charge grid; Remove Selected; decimal total fine. |
| Review & Save | Read-only summary of number, driver, vehicle/owner, enforcer, encoder, incident date/time, complete Manila location, charges, total, all flags and remarks. Save and Check saved ticket actions with explicit status feedback. |

### Selection rules

- Searches are explicit button/Enter actions, avoiding SQL on every keystroke.
  Retain selected DTOs/IDs separately from display text. Changing a person's or
  vehicle's search fields invalidates that selection until it is selected again.
  Failed/cancelled searches must not leave an old hidden ID usable for Save.
- Never select the first result implicitly. Driver and vehicle owner remain
  independent; selecting a vehicle must not change the violating driver. An
  inactive owner does not itself disqualify an otherwise active vehicle.
- Empty results explain which existing Main management module to use. No inline
  registration, duplicate management form or automatic record creation. After
  registration/correction in the existing module, the user repeats the search.
- Load barangays through `TicketService.ManilaBarangaysAsync`. Filter the loaded
  options locally, retain the selected location ID, and reject arbitrary typed
  text. NCR/Manila cannot be changed. Retry a failed load without losing other
  fields. The prior live dataset has 897 Manila barangays; do not hard-code that
  count as the application's only accepted dataset.
- Build incident DateTime as Manila wall time with `DateTimeKind.Unspecified`,
  second precision and no machine-timezone conversion. Initialize from UTC+8,
  label the time as Manila time, and let the service enforce the future-date rule.
- Use existing service length/number rules: ticket number 1–40 printable ASCII
  characters including a letter/digit, normalized trim/uppercase; street up to
  200 characters; optional remarks up to 500. Show normalized values in review.

### Complete catalog and charge binding

Use `FindViolationsAsync(text, page)` and the returned page count/total. An empty
search browses all active definitions; the current 52 results require two pages
at the existing size of 50. Search/Clear reset to page 1. Page changes affect only
the catalog results, never the chosen charges. Handle changed totals, no matches,
loading and retry without stale Add selections. The optional category filter is
omitted in this first interface; code/name search and paging cover the full catalog.

Catalog and chosen-charge grids use explicit columns and typed Designer
BindingSources with stable DataPropertyName values and AutoGenerateColumns=false.
The catalog shows code, full name and current fine; its details area shows the
complete description. The chosen list shows code, full name and reviewed fine.
Use a small presentation row model if needed to retain code/description alongside
the existing `TicketChargeSelection`; do not change the database shape.

Adding stores the selected ID, reviewed name and decimal fine. Prevent duplicate
IDs across all pages. Removing and re-adding deliberately refreshes the selected
catalog values; do not silently replace fine/name snapshots. Recalculate totals
from the chosen list using decimal, format currency to two decimals, and keep
fine cells read-only. Show complete offense-tier names and require manual tier
selection; do not infer prior offenses. Do not describe coursework catalog
amounts as verified official penalties.

## Review, Save and recovery

Every material edit invalidates the previous review. Entering Review rebuilds
and validates a copied request; Save uses exactly the displayed reviewed values.
Client validation aids input, while the P4-A service/repository remains the
authority for active records, city membership, identity, uniqueness and snapshots.
Do not add an independent SQL save path to the form.

Disable Save synchronously before awaiting CreateAsync. Freeze mutable inputs
during save/check operations, guard the event handler as well as the button, and
retain the submitted request for reconciliation. No automatic save retries.

| Outcome | Interface response |
|---|---|
| Success | Show the confirmed receipt's ticket number, charge count and total; clear dirty state and close only after acknowledgement. Never infer success from a click or from staged SQL rows. |
| ValidationFailure | Preserve all input, map Errors to controls/tabs, and permit correction. |
| Conflict | Preserve input and explain the returned conflict. For changed catalog values or inactive references, require deliberate re-selection/review; for a duplicate number, require correction or Check saved ticket. Never invent a replacement number. |
| Cancelled / TechnicalFailure | Show the known outcome and preserve input. Permit deliberate retry only if the service has no unresolved pending request. |
| Busy | Keep the current operation authoritative; do not start another call. |
| Uncertain | Retain/freeze the submitted draft, disable all saving and offer Check saved ticket. Do not say the ticket failed or was rolled back. |
| SessionEnded | Close through session teardown and suppress stale completions. Do not expose a previous user's data in the replacement session. |
| StagedForVerification | Test-only state: never show production save-success confirmation. |

Check saved ticket calls the existing `ReconcileAsync` with the original submitted
request, or a valid reviewed request reconstructed by the user after restart.
This is narrow save recovery, not the P5 ticket search/history module.

- Matching: show that matching stored content was found and the receipt; do not
  claim this particular request necessarily created it. A deleted matching row
  is explicitly identified as deleted and its number remains unavailable.
- Absent: unlock the preserved draft for review and a deliberate retry; do not
  retry automatically. A competing later save can still produce a duplicate.
- Conflict: show that this number is occupied by different stored content; keep
  the entered draft for correction and never overwrite the stored ticket.
- Unresolved/Busy: keep saving disabled and allow another check when appropriate.

An ordinary user close during an in-flight Save/Check waits for that operation's
result. If the outcome remains uncertain, Cancel/Close offers to hide the draft
with an explicit unresolved-status notice; keep the same form/service in Main
for reopening and checking. Closing/reopening in the same session must not bypass
the pending-save guard. Ordinary editable unsaved drafts use a discard confirmation.
Logout/application shutdown always takes precedence and disposes the draft; never
block logout with a discard prompt. No disk draft persistence is introduced.
After restart/relogin the user must reconstruct the original details and check
the same number. Cancellation or logout after commit admission is not proof of
rollback; the original encoder attribution remains as implemented in P4-A.

## Integration and maintainability

1. Add a ticket-service factory to the existing optional factory chain in
   `Program`, `ManilaApplicationContext` and `MainForm`, preserving existing calls.
2. Enable the existing **Driver Violations** button only for a current session
   with the factory available; keep its owner-designed position, text and styling.
   Its P4 action opens Ticket Entry directly. A TicketsForm search/edit/delete
   screen belongs to P5 and is not added here.
3. Own one TicketEditForm per Main window. Reopen/activate the same live instance
   (including a hidden unresolved draft), and dispose it with the other children.
   Guard click, OnLoad, activation and async results against the captured session.
4. Give each independent lookup cancellation/version tracking. Apply results only
   to the originating form, query and session. Cancel on disposal, unsubscribe
   events, and suppress stale results after logout or a replacement search.
5. For deterministic UI tests, introduce a narrow `ITicketEntryService` contract
   implemented by TicketService: its existing lookup/save/reconcile operations,
   current-session/pending state, disposal, and read-only captured encoder identity.
   SQL, normalization and transaction policy stay in the existing service/repository.
   Test fakes can delay calls and return specific outcomes without SQL or dialogs
   controlling production behavior. Keep any additional injection seams internal.

Expected production changes: three new form files, the narrow service interface,
TicketService's interface/identity exposure, an optional charge display model,
and the factory/navigation additions above. MainForm.Designer.cs changes are
limited to required event wiring; preserve Main resources/artwork and every other
existing form layout, explicit grid column and typed BindingSource. No schema,
seed, original verification SQL, assets, account or repository-write behavior
change is planned. If a backend defect is discovered, document the necessary
in-scope correction and rerun its relevant tests rather than weakening assertions.

## Verification after implementation approval

Add `TicketUiTests.cs` and smoke-test modes to the existing STA/message-loop test
harness; extend `tools/Test-ImplementedModules.ps1` without removing prior checks.
Check populated cell values and DataPropertyName bindings, not only row counts.

| Check | Evidence required |
|---|---|
| Designer/runtime guards | Parameterless constructor, typed components/explicit columns, no constructor SQL, unbound/logged-out closure, initialized/disposed components. |
| Main integration | Actual button opens one owned form, repeated click reuses it, logout closes it, existing navigation still works. |
| Lookups and location | Driver/vehicle/enforcer selections and displayed identities, different driver/owner, no-result guidance, invalidation after editing, Manila-only selected ID, failed-load retry. |
| Paging and charges | All 52 current active definitions reachable including page 2, inactive exclusion, larger fake catalog, preserved selections across pages, duplicate prevention, full tier names, correct add/remove totals. |
| Validation/review | Missing fields, future incident, text limits, three independent flags, optional remarks, copied normalized review and exact service request; preserve input on failure. |
| Async/save recovery | Rapid repeated Save calls dispatch once, delayed/stale search suppression, confirmed receipt only, changed fine/reference conflict, each recovery outcome, hidden unresolved draft reopening, logout during save/check. |
| Layout | Captures at normal/minimum size and checks for control usability; actual keyboard traversal and IDE Designer round trip recorded separately. |

Run the full rebuilding gate after code changes:

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File tools/Test-ImplementedModules.ps1 -IncludeReadOnlySql
```

Add a read-only ticket-UI SQL mode to verify actual selections, bound values,
active catalog paging and barangays against the local database without writing.
Extend/reuse the approved scratch rollback harness for SQL-backed form submission
and header/charge assertions: only unique fictional fixtures inside an outer
transaction in `ManilaTMO_P1A_Verification`, always rollback, fingerprint original
rows before/after, no schema/seed reset or production writes. Approval of this
plan will include that bounded rollback-only test contract. Execute mutation
suites separately from the regression runner and record the exact commands.
StagedForVerification proves transactional staging, not durable success.

For end-to-end UI confirmation after a real COMMIT, prepare a concrete, guarded
append-only test package against retained `ManilaTMO_P4A_CommitVerification` and
request separate execution approval before running it. It must inspect/preserve
existing fixtures, specify new fictional records, exercise valid save, duplicate
number and repeated clicks, and verify through a fresh connection. Do not rerun
P4-A database creation, reset/drop the database, delete fixtures or treat P4-A's
prior package approval as authorization for new durable UI-test writes. Mark this
check pending until executed; the earlier backend result does not prove new UI wiring.

Ask the owner to review the actual new form in Visual Studio: open Designer,
inspect the four tabs at normal/minimum sizes, use keyboard navigation, then
save/close/reopen. Rebuild and rerun the full gate after that Designer round trip.
Automated constructor tests and screenshots cannot prove that IDE step. Record
manual outcomes honestly; unperformed checks remain pending.

## Completion and stop point

Create `docs/P4_B_VERIFICATION.md` after implementation with actual commands,
results, warnings/failures, SQL targets and preservation evidence, screenshots,
manual review state and limitations. Update PROJECT_STATUS, CHANGELOG, README
and test instructions. Inspect Git before/after and preserve unrelated work.

Stop after P4-B review/verification. P4-C photo selection/storage/cleanup and final
photo integration require their own plan and approval; no photo tab or placeholder
upload behavior is included here. No P5 search/edit/delete/history, P6 reporting,
dashboard, payments or account management. Keep all P4 work uncommitted for the
owner's later combined commit decision.

## Planning checks performed

Read the supplied P4-B requirements, project handoff/current status/changelog,
P4-A verification and plan references, relevant approved ticket workflow, current
Main/application factory chain, TicketService/models and existing form/UI-test
patterns. `git status --short --branch` confirmed the existing P4-A branch and
pending changes. This planning step changes documentation only; no build, test
suite, application run, database write or Git publication is claimed.

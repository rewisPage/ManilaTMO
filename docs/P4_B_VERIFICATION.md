# P4-B verification — Ticket Encoding Interface

3 December 2026 (Asia/Manila).

## Authorization and outcome

The owner approved [P4_B_PLAN.md](P4_B_PLAN.md): **"Yes, I approve implementing
this P4-B Plan. Make sure to preserve previous implementations while adding new."**
Implemented P4-B on the existing `codex/p4-a-ticket-recording` branch, preserving
all pending P4-A work. No staging, commit, push or merge. The owner requested a
combined commit only after the subphases are finished.

**Interface implemented; owner reports successful form review; approved durable
UI execution passed 6/6.** The owner stated: "I reviewed the forms and it was
working well. I approve the execution." See the execution addendum below and the
completed [durable UI test package](P4_B_COMMIT_TEST_PLAN.md). Earlier preparation
and pending-check statements below describe the pre-execution checkpoint.
P4-C has not begun.

## Delivered behavior

- Four normal Designer-owned tabs: Ticket & persons, Place & time, Charges,
  Review & Save. Parameterless constructor, Designer/resx, explicit typed grid
  BindingSources/columns and ordinary named controls. No constructor SQL.
- Existing Driver Violations button opens one authenticated, owned Ticket Entry
  window. Existing button layout/text/artwork remain intact. An unresolved hidden
  draft reopens with the same service and saving remains blocked.
- Active license/plate/badge/name lookups, explicit selection and identity display;
  changing search text clears the selection. Driver and vehicle owner remain
  independent, including a vehicle whose registered owner is inactive.
- Fixed NCR/City of Manila; searchable local barangay options; separate Manila
  incident date/time; street, independent confiscation/towed/impounded flags and
  optional remarks. The existing vehicle model has make/type/color but no separate
  model field; the UI displays the actual supported fields without schema expansion.
- Active code/name catalog paging, including all 52 live definitions across 50+2
  rows. Full names/descriptions/tier designations; explicit add/remove, duplicate
  ID prevention, read-only reviewed fines and decimal total. Selected charges
  survive searches/pages; catalog shrink refetches the last available page.
- Normalized copied review; useful field errors and Correct fields navigation;
  pending save/check freezes input and blocks repeated dispatch. Confirmed receipt
  requires Success. StagedForVerification never becomes a saved confirmation.
- Check saved ticket supports unresolved/absent/conflict/matching/deleted outcomes.
  Uncertain drafts remain frozen; no automatic retry or invented ticket number.
  An ordinary pending close waits; unresolved close offers to hide the retained
  draft. Logout/shutdown takes precedence; stale callbacks do not restore UI.
- Narrow ITicketEntryService contract and captured encoder/session notification;
  internal repository-composition constructor supports rollback harness testing.
  SQL persistence/transaction code and schema remain unchanged from verified P4-A.

## Executed commands and final results

All commands ran from the repository root. Local SQL checks used normal Windows
Integrated Security to `.\SQLEXPRESS` through approved execution access.

| Command | Actual result |
|---|---|
| `dotnet build ManilaTMO.sln --no-restore -c Debug` | Initial interface build exit 0, 22 existing warnings/zero errors. Repeated incremental builds while correcting UI issues; final full-build result below. |
| `dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --tickets-ui` | Final 12/12 groups passed, also rerun by the final gate. Earlier development failures are recorded below. |
| `dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --tickets-ui-readonly-sql` | 5/5 passed; also rerun by final gate. Real control bindings, 897 barangays, 52 definitions/page 2 and inactive exclusion; original database fingerprints match. |
| `dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --tickets-ui-sql --allow-scratch-writes` | Final rebuilt tree: 6/6 passed, exit 0. Changed-fine conflict, actual form submission, repeated clicks, exact header/charge reconciliation, duplicate handling, original-row preservation and rollback. |
| `dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --tickets-sql --allow-scratch-writes` | 33/33 existing backend SQL groups passed, exit 0. Includes transaction failure/timeout/cancellation/recovery and full original-table preservation. |
| `powershell.exe -NoProfile -ExecutionPolicy Bypass -File tools/Test-ImplementedModules.ps1 -IncludeReadOnlySql` | Final gate exit 0: **23/23 entries**, no timeouts; full rebuild **22 existing warnings, zero errors**. Every earlier implemented module remains included. |
| `powershell.exe -NoProfile -ExecutionPolicy Bypass -File tools/Test-TicketUiCommit.ps1` | Expected exit 1 before build/database access: execution approval flag absent. |
| `dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --tickets-ui-commit-sql` | Expected exit 1 before database access: isolated-write execution flag absent. |
| PowerShell Parser.ParseFile on `tools/Test-TicketUiCommit.ps1` | No syntax errors. Compiled isolated C# path is prepared, not executed. |
| `git diff --check`, local Markdown links, new-file whitespace and baseline hashes | All passed. 147/155 baseline files unchanged; eight planned integration/test files changed. No Git publication. |

The regression runner adds offline ticket UI and optional read-only UI SQL modes.
It never executes rollback or durable mutation suites. The 23 entries comprise
the build, earlier authentication/navigation/personnel/driver/vehicle/violation/
enforcer/catalog checks, ticket backend/UI checks, startup, read-only bindings and
connection checks. The 22 warnings are the existing resource-cast/unused-field/
Designer-nullability baseline; no new warning remains.

## Evidence

- Final gate: `tmp/regression-20261203-182234-1c370b0c/results.csv` and individual logs.
- Earlier passing gate before catalog-shrink handling: `tmp/regression-20261203-181906-a1d30056/results.csv`.
- Final UI 12/12 and screenshots: `tmp/p4-b/8cb0fad6ef684572bd2aa3cbf8668b92/`.
- Final read-only UI 5/5: `tmp/p4-b/f0e5af1892bb44d889d4826e64e91e3f/`.
- Final rollback UI 6/6: `tmp/p4-b/1de787f786f94212949a38fb3eddf460/`;
  command output also in `tmp/p4-b/ui-sql-final-current.log`.
- Backend SQL 33/33: `tmp/p4-a/1f06c74ddd79442b9b79ddd113be05a0/`;
  command output also in `tmp/p4-b/backend-sql-final.log`.
- Earlier rollback UI results: 5/5 in `tmp/p4-b/da26592c41d8441fb373cbd7bfec5da5/`,
  then 6/6 with the added changed-fine case in `tmp/p4-b/f1b78fe2e4864c439f46e26122fed87e/`.
- Preimplementation hash baseline: `tmp/p4-b/baseline.json`.
- Final preservation comparison: `tmp/p4-b/preservation-final.json`.

Screenshots were inspected at normal/minimum sizes for all four tabs. Automated
checks also verify toolbar buttons fit their parent bounds and a representative
keyboard traversal reaches the next entry field. These are runtime checks, not
an actual Visual Studio Designer round trip.

## Corrected failures and practical limits

1. First UI run: 4/11 passed. Catalog selection events during component disposal
   read a disappearing binding row and threw IndexOutOfRangeException, masking
   some checks. Added disposal guards and bounds-safe selection lookup.
2. Next run: 10/11 passed. SelectionChanged precedes the CurrentCell update during
   paging; Add state could use the old selection. Also handle CurrentCellChanged.
   The next run passed 11/11 without weakening assertions.
3. Screenshot review found clipped buttons in nested toolbar layouts. Removed
   excess nested padding/margins and added minimum-size bounds checks.
4. A later 11/12 run exposed focus/tab reentrancy when automatically navigating
   from an invalid Review tab. Review now lists useful errors; the explicit
   Correct fields action selects/focuses the first error. All 12 groups then pass.
5. The first test build added one nullable warning in an assertion. Corrected it;
   full builds returned to the 22-warning baseline.
6. `python --version` could not start the WindowsApps alias. No Python dependency
   was needed; source editing continued through the available tools.
7. An intermediate `git diff --check` reported a new blank line at EOF in the test
   README; removed it before final handoff.

No SQL suite failed in this P4-B implementation. Scratch fixture updates affect
only newly created fictional rows within the outer transaction, which is rolled
back; SQL identity allocation may advance even when fixture rows roll back.
Neither original table contents nor schema/seed scripts were reset or overwritten.

The existing P4-A isolated suite previously proved backend commits; it does not
prove the new UI's real-commit path. The prepared P4-B package must be approved
and run separately. Likewise, runtime screenshots/constructor tests cannot prove
the owner's IDE edits remain stable after a future Designer save.

Reconciliation matches stored content, not a durable request ID; it cannot always
identify which identical competing request created a matching row. Logout after
commit admission cannot promise rollback. Drafts remain in memory only; after
restart/relogin, reconstruct the original details and check the same number.

## Preservation review

Captured 155 existing source/database/test/tool file hashes before implementation.
Only the planned factory/navigation files, TicketService, smoke-test entry point,
runner and test README changed among those baseline files. MainForm.Designer.cs
adds one Click event subscription; its layout and resources are unchanged.
All other previous form layouts, bindings, assets and original database files
retain their baseline hashes. Existing P4-A service tests/repository/SQL tests
are preserved; the new interface, row model, form and UI tests are additive.

Both original databases passed all-table/all-column fingerprint comparisons in
the read-only and rollback suites. No durable P4-B test data or production ticket
was created. Existing isolated P4-A fixtures were not changed or deleted.

## Original owner review checklist (subsequently reviewed)

1. Open `TicketEditForm.cs` in the Visual Studio Windows Forms Designer. Inspect
   all four tabs, labels, keyboard order, scrolling and normal/minimum layout.
2. Run the app and use Main → Driver Violations. Check lookups, independent
   driver/owner details, Manila location, page 2, add/remove totals and review.
   Use the approved isolated package for durable save checks; no production test
   ticket is necessary for reviewing the layout.
3. Inspect the ordinary discard prompt and unresolved-draft hide/reopen flow.
   Automated tests cover state/reopening, but do not claim manual verification
   of those native confirmation dialogs.
4. Save/close/reopen the Designer and report the outcome. Rebuild and rerun
   `powershell.exe -NoProfile -ExecutionPolicy Bypass -File tools/Test-ImplementedModules.ps1 -IncludeReadOnlySql`
   after that Designer round trip. This post-IDE gate is pending until it occurs.
5. Separately approve execution of [P4_B_COMMIT_TEST_PLAN.md](P4_B_COMMIT_TEST_PLAN.md)
   for one new isolated ticket/two charges and its fictional dependencies.

The owner subsequently reported the forms working well and approved the execution.
That report is recorded as owner acceptance of the form review; the individual
IDE/dialog steps were not separately itemized or independently observed by Codex.
P4-C photographs and all later phases remain unauthorized. Keep P4 uncommitted.

## Approved execution after owner review — 3 December 2026

Ran the exact approved command once:

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File tools/Test-TicketUiCommit.ps1 -ExecuteApproved
```

Exit 0, **6/6 durable UI SQL groups passed**. The actual form committed one
two-charge ticket, repeated Save dispatched once, a second form's duplicate was
rejected without losing input, and a fresh production service/connection matched
the complete submitted request. Both original databases and every pre-existing
isolated row passed all-column fingerprint preservation. No reset/cleanup or
production ticket was created.

Evidence: `tmp/p4-b/approved-ui-execution.log` and
`tmp/p4-b/fe089df091c241c88f4d417065a16924/`. Read-only aggregate verification:

```powershell
sqlcmd -S '.\SQLEXPRESS' -E -d ManilaTMO_P4A_CommitVerification -b -Q "SET NOCOUNT ON; SELECT DB_NAME() AS DatabaseName, (SELECT COUNT(*) FROM dbo.Tickets) AS Tickets, (SELECT COUNT(*) FROM dbo.TicketViolations) AS Charges, (SELECT COUNT(*) FROM dbo.UserAccounts) AS FictionalAccounts, (SELECT COUNT(*) FROM dbo.Tickets t WHERE NOT EXISTS (SELECT 1 FROM dbo.TicketViolations v WHERE v.TicketID=t.TicketID)) AS IncompleteTickets;" -o tmp/p4-b/approved-ui-retained-counts.txt
```

Exit 0: **8 tickets, 16 charges, 12 fictional accounts, zero incomplete tickets**.
The new fictional dependencies and ticket remain available for inspection.

Before execution, Git showed additional owner edits to VehicleEditForm,
VehiclesForm, ViolationEditForm and ViolationsForm, including Designer/resx files.
Captured the current 163 source/database/test/tool files in
`tmp/p4-b/execution-owner-baseline.json`; all 163 matched after execution. No source,
Designer, resource, database script or test code was changed in this execution.

The current tree builds with **24 warnings and zero errors**. Compared with the
earlier 22-warning checkpoint, the owner's serialized VehiclesForm.Designer.cs:785
and ViolationsForm.Designer.cs:863 add two CS8602 warnings. Preserved those files.
`git diff --check` also reports existing trailing spaces in the owner Designer
changes, recorded before execution in `tmp/p4-b/execution-whitespace-before.txt`.
This is an outstanding whitespace check, not a passing result; no owner formatting
was reset to obtain a clean check.

### Regression check after the owner's layout changes

The first rebuilding gate after approval exited 1: **22/23 entries passed**,
with `vehicles-ui` at 11/12. Evidence:
`tmp/regression-20261203-225504-18ddd564/results.csv` and
`tmp/p3-b/d148c8e58416486f8f7ca3315d427a00/diagnostics/`.
The failed constructor assertion searched for old GroupBox containers no longer
attached to the owner's reviewed form. The owner layout now uses
`vehicleDetailsCard` and `registeredOwnerCard` panels. All grid/SQL cell checks
and the eleven vehicle behavior checks passed.

Updated only that structural assertion in `VehicleUiTests.cs` to require the
actual panel containers, their parent/layout relationships and the complete
vehicle/owner input controls. Kept the eight explicit columns, exact bindings,
input constraints, scrolling, disposal and every behavior assertion intact.
No production form, resource or layout was changed to satisfy the test.
The durable package was not rerun; its six passing results remain valid for the
unchanged application code. The final preservation record is
`tmp/p4-b/execution-preservation-final.json`; only this test and its README changed
among the 163 execution-baseline files. Owner whitespace findings are unchanged.

Reran the required complete gate after that test correction:

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File tools/Test-ImplementedModules.ps1 -IncludeReadOnlySql
```

Exit 0, **23/23 entries**, no timeouts; full build **24 warnings/zero errors**.
Vehicle UI is **12/12**. Evidence:
`tmp/regression-20261203-225732-c229e36c/results.csv` and per-check logs;
vehicle UI details: `tmp/p3-b/2b20d7536daa4f1caf53b3703e6c5add/`.
Updated Markdown links pass. Overall `git diff --check` still reports the exact
pre-existing owner Designer whitespace findings; it is not claimed clean.

P4-B implementation, owner-reported review and authorized verification are
complete. No further durable run is needed. No staging, commit, push, merge or
P4-C work was performed.

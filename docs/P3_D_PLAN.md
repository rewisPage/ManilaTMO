# P3-D — Traffic Enforcer Management and Final P3 Integration

30 November 2026 (Asia/Manila). **Planning only; implementation awaits approval.**

## 1. Authority, checkpoint and scope

Reread the original attached Pasted text.txt, including P3-D and general P3 rules.
The current user request authorizes this plan; the attachment's historical P3-A-only
instruction does not replace the current request. Reviewed AGENTS.md, project status,
changelog, start guide, case-study PDF text, approved planning, P2 reports, P3-A/B/C
verification, existing Forms/Services/Data patterns, schema, guards and test commands.

Case_Study_7.pdf is authoritative for the five coursework modules, required searches
and ten lists. Enforcer CRUD is an approved supporting enhancement (FR-015), not a
sixth module mandated by that PDF. Preserve the existing requirements/adaptations split.

Starting tree is clean on P3-C, commit 00b51a7bb244a6b3f9becd4e073c1f1125a55b33;
local origin/P3-C matches. Live publication was verified in the preceding task.
Preserve the owner's restored Drivers Designer, repaired Vehicles form, all current
layouts/resources/artwork and reference PDF. No branch or source changes in planning.
After approval, propose a development branch codex/p3-d-enforcer-management from this
checkpoint; inspect and preserve any intervening changes first. No reset, merge,
commit or push without explicit approval.

Deliver register/view/edit/deactivate/search for Traffic Enforcers, then verify all
four P3 modules together. Agency Personnel encode records; enforcers have no login.
No shifts, precincts, attendance, account administration, RBAC, ticket entry, reports,
dashboard, Activity Log, payments or ownership history. No new tables, schema,
constraints, seed changes or dependencies. P3.5 reference review/import stays separately
approved after P3-D and before P4; no compiled PDF import or official-penalty claims.

## 2. Existing data contract and proposed rules

Use dbo.TrafficEnforcers only for enforcer writes:

| Attribute | Existing SQL contract | Application behavior |
|---|---|---|
| TrafficEnforcerID | INT IDENTITY primary key | Generated, immutable internal identity |
| BadgeNumber | VARCHAR(30), required, unique, trimmed | Required; trim, normalize new/corrected badges to uppercase; retain unchanged legacy casing |
| FirstName / LastName | NVARCHAR(60), required | Trim; reject blank, overlength and control characters |
| MiddleName | NVARCHAR(60), nullable | Optional; blank becomes NULL |
| Suffix | NVARCHAR(15), nullable | Optional; blank becomes NULL |
| IsActive | BIT, defaults true | Deactivate only; inactive records remain viewable |
| CreatedAt / UpdatedAt | DATETIME2(0), latter nullable | Database-managed creation and Manila-time successful update timestamp |

Badge uniqueness is case-insensitive under Latin1_General_100_CI_AS_SC and includes
inactive records. Proposed input policy: 1–30 printable ASCII characters containing
at least one letter or digit; reject control characters. This is a project validation
policy compatible with VARCHAR, not an official badge-number rule. Do not impose a
fictional agency prefix or digits-only pattern. Names accept Unicode, spaces,
apostrophes and hyphens rather than an ASCII-only name regex.

Tickets reference TrafficEnforcerID with NO ACTION foreign keys. The inspected
schema/guards have no badge immutability rule. Proposed behavior allows badge and
name corrections on active records while retaining the ID. Historical ticket links
remain unchanged; the schema has no historical enforcer-name/badge snapshots, so
joining history displays corrected current master details. Do not invent snapshots
or promise old text is frozen. Reconfirm deployed metadata before implementation.
Inactive records are read-only, with no reactivation feature in this scope.

## 3. Designer-friendly interfaces

TrafficEnforcersForm: named controls in ordinary .cs/.Designer.cs/.resx files,
parameterless design-time constructor with no SQL access. Show badge, first/middle/
last names, suffix and status in explicit bound columns; internal ID stays internal.
Use a typed trafficEnforcersBindingSource initialized/disposed in the component
container. Preserve DataPropertyName mappings and AutoGenerateColumns=false.

Search controls: exact badge, name contains, Active/Inactive/All status; Search and
Clear. Both text filters combine with AND. Name matches first/middle/last names and
a composed full name; escape LIKE wildcards so input is literal, using parameters.
Default Active; Clear restores defaults. Use stable last-name/first-name/ID ordering.
A scrollable result grid is sufficient for this directory; no new paging feature is
required. Provide result count, empty/loading/error states and Register, View/Edit,
Deactivate and Close actions. Selection controls action availability.

TrafficEnforcerEditForm: badge and four name fields, clear required/optional labels,
status and read-only timestamps when viewing, ErrorProvider, Save and Cancel/Close.
Use TableLayoutPanel/FlowLayoutPanel, sensible anchoring, minimum size, tab order and
scrolling. Keep layout editable in Designer; avoid runtime layout reconstruction.
Dirty-close confirmation applies to ordinary cancellation, not forced logout.
Deactivate requires confirmation; no physical delete. Inactive records open read-only.
After a successful write, refresh the list and preserve selection where practical.

## 4. Architecture and lifecycle

| New file group | Responsibility |
|---|---|
| Models/TrafficEnforcerRecord.cs | Record, edit/search/result contracts and status filter |
| Data/ITrafficEnforcerRepository.cs | Search/read/find-badge/create/update/deactivate contracts |
| Data/SqlTrafficEnforcerRepository.cs | Typed parameters, mapping, safe transactions and original-value guards |
| Services/TrafficEnforcerService.cs | Normalization, validation, session ownership, safe errors and cancellation |
| Forms/TrafficEnforcersForm.* | List, searches, selection and child-editor lifecycle |
| Forms/TrafficEnforcerEditForm.* | Register/view/edit, field feedback and confirmations |
| tests/.../TrafficEnforcerTests.cs, TrafficEnforcerUiTests.cs, TrafficEnforcerSqlTests.cs | Service, STA UI and rollback-only SQL coverage |

Integrate factories in Program.cs, ManilaApplicationContext.cs and MainForm.cs;
wire the existing disabled enforcersButton in MainForm.Designer.cs. Enable it only
with the authenticated service factory. Reuse one owned list and one editor per
module; closing and reopening works. Keep other navigation and artwork intact.

Follow existing session-instance binding, linked cancellation and safe exception
logging patterns. Recheck current session before and after async operations; suppress
late results after logout/close/disposal. Writes also verify the active account and
personnel identity in SQL. Do not store authentication data on enforcer records.
Use original-value comparison for update/deactivation conflicts, including nullable
fields; UpdatedAt alone is insufficient because its precision is one second.
Handle duplicate badges, stale edits, SQL failures and cancelled/uncertain saves
without raw SQL errors or automatic blind retries. Reconcile an uncertain create
by reloading/searching its badge before retry. Provide an active-enforcer lookup
contract for later use, without implementing P4 ticket selection.

## 5. Implementation sequence after approval

1. Inspect Git and deployed schema; capture preservation hashes and database
   fingerprints. Run a fresh baseline build/regression gate and record warnings.
2. Add contracts/repository/service and targeted validation/SQL checks.
3. Add the two Designer-friendly forms and Main/session wiring.
4. Add UI checks and extend Test-ImplementedModules.ps1 with enforcer service/UI
   modes. Extend GridChecks coverage to the new grid; do not weaken earlier tests.
5. Run the complete final P3 test matrix below. Inspect rendered layouts and perform
   an actual Designer edit/save/close/reopen, then rebuild and rerun the gate.
6. Document evidence and request owner manual review. Stop for checkpoint approval;
   neither implementation approval nor test success authorizes publication/next phase.

## 6. Test matrix and data protection

Service: valid registration, required/length/Unicode/badge validation, duplicate
active/inactive badge handling, search combinations, permitted updates, inactive
read-only behavior, stale snapshots, actor/session invalidation, cancellation,
repeat-submit prevention and safe failures.

UI: constructor column/source mappings, populated values in every visible column
(not merely count), search/Clear/status/empty results, selection, validation,
register/edit/view-only modes, deactivation/dirty-close confirmations, refresh,
uncertain save recovery, minimum-size layout, child reuse, logout while a list or
editor is open, and delayed repository completion after close/logout.

SQL: real repository create/read/search/update/deactivate; duplicate badge and
case variants; name/wildcard/injection inputs; unchanged/corrected badge casing;
concurrent-value conflicts; invalid/inactive actor; inactive lookup exclusion;
historical ticket/charge links and counts surviving enforcer edits/deactivation,
including soft-deleted tickets. Existing demo rows are read-only. New fictional
fixtures go only into ManilaTMO_P1A_Verification under explicit rollback-only
transactions and --allow-scratch-writes. Verify database identity before any write;
roll back even on failure. Never reset existing rows to make tests pass. Identity
counters may advance despite rollback; disclose this existing harness limitation.

Proposed commands (not executed for this plan):

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File tools/Test-ImplementedModules.ps1 -IncludeReadOnlySql
dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --enforcers
dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --enforcers-ui
dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --enforcers-sql --allow-scratch-writes
powershell.exe -NoProfile -ExecutionPolicy Bypass -File database/verification/Test-SchemaDictionary.ps1
powershell.exe -NoProfile -ExecutionPolicy Bypass -File database/verification/Test-SqlSyntax.ps1
dotnet run --project tools/ManilaTMO.DatabaseSetup --no-build -- self-test
```

The enforcer flags are planned additions, not existing runnable modes. The gate
rebuilds the full solution and runs P0/P1 connectivity, P2 authentication/UI/personnel
and P3 driver/vehicle/violation service/UI regressions; extend it for enforcers.
Separately run applicable existing auth/personnel/driver/vehicle/violation SQL modes
with their documented scratch-write gates, seeded-scratch behavior tests, both CLI
database verifiers, seed acceptance and DBCC constraints. Compare all-ten-table
existing-row fingerprints and schema metadata before/after. Do not run empty-scratch
or provisioning scripts against populated databases. Record exact executed commands,
exit codes, failures and artifacts in the verification reports.

Known baseline: P3-C publication gate passed all 15 entries with 21 existing build
warnings and zero errors. Those results are historical, not P3-D verification.
Application seed acceptance previously failed for existing driver-value differences;
report the fresh result honestly and preserve data. No new warning may be ignored.

## 7. Manual acceptance and documentation

Request owner review of all four modules: driver searches, vehicle owner selection,
violations and enforcer searches/CRUD; module navigation, validation/confirmation
messages, keyboard order, resizing and logout with protected children open. Perform
Designer layout edit/save/close/reopen checks with no unsaved owner work discarded.
Automated constructor checks do not establish IDE compatibility. Cancel edits to
existing demonstrations; use approved isolated fixtures for persistence review.

After implementation create docs/P3_D_VERIFICATION.md and docs/P3_VERIFICATION.md,
with separate P3-A/B/C/D outcomes, actual commands/results, preservation evidence,
warning inventory, known seed discrepancy and unresolved manual limits. Update
PROJECT_STATUS.md, CHANGELOG.md, README/test instructions and runner manifest.
Review Git diff and assets before requesting commit/push approval.

Planning inspection succeeded using Get-Content, rg, git status/log/rev-parse and
pypdf text extraction. An initial rg targeted nonexistent database/p1-a; corrected
to the actual database scripts. No build, tests, live SQL, application edits or
publication occurred in this planning task. No implementation decisions require an
external official badge standard; the proposed badge/edit rules above await plan
approval. Stop here pending explicit P3-D implementation approval.

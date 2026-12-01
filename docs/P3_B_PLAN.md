# P3-B — Vehicle Registration Management implementation plan

24 November 2026 (Asia/Manila). **Implementation approved.** After reviewing this
plan, the owner stated "I approve the P3-B implementation. The forms should be
editable friendly." This authorizes P3-B implementation, its proposed branch,
documentation and rollback-only tests. It does not authorize commits, pushes,
merges, P3-C/P3-D or P4. Preserve the owner's requirement that every new form be
easy to manually refine in Visual Studio Designer.

Implementation is now delivered on `codex/p3-b-vehicle-registration`, based on
`6aa1dbd`. The sections below retain the approved implementation contract and
planning evidence; proposed work is no longer a claim that implementation is pending.
Actual commands, results and limits are in [P3_B_VERIFICATION.md](P3_B_VERIFICATION.md).
Owner Designer/runtime review and separate checkpoint authorization remain pending.

## 1. Reviewed basis and checkpoint

- The professor's Case_Study_7.pdf requires plate number, vehicle type, color,
  make and Owner License No., plus searches by plate and owner license number.
  These are [CS] requirements. The PDF was read earlier in this conversation.
- System_Planning_Analysis.md §§0.3 D-03, 1.7, 2.1–2.6, 3.2.4, 3.3 and 4.6:
  an owner is an existing Driver; no separate owner registry, ownership transfer
  or history. Deactivation and active-owner registration are approved adaptations.
  The violating driver and registered owner are independent people.
- Original pasted P3-B instructions, P3-A verification and checkpoint repair,
  current DriverService/IDriverRepository, Main navigation and SQL contracts.
- Current branch P3-A, local HEAD and live origin/P3-A both
  6aa1dbd6a20e17a98b9ee502569579cb7195aa95. Implementation checkpoint a6f327a.
  Initial working tree has no tracked changes. Untracked
  docs/Fines_and_Penalties_for_Violations_List.pdf is unrelated and stays untouched.
- Latest recorded full build: 17 warnings, zero errors. Driver UI 10/10 after
  restoring columns omitted by Designer reserialization. Earlier P3-A service
  16/16, SQL 18/18 and P0/P1/P2 regressions passed as recorded. These are existing
  results, not fresh planning-stage test runs.

After implementation approval, propose branch codex/p3-b-vehicle-registration
from 6aa1dbd (recheck HEAD, working tree and branch availability first). Carry the
approved planning documents forward without discarding user work. Create no
checkpoint/publication commit until separately approved.

## 2. Scope and existing schema

Deliver registration, viewing, permitted editing, deactivation, both required
SQL searches and authenticated Main navigation. Use dbo.Vehicles as deployed;
no SQL script/schema/index/constraint changes, packages or production assemblies.

| Column | Existing SQL contract | UI/write behavior |
|---|---|---|
| VehicleID | INT IDENTITY primary key | Internal identity, read-only |
| PlateNumber | VARCHAR(20), required, unique | Normalize new/corrected values; rules below |
| VehicleType | NVARCHAR(50), required | Editable text, no new classification table |
| VehicleColor | NVARCHAR(50), required | Editable text |
| VehicleMake | NVARCHAR(80), required | Editable text |
| OwnerLicenseNumber | VARCHAR(25), required FK to Drivers.LicenseNumber | Select existing active Driver on registration; fixed thereafter |
| IsActive | BIT, default 1 | Active on registration; deactivation action only |
| CreatedAt | DATETIME2(0), Manila-time default | Database-managed, read-only |
| UpdatedAt | DATETIME2(0), nullable | Set on successful change/deactivation |

Plate uniqueness uses Latin1_General_100_CI_AS_SC collation and includes inactive
rows. Required-text and trimmed/nonempty identifier CHECKs already exist.
IX_Vehicles_OwnerLicenseNumber supports owner search. The owner FK and
Tickets.VehicleID FK use NO ACTION for update/delete. Tickets reference VehicleID,
not PlateNumber; they do not snapshot the plate. Existing SQL has no vehicle
plate/owner immutability trigger and does not itself enforce active owners for
new registrations. Application rules must not be described as existing SQL guards.

## 3. Proposed editing decisions — approval required with this plan

1. **Owner fixed after registration.** Display owner license/name/status read-only
   in edit mode and omit OwnerLicenseNumber from UPDATE assignments. This avoids
   adding excluded transfer functionality. A mistaken saved owner has no correction
   workflow in P3-B; do not suggest deleting/reusing the plate as a workaround.
2. **Plate correction allowed only while unreferenced.** An active vehicle may
   have its plate corrected if no Tickets row references it, including soft-deleted
   tickets. Once referenced, make it read-only and reject changes in service and
   guarded SQL. Recheck reference existence at write time in the transaction;
   opening the editor is not sufficient. This preserves historical displayed plates.
   This is a proposed application restriction, not a professor mandate or new trigger.
3. Type, color and make remain editable on active vehicles. Inactive vehicles are
   view-only; no reactivation. Changes to descriptive attributes are not historical
   snapshots and may appear in joined historical views, consistent with the schema.
4. If an existing owner is later inactive, retain and display the relationship.
   Do not deactivate the vehicle automatically. Permit descriptive edits and
   deactivation without requiring an owner transfer; reject a new registration
   using that inactive owner. Do not apply the new-registration rule to old links.

## 4. Forms and workflow

### VehiclesForm

Read-only DataGridView with explicit named columns for plate, type, color, make,
owner license, owner name, owner status and vehicle status. Search fields for
Plate Number and Owner License Number, Search and Clear; Active/Inactive/All
filter (default Active). Buttons: Register Vehicle, View/Edit, Deactivate, Close.
Both searches are exact normalized matches, combined with AND when both supplied.
Blank criteria list the chosen status; Clear resets criteria and status to Active.
Include loading, empty-result and safe failure states; refresh after successful
registration/edit/deactivation. Double-click opens View/Edit. Reuse an open editor
rather than silently replacing unsaved input.

### VehicleEditForm

Two straightforward sections: Vehicle Details (plate/type/color/make) and
Registered Owner (license input, explicit Find Owner action, read-only matched
name/status). Show record status/timestamps for saved records, ErrorProvider,
Save, Reload and Cancel. No separate owner form or in-dialog Driver creation.

For registration, reject blank owner lookup and call the existing session-bound
DriverService.ActiveDriversAsync with the exact identifier. Store the selected
record's canonical LicenseNumber; do not reapply a regular-license regex to all
credential types. If lookup text changes, immediately invalidate the selected
owner/name. Save requires a resolved selection and revalidates owner eligibility
in the database so deactivation after selection cannot permit registration.
Unknown/inactive owners receive clear feedback directing the user to Drivers.

For saved records, load owner details through the vehicle/driver join, including
inactive drivers. Do not use an active-only lookup to load an old relationship.
Deactivate requires confirmation identifying the vehicle and retaining tickets;
update only IsActive/UpdatedAt. Cancel causes no write. Interrupted/uncertain
saves require Reload; an uncertain registration is resolved by exact plate lookup
including inactive records before any retry. Freeze inputs until resolved.

### Designer editability

Ordinary partial Forms with parameterless Designer constructors, explicit named
controls/columns, InitializeComponent and .resx. Keep styling/layout/text/tab order
in Designer code with editable TableLayoutPanel/FlowLayoutPanel containers. No
runtime control-generation loops or custom form base classes. Runtime changes
are limited to binding, business-state enablement and feedback. Keep
AutoGenerateColumns=false as a constructor behavior as well as the initial
Designer definition; P3-A showed that reserialization can drop that setting.
Test named columns and bindings both before and after data binding. Ask for an
actual Designer save/reopen check before acceptance; constructor tests alone do
not establish Designer round-trip compatibility. Preserve all existing artwork.

## 5. Layers, validation and write integrity

- Models: VehicleRecord, VehicleEdit/Create input, VehicleSearch/status and typed
  results. Keep stored attributes distinct from joined owner display fields.
- VehicleService: normalize/validate input, capture session identity, own loaded
  original snapshots, enforce editing decisions and translate safe errors.
- IVehicleRepository/SqlVehicleRepository: explicit typed parameterized SQL,
  async cancellation, bounded timeout, current configuration provider. Support
  create/read/search/update/deactivate and an active-vehicle lookup for later
  consumers; this does not implement a P4 ticket form.
- Reuse DriverService for owner lookup, SessionContext, existing logger and
  Main-owned child lifecycle. Each editor receives fresh session-bound services;
  dispose both vehicle and owner-lookup services when closing.
- Plate rule: trim outer whitespace, uppercase, require 1–20 printable ASCII
  characters with at least one letter/digit; preserve interior spaces/punctuation.
  No universal Philippine plate mask and no separator stripping. This is a
  project storage/input rule, not official plate verification. AB C and ABC remain
  distinct identifiers. Apply the same normalization to plate search/corrections.
- Required type/color/make: trim, reject controls/blank values, enforce SQL lengths,
  preserve Unicode. No unapproved restrictive enumeration or reference table.
- Owner: required existing Driver, stored canonical identifier <=25, active at
  registration time. No organization/unlicensed-owner registry. The selected
  owner does not constrain the future ticket's independent violating driver.
- Unique plate constraint is authoritative, including inactive rows. Translate
  2601/2627 to duplicate feedback, 547 to safe relationship/rule feedback. Preserve
  the user's inputs on validation failure; never expose raw SQL values/errors.
- Writes check active actor account/personnel identity and original field values
  (including case-sensitive comparison where needed). Avoid relying solely on
  second-resolution UpdatedAt. A conflict causes reload, not an overwrite.
- Create verifies/locks active owner inside the write transaction through commit.
  Plate-correction eligibility is guarded in the same transaction with the update;
  a concurrent ticket reference must not slip between the check and write. Test
  locking/race behavior with separate scratch connections where practical.
- Deactivation does not touch Drivers, Tickets or TicketViolations. Do not
  cascade inactivity or require an active owner for historical access. Future
  active-vehicle lookup filters vehicle status; owner is not the violating driver.
- Logout/close cancels pending lookup/search/save, suppresses late results and
  closes nested windows; old service instances cannot adopt a later login.
  Cancellation cannot promise to undo a database commit already completed;
  uncertain write results must be reconciled by reload, without automatic retries.

## 6. Proposed files

All implementation paths are under the existing single application/test projects.

| New files | Purpose |
|---|---|
| src/ManilaTMO.WinForms/Models/VehicleRecord.cs | Records, inputs/search/results |
| src/ManilaTMO.WinForms/Data/IVehicleRepository.cs, SqlVehicleRepository.cs | Vehicle SQL contract and implementation |
| src/ManilaTMO.WinForms/Services/VehicleService.cs | Business rules/session handling |
| src/ManilaTMO.WinForms/Forms/VehiclesForm.cs, .Designer.cs, .resx | Vehicle list/search |
| src/ManilaTMO.WinForms/Forms/VehicleEditForm.cs, .Designer.cs, .resx | Register/view/edit |
| tests/ManilaTMO.SmokeTests/VehicleTests.cs, VehicleSqlTests.cs, VehicleUiTests.cs | Verification modes |
| docs/P3_B_VERIFICATION.md | Actual implementation results, created after implementation |

Modify Program.cs, ManilaApplicationContext.cs, MainForm.cs and only necessary
MainForm.Designer.cs event wiring to enable Vehicles. Extend smoke Program.cs
dispatch and relevant navigation tests; update both READMEs, this plan,
PROJECT_STATUS.md and CHANGELOG.md. Reuse P3-A owner lookup without rewriting
driver validation or geography. No original planning/PDF, database-script,
configuration, account, package or asset changes are proposed.

## 7. Verification and acceptance after approval

Service tests: normalization, required/length/character rules, owner resolution
invalidation, unknown/inactive owner, plate/owner editing restrictions, inactive
view/deactivation, conflicts, safe failures, overlap, cancellation and stale login.

SQL tests must use real production repository queries with new synthetic fixtures
in ManilaTMO_P1A_Verification, rollback only. Gate by actual database name and
explicit --allow-scratch-writes. Never modify existing demo records. Verify:

1. Valid registration and exact mapping of all fields/timestamps.
2. Duplicate normalized plates, including casing and inactive records.
3. Unknown/inactive owners and owner deactivation between selection and save.
4. Both mandatory searches and combined filters with real rows; injection-shaped
   strings remain literal parameters.
5. Permitted updates, unchanged owner, unreferenced plate correction, rejection
   after any ticket reference (including deleted tickets), original-value conflicts.
6. Existing inactive owner still displays and does not prevent descriptive edits.
7. New fixture ticket whose violating driver differs from registered owner.
8. Vehicle deactivation preserves linked tickets/charges and excludes active-only
   lookup. This establishes the contract, not actual P4 ticket selection.
9. Active actor checks, FK/unique handling, unavailable SQL endpoint, transaction
   rollback and the two race-sensitive guards above.
10. Compare every existing value in all ten tables before/after, including before
    fixture rollback. No fixture residues or commits; scratch identity counters
    may advance. Separate concurrency fixtures/connections must also roll back.

UI tests: Designer constructors/disposal; named column bindings before/after
loading; register/edit/inactive modes; owner lookup and invalidation; search/clear;
validation; immutable owner/referenced plate; Main child reuse, logout with dirty
editor or pending lookup; default/minimum captures and resizing/tab order.

Planned commands (not executed during planning):

```powershell
dotnet build ManilaTMO.sln --no-restore --no-incremental -c Debug
dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --vehicles
dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --vehicles-ui
dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --vehicles-sql --allow-scratch-writes
```

Add these new modes only during approved implementation. Run existing driver
service/SQL/UI, personnel service/SQL/UI, authentication offline/SQL, P2-B UI and
P0/P1 --sql --sql-failure regressions. Run schema dictionary/SQL syntax, setup
self-test, populated-scratch rollback and both databases' read-only SQL/CLI
acceptance checks. Sequence SQL mutation suites to avoid conflicting fingerprint
observations. Compare fresh build warnings with the recorded 17; explain any change.

Request owner review of both forms in Designer (including save/reopen), runtime
owner lookup/search/edit/deactivation confirmations, layouts and logout. Avoid
saving demo-record changes merely for testing. Record actual commands, failures,
limits and owner feedback in P3_B_VERIFICATION.md; do not claim unrun checks pass.
Then present Git changes and request separate commit/push approval. Stop before P3-C.

## 8. Planning evidence and open decisions

Executed read-only Git status/history, targeted document/source/schema reads,
and `git ls-remote --heads origin refs/heads/P3-A` (exit 0, matches 6aa1dbd).
No build/test, live SQL, schema/data mutation, branch creation, staging, commit,
push or merge during this planning task. Documentation-only whitespace check is
performed after saving this plan. Existing verification evidence is historical.

Approve or revise the fixed-owner rule, referenced-plate restriction, printable
ASCII normalization rule and exact-match search behavior before implementation.
No official plate-format claim or ownership correction/transfer workflow is implied.
Plan approval must explicitly authorize P3-B implementation; later phases remain
separately gated.

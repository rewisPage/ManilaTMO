# P3-A Driver Management — approved implementation plan

23 November 2026 (Asia/Manila). Owner approved the plan presented in chat and
implementation of P3-A only, including its proposed development branch,
documentation and rollback-only scratch tests. Additional owner requirement:
make both forms easy to manually refine in the Visual Studio WinForms Designer.
On 24 November the owner confirmed form review and approved the local P3-A
checkpoint commit. P3-A is complete; no push, merge, P3-B/P3-C/P3-D or P4 authorization.

## Checkpoint and scope

Start from P2-C publication commit 8e76788, retaining implementation 80cf8da.
Use codex/p3-a-driver-management. The untracked fines PDF is owner material and
must remain untouched. Preserve all existing assets, forms, resources, schema,
accounts and demonstration rows. Planning full build passed with 17 existing
warnings (7 CS8600, 10 CS0414), zero errors. Both live COMPLETE schema checks
passed with 42,030 rows each. Initial restricted Git/SQL access failed; normal
access retries passed. Implementation results belong in P3_A_VERIFICATION.md.

## Implementation contract

- DriversForm: read-only grid, exact license, literal partial surname and exact
  calculated-age SQL searches; combined criteria use AND. Active/Inactive/All
  filter, Search/Clear, Add, View/Edit and confirmed Deactivate. Default Active.
- DriverEditForm: identity/personal/address/contact sections, required DOB and
  calculated read-only age, ErrorProvider, Save/Cancel/reload. License immutable;
  inactive records view-only. No reactivation or permanent deletion.
- Use existing Drivers/LicenseTypes/GeographicLocations and all approved fields.
  No stored Age, extra table, migration, package, account or ticket UI.
- Professional/Non-Professional: trim/uppercase then A00-00-000000 regex.
  Disclose deviation from professor's 12-numeric-character requirement.
- Student/Conductor: provisional 1–25 ASCII letters/digits/spaces/hyphens with
  at least one alphanumeric; trim/uppercase. Not official LTO verification.
- Service validates required fields, schema lengths, optional contacts, four
  ASCII ZIP digits, active license type, nonfuture DOB and complete geography.
  Names support Unicode; no invented legal minimum age or restrictive gender/
  civil-status enumeration.
- One Manila as-of date per operation; C# and SQL subtract one year before the
  birthday using month/day comparison. February 29 advances March 1 in non-leap
  years. SQL age filtering must agree with displayed age.
- Extend existing IGeographyRepository/SqlPersonnelRepository for province
  choices and province-filtered cities; preserve P2-C methods. Region -> Province
  where applicable -> City/Municipality -> Barangay; null-province cities remain
  available. Validate selected hierarchy in service/data layers.
- DriverService owns validation/session/error handling; SqlDriverRepository owns
  typed parameterized async SQL. Preserve immutable license trigger, uniqueness,
  FKs and timestamps. Original-value guards detect concurrent updates. Deactivate
  changes only IsActive/UpdatedAt; vehicle/ticket/charge relationships survive.
- Per-window services capture session identity, cancel on logout/disposal, reject
  stale sessions, and suppress late results. Writes check active actor identity.
  Uncertain writes require reload. Active-only lookup supports future consumers;
  actual P4 ticket selection is deferred and cannot be claimed tested now.
- Enable only Drivers navigation. Main owns/disposes protected child windows.

## Designer editability

Use ordinary partial Form classes, parameterless constructors, explicit named
controls/columns/components, .Designer.cs InitializeComponent and .resx files.
Put layout, styling, control text and tab order in Designer code, not runtime
control-generation loops or service code. Use editable layout containers with
scrolling where needed. Runtime changes are limited to data, state and feedback.
Keep both forms independent of custom base forms or custom controls. Document
where the owner can alter layout without changing business behavior.

## Files and verification

Add Models/DriverRecord.cs; Data/IDriverRepository.cs and SqlDriverRepository.cs;
Services/DriverService.cs; DriversForm and DriverEditForm .cs/.Designer.cs/.resx;
DriverTests, DriverSqlTests and DriverUiTests in the existing console harness.
Extend shared geography contract/implementation and affected test fakes. Wire
Program, ManilaApplicationContext and MainForm with minimal Designer event edits.

Test valid create, required/length/contact errors, duplicate/inactive identifiers,
all credential types, real SQL searches, ordinary/leap birthday boundaries,
allowed updates, immutable identifiers, bad geography, deactivation/historical
references, active-only lookup, actor/session boundaries, conflicts and safe SQL
failure. Scratch mutations use new synthetic fixtures and rollback; no demo-row
changes. Compare existing table data before/after; identity counters may advance.
UI checks cover constructor/disposal, search/clear, validation, cascades, layout,
navigation, logout and pending operations. Run applicable P0/P1/P2 regressions,
schema/integrity checks and full build; record actual failures and limits.

Owner Designer/runtime review is required before full acceptance. Create
P3_A_VERIFICATION.md, update status/changelog/readmes, present Git changes, request
approval before commit/push, and stop before P3-B.

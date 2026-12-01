# P3-A verification — Driver Management

23 November 2026 (Asia/Manila).

**P3-A complete: implementation and automated verification passed, and the owner
confirmed form review on 24 November 2026.** The owner explicitly approved the presented plan and
P3-A implementation, adding a requirement for forms that are easy to refine
manually. P3-B/P3-C/P3-D/P4 are not started or authorized. The owner approved the
local checkpoint commit on 24 November; push and merge remain unauthorized.

## Delivered scope

- DriversForm: actual SQL searches by exact normalized license, literal partial
  last name and correctly calculated age; combined criteria use AND. Active,
  Inactive and All filters, Clear, Add, View/Edit and confirmed Deactivate.
- DriverEditForm: all required driver fields, optional names/address/contact
  fields, DOB picker with deliberate date selection, calculated age, field-specific
  ErrorProvider feedback, Save/Reload/Cancel and unsaved-change confirmation.
- Professional/Non-Professional identifiers use A00-00-000000. Student/Conductor
  identifiers use the approved provisional 1–25 letters/digits/spaces/hyphens rule,
  including at least one letter/digit. New identifiers are trimmed/uppercased.
  No official LTO validation claim. The professor's 12-digit deviation is disclosed.
- Shared P2-C geography repository extended for province choices, filtered cities
  and hierarchy validation. Existing P2-C methods/forms stay intact. NCR bypasses
  province choice; other null-province cities remain available. No runtime API.
- DriverService owns validation, session binding, age rules and safe results;
  SqlDriverRepository owns typed async parameterized SQL. Every operation uses
  the existing local configuration. Original-value comparisons detect conflicts,
  including case-only changes; mutations check the active account/personnel pair.
- License updates are absent from UPDATE statements. Deactivation updates only
  IsActive/UpdatedAt and keeps vehicle/ticket/charge relationships. Inactive drivers
  are view-only and excluded from the active lookup contract. No reactivation or
  hard-delete operation, new schema, dependency, account administration or ticket UI.
- Manila date captured per search; SQL/C# month/day age comparisons agree.
  Feb 29 advances March 1 in non-leap years. No stored Age or legal-age rule.
- Main opens/reuses an owned Drivers window with owned editor; logout disposes
  nested children and cancels work. Services cannot adopt a later login, and late
  completions cannot update disposed UI. Uncertain saves require reload; uncertain
  creates are checked by exact license lookup before another save is offered.

## Designer editability

Both forms are ordinary partial Forms with parameterless Designer constructors,
explicit named fields/controls, InitializeComponent, .Designer.cs and .resx files.
There are no custom base forms, runtime layout generators, or service-created UI
controls. Grid columns are named Designer fields with AutoGenerateColumns=false.
Layout, font, color, captions, docking, sizes, tab order and event wiring reside
in the Designer files. Runtime code changes data/state/feedback only.

In Visual Studio, open DriversForm.cs or DriverEditForm.cs with View Designer.
Use Document Outline to select rootLayout, searchPanel/actionsPanel, or
scrollPanel/fieldsPanel. Edit table row/column styles and ordinary control
properties. DriverEditForm keeps actions outside its scrolling field panel;
minimum-size content scrolls. DriversForm permits horizontal grid scrolling.
Keep control names/event handlers and DataPropertyName bindings when refining
appearance. Read-only identity and inactive-state behavior are business rules.
Existing Main/checker/Login/personnel layouts, artwork and resources are retained.

## Commands actually executed

Working directory: C:\Users\A. Alberto\Documents\ManilaTMO.
All successful commands below exited 0. SQL used normal Windows authentication.
The repository's console harness is not a dotnet test project.

| Command | Result |
|---|---|
| `git switch -c codex/p3-a-driver-management 8e76788` | Initial sandbox attempt failed creating .git/index.lock (permission denied); approved normal-access retry succeeded |
| `dotnet build ManilaTMO.sln --no-restore --no-incremental -c Debug` | First and final full builds passed: 17 existing warnings, 0 errors |
| `dotnet build ManilaTMO.sln --no-restore -c Debug` | Intermediate incremental build passed, 0 warnings/0 errors reported; this does not replace the full-build warning baseline |
| `dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --drivers` | Initial 15/15; final 16/16 after adding field-specific contact-error coverage |
| `dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --drivers-sql --allow-scratch-writes` | Initial 17/17; final 18/18 after adding direct FK/ZIP constraint rejection coverage |
| `dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --drivers-ui` | 10/10 on initial and final runs |
| `dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --drivers-sql` | Expected exit 1: missing scratch-write opt-in rejected before database access |
| `dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --auth` | 24/24 |
| `dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --auth-sql --allow-scratch-writes` | 13/13 |
| `dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --personnel` | 15/15 |
| `dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --personnel-sql --allow-scratch-writes` | 14/14 |
| `dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --personnel-ui` | 8/8 |
| `dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --ui` | 12/12, including all three process-exit probes |
| `dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --sql --sql-failure` | 15/15 |
| `powershell.exe -NoProfile -ExecutionPolicy Bypass -File database/verification/Test-SchemaDictionary.ps1` | 107 columns/10 tables, PK/FK/UQ declarations passed |
| `powershell.exe -NoProfile -ExecutionPolicy Bypass -File database/verification/Test-SqlSyntax.ps1` | 16 SQL files, 93 embedded batches, 2 parser checks passed |
| `dotnet run --project tools/ManilaTMO.DatabaseSetup --no-build -- self-test` | 20/20 |
| `sqlcmd -S '.\SQLEXPRESS' -E -C -b -i database/verification/003_seeded_scratch_behavior.sql -v AllowDatabaseChanges=ALLOW` | 4/4 rollback cases |
| `git diff --check` | Passed; line-ending notices only |

Executed both commands below for each of ManilaTMO_P1A_Verification and ManilaTMO:

```powershell
sqlcmd -S '.\SQLEXPRESS' -E -C -b -i database/p1-b/030_verify.sql -v DatabaseName=$verificationDatabase
dotnet run --project tools/ManilaTMO.DatabaseSetup --no-build -- verify $verificationDatabase
```

Both targets passed complete schema, seed values/counts, DBCC integrity, all
geographic fields against the pinned CSV, and supported account-hash format.
Each still contains 42,030 rows: 42,010 geographic locations, four license types,
two drivers, two vehicles, three violations, two personnel, two enforcers, two
accounts, one ticket and two charges. Demo ticket fictional total remains 350.00.
Hash-format verification does not establish password knowledge; no new private
owner-password demonstration was performed in P3-A.

Full builds preserve seven CS8600 resource-cast warnings (four ConnectionCheckForm,
three LoginForm) and ten CS0414 unused PersonnelDirectoryForm Designer-column
fields. No new warnings. No failing implementation test run occurred. The expected
gate refusal and initial Git sandbox failure above are not hidden. Planning-stage
restricted Git/SQL failures and successful retries are recorded in P3_A_PLAN.md.
Static SQL parsing covers the existing scripts; new composed repository SQL was
verified by actual execution in rollback-only fixtures.

## Evidence and data protection

Ignored local directories under tmp/:

| Check | Evidence directory |
|---|---|
| Driver service final | p3-a/128292dd214c4f528f54c366f2504320 |
| Driver SQL final | p3-a/3fa1e981c1da4e6cbf4857c7ac18da15 |
| Driver UI final/captures | p3-a/18b6326c77584cc7bfa91dc456bb1b63 |
| Driver UI initial/captures visually reviewed | p3-a/2c0c3f734fce494a8440e0c3f7e1bef9 |
| Personnel service | p2-c/09950899bbcc42a690e9d236cc341938 |
| Personnel SQL | p2-c/fcde23a2c39b4e63ad1f139c92120fd1 |
| Personnel UI | p2-c/4270ffc0cf5e4a15bd7a3ee71f5e682b |
| Authentication offline | authentication-tests/43a23c19551444f993f5e92eb691b4a9 |
| Authentication SQL | authentication-tests/9dfb1df42b4c4758837f667141688ae2 |
| P2-B UI | p2-b/e7141aea5ac149faac0a57d39713d786 |
| P0/P1 smoke | smoke-tests/dab1f17858374e83be87bb81435bb4ba |

Driver SQL tests create only new synthetic scratch records within transactions.
They compare every existing value in all ten tables before rollback, then compare
the complete scratch and application data after rollback. No fixture is committed,
and no existing demonstration row is changed. Scratch identity counters can
advance. Actor-account fixtures cannot authenticate and are rolled back; there is
no provisioning/password reset. Credential values/fingerprints are not printed.

SQL coverage includes real application reads, both regular and provisional types,
case-insensitive duplicate rejection, all required searches/literal wildcard
escaping, ordinary and leap birthday boundaries, province/null-province paths,
invalid hierarchy/foreign-key/ZIP values, allowed updates, nullable fields,
case-only concurrent changes, inactive/mismatched actors, immutable license trigger,
deactivation with new linked vehicle/ticket/charge fixtures, active-only lookup,
and safe unavailable-endpoint handling. Existing P0/P1/P2 checks also pass.

UI tests use synthetic in-memory data, a real STA WinForms message loop and named
controls. They cover creation/editing/validation, search/clear, inactive view,
geographic cascades, child reuse, dirty-editor logout, late-result suppression,
load-failure retry, Designer constructors and repeated disposal. Default/minimum
captures show readable controls with scrolling as designed. No layout changes
were made between the visually reviewed capture and final UI capture.

## Manual acceptance and remaining limits

The owner stated on 24 November: **"I reviewed the forms, I approve committing
the P3- A checkpoint."** This closes the pending overall form-review item. The
response does not separately establish a pass for each Designer/runtime action.
The requested checklist is retained below for reference:

1. Open DriversForm and DriverEditForm in Visual Studio Designer; select, move,
   resize/style controls and grid columns, and confirm ordinary Designer editing.
2. Sign in privately; open Drivers; verify license, surname and age searches,
   status filtering, Clear and existing driver display.
3. Review registration/edit controls, calculated age, province cascades, validation
   messages and immutable license. Inspect default/minimum layouts and tab order.
4. Check unsaved-change and deactivation confirmation dialogs. Cancel when using
   existing demo records; persistence/deactivation are already tested on scratch.
5. Log out with a driver editor open and confirm the protected windows close.

Owner overall form acceptance is recorded; an individual Visual Studio Designer
round-trip result is not claimed. High-DPI/multiple-monitor/screen-reader behavior and interactive
confirmation-button clicks remain unverified manually. A stored DOB earlier than
the WinForms DateTimePicker minimum cannot be edited in this form; it produces a
safe message and disables Save. No such seeded DOB exists. Student/Conductor
official masks remain unresolved. New P4 transaction selection is not implemented;
only the active-driver lookup contract is verified here.

Git branch is codex/p3-a-driver-management, based on 8e76788. P2-C implementation
80cf8da remains in its history. Only P3-A source/tests/integration/documentation are
changed. The pre-existing untracked fines PDF is untouched. Original planning/PDF,
SQL scripts, configuration, packages, assets and existing .resx files are unchanged.
The owner approved staging and committing this P3-A checkpoint on 24 November.
The commit is titled `Complete P3-A driver management checkpoint`. No push or
merge is authorized; progression to P3-B requires separate approval.

## 24 November checkpoint follow-up

Recorded owner review/commit approval and updated the handoff, plan, changelog and
readmes. Staged inspection exposed owner/Visual Studio-reserialized Designer files
and trailing whitespace in their comments. Preserved that output and normalized
trailing whitespace only; comparison with `git diff --ignore-space-at-eol
--exit-code` confirmed that cleanup was whitespace-only.

Fresh `dotnet build ManilaTMO.sln --no-restore --no-incremental -c Debug` initially
passed with 25 warnings/zero errors: eight additional unused DriversForm column
fields. `dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --drivers-ui`
then failed 9/10. Inspection confirmed the Designer output had omitted column
initialization, bindings and AutoGenerateColumns=false. Restored the eight approved
Designer columns without replacing the owner's other layout/resource changes.
The constructor also retains the non-browsable AutoGenerateColumns behavior across
Designer reserialization. No test assertion was weakened or removed.

The same full build then passed with the original 17 warnings/zero errors, and
the same UI command passed 10/10. Failed evidence: tmp/p3-a/a00899cd387542399f95f80e279307d5/;
successful checkpoint evidence: tmp/p3-a/41e9addc259545b88baecc899673a334/.
Other suites were not rerun; no data/service/authentication behavior changed and
no database command ran. Actual Designer round-trip after this repair remains
unverified; preserve named columns during future visual refinement.

An initial documentation patch failed its context check without changing files;
the corrected patch succeeded. The initial staged whitespace check exited 2 on
the Designer comments; corrected files are rechecked before committing. Git scope
checks cover the 27 P3-A project files. The unrelated fines PDF and ignored
test/build output are excluded.
An initial ripgrep inspection used a Windows-incompatible wildcard path and failed;
the corrected `rg -n 'PasswordHash|BEGIN PRIVATE KEY|api[_-]?key'
tests/ManilaTMO.SmokeTests -g 'Driver*.cs'` inspection succeeded. Its only match is
the non-login rollback-fixture account INSERT, not a stored credential.
Another wildcard inspection of DriversForm files had the same Windows path
limitation; explicit Get-Content paths supplied the required source inspection.

## 2026-11-24 - P3-A GitHub publication completed

Owner explicitly requested publication under the new checkpoint branch P3-A.
Created P3-A from a6f327a (Complete P3-A driver management checkpoint).
`git push --set-upstream origin P3-A` succeeded; `git ls-remote --heads origin
refs/heads/P3-A` confirmed a6f327a24e87c2abf6fcae4e5a12eb8b6d14d14c.
The local branch tracks origin/P3-A at https://github.com/rewisPage/ManilaTMO/tree/P3-A.
This publication record is saved in a follow-up documentation commit. Earlier
push-unauthorized statements describe the state before this explicit approval.
No application changes, database operations, test reruns, merge or P3-B work.
The unrelated untracked fines PDF remains untouched and excluded.

## 27 November — recurring blank driver grid repaired

The owner requested investigation after the 24 November repair was interrupted,
explicitly excluding P3-C. Reviewed the P3-A implementation, checkpoint review and
publication entries in CHANGELOG.md, the P3-A plan and this report. On resumption
the working branch was already `P3-A` at `6aa1dbd`, with uncommitted P3-B work and
partial driver repair edits. No branch switch, staging, commit, push or merge was
performed; all unrelated work and assets were retained.

### Cause and completed correction

The original screenshot showed `2 driver(s)` but no column headers or rows.
The earlier inspection confirmed missing creation/configuration/AddRange for all
eight columns, while the constructor still disabled automatic column generation.
The query succeeded, but the grid had no display columns. The 24 November
checkpoint record documents the same Designer reserialization symptom. Its
restoration was tested at runtime, but no Designer save/reopen was then verified.

The interrupted tool edits had persisted on disk even without an owner IDE save.
They restored the columns and introduced `driversBindingSource` with the
DriverRecord type. Finished and verified this typed Designer binding, retaining
the explicit editable columns and updating the BindingSource when searches finish.
There is no runtime column-generation loop or form-layout replacement.

The unfinished change also caused a separate close/logout error: disposing the
BindingSource clears its currency manager and raises grid SelectionChanged before
grid teardown finishes. The handler accessed DataBoundItem on a stale row and
threw IndexOutOfRangeException. Added an early guard for closed/disposing/disposed
forms before accessing selection. Existing close/logout tests exercise this path.

Driver UI tests now verify the design-time source type, all eight DataPropertyName
bindings and actual license/name/age cell values. Thread exceptions fail tests
instead of leaving a modal error dialog open. A separate `--drivers-ui-sql` mode
checks real application rows in the displayed grid without performing any write.
It uses an in-memory test session and is not a private login/password test.

### Actual Designer verification

Opened the existing solution in installed Visual Studio 2026. DriversForm showed
all eight headers and `driversBindingSource` in the component tray. Saved the form,
closed its Designer tab, reopened DriversForm from Solution Explorer, inspected
the retained headers, saved again and closed that tab. Inspection of the generated
file after both saves confirmed column construction, AddRange, bindings and
AutoGenerateColumns=false remained present. Retained Visual Studio's generated
ordering and `.resx` component-tray metadata. Normalized only trailing comment
whitespace afterward; no behavioral change. This supersedes the earlier unverified
save/reopen limitation specifically for this driver list on VS 2026. VS 2022 and
other DPI/monitor configurations were not tested.

### Commands and observed results

| Command/action | Result |
|---|---|
| `dotnet build ManilaTMO.sln --no-restore --no-incremental -c Debug` | Initial and final full builds: 17 existing warnings, zero errors |
| `dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --drivers-ui` | Initial resumed run stalled after two checks; interrupted with Ctrl+C. After adding DataError propagation, another run stalled and was interrupted. After enabling thrown thread exceptions: 8/10, exposing teardown errors. After guard: 10/10; final post-Designer run also 10/10 |
| `dotnet build tests/ManilaTMO.SmokeTests --no-restore -c Debug` | Diagnostic harness rebuilds passed, zero errors |
| `dotnet build ManilaTMO.sln --no-restore -c Debug` | Repair build passed, 17 existing warnings, zero errors |
| `dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --drivers` | 16/16 |
| `dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --vehicles-ui` | 12/12 regression checks |
| `dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --drivers-ui-sql` | 1/1 read-only grid integration check; Active 1, All 2, Inactive 1, with bound cell values verified |
| `git diff --check` | Passed; only Git LF-to-CRLF notices |

Live SQL grid verification ran with normal Windows authentication outside the
restricted sandbox. It queried existing application data only. No database writes,
schema changes, account changes or seed resets were performed. Write-related SQL
suites were not rerun because this correction is confined to UI binding/lifecycle;
their prior results remain historical. Full-build warnings remain the existing
seven CS8600 resource casts and ten CS0414 personnel-column fields.

Evidence under ignored `tmp/`:

- Diagnostic 8/10: `p3-a/2c3eb90fe84048bc8868587cbd38f5f7`.
- First repaired UI 10/10: `p3-a/fdbdbf2d17694c43aa7809630908deb2`.
- Final driver service: `p3-a/7d01c5a4406e40589fd26846d4f8876c`.
- Final driver UI/captures: `p3-a/505e4f01621b464c8b4d0b14301d3d03`.
- Read-only live grid: `p3-a/20b813a0ce3a49f084d603b2b6d646e4`.
- Vehicle UI regression: `p3-b/c841b407fc404722861d3c8c7b33d5ec`.

The final synthetic runtime capture was visually inspected and shows populated
columns. The earlier 24 November missing-column reproduction remains in
`p3-a/5721f0163a244cd0a60dc8f1a976b513` (7/10). Its subsequent interrupted run
`p3-a/06f43859889047c3beb2f7e767bf9126` recorded only two checks and is not a pass.
Files and rebuilt binaries are saved. No P3-C work was started.

## 27 November — repair publication approval

Owner approved committing and pushing the fixed files to branch P3-A. Publication
is restricted to this driver-grid repair and its tests/documentation. Existing
uncommitted P3-B implementation remains outside the checkpoint; no merge or P3-C
work is authorized. The exact checkpoint is identified by the Git commit titled
`Fix driver grid binding and preserve Designer columns`.

Before publication, exported the exact staged P3-A tree with `git checkout-index`
to ignored `tmp/p3-a-checkpoint-validation-20261127`, excluding local P3-B code.
`dotnet restore ManilaTMO.sln --ignore-failed-sources` succeeded from available
packages. `dotnet build ManilaTMO.sln --no-restore -c Debug` passed with zero
errors and three NU1900 warnings: NuGet vulnerability data was unavailable, so
the dependency vulnerability lookup was not verified. From that isolated tree,
`dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --drivers` passed
16/16 and the same command with `--drivers-ui` passed 10/10. Evidence is in its
`tmp/p3-a/cc155d85779c4890b581148ec7386f98` and
`tmp/p3-a/eb20e8121cb94d7f9a0d32fb5eb18944` directories. `git diff --cached --check`
passed, and SHA-256 comparison confirmed staging had not changed any working file.

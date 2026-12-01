# P3-B — Vehicle Registration verification

24 November 2026 (Asia/Manila).

## Authorization and outcome

The owner stated: **"I approve the P3-B implementation. The forms should be
editable friendly."** Implemented the approved P3_B_PLAN.md on
`codex/p3-b-vehicle-registration`, based on published P3-A `6aa1dbd` (implementation
`a6f327a`). P3-B code and automated verification are complete. Owner Designer/runtime
review remains pending. No P3-B staging, commit, push or merge was performed;
P3-C/P3-D/P4 remain unauthorized and unstarted.

Full Debug build passes with 17 pre-existing warnings and zero errors. Vehicle
checks pass 15/15 service, 20/20 SQL and 12/12 UI. Relevant driver, personnel,
authentication and startup/UI regressions pass. Both databases retain 42,030 rows.
All-ten-table fingerprints confirm P3-B preserved existing data.

One legacy acceptance check does **not** pass: application `ManilaTMO` no longer
matches all original demonstration driver values. The SQL seed verifier exits 1
with SQL 51120. Read-only comparison identifies MobileNumber, IsActive and UpdatedAt
differences, one row per field, without printing the values. These differences
were already present at the start of the P3-B SQL suite and were preserved. Their
origin was not established. Application DBCC reports zero constraint failures;
schema, geography and account-format checks pass. Scratch SQL seed acceptance
and both setup-tool CLI verifiers pass. No reset or seed overwrite was attempted.

## Implemented behavior

- Main enables Vehicles only with its authenticated service factories. It reuses
  the owned vehicle list; the list reuses one register/edit child. Logout disposes
  nested windows, cancels operations and prevents stale results adopting a new login.
- VehiclesForm searches exact plate and exact owner license/permit, combined with
  AND; Active/Inactive/All defaults to Active. Clear resets both fields and status.
  Its eight explicit columns show plate, type, color, make, owner license, owner
  name, owner status and vehicle status.
- VehicleEditForm registers against an existing active driver found through the
  P3-A exact active-driver lookup. Blank lookup does not load every driver.
  Changing the input invalidates the owner selection. SQL rechecks active owner
  eligibility in the registration transaction; there is no owner-creation popup.
- Plates are trimmed/uppercased with interior spaces and punctuation retained;
  1–20 printable ASCII characters and at least one alphanumeric character are
  required. Type/color/make are required, trimmed and limited to deployed lengths.
  No universal plate mask or official registration verification is claimed.
- Registered owner is immutable. Active vehicles allow type/color/make edits.
  Unreferenced plates can be corrected; any ticket reference, including deleted
  tickets, protects the plate. Descriptive edits preserve a protected legacy plate's
  exact stored casing. Inactive vehicles are view-only, with no reactivation action.
- Owner inactivity does not cascade to vehicles or block descriptive edits and
  deactivation. Deactivation retains ticket/charge relationships. Registered owner
  and violating driver are independently represented and tested.
- SQL uses typed parameters, captured actor eligibility, byte-sensitive original
  field comparisons and bounded commands. Conflicts and uncertain saves require
  reload. An uncertain new registration searches its exact plate across all statuses
  before allowing another attempt. Fields freeze during lookup/load/save.
- Duplicate errors identify the plate without exposing SQL details; relationship,
  cancellation and operational failures use safe messages and value-free logs.

## Designer editing

Both forms use conventional `.cs`, `.Designer.cs` and `.resx` files with
parameterless constructors. Layout/styling, named controls, tab indices, docking,
tables/groups and explicit columns are in `InitializeComponent`; there is no
runtime control-generation loop or custom drawing. Services and SQL are separate.
The list constructor also sets the behavioral `AutoGenerateColumns=false` property,
which Visual Studio previously omitted when reserializing the P3-A grid.

Open `VehiclesForm.cs` and `VehicleEditForm.cs` using **View Designer**. Document
Outline exposes `rootLayout`, `searchPanel`, `actionsPanel`, `scrollPanel`,
`fieldsPanel`, `vehicleDetailsGroup`, `vehicleDetailsLayout`, `registeredOwnerGroup`
and `ownerLayout`. Change appearance through Designer; retain names, event wiring
and each column's DataPropertyName. Use the grid's Edit Columns dialog for columns.
After saving/reopening Designer, rebuild and rerun `--vehicles-ui` to catch omitted
columns/bindings. Constructor tests are not proof of an actual IDE round-trip.

Default list, registration, protected-plate edit and minimum inactive-editor PNGs
were visually inspected. Fields/buttons are readable; minimum editor size uses an
enabled outer scroll panel while inactive contents remain disabled. Tests confirm
column count/bindings before and after real binding. Existing owner-edited forms,
logos, images, resources, appsettings, packages and SQL scripts were preserved.

## Commands actually executed

All commands ran from the repository root. The test project is a console harness,
not an xUnit/dotnet-test project. SQL commands ran with normal Windows authentication
outside the restricted sandbox. Mutation suites were sequenced to avoid overlapping
fingerprint observations; service/UI checks used synthetic repositories.

| Command | Result |
|---|---|
| `git switch -c codex/p3-b-vehicle-registration` | Branch created from P3-A checkpoint |
| `dotnet build ManilaTMO.sln --no-restore -c Debug` | Initial and repair builds passed; full compile retains 17 existing warnings |
| `dotnet build ManilaTMO.sln --no-restore --no-incremental -c Debug` | Final full build: 17 warnings / 0 errors |
| `dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --vehicles` | Initial 14/14; final 15/15 after adding protected legacy-plate case |
| `dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --vehicles-ui` | Initial and final 12/12 |
| `dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --vehicles-sql --allow-scratch-writes` | Initial 12/20; syntax repaired, then 20/20; final regression 20/20 |
| `dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --vehicles-sql` | Expected exit 1 without write gate; no database access |
| `dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --drivers` | 16/16 |
| `dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --drivers-ui` | 10/10 |
| `dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --drivers-sql --allow-scratch-writes` | 18/18 |
| `dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --personnel` | 15/15 |
| `dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --personnel-ui` | 8/8 |
| `dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --personnel-sql --allow-scratch-writes` | 14/14 |
| `dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --auth` | 24/24 |
| `dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --auth-sql --allow-scratch-writes` | 13/13 |
| `dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --ui` | 12/12 |
| `dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --sql --sql-failure` | 15/15 |
| `powershell.exe -NoProfile -ExecutionPolicy Bypass -File database/verification/Test-SchemaDictionary.ps1` | 107 columns / 10 tables / declared keys match |
| `powershell.exe -NoProfile -ExecutionPolicy Bypass -File database/verification/Test-SqlSyntax.ps1` | 16 SQL files, 93 embedded batches and 2 parser checks pass |
| `dotnet run --project tools/ManilaTMO.DatabaseSetup --no-build -- self-test` | 20/20 |
| `sqlcmd -S '.\SQLEXPRESS' -E -C -b -i database/verification/003_seeded_scratch_behavior.sql -v AllowDatabaseChanges=ALLOW` | 4/4 rollback cases |
| `sqlcmd -S '.\SQLEXPRESS' -E -C -b -i database/p1-b/030_verify.sql -v DatabaseName=ManilaTMO` | Exit 1, SQL 51120, existing driver seed differences; schema check passed |
| `sqlcmd -S '.\SQLEXPRESS' -E -C -b -i database/p1-b/030_verify.sql -v DatabaseName=ManilaTMO_P1A_Verification` | Seed values/counts, constraints and fictional ticket total pass |
| `dotnet run --project tools/ManilaTMO.DatabaseSetup --no-build -- verify ManilaTMO` | Schema, all geography fields and both account hash formats pass |
| `dotnet run --project tools/ManilaTMO.DatabaseSetup --no-build -- verify ManilaTMO_P1A_Verification` | Same checks pass |
| `sqlcmd -S '.\SQLEXPRESS' -E -C -b -d ManilaTMO -i tmp/p3-b-seed-differences.sql` | Read-only field-name comparison, zero DBCC failures, 42,030 rows |

The initial SQL failure was an invalid combined declaration of a table variable
and scalar in UpdateAsync: `DECLARE @saved TABLE(ID int), @locked int`. Splitting
it into two DECLARE statements corrected SQL 102/137/319. Dependent update/history
assertions also failed on that initial run; no assertion was removed or weakened.
Data-preservation checks passed even on that run. Later identical SQL suites pass.
Static script syntax tests do not inspect composed repository commands; those were
verified through actual SQL execution.

The 17 warnings are seven CS8600 resource casts in existing ConnectionCheckForm/
LoginForm and ten CS0414 unused PersonnelDirectoryForm column fields. No new
vehicle warnings. One incremental build reported zero warnings because unchanged
production sources were not recompiled; the non-incremental result is authoritative.
Supporting inspection attempts used two nonexistent ApplicationContext locations
and one nonexistent schema path, then corrected them. One patch context mismatch
was rejected without applying changes and was corrected. These were not test passes.

Final `git diff --check` exited 0; Git printed only its LF-to-CRLF notices.
A separate PowerShell scan of new untracked `.cs`, `.resx` and `.md` files found
no trailing whitespace. `git status --short --branch` confirms the phase branch
and unstaged changes; `git log -1 --oneline` remains at `6aa1dbd`.

## Evidence and data protection

Ignored local artifacts:

| Check | Directory beneath tmp/ |
|---|---|
| Vehicle service final | p3-b/e81241a9dec940d3b9313751bbe4726a |
| Vehicle SQL initial failure | p3-b/0d4e0c4a7d8441e6886f9961a0a189b0 |
| Vehicle SQL after repair | p3-b/5cef2d1ae4ae4e67adc9c9e7b476aa9a |
| Vehicle SQL final regression | p3-b/da92b35517e041fabfb07950f71471ef |
| Vehicle UI final | p3-b/f028143943b14fed8c45a4fa48bba639 |
| Vehicle UI visually inspected captures | p3-b/5555825904834cb4bb5a4fe11e68df07 |
| Driver service / UI / SQL | p3-a/8e43ac28127545e8acfafd70ebd85a6d / 0219855bc8384e8fb90762c8a1190a7c / b1b8352f94e841079004e3d9422fa5d4 |
| Personnel service / UI / SQL | p2-c/1654f48757c34db2a277edbba9ca22a4 / a5834614239c44f79e75e5ab07328e4c / 7e0901a40dc54e778c34529f870f1190 |
| Authentication service / SQL | authentication-tests/569721136c1746cdab377094d68ac8cb / 490cc9e4dcc14db49ab2e46a7843fe77 |
| P2-B UI | p2-b/b5ba20f51e9048bb9ea4be1c7adb1d32 |
| P0/P1 smoke | smoke-tests/3f407af5144d4ff3adf117c15e2fa923 |

Vehicle SQL creates only new synthetic scratch actors, owners, vehicles, tickets
and charges within rollback-only transactions. Every existing value in all ten
tables is compared before fixture rollback, then complete scratch/application
fingerprints are compared afterward. No fixture is committed, no existing record
is overwritten and account credentials are unchanged. Identity counters may advance.
Shared P3-A fixture/fingerprint helpers were exposed internally for reuse with a
P3B tag; existing driver test behavior remains unchanged and was rerun.

Registration holds the selected owner read lock through transaction completion.
A separate scratch connection's exclusive SELECT times out on that owner while
the registration transaction remains open, proving contention without updating
existing owner data. Plate correction takes an exclusive vehicle lock before its
ticket check and update, serializing against foreign-key reference checks.
The late-ticket test inserts a ticket after the editor snapshot but before Save,
within the same rollback fixture. A simultaneous committed two-connection
ticket-insert/plate-correction race was not executed; no committed fixtures were
authorized. Production transaction commit paths were not exercised by writing to
application demo data. These limits do not imply a tested P4 ticket-entry UI.

## Owner acceptance still pending

1. Open both vehicle forms in Designer, make a small visual edit, save and reopen.
   Confirm ordinary control/group/column editing, then build and run `--vehicles-ui`.
2. Sign in privately; review Vehicles searches, status, Clear, owner lookup,
   registration validation, fixed owner and protected plate behavior.
3. Check keyboard order, resizing/scrolling, unsaved-change and deactivation dialogs.
   Cancel mutations to existing demo records; persistence is tested on scratch.
4. Log out with a vehicle editor open and confirm the windows close.

Actual Visual Studio Designer save/reopen, interactive confirmation clicks,
high-DPI/multiple-monitor and screen-reader behavior remain unverified. No new
private password demonstration was performed. No owner transfer/correction,
reactivation, additional schema, violation/enforcer module or P4 implementation.
The unrelated untracked `docs/Fines_and_Penalties_for_Violations_List.pdf` is
untouched and excluded from this phase. Checkpoint commit/push requires separate
owner authorization after review.

## Owner feedback recorded during the driver-grid follow-up

The owner reported: "I reviewed the vehicle management form and it is working
fine." This records vehicle-management form acceptance without asserting separate
results for every editor/Designer checklist item. The 27 November driver-grid
repair preserved P3-B work and reran `--vehicles-ui`: 12/12 passed, evidence
`tmp/p3-b/c841b407fc404722861d3c8c7b33d5ec`. The working branch was already P3-A
when that repair resumed; no branch switch or P3-B commit/push occurred. P3-C
remains unstarted. Details of the driver-specific fix are in P3_A_VERIFICATION.md.

## 27 November — P3-B checkpoint publication

The owner explicitly requested committing and pushing the local P3-B files under
new branch `P3-B`. Created that branch from published P3-A repair `2d7caaf` after
`git ls-remote --heads origin refs/heads/P3-A refs/heads/P3-B` confirmed the base
and absence of a remote P3-B. This supersedes the historical publication gate above.
The checkpoint is titled `Complete P3-B vehicle registration checkpoint`.

Preserved current Main Designer layout, embedded artwork and its two source files,
`assets/ManilaTMO-Main-Image.png` and `assets/ManilaTMO-Main-Image-Portrait.jfif`.
Normalized only trailing Designer comment whitespace. The older P2-B UI test
expected empty Main artwork placeholders and failed at P2BUiTests.cs line 61.
Updated both image assertions to require loaded images with positive dimensions;
no production behavior was changed for this test correction.

| Command | Publication check result |
|---|---|
| `dotnet build ManilaTMO.sln --no-restore --no-incremental -c Debug` | Passed: 21 warnings, zero errors |
| `dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --vehicles` | 15/15 |
| Same command with `--vehicles-ui` | 12/12 |
| Same command with `--drivers-ui` | 10/10 |
| Same command with `--ui` | Initial 11/12 due to obsolete empty-image assertions; final 12/12 |
| `dotnet build ManilaTMO.sln --no-restore -c Debug` after test/whitespace changes | Passed: 21 warnings, zero errors |
| `git diff --check` | Initially reported Designer comment trailing spaces; passed after normalization |

Warnings are the recorded 17 plus four CS8600 resource casts in the owner's current
Main Designer. SQL suites were not rerun for publication; their earlier results
and the existing seed-acceptance discrepancy remain historical, as documented
above. No database writes, merge or P3-C implementation. Individual manual
Designer/editor checklist items remain unverified. The unrelated fines PDF remains
untouched and excluded.

Evidence beneath ignored `tmp/`: `p3-b-publication-build.log`,
`p3-b-publication-rebuild.log`, vehicle service `p3-b/f2e493c0558e47c48b9448051f0aa2e2`,
vehicle UI `p3-b/9e4947330b4d452dafd2762fd67a9aa5`, driver UI
`p3-a/140c6346b2114ae0b09d93231d259b6e`, initial Main UI
`p2-b/668064b17de740a5b364f75a53bad082`, and final Main UI
`p2-b/3510fd4b497b4ee99868c0388d2d0103`.
An inspection command used an unsupported Windows rg wildcard path and another
used nonexistent UiTests.cs; corrected to explicit Main paths and P2BUiTests.cs.
These inspection failures were not test passes.

## 2026-11-30 - P3-C checkpoint approval and grid regression protection

Owner requested committing and pushing all edited/new project files to new branch
P3-C, reported Vehicles working, and restored DriversForm.Designer.cs from P3-B.
The restored Driver Designer matches HEAD and is preserved. This approval supersedes
historical publication restrictions. No P3-D, P3.5 import, P4 or merge is authorized.
The compiled fines PDF is included as a reference only, without importing records
or claiming its amounts are verified government penalties.

Vehicle repair restored eight explicit columns removed by Designer serialization,
added a typed Designer BindingSource, and guarded selection during disposal.
The original query returned records but AutoGenerateColumns=false and absent column
initialization made the grid blank. Baseline vehicle UI was 9/12; repaired UI 12/12.
Added populated cell-value checks across implemented grids and the reusable
Test-ImplementedModules.ps1 gate; AGENTS.md requires it after future form/module work.
The first runner attempt incorrectly lost the PowerShell process ExitCode; retaining
the process handle fixed it. The 29 November full gate then passed all 15 entries.

An agent IDE save/reopen check was interrupted by conflicting unsaved buffers.
Automatic approval review blocked overwriting repaired files with stale IDE contents.
Owner later authorized reload and now reports Vehicles working; an agent-completed
Designer round trip is not claimed. Preserve the owner's current files for publication.

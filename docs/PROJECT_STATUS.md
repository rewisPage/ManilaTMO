# Manila-TMO project status

Last updated: **15 November 2026 (Asia/Manila)**.

## Phase and authorization

- **Phase P0 remains complete**, with the verification limitations below.
  The six nullable-reference warnings are resolved.
- **P1-A artifact implementation is authorized.** The owner approved the reviewed
  schema plan and requested SQL scripts, verification scripts, and documentation.
- **P1-A execution was explicitly approved and completed.** Both named databases
  have the verified schema; all 85 scratch behavioral cases passed and rolled back.
- **P1-B and P1-C are not authorized.** Do not import PSGC data, seed application
  records, provision usable accounts, or change the application connection target.
- P1-A implementation and verification are complete. See
  [P1_A_VERIFICATION.md](P1_A_VERIFICATION.md) for actual evidence and approval gates.

## Completed implementation

- Async local SQL Server connectivity check on startup, with success/failure
  status, Retry/Check again, and Exit.
- Retry reloads configuration and opens a fresh connection; concurrent checks
  are prevented and closing cancels an active check.
- Local Windows-authentication configuration checks and bounded timeouts.
- Safe UI errors, daily technical exception logs, and global exception hooks.
- Reproducible build/run instructions and a console P0 smoke harness.
- Existing form branding and embedded resources are preserved, together with
  `assets/ManilaTMO-Logo.png`, `assets/Traffic-Image-Logo.jpg`, and
  `assets/Traffic-Image-Logo-Wide.jpg`.

P1-A schema is deployed to `ManilaTMO` and `ManilaTMO_P1A_Verification`.
All ten tables in each database are empty. Authentication, CRUD, ticket
entry, reports, dashboard, and detailed Activity Log remain unimplemented.

## Application architecture

`ManilaTMO.sln` contains one production project, `src/ManilaTMO.WinForms`, and
one console verification project, `tests/ManilaTMO.SmokeTests`. Both target
`net8.0-windows` with C# 12. The production project pins
Microsoft.Data.SqlClient **6.1.7** and includes `packages.lock.json`.

Preserve the existing Forms, Services, Data, Models, Configuration, and
Infrastructure folders and designer resource files. Forms call services; the
Data layer performs SQL access. The single application project is the educational
option allowed by planning section 5.1. Do not migrate frameworks or split the
application into new production assemblies as part of routine phase work.

## Development environment

Inspected locally: Windows 10 x64 (10.0.19045), .NET SDK **10.0.402**, MSBuild
**18.9.15**, and .NET 8 / Windows Desktop Runtime **8.0.19**. Visual Studio
**2026 Community** and **SSMS 22** are installed. Git is
**2.54.0.windows.1**. The project still targets .NET 8; no `global.json` pins
the installed SDK. Visual Studio 2022 was not detected or used for verification.

## Verification commands and actual results

Run from the project root. This is a console smoke harness, **not** a
`dotnet test` / Test Explorer suite. The default run executes 13 checks; the
two SQL flags add real success and unavailable-endpoint checks.

### Historical P0 evidence: 13 November 2026

[P0_VERIFICATION.md](P0_VERIFICATION.md) records successful restore, Debug builds
with **0 warnings / 0 errors**, and **15/15 smoke checks passed**. Its accessibility
and keyboard checks observed success, safe failure, Retry recovery, and Exit
during a pending attempt. Preserve that report as a dated record; later branding
and success-text changes are not retroactively covered by it.

### Historical setup verification: 14 November 2026

| Command | Actual result |
|---|---|
| `dotnet restore ManilaTMO.sln` | Passed, exit 0; both projects up to date. |
| `dotnet build ManilaTMO.sln --configuration Debug --no-restore` | Passed, exit 0; **6 warnings / 0 errors**. |
| `dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --sql --sql-failure` (sandboxed) | **14/15 passed**, exit 1; real SQL connection failed in the restricted Windows-authentication context. |
| Same smoke command outside the sandbox | **15/15 passed**, exit 0; real local SQL `SELECT 1` and unavailable-endpoint handling both passed. |

Successful setup test artifacts are retained under ignored
`tmp/smoke-tests/6ae9f9b757ee4f5cb5fc359424a0d5d6/`; the sandboxed run is under
`tmp/smoke-tests/8ec0fa1ebf6042469f56033ca75b47cc/`.

The six warnings at that time were three **CS8618** warnings for `pictureBox1`,
`pictureBox2`, and `pictureBox3` at `ConnectionCheckForm.cs:16`, and three
**CS8600** warnings for resource image casts at
`ConnectionCheckForm.Designer.cs:188`, `:189`, and `:208`. They were recorded,
not changed, because this setup preserves the existing form and source.

### Current warning-fix verification: 15 November 2026

The three PictureBox fields now follow the existing designer initialization
convention (`= null!`); `InitializeComponent` creates each control before use.
The three resource casts now use `Image?`, matching resource lookups and image
properties that can be null. Nullable analysis remains enabled. No resource,
asset, layout, connection workflow, or database changes were made.

| Command | Actual result |
|---|---|
| `dotnet build ManilaTMO.sln --configuration Debug --no-restore --no-incremental` | Full recompilation passed, exit 0; **0 warnings / 0 errors**. |
| `dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --sql --sql-failure` (outside sandbox) | **15/15 passed**, exit 0; includes form construction/repeated disposal, real local SQL `SELECT 1`, and unavailable-endpoint handling. |

Test artifacts: ignored `tmp/smoke-tests/1dc70676d40d4d8786c392406925e535/`.
No visual layout or VS designer interaction was performed in this maintenance run.

## Database status

### P1-A completed execution: 15 November 2026

- Creation, schema, indexes and guards passed for both databases. Matching reruns
  and COMPLETE metadata checks passed; all 20 table row counts are zero.
- All **85/85 behavioral cases passed**, with fixture rollback after each case.
- Initial schema attempts rolled back on a verifier mismatch: SQL Server stores
  NOT LIKE in a different equivalent syntax. Corrected expected metadata formatting.
- An existing-database rerun exposed null catalog collation for an auto-closed
  Express database. Opening the target before inspection fixed it without
  changing database settings. No existing records were deleted or overwritten.
- Post-deployment build: **0 warnings / 0 errors**; P0 smoke: **15/15**.
- Evidence: `tmp/p1-a/execution-20261115-171755/`; detailed commands/results in
  [P1_A_VERIFICATION.md](P1_A_VERIFICATION.md). App still targets `master` until P1-C.

### Historical P1-A artifact verification before execution approval

- Resumed the interrupted work after auditing changed/untracked files; completed
  missing entry scripts without recreating the existing schema.
- Offline SQL Server 2017 parsing passed for **9 SQL files**, **93 complete
  embedded batches**, and **2 parser self-checks**. Composed dynamic SQL and
  live execution are outside this check.
- Dictionary comparison passed for all **107 columns**, 10 tables, 10 PKs,
  13 NO ACTION FKs, and 11 unique constraints.
- Full build passed with **0 warnings / 0 errors**. P0 smoke passed **15/15**
  with normal Windows authentication after a sandboxed **14/15** run.
- Both read-only preflight scripts passed; neither target database exists.
  **No database-changing script or behavioral case was executed.**
- The **85 behavioral cases** remain prepared but unexecuted. P1-A acceptance
  awaits separate execution approval. P1-B remains unauthorized.
- Exact commands, fixes and limitations: [P1_A_VERIFICATION.md](P1_A_VERIFICATION.md).
  Setup commands: [database/README.md](../database/README.md).

The source configuration uses **`.\SQLEXPRESS`**, Windows Integrated Security,
and the existing **`master`** database. The local SQL service was observed running.
P0 executes only `SELECT 1`; it does not execute schema scripts. P1-A adds
SQL artifacts now applied after separate approval. No SQL services or pre-existing
database records were changed; scratch fixtures were rolled back.

Read-only inspection on 15 November confirmed SQL Server **2017 Express
14.0.1000.169**, availability of `Latin1_General_100_CI_AS_SC`, and no existing
`ManilaTMO` or `ManilaTMO_P1A_Verification` databases. The normal Windows account
has database-creation and database-visibility permissions. An initial permission
query used the wrong securable class and returned NULL; the corrected server-scope
query returned 1. These permissions do not replace owner approval to execute SQL.

## Known limitations and unresolved issues

- Current success text says "Entering the application...", but no onward screen
  or navigation is implemented. Preserve the existing text during this setup.
- Screenshot, high-DPI, mouse interaction, and VS 2022 designer checks remain
  unverified. The setup smoke run did not verify visual layout or interact with
  the displayed application. The prior accessibility checks are historical.
- Fatal process and unobserved-task exception hooks were not force-triggered.
- The regular license format `A00-00-000000` deviates from the professor's
  12-numeric-character requirement and must remain disclosed. Student Permit
  and Conductor's License identifier rules still need confirmation; do not
  silently apply the regular-license regex to them.
- Future violation catalog/fine seeds must be labeled fictional sample data
  unless an authoritative schedule is supplied. PSGC import/version selection
  and application schema verification remain future phase work.
- P1-A creation, constraints, trigger behavior, rollback and matching reruns are
  verified. Deliberately corrupting an existing schema was not tested; the scripts
  retain fail-closed definition checks. P1-B and P1-C remain unauthorized.

## Version control and publication

Git is initialized locally on `main`. The **private** repository
[rewisPage/ManilaTMO](https://github.com/rewisPage/ManilaTMO) has been created;
the owner explicitly selected this account over the separate connected-app
account. The baseline was committed and pushed successfully:

- Baseline: `3d8d41069cb1408f923432152d20bd42b4b361c6`
  (`chore: establish P0 baseline and phase handoff`), containing 37 tracked files.
- Remote: `https://github.com/rewisPage/ManilaTMO.git`; local `main` tracks
  `origin/main`. The baseline push and `git ls-remote origin refs/heads/main`
  confirmed the same commit; the working tree was clean afterward.
- This publication record is saved in a follow-up documentation commit.
  Use `git log -2 --oneline` and `git status --short --branch` for current history
  and synchronization state; do not treat the baseline hash as the latest HEAD.
- Git metadata ownership was assigned to the normal Windows account so local
  Git/Visual Studio can use it without a global safe-directory exception.

On 15 November, the requested pre-edit checks showed a clean working tree and
these two commits: `75e086a` (publication record) and `3d8d410` (P0 baseline).
The warning fix and its handoff/changelog updates are local, uncommitted changes;
they have not been pushed to GitHub.

Never put credentials or tokens in a remote URL or a tracked file.

The tracked default `appsettings.json` contains only local integrated-authentication
settings. Build output, IDE user state, logs, temporary/test output, database
files/backups, environment secrets, credential files, private keys, and sensitive
configuration variants are ignored. Sanitized example exceptions must still be
reviewed before committing. Ignore rules do not add configuration-loading support.

The 14 November setup checks confirmed 24 excluded-path cases and 11 retained-path cases,
including the source configuration, images, embedded resources, and lockfile.
SHA-256 checks confirmed all 34 protected original files were unchanged; only
the approved instructions, handoff, ignore rules, and changelog were edited.

## Decisions future conversations must preserve

- [Case_Study_7.pdf](Case_Study_7.pdf) controls explicit course requirements;
  [System_Planning_Analysis.md](System_Planning_Analysis.md) controls approved
  implementation scope. Preserve its [CS]/[AG]/[DES]/[DEF] distinctions and the
  mandatory modules, searches, and ten reports traced in
  [P0_REQUIREMENTS.md](P0_REQUIREMENTS.md).
- Preserve C# Windows Forms / .NET 8 / local SQL Server, one computer/session,
  working functionality, existing layouts, supplied assets, and original plans.
- Preserve the approved predefined-personnel/separate-enforcer model, immutable
  unique ticket numbers, multiple charges and historical fine snapshots,
  Manila-only incidents, nationwide residences, offline geography, and soft
  deletion. Detailed rules remain in the approved plan and
  [CODEX_START_HERE.md](CODEX_START_HERE.md).
- Scope exclusions remain in force, including payments, in-app account creation,
  RBAC, owner history, remote synchronization, and automatic backups. Dashboard
  and Activity Log remain deferred optional work after the core requirements.
- Before work in each new conversation, read root `AGENTS.md`, this handoff,
  the original start-here/plan documents, and relevant verification evidence;
  inspect the working tree and confirm the explicitly authorized phase.
  Finish that phase's checks, update this handoff and [CHANGELOG.md](CHANGELOG.md)
  with actual outcomes and open issues, and stop before the next phase.

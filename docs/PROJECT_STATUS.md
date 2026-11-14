# Manila-TMO project status

Last updated: **14 November 2026 (Asia/Manila)**.

## Phase and authorization

- **Current implementation: Phase P0 complete**, with the verification limitations
  and current build warnings recorded below.
- This conversation authorizes project instructions, handoff documentation,
  ignore rules, verification, a local Git baseline, and publication to the private
  **rewisPage/ManilaTMO** GitHub repository. This setup is complete.
- **Next authorized implementation phase: none.**
- **P1 is not started and is not authorized.** P1 database foundations are the
  next planned milestone in the approved plan; require explicit approval in a
  future conversation. This status file does not grant phase authorization.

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

No application schema, authentication, CRUD, ticket entry, reports, dashboard,
or detailed Activity Log is implemented.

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

### Current setup verification: 14 November 2026

| Command | Actual result |
|---|---|
| `dotnet restore ManilaTMO.sln` | Passed, exit 0; both projects up to date. |
| `dotnet build ManilaTMO.sln --configuration Debug --no-restore` | Passed, exit 0; **6 warnings / 0 errors**. |
| `dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --sql --sql-failure` (sandboxed) | **14/15 passed**, exit 1; real SQL connection failed in the restricted Windows-authentication context. |
| Same smoke command outside the sandbox | **15/15 passed**, exit 0; real local SQL `SELECT 1` and unavailable-endpoint handling both passed. |

Successful current test artifacts are retained under ignored
`tmp/smoke-tests/6ae9f9b757ee4f5cb5fc359424a0d5d6/`; the sandboxed run is under
`tmp/smoke-tests/8ec0fa1ebf6042469f56033ca75b47cc/`.

The six current warnings are three **CS8618** warnings for `pictureBox1`,
`pictureBox2`, and `pictureBox3` at `ConnectionCheckForm.cs:16`, and three
**CS8600** warnings for resource image casts at
`ConnectionCheckForm.Designer.cs:188`, `:189`, and `:208`. They were recorded,
not changed, because this setup preserves the existing form and source.

## Database status

The source configuration uses **`.\SQLEXPRESS`**, Windows Integrated Security,
and the existing **`master`** database. The local SQL service was observed running.
P0 executes only `SELECT 1`; it has created no application database, tables,
accounts, seed records, or schema scripts. Connectivity is not evidence of an
application schema. No SQL services or existing database data were changed.

## Known limitations and unresolved issues

- Current nullable-reference warnings are listed above; no claim of a warning-free
  current build is made.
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

Never put credentials or tokens in a remote URL or a tracked file.

The tracked default `appsettings.json` contains only local integrated-authentication
settings. Build output, IDE user state, logs, temporary/test output, database
files/backups, environment secrets, credential files, private keys, and sensitive
configuration variants are ignored. Sanitized example exceptions must still be
reviewed before committing. Ignore rules do not add configuration-loading support.

Setup checks confirmed 24 excluded-path cases and 11 retained-path cases,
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

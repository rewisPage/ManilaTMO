# Phase P0 verification record

Date: **13 November 2026 (Asia/Manila)**. This record reports executed checks,
not anticipated outcomes. P1 is not implemented or authorized.

## Environment actually inspected

- Windows 10, x64, version 10.0.19045.
- .NET SDK **10.0.402**, MSBuild **18.9.15**. The project still targets
  **net8.0-windows**, C# 12; no SDK 10 language/runtime features are required.
- Installed .NET 8 runtime and Windows Desktop Runtime: **8.0.19**.
- Initially only .NET 10 reference packs were installed; NuGet restore obtained
  the required .NET 8 targeting assets successfully.
- Local SQL service **MSSQL$SQLEXPRESS** was running.
- Visual Studio **2026 Community** was detected, alongside SSMS 22.
  **Visual Studio 2022 was not installed/detected and was not used for verification.**
- The starting folder contained the requirements/diagrams and was not a Git repository.
  No commit was made; `.gitignore` is supplied for future version control.

## Actual commands and outcomes

Commands run from `C:\Users\A. Alberto\Documents\ManilaTMO`:

| Command / check | Actual result |
|---|---|
| `dotnet --info` | SDK/runtime inventory above |
| `sqlcmd -S '.\SQLEXPRESS' -E -C -d master -l 5 -Q 'SET NOCOUNT ON; SELECT 1 AS ConnectionCheck;'` | Passed outside sandbox; returned `1` |
| `dotnet restore ManilaTMO.sln` | Both projects restored successfully |
| `dotnet build ManilaTMO.sln --configuration Debug --no-restore` | Final solution build succeeded: **0 warnings, 0 errors**, exit 0 |
| `dotnet build tests/ManilaTMO.SmokeTests/ManilaTMO.SmokeTests.csproj --configuration Debug --no-restore` | Rebuilt application and final smoke harness: **0 warnings, 0 errors**, exit 0 |
| `dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --sql --sql-failure` | **15/15 checks passed**, exit 0 |

Smoke checks executed:

1. Successful service probe returns connected.
2. Probe failure returns safe UI text and passes the exception to logging.
3. Retry reloads changed configuration and calls a fresh probe.
4. Missing configuration fails safely before SQL access.
5. Malformed JSON fails safely before SQL access.
6. Remote server configuration is rejected.
7. SQL password authentication is rejected.
8. An unbounded connection timeout is rejected.
9. Intentional cancellation propagates without error logging.
10. File logger records technical details/stack while omitting secret exception messages.
11. A blocked logging path returns failure without throwing.
12. Service exposes logging failure while retaining connection failure.
13. Parameterless designer constructor and repeated form disposal are safe (STA thread).
14. **Real Microsoft.Data.SqlClient connection to local SQL Server and SELECT 1 succeed.**
15. **Real unavailable loopback endpoint fails safely and writes a SqlException log.**

The smoke harness is a console executable, not a Test Explorer/xUnit test suite.
Its artifacts are under ignored `tmp/smoke-tests/7087275914f449dca8e8338cd9d0e567/`.

## Actual application interaction

Launched the compiled `ManilaTMO.exe` and inspected its Windows accessibility tree
using the computer-use plugin. Observed:

- Startup success text: `Connected to the local SQL Server. Phase P0 connection check passed.`
- Temporarily changed only the built output configuration to loopback port 1.
  Triggered Check again using Enter. Observed the checking status and disabled button.
- Observed friendly connection failure with an enabled Retry control.
- Verified a diagnostic file under `%LOCALAPPDATA%\ManilaTMO\Logs\`.
- Restored output configuration, pressed Enter for Retry, and observed success
  in the **same window without restarting**.
- Started another connection attempt with a 30-second timeout; while status was
  checking, pressed Escape (Exit). The window disappeared and no ManilaTMO
  process remained. No error dialog appeared.
- Restored the built output `appsettings.json` from source and verified equal file hashes.

**Visual layout limitation:** screenshot capture failed twice with
`FrameArrived timed out: timed out waiting on channel` / `window capture timed out`.
An indexed mouse click also returned `coordinate input geometry is unavailable`;
keyboard interaction and text-only accessibility inspection succeeded. No claim is
made that screenshot layout, high-DPI layout, mouse clicks, or the VS 2022 designer
were visually verified. Open the form locally to inspect layout.

## Errors encountered and resolutions

- Initial sandboxed .NET commands failed with `UnauthorizedAccessException` on
  the `.dotnet` user cache. Rerunning with approved outside-sandbox access succeeded.
- Initial sandboxed `sqlcmd` reported encryption/Windows security credential errors.
  The identical read-only command succeeded outside the sandbox. The actual
  Microsoft.Data.SqlClient integration check also passed.
- First build succeeded with nullable annotation warning **CS8669** in the designer
  file. Added an explicit nullable context; subsequent builds have zero warnings.
- Code review found repeated form disposal could call an already disposed token
  source. Added an idempotent cleanup guard and verified with smoke check 13.
- PDF extraction initially hit a console Unicode encoding error; UTF-8 extraction
  succeeded. Poppler emitted missing font warnings, but both rendered case-study
  pages were inspected and the full text was read. No source document was edited.
- Screenshot/geometry limitations remain as described above.

No SQL service was stopped, and no database, schema, records or accounts were created.
No automated schema/CRUD/authentication/report tests were run because those features
are deliberately outside P0. Global fatal exception hooks were reviewed; process
termination and unobserved-task hooks were not force-triggered during testing.

## Files created

```text
.editorconfig
.gitignore
ManilaTMO.sln
README.md
docs/CHANGELOG.md
docs/P0_REQUIREMENTS.md
docs/P0_VERIFICATION.md
src/ManilaTMO.WinForms/ManilaTMO.WinForms.csproj
src/ManilaTMO.WinForms/packages.lock.json
src/ManilaTMO.WinForms/appsettings.json
src/ManilaTMO.WinForms/Program.cs
src/ManilaTMO.WinForms/Configuration/ConnectionSettingsProvider.cs
src/ManilaTMO.WinForms/Data/IDatabaseConnectionProbe.cs
src/ManilaTMO.WinForms/Data/SqlServerConnectionProbe.cs
src/ManilaTMO.WinForms/Forms/ConnectionCheckForm.cs
src/ManilaTMO.WinForms/Forms/ConnectionCheckForm.Designer.cs
src/ManilaTMO.WinForms/Infrastructure/IExceptionLogger.cs
src/ManilaTMO.WinForms/Infrastructure/FileExceptionLogger.cs
src/ManilaTMO.WinForms/Models/ConnectionCheckResult.cs
src/ManilaTMO.WinForms/Services/ConnectionCheckService.cs
tests/ManilaTMO.SmokeTests/ManilaTMO.SmokeTests.csproj
tests/ManilaTMO.SmokeTests/Program.cs
tests/ManilaTMO.SmokeTests/README.md
```

Build output (`bin`/`obj`), PDF review images and smoke artifacts (`tmp`) are ignored.
The three input documents and supplied diagrams remain unchanged.

## Deliberate implementation choices

- One WinForms project with separate folders instead of four production assemblies,
  explicitly permitted by plan section 5.1.
- Existing `master` is the temporary P0 connectivity target; no ManilaTMO database
  is needed until the separately approved P1 phase.
- Safe structured exception diagnostics omit raw exception messages, which can
  include connection strings or personal input.
- Conventional `.sln`, no `global.json` pin to SDK 10, to keep VS 2022/.NET 8 setup possible.

Next milestone: **await explicit approval for P1**. No P1 work has started.

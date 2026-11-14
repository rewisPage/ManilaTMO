# P0 smoke checks

This small console executable verifies P0 behavior without a separate test-framework package. It is **not** a `dotnet test` project. From the repository root:

```powershell
dotnet run --project tests/ManilaTMO.SmokeTests
```

The default 13 checks use a fake database probe. They exercise safe failure handling, configuration reload on Retry, cancellation, missing/malformed configuration, local integrated-authentication restrictions, and exception logging including an unwritable destination and message privacy. A separate STA thread also constructs and disposes the connection form twice to check its designer constructor and repeated cleanup without displaying a window.

To also exercise the real SQL client:

```powershell
dotnet run --project tests/ManilaTMO.SmokeTests -- --sql --sql-failure
```

`--sql` reads `src/ManilaTMO.WinForms/appsettings.json`, opens the configured local database and executes `SELECT 1`. `--sql-failure` attempts loopback TCP port 1 with a one-second connection timeout and checks that the failure becomes a safe result with a diagnostic log. Neither check changes a database or stops a SQL service.

Each run prints its actual pass count, exits with code 1 if any check failed, and retains temporary JSON/log files in `tmp/smoke-tests/<run-id>/` for inspection. These checks do not verify the visual appearance or button interaction of the Windows Forms screen; record those separately.

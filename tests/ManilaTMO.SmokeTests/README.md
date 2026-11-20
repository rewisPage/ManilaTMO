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

`--sql` loads the built `appsettings.json` through the default settings provider, asserts that `DB_NAME()` returns `ManilaTMO`, then runs the production `SELECT 1` probe. `--sql-failure` attempts loopback TCP port 1 with a one-second connection timeout and checks that the failure becomes a safe result with a diagnostic log. Neither check changes a database or stops a SQL service.

Each run prints its actual pass count, exits with code 1 if any check failed, and retains temporary JSON/log files in `tmp/smoke-tests/<run-id>/` for inspection. These checks do not verify the visual appearance or button interaction of the Windows Forms screen; record those separately.

## P2-A authentication checks

The existing P0 command and checks remain unchanged. Authentication has separate,
strict modes; unknown/extra arguments are rejected without echoing their values.
Run from the repository root after building:

```powershell
dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --auth
dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --auth-sql --allow-scratch-writes
```

`--auth` runs 24 offline groups: actual P1-B provisioning hash compatibility,
malformed hashes, input limits, eligibility, session/logout/relogin, overlapping
attempts, cancellation, operational failures, and credential privacy. The P1-B
hasher is source-linked into this test assembly only; provisioning code is unchanged.

`--auth-sql --allow-scratch-writes` runs 13 groups with normal Windows authentication.
The built configuration must target ManilaTMO. It checks both complete schemas,
then creates new synthetic personnel/accounts only inside transactions in
`ManilaTMO_P1A_Verification`. All nine fixture transactions roll back and check
for residue. No existing row is updated/deleted and no fixture is committed.
Scratch identity counters can advance. Complete account/personnel fingerprints
(including hashes/timestamps) are compared in memory on both databases; values
and fingerprints are never printed. Tests include username collation/injection,
actual SQL lookup/mapping and a safe unavailable loopback endpoint. No service
is stopped. Only reads are issued to ManilaTMO.

Results and safe diagnostics are retained under `tmp/authentication-tests/<run-id>/`.
Failures print fixed labels and exception types, never raw exception messages or
credential material. Do not run provisioning or change account passwords for tests.

### Private predefined-account check (owner-run)

Open a normal local PowerShell terminal in this repository, then run:

```powershell
dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --auth-private
```

Enter a predefined username and its existing password at the hidden prompt.
This is a read-only console verification tool, not the P2-B Login Form. It checks
successful login, displayed personnel identity, logout, relogin and preservation
of all account/personnel data. Repeat for the other account if desired.
Escape cancels; Backspace edits; passwords are limited to 128 characters.
Input/output redirection and additional arguments are rejected. Never paste the
password into chat, a command, file or environment variable, or enable terminal
transcription. Share only the PASS/FAIL outcome and whether the identity was correct.
Successful private verification saves a credential-free `private-result.txt` and
prints its local evidence directory. A format-only database check does not count
as successful password authentication. On 20 November 2026, the owner completed this
check for both `demo.encoder01` / `DEMO-P001 (Amihan Demo)` and `demo.encoder02` /
`DEMO-P002 (Habagat Demo)`. Screenshots and saved PASS evidence for both are
recorded in `docs/P2_A_VERIFICATION.md`.

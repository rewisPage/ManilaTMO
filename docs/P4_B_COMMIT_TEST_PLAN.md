# P4-B durable UI save test package — approved and executed

3 December 2026 (Asia/Manila).

## Execution result

The owner stated: **"I reviewed the forms and it was working well. I approve the
execution."** Executed the exact wrapper command below once with `-ExecuteApproved`.
Exit 0: **6/6 checks passed**, including real UI COMMIT, duplicate/repeated-click
handling, fresh-connection reconciliation and preservation of pre-existing rows
in the isolated database and both original databases. Build: 24 warnings/zero
errors on the owner's currently edited tree. No source or Designer changes were
made during execution.

Evidence: `tmp/p4-b/approved-ui-execution.log` and
`tmp/p4-b/fe089df091c241c88f4d417065a16924/results.txt` (plus receipt screenshot).
A separate read-only aggregate query confirmed the retained isolated database now
contains **8 tickets, 16 charges, 12 fictional accounts and zero incomplete
tickets**. Its output is `tmp/p4-b/approved-ui-retained-counts.txt`.

The subsequent full regression gate passed **23/23** after updating one stale
vehicle container assertion for the owner's reviewed layout. Application/form
code remained unchanged. Evidence: `tmp/regression-20261203-225732-c229e36c/`.

The original execution contract and preparation evidence below are historical.
This approval has been consumed by the completed run; do not automatically repeat
the fixture-creating package or delete the retained evidence/data.

## Separate execution approval

The approved [P4-B plan](P4_B_PLAN.md) permits offline/read-only checks and
rollback-only scratch tests. It explicitly reserves new durable UI-test writes
for a separately reviewed package. The earlier P4-A package approval does not
authorize this package. No durable P4-B fixture has been created by this work.

## Fixed target and scope

Use the existing local `ManilaTMO_P4A_CommitVerification` database only. No database
creation, reset, DROP, seed rerun, hard-delete cleanup, schema change or writes to
`ManilaTMO`/`ManilaTMO_P1A_Verification`. The package verifies the exact target and
complete ten-table schema before inserting anything. It retains all original
schema assertions, adapting only their fixed database-name allowlist in memory.

Before writing, record every existing isolated table's maximum key and all-column
fingerprint. Also fingerprint both original databases. Recheck original rows and
both original databases at the end, including the error path.

One new fictional fixture set is committed in a setup transaction:

| Table | New rows |
|---|---:|
| AgencyPersonnel | 1 |
| UserAccounts | 1, non-login sentinel hash |
| Drivers | 2: violating driver and different registered owner |
| Vehicles | 1 |
| TrafficEnforcers | 1 |
| Violations | 2: fictional fines PHP 12.34 and PHP 56.78 |

These use unique generated identifiers from the existing P4-A fixture helper;
they do not copy real accounts, passwords or personal data. Existing local Manila
geography and license types are read as references. No reference rows are changed.

Then the actual Ticket Entry form performs the approved P4-B workflow with those
records. The valid save is expected to add exactly **one Tickets row and two
TicketViolations rows**, total **PHP 69.12**. A second Save click during the first
operation must not dispatch another service call. A separate form then attempts
the same number and must receive a conflict without changing the saved ticket.

A fresh production service/SQL connection reconciles every submitted header field
and both snapshots. The interface must show confirmed success only after the real
COMMIT; the duplicate form must retain entered values and disable unchanged retry.
Captured receipt screenshots and per-check results go under `tmp/p4-b/<run-id>/`.

Successful execution therefore retains **11 new fictional rows across eight
tables**, including one complete ticket/two charges. If a check fails after fixture
setup or ticket commit, keep the resulting evidence and report the partial result;
do not delete/reset data or automatically rerun the package. Existing isolated
fixtures (previously seven complete tickets/fourteen charges) remain intact.

## Concrete command

After separate owner approval, run from the repository root:

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File tools/Test-TicketUiCommit.ps1 -ExecuteApproved
```

The wrapper rebuilds, stops on build failure and then invokes:

```powershell
dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --tickets-ui-commit-sql --allow-isolated-writes
```

Without `-ExecuteApproved`, the wrapper exits 1 before build/database access.
The test executable also rejects the durable mode without its explicit execution
flag. Neither durable mode is in `Test-ImplementedModules.ps1`.

## Preparation evidence

The new C# package compiles as part of the smoke-test project. The wrapper passes
PowerShell syntax parsing. The no-approval wrapper invocation actually exited 1
with its refusal message and made no database connection. These checks prove
preparation/guard behavior only, not successful durable execution. See
[P4-B verification](P4_B_VERIFICATION.md) for the actual offline/read-only/rollback
results and remaining owner checks.

This approval would authorize only this bounded execution. P4-C, Git publication,
deletion of retained fixtures and production ticket creation remain outside it.

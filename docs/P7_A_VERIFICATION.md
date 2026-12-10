# P7-A reliability, security and negative testing

Dates: 8-9 December 2026 (Asia/Manila).
Status: implementation and automated verification complete; owner acceptance pending.

## Authorization

Owner approved starting P7-A and explicitly requested every form's input validation
be checked, citing numeric driver names. Owner separately approved rollback-only
SQL tests in ManilaTMO_P1A_Verification, including possible identity advancement.
No durable SQL fixtures, service interruption, restore, commit, push, merge or
P7-B/C/D/P8 is authorized. Work is on codex/p7-a-hardening from main 864c404.

The owner reports completing the final P6 manual checklist and that Reports,
PDF preview/export and relevant interface checks work correctly. This is
owner-reported P6 manual acceptance, not independently observed testing.

## Existing architecture and bounded changes

Preserved .NET 8 WinForms Forms/Services/Data/Models separation, ten-table SQL
schema, PBKDF2 password verification, local Windows authentication/encryption,
session identity and cancellation boundaries, transactional tickets, historical
fine/name snapshots, soft deletion, photo staging/recovery and atomic PDF export.
No package, Designer, resource, image, database script or production repository
change was made by Codex. Owner UI changes are preserved separately below.

Reproduced and corrected:

1. Driver and enforcer personal names/suffixes accepted digits and arbitrary
   symbols. Shared Unicode-aware validation now rejects them before repository
   access, with existing field ErrorProviders identifying the problem. New and
   existing editor paths are covered; optional names, accents, apostrophes,
   hyphens, initials and Roman numeral suffixes remain supported.
2. Startup's failure path allowed a throwing diagnostic sink to escape. Safe
   logging now preserves the original Retry result; connection/login UI fallback
   handlers also use the guarded sink, with injected callback-failure tests.
3. Photo and PDF UI wrappers put technical metadata into exception messages,
   which the file logger deliberately omits. Sanitized technical logging retains
   type/HResult/stack separately without forwarding messages/Data/report content.
4. On continuation, the owner's Report Center Designer serialization removed
   AutoGenerateColumns=false from all five grids. The unchanged Cells assertion
   caught this (reports-ui 7/15). Restored that runtime-only invariant in
   ReportsForm's constructor, preserving every customized Designer/resource byte.
   This does not alter the owner layout or relax the test assertion.

The new HardeningTests suite has 73 checks, including field-boundary cases and
actual UI-handler execution. Existing Driver/Enforcer UI suites now submit invalid
values for all four personal-name controls and verify per-field feedback/no write,
then save valid input. Existing functional assertions are retained. Added real one-second
SQL command timeouts after edit charge removal and deletion metadata, verifying
full original state restoration inside outer rollback transactions.

See [P7_A_FIELD_VALIDATION.md](P7_A_FIELD_VALIDATION.md) for every form/input group,
validation rules, coverage and limits. Names are validated on Save, not by silently
deleting keystrokes. Existing numeric names are preserved in SQL and remain
searchable; an explicit edited save requires correcting an invalid personal name.

## Negative-test coverage and risk review

All modes below are rerun in the full gate unless explicitly identified as an
approved scratch mode. Synthetic in-memory providers and temporary files do not
change application records. Field-level details are in the separate validation
inventory. Severity identifies the consequence of the gap, not an outstanding
unfixed defect.

| Area / risk | Existing coverage and P7-A gap | Isolation / authorization | Expected user result and preservation |
| --- | --- | --- | --- |
| Personal names / high data-quality risk | drivers/enforcers and editor suites; added numeric/Unicode/symbol rejection for all four name fields and edited records, plus positive names | Fake repositories, no SQL; authorized | Field error on Save; no write or automatic historical cleanup |
| Other form boundaries / medium | Existing per-module required, length, format, selection, date and amount tests; hardening adds explicit cross-module boundary matrix | Synthetic requests and UI; authorized | Correctable local field feedback; meaningful numbers in addresses/models remain valid |
| Startup/logging failure / high availability risk | startup-offline, auth, ui; added throwing log sink and actual connection/login fallback handlers | Fake connection/auth results and temporary log files; authorized | Retry/Exit or safe login failure; password cleared; logger cannot replace original failure |
| Diagnostics / high privacy risk | Existing file logger omits messages/Data; added nested sentinel and sanitized photo/PDF metadata checks | Fictional secrets/paths; authorized | Useful type/HResult/stack; no password/hash/connection string/personal content |
| SQL reads and constraints / high | Module tests and read-only SQL modes; tickets-sql covers actual duplicate/FK/eligibility failures and reconciliation | Read-only application DB; separately approved outer rollback fixtures in verification DB | Friendly retry/conflict/eligibility messages; existing rows preserved |
| Edit/delete transaction timeout / high | Existing injected failure/rollback/commit-acknowledgement tests; added real one-second SQL timeout after partial mutation | ticket-update-sql, ticket-delete-sql; separately approved rollback only | Technical-failure result; complete original header, metadata and child state restored |
| Session, repeated clicks and uncertain outcomes / high | auth, ui, ticket modules, reports UI/PDF and approved SQL suites | Fake session termination/commit hooks; no server-service interruption | Late results discarded, single operation, password recheck; Reload/Check Result where supported, no blind re-save |
| Photos / high evidence-preservation risk | photos, photos-ui and ticket update/read suites: invalid/corrupt files, confinement, permissions, missing images, staged recovery | Temporary images and injected failures; original photo manifest checked | Safe failure, retained original image and uncertain-outcome evidence |
| PDF / medium | reports-pdf, reports-pdf-ui: blocked/locked/changed destinations, cancellation, repeat export, atomic publication and logout | Temporary output trees; read-only SQL snapshots | Retry/Cancel; original destination remains intact on failure; no stale export |
| Customized Report Center / medium | Existing exact cell/paging/layout tests caught lost AutoGenerateColumns; runtime invariant restored | UI fixtures plus read-only SQL; owner Designer bytes untouched | Exact report columns and cells; usable filters/actions at normal/minimum sizes |

No additional durable master-data SQL packages were run. Service shutdown,
real network/power loss and IDE save/reopen are not simulated by claiming their
manual execution; existing injected failures and real command timeouts are the
bounded evidence used here.

## Commands and results

Commands run from the repository root; logs are under ignored tmp/p7-a.

| Command | Actual result |
| --- | --- |
| git status --short --branch; git log -3 --oneline; git ls-remote origin refs/heads/main | Clean main at 864c4049872ec6fe288cec8330c451b0e0e82144; live origin matched. |
| git switch -c codex/p7-a-hardening | Succeeded, retaining main. No staging/publication. |
| Get-FileHash inventory of tracked files and existing photo files | Saved entry-files.json and entry-photos.json; source/owner assets and runtime photos baselined before implementation. |
| powershell.exe -NoProfile -ExecutionPolicy Bypass -File tools/Test-ImplementedModules.ps1 -IncludeReadOnlySql | Fresh pre-production-change baseline 42/42, no timeouts, 24 existing warnings/zero errors. tmp/regression-20261208-201309-78e592e1/. |
| dotnet build ManilaTMO.sln --no-restore -c Debug; dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --hardening | Initial test-only build succeeded. Defect reproduction 59/70, exit 1: eight name-field failures, edited-name rejection, throwing startup logger and missing photo metadata. hardening-before.log; suite 545d9b17ce994ed8984ae6cbb79c48a6. |
| dotnet build ManilaTMO.sln --no-restore -c Debug | First fixed build failed with one test-only CS0122 (private AuthenticationTests.Account helper), 24 existing warnings. Corrected by constructing an independent synthetic account. build-fixed.log retained. |
| Same build; --hardening | Corrected incremental build passed; 73/73, exit 0. hardening-fixed-2.log; suite 047b9243312a42dc8fd4352eed4becce. Incremental zero warnings does not erase the 24 full-build warnings. |
| git diff --check | Passed; ordinary LF/CRLF notice for ConnectionCheckService.cs. |

### Final full regression gate

Executed after both Report Center corrections:

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File tools/Test-ImplementedModules.ps1 -IncludeReadOnlySql
```

Exit 0; **43/43 gate entries, zero timeouts, 26 warnings and zero build errors**.
Evidence: `tmp/regression-20261208-235636-1d58b9f2/results.csv` and adjacent logs.
The command began on 8 December and completed on 9 December in Manila.
This runner rebuilt with `--no-restore --no-incremental -c Debug` before testing.

Fresh included results: hardening 73/73, Report Center UI 15/15, PDF UI 11/11,
live read-only Report Center UI 16/16 and report integration 14/14. Final suite
artifacts respectively: `tmp/p7-a/a4c3530d2ee24ce7bcef3723a5995213/`,
`tmp/p6-b-redesign/f765261ca5894c4ba13000d943658c3d/`,
`tmp/p6-c/89c8d6b6ea1448849afa82070e718de2/`,
`tmp/p6-b-redesign/7fb6d872de2b48c0aa863c076cdebaa5/`, and
`tmp/p6-d/c1d24387e3fa4bd18ea950b37337fb9c/`.

Post-gate comparison: zero differences across all 275 final source-manifest
entries; all nine owner UI files and all three original photos still match.
No source changed after that gate. Documentation-only finalization followed.
Earlier failures below are retained as reproduction/repair history, not current
passes. Whole-tree whitespace findings in owner files remain documented below.

### Separately approved rollback-only SQL results

Executed sequentially after the repaired UI build, each with
`dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- <mode> --allow-scratch-writes`.
All four commands exited 0. Target guards and outer rollback transactions stayed
enabled. Identity counters may advance as separately approved; no original rows
were deleted, rewritten or reseeded.

| Mode | Actual result | Retained evidence |
| --- | --- | --- |
| --tickets-sql | 33/33 | tmp/p7-a/tickets-sql.log; tmp/p4-a/33f721914b044f0bb11252519c406d63/ |
| --ticket-update-sql | 26/26, including real timeout after charge removal | tmp/p7-a/ticket-update-sql.log; tmp/p5-b/a8025ff2c199466baac6f94958eef191/ |
| --ticket-delete-sql | 29/29, including real timeout after deletion metadata | tmp/p7-a/ticket-delete-sql.log; tmp/p5-c/57a028dfccde406cba8c9bfc6b2627ac/ |
| --reports-sql | 23/23 | tmp/p7-a/reports-sql.log; tmp/p6-a/dc3568b5fa7f4a5bbffea322424837d3/ |

All original values in the ten application tables and the verification tables
passed preservation checks. Edit/delete/report suites also confirmed original
application photographs unchanged. Timeout cases returned TechnicalFailure and
matched the complete original ticket snapshot after repository rollback.

## Owner UI continuation

The owner requested continuation and reported customizing forms while away.
Captured `tmp/p7-a/owner-ui-resumed.json` for nine files: PasswordConfirmDialog
Designer/resx, ReportsForm Designer/resx, TicketDetailsForm Designer/resx,
TicketEditForm Designer, TicketsForm Designer/resx. These are owner edits, not
P7-A styling changes. No resets or reformatting. Functional/layout assertions
remain; the cosmetic label expectation is adjusted as explained below.

The first P7-A gate (before these customizations) passed 43/43 at
`tmp/regression-20261208-202021-34556459/`, 24 warnings/zero errors. It is not used
as proof for the changed UI. The resumed rebuilding gate at
`tmp/regression-20261208-234721-c5a22426/` builds with 26 warnings/zero errors,
and finished 40/43 (three failing modes, no timeouts): reports-ui 7/15,
reports-ui-readonly-sql 2/16 and reports-integration-readonly-sql 3/14. The first
runtime fix then passed 14/15 targeted UI checks; its remaining failure was an
exact-case label assertion against the owner's new uppercase STATUS label.
The label assertion now compares the same word case-insensitively; all parent,
clipping, grid, action and cell assertions remain. The layout test also explicitly
leaves maximized state so requested normal/minimum sizes are actually exercised.
No owner layout was changed to satisfy a test.

Rebuild and targeted `--reports-ui` passed 15/15, exit 0:
`tmp/p7-a/build-owner-label-check.log`, `reports-ui-owner-label-check.log`, suite
`tmp/p6-b-redesign/c50525e972114cde812dbf021f601d53/`. The preceding 14/15 failure
is retained in `reports-ui-owner-grid-fix.log`. Inspected the generated R10 minimum
size screenshot: wrapped filters, actions, grid scrolling and footer are visible.

Two owner-tree warning additions: CS0649 PasswordConfirmDialog.components is not
assigned (no nonvisual container-managed components are initialized; controls
still dispose through the form), and CS8600 ReportsForm resource cast at line
3282. No failure requiring a Designer rewrite was established. Combined warning
inventory: 12 CS8600, four CS8602, nine CS0414, one CS0649. Preserve owner files.

Whole-tree `git diff --check` reports 674 whitespace findings in owner files
(exit 2); preserved. A new README EOF blank introduced by documentation was
removed. Scoped P7 docs/services/infrastructure/tests/tools check passes (exit 0).
Static schema dictionary passes 107 columns/ten tables/13 FKs/11 unique keys.
SQL syntax passes 23 files, 93 embedded batches and two parser self-checks;
these are offline inspections, not new schema deployment.
Executed `powershell.exe -NoProfile -ExecutionPolicy Bypass -File database/verification/Test-SchemaDictionary.ps1`
and the corresponding `-File database/verification/Test-SqlSyntax.ps1`; both exited 0.

## Security/privacy and warning review

FileExceptionLogger uses LOCALAPPDATA/ManilaTMO/Logs, omits exception Message/Data,
limits nested traversal to eight, records technical type/HResult/stack and SQL
number/state/class, and catches common file-access failures. Contexts are operation
labels, not user inputs. Synthetic sentinel tests cover nested password/hash,
connection-string and personal-data content. Blocked directories and throwing
sinks are distinct tests. No real credentials or full personal records are printed.

Authentication retains 600,000-iteration PBKDF2-SHA256, salted hashes, fixed-time
comparison, malformed/inactive rejection and password-buffer clearing. SQL inputs
remain parameterized; report SQL fragments are fixed source literals. No RBAC,
registration, account provisioning or detailed Activity Log is added.

Original warning baseline: 11 CS8600 resource casts in ConnectionCheck/Login/Main Designers;
four CS8602 Graphics dereferences in Personnel/Vehicle/Violation/Enforcer painting;
nine CS0414 unused Personnel Designer fields. All 24 are pre-existing. No runtime
defect requiring a Designer change was reproduced; no suppression/layout rewrite.

## Preservation and historical evidence qualification

Planning checked the retained P6-D 42/42 CSV and documented 14/14 integration,
23/23 rollback results. These were historical, not P7 execution. Of 272 prior
source-manifest hashes, 175 matched, 93 differed only by line endings and four
were not explained by that comparison (TicketSnapshotReader, PasswordConfirmDialog
Designer, TicketEditForm Designer, ReportPdfDocument). Git showed no source changes
between P6 ef9557c and main 864c404. No unexplained historical hash was relabeled a
match; P7 uses its new entry manifest and fresh building gate.

Preservation comparison after the approved rollback runs: nine/nine owner UI
files match the continuation hashes; 79/79 other protected Designer/resource,
asset, database and project files match entry hashes; three/three original runtime
photos match entry hashes. No tracked deletions. JSON evidence is retained under
tmp/p7-a as owner-ui-preservation.json, protected-files-preservation.json and
photos-preservation.json. final-source-manifest.json covers 275 source/test/tool/
database/asset files for the final gate. Planning documents remain untouched.

## Acceptance limits

No independent IDE save/close/reopen, real power/network interruption, physical
printing or universal DPI result is claimed. Existing ABA/writer-provenance and
memory-only non-photo draft limitations remain. Large previews use memory and
native rendering may finish before cancellation takes effect. No new deployment,
backup/restore or dependency-vulnerability certification is implied.

Stop after P7-A; owner acceptance and Git publication remain pending.

For owner review: try numeric/pasted names in both new and existing Driver and
Enforcer editors, then a valid accented or hyphenated name; review the customized
Report Center and password-confirmation UI. These are suggested acceptance checks,
not claimed manual results. No commit, push, merge or later phase was performed.

# P7-D final acceptance and capstone delivery verification

10 December 2026 (Asia/Manila). **P7-D core isolated live rehearsal completed and
verified from screenshots, owner report, and read-only database checks.** The full
reports portion of the proposed rehearsal was skipped at the owner's request.
No P8 or Git publication is authorized.

## Authorization and entry state

The owner approved [P7_D_PLAN.md](P7_D_PLAN.md) in chat: "I approve implementing
the P7-D plan," then separately approved the isolated rehearsal. Authorized work
included the narrow one-time fixture, isolated live EXE workflow, read-only SQL
verification, documentation and build/test artifacts. No unrelated SQL suite,
backup/copy, restore, service/permission change, or republish was authorized.

Entry branch: `codex/p7-a-hardening`; HEAD:
`864c4049872ec6fe288cec8330c451b0e0e82144`. There were **37 modified** and **16
untracked** files, nothing staged. Pending P7-A/B/C and owner-designed Forms were
preserved. Planning checked **278/278** P7-C final source entries and the release
ZIP checksum; no source reset or earlier-manifest restoration was performed.

Entry evidence directory:
`tmp/p7-d/implementation-6c93f847c83741f49f800677318cb2fb/`.
It captures **376 existing files**, all **four** runtime photos, entry Git state,
and a copied read-only fingerprint helper. The helper was copied to this new
directory so the earlier P7-C before/after receipts were not overwritten. Its SQL
is SELECT-only; its inherited application-name label says P7-B, which is merely
diagnostic connection metadata, not the phase of this execution.

## Actual commands and outcomes

All commands ran from the repository root. Evidence paths are relative to it.

| Command/check | Actual result |
| --- | --- |
| `git --no-optional-locks status --short --branch`, `git branch --show-current`, `git log -5 --oneline`, `git diff --stat`, `git diff --cached --stat` and source/SQL/test reads during planning | Existing pending work inspected; no branch/index/history changes |
| `Get-Content`, `rg`, Python `-B -X utf8` with pypdf on Case_Study_7.pdf | Requirements/handoffs/source/scripts reviewed; one initial `rg docs/P7*` Windows wildcard error was corrected with `rg ... docs -g 'P7*.md'`; no PDF/file edits |
| `Get-FileHash`, `Import-Csv` in planning | 278 source matches, P7-C ZIP checksum matches; earlier 43/43 and 11/11 CSVs inspected, not represented as new executions |
| Entry Git/file/photo inventory | 376 files and four photos recorded in unique evidence directory |
| `powershell.exe -NoProfile -ExecutionPolicy Bypass -File tmp/p7-d/implementation-6c93f847c83741f49f800677318cb2fb/Capture-ReadOnlyState.ps1 -Label before` | Restricted attempt exit **1**, SSPI "target principal name is incorrect / Cannot generate SSPI context"; same command with normal Windows authentication exit **0**, ten tables/42,098 rows |
| `powershell.exe -NoProfile -ExecutionPolicy Bypass -File tools/Test-ImplementedModules.ps1 -IncludeReadOnlySql` | Normal Windows authentication; wrapper exit **0**; **43/43**, zero timeouts; rebuild **26 warnings, zero errors** |
| `powershell.exe -NoProfile -ExecutionPolicy Bypass -File tools/Test-PublishedApplication.ps1 -PublishReceipt tmp/p7-c/publish-d679b4136369480487cf08befed5893b/publish-receipt.json -IncludeReadOnlySql` | Normal Windows authentication; wrapper exit **0**; **11/11**, zero timeouts; original release preserved |
| Same read-only fingerprint command with `-Label after` | Exit **0**; ten tables/42,098 rows; every stored value matches before |
| Bundled Python `-B -X utf8 tmp/p7-d/implementation-6c93f847c83741f49f800677318cb2fb/Check-Preservation.py` | Exit **0**; approved file scope, all protected files/photos, database equality, original ZIP and local links verified |
| Scoped `git diff --check` on README/status/changelog/handoff | Exit **0** |
| Whole-tree `git diff --check` | Exit **2**; **674 preserved owner whitespace findings**, all in unchanged entry files; no owner formatting cleanup |
| `git diff --cached --quiet`, branch and HEAD checks | Exit **0** for empty staged diff; same branch/HEAD |

No fresh SQL seed/import/provisioning, SQL mutation/rollback suite, setup self-test,
backup/restore, service stop, IDE save/reopen, code repair or republish was run.
No test assertion was changed. The authentication failure was an environment
failure and is retained; SQL encryption/settings were not weakened.

## Full regression

Evidence: `tmp/regression-20261209-211303-b59801df/results.csv`.
Every one of **43** entries exited **0**, `TimedOut=False`; the wrapper exit **0**
was collected directly. This P7-D receipt has no missing terminal-exit qualification.
The build's **26 warnings** match the previous P7-C log's 26 distinct full warning
lines exactly; no additions/removals. Existing warnings are not a clean-warning pass.

Representative final results: hardening **73/73**, PDF **27/27**, preview/UI
**11/11**, finalized ticket/photo read **6/6**, report integration **14/14**.
All earlier authentication, personnel, driver, vehicle, violation, enforcer,
ticket/photo/update/delete, startup and read-only SQL modes passed. SQL mutation
coverage remains the historical evidence explicitly identified in the checklist.

### Ten-report matrix

Current-source matrix:
`tmp/p6-d/27274974565c4c8487d041c1e49d86a7/acceptance-matrix.json`.
It independently compares SQL, all grid cells/pages and ordered saved-PDF column
values, and checks every original table/photo afterward. Counts reflect this run.

| Report | SQL / grid / PDF rows | Preview / PDF pages | Result |
| --- | --- | --- | --- |
| R-01 Drivers by Age | 2 / 2 / 2 | 1 / 1 | Pass |
| R-02 City or Municipality | 2 / 2 / 2 | 1 / 1 | Pass |
| R-03 Drivers by Gender | 2 / 2 / 2 | 1 / 1 | Pass |
| R-04 Vehicles by Color | 2 / 2 / 2 | 1 / 1 | Pass |
| R-05 Vehicles by Make | 2 / 2 / 2 | 1 / 1 | Pass |
| R-06 Personnel by Last Name | 2 / 2 / 2 | 1 / 1 | Pass |
| R-07 Violations by Name | 52 / 52 / 52 | 12 / 12 | Pass |
| R-08 Violations by Fine Amount | 52 / 52 / 52 | 12 / 12 | Pass |
| R-09 Driver Violations by Date | 7 / 7 / 7 | 2 / 2 | Pass |
| R-10 Driver Violations by Location | 7 / 7 / 7 | 2 / 2 | Pass |

First service loads were approximately **7.4-41.5 ms**, warm medians **5.0-5.5 ms**;
preview preparation **128.3-1,066.2 ms**. These are local observations on the small
current dataset, not guarantees or a forced cold-cache benchmark. Raw timings,
applied filters, reference dates, PDF paths and separate save/inspection measures
remain in the JSON. R-09/R-10 count charges, not distinct tickets.

## Existing release verification

Evidence: `tmp/p7-c/verification-241f832db6b24a95a9cc0aa08c1ab2bc/results.csv`.
**11/11**, zero timeouts; wrapper exit **0**. The runner extracts into a fresh path
with spaces and builds a separate test host with locked dependencies. Only test
copies receive additional test files and temporary settings. Shared production
bytes must match the original package; no distributable was rebuilt or replaced.

Published deployment **4/4** checks assembly/runtime hashes and paths, adjacent
configuration independent of CWD, all ten synthetic PDFs/previews, and the actual
hidden EXE's safe failure/Retry behavior. Published SQL deployment **1/1** verifies
the actual EXE reaches Login after successful Retry using the bundled CLR.
Synthetic navigation, driver/vehicle populated cells, stored tickets/photos and
all ten independent SQL/grid/preview/PDF comparisons also pass.

Package report matrix:
`tmp/p6-d/1ee2f9834dde4f41b8d64be7b95129d2/acceptance-matrix.json`.
Deployment check directories:
`tmp/p7-c/checks-765b76b78c0c4112b6fe2c7eaf3cbd5a/` and
`tmp/p7-c/checks-e5b99a66a0124ebfa09c588a6981f715/`.
These automated probes are distinct from the owner's private interactive checks.
Original ZIP identity and installation instructions are in [delivery](CAPSTONE_DELIVERY.md).

## Owner acceptance and remaining rehearsal

The owner was asked whether they had opened the published P7-C EXE and privately
checked login, navigation/searches, stored photos, report previews/PDF saving and
logout/restart. On 9 December the owner answered:
**"Completed all listed checks successfully".** Record that as owner-reported
acceptance of exactly those checks; no agent-observed credential entry is claimed.
The answer does not enumerate every search/report, a timed rehearsal, physical
printing, DPI settings, Designer round trip, clean machine or create/edit/delete.

The [demo script](DEMO_SCRIPT.md) records the executed core rehearsal against only
the existing `ManilaTMO_P4A_CommitVerification` target: **17 new fictional rows**,
three unique tickets with six charges, bounded changes to those new rows, one
privately provisioned account and no photo writes. Its full report-export portion
was omitted at the owner's request. No prior fixture was repurposed or removed;
source setup/test allowlists were not widened.

Clean-machine testing remains unavailable per the P7-C owner response. Backup,
photo copy and restore remain documented only. The live core create/edit/delete
walkthrough is complete; see the 10 December receipt below for its limits.

## Final preservation and handoff

Database before/after fingerprints match every stored value in all ten tables,
including account hashes, deletion metadata and historical fine/name snapshots.
Final file/photo/documentation checks passed and are recorded in
`tmp/p7-d/implementation-6c93f847c83741f49f800677318cb2fb/preservation-and-documentation.json`.
Of **376** entry files, **372** are unchanged and only the four approved existing
README/handoff files changed; **six** P7-D documents are new and none was removed.
All **278/278** P7-C final source entries still match. Production code, tests/tools,
SQL, original plans, **41 Designer/resource files**, owner assets and all **four
runtime photos** are byte-identical. No extra photo appeared. The original ZIP
also matches its recorded length and SHA-256. All **240** local Markdown links
in the ten affected documents resolve; fences/new-document whitespace checks pass.
The 674 existing whole-tree whitespace findings remain in preserved files.

The preservation script also writes a 278-entry final-source manifest and a full
382-file current repository manifest for handoff. Documentation-only completion
did not alter the tested source, so no redundant rebuild was performed afterward.

At this receipt's preparation, the work was on `codex/p7-a-hardening`, HEAD
`864c404`, with P7/owner work uncommitted and nothing staged. Local evidence and the ZIP remain under ignored `tmp/`; they
are not uploaded or part of a Git checkout. A later delivery needs an explicit
artifact transfer/publication decision. Stop at P7-D's outstanding acceptance
boundary; do not begin optional P8, SQL writes or Git publication automatically.

## 10 December core rehearsal receipt

The owner approved the isolated rehearsal and privately provisioned and signed in
as `p7d.rehearsal.a`. The fixed existing target was
`ManilaTMO_P4A_CommitVerification`; the exact packaged P7-C EXE ran from
`tmp/p7-d/rehearsal-20261209-a/App/` with only that copy's adjacent database
setting pointed at the isolated target. Eight dependencies were committed by the
narrow one-time helper. No password or account hash is recorded here.

The owner supplied seven walkthrough screenshots and reports that duplicate ticket
number validation worked; the catalog fine edit left ticket charges unchanged;
EDIT remarks changed without changing its ticket number or charges; a wrong
password left DELETE intact; the correct password soft-deleted it; and refresh
left the other two tickets active. The screenshots visibly corroborate these
results. SEARCH review shows the violating driver differs from registered vehicle
owner, two charges of PHP 100 and PHP 250, PHP 350 total, Manila location, remarks,
and no photo. Ticket details for SEARCH and EDIT show the recorded Alpha fine
remains PHP 100 after the catalog form displays PHP 125. The DELETE confirmation
shows the wrong-password failure; the following screen says deleted with historical
records and photos retained. The refreshed list shows SEARCH and EDIT active.
The initial review screenshot says no ticket was saved yet because it was taken
before the subsequent save; later details/list screenshots and SQL confirm save.

Read-only command `dotnet run --project tools/ManilaTMO.Rehearsal --no-build --
--inspect` exited 0. It confirmed all original rows in all three fingerprinted
databases match; isolated-target deltas are exactly AgencyPersonnel 1, Drivers 2,
Tickets 3, TicketViolations 6, TrafficEnforcers 1, UserAccounts 1, Vehicles 1,
Violations 2, with zero GeographicLocations and LicenseTypes additions (17 total).
The three expected ticket numbers are present; SEARCH and EDIT are active, DELETE
is soft-deleted; all have null photo references and two retained charges totaling
PHP 350. EDIT remarks are `P7-D reviewed remarks`. The PHP 100/250 snapshots and
current PHP 125 catalog fine are supported by screenshot evidence. Original-row
preservation includes all prior ticket charges and historical fine snapshots.

The earlier Python preservation checker could not be rerun in this continuation:
its `python.exe` WindowsApps launcher was inaccessible. An explicit PowerShell
hash comparison of every entry photo was also not completed. Therefore the core
rehearsal verifies SQL original-row preservation, null photo links on all three
new tickets, and no photo actions reported; a fresh byte-for-byte check of the
whole pre-existing photo inventory remains unverified. The original P7-C ZIP hash
was re-read and still matches. The proposed all-ten live report viewing/PDF export
portion was intentionally not performed to keep the owner-assisted walkthrough
short. Earlier 43/43 and 11/11 automated runs remain the current automated suite
receipts; they were not rerun after this documentation-only update.

No production/source/test/Designer/SQL script, original data or photograph was
changed. The rehearsal helper is a new uncommitted tool under
`tools/ManilaTMO.Rehearsal/`. No SQL schema/write scripts were executed for tickets;
all three ticket workflows and catalog/remarks/delete actions used the published
EXE. No backup, restore, cleanup, republish or Git operation occurred. The current
P7-D implementation scope now includes the helper and rehearsal evidence under
`tmp/p7-d/rehearsal-20261209-a/`; recheck Git status before any later handoff.

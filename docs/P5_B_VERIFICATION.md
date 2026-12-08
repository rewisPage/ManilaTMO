# P5-B verification — ticket editing and transactional updates

**5 December 2026 (Asia/Manila).** Owner approved executing P5_B_PLAN, including
historical-reference validation, photo retention and bounded rollback-only tests.
Implementation and the approved test package are complete. **Owner reports form
review and explicitly approved package execution.** The initial durable run stopped
on a test-helper path guard; corrected read-only probes and a bounded continuation
completed the remaining checks on the same fixture. See the execution addendum.

Work remains uncommitted on `codex/p5-a-ticket-retrieval`, based on P4
`a5efa7e002ae41b588e83f9494b22b25f40392c6`. P5-A is retained, including its
uncommitted work. No staging, commit, push, merge, reset or branch switch.
No P5-C/P5-D/P6 implementation or schema change occurred. Durable test writes were
confined to the newly approved isolated fixture.

## Approved durable execution and post-review gate — 5 December

The owner stated: "I had reviewed the form, I approve executing the test package.
Do not start P5-C." Record form review as reported. No independent Visual Studio
Designer save/close/reopen or completion of every manual checklist item is claimed.
All 202 source/database/test/tool hashes matched the previous handoff at entry.

Commands actually executed and results:

| Command/check | Actual outcome |
|---|---|
| `powershell.exe -NoProfile -ExecutionPolicy Bypass -File tools/Test-TicketUpdateCommit.ps1 -ExecuteApproved` | Executed once; exit 1, **5/7 reported checks passed**. Build: 24 existing warnings, zero errors. Stopped at the first failed operation group; no fresh-fixture rerun. |
| `dotnet build ManilaTMO.sln --no-restore -c Debug` after helper repair | Exit 0; incremental build, zero warnings/errors. |
| `dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --ticket-update-photo-probe <original-photo-root> <retained-file>`, for the retained JPEG and PNG | Both exit 0; separate-process read-only decoding. |
| `powershell.exe -NoProfile -ExecutionPolicy Bypass -File tools/Test-ImplementedModules.ps1 -IncludeReadOnlySql` | Exit 0, **31/31**, no timeouts; full rebuild: 24 existing warnings, zero errors, 9.21 seconds. P5-B service/photo **22/22**, UI **12/12**, read-only SQL **5/5**. |
| `powershell.exe -NoProfile -ExecutionPolicy Bypass -File tools/Resume-TicketUpdateCommit.ps1` | Exit 0; scope-only output without SQL. |
| `powershell.exe -NoProfile -ExecutionPolicy Bypass -File tools/Resume-TicketUpdateCommit.ps1 -ExecuteApproved` | Exit 0, **4/4**; incremental build zero warnings/errors. Completed only remaining checks on retained ticket 18; no new SQL rows or second fixture set. |
| `sqlcmd -S '.\SQLEXPRESS' -d ManilaTMO_P4A_CommitVerification -E -C -b -Q "<SELECT-only inspection>"` | Final ticket/charge and fixture-count queries exit 0. An earlier inspection failed on reserved alias RowCount; corrected to RecordCount, with no mutation. |

Initial failure: the extra finalized-photo probe reused P4's helper, which rejects
photo roots outside `tmp/p4-c`. P5-B correctly uses `tmp/p5-b`. The JPEG SQL commit,
injected promotion fault, separate-process recovery, SQL reconciliation and old
image preservation had already succeeded before this extra probe failed.
The original-row preservation check also passed. This was a harness failure,
not evidence of a production update failure.

Added a P5-B-only read-only child probe, preserving P4's root guard. Its regression
checks successful JPEG decoding without file changes and rejection of an outside
root. The expected negative probe prints a FAIL line inside a passing assertion;
the suite's final result is 22/22. Only TicketUpdateCommitTests.cs and
TicketUpdateTests.cs changed from the 202-file entry source manifest, plus the new
bounded continuation wrapper. Production forms/services/repositories and owner
Designer/resources/assets were unchanged in this test-execution turn.

The continuation required the exact retained snapshot, ticket number, original
encoder, editor and original settings/photo root. Under the existing approval it
performed only the outstanding lost-acknowledgement PNG replacement and association
removal. It preserved every other isolated row, all charge rows, application/scratch
values and all four images already present. One remaining approved PNG was added.
Real two-connection serialization and rollback-after-removal passed in the initial
run; both photo recoveries used separate processes. No physical network/power cut
was performed.

Retained result: ticket **18**, `P5B-E9869ADF4FFF47F38F92B0B55AFE6A3C`,
original encoder **14**, editor **15**, original encoded time **2026-12-05 18:42:25**.
PhotoRelativePath is NULL, IsDeleted is false; charge rows **29/30** total
**PHP 69.12**. SELECT-only fixture enumeration confirms **13 retained rows**:
2 personnel, 2 accounts, 2 drivers, 1 vehicle, 1 enforcer, 2 violations,
1 ticket and 2 charges. The original all-table delta assertion was not reached
after the stop; do not describe it or the initial run as 9/9. The continuation
proved no additional rows were inserted and the final enumeration verified the
expected fixture counts. Three finalized photos (two PNG/one JPEG) and both
source images remain. Staging/pending/update marker folders are empty. Both
existing application photos match the entry SHA-256 baseline with no added file.

Evidence:

- Initial run: `tmp/p5-b/ab6475f99fb94c32b658c947ea45fcb1/`.
- Continuation: `tmp/p5-b/863a32861af0434ea2ea7af2a2b4a2ac/`.
- Logs, photo baseline and final fixture counts:
  `tmp/p5-b/durable-approval-20261205/`.
- Fresh gate: `tmp/regression-20261205-184612-777e5209/`.

Approval is consumed by this completed package; do not automatically repeat the
fixture-producing run or its continuation. Retain all evidence/fixtures. Keep
P5-A/P5-B uncommitted and unpushed; **stop before P5-C**.

The implementation-era results below are historical; this addendum supersedes
their pending-review/durable-execution statements.

Final handoff validation: `git diff --check` exited 0 (existing LF/CRLF notices);
untracked text checks found zero whitespace/conflict-marker issues. All **87**
local links across the seven updated documents resolve. Of the **202** entry
source/database/test/tool files, **199** are unchanged; the differences are the
two test files and test README. The new continuation wrapper is additive.
The updated **203-file** manifest is `tmp/p5-b/post-durable-source-manifest.json`;
the original manifest remains intact. Branch/HEAD remain
`codex/p5-a-ticket-retrieval` / `a5efa7e002ae41b588e83f9494b22b25f40392c6`.

## Implemented behavior

- Added a separate Designer-compatible TicketUpdateForm with read-only ticket/
  original encoder/time, historical selections, incident fields, explicit charge
  grids, change review, photo action, Save Changes, Cancel/Hide, Reload and
  Check saved result / photo. Existing TicketEditForm remains create-only.
- Added complete typed header/charge snapshots and dedicated update service/
  repository. SQL compares every persisted original header field and exact child
  row identity/name/fine under transaction locks. It detects child-only and
  same-second changes without relying only on UpdatedAt.
- Header and charge changes are atomic. Unchanged inactive master references may
  remain; changed references must be active. Manila geography, actor eligibility,
  incident time, distinct/nonempty charges and reviewed new catalog prices are
  rechecked. Original ticket number/encoder/time/deletion metadata are never
  assigned by the update statement. Effective no-op leaves UpdatedAt untouched.
- Retained charge rows keep their original identity/name/fine. Deliberate removal
  and re-addition inserts a new row at the current active catalog price. Catalog
  changes after selection require renewed review; no silent repricing.
- Keep/Add/Replace/Remove photo handling uses a separate versioned `.updates`
  marker/lease namespace, editing-account binding and full intended-state digest.
  P4 create-marker behavior remains intact. Finalized superseded files are retained
  indefinitely; removal clears only the association. Known failure may clean only
  this attempt's new temporary files. Uncertain outcomes retain evidence.
- An acknowledged SQL commit stays saved if photo promotion fails. Uncertain
  writes freeze Save until reconciliation; matching/original/third stored states
  have different outcomes. Session invalidation and stale/disposed callbacks are
  guarded. Verification-only SQL receipts cannot finalize photos.
- Main owns one editor per ticket and reuses it; list closure preserves edit
  drafts and the P4 entry draft. Confirmed updates refresh applied list filters and
  an open detail view for that ticket. Four P5-A searches and explicit columns
  remain intact. No deletion/password controls were added.

## Actual commands and results

Final rebuilding gate:

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File tools/Test-ImplementedModules.ps1 -IncludeReadOnlySql
```

**31/31 entries passed**, every entry exit 0, no timeouts. Full rebuild:
**24 existing warnings, zero errors**, 6.15 seconds.
Evidence: `tmp/regression-20261205-123632-23ed5bb7/results.csv` and per-check logs.
The preceding full gate also passed 31/31 at
`tmp/regression-20261205-122839-14b23422/`; the later run covers final refinements.
After resumption, the old process handles were no longer available; the completed
results.csv and suite logs were read directly. No pass is inferred from a lost
process handle.

| Check/mode | Final result | Evidence directory/file |
|---|---:|---|
| `--ticket-update` | **21/21** | `tmp/p5-b/5e95d02962184eef823ac3c0d41a6ac8/` |
| `--ticket-update-ui` | **12/12** | `tmp/p5-b/233bb55523f14bb5b26ed2ee3334dee0/` |
| `--ticket-update-readonly-sql` | **5/5** | `tmp/p5-b/4e175596ba5349718e03c11881bb69ef/` |
| `--ticket-update-sql --allow-scratch-writes` | **25/25** | `tmp/p5-b/599385035e604223bf28f02d8f4fd4e8/` |
| `--tickets-sql --allow-scratch-writes` | **33/33** | `tmp/p5-b/tickets-sql-regression.log`; `tmp/p4-a/968cf63a43e84d948229c5ff5b1d4188/` |
| `--tickets-ui-sql --allow-scratch-writes` | **6/6** | `tmp/p5-b/tickets-ui-sql-regression.log`; `tmp/p4-b/8662645b7d564227962eca2dbce18a66/` |
| `--photos-sql --allow-scratch-writes` | **6/6** | `tmp/p5-b/photos-sql-regression.log`; `tmp/p4-c/c96a6d2ef2b94562a2a42baa05df95cf/` |
| `--ticket-read-sql --allow-scratch-writes` | **11/11** | `tmp/p5-b/ticket-read-sql-regression.log`; `tmp/p5-a/0577e1f566414161bcea2fbbf4d2b445/` |

The mode commands were invoked as:

```powershell
dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- <mode-and-flags>
```

The final gate invokes the three safe P5-B modes itself. Its earlier module
service/UI/read-only checks all passed, including populated driver/vehicle and
ticket/charge cells. Mutation suites ran separately, never inside the gate.
Normal-access execution was used for approved local SQL/Windows authentication;
no automatic approval rejection blocked a check.

Additional checks actually executed:

- `dotnet build ManilaTMO.sln --no-restore -c Debug` during implementation:
  zero errors. The initial implementation and test build reported the 24 existing
  warnings. A later package-only incremental build exposed one new CS8602 at
  Environment.ProcessPath; it was fixed. Final full build is back to the existing
  24 warnings. Logs: `tmp/p5-b/build-initial.log`, `build-tests.log` and
  `build-package.log` (the latter records the temporary warning).
- `powershell.exe -NoProfile -ExecutionPolicy Bypass -File tools/Test-TicketUpdateCommit.ps1`:
  exit 0, preparation-only message, **no SQL connection**.
- `--ticket-update-sql` without `--allow-scratch-writes`: expected exit **1**
  before SQL. `--ticket-update-commit-sql` without `--allow-isolated-writes`:
  expected exit **1** before SQL. These deliberate guard failures are not passes
  of mutation/durable suites.
- Git status/branch/HEAD, source SHA-256 comparisons and `git diff --check` were
  inspected. Exploratory reads of presumed filenames and patch-wrapper syntax
  errors were corrected; failed wrapper parsing performed no file writes.
  Some large read outputs were truncated and replaced with targeted reads.
  No build or test suite failed during the implementation.

## Acceptance evidence and limits

| Uploaded brief cases | Verified within approved scope |
|---|---|
| 1–2 Remarks, flags, incident details | Exact SQL values, a change to another Manila barangay, invalid geography/time, no-op metadata. |
| 3–6 Reference changes/history | Active replacements, unchanged inactive driver/vehicle/enforcer, rejection of each inactive replacement and a missing ID. |
| 7 Immutable metadata | Full read-back header equality except editable fields/UpdatedAt; original number/encoder/time/deletion metadata preserved. |
| 8 Historical prices | Retained child identity/name/fine survives catalog repricing/renaming/deactivation. |
| 9–11 Add/remove/re-add | Current catalog snapshots, deliberately new row identity, kept-row preservation and exact persisted total. |
| 12–13 Empty/duplicate charges | Both service and SQL repository reject malformed requests before writing. |
| 14 Atomic rollback | Faults after header, removal and insertion restore the full original ticket; failed rollback reports uncertainty. |
| 15 Stale forms | Same-UpdatedAt header change, child-only edit, case-sensitive and nullable changes reject without overwriting. |
| 16 Deleted ticket | Load/update refusal; service/photo recovery also rejects deleted snapshots. |
| 17 Photo actions | PNG/JPEG validation/promotion, new filenames, old-byte retention, Keep/Remove and uncommitted-photo guards. |
| 18 Failures/uncertainty | Controlled provider/commit-result doubles, preparation/promotion/cleanup faults, wrong actor/database/digest, corrupt evidence and reopened-store recovery. Real commit/race/separate-process evidence is recorded in the execution addendum above. |
| 19 Unrelated records | All-column original-row fingerprints in all ten application/scratch tables match; all existing application photo bytes remain unchanged. |
| 20 Earlier modules | Final 31-entry full gate plus separately rerun P4/P5-A mutation regressions above. |

Runtime STA tests cover immutable/populated fields, active lookup replacement,
catalog paging, pricing labels, duplicate/empty selections, dirty cancel/reload,
pending hide/reopen, duplicate Save, logout/late callbacks, list refresh and
Main-owned editor/P4 draft reuse. Normal/minimum-size screenshots were generated;
minimum people/incident/charges captures were inspected. This is not an actual
Visual Studio Designer save/close/reopen observation.

No owner demonstration ticket was edited. Scratch cases create their own
fictional fixtures and always roll back. Identity counters may advance; there
was no reseed. Source-image and photo-failure fixtures are isolated under ignored
`tmp/p5-b`. Nothing automatically purges retained images or previous evidence.

Full-state comparison cannot detect an exact same-second change-and-revert (ABA)
when every compared field returns to its original value. Matching stored content
does not prove writer provenance without a durable operation ID. Non-photo drafts
remain session-memory state and are never automatically replayed after restart.
Photo recovery requires the original editing account; other eligible accounts
may view finalized photos. Local filesystem/decoder limitations remain those of
the existing P4 photo store. Missing optional media does not invalidate a ticket.

The [durable package](P5_B_COMMIT_TEST_PLAN.md) was subsequently approved and
executed as recorded above. Real commits, cross-connection serialization and
separate-process recovery are covered; physical network/power-loss remains untested.

## Preservation and Git review

Entry baseline: `tmp/p5-b/baseline.json` captured 185 enumerated existing source/
database/test/tool files. The implementation changes nine existing code/tool
files for composition, edit navigation, photo partial declaration and test dispatch/
gate; README gains phase instructions separately. All other captured files remain
unchanged. The earlier 187-file P5-A baseline additionally covers ignored owner
project files. **77** protected existing Designer/resx/project-user/database/asset
files (excluding the intentionally extended P5-A TicketsForm Designer) still
match. TicketEditForm, all earlier master-form Designers, resources and original
SQL/planning documents remain intact.

The nine integration files are MainForm.cs, ManilaApplicationContext.cs,
Program.cs, TicketsForm.cs/.Designer.cs, TicketDetailsForm.cs, TicketPhotoStore.cs,
smoke-test Program.cs and Test-ImplementedModules.ps1. TicketsForm retains its
original explicit columns and typed source; only an Edit action is added.
New models/repository/service/photo contracts, editor files and tests are additive.
No unrelated working-tree change was reset. Git status includes earlier P5-A
modifications that predate this implementation.

Final handoff checks: **185** entry files compared, **10** expected changes
(nine integration files plus README), **175 unchanged**. All **77** protected
earlier Designer/resource/project-user/database/asset files match. Final
`git diff --check` exited 0 with ordinary existing LF/CRLF notices; explicit
untracked-file checks found zero whitespace/conflict-marker issues. All **85**
local Markdown links across the seven phase/status/handoff/test documents resolve.
Final minimum-size charges and review captures were also inspected. The final
source manifest is saved at `tmp/p5-b/final-source-manifest.json` for subsequent
owner/Designer review; do not assume later edits match it without checking.

## Owner review and stop point

1. Open Main → Driver Violations → select a ticket → Edit Selected. Inspect the
   read-only number, original encoder/time, inactive historical references,
   populated charge prices and totals. Use Cancel for existing demonstration data.
2. Inspect all five tabs, active replacement searches, charge add/remove/pricing
   explanation, change review and explicit photo actions. Use only an approved
   fictional isolated fixture for an actual manual Save.
3. Check dirty Cancel/Reload, reopening the same editor, closing/reopening the
   list, retaining the New Ticket draft and logout.
4. Open TicketUpdateForm in Visual Studio Designer; save, close and reopen, then
   rerun `Test-ImplementedModules.ps1 -IncludeReadOnlySql` on the resulting tree.
   Record the actual IDE result separately; constructor tests do not guarantee it.
5. The separately approved durable package is now complete. Do not rerun it
   under the consumed approval. The checklist above remains a manual reference,
   not a claim that every item was independently observed.

**Stop before P5-C.** Keep every P5-A/P5-B file uncommitted and unpushed for the
owner's later combined publication instruction.

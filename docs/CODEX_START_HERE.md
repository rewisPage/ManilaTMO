# Codex handoff — Manila-TMO Driver Violations Management System

## Current handoff — 6 December 2026

**P5 is now committed and pushed:** checkpoint `cb8d5cd` on `P5` tracks
`origin/P5`. All 73 pending P5 files were included; local ignored evidence remains.
See [P5_VERIFICATION.md](P5_VERIFICATION.md) for the successful publication receipt
and preserved cosmetic Designer whitespace finding. No main merge or P6.

**Latest authorization: publish all P5 work on new checkpoint branch `P5`.**
The owner's explicit commit/push request supersedes earlier publication holds.
Include P5-A through P5-D and their documentation; preserve local ignored
database/media/test evidence. The final source manifest still matches 219/219,
so the existing 34/34 final-tree gate applies; no code changed for publication.
Final manual integration/Designer review remains unreported. No P6 or main merge.
See [P5_VERIFICATION.md](P5_VERIFICATION.md) for the publication record.

**Latest outcome: P5-D automated work complete; final owner review pending.**
Read [P5_D_VERIFICATION.md](P5_D_VERIFICATION.md) and
[P5_VERIFICATION.md](P5_VERIFICATION.md). Final gate 34/34, 24 existing warnings/
zero errors; all 14 rollback suites passed after one obsolete driver-count test
correction, plus P1 4/4. Preserve initial failures in the evidence record.
All production/Designer/schema files unchanged; three test classes and README
updated, one wrapper added. All three databases and existing media preserved.
New source manifest: `tmp/p5-d/post-implementation-source-manifest.json`.
Request final integration/Designer review, then rerun the full gate if the owner
saves Designers. No durable reruns, commit/push or P6. Earlier underway/planning
entries below are historical; execution approval has already been granted.

**P5-D execution is now approved and underway.** The owner's approval includes
the plan's ordinary rollback-only tests. Preserve all pending files, existing
durable fixtures and guards. No commit/push or P6. Planning-only text below is
historical; do not ask for the same execution approval again.

**Latest authorization: P5-D planning only.** The owner requested the P5-D
implementation plan after finalized P5-C. Read [P5_D_PLAN.md](P5_D_PLAN.md).
It specifies integration coverage, fresh full regression, compatible P1 checks,
new-fixture rollback tests and final manual review. Await approval before coding
or execution. The proposed scratch-test scope is explicit in the plan; durable
fixture packages and Git publication remain excluded. No P5-D tests or SQL
operations occurred during planning. Keep all P5 work uncommitted/unpushed.
This supersedes earlier stop-before-P5-D wording for planning only. No P6.

Planning validation: `git diff --check` passed with existing LF/CRLF warnings;
all 218 post-P5-C source-manifest hashes match, all 87 local links in the four
planning/status documents resolve, and the new plan has no trailing whitespace.
No application test result is inferred from these documentation checks.

### Finalized P5-C baseline

**Latest outcome: P5-C finalized.** Owner reports reviewing the forms/delete
function and approved the durable package and finalization. Read
[P5_C_VERIFICATION.md](P5_C_VERIFICATION.md) and
[P5_C_COMMIT_TEST_PLAN.md](P5_C_COMMIT_TEST_PLAN.md).

Durable package **8/8 in one run**, no failure/continuation/rerun: both actual SQL
lock-race orders, rollback, lost acknowledgement after real COMMIT, repeat-write
blocking, fresh read reconciliation and separate-process receipt verification.
Retained isolated tickets **19/20/21**, original encoder **16**, deleting person
**17**, two charges/PHP 69.12 each. All 19 new fixture rows and four generated
images remain. Application/scratch/previous isolated values and 847 prior image/
media entries were preserved. Evidence:
`tmp/p5-c/f9430fc44acd4279b89dff1eee1ae17b/`.

Final full rebuilding gate **34/34**, no timeouts, **24 existing warnings/zero
errors**, at `tmp/regression-20261206-120150-201813c5/`; P5-C safe modes 19/19
service, 9/9 UI, 4/4 read-only SQL. Production source/Designers/assets unchanged
in this test-execution turn. Owner review is recorded as reported; do not claim
an independent Designer save/close/reopen. Future Designer changes require a
fresh full gate. Physical power/network failure remains outside the tested scope.

The durable approval is consumed. Keep `tmp/p5-c/durable-20261206.started` and
all retained rows/files; do not repeat this or a prior P4/P5-B package.
All P5-A/P5-B/P5-C work stays uncommitted and unpushed on
`codex/p5-a-ticket-retrieval`, HEAD P4 `a5efa7e`. No staging/reset/branch change,
commit/push/merge or automatic publication. **Stop before P5-D/P6.**

### P5-C implementation handoff — 5 December (historical)

**Latest outcome: approved P5-C implemented; authorized automated checks passed.**
Read [P5_C_VERIFICATION.md](P5_C_VERIFICATION.md) and
[P5_C_PLAN.md](P5_C_PLAN.md). Owner approval covered implementation and its
new-fixture rollback-only contract; durable execution remains separately gated.

Tickets → Delete Selected loads a reviewed snapshot, then PasswordConfirmDialog
requires intention and the current account's masked password. Existing PBKDF2 is
reused without replacing the session. Single-use evidence expires after 60
monotonic seconds; retries share one-second spacing/five-failure 30-second cooldown.
The transaction rechecks credentials/session and full ticket/charge state, updates
only deletion metadata and preserves original rows, UpdatedAt and photos.
Uncertain outcomes block repeats and use read-only reconciliation.

Final gate **34/34**, no timeouts, **24 existing warnings/zero errors**, at
`tmp/regression-20261205-234919-9b55b8ea/`. P5-C **19/19** service, **9/9** UI,
**4/4** read-only SQL and **27/27** rollback SQL. Earlier P2/P4/P5-A/P5-B
rollback suites also passed; exact commands/artifacts and the corrected test-only
compile error are in verification. Existing ten-table values and both application
photos match; only new fictional rollback fixtures were mutated.

Owner manual UI/Designer review is pending. Runtime tests/captures are not a
Visual Studio save/close/reopen. After any Designer save, rerun the full gate.
[P5_C_COMMIT_TEST_PLAN.md](P5_C_COMMIT_TEST_PLAN.md) proposes a separately approved
19-row/three-ticket durable package; no executable durable mode exists yet and
no real committed/racing deletion or process-recovery result is claimed.
Do not rerun consumed P4/P5-B durable packages or edit their retained fixtures.

Keep every P5-A/P5-B/P5-C file uncommitted/unpushed on
`codex/p5-a-ticket-retrieval`, HEAD `a5efa7e`. No staging/reset/branch switch,
commit/push/merge or automatic publication. **Stop before P5-D/P6.**

### P5-C planning handoff (superseded by approved implementation above)

**Latest outcome: P5-C implementation plan prepared; coding awaits approval.**
Read [P5_C_PLAN.md](P5_C_PLAN.md). The owner authorized planning after P5-B
verification and explicitly preserved all pending files without commit/push.
The uploaded brief requires presenting the password/session/database/test design
and waiting for approval before implementation. No P5-C source or SQL mutation
has begun. Stop before P5-D/P6; no automatic durable tests or publication.

Proposed P5-C decisions: reverify the current account with the existing PBKDF2
verifier without calling LoginAsync; bind single-use confirmation to the exact
session, ticket and original snapshot for 60 seconds; share one-second failed
attempt spacing and five-failure/30-second cooldown across dialogs. Lock/recheck
credentials and full ticket/charge state, update only deletion metadata, preserve
history/photos and classify uncertain commits through read-only reconciliation.
The plan includes Designer dialog/navigation, local editor exclusion and explicit
rollback-only fixture tests. Durable commit/race tests need a separate package.

All **203** files in `tmp/p5-b/post-durable-source-manifest.json` matched at entry.
Planning changes only the new plan and status/handoff/changelog; no implementation,
live SQL/photo change, build/test or manual Designer action. Latest actual gate
remains the P5-B **31/31** below. Preserve all source/Designer/assets and ignored
test evidence on `codex/p5-a-ticket-retrieval`, HEAD P4 `a5efa7e`. No stage,
reset, branch change, commit, push or merge.

### P5-B completed handoff (prior stop superseded for P5-C planning only)

**Latest outcome: owner reports form review; approved P5-B test package complete.**
Read [P5_B_VERIFICATION.md](P5_B_VERIFICATION.md) and
[P5_B_PLAN.md](P5_B_PLAN.md). Owner explicitly approved execution of the plan,
including its photo/reference policies and bounded rollback SQL scope.

Main → Driver Violations → Edit Selected opens a separate TicketUpdateForm.
Complete header/charge comparison guards atomic updates; retained snapshots and
unchanged inactive references remain legal. New selections require active current
records. Original number/encoder/time/deletion metadata are immutable. Update
photo markers bind the editing account; superseded finalized images remain stored.
The existing P4 New Ticket form/draft and P5-A searches/details are preserved.

Latest rebuilding gate **31/31**, no timeouts, **24 existing warnings/zero errors**:
`tmp/regression-20261205-184612-777e5209/`. P5-B service/photo **22/22**, runtime UI
**12/12**, read-only SQL **5/5**, rollback SQL **25/25**. Existing P4 backend/UI/photo
rollback suites passed **33/33**, **6/6**, **6/6**; P5-A rollback **11/11**.
All original application/scratch table values and application photo bytes remain.
Protected owner Designers/resources/assets and original schema/planning documents
are preserved; nine existing integration code/tool files plus test README change.

Owner reports P5-B form review and explicitly approved the test package. Actual
Designer save/close/reopen and individual manual checklist items were not
independently observed. After any future Designer save, rerun
Test-ImplementedModules.ps1 -IncludeReadOnlySql; runtime tests are not IDE proof.

[P5_B_COMMIT_TEST_PLAN.md](P5_B_COMMIT_TEST_PLAN.md) was executed once. Initial
5/7 stopped because the extra P4-only photo probe rejected P5-B's root. JPEG
commit/recovery had already passed. Corrected P5-B read-only image probes passed,
then the full gate above passed. A bounded Resume-TicketUpdateCommit continuation
completed only the remaining operations on the same ticket: **4/4**, no new SQL
rows, only the remaining approved PNG. Real race/rollback, lost acknowledgement
and separate-process photo recovery are covered. No single-run 9/9 is claimed.

Retain all 13 new isolated fixture rows and five images. Ticket 18 has original
encoder 14, two charges totaling PHP 69.12 and NULL photo association. Three final
images remain; pending marker folders are empty. All prior rows and both existing
application photos are unchanged. Initial evidence: `tmp/p5-b/ab6475f99fb94c32b658c947ea45fcb1/`;
continuation: `tmp/p5-b/863a32861af0434ea2ea7af2a2b4a2ac/`. Approval is consumed:
do not repeat either package. See verification for exact commands and limitations.

Keep all P5-A/P5-B changes uncommitted and unpushed on
`codex/p5-a-ticket-retrieval`, HEAD P4 `a5efa7e`. No staging, reset, branch change,
commit, push or merge. Stop before P5-C; later phases/publication are not automatic.

### P5-B planning handoff (superseded by approved implementation above)

**Latest outcome: P5-B implementation plan prepared; coding awaits plan/policy
approval required by the uploaded brief.** Read [P5_B_PLAN.md](P5_B_PLAN.md).
Owner authorized progression from the reported P5-A form/Designer review and
explicitly deferred commits/pushes until the phases can be published together.
Preserve all P5-A work on `codex/p5-a-ticket-retrieval`, HEAD P4 `a5efa7e`.
Do not create/switch a branch, stage, commit, push or merge. Final publication
still requires an explicit instruction; no later subphase is authorized here.

The plan proposes a separate edit snapshot/repository/service/Designer form,
complete header/charge comparison under transaction locks, retained historical
prices, active replacements for changed references, and update-specific photo
recovery. Superseded final photos remain on disk indefinitely. Approval must cover
these policies and the proposed new-fixture rollback test contract before coding.
Keep durable test execution separately gated; old P4 durable approvals are consumed.

This planning work changes only documentation. All 187 protected source/database/
test/tool files match `tmp/p5-a-owner-review/baseline.json`. No build, SQL suite,
live database/media inventory or IDE exercise was rerun. Latest actual gate is
the 4 December **28/28**, **24 existing warnings/zero errors** result below.
After implementation or an owner Designer save, rebuild and run the full gate
with `-IncludeReadOnlySql`; historical passes cannot validate changed code.

Planning verification: `git diff --check` exited 0 (ordinary existing LF/CRLF
notices); all 187 protected hashes still match; 67 local Markdown links across
the four changed planning/status/handoff/changelog documents resolve. Source
inspection errors and successful corrected searches are recorded in P5_B_PLAN.

### P5-A implementation and review handoff — 4 December (historical)

**P5-A implemented; owner reports form/Designer review.** The owner approved
implementation plus the branch and rollback-only test contract. Current branch is
`codex/p5-a-ticket-retrieval` from P4 `a5efa7e`, with all changes uncommitted.
Read [P5_A_VERIFICATION.md](P5_A_VERIFICATION.md) and the approved plan first.
Main -> Driver Violations now opens TicketsForm; New Ticket resumes the existing
Main-owned P4 entry/draft. Details and finalized-photo viewing are read-only.

Final full rebuilding gate passed **28/28**, no timeouts, **24 existing warnings/
zero errors**. New service/media 14/14, UI 10/10, read-only SQL 6/6, scratch rollback
11/11; P4 rollback ticket/photo/UI SQL 33/33, 6/6, 6/6. Existing table values,
photo files, Designer/resources and assets remain intact. No durable SQL mutation.
The owner reports reviewing the forms and checking them in Designer. Individual
checklist steps and save/close/reopen were not separately confirmed; see the
owner-review addendum in P5_A_VERIFICATION for post-review checks. Rerun the full
gate with -IncludeReadOnlySql after any future Designer save. No commit,
push, merge or P5-B progression is authorized. Stop for owner acceptance.

Post-owner-review rebuilding gate passed 28/28, no timeouts, 24 existing warnings/
zero errors at `tmp/regression-20261204-221338-2491a74c/`. All 187 captured current
source/database/test/tool files are unchanged; no fixes or SQL mutation suites
were needed. Owner review is recorded as reported, not an independently observed
IDE save/close/reopen cycle.

### Historical planning handoff (superseded by implementation above)

**Latest authorization: P5-A planning only.** The owner explicitly requested the
implementation plan under the uploaded four-subphase P5 brief. Read
[P5_A_PLAN.md](P5_A_PLAN.md) for the concrete proposal, inspected checkpoint,
actual planning checks and approval boundaries. Coding has not started. Await
explicit approval of the plan and its rollback-only test contract; proposed
branch creation also needs approval. No P5-B/C/D or P6 progression is authorized.

Local/live P4 is verified at `a5efa7e002ae41b588e83f9494b22b25f40392c6`; main
remains `de5066b`. Planning began clean and changed only documentation. Fresh
full build: 24 warnings/zero errors; live SELECT-only COMPLETE schema check passed.
No fresh regression suite or manual Designer check is claimed. Preserve every
owner form/resource and all existing SQL/photo data. The earlier P4 authorization
paragraphs below are historical; the P4 checkpoint has now been published.

Read PROJECT_STATUS and P4_A/P4_B/P4_C_VERIFICATION before acting. P4-C implementation
is implemented and owner-reviewed. The owner confirmed photo attachment, and a
fresh read-only check verified saved ticket VIOLATION-0022 with two charges totaling
PHP 3,500.00 and its readable finalized JPEG. Latest owner TicketEditForm
Designer/resource changes are preserved. Actual IDE close/reopen actions were not
independently observed; after any future Designer save, rerun
Test-ImplementedModules.ps1 -IncludeReadOnlySql.

Post-owner-review full rebuilding gate passed **25/25**, no timeouts, **24 existing
warnings/zero errors** at `tmp/regression-20261204-140447-6b208b40/`. No code fixes
were required; all current owner Designer/resource edits are preserved.

The owner separately approved P4_C_COMMIT_TEST_PLAN; it ran once with **7/7 passes**.
Exact 23 new isolated rows and four photos are retained; original database rows are
preserved. This execution approval and previous A/B approvals are consumed. Do not
repeat fixture-producing execution without a new instruction. No unrelated
SQL mutation, old-data cleanup or schema changes are authorized. See P4_VERIFICATION
for remaining acceptance and P4_COMBINED_REVIEW for the combined change summary.

The owner now authorized one combined commit/push of all P4 subphases and owner
form/resource edits on the new checkpoint branch **P4**. That instruction supersedes
the earlier deferred-commit and same-branch restrictions. Keep SQL data, photos,
credentials and ignored test evidence out of Git. Stop at P4; P5 is not authorized.
No merge to main is requested. Historical workflow advice below does not override
this current scope.

## Files to provide Codex

1. `docs/System_Planning_Analysis.md` — implementation contract (approved design; see [CS]/[AG]/[DES]/[DEF] tags).
2. `docs/Case_Study_7.pdf` — authoritative professor-provided requirements.
3. `docs/CODEX_START_HERE.md` — phase instructions.
4. `docs/diagrams/` — diagram sources for the final project documentary.

## Nonnegotiable priorities

- Preserve **all five case-study modules, exact mandatory search criteria, and all ten summary lists**.
- Core is C# Windows Forms + .NET 8 + local SQL Server; **not ASP.NET/web**.
- Use multiple **predefined** Agency Personnel accounts, one local interactive session, no Add Account/Admin/RBAC feature.
- Do not implement payments, owner-history, remote sync, a runtime PSGC dependency, or automatic backup.
- Separate Traffic Enforcers and Agency Personnel; enforcers have CRUD/deactivation **without user accounts**.
- Physical ticket number entered manually, globally unique even after soft deletion; allow multiple charged violations per ticket and one optional photo; preserve historical fine snapshots.
- Accept ticket locations **only in City of Manila**, while permitting nationwide residence addresses.
- Use `VARCHAR`-style identifiers for licenses, plates, PSGC codes, phones, ZIPs; do not numerically transform license number strings.
- Document the **case-study's 12-digit license statement versus selected A00-00-000000 regular license pattern**, and don't silently apply the regular license regex to Student/Conductor credentials.
- Treat any violation catalog and fine amounts in seed data as *fictional sample data* unless a verified official schedule is supplied.

## First prompt for Codex

> Read `docs/Case_Study_7.pdf` and `docs/System_Planning_Analysis.md` in full, using the PDF as the authoritative source for explicit course requirements and the planning document for approved project adaptations. Before coding, produce a short requirements traceability checklist of the five modules, mandatory search fields, and ten summary lists. Then implement **Phase P0 only**: a compiling .NET 8 C# Windows Forms solution, logical separation of Forms/services/data/models, local SQL Server connectivity check with Retry UI, basic error logging, and reproducible run instructions. Do not implement any CRUD, ticket entry, dashboard, or reports yet. Build the solution and report what passed, any deviations, and exact commands to run. Ask for confirmation before proceeding to P1.

## Workflow for subsequent phases

1. Review changes against the specific phase's exit test and scope tags in the main plan.
2. Have Codex run or provide build/test steps; never accept “should work” as verification.
3. Inspect errors, log any design changes in `docs/CHANGELOG.md`, and commit milestone.
4. Continue to the next phase **only after** the previous milestone works.
5. Prioritize P0–P7. P8 (Dashboard/Activity Log) is strictly optional.

## Final PDF documentary instruction (later, after code works)

> Convert `docs/System_Planning_Analysis.md` into a polished PDF with cover page, table of contents, numbered sections, consistent tables, readable fonts, page numbering, rendered ERD/use-case/flowchart diagrams, and references. Include the case-study PDF as a separate accompanying reference rather than silently editing the professor's text. Add implementation evidence and test results only after verifying them. Do not claim planned functionality is implemented merely because it appears in the planning document.

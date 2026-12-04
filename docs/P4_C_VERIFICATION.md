# P4-C verification — optional photograph and final integration

**4 December 2026 (Asia/Manila).** Owner approved implementation of P4_C_PLAN.
Implementation and the authorized automated checks are complete, including the
separately approved durable photo package (7/7). The owner subsequently reviewed the
updated form and confirmed photo attachment; the resulting saved ticket/media were
verified read-only. P4 is accepted for the owner-authorized combined checkpoint `P4`.
The original planning document and earlier chronological evidence below are preserved;
historical pending-review/no-publication statements are superseded by the final
checkpoint section. No P5 work is included.

## Implemented behavior

- Fifth Designer-owned Photo tab between Charges and Review, one optional JPEG/PNG,
  Choose/Replace/Remove, metadata, detached preview and Review preview. Cancel or
  invalid replacement retains the previous valid draft; successful changes invalidate
  review. Photo actions freeze during capture/save/check, unresolved SQL and completion.
- One immutable captured byte array, actual signature/decoder-format/full-pixel
  validation, inclusive **5 MiB (5,242,880 bytes)**, 25 million pixels and 10,000 pixels
  per dimension. No new image dependency. Original files are unlocked after capture.
- Default root `%LOCALAPPDATA%\ManilaTMO\TicketPhotos`; generated flat GUID filenames
  only. SQL reuses nullable `Tickets.PhotoRelativePath`; no schema change. No-photo
  saves do not create/access the photo root. Source filenames/paths and decoder
  metadata are excluded from photo diagnostic messages.
- New bounded staging copy and flushed, atomically published recovery marker precede
  SQL dispatch. Existing header/charge transaction, eligibility locks, decimal
  snapshots, encoder and physical-number rules remain intact. Receipt/path matching
  is strict during create and in-session recovery.
- Acknowledged SQL success is preserved even when image promotion fails. The receipt
  reports Pending media and offers Check photo without another insert. Known rollback
  cleans only the current exclusively leased attempt; failed cleanup is reported.
  Uncertain/absent/conflicting recovery preserves files. No age-based purge exists.
- Fresh-service manual Check saved ticket still matches actor/header/charges. SQL's
  stored path selects the marker; database, actor/account, request digest, length
  and content hash must match before promotion. Without a marker, a matching receipt
  may load its stored attachment, not claim it matches an unknown original selection.
- Root containment, generated-name grammar, ancestor/reparse checks, opened-handle
  path verification, exclusive attempt leases and no-overwrite promotion protect
  file operations. Missing/corrupt media leaves the ticket valid and path unchanged.
  Rollback-harness receipts explicitly prohibit photo publication, including recovery.

## Commands actually executed and results

All paths below are repository-relative evidence locations. Full gate logs include
each command's exit code. These are observations, not expected results.

| Command | Result and evidence |
|---|---|
| `dotnet build ManilaTMO.sln --no-restore -c Debug` | Final development build passed. Early incomplete wiring failed with missing interface members, Task.Run type inference and constructor overload ambiguity; these were fixed. One temporary new nullable test warning was fixed. Full rebuilding gate below confirms 24 baseline warnings, zero errors. |
| `dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --photos` | **15/15**, exit 0. First run `tmp/p4-c/fc76a06392244e23b9af6cf252f60f70/`; rerun by final gate. |
| `dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --photos-ui` | Initial **2/2**, exit 0 (`tmp/p4-c/f2c2a8e931664e10ab179442732d8f32/`). Added committed-warning UI coverage; final gate **3/3**, `tmp/p4-c/840071c41cdc43f19a96c6b1b535e496/`. |
| `dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --photos-sql --allow-scratch-writes` | **6/6**, exit 0. `tmp/p4-c/8ab3b65b3ac24045abe9eace70ad5862/`. NULL/JPEG/PNG, first-charge failure, deleted-ticket preservation, and original-row fingerprints. Outer transactions always rolled back. |
| `powershell.exe -NoProfile -ExecutionPolicy Bypass -File tools/Test-ImplementedModules.ps1 -IncludeReadOnlySql` | **25/25 entries**, exit 0, no timeouts. `tmp/regression-20261204-073812-ee902dae/results.csv` and per-check logs. Full rebuild **24 warnings, zero errors**; all prior modules retained. Ticket UI 12/12, photo UI 3/3. Grid constructor and populated SQL cell checks passed. |
| `dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --tickets-sql --allow-scratch-writes` | **33/33**, exit 0. `tmp/p4-a/1de893f5b1dd4ef29268dba3e5d9716f/`. Existing backend rollback, cancellation, duplicate, snapshot, eligibility and reconciliation assertions passed. |
| `dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --tickets-ui-sql --allow-scratch-writes` | **6/6**, exit 0. `tmp/p4-b/313b96277cf84c7a9cece8adf42a6007/`. Existing UI-to-SQL rollback checks passed with Review now fifth. |
| `powershell.exe -NoProfile -ExecutionPolicy Bypass -File tools/Test-TicketPhotoCommit.ps1` | Exit 0, preparation-only messages. **No durable tests executed or SQL connection opened by this command.** |
| `sqlcmd -S '.\SQLEXPRESS' -E -C -b -Q <read-only count queries> -o tmp/p4-c/read-only-final.txt` | Exit 0. Application: ten tables, two tickets/four charges/zero photo references. Retained isolated DB: eight tickets/sixteen charges/twelve accounts/zero photo references, unchanged by P4-C. |
| `git status --short --branch`, hash comparison, `git diff --check` | Same branch and pending work. 150 of 163 baseline source/database/test/tool files unchanged; 13 expected existing files extended. No missing files. Whitespace exit 2 is exactly the captured pre-existing owner Designer findings; no additional findings. |

The initial source-read command after context recovery used the wrong `src/ManilaTMO`
directory and failed read-only; the correct `src/ManilaTMO.WinForms` path was then used.
One read-only `rg` call passed a Windows wildcard path and failed with error 123;
the corrected `-g` glob query succeeded. Neither changed files.
Development build failures are retained in `tmp/p4-c/build-storage*.log` and
`build-tests.log`; they do not represent final passes. No automated approval rejection
or blocked SQL check occurred. SQL tools ran with approved local-server access.

The first full gate also passed 25/25 at
`tmp/regression-20261204-073139-05187378/`. Final review moved the shared filename
grammar into Models so the SQL repository does not depend on the photo service.
The second full gate and photo rollback suite shown above were then executed on
that final code tree; both passed. The first photo rollback run was also 6/6 at
`tmp/p4-c/a857ed7913aa4e09a9da70794d0f37db/`. No regression assertion was weakened.
The final file/service result is `tmp/p4-c/dd6df5286b084a6d9b6830cf92b33f2a/`.

## Coverage and preservation

File/service tests include genuine JPEG/PNG, exact 5 MiB PNG and boundary+1,
empty/truncated/header-only/mismatched/unsupported/missing/locked input, configured
pixel/dimension limits, immutable capture, source unlock, preparation interruptions,
known rollback and cleanup denial, random-name uniqueness, no-photo unavailable-root
behavior, destination collision, malformed paths/markers, wrong database/actor/digest,
active lease refusal, missing/corrupt final, simultaneous save/logout and junction
refusal. Successful file loading runs in a **new process**; pending promotion recovery
runs through a **new service**. File tests use synthetic repository outcomes, not
claims of real SQL COMMIT. Real durable photo outcomes remain gated below.

UI tests exercise the shared chooser-result handler: Cancel is represented by a null
selection, not automated interaction with the native OpenFileDialog. Runtime captures
of Photo, Review and unavailable media were inspected. The preceding four pages,
typed BindingSources and explicit columns remain present. Runtime/minimum-size checks
do not substitute for Visual Studio Designer save/close/reopen.

`tmp/p4-c/implementation-baseline.json` records 163 pre-change file hashes;
`implementation-changes.json` lists exactly the 13 extended existing files. Every
other baseline file is unchanged, including owner Vehicle/Violation forms/resources,
Main navigation, database scripts and prior assets. New production files are photo
options/models/store/interface; new tests are PhotoTests/PhotoSqlTests and the durable
script. All original application/scratch values across ten tables match before/after
the SQL suites. No durable P4-C SQL mutation occurred. Rollback identity allocations
can advance and were not reseeded.

Production photo root was absent at final inspection; no production photographs were
created. Tests injected only unique `tmp/p4-c/<run-id>` roots. There is no claimed
pre-change production-photo manifest: absence at final inspection and injected test
roots are the available evidence. Controlled uncertain/malformed/collision and
rollback-staged fixtures remain for review; no existing-data cleanup was attempted.

## Operational limits and outstanding acceptance

Photos belong to the current Windows profile and are not shared automatically with
other users/computers. SQL backups do **not** include them: copy the photo root as a
separate manual backup, including pending/staging files if any. Restore SQL and media
together; missing files produce an unavailable notice, never ticket invalidation.

SQL and filesystem are separate durability domains. Process interruption or cleanup
failure can leave orphan evidence; retain it until a separately reviewed cleanup can
prove no reference, including deleted tickets, and no live writer. Same-filesystem
atomic rename is not a distributed transaction. File content/work is bounded and runs
off the UI thread; a stalled OS filesystem/decoder call has no guaranteed wall-clock
deadline. GDI decoding is not a hostile-content sandbox. Reparse/handle checks do not
provide protection against every race by a hostile local user controlling the same
Windows profile. These are limits, not verified zero-risk claims.

Pending:

1. Owner review of Photo/Review, native Choose/Cancel/Replace, actual images and
   Visual Studio Designer save/close/reopen. Rerun the full gate after any IDE save.
The separate durable package was subsequently approved and executed as recorded
below. Earlier statements about unexecuted durable tests describe the implementation
checkpoint, not the current execution status.

Preserve all work uncommitted on `codex/p4-a-ticket-recording` for the owner's later
single combined commit. The combined review summary is [P4_COMBINED_REVIEW.md](P4_COMBINED_REVIEW.md).
Stop at P4; P5 remains unauthorized.

## Approved durable execution — 4 December 2026

The owner explicitly approved running the prepared package. Executed **once**:

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File tools/Test-TicketPhotoCommit.ps1 -ExecuteApproved
```

Exit **0**, **7/7 checks passed**. The script's incremental build reported zero
warnings/zero errors; that does not replace the full-rebuild warning baseline.
Evidence: `tmp/p4-c/050797a3b9d047bbb937f57f4aac6293/results.txt`,
`retained-receipts.json`, original generated sources and managed `photos/`.

Actual checks covered no-photo, JPEG, PNG, real committed ticket followed by injected
promotion failure, and real commit followed by injected lost acknowledgement.
Fresh-service/connection reconciliation recovered each complete ticket; each final
photo also loaded in a separate process. No repeated insert occurred for uncertain
or pending media. Both preservation groups passed: all pre-existing isolated rows,
and all application/scratch rows across ten tables.

Exactly **23 new isolated rows** were retained: eight fictional dependencies,
five tickets and ten charges. There are **four final photographs** (one JPEG,
three PNG), **two source images**, and **zero staging/pending/lease files**.
`tmp/p4-c/execution-file-manifest.json` records file lengths and hashes.
No fixture/data reset, cleanup, schema change or production photo write occurred.

Read-only `sqlcmd` final counts passed (exit 0), recorded in
`tmp/p4-c/execution-read-only-final.txt`:

| Database | Tickets | Charges | Accounts | Photo references | Incomplete tickets |
|---|---:|---:|---:|---:|---:|
| ManilaTMO | 2 | 4 | Not queried | 0 | Not queried |
| ManilaTMO_P4A_CommitVerification | 13 | 26 | 13 | 4 | 0 |

The application still has ten tables and its production photo root is absent.
Before execution, 170 source/database/test/tool hashes were captured in
`tmp/p4-c/execution-baseline.json`. All 170 matched immediately after execution;
owner forms/assets and application code were unchanged. Documentation is updated
separately. Existing owner Designer whitespace remains a known finding.

Ran the required post-execution gate:

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File tools/Test-ImplementedModules.ps1 -IncludeReadOnlySql
```

Exit **0**, **25/25 entries passed**, no timeouts; full rebuild **24 existing
warnings, zero errors**. Evidence:
`tmp/regression-20261204-133245-d936ac78/results.csv` and per-check logs.
No code fixes or test assertion changes were needed. The final baseline comparison
permits only the updated test README; the other 169 source/database/test/tool files
remain byte-for-byte unchanged. The full Git whitespace check still exits 2 for
the identical pre-existing owner Designer findings; nothing was silently cleaned.

Actual owner
Photo/Designer review has not been reported by the owner and is not inferred from
execution approval. The execution approval is consumed. Retain all artifacts and
uncommitted work on the existing branch; do not rerun durable fixtures or start P5.

## Owner review and saved-ticket verification — P4 checkpoint

On 4 December 2026 the owner reported reviewing the updated Ticket Edit Form and
successfully attaching photos. The owner requested verifying the saved ticket and,
if confirmed, updating Markdown and committing/pushing all P4 files under **P4**.
This explicitly supersedes previous publication/branch restrictions.

Opened a fresh `System.Data.SqlClient.SqlConnection` to the application database
with SELECT-only queries. The latest application ticket is **VIOLATION-0022**,
TicketID **3**, encoded **2026-12-04 14:00:46**, not deleted, with **two persisted
charge snapshots totaling PHP 3,500.00**. Its nullable photo column contains a valid
generated `.jpg` filename. Read and fully decoded that managed JPEG without editing
or displaying its contents: **53,637 bytes, 1200 x 675**, correct JPEG format, no
pending recovery marker. Local ignored evidence is
`tmp/p4-c/owner-ticket-verification.json` and `owner-photo-verification.json`.
The production photo is not included in Git. Current application totals are three
tickets/six charges/one photo reference; the increase is the owner's operation.

Detected owner changes to TicketEditForm.Designer.cs and TicketEditForm.resx since
the durable execution baseline, and preserved them. `checkpoint-baseline.json`
captures all 170 source/database/test/tool files before checkpoint preparation.
Owner review is recorded as reported; an IDE save/close/reopen cycle was not directly
observed and is not falsely certified. The complete rebuilding regression gate is
rerun on these current Designer files, rather than relying on the earlier tree.

Git inspection confirmed no local or remote P4 branch existed. Created `P4` from
the existing `codex/p4-a-ticket-recording` HEAD, retaining all pending changes.
The checkpoint includes P4-A/B/C, phase plans/tests/handoffs and owner Vehicle,
Violation and Ticket form/resource edits. No SQL mutation, production photo copy,
durable-suite repeat, schema change or P5 work was performed in this checkpoint step.

Post-owner-review command:

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File tools/Test-ImplementedModules.ps1 -IncludeReadOnlySql
```

Exit **0**, **25/25 entries passed**, no timeouts. Full rebuild: **24 existing
warnings, zero errors**. Ticket UI 12/12 and Photo UI 3/3 passed on the owner's
updated Designer files. Evidence: `tmp/regression-20261204-140447-6b208b40/`.
No code/test fixes were needed. Checkpoint source/database/test/tool preservation
allows only the test README documentation update; all 169 other baseline files,
including the owner's latest form edits, remain unchanged. Local Markdown links
are checked before commit. Existing Designer whitespace is preserved, not repaired
as part of checkpoint publication.

The staged `git diff --cached --check` exits 2: it includes the prior 272 owner
Vehicle/Violation Designer trailing-whitespace findings and 206 in the owner's
latest TicketEditForm.Designer.cs. That new file was untracked during the earlier
unstaged diff check, so those findings became visible only after staging. Its
pre-checkpoint SHA-256 still matches exactly. All owner formatting is retained;
no whitespace-clean pass is claimed. Git also emits its normal LF-to-CRLF notices.
These do not affect the passing build/runtime checks.

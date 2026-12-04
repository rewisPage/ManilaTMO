# P4-C implementation plan — Photograph Attachment and Final P4 Integration

3 December 2026 (Asia/Manila). **Planning only; implementation awaits approval.**

## Authorization and preserved checkpoint

The owner requested rereading the original P4 brief and preparing this plan.
Keep all P4-A/P4-B work and the owner's form edits on the existing
`codex/p4-a-ticket-recording` branch. Its name remains unchanged; use the same
branch for P4-C after approval. No staging, commit, push, merge, reset, branch
switch or automatic publication. The owner intends one combined P4 commit later.

Reread the complete supplied Pasted text.txt, including P4-C, final acceptance and
general rules. Follow `System_Planning_Analysis.md` FR-026, BR-14, NFR-11, the photo
validation/data-dictionary entries and section 5.2. Optional photos are an approved
adaptation, not an additional explicit course-PDF requirement. Preserve the
original case study and system-planning documents.

P4-B is implemented and owner-reviewed. Latest recorded gate: 23/23; build:
24 warnings/zero errors; approved durable UI package: 6/6. Both original databases
and existing isolated fixtures were preserved. Last verified isolated totals:
eight tickets, sixteen charges, twelve fictional accounts, no incomplete tickets.
These are prior results, not new P4-C tests. Existing Designer whitespace findings
and nullable warnings remain documented, not silently repaired by this phase.
See [P4-B verification](P4_B_VERIFICATION.md).

## Scope and interface

Add zero-or-one optional JPEG/PNG attachment to **new** ticket recording. Reuse
`Tickets.PhotoRelativePath` (nullable NVARCHAR(500)); no schema/table/constraint
change, SQL binary storage or changes to existing saved tickets.

Extend the existing Designer-owned TicketEditForm with a **Photo** tab between
Charges and Review & Save, retaining the other tabs and controls. Add a named
OpenFileDialog, Choose/Replace and Remove buttons, filename/format/size/dimensions
labels, a PictureBox with zoomed preview and a clear optional-photo status.
Update tab navigation/error routing to use named tabs rather than the current
hard-coded final-tab index of 3. Preserve existing master forms, navigation,
logos, resources and owner styling.

- OpenFileDialog permits one `.jpg`, `.jpeg` or `.png`; Cancel leaves the current
  selection unchanged. An invalid replacement also leaves the previous valid
  selection intact. Remove affects only the unsaved draft attachment.
- Show a bounded preview from a detached copy; do not hold the source file open.
  Dispose replaced/removed/closed preview images. Capture validated content at
  selection so moving/deleting the original later cannot change the reviewed photo.
- Review shows Photo: None or the selected image metadata and preview. Selection,
  replacement or removal invalidates the previous review, as other edits do.
- Freeze photo selection along with all ticket inputs during preparation/save/
  checking and during an unresolved outcome. Preserve the existing duplicate-Save,
  session, cancellation and stale-result guards.
- After saving/reconciliation, display the confirmed stored photo if available.
  Missing, inaccessible or corrupt optional media produces an unavailable-photo
  placeholder and useful message; the stored ticket and charge receipt remain valid.
- No TicketsForm search, ticket editing, photo replacement on saved tickets,
  deletion/history screen or P5 workflow. Stored-photo loading is used only by the
  current receipt and existing narrow Check saved ticket recovery.

## Validation and storage policy

Initial encoded-file limit: **5 MiB = 5,242,880 bytes**, inclusive. Label the exact
limit consistently; it implements the brief's approximately-5-MB recommendation.
Use one validated options/policy object for UI/service/tests; no new settings UI.
Propose additional decoded-image limits of **25 million pixels** and **10,000
pixels per dimension**, positive width/height, to bound ordinary preview memory.
Reject a file exceeding either limit even if its encoded size is small.

Read through a bounded stream, enforcing the byte limit while reading as well as
checking initial length. Check extension, actual JPEG/PNG signature, recognized
decoder format and successful full pixel decoding. `.jpg` and `.jpeg` are equivalent;
otherwise extension/content mismatch, unsupported or corrupt content is rejected.
Do not accept renamed GIF/BMP/TIFF, empty files or a header alone. Handle expected
I/O/access/decoder errors without terminating Main. No new NuGet image dependency
is planned; use the Windows imaging facilities already available to WinForms.
Tests must establish their actual rejection behavior; do not promise protection
from every fatal decoder/resource-exhaustion failure.

Retain the original validated bytes, not a screenshot or recompressed preview.
Preview orientation may honor JPEG metadata without rewriting the stored image.
Do not log original filenames, absolute source paths, image bytes or embedded
metadata. Keep validation feedback separate from technical diagnostics.

Default production root:

```text
%LOCALAPPDATA%\ManilaTMO\TicketPhotos\
    <32-hex-guid>.jpg or <32-hex-guid>.png   confirmed visible files
    .staging\<attempt-guid>.tmp             private prepared bytes
    .pending\<attempt-guid>.json            attachment recovery marker
```

Generate filenames independently of paper ticket numbers and original names.
SQL stores only the flat final filename, never an absolute path, staging path or
source filename. Restrict accepted stored paths to this generated-name grammar;
reject roots, separators, `..`, drive/UNC/device syntax and alternate stream syntax.
Normalize the configured root once and verify containment for every file operation;
reject reparse-point/junction/symlink paths inside the managed storage boundary.
Do not follow a SQL/marker-supplied path to an arbitrary file. Create files without
overwriting existing names, and never recursively delete the photo root.

The production root is selected by application composition, not a Form text field.
Tests inject an isolated run directory under `tmp/p4-c/`. A no-photo save must not
create/access the photo root or fail because photo-folder access is unavailable.
The Windows profile owns the files; different Windows users or another computer
do not automatically share them, even if SQL is shared. Document that SQL backup
does not include these files and a manual photo-folder backup is separate; do not
add automatic backup/synchronization.

## SQL/filesystem lifecycle

Follow the approved section 5.2 sequence: **prepare a temporary copy, commit SQL,
then make the image visible**. SQL and filesystem operations are not a single
atomic transaction. An acknowledged committed ticket can therefore temporarily
have unavailable optional media; report that accurately instead of undoing SQL
or inviting another ticket insert.

1. **Selected, unsaved:** validated immutable bytes and a disposable preview stay
   in memory. Selection/removal/discard does not create a permanent image.
2. **Prepare:** after ticket validation and while holding the existing Save guard,
   reserve a unique attempt/final name, write bounded bytes to a new staging file,
   flush/close and verify length/hash. Write a small recovery marker atomically
   before SQL dispatch. Failure here prevents SQL dispatch. Clean only files this
   attempt demonstrably created; preserve the draft for a deliberate retry.
3. **Dispatch:** mark the attempt potentially dispatched before calling SQL. The
   service injects its generated final relative path into the internal persistence
   request. The Form cannot choose an arbitrary SQL path or encoder identity.
4. **SQL transaction:** insert PhotoRelativePath with the existing header and all
   charge snapshots in the same transaction. Include the exact nullable photo path
   in final stored-row matching. Preserve all existing eligibility locks, duplicate
   rules, session commit admission, rollback and uncertain-outcome classification.
5. **Confirmed commit:** return the committed receipt, then promote the complete
   staging file to its reserved final name without overwrite. Verify any already
   present destination belongs to this exact attempt/content; otherwise preserve
   both files and report the conflict. Remove the resolved marker only after safe
   completion. Never delete the confirmed associated image.
6. **Promotion failure after commit:** retain staging bytes and marker. Return
   ticket Success with a distinct photo-availability warning; do not transform the
   committed ticket into failure/uncertainty or reinsert it. Offer a retry/check of
   attachment finalization using the confirmed receipt, with no SQL mutation.
7. **Known SQL failure/confirmed rollback:** remove only this attempt's unassociated
   staging file and marker once its write operation is finished. Keep the original
   in-memory selection so retry can prepare a fresh attempt. Cleanup failure is a
   logged/reported cleanup warning and retained recoverable file, not success.
8. **Uncertain SQL result or interrupted process:** preserve the staging image and
   marker. Never delete because of timeout, cancellation, logout, failed connection,
   marker age or missing acknowledgement. Existing Save blocking remains in force.

The marker is a minimal recovery sidecar, not a second image database or persistent
ticket draft: version, attempt ID, generated relative filename, format/byte length/
content hash, normalized ticket number, captured personnel/account IDs, database
identity and a digest of the normalized submitted fields/charges. Do not store
passwords, names, addresses, full draft contents or connection secrets. Bound and
validate marker content as untrusted input; never derive deletion targets directly
from it. Scope attempts to their database and original actor, with exclusive
per-attempt file ownership/locking so another app instance cannot finalize or
clean an active attempt concurrently.

### Reconciliation, restart and cleanup

Extend the current receipt with nullable PhotoRelativePath and a separate
availability/finalization result. A photo problem must not overwrite the SQL
outcome. Extend request matching to compare expected generated photo paths for
in-session or recovered pending attempts; existing no-photo requests still require
NULL. The current repository explicitly requires a NULL photo in Matches and
omits the column from INSERT: both must change together.

For Check saved ticket after restart, require the existing authenticated actor and
manually reconstructed ticket details; do not add a ticket-browser screen. Find
only recovery markers matching the configured database, actor and physical number.
Match the reconstructed request digest before restoring the original photo attempt.
If multiple attempts exist, SQL's stored relative path and complete request match
identify the associated one; do not guess from newest file time.

A matching committed receipt authorizes finalizing its exact staged photo or
loading its final image. Include soft-deleted references in preservation decisions;
a deleted ticket's image is retained. With no marker, a narrow manual recovery
read may return a stored photo path after matching actor/header/charges, clearly
showing the stored attachment rather than claiming it matches an unknown original
selection. This is read-only recovery, never permission to replace a saved image.

Absent, differing or unresolved reconciliation does **not**, by itself, authorize
deletion of an image from a previously uncertain attempt. Preserve it until a
reviewed cleanup can establish the original writer is finished and no ticket,
including deleted tickets, references it. There is no age-based orphan purge or
background worker. Known pre-dispatch/rolled-back current attempts are cleaned
immediately where possible; crash/uncertainty leftovers are deliberately retained.
Report this conservative limitation rather than promising zero orphan files after
every crash. Never delete existing files/data during verification without the
explicitly approved owned-fixture cleanup contract.

If bytes are missing/corrupt after a restart or backup restore, still return the
valid stored ticket. Display an unavailable-photo notice, retain the SQL reference,
and do not fall back to the old source path or silently clear the database column.
Cancellation/logout before SQL dispatch cancels preparation; after dispatch it
follows the repository's actual outcome. A completed commit keeps its original
encoder even when the UI session has ended. Finalization bookkeeping must survive
form disposal; use bounded cleanup independent of the cancelled UI token.

## Proposed code changes

| Area | Responsibility |
|---|---|
| `Models/TicketPhoto.cs` (new) | Validated photo descriptor/opaque draft handle, prepared attempt and separate availability/cleanup result types. |
| `Configuration/TicketPhotoOptions.cs` (new) | Root, byte/pixel limits and test injection; no new UI settings or schema. |
| `Services/ITicketPhotoStore.cs` and `TicketPhotoStore.cs` (new) | Bounded validation/capture, staging, restricted path resolution, safe preview loading, finalization and owned-file cleanup/markers. |
| `Services/TicketService.cs` and `ITicketEntryService.cs` | Coordinate photo preparation with the existing session/save/recovery state; supply authoritative generated paths; expose receipt-photo loading/finalization without SQL in Forms. |
| `Models/TicketRecord.cs`, `Data/ITicketRepository.cs`, `SqlTicketRepository.cs` | Separate UI draft attachment from internal persistence path; parameterize nullable NVARCHAR(500), map receipt path and compare it during create/reconciliation. Preserve NULL compatibility and existing transaction semantics. |
| `Forms/TicketEditForm.cs/.Designer.cs/.resx` | One Photo tab and ordinary Designer controls, preview lifecycle, review/status integration and named-tab navigation. |
| Composition in `Program.cs` / Main factory only as needed | Supply one production photo policy/store lifetime; preserve the existing owned-window/session architecture. |
| Tests and `tools/Test-ImplementedModules.ps1` | Photo file/service/UI checks, extended rollback SQL assertions, separate prepared durable package and full earlier regression coverage. |

No existing designer master layouts, assets, seed/schema scripts or imported catalog
changes are planned. No generic draft persistence, automatic synchronization,
photo-history management, reports, PDF export or new account/admin features.

## Verification after implementation approval

Before coding, recheck current Git/owner changes and capture hashes. Read-only SQL
inspection must reconfirm the ten-table schema, current row counts and existing
photo references rather than assuming the prior checkpoint counts remain current.
Do not alter existing references during this inspection.

| Test area | Required evidence |
|---|---|
| Optionality | No-photo request saves with NULL and never accesses an unavailable photo root. Existing P4-A/P4-B no-photo suites continue passing. |
| Validation | Valid JPEG/PNG; exact byte boundary and boundary+1; empty/corrupt/truncated files, wrong extension/content, unsupported formats, excessive dimensions/pixel count and source changes/inaccessibility. |
| UI | Cancel/invalid replacement keeps old selection; Remove affects draft only; review invalidation; preview disposal/source unlock; async/logout/double-click protection; all five tabs remain Designer editable. |
| Paths | Generated uniqueness, collision/no overwrite, absolute/UNC/device/traversal/alternate-stream rejection, reparse-path refusal, wrong-root/database marker rejection and malformed marker handling. |
| Failure lifecycle | Permission/copy interruption before SQL; charge failure/rollback after staging; cleanup denied; confirmed COMMIT followed by promotion failure; missing/corrupt final file; lost acknowledgement preserves bytes. |
| Recovery | New process/service instance resolves final photo from relative path; pending committed attempt finalizes after restart; unresolved/absent/conflict never delete uncertain media; deleted ticket image retained. |
| SQL integrity | Header and at least two snapshots match including path/NULL; exact decimal totals, original encoder, immutable number, all prior rules; no partial ticket on simulated save failure. |
| Preservation | Original table fingerprints, photo-folder manifest and protected form/assets hashes before/after; all prior module/grid constructor/populated-cell checks retained. |

Approval of this implementation plan includes temporary filesystem fixtures under
unique `tmp/p4-c/<run-id>/` roots and bounded rollback-only SQL fixtures in
`ManilaTMO_P1A_Verification`: newly generated fictional records only, outer
transaction always rolled back, original-row fingerprints checked. Permission to
clean up extends only to new files created and tracked by these test cases, after
their database/attempt state proves deletion safe; no recursive root deletion and
no deletion of pre-existing application/isolated data or images. Retain explicit
uncertain-state fixtures as evidence. The scratch StagedForVerification result
must not promote a file as though a real COMMIT succeeded.

Prepare a separate concrete, bounded durable P4-C execution package for the retained
`ManilaTMO_P4A_CommitVerification` database plus an isolated photo root. It should
cover no-photo/JPEG/PNG real saves, fresh-process resolution, post-commit promotion
failure/recovery and lost acknowledgement. Specify exact fixture/file counts and
retention/cleanup rules before requesting separate execution approval. Prior P4-A
and P4-B approvals are consumed and do not authorize new durable tests. No reset,
reseed, overwrite or cleanup of their retained fixtures.

Extend and execute the full rebuilding regression gate:

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File tools/Test-ImplementedModules.ps1 -IncludeReadOnlySql
```

Run approved rollback SQL suites separately; the runner must remain free of SQL
mutation modes. Compare warnings with the actual current 24-warning baseline.
Report failures honestly, preserve owner edits and do not weaken grid assertions.
Request owner review of the added Photo tab in Visual Studio, then rerun the gate
after any Designer save/close/reopen. Record actual IDE checks separately from
automated constructor/runtime screenshots.

## Final P4 handoff and stop

After authorized implementation/verification, create `docs/P4_C_VERIFICATION.md`
and `docs/P4_VERIFICATION.md`. The latter must map the original final acceptance
criteria to actual evidence: authenticated entry, independent driver/vehicle,
enforcer, Manila date/location, two or more charges and snapshots/total, three
flags, optional photo, confirmed transaction and persisted header/charges/path.
Document all storage/recovery behavior, warnings, failures and limitations.

Update PROJECT_STATUS, CHANGELOG and relevant README/test instructions. Review
the combined P4 diff on the same branch and prepare a reviewable combined commit
summary, but do not stage/commit/push/merge without the owner's later instruction.
**Stop after P4; do not begin P5.**

## This planning step

Read the original supplied brief in full again, current handoff/status/changelog,
P4-B execution/verification evidence, approved photo/storage requirements, schema
and current ticket service/repository/Form contracts. `git status --short --branch`
confirmed the existing shared P4 branch and pending owner edits. Captured source/
database/test/tool hashes in `tmp/p4-c/planning-baseline.json` and existing whitespace
findings in `tmp/p4-c/planning-whitespace-before.txt`.

This step writes planning/handoff documentation only. No implementation, image
copy/deletion, build/test execution, database write, branch change or Git
publication is authorized or claimed. P4-C coding awaits explicit plan approval.

Planning verification passed: all 163 captured source/database/test/tool files
remain unchanged; updated documentation whitespace and local Markdown links pass.
The full Git whitespace check still exits 2 for the identical pre-existing owner
Designer findings. No clean-tree or new build/test pass is claimed.

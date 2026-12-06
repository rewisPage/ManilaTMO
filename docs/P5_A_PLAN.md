# P5-A implementation plan - ticket retrieval, searching and details

4 December 2026 (Asia/Manila). **Plan approved; P5-A implemented; owner reports form/Designer review.**

The owner stated "I approve starting the P5-A Implementation" and subsequently
approved the proposed branch and rollback-only tests. Implemented on
`codex/p5-a-ticket-retrieval` from verified P4 `a5efa7e`. See
[P5_A_VERIFICATION.md](P5_A_VERIFICATION.md) for actual commands/results and limits.
The proposal and planning observations below are retained as historical context;
their pending-approval statements are superseded by this authorization. No commit,
push, merge or P5-B progression is authorized.

## Authorization and source hierarchy

The owner authorized preparing this plan under the uploaded controlled P5 brief.
Stop for explicit approval before coding. P5-B editing, P5-C password-confirmed
soft deletion, P5-D final integration and P6 reports remain separately gated.
Plan approval does not imply acceptance of implementation verification or permission
to commit/push. No branch switch, staging, commit, merge or push has occurred.

Sources reviewed: AGENTS.md; PROJECT_STATUS.md; CODEX_START_HERE.md; CHANGELOG.md;
the uploaded Pasted text.txt; Case_Study_7.pdf; System_Planning_Analysis.md;
P4_A/P4_B/P4_C_PLAN.md; P4_A/P4_B/P4_C_VERIFICATION.md; P4_VERIFICATION.md;
P4_COMBINED_REVIEW.md; actual source, schema/guard scripts and test harnesses.
The professor's PDF is authoritative for course requirements. Preserve the
approved analysis and its [CS]/[AG]/[DES]/[DEF] distinctions. Newer completed P4
verification supersedes historical pending-review statements in older reports.

| Requirement | Authority and P5-A treatment |
|---|---|
| Search by Violation ID, Location and Date of Violation | [CS], PDF page 2; implement all three against SQL. Violation ID means TicketViolations.ViolationID, per approved analysis D-04/FR-031. |
| Physical Ticket Number search | [AG], approved analysis FR-031; retain a separate field from database IDs. |
| Multi-charge ticket, historical snapshots, Manila location and optional photo | [AG]/[DES], existing P4 contracts; retrieval must preserve their meaning. |
| Read-only ticket details, paging and screen layout | This P5-A brief and [DES] implementation choices below. |
| Ten summary lists and PDF export | [CS]/[AG], deferred to P6. P5-A has one row per ticket; future R-09/R-10 reports have one row per charge. |
| Editing, password-confirmed deletion, restoration and other extras | No editing/deletion in P5-A; no restoration, payments, roles, dashboard or cleanup service. |

## Verified starting point

- Clean working tree at entry on `P4`, HEAD and live `origin/P4` checkpoint
  `a5efa7e002ae41b588e83f9494b22b25f40392c6`.
- Live remote `main` and local `main` are
  `de5066be36664688426911b44eaaa0d50bc03926`; main does not contain P4.
- Fresh full Debug build passed: **24 warnings, zero errors**. This is a current
  build result, not a new regression-suite result.
- Read-only deployed metadata verifier passed COMPLETE: ten tables, ten PKs,
  13 FKs, 11 UQs, 26 CHECKs and 18 defaults, with existing indexes/guards intact.
- Actual application counts: 42,089 rows overall; three tickets, six charges,
  two accounts, 55 violation definitions (52 active), 897 Manila barangays.
  Counts are observations, not hard-coded acceptance requirements.

| Existing ticket | Incident time (Manila) | Encoding time (Manila) | Charges | Recorded total | Photo reference |
|---|---|---|---:|---:|---|
| DEMO-T001 | 2026-09-15 10:30:00 | 2026-11-17 20:57:41 | 2 | PHP 350.00 | None |
| TICKET-9966 | 2026-12-03 18:30:23 | 2026-12-03 18:35:23 | 2 | PHP 4,000.00 | None |
| VIOLATION-0022 | 2026-12-03 13:56:08 | 2026-12-04 14:00:46 | 2 | PHP 3,500.00 | Present |

All three are currently non-deleted. DEMO-T001 charges reference inactive catalog
IDs 1 and 2 and preserve PHP 100/250 snapshots. VIOLATION-0022's charged IDs are
45 and 52, not its TicketID 3; incident-date search must find it on 3 December,
not 4 December. No current photo-byte verification was performed in planning;
the finalized JPEG decode in P4_C_VERIFICATION remains historical evidence.

Actual architecture is one .NET 8 WinForms project with Forms/Services/Data/Models
folders. Keep it. SqlTicketRepository/ITicketRepository currently provide create
and reconciliation only. TicketService owns the creation/recovery state and active
master lookups; those lookups cannot serve historical retrieval. MainForm owns one
TicketEditForm, including a hidden uncertain draft. No TicketsForm exists yet.

The deployed SQL has DATETIME2(0) Manila wall-clock incident timestamps, nullable
PhotoRelativePath and UpdatedAt, soft-deletion metadata, immutable globally unique
TicketNumber, and unique (TicketID, ViolationID) charges. Vehicles reference owners
by OwnerLicenseNumber; ticket DriverID is independent. Existing indexes cover
incident date, geographic ID and charged ViolationID. No schema change is needed.

## 1. TicketsForm layout and navigation

Create standard Designer-owned TicketsForm.cs/.Designer.cs/.resx with a
parameterless, SQL-free constructor, named controls, normal layout panels,
ErrorProvider, typed ticket BindingSource and explicit DataGridView columns.
AutoGenerateColumns=false; initialize/dispose components in Designer code.

- Top filter area: physical Ticket Number; Charged Violation ID; optional incident
  date with an enable checkbox; location text labeled "Barangay / street / landmark".
- Actions: Search (also Enter), Clear, Refresh, View Details and New Ticket.
  No working Edit/Delete actions or empty editor/password dialog in this phase.
- Center: read-only, single/full-row-selection ticket grid. Display ticket number,
  incident date/time, driver name and license, vehicle plate, enforcer, Manila
  barangay/street, charge count, recorded total, original encoder and encoding time.
  Hide internal keys from ordinary columns; keep TicketID in the row DTO.
- Bottom: Previous/Next, page/total count, loading/empty/error status and Close.
  Use 50 rows per page; horizontal scrolling for the complete column set and
  readable minimum widths. Test normal/minimum window sizes and keyboard order.
- Initial load shows the newest incident dates first. Search and Clear reset to
  page 1; Clear also disables the date criterion. Refresh uses the last applied
  filters/page, not unapplied edits. Indicate when filter changes need Search.
- Disable details for no selection/loading/error. Double-click a valid row or
  View Details opens the same read-only detail view. No SQL per keystroke.

Proposed navigation for approval: Main's existing Driver Violations button opens
one owned TicketsForm; preserve Main's Designer layout, artwork and existing
controls. Add the retrieval-service factory through Program and
ManilaApplicationContext. Keep Main's existing TicketEditForm ownership and
single-instance field. TicketsForm's New Ticket request calls a Main helper which
opens/activates that existing creation form, including a hidden unresolved draft.
It must never create a second service to bypass an unresolved save.

Closing the list disposes its details and read service, but does not dispose the
Main-owned creation form. Reopening the list and choosing New Ticket resumes that
same entry form. Update the existing unresolved-draft guidance to identify this
route. Logout/application shutdown still closes all protected forms and takes
precedence over discard prompts.

Add a narrow TicketConfirmed notification to TicketEditForm for an acknowledged
save or a matching non-deleted reconciliation result. Main refreshes an open list
using its applied filters; matching persistence is not relabeled as a new save.
Emit once, ignore disposed/session-stale subscribers, and never notify for
StagedForVerification, conflict, uncertain or deleted results. A saved ticket
outside the current filters remains outside them; explain that filters can be
cleared. No automatic clearing of filters or alteration of P4 save/recovery rules.

## 2. Read-only TicketDetailsForm

Create TicketDetailsForm.cs/.Designer.cs/.resx with normal Designer controls and
three tabs: Ticket & people, Incident & charges, Photograph. Open by TicketID
through the read service; do not treat a stale grid row as complete authoritative
details. Allow Refresh and Close only. Prefer one detail window per list; selecting
another ticket replaces its displayed data after cancelling the prior load.

Display:

- TicketNumber, original personnel ID/number/name and EncodedAt.
- Violating driver name/license separately from vehicle plate/type/make/color
  and registered owner's name/license. No unsupported vehicle-model field.
- Enforcer name and badge, Manila barangay and street/landmark, incident time,
  all three flags, complete multiline remarks.
- Typed charge BindingSource with explicit columns for ViolationID, available
  ViolationCode, ViolationNameAtRecording and FineAmountAtRecording. Stable order
  by TicketViolationID; show every charge and the decimal sum of all snapshots.
- Optional zoom-to-fit detached preview and clear no-photo/unavailable status.
  No chooser, replacement, removal, export or recovery action.

Use selectable read-only text, accessible labels and full-text display for long
names/remarks. Flags are display-only. A ticket deleted between listing and
opening/refreshing returns "Ticket is no longer available" and clears old details
and preview. Missing/corrupt media leaves textual ticket details valid.

Historical joins have no IsActive filter on driver, vehicle, owner, enforcer,
violation or original encoder. Current actor eligibility is checked separately.
Inactive references can be labeled inactive for clarity. Only charge names/fines
are saved snapshots; person names and vehicle descriptions are current master
values because the schema does not retain prior versions. Do not claim otherwise.

## 3. Search semantics and SQL strategy

| Filter | Proposed exact behavior |
|---|---|
| Ticket Number | Optional trimmed exact match, maximum 40 characters, VARCHAR(40), using existing database case-insensitive collation. No imposed prefix; SQL wildcard characters are ordinary characters in this equality search. |
| Charged Violation ID | Optional positive Int32; reject zero, negative, fractional, overflow and nonnumeric input before SQL. Match TicketViolations.ViolationID, regardless of catalog activity. |
| Incident date | Optional selected Manila calendar date. Compare ViolationDateTime >= @dayStart and < @nextDay using DATETIME2(0), not EncodedAt or server/workstation local conversion. DateTimeKind.Unspecified wall-clock bounds; handle maximum supported date without AddDays overflow. |
| Location | Optional trimmed text, maximum 200 characters. Literal contains match in barangay name OR StreetLandmark; combine that OR group with other filters using AND. Escape ~, %, _ and [ for LIKE ... ESCAPE '~'. No wildcard query language. |

Blank fields mean no criterion. Empty filters list all non-deleted tickets, paged.
City remains Manila; no nationwide ticket-location selector is added. Location
search does not require an active master reference. Use explicitly typed SQL
parameters; no interpolation of user values or arbitrary ORDER BY text.

Proposed shared predicate (identical for count and page):

```sql
WHERE t.IsDeleted = 0
  AND (@number IS NULL OR t.TicketNumber = @number)
  AND (@violation IS NULL OR EXISTS (
      SELECT 1 FROM dbo.TicketViolations matched
      WHERE matched.TicketID = t.TicketID
        AND matched.ViolationID = @violation))
  AND (@dayStart IS NULL OR t.ViolationDateTime >= @dayStart)
  AND (@nextDay IS NULL OR t.ViolationDateTime < @nextDay)
  AND (@location IS NULL
       OR g.BarangayName LIKE @locationPattern ESCAPE '~'
       OR t.StreetLandmark LIKE @locationPattern ESCAPE '~')
```

At the maximum representable date, @dayStart still applies and @nextDay is NULL;
SQL has no later representable day. UI-supported dates must not silently reinterpret
older valid stored records. Future dates may legitimately yield no results.

Count uses COUNT_BIG over Tickets joined once to GeographicLocations. Page query
joins driver by t.DriverID, vehicle by t.VehicleID, enforcer and encoder by their
PKs, and geography by PK. Aggregate charges independently by TicketID:

```sql
OUTER APPLY (
    SELECT COUNT_BIG(*) AS ChargeCount,
           COALESCE(SUM(tv.FineAmountAtRecording), 0) AS TotalRecordedFine
    FROM dbo.TicketViolations tv
    WHERE tv.TicketID = t.TicketID
) totals
-- shared predicate above
ORDER BY t.ViolationDateTime DESC, t.TicketID DESC
OFFSET @offset ROWS FETCH NEXT 50 ROWS ONLY;
```

EXISTS filters membership without multiplying rows. Aggregate ALL charges, not
only the matching ViolationID. Do not join catalog fine/name into the total.
Do not use SUM(DISTINCT fine): two different charges may have equal fines.
Zero-charge corruption is displayed as an integrity warning, not a valid completed
ticket and not silently hidden; no repair is performed by a read operation.

Default/fixed ordering is incident time descending then unique TicketID descending;
disable local grid-column sorting to avoid sorting only one page. No extra sort UI
is proposed. Use long checked offset/count arithmetic and validate page >= 1.
Count and page are read in one short serializable SELECT-only transaction so the
returned count/page agree; bound SQL commands to the established five-second
timeout and link cancellation. Clamp a now-out-of-range page inside that read.
Dispose/rollback on failure; no UPDLOCK, NOLOCK, database-option changes or DML.
Between user page requests the database is live, not a retained snapshot.
Measure lock contention and response time; do not promise the <3-second target
without results. Existing date/geo/ViolationID indexes are sufficient to start;
no new index or schema change is approved by this plan.

Detail retrieval uses an authenticated, bounded read transaction and two result
sets: header/reference data and all TicketViolations snapshots. Join owner through
v.OwnerLicenseNumber = owner.LicenseNumber independently of the violating driver.
Read the catalog only for its code/activity, never to substitute name/fine. Both
header and charge reads constrain the requested non-deleted ticket. Finish the SQL
read transaction before file I/O; never hold SQL locks while decoding a photo.

## 4. Stored photograph access

Current TicketPhotoStore.RecoverAsync checks original personnel, account, database,
request digest and marker contents and can call Promote. It is inappropriate for
general viewing. Keep that contract and all P4 marker/recovery checks unchanged.

Add an internal narrow ITicketPhotoReader implemented by TicketPhotoStore with
LoadStoredAsync(relativePath, token). It invokes only generated-name validation,
existing confined Open/ReadBounded/Decode helpers and read-only final-file loading.
The new public service API accepts TicketID, never a path. It looks up the current
non-deleted ticket's stored reference through the authenticated repository before
calling the internal reader. Any eligible logged-in personnel can view it; no
original-encoder equality is imposed on this separate read operation.

- Accept only existing `[0-9a-f]{32}.jpg` or `.png` final names under the configured
  photo root. Reject absolute paths, traversal, separators, UNC/drive/ADS input,
  malformed names, reparse roots/ancestors and resolved-handle mismatches.
- Reuse the 5 MiB, 25-million-pixel, 10,000-dimension caps, real signature/format
  checks and full decoding. Hold no source file lock after reading; dispose
  replaced preview bitmaps and ignore/dispose stale decoded results.
- Null reference returns None without touching/creating the photo root. Missing,
  locked, inaccessible, oversized or corrupt final files return Unavailable.
- Never call CaptureAsync on the database path, RecoverAsync, Prepare, Promote,
  Cleanup, EnsureDirectories or Lease. Never inspect staged images as a fallback,
  change SQL paths, create markers or finalize a pending attempt from this screen.
- A final file may be viewed even if a leftover marker exists; the reader does not
  consume or modify it. If only staged content exists, report unavailable here;
  recovery remains the separately protected P4 workflow.
- Recheck current session after SQL and decoding. Recheck ticket visibility/path
  before publishing a photo result; if deleted/changed meanwhile, discard bytes
  and refresh. This is point-in-time access, not continuous revocation of pixels
  already displayed. Future edit/delete broadcasts belong to their approved phases.

Same Windows-profile storage limitation remains: another application account on
the same computer/profile can view the photo; a different Windows profile does
not automatically share the files. No shared-folder migration is proposed.

## 5. Types, layers and affected files

Paths below are relative to src/ManilaTMO.WinForms unless specified otherwise.

| File/type | Planned responsibility |
|---|---|
| Models/TicketReadModels.cs (new) | TicketSearch (optional filters/page), TicketListRow (flat grid properties), TicketPage (rows/total/page), TicketDetails, TicketChargeDetail, TicketReadStatus and typed results. Keep persistence IDs, original timestamps, all flags/remarks, independent driver/owner fields, snapshots and internal photo reference. No mutable create request reused as a display DTO. |
| Data/ITicketReadRepository.cs (new) | SearchAsync(actor, search), GetDetailsAsync(actor, ticketID), GetPhotoReferenceAsync(actor, ticketID), with cancellation and explicit authorization/not-found outcomes. No create/update/delete methods. |
| Data/SqlTicketReadRepository.cs (new) | Parameterized queries, active current-account/personnel guard, non-deleted ticket filter, bounded consistent reads, snapshot mapping. Internal external-transaction constructor for rollback fixtures; never commits harness transactions. |
| Services/ITicketReadService.cs and TicketReadService.cs (new) | Captured-session validation, input normalization, safe typed outcomes, read/photo coordination, cancellation, event subscription/disposal. Independent from create/reconciliation state. |
| Services/ITicketPhotoReader.cs (new), TicketPhotoStore.cs (small additive edit) | Restricted finalized-file reader; reuse existing guarded decoding helpers without changing P4 recovery. Existing photo options/selection/result types can be reused. |
| Forms/TicketsForm.cs/.Designer.cs/.resx (new) | Filters, typed explicit grid, applied-search state, paging and detail/New requests. |
| Forms/TicketDetailsForm.cs/.Designer.cs/.resx (new) | Read-only fields, typed explicit charge grid, preview disposal and refresh. |
| Forms/MainForm.cs, ManilaApplicationContext.cs, Program.cs | Read-service factory, one list, retained Main-owned entry workflow, list refresh and safe ownership. Preserve Main Designer/resx/artwork. |
| Forms/TicketEditForm.cs (small edit) | TicketConfirmed notification and accurate navigation wording only; preserve existing Designer/resx, tabs, bindings, save and uncertain-draft behavior. |
| tests/ManilaTMO.SmokeTests/TicketReadTests.cs, TicketReadUiTests.cs, TicketReadSqlTests.cs (new) | Service/media, STA control, read-only SQL and separately gated rollback fixture coverage. |
| tests/ManilaTMO.SmokeTests/Program.cs, TicketUiTests.cs, PhotoTests.cs, P2BUiTests.cs as needed | Register modes, adapt the explicitly approved navigation expectations, add P4 integration regressions without weakening earlier assertions. |
| tools/Test-ImplementedModules.ps1 and tests/ManilaTMO.SmokeTests/README.md | Add offline and optional read-only P5-A modes while retaining every existing check. |
| docs/P5_A_VERIFICATION.md, PROJECT_STATUS.md, CHANGELOG.md, CODEX_START_HERE.md | Actual implementation/test/manual evidence and next approval boundary after coding. Verification report is not created as a false implementation record during planning. |

No database scripts, constraints, seeds, packages, original planning documents,
assets, unrelated forms or password code changes are planned. If implementation
reveals a necessary deviation, document it and seek approval for expanded scope.

## 6. Session handling and errors

Capture the exact AuthenticatedSession object at service construction and compare
by reference with SessionContext.Current before and after awaits. Same-account
relogin is a new session. Subscribe to SessionEnded and cancel outstanding work.
Repository queries verify the captured UserAccountID/PersonnelID association and
both current IsActive values without reading/logging password hashes. An inactive
current actor is a session failure, not an empty search. Do not confuse this guard
with the unrestricted historical joins to the original encoder/master records.

Use statuses Success, ValidationFailure, NotFound, SessionEnded, Cancelled and
TechnicalFailure; distinguish empty success from connection failure. Clear old
rows/details on failed or replaced searches so stale data cannot masquerade as a
new result. Keep filters available for an explicit retry. No automatic write or
save-recovery dispatch is allowed from retrieval. Treat read deadlock/timeout as
safe retryable failure, without invented success.

Give each search/detail/photo load a request generation and cancellation token.
Only the latest request for the current form/session can bind results. Close/logout
cancels work, clears sensitive display, unsubscribes handlers and disposes service,
BindingSources and images safely. Check IsDisposed/Disposing/handle availability
before UI dispatch; never access a cleared BindingSource during teardown.

P2 inspection confirms PBKDF2-SHA256 v1, 600,000 iterations, 16-byte salt and 32-byte
derived key with fixed-time verification. P5-A needs no password-confirmation API
or hashing change; P5-C must later reuse the actual verifier under its own plan.

## 7. Verification contract proposed for approval

No P5 implementation or P5 test exists yet. Plan approval should explicitly cover
implementation plus the bounded rollback-only fixture contract below. If approval
covers coding alone, prepare those tests but wait separately before execution.
Durable SQL changes always require a separate reviewed package and approval;
never rerun the consumed P4 commit/photo packages automatically.

Proposed new smoke modes (names to implement, not commands already available):
`--ticket-read`, `--ticket-read-ui`, `--ticket-read-readonly-sql`, and
`--ticket-read-sql --allow-scratch-writes`. The runner gets the first two and the
read-only mode under -IncludeReadOnlySql; no mutation suite enters that runner.

| Acceptance coverage | Required evidence after implementation |
|---|---|
| Four mandatory searches and combinations (brief tests 1-5) | Actual SQL repository results for exact number, charged ID, incident day, barangay/street and AND combinations. Distinct TicketID/ViolationID values; SQL-sensitive literal input; invalid ID/page bounds. |
| Multi-charge and totals (6-9) | One list row per ticket; every detail charge present; all-charge total when filtering one ID; equal-price charges both counted; stored name/fine differ from current catalog yet remain unchanged. |
| Historical records (10-11) | Inactive driver/vehicle/owner/enforcer/violation/original encoder remain readable; deleted headers excluded from search, direct details and photo-reference lookup, with charges/photo association retained. |
| Media (12-13) | Valid JPEG/PNG; another personnel account can view; NULL/missing/corrupt/locked/oversized media; traversal/absolute/reparse paths; pending-only and marker-present final-file cases. Byte/hash/length manifests prove reading changes no files or markers. |
| Authentication/lifetime (14-15) | Logged-out/replaced/inactive actors, delayed SQL/photo responses, close/logout while loading; no stale binding/preview, no leaked images or exceptions. |
| Existing creation (16) | Main -> list -> New uses existing five-tab entry, no duplicate entry form, hidden unresolved draft retained across list close/reopen, successful-save notification refresh, all P4 service/UI/photo regressions retained. |
| Data preservation (17) | All-column fingerprints of all ten existing tables before/after read-only and rollback runs; no existing ticket/photo/account modification. Capture current baseline, not old fixed counts. |
| Paging/empty results (18) | 0/1/50/51 rows, tied incident times, 1,000-row synthetic/rollback scale test, page shrink, last-page clamp, total/page agreement, populated grid cell values and selection reset. Measure elapsed search time. |
| Date and layout boundaries | Start/end of day and next midnight, different EncodedAt date, host-timezone independence, no max-date overflow; normal/minimum layout, long names/remarks, keyboard, typed BindingSources/columns and component disposal. |

### Rollback-only SQL and file fixture boundaries

- SQL target is only existing `ManilaTMO_P1A_Verification`, checked by DB_NAME and
  complete schema verification immediately before fixture writes, plus explicit
  --allow-scratch-writes. Never write ManilaTMO or the retained P4 isolated DB.
- Insert uniquely named fictional dependencies/tickets/charges inside a
  harness-owned transaction. Deactivation, catalog repricing and soft-deletion
  setup affects only those newly inserted rows. Test owner != violating driver.
  Always roll back in finally, including failure/cancellation. Identity counters
  may advance despite rollback; never reseed them.
- Snapshot existing primary-key ranges/all columns and verify preservation before
  rollback and afterward. A rollback or preservation failure stops testing and
  is reported; do not reset data or weaken assertions.
- Use generated JPEG/PNG and malformed fixtures only under a unique ignored
  `tmp/p5-a/<run-id>` root. Inject that root; never corrupt/lock/replace/delete
  production images for negative tests. Retain fixtures/evidence; no cleanup of
  existing files. Existing P4 file tests keep their own unique injected roots and
  existing owned-attempt cleanup assertions.
- Read-only application checks may inspect existing records/media and compare
  actual displayed values to SQL. No owner credential/password-hash dumping and
  no ordinary Login call that could introduce account writes. Reuse existing
  test-session injection and production actor eligibility queries.

After coding run the full rebuilding gate:

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File tools/Test-ImplementedModules.ps1 -IncludeReadOnlySql
```

Run the new approved rollback suite separately. If shared P4 photo/read/write
behavior is touched, also run relevant approved rollback modes `--photos-sql`,
`--tickets-sql` and `--tickets-ui-sql` with --allow-scratch-writes, under the same
existing scratch-preservation boundaries. No durable suites. Compare fresh full
build warnings with the current 24-warning baseline; preserve owner Designer edits.
Record every executed command, failure, corrected issue and limitation.

Request owner review after automated checks: all searches, details/charge totals,
photo preview including other-personnel access, New/resume workflow, empty/paged
results, resizing, keyboard and logout. Record only steps actually reported.
After an actual Visual Studio Designer save/close/reopen, rebuild and rerun the
whole gate; constructor tests do not certify an IDE round trip.

## 8. Git checkpoint proposal and approval decisions

Recommended development branch: `codex/p5-a-ticket-retrieval`, created from verified
P4 `a5efa7e002ae41b588e83f9494b22b25f40392c6` only after explicit branch approval.
Recheck live P4/HEAD and owner changes immediately beforehand; preserve this plan
and handoff edits. If P4 has advanced, inspect the new checkpoint before choosing
the base. Do not branch from main or the older codex/p4-a-ticket-recording HEAD.
If branch creation is not approved, do not infer it from coding permission.

Approval requested for this concrete plan includes: exact-number and literal
location matching; fixed incident-descending 50-row paging; the proposed navigation
and retained Main-owned draft; separate finalized-photo reading; implementation
files above; and the bounded rollback-only test contract. Separately request the
proposed branch creation. No table/column/index additions are requested.

Known risks/limits to accept or revise: live pagination changes between requests;
short serializable reads can block behind writers; contains-location searches may
scan; person/vehicle names are current master data, not historical snapshots;
pending-photo recovery is unavailable from the detail viewer; different Windows
profiles do not automatically share photos. GDI/path protection retains P4's
documented limits and is not a hostile-local-user sandbox.

After approved implementation: create P5_A_VERIFICATION.md, update status/changelog/
handoff, request manual acceptance, present exact Git changes and request separate
commit/push approval. **Stop before P5-B.** Its plan and coding require the owner's
explicit progression approval after P5-A verification acceptance.

## 9. Commands actually executed during planning

All shell commands ran from `C:\Users\A. Alberto\Documents\ManilaTMO`.

| Command/check | Actual outcome |
|---|---|
| Get-Content on listed source/docs; rg/rg --files discovery | Read-only inspection completed; some large console batches were truncated and relevant sections were reread in smaller portions. |
| git status --short --branch; git status --porcelain=v1; git log -5 --oneline; git branch -vv; git rev-parse HEAD | Clean entry on P4; checkpoint and main refs as recorded above. No Git mutation. |
| git ls-remote origin refs/heads/P4 refs/heads/main | Initial restricted call failed connecting to github.com:443; normal-access retry exit 0 verified P4/main hashes. |
| python -c with pypdf | WindowsApps python.exe alias failed to launch; no PDF result from that attempt. |
| Bundled Python -X utf8 -c using pypdf.PdfReader | Exit 0; extracted/read both case-study pages. No PDF edits. |
| sqlcmd -S '.\SQLEXPRESS' -E -C -b -l 5 -i database/verification/001_schema_metadata.sql -v DatabaseName=ManilaTMO SchemaStage=COMPLETE | Restricted attempts failed with ODBC encryption/SSPI connection errors. Normal-access retry with -t 30 exited 0, COMPLETE schema and actual counts above. Only SELECT/metadata/table-variable work; no persistent changes. |
| sqlcmd -S '.\SQLEXPRESS' -E -C -b -l 5 -t 30 -d ManilaTMO -Q (SELECT-only ticket/charge/catalog/geography inspection) | Exit 0; current ticket table, IDs/snapshots, 52/55 catalog and 897 barangays recorded above. No DML, login changes or photo operations. |
| dotnet build ManilaTMO.sln --no-restore --no-incremental -c Debug | Invoked during inspection; repeated with retained log for an unambiguous result: exit 0, 24 warnings/0 errors, 6.38 seconds. Log: tmp/p5-a-planning/build.log. |
| git diff --check before documentation edits | Exit 0 on the clean checkout. Committed owner Designer whitespace was not modified. |
| git diff --check; git diff --stat; git status --short --branch after documentation edits | Exit 0 whitespace check; three existing documentation files changed plus new P5_A_PLAN.md. Still on P4. Git reports an LF-to-CRLF notice for CODEX_START_HERE.md; no code/assets/database files changed. |
| Bundled Python local Markdown-link and new-plan whitespace checks | Exit 0, PASS. A proposed test filename existence check returned false for UiTests.cs; corrected the plan to the actual P2BUiTests.cs. |

No regression suite, SQL mutation suite, durable package or manual IDE/UI test ran
during planning. The previous 25/25 P4 gate is historical, not a fresh test claim.
Only this plan and current status/changelog/handoff documentation are changed.

# P3-C — Violations Catalog Management implementation plan

27 November 2026 (Asia/Manila). **Implementation approved and delivered; manual review pending.**

The owner subsequently stated, "I approve implementing the P3-C only." The approved
contract and original planning evidence below are retained. Actual execution,
results and limits are in [P3_C_VERIFICATION.md](P3_C_VERIFICATION.md). No checkpoint
commit/push, P3-D, P3.5 import or P4 implementation was authorized by that approval.

The owner requested the P3-C implementation plan and rereading the original
`Pasted text.txt`. Its P3-C approval process requires presenting the plan before
coding. The latest clarification governs the import boundary: compiled-reference
review/import is a separately approved **P3.5, after P3-D and before P4**.

## 1. Basis, checkpoint and preservation

Reviewed the original P3 instructions, Case_Study_7.pdf, relevant approved planning
sections, project status/changelog/handoff, P2 verification summaries, P3-B
verification, existing schema/guard/seed contracts and service/repository/Designer
patterns. The case study requires catalog ID, name, description and fine. Code,
categories, deactivation and historical snapshots are approved project adaptations.
Catalog ViolationID is distinct from human-readable ViolationCode and TicketID.

Current branch is P3-B. Local HEAD and live remote P3-B both resolve to
`60103ca5ce75f2f362859cec40756bbbcc5faf05`, which includes P3-A repair `2d7caaf`.
Local edits exist in DriversForm.Designer.cs and PersonnelDirectoryForm.Designer.cs;
preserve them and any subsequent owner edits. The compiled fines PDF is untracked
and must remain untouched. No branch changes, staging, commits or pushes in planning.
After implementation approval, propose `codex/p3-c-violations-catalog` from this
checkpoint, carrying existing edits safely without reset, stash removal or overwrite.
Publication/merge needs separate approval.

Latest historical full build: 21 warnings, zero errors. P3-B publication checks:
vehicle service 15/15, vehicle UI 12/12, driver UI 10/10 and Main UI 12/12 after
updating obsolete empty-artwork assertions. These do not verify subsequent local
Designer edits. Establish a fresh baseline during implementation. The prior
application seed-verifier mismatch concerns existing driver values; do not reset
them to make that historical check pass.

## 2. Scope and P3.5 boundary

Implement add/read/edit/deactivate, basic catalog searching/filtering, authenticated
Main navigation and tests using the existing Violations table. Preserve ordinary
C# .NET 8 WinForms Forms/Services/Data/Models separation and all owner artwork.

Use existing clearly fictional demo violations for read-only UI/integration checks.
Exercise writes with new fictional rollback-only scratch fixtures; never edit the
existing demonstration definitions or historical ticket charges just to test.

`docs/Fines_and_Penalties_for_Violations_List.pdf` is a future reference, not an
automatically verified government schedule. P3-C does not extract/import its records,
verify legal rates, add import buttons/staging tables, or implement complex schedules,
repeat-offense tiers, effective-date histories or nonmonetary penalties. Keep the
single current decimal fine. P3.5 must separately review sources, mapping, duplicates
and compatibility before import; records that cannot fit the current contract need
a separate decision, not truncation or invented scalar amounts. No schema changes
or additional categories table in P3-C. P3-D, P3.5 and P4 implementation remain gated.

## 3. Existing SQL contract and validation

| Field | Contract and proposed UI rule |
|---|---|
| ViolationID | INT IDENTITY primary key; generated, read-only |
| ViolationCode | VARCHAR(20), trimmed/nonempty and unique, case-insensitive SQL collation |
| ViolationName | NVARCHAR(150), required, trimmed |
| ViolationDescription | NVARCHAR(500), required, multiline editor |
| Category | NVARCHAR(60), required; project choices below |
| FineAmount | DECIMAL(12,2), 0 through 9,999,999,999.99 inclusive |
| IsActive | Default true on creation; deactivate only |
| CreatedAt / UpdatedAt | Database-managed DATETIME2(0); display read-only |

Proposed code input rule: trim and uppercase new/corrected codes, 1–20 printable
ASCII characters with at least one letter/digit. Preserve interior punctuation and
spaces; do not invent a government-code mask. Reject controls before trimming.
Preserve unchanged stored codes verbatim, particularly referenced legacy casing.
Required Unicode names/descriptions must not be whitespace-only. Allow line breaks
in descriptions, reject other inappropriate control characters; enforce lengths
in the service as well as UI. No silent truncation.

Use decimal throughout, with explicit SQL precision 12/scale 2. Reject negative,
out-of-range and more-than-two-decimal input rather than silently rounding. A
currency TextBox with explicit validation can preserve invalid text for correction;
show PHP and two decimals on read. No float/double money, currency-symbol ambiguity
or locale-dependent conversion without an explicit parsing/formatting policy.

New records choose one of: Licensing and Permits; Traffic Signs and Signals;
Driving Behavior; Vehicle Condition; Parking and Road Use. These are project labels.
Existing demo rows have **Fictional sample**, outside that list. Display/filter that
stored category and allow retaining it unchanged in an edit; do not silently
reclassify seeds or permit arbitrary new categories. Apply the same preservation
rule to other stored legacy categories. Explicit category changes use the five
approved choices. Any P3.5 category expansion requires separate approval.

`TR_Violations_ReferencedCodeImmutable` throws 51105 for a byte-level code change
when any TicketViolations row references the definition, including charges belonging
to soft-deleted tickets. Show protected codes read-only and recheck during writes.
Unreferenced active codes may be corrected. Unique constraint covers inactive codes
too. Translate duplicate, relationship and 51105 errors into safe field/reload
feedback. The deployed trigger remains authoritative and unchanged.

## 4. Forms and larger-catalog usability

**ViolationsForm:** ordinary named Designer controls, read-only DataGridView with
explicit columns for ID, code, name, description, category, current fine and status.
Use a typed Designer BindingSource from the outset, learning from the P3-A missing
columns issue. Retain AutoGenerateColumns=false and explicit DataPropertyName values.
Resizable columns, sensible minimum widths, tooltips and full editor text avoid
unreadable long rows; do not autosize every row across the entire catalog.

Search by literal code/name text, category and Active/Inactive/All (default Active).
Match text against code OR name; combine category/status with AND. Escape LIKE
wildcards so punctuation in input is literal. Blank search browses current status;
Clear resets all filters and the first page. Include Search, Clear, Add, View/Edit,
Deactivate and Close, loading/no-results/error feedback and selection-safe actions.

Propose SQL paging of **50 records per page**, Previous/Next and total/page indicator.
Use deterministic code then ViolationID ordering, parameterized OFFSET/FETCH and
the same predicates for row/count queries. No hidden maximum that makes later
records inaccessible. Requery on search/save/deactivation, reset on filter changes,
and handle an emptied last page. This is a changing live catalog, not a frozen
multi-page snapshot: clamp/refetch after concurrent changes. Bound SQL work and
asynchronous cancellation protect UI responsiveness. Category filter values should
include stored legacy categories; no bulk row load merely to populate that filter.
No reports/export or general-purpose grid framework in this phase.

**ViolationEditForm:** named code/name/category/fine controls, multiline scrolling
description, read-only ID/status/timestamps, ErrorProvider, Save/Reload/Cancel.
Show current-fine editing guidance that existing ticket amounts/names are retained.
Retain fictional sample labels and state that catalog amounts are not automatically
verified official penalties. Inactive entries are view-only; no reactivation.
Confirm deactivation by code/name and explain preserved history. Protect unsaved
input and disable duplicate actions during load/save; uncertain writes require
reconciliation/reload, never an automatic repeat insert. For uncertain creates,
search the exact code across all statuses before another attempt.

Both forms have parameterless Designer constructors and .cs/.Designer.cs/.resx
companions. Layout, fonts, labels, sizing, tab order and containers stay in Designer
code, not runtime-generated control loops. Main reuses one owned list; the list
reuses one editor. Session end disposes children/cancels operations; stale services
and late completions cannot adopt a new login. Guard selection events during disposal.

## 5. Repository and historical integrity

Add ViolationRecord/edit/search/page/result models, IViolationRepository,
SqlViolationRepository and session-bound ViolationService using existing configuration,
logging, authenticated actor and cancellation conventions. Services own validation
and loaded original snapshots; Forms have no SQL. Use explicit typed parameters,
bounded command timeouts, transaction-scoped actor eligibility and original-value
comparisons (including decimal and byte-sensitive text), not timestamps alone.

Create/update/deactivate only dbo.Violations. **Never update TicketViolations** to
reflect a catalog edit: FineAmountAtRecording and ViolationNameAtRecording remain
unchanged, as do snapshot-based totals. Deactivation sets IsActive/UpdatedAt only.
Provide active-only lookup for future selection, without implementing ticket entry.
Inactive records remain historically readable.

Serialize code corrections with reference creation using the existing transactional
locking approach and trigger; test a reference appearing after editor load. Respect
rollback-only injected test transactions. Treat concurrency conflicts as reloads,
not overwrites; log technical failures without user-entered values or credentials.

## 6. Proposed files

New production files under src/ManilaTMO.WinForms:

- Models/ViolationRecord.cs (including input/search/page/results).
- Data/IViolationRepository.cs and Data/SqlViolationRepository.cs.
- Services/ViolationService.cs.
- Forms/ViolationsForm.cs, .Designer.cs, .resx.
- Forms/ViolationEditForm.cs, .Designer.cs, .resx.

Modify Program.cs, Forms/ManilaApplicationContext.cs and MainForm.cs; change only
necessary navigation wiring in MainForm.Designer.cs, preserving artwork/resources.
Add ViolationTests.cs, ViolationSqlTests.cs and ViolationUiTests.cs to the existing
smoke harness, extend dispatch/navigation checks, and reuse safe scratch helpers.
Update READMEs, status/changelog and create P3_C_VERIFICATION.md after implementation.
No production project/package/configuration/seed/schema changes are proposed.

## 7. Verification and acceptance plan

Service tests: valid create/edit; required/length/control validation; category
choices and legacy retention; decimal zero/max/overflow/precision; duplicate codes;
code normalization/protection; inactive views; page/filter validation; conflicts,
safe failures, cancelled/uncertain writes, session replacement and disposal.

SQL tests: parameterized production queries on scratch; unique codes including
inactive/case variants; exact mapping and decimal precision; permitted edits and
referenced code rejection including case-only/soft-deleted-ticket references;
late-reference race; fine/name edits and deactivation preserving every historical
charge snapshot and sum. Use new fictional fixtures in rollback-only transactions,
gated by --allow-scratch-writes and the actual scratch database name. Read existing
demo violations/ticket snapshots without mutation. Compare all ten tables' existing
values before/after on scratch and application; no reset or fixture commit.

Larger-catalog tests: synthetic 1,000-row UI dataset and a rollback-only fictional
scratch catalog spanning multiple pages; first/last/empty pages, category/status
combinations, literal wildcard text, duplicate names, full descriptions and no
inaccessible rows. Verify current-page binding and responsiveness, not just counts.
Paging is bounded; measured results, not an untested performance guarantee.

UI tests: typed binding and all columns before/after load, search/clear/paging,
invalid input, active/inactive modes, protected code, legacy category, decimal
feedback, safe retries, Main child reuse, pending work and dirty editor at logout.
Request actual Visual Studio save/close/reopen, keyboard/resizing and manual
runtime review; automated constructor tests do not establish Designer round-trip.

Planned commands, **not executed during planning**:

```powershell
dotnet build ManilaTMO.sln --no-restore --no-incremental -c Debug
dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --violations
dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --violations-ui
dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --violations-sql --allow-scratch-writes
```

Run relevant existing driver/vehicle/personnel/authentication/UI and P0/P1 regression
modes, sequential scratch mutation suites, schema dictionary/syntax verification
and read-only integrity/seed checks. Record the known existing seed discrepancy
separately from any new regression; never assume it passes. Reconcile new build
warnings against the historical 21 and current owner Designer edits.

## 8. Planning evidence and approval gate

Executed read-only document/source/schema/seed inspection, Git status/diff/log and
live remote lookup. Case-study extraction initially hit a Windows encoding error;
reran with Python -X utf8 and read the complete extracted requirements. No PDF
layout claim or compiled-penalty validation was made. No build/test or live SQL
commands ran. Documentation whitespace is checked after writing this plan.

Approve this plan before coding, including the proposed code-input rule, legacy
category retention, decimal validation and 50-row paging. Implementation approval
would cover the described new rollback-only fictional fixtures, not mutation of
existing demonstrations or PDF import. After implementation, request manual review
and separate checkpoint approval. Stop before P3-D; P3.5 remains after P3-D and
before P4, with its own review/approval.

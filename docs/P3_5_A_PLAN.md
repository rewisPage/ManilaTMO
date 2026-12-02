# P3.5-A - Violation reference extraction and data-quality plan

1 December 2026 (Asia/Manila). Initial review and planning only.

Completion note, 2 December: P3.5-A and P3.5-B are complete after separate dataset
and application-execution approvals. Five records were imported and verified;
see [P3_5_VERIFICATION.md](P3_5_VERIFICATION.md). The original plan and earlier
approval boundaries below remain as historical planning evidence. No P4 started.

Continuation note, 1 December: the owner subsequently approved review preparation
and allowed clearly labeled national LTO references. The plan below is retained as
the initial planning record. Detailed findings are now in
[P3_5_DATA_REVIEW.md](P3_5_DATA_REVIEW.md); the five exact proposed records are in
[P3_5_REVIEW_MANIFEST.md](P3_5_REVIEW_MANIFEST.md). Dataset approval is still pending.
No P3.5-B work or application-database execution is authorized by plan approval.

## Authorization and deliverable boundary

The owner's immediate request is to review the PDF, present this plan, and wait
for approval. This is not a completed import manifest or approval of any dataset.
No application edits, executable migration/import scripts, database mutations,
commit, push, or P4 work are authorized by this plan.

After approval to proceed with the detailed review, deliver a source-occurrence
register, proposed-record manifest, duplicate crosswalk, and exclusion register.
Stop for explicit dataset approval before P3.5-B. Approval of the dataset does
not authorize application-database execution; that has a separate approval gate.

## PDF review and source inventory

Inspected extracted text and rendered images of all 12 pages of
Fines_and_Penalties_for_Violations_List.pdf, and both Case_Study_7.pdf pages.
The latter requires violation identity, name, description and fine amount but
provides no official offense catalog or monetary schedule. The approved planning
baseline's requirements/adaptations/deferred-work distinctions remain unchanged.

| Compiled part | PDF pages | Source-level entries | Review concerns |
|---|---|---:|---|
| 1: Driving | 1-2 | 11 (G.1/G.2 separate) | Fixed and repeat-offense amounts; conviction conditions; missing DUI fine; generic catch-all |
| 2: Registration/operation | 3-4 | 8 | Fixed amounts; capped/repeat smoke fines; generic catch-all |
| 3: Dimensions/load | 4 | 3 | Two listed fixed amounts; axle fine calculated as a percentage of MVUC |
| 4: Franchise | 5-7 | 25 | Operator/CPC liability; vehicle and offense-dependent fines; nonmonetary penalties |
| 5: Additional source | 8-10 | 17 (9 in 5.1, 8 in 5.2) | Unofficial source, conflicting amounts, ranges, surcharges, mixed jurisdiction |
| 6: Itemized list | 11-12 | 51 | No individual fines; repeated franchise entries; distinct maneuvers with similar names |
| Total | 12 pages | 115 | Source entries, NOT distinct violations or proposed imports |

Counting rule: do not expand sub-bullets, vehicle variants or offense tiers yet.
Part 5 sections 5.3/5.4 and page 10's demerit continuation are ancillary material,
not additional violation rows. Part 6 parking sub-bullets remain attached to item
1 during the source inventory. Record later splits explicitly so totals reconcile.

## Findings requiring review

- Part 6 items 37-51 repeat Part 4 items 2, 3, 5, 6, 9, 10, 13, 14, 18, 19,
  20, 21, 22, 23, 25 respectively. Retain both source occurrences, propose at most
  one record per equivalent offense/context, and do not count these as 15 new offenses.
- Part 5 repeats invalid/expired/wrong-restriction licensing (Part 1 A), expired
  registration (Part 2 A), DUI (Part 1 D), and fake-license/document themes
  (Part 1 A/F). These may be overlaps, subsets, or different legal acts; matching
  names alone is insufficient to merge them.
- Part 1 E's reckless-driving description includes registration wording also in
  Part 2 A. Treat this as a possible compilation error; do not silently correct it.
- Part 6 yield and turn items describe different maneuvers despite similar titles.
  Preserve their distinctions. Its seven parking subcases require an explicit
  grouping decision. Do not assign the general PHP 1,000 fine to these items.
- Part 5 expressly identifies myltotracker.ph as independent of LTO. Its claimed
  2026 modification date does not establish regulatory authority or currency.
- Part 4 counts some repeat offenses against operators/fleets, not simply drivers.
  The existing driver ticket model cannot infer that history or implement CPC
  revocation. A driver amount must not silently include an operator's liability.
- Scope review must distinguish national LTO rules, LTFRB franchise obligations,
  Manila/local or MMDA rules, expressway rules, and court-dependent penalties.
  A PHP amount fitting the SQL column does not establish Manila-TMO applicability.
- Text extraction emits DEL characters for some bullets. Remove extraction
  artifacts only in normalized text; retain raw evidence and check tables visually.

## Preliminary official-source checks

These are research leads and limited comparisons, not certification that any
rate is currently enforceable in Manila as of 1 December 2026.

1. [LTO LETAS schedule, 2024 document](https://lto.gov.ph/wp-content/uploads/2023/09/2-CC2024-FINES.pdf):
   indexed page 1 supports PHP 3,000 for invalid licensing. Indexed page 2
   distinguishes PHP 3,000 for earlier fake-document offenses from PHP 20,000
   under RA 10930, unlike the compiled PDF's unqualified PHP 3,000. These are
   provisional indexed findings: direct PDF retrieval returned HTTP 403, so full
   document review and amendment/effective-date checks remain required.
2. [RA 10586 implementing rules, Supreme Court E-Library](https://elibrary.judiciary.gov.ph/thebookshelf/showdocs/10/63134):
   Rule VI uses fine ranges tied to injury/homicide outcomes. This does not support
   treating the compiled Part 5 conviction-count table as a single fixed DUI fine.
   The LTO-hosted IRR PDF also returned HTTP 403; the official court HTML opened.
3. [Official LTMS registration material](https://portal.lto.gov.ph/ords/f?p=ELEARNING:100:0::::P100_TOPICS_FK:AC22D247BD6085DDE0530D28780AB018)
   was accessible as an additional comparison source. A targeted LTFRB search
   did not yield a directly reviewed LTFRB schedule in this initial pass.

Detailed review should record issuing body, instrument, clause/page, URL,
publication/effectivity dates where established, access date, actual wording,
amendments checked, and remaining uncertainty. Official corroboration and Manila
applicability are separate fields. Do not resolve conflicting sources by choosing
the newest-looking web page or the lowest/first listed amount.

## Planned extraction and normalization

1. Fingerprint the supplied PDF and preserve a page-by-page source register. Give
   each occurrence an ID such as `SRC-P1-A`, including part, printed/PDF page,
   item number, original heading, full wording, fine text and ancillary penalties.
2. Tag monetary structure with one or more of: fixed, offense-dependent,
   vehicle-dependent, calculated, range/cap, missing, conflicting. A dash means
   unspecified, not zero. Keep currency and units explicit.
3. Group potential duplicates by conduct, liable party, vehicle class, offense
   tier and authority. Preserve all source links and document merge/split reasons.
4. Verify exact amounts and applicability against official LTO/LTFRB instruments
   and relevant Manila/MMDA sources where practical. Label unavailable or
   inconclusive evidence as unverified; do not convert it into a verified claim.
5. Propose only unambiguous, applicable fixed-amount definitions for the initial
   dataset. Hold variable schedules, ranges/caps, formulas, missing/conflicting
   rates, generic catch-alls, uncertain jurisdiction and administrative/court
   matters. First-offense or vehicle-specific records require a separately
   reviewed explicit context; no automatic selection of the first/minimum amount.
6. Summarize approved wording without changing meaning or dropping essential
   conditions. Keep full evidence outside SQL. If the definition cannot be clear
   within the field limits, hold it instead of truncating it.
7. Assign stable uppercase project codes such as `MTMO-REF-0001` after deduplication.
   These are project identifiers, never official government codes. Keep official
   source identifiers in separate manifest fields. Do not reuse codes or renumber
   previously approved records; check collisions against all active/inactive rows.
8. Validate every proposed field and reconcile all source occurrences to a
   proposed record, duplicate mapping, exclusion, or unresolved review item.

## Schema and category check

Source/service inspection and read-only live ManilaTMO metadata agree:

| Field | Existing contract | Review rule |
|---|---|---|
| ViolationCode | VARCHAR(20), required, unique | Uppercase printable ASCII; proposed 13-character MTMO-REF-0001 pattern; case-insensitive conflict check |
| ViolationName | NVARCHAR(150), required | Concise, distinguish context; check UTF-16 storage length |
| ViolationDescription | NVARCHAR(500), required | Clear conduct/context and short provenance note; no silent truncation |
| Category | NVARCHAR(60), required | Use existing project choices where appropriate |
| FineAmount | DECIMAL(12,2), required, nonnegative | Exact PHP decimal, maximum 9,999,999,999.99; no rounding or unknown-as-zero |
| ViolationID / timestamps / IsActive | Existing identity/defaults | Preserve schema; proposed inserts would use normal defaults after authorization |

Existing choices are Licensing and Permits; Traffic Signs and Signals; Driving
Behavior; Vehicle Condition; Parking and Road Use. These are project categories.
If none fits reasonably, hold the entry; do not invent a category or new table.
Although SQL/service validation permits zero, that is not permission to encode
unknown amounts as zero. Unresolved proposed amounts remain blank in the review
manifest and cannot enter the import subset.

Live inspection found only DEMO-V01/02/03, with explicitly fictional PHP
100.00/250.00/500.00 amounts and the Fictional sample category. Two existing
TicketViolations snapshots remain PHP 100.00 and 250.00. Preserve these exact
definitions, IDs, category and historical references; they are not regulatory data.

## Review deliverables and acceptance gate

The proposed-record manifest will include project code, proposed name/description,
category, exact fine (or blank for held records), fine type, source occurrence IDs,
all source pages/sections, liable party/context, official evidence, currency and
applicability status, duplicate group, field lengths, collision result, review
status and inclusion/exclusion reason. Keep raw and normalized values distinct.

Statuses: proposed for owner review; hold - unverified/conflicting; excluded -
outside scope; duplicate of another candidate. Owner approval is recorded separately.
Supply non-executable review files and a readable report; no SQL generator yet.

Report source count, deduplicated candidate count, proposed import count, exclusions
by reason, unresolved count and preserved demo count. **The import count is not
yet determined; zero rows are approved or import-ready in this planning pass.**
115 source entries must not be advertised as 115 unique or importable records.

Stop here for the owner's approval to proceed with the detailed manifest. Then
stop again for approval of the actual dataset before any P3.5-B work. Separate
application-database execution approval remains mandatory, followed by the
scratch/rerun/constraint/UI/history/regression checks in the owner's P3.5-B request.
No P4 work follows automatically. See P3_5_VERIFICATION.md for actual initial checks.

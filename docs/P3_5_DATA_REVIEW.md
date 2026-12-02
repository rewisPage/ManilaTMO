# P3.5-A data review

Current continuation: the [approved expansion](P3_5_EXPANSION_REVIEW.md) resolved
39 held subjects into 47 additional records on 2 December. Current totals are
52 active references, three inactive demos, 19 held candidates and 34 exclusions.
The initial review counts and evidence below are retained historically.

1 December 2026 (Asia/Manila). Review version P3.5-A-v1.

**Subsequent approval:** the owner approved the five exact records. The review
below preserves the rationale presented for that decision. See the
[approved snapshot](p3-5-review/approved-dataset.json) and current
[P3.5-B verification](P3_5_VERIFICATION.md). Application execution was separately
approved and completed on 2 December 2026. Statements below about pending approval
describe the original review boundary, not the current execution status.

The owner approved preparation of this review and permits national LTO references
with clear labels. That permission does not approve the resulting dataset or SQL
execution. The [manifest](P3_5_REVIEW_MANIFEST.md) contains the five exact proposed
records, including descriptions, categories, fines and project-defined codes.
These are official published national reference amounts for coursework, not
certified current legal advice or Manila ordinance rates. No database, application
source, executable migration, schema or CRUD changes were made by this review.

## Extraction and reconciliation

All 12 pages of the supplied fines PDF and both case-study pages were visually
inspected alongside text extraction. The case study supplies course requirements,
not a fine schedule. Original source cells, amounts, penalty text and all page text
are retained in [source-register.json](p3-5-review/source-register.json).

| PDF part | Source occurrences | Pages |
|---|---:|---|
| 1: driving | 11 | 1-2 |
| 2: registration/operation | 8 | 3-4 |
| 3: dimensions/load | 3 | 4 |
| 4: franchise | 25 | 5-7 |
| 5: additional summaries | 17 | 8-9 |
| 6: enumerated other conduct | 51 | 11-12 |
| Total | 115 | All 12 pages reviewed |

Page 10 and Part 5 sections 5.3-5.4 contain ancillary late-payment/demerit
information, not additional offense records. They remain in the source register.
Eighteen repeated-subject occurrences reduce 115 occurrences to **97 canonical
review candidates**: 15 franchise restatements in Part 6, plus invalid-license,
unregistered-vehicle and DUI restatements. This is not a claim of 97 legally
distinct offenses. Related subsets and liability differences remain separate and
are cross-linked in [duplicate-crosswalk.json](p3-5-review/duplicate-crosswalk.json).

## Proposed initial subset

| Project code | National reference subject | PHP | PDF source |
|---|---|---:|---|
| MTMO-REF-0001 | Driving without a valid license | 3,000.00 | Part 1 A, p1; conflicting Part 5 5.1.1, p8 retained |
| MTMO-REF-0002 | PUV passenger seatbelt/signage duty, driver portion | 3,000.00 | Part 1 G.2, p2 |
| MTMO-REF-0003 | Failure to carry license/registration documents | 1,000.00 | Part 1 I, p2 |
| MTMO-REF-0004 | Load beyond vehicle width without a permit | 1,000.00 | Part 3 A, p4 |
| MTMO-REF-0005 | Passenger bus/truck cargo above 160 kg, driver portion | 1,000.00 | Part 3 C, p4 |

These five codes are project identifiers, not government codes. Every proposed
name starts with `LTO reference -`; every description labels national coursework
use and disclaims a Manila ordinance rate. The exact values to approve are in the
manifest, not the shortened table above. The driver-only scope excludes separate
operator/conductor charges. Document-carrying wording recognizes accepted
electronic credentials. No automatic assessment of license validity, dimensions,
cargo, offense history, additional penalties or individual-document charges is added.

## Held and excluded candidates

**58 held + 34 excluded = 92 candidates outside this initial import.** All have a
null proposed record; source amounts remain evidence and are not import values.
No unknown amount is represented as zero. No generic fine is inherited.

| Primary reason | Count | Treatment |
|---|---:|---|
| H-MISSING | 36 | Part 6 gives no individual fine; do not automatically apply the generic PHP 1,000 |
| H-SCHEDULE | 6 | Offense tiers or ceilings need explicit reviewed treatment |
| H-CONFLICT | 6 | Conflicting rules/amounts or unsupported thresholds |
| H-LIABILITY | 5 | Driver, owner or operator responsibility unresolved |
| H-UNVERIFIED | 3 | Uncorroborated speed-band summaries |
| H-AMOUNT | 2 | DUI outcome-dependent ranges and calculated MVUC fine |
| X-FRANCHISE | 25 | Operator/CPC/franchise matters outside initial driver subset |
| X-GENERIC | 3 | Catch-all groups cannot supply itemized definitions |
| X-ADMIN | 2 | Administrative registration/fraud/surcharge matters |
| X-COURT | 2 | Court-conviction-dependent crimes |
| X-TOLL | 2 | Toll/RFID and expressway scope |

Every candidate has an individual explanation in the manifest and
[exclusion register](p3-5-review/exclusions.json). Fixed, offense-dependent,
vehicle-dependent, calculated, range/cap, missing and conflicting-source tags may
coexist. Categories are proposed only where an approved project category fits;
unmatched franchise/generic subjects are explicitly marked rather than forced.

## Official-source comparison and limits

Full provenance, retrieval status, clauses, dates and cached-source hashes are in
[evidence-register.json](p3-5-review/evidence-register.json). Access date is
1 December 2026; access does not establish legal effectivity on that date.

- Directly retrieved official LTO LTMS pages corroborate the five fixed amounts:
  [driving A, G.2 and I](https://portal.lto.gov.ph/ords/f?p=ELEARNING:100:0::::P100_TOPICS_FK:AC22D247BD5D85DDE0530D28780AB018)
  and [load A and C](https://portal.lto.gov.ph/ords/f?p=ELEARNING:100:0::::P100_TOPICS_FK:AC22D247BD6385DDE0530D28780AB018).
  Their publication/effectivity dates are not stated. For invalid licensing, the
  official fixed amount is selected and the conflicting unofficial escalation is
  rejected explicitly. Other license subcases remain held.
- [Registration reference](https://portal.lto.gov.ph/ords/f?p=ELEARNING:100:0::::P100_TOPICS_FK:AC22D247BD6085DDE0530D28780AB018)
  and [franchise reference](https://portal.lto.gov.ph/ords/f?p=ELEARNING:100:0::::P100_TOPICS_FK:AC22D247BD6685DDE0530D28780AB018)
  were also retrieved and compared. The latter includes operator/CPC context and
  closing provisions not fully represented in the compilation. It is evidence
  about national franchise rules, not proof of Manila driver enforcement authority.
- [RA 10930, section 4 / section 23-B(b)](https://elibrary.judiciary.gov.ph/thebookshelf/showdocs/2/78456)
  specifies PHP 20,000 for applicant falsification. The older PHP 3,000 application
  entry is held, even though the older LTMS page repeats it.
- [RA 10586 IRR, Rule VI](https://elibrary.judiciary.gov.ph/thebookshelf/showdocs/10/63134)
  uses DUI outcome-dependent ranges; the compilation's simplified conviction tiers
  cannot become a single fixed amount.
- [LTO MC AVT-2015-1930, clauses 4 and 7](https://elibrary.judiciary.gov.ph/thebookshelf/showdocs/10/70893)
  distinguishes owner and driver amounts in its four-wheel context. This prevents
  silently assigning the unregistered-vehicle owner's PHP 10,000 to a driver.
- [RA 10913, section 8](https://elibrary.judiciary.gov.ph/thebookshelf/showdocs/2/70326)
  and [RA 10666, sections 4-6](https://elibrary.judiciary.gov.ph/thebookshelf/showdocs/2/63318)
  show omitted conditions, exceptions or tiers in distracted-driving and child
  motorcycle-passenger summaries. No first-offense default is selected.
- Indexed evidence from the [Senate-hosted RA 12209 publication](https://ldr.senate.gov.ph/sites/default/files/2025-08/ra12209_mb_20250514_page13.pdf#page=1)
  indicates 72-hour lost-plate reporting and a fine ceiling of PHP 5,000, conflicting
  with the compilation's 24-hour/PHP 20,000-50,000 summary. Full retrieval was
  blocked by HTTP 403; this remains provisional conflict evidence, not an approved
  PHP 5,000 charge. A ceiling is not a fixed fine.
- Indexed [LTO electronic-license guidance](https://www.lto.gov.ph/wp-content/uploads/2023/08/MC_HAV-2023-2410.pdf)
  informs the electronic-credential caveat only; it is not the source of the fine.
  Full-document verification is not claimed.

The primary JAO PDF and newer LTO fines PDF could not be retrieved (403); the MMDA
schedule was inaccessible. A complete search for amendments and confirmed Manila
adoption was not established. The supplied compilation is not itself authoritative.
The reckless-driving registration wording also appears in official LTMS material;
it is a context issue, not a proven extraction error. Nonmonetary sanctions,
confiscation, disqualification, suspension and demerits are preserved as source
text but are not implemented as an adjudication engine.

## Schema and existing-data fit

Read-only deployed inspection found ten tables and the existing nine-column
Violations structure. Limits are code varchar(20), name nvarchar(150), description
nvarchar(500), category nvarchar(60), fine decimal(12,2). The proposed maxima are
13, 66, 433 and 21 UTF-16 units respectively. Codes are ASCII and unique under the
existing case-insensitive collation. Amounts use PHP with two decimal places;
positive proposed amounts fit the database and service limits.

The three existing DEMO-V01/V02/V03 definitions are explicitly fictional
coursework values (PHP 100, 250 and 500); the two stored historical fine snapshots
are PHP 100 and 250. They are not regulatory evidence and will not be overwritten.
No proposed code conflicts with those existing definitions. Identity, timestamps
and IsActive are not redefined in this review. Their insertion behavior is a
P3.5-B script concern after approval. Actual validation and regression results are
in [P3_5_VERIFICATION.md](P3_5_VERIFICATION.md).

## Approval and continuation

Approve the five exact records in the version 1 manifest before P3.5-B preparation,
non-destructive scripts and scratch testing. A separate approval is required before
any ManilaTMO application-database execution. Import/UI verification, snapshot
preservation after import and relevant rollback SQL tests have not occurred.
Commit/push remain unapproved. P4 must not begin automatically.

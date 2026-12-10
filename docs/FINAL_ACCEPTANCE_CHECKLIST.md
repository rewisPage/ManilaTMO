# Final acceptance checklist

P7-D, 9 December 2026 (Asia/Manila).

The [course PDF](Case_Study_7.pdf) is authoritative. The original
[planning baseline](System_Planning_Analysis.md) supplies the approved adaptations
and AT identifiers. [P7-D verification](P7_D_VERIFICATION.md) supplies current run
results; [P7 verification](P7_VERIFICATION.md) consolidates prior evidence.

## Evidence rules

**Current automated** means the exact named suite passed in the P7-D run. Service
and UI modes use fictional in-memory providers unless explicitly marked read-only
SQL. Passing them does not claim a new committed database write or private login.
**Historical SQL** refers to the cited earlier, separately authorized execution.
**Owner-reported** is a manual result supplied by the owner, not independent agent
observation. **Pending** means unperformed or unreported, never an assumed pass.

The completed P6 final manual checklist is owner-accepted as recorded at the top
of [P6 verification](P6_VERIFICATION.md). This does not automatically accept the
later P7 executable or later Designer edits. Final P7 manual status is below.

## Required modules and searches

| Course requirement [CS] | Implementation and current automated route | Manual P7 step |
| --- | --- | --- |
| Driver profile and license/last-name/age searches | DriversForm; `drivers`, `drivers-ui`, populated `drivers-ui-sql`; DOB-derived Manila-date age | Search each criterion; inspect headers and actual cells |
| Vehicle fields, plate and owner-license searches | VehiclesForm; `vehicles`, `vehicles-ui`, populated `vehicles-ui-sql` | Resolve owner separately from ticket driver |
| Violation ID/name/description/fine | ViolationsForm; `violations`, `violations-ui`, `catalog`, `catalog-expansion`; report integration | Inspect current and inactive definitions without saving |
| Personnel fields, Personnel ID/last-name searches | PersonnelDirectoryForm/MyProfileForm; `personnel`, `personnel-ui`; R-06 integration | Search both criteria; inspect profile without saving |
| Driver violations and charged-ID/location/date searches | TicketsForm/details; `ticket-read`, `ticket-read-ui`, `ticket-read-readonly-sql` | Use each criterion and added TicketNumber search; inspect charges/photos |
| C# and MS SQL | net8.0-windows application, local SQL repositories, build and connection checks | Run packaged EXE under intended Windows user |

The five required modules coexist with approved login, enforcer management,
multi-charge tickets, Manila-only incident locations, photos and PDF export.
Those adaptations are not additional mandates of the course PDF.

## All ten required reports

Every row uses `reports-integration-readonly-sql` for independent SQL expectations,
every grid page/cell, preview and complete ordered PDF values. `reports`,
`reports-ui`, `reports-pdf`, `reports-pdf-ui` and read-only SQL variants add filters,
empty/large results, cancellation and file handling. Package verification repeats
integration against deployed production bytes. Current matrix paths/counts/timings
are recorded in the P7-D receipt; counts are observations, not fixed seed assumptions.

| ID | Required list | Acceptance detail |
| --- | --- | --- |
| R-01 | Drivers by Age | Correct calculated age/reference date and ordering |
| R-02 | City or Municipality | Distinct residential cities; disclosed D-07 interpretation |
| R-03 | Drivers by Gender | Stored gender grouping/filter and correct driver identities |
| R-04 | Vehicles by Color | One row per vehicle with correct owner/color |
| R-05 | Vehicles by Make | One row per vehicle with correct make |
| R-06 | Agency Personnel by Last Name | Correct surname ordering; no credential columns |
| R-07 | Violations by Name | Current definitions; complete multi-page result |
| R-08 | Violations by Fine Amount | Current catalog decimal amounts and order |
| R-09 | Driver Violations by Date | One row per charge; recorded name/fine; incident date |
| R-10 | Driver Violations by Location | One row per charge; Manila incident location |

R-09/R-10 exclude soft-deleted tickets and retain historical references. Display
pages are 50 rows; a PDF contains the complete applied result, not just that page.
Pending filter changes must be applied before export. Do not compare a catalog
amount with a historical charge as if they must always be equal.

## AT-01 through AT-24

The automated routes below describe coverage, not blanket certification of every
live scenario. Their actual P7-D outcomes are in the verification receipt.

| ID | Scenario and expected result | Evidence route / live boundary |
| --- | --- | --- |
| AT-01 | Valid predefined login opens an identified session | `auth`, `ui`; historical P2 private login; packaged private login owner-accepted 9 December |
| AT-02 | Wrong password creates no session | `auth`, `ui`; owner private entry for manual exercise |
| AT-03 | Unavailable SQL gives safe Retry/Exit | startup/connection and package failure/Retry probes; actual service stop not performed |
| AT-04 | Valid driver saves once | `drivers`, `drivers-ui`; historical P3-A SQL; new live registration gated |
| AT-05 | Duplicate license rejected | historical P3-A SQL constraint/service evidence; no duplicate insert in this run |
| AT-06 | Exact age search uses DOB correctly | `drivers`, `drivers-ui`, `drivers-ui-sql`, R-01 |
| AT-07 | Nonexistent vehicle owner rejected | vehicle validation and historical P3-B SQL; no new registration here |
| AT-08 | Owner-license search finds correct vehicles | `vehicles`, `vehicles-ui`, populated SQL grid |
| AT-09 | Duplicate enforcer badge rejected | historical P3-D SQL and current enforcer UI/service error handling |
| AT-10 | Violating driver can differ from registered owner | ticket synthetic/read-only suites; historical P4 SQL; live write gated |
| AT-11 | Two charges and total equal recorded snapshots | ticket validation/UI/read-only detail and R-09/R-10; historical P4 committed/rollback evidence |
| AT-12 | No-charge ticket rejected | `tickets`, `tickets-ui`, hardening; no SQL write needed |
| AT-13 | Non-Manila incident rejected | historical ticket SQL plus current service/UI/read-only eligibility checks |
| AT-14 | TicketNumber remains unique after soft deletion | historical P4/P5 SQL; current service/UI rejection paths; live fixture gated |
| AT-15 | Catalog edit does not change old recorded fine | historical P6/P7-A rollback reports; current ticket update/report snapshot fixtures; no live catalog edit |
| AT-16 | Saved TicketNumber cannot be edited | `ticket-update`, `ticket-update-ui`, read-only update checks; details display |
| AT-17 | Wrong delete password leaves ticket intact | `ticket-delete`, `ticket-delete-ui`; historical P5/P7-A SQL |
| AT-18 | Correct delete password soft-deletes, hides, retains history | historical P5 durable and P7-A rollback; current synthetic deletion/report checks; live fixture gated |
| AT-19 | Inactive linked masters retain readable history | historical P3/P4/P6 SQL; current read-only ticket/report evidence where data supplies it |
| AT-20 | All ten PDF exports match complete applied results | current SQL/grid/preview/PDF integration and package integration; P7 owner accepted report previews/PDF saving generally; specific all-ten manual enumeration not supplied |
| AT-21 | Cancel/unsupported image preserves prior draft | `photos`, `photos-ui`, ticket update UI; isolated synthetic files |
| AT-22 | SQL write failure leaves no partial header/charges | historical P4/P7-A rollback/timeout tests; current synthetic failure paths; no SQL mutation suite rerun |
| AT-23 | Personnel searches work without account creation UI | `personnel`, `personnel-ui`, navigation; read-only manual search |
| AT-24 | Restart retains tickets and photo links | current finalized-photo/read-only and package checks; historical durable P4/P5; P7 owner accepted stored photos and logout/restart 9 December |

Historical receipts: [P2](P2_VERIFICATION.md), [P3-A](P3_A_VERIFICATION.md),
[P3-B](P3_B_VERIFICATION.md), [P3-D](P3_D_VERIFICATION.md),
[P4](P4_VERIFICATION.md), [P5](P5_VERIFICATION.md), [P6](P6_VERIFICATION.md),
[P7-A](P7_A_VERIFICATION.md). Prior mutation permission does not carry forward.

## Manual acceptance register

| Item | Status at preparation | Evidence needed |
| --- | --- | --- |
| Published P7-C EXE: private login, navigation/searches | Owner-reported pass, 9 December | Owner answered "Completed all listed checks successfully" to the P7-D acceptance question; no per-search enumeration supplied |
| Published P7-C EXE: stored photos, report previews/PDF saving, logout/restart | Owner-reported pass, 9 December | Same confirmation; no separate all-ten manual enumeration, filenames or timing supplied |
| Owner-assisted isolated core create/edit/delete rehearsal | Completed 10 December in `ManilaTMO_P4A_CommitVerification`; screenshots plus SELECT-only inspection | Exactly 17 additions, three tickets/six charges, original rows preserved across three databases. Ten-report live previews/PDF export and fresh full photo-tree hash check remain unverified; see P7-D receipt |
| Current owner Form layout/Designer round trip | Not newly performed | Actual IDE save/close/reopen if performed, followed by full gate |
| Clean Windows machine | Unavailable per P7-C owner response | Record any later actual environment; never substitute local bundled-runtime check |
| Physical printing and other DPI settings | Unverified | Specific device/scaling and observed result if performed |
| Backup/restore execution | Documented only | Separate operation approval and actual receipts |

No P7 acceptance statement should erase these distinctions. Record any owner
updates with their date and exact extent in P7_D_VERIFICATION.md and this register.

# P6-A approved implementation plan

6 December 2026 (Asia/Manila). Source: the owner's uploaded four-subphase P6
brief and the detailed plan presented in this chat. The owner stated:
"I approve implementing the P6-A plan." The separate approval response was
"Approve branch and rollback tests". This authorizes P6-A only, the branch
below, and new-fixture rollback-only scratch tests. No publication or P6-B.

## Requirements and boundaries

The professor's Case_Study_7.pdf is authoritative for the ten summary lists
**[CS]**. Authentication and PDF export are project adaptations **[AG]**.
System_Planning_Analysis.md section 2.3 and D-07 govern the approved residential
municipality interpretation. Filters, models and transaction details here are
**[DES]**. Dashboards, payments, account administration, activity history and
P7 remain **[DEF]**. Original source/planning documents are preserved.

P6-A supplies typed, authenticated query results. ReportsForm, Main navigation,
Designer changes, PDF packages/export and later-phase UI are excluded.
No persistent tables, schema, indexes, stored procedures or DB setting changes.

## Report contract

| ID / exact title | Row meaning and source | Visible columns | Ascending SQL sort | Optional filters |
|---|---|---|---|---|
| R-01 List of Drivers by Age | One driver; Drivers + LicenseTypes | License Number, Driver Name, License/Permit Type, DOB, Age, Status | Calculated age, last name, first name, DriverID | Status, exact age |
| R-02 List of City or Municipality | Distinct qualifying driver residential municipality; Drivers -> GeographicLocations | City/Municipality, Province, Region, City PSGC Code | City name, region, province, city code | Driver status |
| R-03 List of Drivers by Gender | One driver; Drivers | Gender, License Number, Driver Name, Status | Gender, last name, first name, DriverID | Status, exact stored gender |
| R-04 List of Vehicles by Color | One vehicle; Vehicles -> owner Drivers by OwnerLicenseNumber | Color, Plate, Type, Make, Registered Owner License, Registered Owner Name, Vehicle Status | Color, plate, VehicleID | Vehicle status, exact color |
| R-05 List of Vehicles by Make | One vehicle, same owner relationship | Make, Plate, Type, Color, Registered Owner License, Registered Owner Name, Vehicle Status | Make, plate, VehicleID | Vehicle status, exact make |
| R-06 List of Agency Personnel by Last Name | One AgencyPersonnel row | Personnel Number, Last Name, First Name, Middle Name, Suffix, Status | Last name, first name, personnel number, PersonnelID | Status, literal surname contains |
| R-07 List of Violations by Name | One current catalog definition | Violation ID, Code, Name, Description, Category, Current Fine, Status | Name, code, ViolationID | Status, literal code/name contains, exact category |
| R-08 List of Violations by Fine Amount | One current catalog definition | Current Fine, Violation ID, Code, Name, Description, Category, Status | Decimal fine, name, code, ViolationID | Status, inclusive min/max fine, category |
| R-09 List of Driver Violations by Date | One TicketViolations charge joined to Tickets and related identities/location | Incident Date/Time, Ticket Number, Charged Violation ID, Recorded Name, Recorded Fine, Manila Barangay, Street/Road/Landmark, Driver License, Driver Name, Vehicle Plate, Encoding Personnel Number/Name | Incident date/time, TicketID, TicketViolationID | Inclusive incident-date range |
| R-10 List of Driver Violations by Location | Same charge-level rows as R-09 | R-09 fields with Barangay and Street first | Barangay name/code, street, incident date/time, TicketID, TicketViolationID | Manila barangay, literal street contains, date range |

R-01 through R-05 and R-07/R-08 default Active; All and Inactive are explicit.
R-06 defaults All, matching the existing personnel directory. R-02 describes
the driver status used to derive its municipalities; no optional driver count.
An inactive owner does not hide an active vehicle. Lookups retain stored gender,
color, make and category values, without binary gender restrictions.

R-09/R-10 always exclude Tickets.IsDeleted=1. No IsActive predicate is applied
to historical driver/vehicle/encoder/catalog references. Read name/fine from
TicketViolations.ViolationNameAtRecording/FineAmountAtRecording. Do not aggregate
charges, use P5 ticket paging, recalculate old charges, substitute current
catalog text, or use driver residence as the incident location. Original
encoder comes from EncodedByPersonnelID. Charged ViolationID is distinct from
ViolationCode and TicketID. Unneeded catalog/enforcer joins are omitted.

The schema snapshots charge name/fine only. Linked person names, plates and
geography labels remain current master values, not historical identity snapshots.
Imported coursework catalog fines are not asserted to be authoritative Manila
ordinance penalties.

## Dates and geography

Capture one UTC+08:00 reference timestamp per load through an injectable clock.
Use its date for all driver ages; the result remains fixed past midnight.
Reuse the existing month/day age comparison: February 29 birthdays advance on
March 1 in non-leap years. No stored Age column or independent editable age.

Incident-date endpoints are optional inclusive calendar dates, translated to
>= start and < next midnight. DateOnly.MaxValue has no upper SQL predicate,
avoiding overflow; datetime2 cannot contain any later date. Reject reversed
ranges. Preserve stored Manila wall-clock incident times without host conversion.

R-02 begins with actual qualifying drivers, joins each single geography FK,
then groups municipality codes/context without barangay. Preserve nullable
province; distinguish same-named municipalities by region/province/code.
R-10 validates the supplied geography ID belongs to city code 1380600000.

## Components and snapshot

- Models/ReportModels.cs: identifiers, filter/result types and seven immutable
  row shapes (shared by report pairs where appropriate).
- Models/ReportDefinition.cs: exact titles, row/column types, ordered columns,
  formats, allowed filters and fixed sort descriptions.
- Models/ReportSnapshot.cs: defensively copied typed rows, definition, applied
  filters/descriptions, reference/load timestamps, full result count.
- Data/IReportRepository.cs and SqlReportRepository.cs: parameterized SELECTs,
  actor guards, fixed sorts, typed readers and protected lookup loading.
- Services/IReportService.cs and ReportService.cs: normalization, validation,
  captured-session identity, cancellation, safe failure results and snapshot creation.

Use the existing connection provider and exception logger. SQL values are bound
with explicit types, sizes and decimal precision/scale. Sort fragments come only
from report IDs. Reject obsolete filters rather than silently ignoring them.
SQL money remains decimal; identifiers remain strings; dates remain typed.

Fully materialize a complete filtered dataset in one short SELECT-only
serializable transaction, after current account/personnel eligibility checks.
Snapshot isolation is disabled on the deployed DB; do not enable it.
No per-ticket query loop, server pagination, arbitrary 50-row cap or export query.
Count is the returned row count. Five-second SQL command timeouts and cancellation
bound ordinary failures; report results are never partial successes.

Future grid and PDF use this same immutable snapshot, column order and formatting.
Pending controls must not relabel old data. Any later interactive sort/presentation
paging must preserve complete export semantics. R-09/R-10 remain one row per charge.
Benchmark the approximately three-second load target rather than guaranteeing it.
Serializable blocking and memory use for very large results remain limitations.

## Verification and preservation

Add ReportTests.cs and ReportSqlTests.cs; extend smoke dispatch and the existing
all-module gate with --reports and --reports-readonly-sql. Run a fresh baseline
and final full gate with -IncludeReadOnlySql. Keep every earlier module entry.

Verify each report's actual fields, ordering, filters, status and row count
against independent source inventories/expected values. Include birthdays/year
boundaries/leap days, duplicate residential municipalities, same-named places,
free-text genders, repeated color/make/name/fine values, decimal bounds, nullable
text, identifier zeros, empty results, deterministic order and column CLR types.
Two- and three-charge tickets, inactive historical references, changed catalog
values, deleted tickets, original encoder, incident versus encoding dates,
literal wildcard input and complete larger results receive dedicated scenarios.
Session loss/replacement, cancellation, safe SQL failure and recovery are tested.

Approved SQL-writing mode: --reports-sql --allow-scratch-writes. Connect only to
the existing ManilaTMO_P1A_Verification target for mutation. Create new fictional
fixtures in a harness-owned transaction; change only their rows; always roll back.
Fingerprint all original application/scratch values before/after and original
scratch key ranges before rollback. Identity counters may advance; never reseed.
No durable P4/P5 package reruns, setup/imports, existing data cleanup or photo writes.

## Git, documents and stop

Verified local/live P5 tip: 35b376ff1abc12d14df698d9affca62b2d5ec31a.
Approved branch: codex/p6-a-report-services. main remains de5066b; no merge.
Preserve every existing form, resource, source image and unrelated owner edit.

Update status/changelog/handoff and P6_A_VERIFICATION after actual execution;
record the owner's seven completed P5 manual checks as owner-reported only.
Request review of the output datasets. Commit/push require separate approval.
Stop before P6-B, P6-C, P6-D and P7.

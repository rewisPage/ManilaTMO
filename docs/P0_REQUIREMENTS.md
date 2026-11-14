# Requirements confirmed before P0 implementation

Reviewed on 13 November 2026. Source priority: `Case_Study_7.pdf` (both pages) for
explicit course requirements, then `System_Planning_Analysis.md` for approved
adaptations, then `CODEX_START_HERE.md` for phase instructions. Original files
remain unchanged. This checklist describes future system requirements, not
features implemented in P0.

| Required module | Required data | Mandatory search fields |
|---|---|---|
| Drivers | License; first/middle/last names; complete address; DOB; age; gender; mobile/landline/email; civil status | License number, last name, age |
| Vehicle Registration | Plate, type, color, make, owner's license number | Plate number, owner license number |
| Violations | Violation ID, name, description, fine amount | None specified by PDF |
| Agency Personnel | Personnel ID; first/middle/last names; complete address; mobile/landline/email | Personnel ID, last name |
| Driver Violations | Violation ID/name; date/location; personnel ID/name; plate; driver license/name; fine | Charged Violation ID, location, date of violation |

All complete addresses retain house number, street, municipality, city/province
and ZIP from the case study. Age is calculated from DOB under the approved plan.

| Report | Required summary list |
|---|---|
| R-01 | List of Drivers by Age |
| R-02 | List of City or Municipality |
| R-03 | List of Drivers by Gender |
| R-04 | List of Vehicles by Color |
| R-05 | List of Vehicles by Make |
| R-06 | List of Agency Personnel by Last Name |
| R-07 | List of Violations by Name |
| R-08 | List of Violations by Fine Amount |
| R-09 | List of Driver Violations by Date |
| R-10 | List of Driver Violations by Location |

Approved interpretation: R-02 lists distinct cities/municipalities from driver
residence addresses. R-09/R-10 have one row per charged violation and preserve
historical fine/name snapshots. Reports later display in DataGridViews and export
the displayed results to PDF.

Approved additions include multiple predefined personnel accounts on one local
interactive session; traffic enforcers distinct from personnel and without logins;
manual, immutable ticket numbers unique even after soft deletion; multiple charges;
one optional photo; confiscated/towed/impounded flags; Manila-only incident
locations; nationwide residences; offline PSGC reference data; and ticket-number
search in addition to charged Violation ID search. No payments, account creation,
RBAC, owner history, remote sync, runtime PSGC API or automatic backup.

The PDF specifies a 12-numeric-character license. The plan explicitly deviates to
`A00-00-000000` for regular licenses. This must be disclosed to the professor;
Student/Conductor identifier rules still need confirmation before their later
validation implementation. No license validation is implemented in P0. Sample
violation catalogs/fines in future phases must be labeled fictional unless an
authoritative schedule is supplied.

P0 implements only the .NET 8 WinForms skeleton, folder separation, configurable
local SQL connection check with Retry/Exit, technical logging and run/verification
instructions. P1 schema, CRUD, authentication, ticket entry, all report code,
dashboard and detailed Activity Log are excluded. P1 awaits owner approval.

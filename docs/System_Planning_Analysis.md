# MANILA-TMO DRIVER VIOLATIONS MANAGEMENT SYSTEM
## System Planning and Analysis — Version 1.0

**Project type:** Event-Driven Programming coursework / desktop information system  
**Implementation target:** C# Windows Forms, .NET 8, Microsoft SQL Server, SSMS  
**Deployment:** One Windows computer; database and application installed locally  
**Document status:** Agreed planning baseline, **not** proof of completed implementation  
**Prepared:** 12 November 2026  
**Primary source:** *Case Study #7: Driver Violations Management System*, 2-page professor-provided PDF.

> **How to read this document:** **[CS]** means explicitly required by the professor's PDF; **[AG]** means agreed by the project owner during the planning discussion; **[DES]** means an engineering proposal for implementation; **[DEF]** means deferred or excluded. Avoid representing [AG]/[DES] features as if they are mandates of the original case study.

---

# 0. Source requirements and design decisions

## 0.1 Direct case-study requirements [CS]

The PDF describes a **scaled-down** Manila-TMO system for storing driver information, maintaining agency personnel information, recording traffic violations, searching, and issuing summary lists. It explicitly calls for **C# and MS SQL**.

**Five functional modules:**

1. **Drivers:** driver license number; first, middle, and last name; complete address (house number, street, municipality, city/province, ZIP); date of birth; age; gender; mobile, landline, email; civil status. The PDF describes the license as “12 numeric character.”
2. **Vehicle Registration:** plate number, vehicle type, color, make, **Owner License No.**
3. **Violations:** Violation ID No., name, description, fine amount.
4. **Agency Personnel:** Personnel ID No.; first, middle, last name; full address; mobile, landline, email.
5. **Driver Violations:** violation ID and name, date, location, Agency Personnel ID and name, plate number, driver's license number and driver name, fine amount.

**Ten mandatory summary lists:** Drivers by Age; City or Municipality; Drivers by Gender; Vehicles by Color; Vehicles by Make; Agency Personnel by Last Name; Violations by Name; Violations by Fine Amount; Driver Violations by Date; Driver Violations by Location.

**Mandatory searches:** Drivers by license number, last name, age; Vehicles by plate number, owner license number; Agency Personnel by Personnel ID, last name; Driver Violations by violation ID, location, date.

The PDF does **not** prescribe actual SQL table count, UI layouts, authentication, tickets, images, enforcers, PSGC, payment handling, PDF export, dashboards, account creation, or audit logs.

## 0.2 Agreed project adaptations [AG]

- Physical paper tickets are issued by an enforcer **outside** this application, then entered by Agency Personnel.
- **One ticket can include multiple charged violations**; ticket number is manually entered and must be unique.
- Agency Personnel can maintain Drivers, Vehicles, Traffic Enforcers, and predefined Violations; **personnel records and accounts are pre-seeded**, without an in-app account-creation screen.
- Multiple predefined Agency Personnel users may log in, but the application operates on **one computer / one interactive session**. No RBAC or Administrator screen.
- Enforcers are separate people from Agency Personnel, managed through their own CRUD directory.
- Ticket includes driver, vehicle, enforcer, incident date/time, place, three flags (plate confiscated, towed, impounded), optional single photo, and charges.
- Ticket number is immutable after save. To correct an incorrectly entered number, require password re-verification, soft-delete the mistaken record, and create a new ticket; **do not reuse the deleted ticket number**.
- Historical charged fines are kept even if the Violations catalog's current amount changes.
- Driver and personnel home addresses may be nationwide. **Violation locations must be inside the City of Manila.**
- Required search criteria are preserved; ticket-number search is added.
- All ten reports appear in a DataGridView and can be exported to PDF.
- Application-level validation, SQL constraints, SQL transactions, graceful exception handling, and local technical error logs are important.
- Preloaded PSGC geographic reference data, rather than a runtime API dependency; SQL database managed in SSMS.
- Ticket photographs are copied to an application-managed local folder; SQL stores a **relative path**.
- Database backups are a manual procedure in SSMS; photograph folder needs separate backup.
- Dashboard and detailed Activity Log come **after** core requirements.

## 0.3 Explicit deviations, assumptions, and open issues

**D-01 — License format deviation:** The PDF says *12 numeric characters*; the project owner prefers **`A00-00-000000`** for regular Philippine driver's licenses (one uppercase letter, 2 digits, dash, 2 digits, dash, 6 digits; 13 total characters). This deviation should be disclosed to the professor. A license/permit type is **not** a Driver's License Code authorizing vehicle categories.

**D-02 — Credential categories:** The agreed selector contains Professional, Non-Professional, Student Permit, and Conductor's License. These are not all the same legal class of credential. For the coursework they can be a single **License/Permit Type** lookup. **Do not apply the regular driver's license regex indiscriminately** to student permits/conductor credentials until their identifiers are independently confirmed. For the MVP, validate regular license patterns; treat other credential types as a separately documented, length-checked input rule. This remains a validation decision to confirm before final code.

**D-03 — Registered owner:** The case-study's `Owner License No.` is represented by a **foreign key to an existing Drivers row**. This excludes non-licensed owners and organizations in the scaled-down model. There is no owner-history feature.

**D-04 — Multiple violation charges:** The PDF describes a driver violation record but does not state whether one incident can include multiple charges. The approved ticket + ticket-details design is an enhancement. Summary searches for `Violation ID No.` must search **charged violation IDs**, not the ticket's primary key.

**D-05 — Area limitation:** Only the City of Manila is accepted for a ticket's violation location. The base case study does not explicitly set this geographic restriction; it is a project limitation.

**D-06 — Agency Personnel CRUD:** The PDF requires personnel data, search, and a report but does not clearly mandate an in-app create-account screen or full CRUD. The implementation will provide a searchable directory and a restricted My Profile editor. Seed scripts create personnel/login records before demonstration.

**D-07 — Reporting interpretation:** “List of City or Municipality” will be a distinct list of city/municipality names appearing in driver residential addresses, with optional driver counts; this must be stated as a project interpretation.

**D-08 — Fine definitions:** The PDF does not supply an official set of violations or authoritative fine rates. Any demonstration catalog uses clearly labeled **sample data**, not a claim about legally current Philippine penalties.

---

# 1. SYSTEM OVERVIEW, OBJECTIVES, SCOPE, AND LIMITATIONS

## 1.1 Problem statement

Manila-TMO needs an organized local system to maintain driver and vehicle information and associate recorded traffic violations with the driver, vehicle, issuing enforcer, and agency personnel who encoded a physical ticket. Without a single structured record set, locating prior violations, checking duplicates, and compiling the mandatory summary lists is inefficient and error-prone.

## 1.2 Proposed solution

Build a Windows Forms application backed by a local SQL Server database. Authorized, preconfigured Agency Personnel log in, search for existing drivers and vehicles, encode a physical ticket, choose one or more predefined charged violations, attach one optional ticket photo, and save the ticket transactionally. Personnel can browse, search, edit, soft-delete, and report on recorded data according to the rules below.

## 1.3 Broad objective [CS]

To develop a scaled-down Driver Violations Management System that manages driver records, vehicle registration, agency personnel, traffic violation definitions, and recorded driver violations accurately and systematically.

## 1.4 Specific objectives

1. Maintain accurate driver profiles and license/permit identifiers.
2. Maintain vehicle records associated with an existing registered owner's license number.
3. Maintain a predefined catalog of violations, codes, categories, descriptions, and fines.
4. Preserve agency personnel profiles and associate each encoded ticket with the logged-in personnel.
5. Record tickets with one or more charges and a distinct issuing traffic enforcer.
6. Enforce unique ticket and identity values, required fields, valid references, and Manila-only ticket locations.
7. Search each module by all case-study-specified criteria and additionally by ticket number.
8. Generate the ten mandated summary lists and export any displayed list to PDF.
9. Preserve historical ticket details and original charged fines using soft deletion and fine snapshots.
10. Handle input/database/file errors gracefully with recoverable UI messages and local diagnostic logs.

## 1.5 Stakeholders and actors

| Actor/stakeholder | Responsibility | Application access |
|---|---|---|
| Agency Personnel | Authenticates, maintains permitted records, encodes tickets, searches, exports reports | Main interactive user |
| Traffic Enforcer | Issues physical ticket in the field | **No application login** |
| Manila-TMO / professor | Evaluates accuracy, search and report completeness, demonstration | Reviewer |
| Database maintainer / student developer | Preloads staff accounts, PSGC data, violation catalog; performs SSMS backup | Out-of-app setup only |

## 1.6 In scope

**Core:** Drivers, Vehicles, Violations, searchable Agency Personnel records, Driver Violations/Tickets, mandatory search functions, ten summary lists, PDF export.  
**Approved supporting features:** predefined accounts, traffic-enforcer CRUD, multiple ticket charges, optional image, Manila-only location restrictions, license types, unique ticket number, total-fine calculation, password-confirmed soft deletion, validation, transactionality, error logs.

## 1.7 Out of scope / limitations

- No live ticket issuance by traffic enforcers; physical ticket handling is external.
- No fine payments, balances, collections, adjudication, appeals, or license suspension workflows.
- No full administrator UI, employee self-registration, RBAC, or account provisioning via WinForms.
- No multi-PC concurrency, cloud hosting, remote access, or external LTO system synchronization.
- No vehicle ownership transfer/history, corporate registered owners, or independent owner registry.
- No official automated determination of driving authorization from vehicle types or Driver's License Codes.
- No violations outside **City of Manila**.
- No automated database backups or in-app restore functionality; use SSMS/manual photo-folder copy.
- No runtime dependence on PSGC API; reference data is periodically imported during setup.
- No Dashboard or detailed Activity Log in the minimum viable deliverable.
- No assurance that fictional demo violation codes/fines equal official government schedules.

## 1.8 Success / acceptance criteria

The project is demonstrably complete when a seeded personnel account can log in; register/search drivers, vehicles, enforcers, and violation definitions; create a Manila ticket with at least two charges; reproduce the stored total; prevent duplicates and invalid input; search by every required criterion; display and export **all ten** lists; and safely edit/soft-delete a ticket without losing historical links. See §6.9 acceptance tests.

---

# 2. SYSTEM REQUIREMENTS SPECIFICATION (SRS)

## 2.1 Functional requirements

### Authentication and personnel

| ID | Priority | Requirement | Source |
|---|---|---|---|
| FR-001 | Must | Authenticate a predefined Agency Personnel username/password against a securely stored password hash. | [AG] |
| FR-002 | Must | Link each login account to one AgencyPersonnel record and record who encoded a ticket. | [AG]/[CS] |
| FR-003 | Must | Show searchable read-only Agency Personnel directory by Personnel ID and Last Name. | [CS] |
| FR-004 | Must | Permit the active user to view their profile; edits, if offered, limited to own non-identity contact/address fields. | [AG] |
| FR-005 | Must | Provide Logout; never expose an Add User / Register Staff screen. | [AG] |

### Master data

| ID | Priority | Requirement | Source |
|---|---|---|---|
| FR-010 | Must | Add, view, update, and deactivate driver profiles. | [CS]/[AG] |
| FR-011 | Must | Search drivers by license number, last name, and **calculated** age. | [CS] |
| FR-012 | Must | Add, view, update, and deactivate vehicle records with owner identified by an existing Drivers license number. | [CS]/[AG] |
| FR-013 | Must | Search vehicles by plate number and owner's license number. | [CS] |
| FR-014 | Must | Add, view, edit eligible fields, and deactivate violation catalog entries; prevent changing a referenced violation code. | [CS]/[AG] |
| FR-015 | Must | Add, view, update, and deactivate traffic enforcers; identify them by unique badge number. | [AG] |
| FR-016 | Must | Exclude inactive master records from new-ticket selection, while preserving past-ticket relationships. | [DES] |
| FR-017 | Must | Select predefined License/Permit Type; age is calculated from DOB and is not independently editable. | [AG] |

### Ticket/driver violation processing

| ID | Priority | Requirement | Source |
|---|---|---|---|
| FR-020 | Must | Create ticket using the physical ticket number entered by personnel; reject a duplicate **even if soft-deleted**. | [AG] |
| FR-021 | Must | Link each ticket to one existing active driver, vehicle, enforcer, and encoding Agency Personnel. | [AG] |
| FR-022 | Must | Support multiple predefined charged violations per ticket; prevent duplicate charge selection within a ticket. | [AG]/[DES] |
| FR-023 | Must | Record actual violation date/time separately from automatic encoding timestamp. | [AG] |
| FR-024 | Must | Select a PSGC barangay belonging to City of Manila, plus user-entered street/landmark. | [AG] |
| FR-025 | Must | Record PlateConfiscated, Towed, and Impounded flags (true/false). | [AG] |
| FR-026 | Must | Allow zero or one optional photo, copied to an application-managed local directory. | [AG] |
| FR-027 | Must | Snapshot each charge's fine amount (and preferably displayed violation name) when saved; calculate total as the sum of ticket charge snapshots. | [AG]/[DES] |
| FR-028 | Must | Save ticket header and all charges in **one SQL transaction**; rollback fully on failure. | [DES] |
| FR-029 | Must | View/edit ticket fields except TicketNumber; edits to charges are transactional and recalculations do not silently change historical rate snapshots. | [AG]/[DES] |
| FR-030 | Must | Soft-delete a ticket only after verifying the currently logged-in user's password, storing deletion time/actor. | [AG] |
| FR-031 | Must | Search tickets by ticket number; search charged driver violations by ViolationID, date, and location. | [AG]/[CS] |

### Reports

| ID | Priority | Requirement | Source |
|---|---|---|---|
| FR-040 | Must | Show all ten case-study summary lists using one selectable Reports screen. | [CS]/[DES] |
| FR-041 | Must | Export the currently displayed report to PDF with title, generation time, and columns consistent with the grid. | [AG] |
| FR-042 | Must | By default exclude soft-deleted tickets from ordinary lists/reports; make deactivated master entries visible in historical ticket results. | [DES] |

### Reliability and optional work

| ID | Priority | Requirement | Source |
|---|---|---|---|
| FR-050 | Must | Validate forms, database uniqueness/FKs, dates, field lengths, and permitted locations. | [AG] |
| FR-051 | Must | Show useful, nontechnical errors; log diagnostics locally; provide Retry on database startup failure. | [AG] |
| FR-052 | Must | Preserve historic rows when deactivating drivers, vehicles, enforcers, or violations. | [AG] |
| FR-060 | Later | Display basic dashboard counts after core features pass. | [DEF] |
| FR-061 | Later | Detailed activity/audit log with actor, event, timestamp, and affected entity. | [DEF] |
| FR-062 | Excluded | Payment and fine collection management. | [DEF] |
| FR-063 | Excluded | Self-registration, in-app staff provisioning, RBAC, cloud/multi-PC synchronization. | [DEF] |

## 2.2 Mandatory search specification

| Screen | Required fields | Additional supported field |
|---|---|---|
| Drivers | LicenseNumber, LastName, calculated Age | — |
| Vehicles | PlateNumber, OwnerLicenseNumber | — |
| Agency Personnel | PersonnelNumber, LastName | — |
| Driver Violations | **charged ViolationID**, Location, ViolationDate | TicketNumber |

**Important:** `ViolationID` means the **catalog definition ID**, reached through `TicketViolations`. `TicketID` and `TicketNumber` are different identifiers.

## 2.3 Mandatory ten report specifications

| ID | Professor's list | Proposed sort/filter and result |
|---|---|---|
| R-01 | List of Drivers by Age | Current age computed from DOB; ascending or selected age; active/inactive filter if desired |
| R-02 | List of City or Municipality | Distinct city/municipality values from **driver residential addresses**, optionally count drivers |
| R-03 | List of Drivers by Gender | Group/filter drivers by gender; display driver identity |
| R-04 | List of Vehicles by Color | Sort/group vehicles by color |
| R-05 | List of Vehicles by Make | Sort/group vehicles by make |
| R-06 | List of Agency Personnel by Last Name | Personnel sorted by LastName, then FirstName |
| R-07 | List of Violations by Name | Violation catalog sorted by ViolationName |
| R-08 | List of Violations by Fine Amount | Violation catalog sorted by current catalog FineAmount |
| R-09 | List of Driver Violations by Date | **One row per charged violation** joined to ticket, sorted by violation date |
| R-10 | List of Driver Violations by Location | **One row per charged violation** sorted/grouped by Manila barangay and street/landmark |

PDF exports reflect the **same filtered rows and columns** as the DataGridView; do not recompute the report using an independent, inconsistent query. By default, exclude soft-deleted tickets. `R-09` and `R-10` use **ticket charge snapshots** of fine and name where available.

## 2.4 Business rules

| ID | Rule |
|---|---|
| BR-01 | Every saved TicketNumber is unique across all tickets, including deleted ones. |
| BR-02 | A ticket must have exactly one driver, vehicle, enforcer, and encoding personnel, and **at least one** charged violation. |
| BR-03 | The driver may be **different** from the vehicle's registered owner. |
| BR-04 | Every vehicle's OwnerLicenseNumber references an existing Driver LicenseNumber. |
| BR-05 | Driver and vehicle records must already exist before a ticket is saved; no anonymous tickets. |
| BR-06 | Only predefined **active** violations may be added to a new ticket. |
| BR-07 | Ticket location must reference a City of Manila PSGC barangay. |
| BR-08 | Actual violation date/time cannot be later than the current permitted local time (future incidents rejected). |
| BR-09 | `TicketNumber` cannot be edited after first save. |
| BR-10 | Ticket deletion requires a fresh password verification for the logged-in user and sets deletion fields; it is **not** a hard delete. |
| BR-11 | Related master records may be deactivated, but historical tickets remain readable. |
| BR-12 | A ticket's original charged fine does **not** change when the violation catalog's fine changes. |
| BR-13 | No duplicate instance of the same ViolationID within a single ticket in the MVP. |
| BR-14 | A ticket image is optional and limited to **one** supported file; it is retained with the soft-deleted record for history. |
| BR-15 | Personnel logins are predefined, not created or elevated by ordinary personnel in the app. |

## 2.5 Nonfunctional requirements

| ID | Quality area | Testable requirement |
|---|---|---|
| NFR-01 | Platform | Run on Windows with .NET 8 Windows Forms and reachable local SQL Server. |
| NFR-02 | Usability | Provide obvious navigation, labeled fields, inline validation, confirmation for destructive actions, searchable DataGridViews. |
| NFR-03 | Security | Use salted adaptive password hashes, parameterized queries, least-privilege database access, no embedded plaintext passwords. |
| NFR-04 | Data integrity | SQL constraints + service-layer validation + transactional ticket writes. |
| NFR-05 | Availability | No internet needed during ordinary use after PSGC data import; offer connection Retry if SQL is down. |
| NFR-06 | Error resilience | Catch expected SQL, validation, I/O, image and PDF errors; user gets safe message; diagnostics written to local log. Do not promise recovery from every fatal process failure. |
| NFR-07 | Consistency | All normal ticket views/searches/reports hide soft-deleted tickets; history retains foreign-key links. |
| NFR-08 | Maintainability | Separate Form event handlers from validation/business rules and SQL data access; no SQL embedded throughout UI. |
| NFR-09 | Performance | On demonstration data, normal searches and report loads should feel responsive (target < 3 seconds on demo laptop; benchmark rather than guarantee). |
| NFR-10 | Privacy | Use fictional data for demonstration; never log passwords, password hashes, or complete driver's personal details in diagnostics. |
| NFR-11 | Image durability | Copy image into protected app data folder; relative paths must resolve after normal app restart; back it up separately from SQL. |
| NFR-12 | PDF export | Export valid readable PDF for any of the 10 reports, with error handling on invalid/cancelled destinations. |
| NFR-13 | Backup | Document SSMS backup/restore and independent backup of photo folder; **no in-app backup button**. |

## 2.6 Validation matrix

| Field / operation | Validation |
|---|---|
| Regular driver's license | Project pattern `^[A-Z][0-9]{2}-[0-9]{2}-[0-9]{6}$`; uppercase normalization; UNIQUE. **Case study's 12-digit conflict disclosed.** |
| Other permit / conductor credentials | Length/character validation defined per LicenseType; final exact mask **pending verification**; never reject all as invalid simply for lacking regular DL format. |
| DOB / Age | Date of birth required; no future DOB; age computed correctly before/after birthday. |
| Names | First/last required; middle/suffix optional; trim whitespace; sensible length limits. |
| Addresses | Geo selection valid; address-line and ZIP validation; province can be null for NCR; ZIP four digits for normal PH address inputs. |
| Driver email/mobile | Validate format if supplied; mobile and landline may be optional where no value exists. |
| PlateNumber | Required and unique (case-insensitive normalized comparison); do not assume a single real-world plate mask. |
| OwnerLicenseNumber | Required, exists in Drivers, and owner record active for a new vehicle. |
| BadgeNumber | Required and unique. |
| ViolationCode | Required and unique; immutable after referenced. |
| FineAmount | `DECIMAL(12,2)`, zero or positive; no floating-point money. |
| TicketNumber | Required, trimmed, globally unique including deleted tickets; immutable after first save. |
| ViolationDateTime | Required and not in the future; stored separately from EncodedAt. |
| Charge list | At least one, no repeated ViolationID, all selected definitions active. |
| Ticket location | Must be valid Manila barangay, with street/landmark supplied. |
| Photo | Optional JPEG/PNG, choose e.g. 5 MB initial size limit; verify actual file type; safe generated filename. |
| Delete | Correct current password, confirmation and non-repeatable operation; database rollback if fail. |

---

# 3. DATABASE DESIGN (LOGICAL SCHEMA AND ERD)

## 3.1 Table inventory

There are **10 initial tables**, not ten management screens:

1. `Drivers`
2. `Vehicles`
3. `Violations`
4. `AgencyPersonnel`
5. `Tickets`
6. `TicketViolations`
7. `TrafficEnforcers`
8. `UserAccounts`
9. `LicenseTypes`
10. `GeographicLocations`

The five PDF modules remain recognizable, while ticket details, login, lookup, enforcer and geography data are supporting structures.

**Conventions:** SQL Server types shown as recommendations; `PK`=primary key, `FK`=foreign key, `UQ`=unique; `NN`=not null. `CreatedAt`/`UpdatedAt` are basic attribution metadata, not the deferred detailed Activity Log. Monetary data uses `DECIMAL(12,2)`. Use NVARCHAR for names with Philippine characters; do not use SQL numeric types for license, code, ZIP, or phone strings.

## 3.2 Table specifications

### 3.2.1 `LicenseTypes` [lookup]

| Column | SQL type | Constraint / meaning |
|---|---|---|
| LicenseTypeID | TINYINT | PK |
| TypeName | NVARCHAR(40) | NN, UQ; seed Professional, Non-Professional, Student Permit, Conductor's License |
| IsActive | BIT | NN DEFAULT 1 |

Do not incorrectly model LicenseType as the code defining authorized motor-vehicle classes; this project does not implement LTO DL Codes.

### 3.2.2 `GeographicLocations` [reference]

**One row per barangay with denormalized, searchable PSGC hierarchy**. No address-management CRUD UI.

| Column | SQL type | Constraint / meaning |
|---|---|---|
| GeographicLocationID | INT IDENTITY | PK |
| RegionCode | CHAR(10) | NN; PSGC code |
| RegionName | NVARCHAR(100) | NN |
| ProvinceCode | CHAR(10) | NULL for NCR and other non-provincial cities |
| ProvinceName | NVARCHAR(100) | NULL |
| CityMunicipalityCode | CHAR(10) | NN; `1380600000` for City of Manila |
| CityMunicipalityName | NVARCHAR(120) | NN |
| BarangayCode | CHAR(10) | NN, UQ |
| BarangayName | NVARCHAR(150) | NN |
| SourceVersion | NVARCHAR(40) | NN; e.g. 2026-Q3 |

**Data-source recommendation:** PSA PSGC masterlist as of **30 September 2026**; record import version. In the PSA summary, **City of Manila code is `1380600000`**. Residential address ComboBoxes use nationwide rows. Ticket location ComboBox filters `CityMunicipalityCode='1380600000'`. Do not include streets as PSGC barangays.

### 3.2.3 `Drivers` [case-study master]

| Column | SQL type | Constraint / meaning |
|---|---|---|
| DriverID | INT IDENTITY | PK |
| LicenseNumber | VARCHAR(25) | NN, UQ; wide enough to accommodate unconfirmed permit identifiers |
| LicenseTypeID | TINYINT | NN, FK → LicenseTypes |
| FirstName | NVARCHAR(60) | NN |
| MiddleName | NVARCHAR(60) | NULL |
| LastName | NVARCHAR(60) | NN |
| Suffix | NVARCHAR(15) | NULL |
| HouseNumber | NVARCHAR(30) | NULL |
| StreetSubdivision | NVARCHAR(150) | NN |
| GeographicLocationID | INT | NN, FK → GeographicLocations |
| ZipCode | CHAR(4) | NN |
| DateOfBirth | DATE | NN; **do not store age** |
| Gender | NVARCHAR(30) | NN |
| CivilStatus | NVARCHAR(30) | NN |
| MobileNumber | VARCHAR(25) | NULL |
| LandlineNumber | VARCHAR(25) | NULL |
| Email | NVARCHAR(254) | NULL |
| IsActive | BIT | NN DEFAULT 1 |
| CreatedAt | DATETIME2(0) | NN |
| UpdatedAt | DATETIME2(0) | NULL |

**Derived columns (view/UI only):** `FullName`, `CurrentAge`, city, province, owner-ready display. License number is immutable or changed only under a carefully designed, separate correction procedure because Vehicles references it.

### 3.2.4 `Vehicles` [case-study master]

| Column | SQL type | Constraint / meaning |
|---|---|---|
| VehicleID | INT IDENTITY | PK |
| PlateNumber | VARCHAR(20) | NN, UQ; normalized and searchable |
| VehicleType | NVARCHAR(50) | NN |
| VehicleColor | NVARCHAR(50) | NN |
| VehicleMake | NVARCHAR(80) | NN |
| OwnerLicenseNumber | VARCHAR(25) | NN, FK → Drivers.LicenseNumber (UQ key) |
| IsActive | BIT | NN DEFAULT 1 |
| CreatedAt | DATETIME2(0) | NN |
| UpdatedAt | DATETIME2(0) | NULL |

There is **no RegisteredOwners table**. The offending driver on a ticket is independent of this vehicle owner reference.

### 3.2.5 `Violations` [case-study master]

| Column | SQL type | Constraint / meaning |
|---|---|---|
| ViolationID | INT IDENTITY | PK, internal database ID |
| ViolationCode | VARCHAR(20) | NN, UQ, human-readable code |
| ViolationName | NVARCHAR(150) | NN |
| ViolationDescription | NVARCHAR(500) | NN |
| Category | NVARCHAR(60) | NN; predefined UI choices, not a separate table |
| FineAmount | DECIMAL(12,2) | NN, CHECK >= 0 |
| IsActive | BIT | NN DEFAULT 1 |
| CreatedAt | DATETIME2(0) | NN |
| UpdatedAt | DATETIME2(0) | NULL |

Illustrative categories: Licensing and Permits; Traffic Signs and Signals; Driving Behavior; Vehicle Condition; Parking and Road Use. These are **project labels**, not official legal classifications. Seed fine amounts as **fictional demonstration values** unless an authorized penalty schedule is supplied.

### 3.2.6 `AgencyPersonnel` [case-study master / seed]

| Column | SQL type | Constraint / meaning |
|---|---|---|
| PersonnelID | INT IDENTITY | PK |
| PersonnelNumber | VARCHAR(20) | NN, UQ; human-readable personnel number |
| FirstName | NVARCHAR(60) | NN |
| MiddleName | NVARCHAR(60) | NULL |
| LastName | NVARCHAR(60) | NN |
| Suffix | NVARCHAR(15) | NULL [AG] |
| HouseNumber | NVARCHAR(30) | NULL |
| StreetSubdivision | NVARCHAR(150) | NN |
| GeographicLocationID | INT | NN, FK → GeographicLocations |
| ZipCode | CHAR(4) | NN |
| MobileNumber | VARCHAR(25) | NULL |
| LandlineNumber | VARCHAR(25) | NULL |
| Email | NVARCHAR(254) | NULL |
| IsActive | BIT | NN DEFAULT 1 |
| CreatedAt | DATETIME2(0) | NN |
| UpdatedAt | DATETIME2(0) | NULL |

Preload multiple fictitious Agency Personnel records for demonstration, searched by ID/last name. In-app creation of new staff and login accounts is **not** provided.

### 3.2.7 `UserAccounts` [authentication]

| Column | SQL type | Constraint / meaning |
|---|---|---|
| UserAccountID | INT IDENTITY | PK |
| PersonnelID | INT | NN, FK → AgencyPersonnel, UQ (at most one account per person) |
| Username | NVARCHAR(50) | NN, UQ |
| PasswordHash | NVARCHAR(255) | NN; store adaptive salted hash, **never plaintext** |
| IsActive | BIT | NN DEFAULT 1 |
| LastLoginAt | DATETIME2(0) | NULL |
| CreatedAt | DATETIME2(0) | NN |

Use a supported .NET password-hashing library/configuration (e.g. ASP.NET Core Identity PasswordHasher) or vetted Argon2 implementation, not raw unsalted SHA-256. Provision accounts outside the application using a one-time setup/provisioning tool; don't commit live credentials or sample plaintext passwords into the repository.

### 3.2.8 `TrafficEnforcers` [approved enhancement]

| Column | SQL type | Constraint / meaning |
|---|---|---|
| TrafficEnforcerID | INT IDENTITY | PK |
| BadgeNumber | VARCHAR(30) | NN, UQ |
| FirstName | NVARCHAR(60) | NN |
| MiddleName | NVARCHAR(60) | NULL |
| LastName | NVARCHAR(60) | NN |
| Suffix | NVARCHAR(15) | NULL |
| IsActive | BIT | NN DEFAULT 1 |
| CreatedAt | DATETIME2(0) | NN |
| UpdatedAt | DATETIME2(0) | NULL |

Traffic enforcer records are managed through CRUD. "Delete" means **deactivate**, so linked tickets remain intact.

### 3.2.9 `Tickets` [driver violation event header]

| Column | SQL type | Constraint / meaning |
|---|---|---|
| TicketID | INT IDENTITY | PK, internal key |
| TicketNumber | VARCHAR(40) | NN, UQ; manually entered paper ticket number, immutable |
| DriverID | INT | NN, FK → Drivers |
| VehicleID | INT | NN, FK → Vehicles |
| TrafficEnforcerID | INT | NN, FK → TrafficEnforcers |
| EncodedByPersonnelID | INT | NN, FK → AgencyPersonnel |
| ViolationDateTime | DATETIME2(0) | NN; physical incident timestamp |
| EncodedAt | DATETIME2(0) | NN; automatic creation timestamp |
| GeographicLocationID | INT | NN, FK → GeographicLocations; must be Manila |
| StreetLandmark | NVARCHAR(200) | NN |
| PlateConfiscated | BIT | NN DEFAULT 0 |
| Towed | BIT | NN DEFAULT 0 |
| Impounded | BIT | NN DEFAULT 0 |
| PhotoRelativePath | NVARCHAR(500) | NULL; app-controlled path, not original user file path |
| Remarks | NVARCHAR(500) | NULL |
| UpdatedAt | DATETIME2(0) | NULL |
| IsDeleted | BIT | NN DEFAULT 0 |
| DeletedAt | DATETIME2(0) | NULL |
| DeletedByPersonnelID | INT | NULL, FK → AgencyPersonnel |

**Do not store** redundant DriverName, PersonnelName, PlateNumber or derived TotalFine in Tickets merely because the case-study screen displays them. Display these through joins. TotalFine is `SUM(TicketViolations.FineAmountAtRecording)`. If the project later needs immutable snapshots of names, explicitly add them with a new revision.

### 3.2.10 `TicketViolations` [many-to-many junction with historical amounts]

| Column | SQL type | Constraint / meaning |
|---|---|---|
| TicketViolationID | INT IDENTITY | PK |
| TicketID | INT | NN, FK → Tickets |
| ViolationID | INT | NN, FK → Violations |
| ViolationNameAtRecording | NVARCHAR(150) | NN; optional historical integrity enhancement adopted here |
| FineAmountAtRecording | DECIMAL(12,2) | NN, CHECK >= 0; historical snapshot |
| — | — | UQ (`TicketID`, `ViolationID`) for MVP no-duplicate-charges rule |

A later violation catalog edit cannot retroactively change stored `FineAmountAtRecording` or `ViolationNameAtRecording`. Soft-deleting a ticket preserves its related rows.

## 3.3 Key relationships

- `LicenseTypes` 1 → many `Drivers`.
- `GeographicLocations` 1 → many `Drivers`, `AgencyPersonnel`, and `Tickets`.
- `Drivers` 1 → many `Vehicles` through **OwnerLicenseNumber**.
- `Drivers` 1 → many `Tickets` through **DriverID** (violating driver).
- `Vehicles` 1 → many `Tickets`.
- `TrafficEnforcers` 1 → many `Tickets`.
- `AgencyPersonnel` 1 → many `Tickets` as encoder.
- `AgencyPersonnel` 1 → zero/one `UserAccounts`.
- `Tickets` 1 → many `TicketViolations`; `Violations` 1 → many `TicketViolations`.

**Referential-delete policy:** master records should not be physically deleted when referenced; deactivation retains foreign keys. Do not configure cascade delete from Tickets to TicketViolations as the ordinary delete workflow is soft delete. Prefer `NO ACTION/RESTRICT` behavior in migration scripts.

## 3.4 Entity-relationship diagram (Mermaid)

```mermaid
erDiagram
    LICENSE_TYPES ||--o{ DRIVERS : classifies
    GEOGRAPHIC_LOCATIONS ||--o{ DRIVERS : residence
    GEOGRAPHIC_LOCATIONS ||--o{ AGENCY_PERSONNEL : residence
    GEOGRAPHIC_LOCATIONS ||--o{ TICKETS : incident_location
    DRIVERS ||--o{ VEHICLES : "owns (license number)"
    DRIVERS ||--o{ TICKETS : "violating driver"
    VEHICLES ||--o{ TICKETS : vehicle
    AGENCY_PERSONNEL ||--o| USER_ACCOUNTS : has_login
    AGENCY_PERSONNEL ||--o{ TICKETS : encodes
    TRAFFIC_ENFORCERS ||--o{ TICKETS : issues
    TICKETS ||--|{ TICKET_VIOLATIONS : contains
    VIOLATIONS ||--o{ TICKET_VIOLATIONS : defines

    LICENSE_TYPES {
      tinyint LicenseTypeID PK
      string TypeName UK
    }
    GEOGRAPHIC_LOCATIONS {
      int GeographicLocationID PK
      string RegionCode
      string ProvinceCode
      string CityMunicipalityCode
      string BarangayCode UK
    }
    DRIVERS {
      int DriverID PK
      string LicenseNumber UK
      tinyint LicenseTypeID FK
      int GeographicLocationID FK
      date DateOfBirth
      boolean IsActive
    }
    VEHICLES {
      int VehicleID PK
      string PlateNumber UK
      string OwnerLicenseNumber FK
      string VehicleMake
      boolean IsActive
    }
    VIOLATIONS {
      int ViolationID PK
      string ViolationCode UK
      string Category
      decimal FineAmount
      boolean IsActive
    }
    AGENCY_PERSONNEL {
      int PersonnelID PK
      string PersonnelNumber UK
      int GeographicLocationID FK
    }
    USER_ACCOUNTS {
      int UserAccountID PK
      int PersonnelID FK,UK
      string Username UK
      string PasswordHash
    }
    TRAFFIC_ENFORCERS {
      int TrafficEnforcerID PK
      string BadgeNumber UK
      boolean IsActive
    }
    TICKETS {
      int TicketID PK
      string TicketNumber UK
      int DriverID FK
      int VehicleID FK
      int TrafficEnforcerID FK
      int EncodedByPersonnelID FK
      int GeographicLocationID FK
      datetime ViolationDateTime
      datetime EncodedAt
      boolean IsDeleted
    }
    TICKET_VIOLATIONS {
      int TicketViolationID PK
      int TicketID FK
      int ViolationID FK
      decimal FineAmountAtRecording
    }
```

## 3.5 Indexes, views, and integrity details

**Unique indexes:** `Drivers.LicenseNumber`, `Vehicles.PlateNumber`, `Violations.ViolationCode`, `TrafficEnforcers.BadgeNumber`, `AgencyPersonnel.PersonnelNumber`, `UserAccounts.Username`, `UserAccounts.PersonnelID`, `Tickets.TicketNumber`, `TicketViolations(TicketID,ViolationID)`, `GeographicLocations.BarangayCode`.

**Search indexes (nonunique):** Driver LastName, DateOfBirth; Vehicle OwnerLicenseNumber; Personnel LastName; Ticket ViolationDateTime and GeographicLocationID; TicketViolations ViolationID; geographic `CityMunicipalityCode, BarangayName`. Only add indexes when actual queries justify them.

**Possible views:** `vw_DriverWithAge`, `vw_TicketCharges`, `vw_ActiveTickets`, `vw_VehicleOwner`. A view is not a new data table and can simplify reports.

**Age calculation:** SQL Server `DATEDIFF(year,DOB,GETDATE())` alone is inaccurate before the birthday; subtract one if the birthday has not occurred this year. In C#, compare DOB's month/day with today's month/day. Do not store `Age` permanently.

**Location enforcement:** SQL FK validates that a barangay exists, **not** that it is in Manila. The service layer must query the selected location's CityMunicipalityCode and reject other cities. If using stored procedures, include the Manila check in the ticket-write transaction. The code `1380600000` is a PSGC City of Manila reference, not a user-generated identifier.

**SQL transactions:** Insert ticket, charge rows, and associated updates in one commit. If any operation fails, rollback. File copying is not automatically covered by SQL transactions; copy to a temporary application folder, validate, and clean up orphan files on database failure.

---

# 4. SYSTEM PROCESS DESIGN — USE CASES AND FLOWS

## 4.1 System context

The **only interactive actor** is authenticated Agency Personnel. An enforcer is a **business-domain participant**, not a WinForms user. SQL Server is a dependency, not a human actor. SSMS-based seeding and database backup occur outside the regular application.

## 4.2 Use-case catalog

| ID | Primary actor | Use case | Preconditions | Success result |
|---|---|---|---|---|
| UC-01 | Personnel | Log in / out | Account predefined and active | Authenticated session begins/ends |
| UC-02 | Personnel | Manage Drivers | Logged in | Driver record created/updated/deactivated |
| UC-03 | Personnel | Manage Vehicles | Owner Driver exists | Vehicle registered/updated/deactivated |
| UC-04 | Personnel | Manage Violations | Logged in | Catalog entry created or updated |
| UC-05 | Personnel | Manage Enforcers | Logged in | Badge-linked enforcer created/updated/deactivated |
| UC-06 | Personnel | Search Personnel | Logged in | Matching seeded personnel displayed |
| UC-07 | Personnel | Record Ticket | Driver/vehicle/enforcer/violations exist | Ticket and charge rows committed |
| UC-08 | Personnel | Search Tickets/Charges | Logged in | Matching records displayed |
| UC-09 | Personnel | Edit Ticket | Ticket exists, not deleted | Valid changes saved atomically |
| UC-10 | Personnel | Soft-delete Ticket | Ticket exists; password confirmed | Ticket marked deleted |
| UC-11 | Personnel | Generate Report | Logged in | Chosen mandatory report displayed |
| UC-12 | Personnel | Export PDF | Report displayed | PDF created at chosen path |
| UC-13 | Personnel | View/Edit Own Profile | Logged in | Own allowed contact/address fields saved |

## 4.3 Use-case diagram (PlantUML)

```plantuml
@startuml
left to right direction
actor "Agency Personnel" as P
rectangle "Manila-TMO Driver Violations Management System" {
  usecase "Login / Logout" as UC1
  usecase "Manage Drivers" as UC2
  usecase "Manage Vehicles" as UC3
  usecase "Manage Violations" as UC4
  usecase "Manage Traffic Enforcers" as UC5
  usecase "Search Personnel Directory" as UC6
  usecase "Record Ticket" as UC7
  usecase "Search / Edit Tickets" as UC8
  usecase "Soft-delete Ticket" as UC9
  usecase "Generate Reports" as UC10
  usecase "Export Report to PDF" as UC11
  usecase "View / Edit My Profile" as UC12
  usecase "Verify Password" as UC13
}
P --> UC1
P --> UC2
P --> UC3
P --> UC4
P --> UC5
P --> UC6
P --> UC7
P --> UC8
P --> UC9
P --> UC10
P --> UC11
P --> UC12
UC9 ..> UC13 : <<include>>
UC11 ..> UC10 : <<extend>>
@enduml
```

## 4.4 Main ticket recording flowchart (Mermaid)

```mermaid
flowchart TD
    A([Paper ticket received]) --> B[Personnel logs in]
    B --> C[Open Ticket Entry]
    C --> D[Enter physical Ticket Number]
    D --> E{Number already exists?}
    E -- Yes --> ER[Show duplicate error; do not save] --> D
    E -- No --> F[Select existing driver by license number]
    F --> G{Driver active and found?}
    G -- No --> GD[Register/correct driver in Driver Module] --> F
    G -- Yes --> H[Select existing vehicle]
    H --> I{Vehicle active and found?}
    I -- No --> GV[Register/correct vehicle in Vehicle Module] --> H
    I -- Yes --> J[Select existing traffic enforcer]
    J --> K[Enter incident date/time and Manila location]
    K --> L[Select one or more active violations]
    L --> M[Set confiscated/towed/impounded flags]
    M --> N[Optionally attach ticket photo]
    N --> O[Review calculated total and fields]
    O --> P{Valid?}
    P -- No --> C
    P -- Yes --> Q[Begin SQL transaction]
    Q --> R[Save ticket and charges]
    R --> S{All operations succeeded?}
    S -- No --> T[Rollback, clean orphan photo, log failure] --> C
    S -- Yes --> U[Commit, confirm successful encoding]
    U --> V([Ticket available for search/report])
```

## 4.5 Ticket edit/delete flow

1. Search ticket by TicketNumber or permitted filters; exclude deleted by default.
2. Open ticket details. TicketNumber displays **read-only**.
3. Edit allowed fields/charges. Preserve existing charge snapshots unless the charge is explicitly removed and re-added from the current catalog; this rule should be visible in the UI to avoid accidental fine changes.
4. Save with validation and SQL transaction.
5. For delete: select Delete → confirm → re-enter **current user's** password → verify hash → set `IsDeleted=1`, `DeletedAt`, `DeletedByPersonnelID`.
6. Deleted ticket remains in the database and cannot be re-created under the same TicketNumber. Normal grids and reports hide it.

## 4.6 Navigation / screen inventory

| Form/view | Main controls/events |
|---|---|
| `LoginForm` | Username/password, Login Click, show error, Retry connection |
| `MainForm` | Left navigation/menu, logged-in personnel name, Logout |
| `DriversForm` | DataGridView, search license/last name/age, Add/Edit/Deactivate |
| `DriverEditForm` | Driver details, DOB DateTimePicker, license type ComboBox, cascading address selects, ErrorProvider |
| `VehiclesForm` | Grid, plate/owner-license search, CRUD/deactivate |
| `VehicleEditForm` | Plate, type/color/make, lookup owner by license number |
| `ViolationsForm` | Grid, code/name/description/category/fine, add/edit/deactivate |
| `TrafficEnforcersForm` | Grid, badge and names, add/edit/deactivate |
| `PersonnelDirectoryForm` | Read-only grid, search PersonnelNumber or LastName |
| `MyProfileForm` | View own identity, edit allowed contact/address fields |
| `TicketsForm` | Grid, ticket/date/location/charged-violation search, New/View/Edit/Delete |
| `TicketEditForm` | Tabs: Ticket & people; Place & time; Charges (grid/add/remove); Photo; Review & Save |
| `PasswordConfirmDialog` | Re-verification before soft delete |
| `ReportsForm` | Report type ComboBox, optional filters, DataGridView, Export PDF |
| `DbConnectionDialog` | Message and Retry/Exit for initial SQL failure |

**Do not** build extra admin, payment, account-register, geography CRUD, or dashboard forms in core phases.

## 4.7 Event-driven interaction examples

- `LoginButton.Click`: validate input → auth service → navigate or show error.
- `AddDriverButton.Click`: open edit dialog; save through service; refresh grid only on success.
- `SearchTextBox.TextChanged`: debounced or explicit Search click (avoid a new SQL query on every keystroke).
- `RegionComboBox.SelectedIndexChanged`: filter available city/province choices; `CityComboBox` then populates barangays.
- `AddChargeButton.Click`: append selected violation to charge list and recompute total.
- `SaveTicketButton.Click`: disable double-save, validate, await service transaction, re-enable safely.
- `DeleteTicketButton.Click`: password-dialog result → soft-delete service.
- `ExportPdfButton.Click`: SaveFileDialog → PDF service → success/error.

Keep database access in services/repositories, not within UI event-handler code.

---

# 5. WINDOWS FORMS IMPLEMENTATION DESIGN, ARCHITECTURE AND CONTROLS

## 5.1 Recommended minimal architecture

```text
ManilaTMO/
  src/
    ManilaTMO.WinForms/         # Forms, presentation, event handling
    ManilaTMO.Application/      # Services, DTOs, validators, business rules
    ManilaTMO.Data/             # SQL repositories, migrations/seeds, connections
    ManilaTMO.Domain/           # Entity models, enums/lookup constants
  database/
    001_create_schema.sql
    002_indexes_constraints.sql
    003_seed_license_types.sql
    004_import_psgc.*          # reproducible import from selected PSA dataset
    005_seed_demo_data.sql     # fictional drivers/vehicles/violations/enforcers/staff
  docs/
    Case_Study.pdf             # user-supplied basis; copy into repo as appropriate
    System_Planning_Analysis.md
  tests/
    ManilaTMO.Tests/           # service/validation-focused unit tests
```

For an educational project, a single solution with separate projects **or** well-separated folders in one WinForms project is acceptable; choose the simplest organization Codex can maintain coherently.

**Data access:** Prefer `Microsoft.Data.SqlClient` with parameterized SQL and explicit transactions for straightforward control. Do not mix raw SQL into Forms. A lightweight repository/service structure is enough; no forced microservices/CQRS/web API.

**UI controls:** DataGridView for all lists and reports; ComboBox for predefined values; DateTimePicker for dates; TextBox for IDs and details; CheckBox for 3 flags; ErrorProvider for field errors; OpenFileDialog for ticket image; SaveFileDialog for PDF.

**Configuration:** Local connection string in appropriately managed configuration (Windows Integrated Security for local SQL if practical). Do not commit sensitive passwords, SQL credentials, or working data files to source control.

## 5.2 Local file management

- Application-managed photo root, for example `%LOCALAPPDATA%\ManilaTMO\TicketPhotos\`.
- Accept one optional JPEG/PNG, verify readable content and configured size limit.
- Generate a storage filename unrelated to the original file name (e.g., GUID + safe extension).
- Store relative path under root in SQL (`PhotoRelativePath`).
- Copy via temporary path, then make visible after successful transaction; perform cleanup on failure.
- Never load arbitrary paths supplied by user from SQL without restricting them to the application photo root.

**Local diagnostic logs** can be stored under `%LOCALAPPDATA%\ManilaTMO\Logs\`; do not record secrets.

## 5.3 SQL Server and deployment

- SQL Server Developer or Express instance on the demo laptop; SSMS is only the **management client**, not the database service.
- .NET 8 Windows Forms Desktop Runtime if the chosen publish method needs it.
- A reproducible database setup sequence and demo seed data.
- Publish a Windows `.exe` using the selected .NET publish approach; a single-file executable **does not embed SQL Server database services**.
- Keep a checklist for starting SQL Server and testing connectivity before demonstration.
- No auto-backup button; provide manual SSMS database backup plus photo-folder copy instructions.

## 5.4 Reliability and security design

- Parameterized SQL everywhere; never concatenate user values into queries.
- Store passwords using a supported adaptive password hasher; re-verify current password for deletion; no plaintext passwords in seed script/repo.
- Show user-friendly messages; put stack traces and SQL errors in private local logs.
- Handle file access permissions, unavailable image, export failures and DB timeouts without terminating the main app.
- Use database FK/unique/check constraints as a second line of defense.
- Disable save while executing; avoid duplicate writes from repeated clicks.
- Normal create/edit operations use soft-deactivation for master records and soft deletion for tickets.
- Existing FK relationships remain valid after deactivation.

---

# 6. PHASED IMPLEMENTATION PLAN (CODEX-READY)

The priority order deliberately implements the **case study before extras**. Each phase should result in runnable code and a testable acceptance check. Commit working milestones to version control.

| Phase | Focus | Deliverables | Exit test |
|---|---|---|---|
| **P0** | Repository and environment | .NET 8 WinForms skeleton, solution, folders, local SQL instance, configuration, logging scaffold | App starts, connection check works, repo builds |
| **P1** | Database foundations | All 10 tables, FKs, UQs, indexes, versioned SQL scripts; license types, PSGC import, fictional demo data, pre-provisioned hashed accounts | SQL schema runs from empty DB; FK/unique rejection tests pass |
| **P2** | Authentication + personnel | Login/logout, personnel directory search, My Profile (limited edits), connection Retry | Predefined accounts authenticate; others denied; personnel search works |
| **P3** | Master data CRUD | Drivers, Vehicles, Violations, TrafficEnforcers; search + deactivate; age calculation | All required master searches and referential rules pass |
| **P4** | Core ticket recording | Ticket form with tabs, Manila location, multiple charges, snapshots, photo, transactions | Create a valid 2-charge ticket, prevent duplicates, rollback simulated failure |
| **P5** | Ticket retrieval/maintenance | Search by TicketNumber, ViolationID, date, location; edit; password-confirmed soft delete | Search paths pass; ticket number locked; deleted ticket excluded but retained |
| **P6** | All 10 reports + PDF | ReportsForm, exact report queries, PDF export | Every case-study list renders and exports readable matching data |
| **P7** | Hardening / delivery | Error messages/logs, negative tests, database/photo backup procedure, publish `.exe`, demo script, project documentation | Full acceptance test suite + live demo rehearsal pass |
| **P8** | Optional only | Dashboard and detailed Activity Log | Only begin after P0–P7 pass |

### 6.1 Dependency order

`P0 → P1 → P2 → P3 → P4 → P5 → P6 → P7 → (optional P8)`

Do **not** ask Codex to implement everything in one prompt. For each phase: provide this plan + professor PDF, request only that phase, inspect the diff, build/run, verify tests, then proceed.

### 6.2 Phase-by-phase Codex prompts (templates)

- **P0:** “Create a .NET 8 C# WinForms solution for a single-computer Manila-TMO desktop app. Add separation for UI/application/data/domain, logging abstraction, SQL connection check, README, and no business CRUD yet. Build and report results.”
- **P1:** “Implement only the 10-table SQL Server schema and reproducible seed/import scripts from the data dictionary. Enforce uniqueness/FKs, prepare fictional demo records, and provision user password hashes securely. Show schema and integrity tests.”
- **P2:** “Implement LoginForm, session context, personnel read-only directory and MyProfile limited contact editing. Use predefined credentials only. No Add User/Admin UI.”
- **P3:** “Implement driver/vehicle/violation/enforcer modules, case-study search filters, DOB-derived age, Manila/Nationwide geography rules and safe deactivation. Keep event handlers thin.”
- **P4:** “Implement TicketEditForm and transactional SaveTicket service with one paper TicketNumber and multiple charges, fine snapshots, flags and optional image. Guard duplicate number, non-Manila location, invalid FKs, and save failures.”
- **P5:** “Implement ticket listing/search/edit and password-reverified soft deletion. TicketNumber must remain immutable; include search by joined charged ViolationID, incident date and location.”
- **P6:** “Implement all 10 exact case-study reports in a single ReportsForm; render into DataGridView and export the **displayed** results to PDF. Include report-by-report verification.”
- **P7:** “Add exception-handling verification, safe error logs, invalid-input tests, repeatable demo seeding, publish instructions, backup/photo-folder procedure, and validate final acceptance checklist.”
- **P8:** “Only after approval and full regression tests, add a simple dashboard and structured activity log without changing core record integrity.”

### 6.3 Initial acceptance-test checklist

| ID | Scenario | Expected |
|---|---|---|
| AT-01 | Login using seeded active account | Success; identity shown |
| AT-02 | Login using wrong password | Error; no session |
| AT-03 | SQL service stopped at launch | Retry dialog; app does not crash unexpectedly |
| AT-04 | Create driver with accepted regular license format | Saved once |
| AT-05 | Create duplicate license number | Rejected by UI and SQL |
| AT-06 | Search drivers by exact age | Correct DOB-based results |
| AT-07 | Create vehicle with nonexistent owner's license | Rejected |
| AT-08 | Search vehicles by owner's license | Matching vehicles found |
| AT-09 | Create enforcer with duplicate badge | Rejected |
| AT-10 | Ticket driver differs from registered owner | Allowed and both identities retained |
| AT-11 | Ticket with two violations | Two TicketViolations rows; total=sum snapshots |
| AT-12 | Ticket without charges | Rejected |
| AT-13 | Ticket location outside Manila | Rejected |
| AT-14 | Duplicate TicketNumber | Rejected, including if original is soft-deleted |
| AT-15 | Modify catalog fine after ticket saved | Existing charge's recorded fine unchanged |
| AT-16 | Attempt to edit TicketNumber | Not possible |
| AT-17 | Soft delete with wrong password | Rejected |
| AT-18 | Soft delete with correct password | Marked deleted; hidden from ordinary search; history present |
| AT-19 | Disable driver/enforcer referenced by ticket | Historical ticket remains readable |
| AT-20 | PDF export for each of ten reports | Ten valid PDF files with matching displayed data |
| AT-21 | Cancel image selection or choose unsupported image | Cancel has no effect / invalid image safely rejected |
| AT-22 | Simulate SQL error while writing ticket | No partially saved header/charges |
| AT-23 | Predefined personnel search by ID and last name | Matches; no Create Account option |
| AT-24 | App restart with stored photo and tickets | Photo link resolves; tickets persist |

### 6.4 Demonstration script

1. Start SQL Server, open application, log in as one of the predefined Agency Personnel accounts.
2. Show personnel directory search; note there is no account creation screen.
3. Search a driver by license, last name and calculated age.
4. Show a vehicle with a registered owner different from a sample violating driver.
5. Show catalog of violations and a registered traffic enforcer.
6. Encode one Manila physical ticket with **two charges**, one optional photo, date/time, and three flags; confirm calculated total.
7. Attempt a duplicate TicketNumber and out-of-Manila location to show validation.
8. Search saved ticket by number, violation ID, date and location.
9. Demonstrate soft-delete password confirmation with fictional demo records.
10. Generate each of the ten mandatory reports; export a sample PDF and open it.
11. Point out logged exceptions, local photos, SQL Server persistence, and documented limitations.

### 6.5 Delivery files

- Windows Forms solution/source code and SQL schema/seed scripts.
- Published runnable `.exe` for the demonstration laptop.
- `System_Planning_Analysis.md` (this document), professor's PDF, ERD, use-case diagram, and flowcharts.
- Readme: prerequisites, SQL instance name, database setup, seed-account provisioning, run/publish steps, manual backup.
- Test checklist with actual pass/fail notes and demonstration dataset.
- Later: Codex can convert this Markdown into a styled PDF, preserving **[CS]/[AG]/[DES]/[DEF]** distinctions and rendering the Mermaid/PlantUML diagrams.

---

# 7. TRACEABILITY AND REFERENCE MATERIAL

## 7.1 Case-study requirement traceability

| Original case-study item | Planning location | Planned implementation |
|---|---|---|
| Drivers profile fields | §3.2.3 | `Drivers`, Driver form |
| Vehicle fields incl. Owner License No. | §3.2.4 | `Vehicles`, owner FK to Driver LicenseNumber |
| Violation fields | §3.2.5 | `Violations` |
| Agency Personnel fields | §3.2.6 | `AgencyPersonnel`, directory |
| Driver Violations fields | §3.2.9–10 | `Tickets` + `TicketViolations` + joins |
| Ten summary lists | §2.3 | `ReportsForm` and PDF |
| Driver search | §2.2 | `DriversForm` |
| Vehicle search | §2.2 | `VehiclesForm` |
| Personnel search | §2.2 | `PersonnelDirectoryForm` |
| Driver Violations search | §2.2 | `TicketsForm` joined to `TicketViolations` |
| MS SQL + C# | §5 | SQL Server + WinForms .NET 8 |

## 7.2 Public reference websites (for research, **not** identical systems)

1. **LTO LTMS public portal** — https://portal.lto.gov.ph/ords/f?p=1200:HOME — example of official LTO licensing and vehicle-registration information and high-level system navigation; *not* the Manila-TMO desktop software.
2. **PSA Philippine Standard Geographic Code** — https://psa.gov.ph/classification/psgc — the official geographical data/masterlist source; the 30 September 2026 release provides a versioned dataset and City of Manila code `1380600000`.
3. **PSA PSGC summary** — https://psa.gov.ph/classification/psgc/summary — official reference for geographic hierarchy.
4. **LTO driver-license regulatory document** — https://www.lto.gov.ph/wp-content/uploads/2023/09/IRR-RA10930.pdf — reference distinguishing Professional/Non-Professional DL classification from DL Codes (drivable vehicle categories).

External resources inform **implementation choices**; they do not override the professor's PDF or automatically supply valid local ordinance fines. Record when a downloaded PSGC dataset was obtained and which version it represents.

## 7.3 Risks and mitigations

| Risk | Mitigation |
|---|---|
| Scope creep from dashboard, full staff admin, payments | Defer/exclude; protect P0–P7 |
| Case-study license format conflicts with realistic format | Disclose D-01; keep input validation configuration clear |
| Student/Conductor identifier patterns uncertain | Do not falsely impose regular DL regex; validate by documented credential type |
| External location API unavailable during demo | Preload official versioned PSGC data into SQL |
| SQL service stopped | Startup Retry + visible setup checklist |
| Missing photos after DB restore | Manual backup of photo folder plus SQL DB |
| Fine schedule not supplied by professor | Fictional sample fines clearly marked; don't claim legal accuracy |
| Ticket with partially inserted charges | SQL transaction + rollback tests |
| Personnel accounts hard-coded insecurely | One-time secure provisioning, salted hashes, no plaintext source credentials |
| Ambiguous report “City/Municipality” | State interpretation D-07 and keep logic replaceable |
| Editable master values alter historical ticket display | Immutable ticket number, charge snapshots; master deletes disabled/deactivation only |

## 7.4 Final scope freeze (Version 1.0)

**Implement first:** required five modules, case-study searches and ten lists, approved ticket workflow, login, enforcer CRUD, image attachment, Manila restriction, PDF export, validation/exception handling.  
**Do not implement yet:** Dashboard, Activity Log, Admin/RBAC, in-app account creation, payments, live PSGC dependency, ownership transfer history, automatic backup, cloud/network deployments.

**Design checkpoint:** Before coding, confirm how to validate identifiers for **Student Permit** and **Conductor's License** and disclose the regular driver's license format deviation to the professor. Neither issue should block building the core database, forms, or standard driver/ticket workflows.

---

*End of planning baseline. Implement changes through explicit document revisions, not silent schema drift.*

# Manila-TMO Driver Violations Management System

Event-Driven Programming coursework in C# Windows Forms (.NET 8) and local SQL
Server. **P0-P6 are implemented; P6 is published and merged into main. P7-A/B/C
and P7-D documentation/automated verification are complete. The owner accepted
the listed published-app checks; the full live write rehearsal remains pending
separate approval. P7 is not yet declared fully accepted.**
The current P7 work and owner UI customizations remain uncommitted. See
[current status](docs/PROJECT_STATUS.md) and [P7 verification](docs/P7_VERIFICATION.md)
for actual results and remaining manual/operational checks.

Operational guides:

- [Database setup and existing-installation checks](docs/DATABASE_SETUP_GUIDE.md)
- [Manual SQL/photo backup and isolated restore](docs/BACKUP_RESTORE_GUIDE.md)
- [Fictional demonstration-data readiness](docs/DEMO_DATA_READINESS.md)
- [Executable installation and publishing](docs/DEPLOYMENT_GUIDE.md)
- [Capstone delivery index and exact release checksum](docs/CAPSTONE_DELIVERY.md)
- [Final acceptance checklist](docs/FINAL_ACCEPTANCE_CHECKLIST.md)
- [Demo script and separately gated write-rehearsal proposal](docs/DEMO_SCRIPT.md)

These guides do not authorize database writes, backup/restore or Git publication.
P7-D follows its [approved plan](docs/P7_D_PLAN.md). Fresh full regression passed
43/43 and package verification 11/11; the rebuild has 26 existing warnings and
zero errors. See [actual P7-D results](docs/P7_D_VERIFICATION.md). The 17-row
isolated write rehearsal still requires separate approval. Optional P8 remains
unauthorized. Preserve existing records, photographs and owner-designed forms.

The professor's [case study](docs/Case_Study_7.pdf) defines the course requirements;
[the approved plan](docs/System_Planning_Analysis.md) defines implementation decisions.
[The handoff](docs/CODEX_START_HERE.md) defines the phase workflow. See
[requirements traceability](docs/P0_REQUIREMENTS.md) and [actual verification results](docs/P0_VERIFICATION.md).

## What runs now

Ticket Entry has five tabs: Ticket & persons, Place & time, Charges, Photo (optional),
and Review & Save. Choose one JPEG/PNG up to **5 MiB (5,242,880 bytes)**, 25 million
pixels and 10,000 pixels per dimension. Choose/Replace and Remove affect the unsaved
draft; Cancel or an invalid replacement retains the previous selection. Saving
without a photo remains supported. Validated bytes are captured immediately, so
moving the original later does not change the reviewed image.

The managed photo root is `%LOCALAPPDATA%\ManilaTMO\TicketPhotos`; SQL stores only a
generated relative filename. A ticket can be successfully saved while its photo
finalization is pending: use **Check photo** on the Photo tab, not another Save.
After restart, reconstruct the original ticket details and use **Check saved ticket**
to reconcile it. Missing/corrupt media does not invalidate the stored ticket.
Uncertain files are retained for recovery; there is no automatic orphan purge.

Photos are local to the Windows profile. SQL backup does not include them: back up
the photo folder separately (including `.staging`/`.pending` if present). There is
no automatic synchronization, backup or photo-history browser. P5 supports keeping,
removing or replacing a saved ticket's photo reference while retaining old image
files; see [P5 verification](docs/P5_VERIFICATION.md).

A C# .NET 8 Windows Forms window checks the local SQL Server connection at startup.
Success opens the personnel Login form; failure offers **Retry** and **Exit**. Retry reloads the
configuration and opens a fresh connection. Checks are asynchronous, duplicate
clicks are disabled, and closing cancels an active check.

Predefined personnel log in using the existing P1-B passwords; Main displays their
identity. Logout clears session and returns to an empty Login; closing exits cleanly.
Login retains the owner's artwork; Main retains editable poster/banner PictureBoxes.
Agency Personnel, My Profile, Drivers, Vehicles, Violations, Traffic Enforcers,
ticket recording/search/details/editing/password-confirmed soft deletion and the
Report Center are available. Dashboard and Activity Log remain deferred.

The read-only directory searches actual personnel by exact Personnel ID Number or
partial Last Name. Empty search/Show all displays all personnel, including inactive
records. My Profile shows the signed-in identity and permits only that person's
contact/address edits. Select Region, City/Municipality and Barangay from the local
nationwide geography; supply a four-digit ZIP. Save validates fields and detects
concurrent edits; Reload discards unsaved changes after confirmation. Logout closes
both windows. Failed or interrupted saves require reloading to check stored values.

The application uses the local SQL Server **ManilaTMO** database. Profile saves
update allowed fields and UpdatedAt; account identity/passwords and other personnel
cannot be edited. There is no staff registration or account administration.
P6 provides all ten mandatory reports with filters, grids, PDF preview and export.
See [P6 verification](docs/P6_VERIFICATION.md),
[database setup](docs/DATABASE_SETUP_GUIDE.md) and [P2 verification](docs/P2_VERIFICATION.md).

Drivers supports registration, view/edit and confirmed deactivation. Search by
exact license/permit number, partial last name and calculated age; combined filters
use AND. Use Active/Inactive/All to retain access to historical records. A saved
license number cannot change. Select nationwide Region, Province where applicable,
City/Municipality and Barangay; complete the separate street and ZIP fields.
Professional/Non-Professional use the approved A00-00-000000 project pattern;
Student/Conductor identifiers use a documented provisional character/length rule,
not official LTO verification. Age is calculated from DOB using the Manila date.
Inactive records are view-only; deactivation preserves vehicle/ticket references.

Both new forms are easy to refine using View Designer in Visual Studio. Layout,
styling, named controls and explicit grid columns live in the Designer files;
business logic remains separate. Use Document Outline to edit rootLayout and the
field/search/action containers. Retain names, event handlers and column bindings
when changing appearance. Details, owner review and verification limits:
[P3-A verification](docs/P3_A_VERIFICATION.md).

The driver grid uses the Designer component `driversBindingSource`, typed to
`DriverRecord`, with eight explicit columns. Keep its DataSource and the columns'
DataPropertyName bindings when refining appearance. A missing-column regression
was repaired on 27 November and verified by saving/reopening in Visual Studio.
Rebuild before running; `--drivers-ui` checks visible cell values and disposal,
and `--drivers-ui-sql` checks the grid against existing local data without writes.

Vehicles supports registration, view/edit and confirmed deactivation. Search by
exact plate number, exact owner license/permit number, or both, with Active/Inactive/All
status. Registration requires finding an existing active driver as the owner.
Changing the lookup input clears that selection; the database rechecks eligibility
on Save. The owner cannot change after registration. Plates are trimmed and saved
in uppercase, accept 1–20 printable ASCII characters including a letter or digit,
and retain interior spaces/punctuation. No universal plate mask is imposed.
Plate corrections are allowed only before any ticket references the vehicle;
deleted tickets also protect the plate. Type, color and make remain editable on
active vehicles even if their owner becomes inactive. Deactivation retains history.

Open `VehiclesForm.cs` and `VehicleEditForm.cs` with **View Designer**. Select named
controls through Document Outline; edit their text, size, layout, docking, fonts
and colors normally. The editor groups fields under `vehicleDetailsGroup` and
`registeredOwnerGroup`; the list's eight named grid columns retain explicit
DataPropertyName bindings. Preserve control names, event handlers and bindings.
Save and reopen Designer, then rerun `--vehicles-ui` after visual refinements.
The parameterless constructors do no database work; layout is separate from
services and SQL. See [P3-B verification](docs/P3_B_VERIFICATION.md).

P3-B verification passed 15 service, 20 SQL and 12 UI groups with existing data
preserved. The older application seed comparison flags current driver mobile/status/
timestamp differences from the original demo values; constraints and both setup-tool
verifiers pass. These existing differences were retained, not reset.

## Structure

```text
ManilaTMO.sln
src/ManilaTMO.WinForms/
  Program.cs                        Startup, composition, exception handlers
  Forms/                            Windows Forms controls and events
  Services/                         Application workflow and safe results
  Data/                             SQL repositories, transactions and read-only reports
  Models/                           Results and authenticated identity
  Configuration/                    JSON settings loading and validation
  Infrastructure/                   Technical exception logging
  appsettings.json
tests/ManilaTMO.SmokeTests/           All implemented module, UI, SQL and PDF checks
tools/ManilaTMO.DatabaseSetup/       Guarded reference import/account provisioning
docs/                               Original requirements and milestone notes
```

One application project with separate folders follows the educational option in
plan section 5.1. Form events call the service; only the data folder executes SQL.
The ten-table database schema and setup scripts are in database/.

## Prerequisites

- Windows and Visual Studio 2022 with **.NET desktop development** and the **.NET 8 SDK / targeting tools**.
  Use an updated VS 2022 installation. .NET 8 requires VS 2022 17.8 or newer;
  SDK 8.0.4xx requires 17.11 or newer. See Microsoft's
  [SDK and Visual Studio compatibility table](https://learn.microsoft.com/en-us/dotnet/core/porting/versioning-sdk-msbuild-vs).
- SQL Server Express or Developer installed locally and running. SSMS is its
  management client, not the SQL Server service.
- Your Windows user must be permitted to connect to the local instance and `ManilaTMO`.
- Internet access for the initial NuGet restore. The project pins
  [Microsoft.Data.SqlClient 6.1.7](https://www.nuget.org/packages/Microsoft.Data.SqlClient/6.1.7)
  and QuestPDF 2026.9.2; PdfPig 0.1.16 is test-only. Runtime operations are local.
  Preserve native PDF dependencies, fonts and [license notices](docs/THIRD_PARTY_NOTICES.md).

## Open in Visual Studio 2022

1. In **Visual Studio Installer**, modify **Visual Studio 2022** and select
   **.NET desktop development**. Ensure the .NET 8 SDK/targeting tools are installed.
2. Open **Visual Studio 2022** explicitly. Choose **Open a project or solution**.
3. Select `C:\Users\A. Alberto\Documents\ManilaTMO\ManilaTMO.sln`.
4. In Solution Explorer, right-click **ManilaTMO.WinForms** and choose
   **Set as Startup Project**. The smoke-check console is not the application.
5. Open `src/ManilaTMO.WinForms/appsettings.json`; adjust the local instance if needed.
   Keep `Database=ManilaTMO` for the current installation. The setup CLI remains
   fixed to `.\SQLEXPRESS`; see the setup guide before choosing another instance.
6. Right-click the solution and select **Restore NuGet Packages**, then
   **Build > Build Solution** (`Ctrl+Shift+B`).
7. Run using **Debug > Start Without Debugging** (`Ctrl+F5`), or `F5` for debugging.
   Connection success opens Login; use a predefined username and its privately
   provisioned password. If connection fails, follow the guidance and Retry.
8. To edit layouts, right-click `Forms/ConnectionCheckForm.cs`, `LoginForm.cs` or `MainForm.cs` and choose
   **View Designer**. The parameterless constructor performs no database work.

For future poster assets, select `loginPosterPictureBox`, `mainBannerPictureBox`
or `mainPosterPictureBox` in Designer and assign its Image resource. Keep SizeMode
as Zoom to preserve image proportions. See the P2-B verification report for layout
locations and suggested artwork proportions; existing logo/icon assets are retained.

The repository uses a conventional `.sln`, C# 12 and `net8.0-windows`, with no SDK-10
pin. The verification machine has SDK 10 and VS 2026, not VS 2022; consult the
verification record for the distinction between CLI-tested and IDE-tested results.

## Build and run from PowerShell

```powershell
Set-Location 'C:\Users\A. Alberto\Documents\ManilaTMO'
dotnet restore ManilaTMO.sln
dotnet build ManilaTMO.sln --configuration Debug --no-restore
dotnet run --project src/ManilaTMO.WinForms --no-build
```

The default executable is `src\ManilaTMO.WinForms\bin\Debug\net8.0-windows\ManilaTMO.exe`.
It requires the .NET 8 Desktop Runtime when run without the SDK.

## P3-C catalog and form editing

Violations supports add/view/edit/deactivate with literal code/name search,
category and Active/Inactive/All filters. Press Search to apply filters; Clear
resets them. Previous/Next browse 50 rows per page, ordered by code and ID.
Open View/Edit to see the full description. Inactive definitions remain readable.
Referenced codes are protected, while current fine/name edits leave historical
ticket charge snapshots unchanged. Enter PHP with digits and a decimal point,
up to two decimals; no currency symbol or thousands separator is accepted.

Open `ViolationsForm.cs` or `ViolationEditForm.cs` in Visual Studio Designer.
Named controls, layout tables, explicit columns, typed BindingSource and `.resx`
files support manual styling. Keep names, event handlers and DataPropertyName
bindings intact. After saving/reopening Designer, rebuild and run `--violations-ui`.
Inactive description controls are read-only but remain scrollable/selectable.

P3.5 imported 52 reviewed coursework reference definitions and retained three
fictional demo definitions inactive. These are not certified current Manila
ordinance penalties. See [catalog provenance](database/p3-5/README.md) and
[P3-C verification](docs/P3_C_VERIFICATION.md) for earlier module evidence.

## Local connection configuration

The committed default uses `Server=.\SQLEXPRESS`, Windows authentication,
`Database=ManilaTMO`, and a five-second connection timeout. JSON represents a single
backslash as `\\`. For a default instance use `Server=.`; for LocalDB, if installed,
use `Server=(localdb)\MSSQLLocalDB` with the same JSON escaping.

Only local server aliases, this computer's name, loopback IPs, and named LocalDB
instances are accepted. SQL passwords, remote targets, database attachment and
unbounded timeouts are rejected. Connections require a timeout of 1 to 30 seconds.
`Encrypt=True;TrustServerCertificate=True` permits the local development instance's
self-signed certificate. Certificate trust is restricted by this application's
local-only configuration policy; this is not a remote deployment configuration.

`appsettings.json` is copied beside the executable during build/publish. To fix a
**running** app, edit the copy beside that executable and click Retry. For a durable
project change, edit the source copy and rebuild. The app does not start or stop SQL
Server, and it never repairs or creates a database automatically.

## Exception logging

Handled connection/configuration errors and unexpected UI/process/task exceptions
use `%LOCALAPPDATA%\ManilaTMO\Logs\errors-yyyy-MM-dd.log`.
Logs include timestamp with offset, operation, exception type, HRESULT, stack trace,
and SQL error number/state/class when available. Raw exception messages, exception
Data, credentials and connection strings are deliberately omitted to avoid logging
input values. Use the safe UI message plus SQL error number for diagnosis.

If the log folder cannot be written, the UI reports that diagnostic logging failed;
the logger does not throw a second I/O error. Unhandled UI/startup failures are
reported and close the application. Fatal process failures cannot always recover.
These are technical error files, not the deferred personnel Activity Log.

## Verify P0

```powershell
dotnet run --project tests/ManilaTMO.SmokeTests --no-build
dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --sql --sql-failure
```

The test executable exits nonzero on failure. It is a small console smoke harness,
not a `dotnet test`/Test Explorer project. Test files go under ignored
`tmp\smoke-tests\`. `--sql` probes the source configuration; `--sql-failure` probes
an unavailable loopback port with a one-second timeout, without stopping SQL Server.

For a manual Retry check, temporarily change **only the output copy** to
`Server=tcp:127.0.0.1,1;...;Connect Timeout=1;...`, keeping other settings unchanged.
Launch the app, confirm a friendly failure and a diagnostic file, restore the output
copy from the source, then click Retry. Verify success without restarting. Also
verify Exit and closing during a pending attempt. Do not change or stop a shared
SQL service solely for this test.

P3-D provides Traffic Enforcer registration, badge/name search, editing and
deactivation. Forms remain Designer-editable. After a Designer save/close/reopen,
run the full rebuilding regression gate; a build alone cannot detect lost grid
columns. Preserve control names, event handlers, typed BindingSource components
and DataPropertyName bindings.

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File tools/Test-ImplementedModules.ps1 -IncludeReadOnlySql
```

The gate never runs SQL mutation suites. Rollback-only and durable SQL packages
need separate approval; earlier approvals are not reusable execution permission.

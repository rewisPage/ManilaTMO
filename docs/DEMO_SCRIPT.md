# Capstone demonstration script

P7-D, 9 December 2026 (Asia/Manila). Target duration: approximately 20-25 minutes
for the read-only walkthrough, with a separately approved 10-15 minute write
rehearsal. Timing is a proposed agenda, not a measured rehearsal result.

The owner reports successfully completing the published EXE's private login,
navigation/searches, stored-photo viewing, report previews/PDF saving and
logout/restart on 9 December. This is owner-reported acceptance; no timed live
create/edit/delete rehearsal or specific ten-report manual checklist is inferred.

## Before presenting

Use the unchanged [P7-C release](CAPSTONE_DELIVERY.md#release-identity). Check its
checksum, extract the whole folder into a new short path, and follow the
[deployment guide](DEPLOYMENT_GUIDE.md). Use the intended Windows profile, existing
local database and private predefined credentials. Do not show passwords, account
hashes, private logs or personal records. The owner selects classroom-safe rows
and photos; source demo names do not make every current record fictional.

Have the [acceptance checklist](FINAL_ACCEPTANCE_CHECKLIST.md),
[setup guide](DATABASE_SETUP_GUIDE.md), [backup guide](BACKUP_RESTORE_GUIDE.md) and
new writable PDF destination ready. Do not stop SQL Server, seed/reset data,
recover pending photos, or rerun historical durable test scripts for the demo.

## Read-only walkthrough

| Time | Presenter action | Expected result / explanation |
| --- | --- | --- |
| 0-2 min | Introduce scope; launch packaged EXE and privately log in | One-PC WinForms/SQL system; five course modules plus approved supporting features; identified personnel session |
| 2-4 min | Search personnel by ID and surname; view My Profile | Correct directory results; no account-registration screen; close profile without saving |
| 4-7 min | Search drivers by license, surname and calculated age; search vehicles by plate and owner license | Visible populated columns; DOB-derived age; registered owner differs conceptually from offending driver |
| 7-9 min | Browse violations and traffic enforcers | Show current fine and active/inactive state; distinguish enforcer from encoding personnel; no edits |
| 9-12 min | Search a display-approved ticket by number, charged ViolationID, incident date and location; open details/photo | One ticket can contain multiple charges; total is the sum of recorded fines; immutable number; stored photo read without recovery |
| 12-20 min | Display all ten reports in checklist order; apply representative filters; preview/save to new filenames | R-02 means residential city; R-09/10 mean one charge per row; PDF includes all applied rows/pages; current catalog versus historical fines remain distinct |
| 20-23 min | Close preview, log out, log in again and reopen the chosen ticket/photo | Session clears; stored record and finalized image remain available |
| 23-25 min | Explain setup, paired backup, tested package and limitations; show evidence index | SQL is separate from EXE; photo tree needs its own backup; actual results distinguished from unperformed recovery/clean-machine tests |

For the 52-definition catalog, use the actual count observed on the day; do not
force data to match a prior run. Ages and report timestamps also depend on the
Manila date. Show all ten reports; select a few exports for the timed presentation,
while automated verification independently checks the PDF content of all ten.

If a search is empty, check filters/status and the chosen demonstration record;
do not create records to repair the presentation. If SQL fails, show Retry and
consult the guide without changing services/permissions. If a photo is unavailable,
retain it and explain the limitation rather than using recovery/cleanup. On an
uncertain save in an approved write rehearsal, stop and reconcile; never blindly
submit again. Use another new PDF filename after an export destination failure.

## Proposed isolated write rehearsal - separate approval required

This is the concrete additional operation proposed for approval, not an executed
script or permission inherited from P4/P5. No new database, table or schema is
needed. Use only the existing `.\SQLEXPRESS / ManilaTMO_P4A_CommitVerification`,
subject to read-only identity/schema checks before any writes. If unavailable or
incompatible, stop; do not create, restore or repair it automatically.

Use a new extraction at `tmp/p7-d/rehearsal-20261209-a/App/`. Change only that
copy's adjacent `appsettings.json` to the named verification database, retaining
Windows authentication/encryption. The original package and application database
remain unchanged. This configuration change is part of the separate approval.

### Exact fixture and mutation budget

| Resource | Proposed new rows / permitted actions |
| --- | --- |
| Drivers | Two fictional active records: licenses `Z77-70-000001` and `Z77-70-000002`; names `Alon Rehearsal` and `Bituin Rehearsal`; no update/deactivation of existing drivers |
| Vehicles | One active vehicle, plate `P7D-DEMO-A`, owned by the first new driver; tickets use the second new driver |
| TrafficEnforcers | One active fictional record, badge `P7D-ENFORCER-A` |
| Violations | Two active fictional definitions `P7D-DEMO-A` and `P7D-DEMO-B`, marked rehearsal-only, PHP 100.00 and PHP 250.00; later change only the new A definition to PHP 125.00 to demonstrate snapshot preservation |
| AgencyPersonnel / UserAccounts | One new fictional personnel `P7D-PERSON-A` and account `p7d.rehearsal.a`, using supported salted hashing and private interactive password entry; no existing credential changes |
| Tickets | Exactly three new tickets: `P7DEMO-20261209-A-SEARCH`, `P7DEMO-20261209-A-EDIT`, `P7DEMO-20261209-A-DELETE`; each has two charges, Manila location and nonfuture incident time |
| TicketViolations | Six new charge rows; retain their PHP 100.00/250.00 snapshots after catalog edit; no remove/re-add exercise in this bounded run |
| Existing lookups | Read eligible existing license types and one real Manila barangay; no lookup insert/update |
| Photos | No new photo attachment, replacement, removal or recovery; all three new tickets have NULL photo references; photo behavior is covered by current read-only acceptance and synthetic tests |

Total new rows: **17** (eight master/account rows, three tickets, six charges).
Additional allowed changes are one new catalog amount/UpdatedAt, one new EDIT
ticket's remarks/UpdatedAt, and the new DELETE ticket's soft-deletion metadata.
SQL identity counters may advance, including on failed attempts. No original row
may be updated; no hard delete, cleanup, reseed, account reset or fixture overwrite.

Before approval execution, resolve eligible lookup IDs and capture all three
existing databases' fingerprints plus the whole photo-tree inventory. Check every
proposed business key, including all deleted tickets, for collisions. Any collision
or unexpected state stops this run; a different suffix requires an updated proposal.
Record exact fictional field values in the reviewed fixture manifest, with no
password or individual password hash in public evidence. A narrow rehearsal helper
would require separate reviewed implementation; current setup/test allowlists must
not be widened, and old durable scripts must not be invoked.

The actual production EXE uses the Windows profile's photo root regardless of
database. Choosing no-photo fixtures prevents this proposal from implying isolated
photo storage. Do not select Check photo/Check saved ticket or touch original images.
Test artifacts/PDFs go to `tmp/p7-d/rehearsal-20261209-a/Outputs/` only if absent;
retain the new database rows and files afterward. No deletion is authorized.

### Live sequence after separate approval and fixture preparation

1. Privately authenticate to the rehearsal copy. Confirm target and new identities.
2. Create SEARCH with two charges, different driver/owner and no photo. Expect
   exactly two charge rows and PHP 350.00 total; reopen to verify persistence.
3. Attempt duplicate SEARCH, no-charge and invalid-location scenarios on drafts.
   Expect no additional saved tickets. Do not bypass Manila-only selection controls;
   use retained automated evidence where the UI prevents constructing the input.
4. Create EDIT and DELETE with the same two charges. Search all required criteria.
5. Change only the new A catalog definition to PHP 125.00. Reopen all three tickets:
   recorded A remains PHP 100.00 and totals remain PHP 350.00.
6. Edit only EDIT remarks; confirm immutable TicketNumber and unchanged charges.
7. Try an incorrect private password on DELETE, then the correct password. Expect
   first attempt unchanged; second soft-deleted, hidden from ordinary reports,
   retained with both charge rows and deletion actor/time. Duplicate number remains
   unavailable. Do not create a replacement ticket in this bounded run.
8. View all ten reports, confirm SEARCH/EDIT each contribute two charge rows and
   DELETE contributes none to ordinary charge reports. Save PDFs to new paths.
9. Log out/restart and check retained visible tickets. Compare every original row
   in all databases and every original photo byte; count only the approved additions
   and new-row changes separately. Stop on mismatch without attempting repair.

The owner approved and completed a shortened core version on 10 December 2026.
Screenshots and SELECT-only preservation results are recorded in
[P7-D verification](P7_D_VERIFICATION.md). The ten-report live export segment
was omitted at the owner's request; do not describe it as performed.

# Demonstration-data readiness

P7-B, 9 December 2026 (Asia/Manila). This is a preparation strategy and evidence
map, not permission to seed, edit or delete database records. Actual P7-B checks
are in [P7_B_VERIFICATION.md](P7_B_VERIFICATION.md). Live rehearsal is P7-D.

## Three distinct data sources

| Source | What it establishes | What it does not establish |
| --- | --- | --- |
| Checked-in P1-B fixtures | Explicitly fictional Demo people, vehicles, enforcers, two predefined account mappings and DEMO-T001 with two charges | A copy of current owner data, current passwords or optional photos |
| Approved P3.5 JSON/SQL | Five plus forty-seven reviewed national LTO coursework reference definitions; three original demos retained inactive | Certified current Manila ordinance penalties or an automatic legal fine calculator |
| Existing owner/runtime data and earlier durable test fixtures | Preserved history, images and completed-phase evidence | Permission to reuse, modify, delete or rerun these fixtures |

Geography is the pinned PSA 2026-Q3 reference dataset, not fictional geography.
The case-study license wording and approved A00-00-000000 adaptation remain distinct.
Student/Conductor identifier rules remain provisional. No new rules or tables are
introduced for the demonstration. Earlier numeric-name records remain untouched;
P7-A validates any later explicit edited save.

## Scenario plan

| Scenario | Existing basis / prepared strategy | Execution boundary |
| --- | --- | --- |
| Personnel login/directory | DEMO-P001/demo.encoder01 and DEMO-P002/demo.encoder02; private provisioned passwords | Read-only account/hash-format check now; no provisioning/reset or password collection |
| Driver searches | Fixture licenses Z00-00-000001 and Z00-00-000002, surname Demo; age calculated from DOB on demonstration day | Preserve current active/inactive values; do not force original seed values |
| Vehicle/owner | DEMO vehicle records link an existing driver license | Show the registered owner separately from the offending driver |
| Enforcer lookup | Fictional DEMO enforcers, separate from authenticated personnel | Inspect active eligibility before selecting for a future new ticket |
| Catalog | 52 active reviewed references, three inactive fictional definitions expected by current exact-catalog tests | Preserve inactive demo history; qualify references as coursework, not certified Manila rates |
| Two charges and different driver/owner | DEMO-T001 originally charges DEMO-V01 and DEMO-V02 at PHP 100.00 + 250.00 = 350.00, in Manila | Current read-only check confirms retained snapshots and driver/owner difference; original catalog entries may be inactive |
| Search/edit/delete demonstration | Plan distinct fictional tickets for search-only, editable and deletable scenarios | Create only in a separately approved disposable/demo target; never sacrifice historical owner/test tickets |
| Photograph | Optional, newly created fictional/non-sensitive sample image for a future isolated ticket | No dependency on an owner's personal image; no copying or modification of current images in P7-B |
| Ten reports | Existing report service/UI/PDF integration checks cover all ten lists | Read current data; distinguish charge rows from ticket counts and catalog fines from recorded fines |
| Duplicate/soft-delete history | Existing synthetic and previously approved transactional test evidence | Future live exercise must use its approved fictional ticket; number remains permanently used |

Do not assume every current database row is fictional simply because original
fixtures were. The owner must select/approve a classroom-safe dataset before
showing personal information. Do not print private records into readiness evidence.

## Repeatability without resetting data

For a future approved isolated rehearsal, use a dated run identifier with a short
suffix and stable purpose labels, for example `P7DEMO-20261209-A-SEARCH`, `...-EDIT`
and `...-DELETE` (all within the existing 40-character ticket limit). Check all
tickets, including deleted ones, for collisions first. Each new run gets a fresh
identifier; never reuse a deleted number or change an immutable saved number.

Choose eligible fictional driver, vehicle and enforcer, a real imported Manila
barangay, a clearly fictional street description, an incident time no later than
the current Manila time and at least two active approved catalog definitions.
Record the selected current amounts before saving and compare the resulting
recorded names/fines and total. Do not hard-code assumed SQL identity numbers or
reactivate the three retired definitions to make new-ticket selection work.

Reserve separate records for edit/delete so a later report/history demonstration
still has a visible two-charge ticket. Deletion is password-confirmed soft deletion;
wrong-password demonstration uses the owner's private local entry, never chat.
Existing snapshots survive catalog changes; do not edit the owner's catalog merely
to demonstrate that rule. Use isolated authorized fixtures if that live scenario
is required.

No new seed script is necessary for the current documentation/read-only scope.
If repeatable fixture creation is later requested, first approve its exact target,
insert/update/delete scope, identity effects, photo paths and preservation checks.
An idempotent script would retain exact matches and stop on conflicts; it must
never reset the owner database. Historical P4/P5 commit scripts are not reusable
demo provisioning commands and their prior approvals do not carry forward.

## Evidence and remaining work

P7-B verifies source dataset/provisioning contracts, current schema/reference and
catalog state, regression behavior and preservation. Source scripts do not recover
later owner records/photos; use the [paired backup guide](BACKUP_RESTORE_GUIDE.md).

Actual clean setup, private manual login, new demo ticket/photo creation, live
edit/delete rehearsal, backup creation/copy and isolated restore remain unexecuted
unless individually recorded otherwise. P7-C publishing and P7-D final acceptance
must not be represented as completed by these readiness documents.

# P2-C plan — Agency Personnel directory, My Profile and final verification

21 November 2026 (Asia/Manila).

**Implementation approved on 21 November 2026.** After first requesting the plan,
the owner stated "I approve implementing the P2-C plan." Implementation and
automated verification are now complete; the owner subsequently confirmed opening
and checking both new forms and that they work. See
[P2_C_VERIFICATION.md](P2_C_VERIFICATION.md) for actual results and manual limits.
No P3 work or Git publication is authorized by this plan.

## Reviewed baseline and requirements

- Clean working tree on `P2-B`, HEAD `7973afc` (publication record following
  implementation checkpoint `08b918a`); local tracking reports `origin/P2-B`.
  No live remote query was made for this planning review.
- Reviewed the original pasted P2-C section, project instructions/status/changelog,
  P2-B plan/verification, current navigation/session/data access and schema.
- Re-read `Case_Study_7.pdf`: personnel number, first/middle/last names, full address,
  mobile/landline/email and searches by personnel number and last name are [CS].
- `System_Planning_Analysis.md` FR-003/FR-004, D-06 and UC-06/UC-13 specify the
  read-only directory and restricted own-profile editor [AG]. Nationwide home
  addresses remain supported. The personnel summary report belongs to the later
  reporting phase; this directory is not an implementation of that report.
- Preserve C# WinForms .NET 8, Forms/Services/Data/Models separation, predefined
  accounts, P0 connection Retry, P2-A authentication and P2-B lifecycle.
- Preserve owner Login artwork/StretchImage, original checker branding, all
  resources and the two Main poster/banner placeholders. No new artwork is needed.

## Proposed behavior

### Read-only Agency Personnel directory

Enable the existing Main **Agency Personnel** navigation button and open an owned,
Designer-compatible `PersonnelDirectoryForm`. Keep Main as the authenticated shell;
closing the directory returns to Main. Reuse an already open directory rather
than create duplicate windows. Session end closes protected child windows.

Provide a search-field selector (**Personnel ID Number**, **Last Name**), search
text, Search, Clear/Show all and a read-only DataGridView. Empty search loads all
personnel. Personnel number uses a trimmed exact match (maximum 20 characters);
last name uses a trimmed literal contains match (maximum 60 characters).
Escape SQL LIKE metacharacters so `%`, `_` and `[` are literal search characters.
Use the existing database collation for case/accent behavior and stable ordering
by last name, first name and personnel number. Show loading, no-results and safe
failure/retry feedback; prevent overlapping queries and ignore stale completions.

Read actual `AgencyPersonnel` rows joined to `GeographicLocations`. Display the
business personnel number, first/middle/last names and suffix, complete formatted
address including ZIP, mobile, landline, email and active status. Include inactive
personnel in this directory; status is informational. No account hashes, internal
database keys or credential data appear in the grid. Disable row editing, adding
and deleting. There is no Add Personnel, registration or account-management action.

### My Profile

Enable Main **My Profile**, opening one owned `MyProfileForm`. Read the current
personnel from the authenticated session. Display personnel number/name and the
signed-in username as non-editable identity details; never permit changes to
names, IDs, username, password or active status.

Permit these existing fields only:

| Field | Validation |
|---|---|
| HouseNumber | Optional, at most 30 characters |
| StreetSubdivision | Required after trimming, at most 150 characters |
| GeographicLocationID | Required selection of an existing barangay |
| ZipCode | Exactly four ASCII digits; preserve leading zeros |
| MobileNumber / LandlineNumber | Optional, at most 25 characters; retain as strings and allow common phone punctuation |
| Email | Optional, at most 254 characters; validate a single email address without a display name |

Trim editable text and normalize empty optional fields to SQL NULL. Reject control
characters; phone values must contain digits and only supported phone punctuation
(spaces, `+`, `-`, parentheses and period), with no numeric conversion. These are
application validation choices, not claims that the case study mandates a phone
format. Keep validation in the service as well as user-friendly form feedback.

Use local `GeographicLocations` for cascading Region -> City/Municipality ->
Barangay selections. Include province in city display labels where present and
handle province-less entries such as NCR. Reset dependent selections when a
parent changes; resolve the existing selection when loading. No runtime PSGC
service or Manila-only restriction applies to residence addresses.

Provide Save, Reload/Discard changes and Close, with clear unsaved-change handling.
Disable duplicate saves, retain entered values on failure and show success only
after confirmed persistence. Refresh affected directory data after a successful
save. Closing/reloading a dirty form asks before discarding edits; session end
discards and closes without allowing that prompt to block logout.

## Service/data boundaries and integrity

- A `PersonnelService` handles session checks, validation, safe results and logging;
  repositories contain async SQL only. Forms never build SQL.
- Profile-read/save methods take no caller-selected personnel/account ID. The
  edit DTO contains only permitted fields. The service obtains the target from
  its authenticated session and verifies that the originating session is still
  current before dispatching work and accepting results.
- The repository uses explicit typed SQL parameters, bounded command timeouts,
  cancellation and the existing connection provider. Search-field choices map to
  fixed queries, never interpolated SQL identifiers.
- UPDATE only the seven permitted contact/address fields plus `UpdatedAt`, using
  session-derived personnel/account identity and an active-account/personnel
  predicate. Check the affected-row count. No schema, constraint, seed, credential,
  account or identity changes are proposed.
- Compare the original editable values in the UPDATE predicate to detect concurrent
  edits without adding a rowversion column or relying on second-resolution dates.
  On conflict, explain that the profile must be reloaded; do not overwrite silently.
  The service retains the original snapshot rather than trusting identity or
  concurrency information supplied by editable controls.
- Cancel pending child operations on session end/close and suppress late results.
  Coordinate save completion and logout so a new session cannot inherit a pending
  operation. A save already committed before logout remains a completed save;
  cancellation is not presented as a guarantee of database rollback.
- Use fixed safe UI messages and existing exception logging; do not log entered
  profile values, passwords or hashes. A failed/cancelled save with uncertain
  completion must advise reloading to check the stored state before retrying.

## Expected affected files

All source paths below are relative to `src/ManilaTMO.WinForms/`.

| Area | Proposed files |
|---|---|
| Models | New `PersonnelRecord.cs`, `ProfileEdit.cs`, `GeographicOption.cs`, personnel operation result/search types as needed |
| Data | New `IPersonnelRepository.cs`, `SqlPersonnelRepository.cs`, `IGeographyRepository.cs`, `SqlGeographyRepository.cs` |
| Services | New `PersonnelService.cs`; small `SessionContext.cs` changes only if required for safe operation lifecycle |
| Forms | New `PersonnelDirectoryForm` and `MyProfileForm`, each with `.cs`, `.Designer.cs`, `.resx` |
| Integration | `MainForm.cs/.Designer.cs`, `ManilaApplicationContext.cs`, `Program.cs` for navigation, dependency composition and child cleanup |
| Tests | New personnel service/SQL/UI checks under `tests/ManilaTMO.SmokeTests/`; update dispatcher, relevant P2-B assertions and test README |
| Handoff | Update this plan, `PROJECT_STATUS.md`, `CHANGELOG.md`, root README; create `P2_C_VERIFICATION.md` and final `P2_VERIFICATION.md` after implementation |

No production package, project architecture, database migration or account
provisioning change is planned. Keep original planning documents and existing
form artwork/resource contents intact. New forms use standard designer controls,
parameterless design constructors, responsive layouts and sensible tab order.

## Verification to execute after approval

1. Service checks: both searches and limits; blank/no-results; unauthenticated and
   stale-session rejection; own-profile mapping; field validation; allowed-field
   updates only; conflict/failure/cancellation; logout/relogin and late results.
2. SQL checks: actual directory joins/searches, literal wildcard/injection input,
   null mapping, nationwide geography, own-field persistence and invalid geography
   rejection. Exercise save conflicts and attempts to use another user's loaded
   profile across a session switch. Assert other personnel and all accounts remain
   unchanged. Verify production save API exposes no target-ID argument.
3. SQL writes use **new synthetic fixtures in rollback-only transactions on
   `ManilaTMO_P1A_Verification`**, guarded by an explicit scratch-write test flag.
   Do not update existing seeded rows or write to ManilaTMO during tests. Confirm
   rollback/residue and before/after account/personnel integrity; scratch identity
   counters may advance. Reuse the existing transaction-owned test seam pattern.
4. UI checks: directory is read-only, both searches, profile controls/read-only
   identity, validation/save feedback, child-window reuse/close, stale operations,
   logout with a child open, resizing and Designer construction/disposal. Review
   default/minimum-size captures without replacing owner artwork.
5. Run full `dotnet build ManilaTMO.sln --no-restore --no-incremental -c Debug`;
   existing `--auth`, `--auth-sql --allow-scratch-writes`, `--ui`, and
   `--sql --sql-failure` smoke modes, plus the new personnel test modes.
6. Run existing schema dictionary/SQL syntax checks, setup-tool self-test and
   read-only schema/seed verification for both databases. Run the populated-scratch
   regression script if applicable; never use the empty-database constraint runner
   against the populated scratch database.
7. Ask the owner for Visual Studio Designer checks of both new forms and private
   runtime checks of directory/profile identity for both predefined accounts,
   keyboard/resize/logout and preserved poster controls. Use automated scratch
   fixtures for persistence checks; do not ask the owner to alter demo data merely
   for verification. Do not request passwords or credential screenshots.
8. Record actual commands, counts, warnings, failures, evidence and manual limits
   in P2_C_VERIFICATION and consolidated P2_VERIFICATION. Prior build baseline was
   seven CS8600 warnings (four checker, three owner Login resource casts); this is
   historical evidence, not a new build result.
9. Inspect final diff/assets/schema scope, update handoff and stop. Obtain separate
   permission before committing/pushing. Do not begin P3.

## Planning verification

No application implementation, build, test suite, SQL connection/write or Git
mutation was performed for this planning work. Source/schema reads and `git status`,
`git log` and `git diff --check` completed. Initial PDF text output failed because
the console used CP1252; retry with UTF-8 output succeeded. PDF content was read
for requirements, without changing or assessing its page layout.

## Implementation notes

Small related models are grouped in `Models/PersonnelRecord.cs`; both repository
interfaces share `Data/IPersonnelRepository.cs`. `SqlPersonnelRepository` implements
personnel and geography access using one connection/command helper. No separate
geography service or SessionContext change was needed. Each child window owns a
session-bound PersonnelService and cancels it on disposal. Main accepts a service
factory; the production composition enables the two approved navigation buttons.
These file consolidations preserve the planned separation and behavior.

P2-C tests have dedicated `--personnel`, `--personnel-sql --allow-scratch-writes`
and `--personnel-ui` modes. Existing test modes and account/hash logic are retained.

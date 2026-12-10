# P7-A form input validation review

Date: 8 December 2026 (Asia/Manila). Owner requested review of every form's inputs
after finding that a new driver's name accepted numbers. This is a project
validation policy, not a newly asserted government naming or credential rule.

## Result and method

Reviewed the named Designer controls, runtime form handlers, service validators,
repository parameters/guards and existing negative tests. Added a 73-check P7-A
suite, including explicit field boundaries, and extended actual Driver/Enforcer
editor Save tests. See P7_A_VERIFICATION.md for executed runs and current status.
The tables distinguish write fields, search filters, selections and read-only
displays. Existing coverage is reused; each table row is not a claim of a separate
manual test of every possible input combination.

Personal first/middle/last names and suffixes now reject numbers (including
non-ASCII digits and numeric symbols), emoji, control/format characters and
punctuation-only input. They accept Unicode letters/combining accents, spaces,
apostrophes, periods, hyphens and middle dots. First/last names remain required;
middle names and suffixes remain optional. Jr., Sr. and Roman numeral suffixes
remain valid. Existing UTF-16 maximum lengths remain 60/60/60/15.

Validation runs on Save in the service and identifies each offending control
through the existing ErrorProvider. Typing and pasting are allowed; invalid data
cannot dispatch a repository write. Both new and existing records are validated.
No historical names are rewritten: an existing numeric name must be explicitly
corrected before saving that driver's/enforcer's edited record.

Search inputs remain literal search text, including numbers, so existing records
remain findable. Vehicle model/type, address and violation-title fields retain
numbers where meaningful. No universal plate/badge mask, new minimum age, official
telephone prefix, or new permit rule was invented.

## Authentication, navigation and personnel

| Form / every input group | Validation and safe behavior | Evidence |
| --- | --- | --- |
| ConnectionCheckForm: Retry, Exit | No business text inputs. Configuration read afresh; local Windows authentication, timeout bounds; missing/malformed settings rejected; Retry restored even if diagnostic sink throws. | startup-offline, connection-sql, hardening |
| LoginForm: username, password | Username trimmed, 1-50; password 1-128, whitespace preserved, masked/cleared; incorrect/inactive/malformed credentials rejected; overlapping attempts and late login after logout blocked. UI fallback logger failure cannot escape. | auth, ui, hardening |
| MainForm: module/navigation/logout/exit buttons | No editable business fields. Protected child ownership/reuse and session lifecycle. | ui and module UI suites |
| PersonnelDirectoryForm: criterion, search | Only defined personnel-number/last-name search criteria; 20/60-character bounds; literal parameterized matching. Directory cells are read-only. | personnel, personnel-ui |
| MyProfileForm: house, street/subdivision, ZIP, mobile, landline, email | House optional <=30; street required <=150; ZIP four ASCII digits; optional phones <=25 with digits and supported punctuation; optional email <=254 with no display name; controls rejected. | personnel, personnel-ui, hardening |
| MyProfileForm: region, city/municipality, barangay | Closed geographic selections; changing parent clears descendants; positive selected barangay; SQL verifies reference. Name/account/identity displays are not editable. | personnel, personnel-ui; historical personnel-sql |
| PasswordConfirmDialog: password, owner-added visibility toggle, confirm/cancel | Password initially masked, <=128 and cleared by workflow; toggle changes visibility only when input is enabled. Exact current account; wrong password/cooldown, expiry, single-use snapshot/session binding; cancel/repeated confirmation cannot dispatch extra deletes. | ticket-delete, ticket-delete-ui, ticket-delete-sql; toggle source inspection |

## Drivers, vehicles, violations and enforcers

| Form / every input group | Validation and safe behavior | Evidence |
| --- | --- | --- |
| DriversForm: license, surname, age, status | License <=25; surname <=60; optional nonnegative whole age (service <=9998); defined status; literal search. | drivers, drivers-ui |
| DriverEditForm: license, license/permit type | Required identifier; active type; approved regular A00-00-000000 format; provisional Student/Conductor ASCII alphanumeric/space/hyphen <=25 rule; immutable saved license. | drivers, hardening; historical drivers-sql |
| DriverEditForm: first, middle, last, suffix | Personal-name rules above, field-specific feedback, rejection before SQL, positive Unicode/punctuation examples. | hardening; extended drivers-ui Save test |
| DriverEditForm: DOB, age display | Deliberate DOB selection, not future; age calculated/read-only, birthday/leap-day boundaries retained. No new legal-age policy. | drivers, drivers-ui, hardening |
| DriverEditForm: gender, civil status | Existing closed Designer choices: Male/Female; Single/Married/Widowed/Divorced/Separated. Service retains required/max30/control checks; no new classification policy. | drivers, drivers-ui, hardening |
| DriverEditForm: house, street, ZIP, mobile, landline, email | Same contact rules as My Profile, mapped to individual driver controls. | drivers, hardening |
| DriverEditForm: region, province, city, barangay | Ten-digit geographic codes; positive selected barangay; actual hierarchy match; no-province path retained; descendant selections cleared. | drivers, drivers-ui |
| VehiclesForm: plate, owner-license, status | Exact normalized searches; length/control bounds; defined status. | vehicles, vehicles-ui |
| VehicleEditForm: plate, type, color, make | Plate 1-20 printable ASCII with a letter/digit; type/color required <=50, make <=80; control characters rejected. Meaningful digits remain allowed. Referenced plate protected. | vehicles, vehicles-ui, hardening |
| VehicleEditForm: owner-license lookup and selection | Required <=25; actual active existing driver must be resolved; changes invalidate selection; saved owner immutable. No arbitrary free-text owner accepted. | vehicles, vehicles-ui |
| ViolationsForm: search, category, status, paging | Search <=150; defined status; bounded paging and category selection; literal wildcard escaping. | violations, violations-ui |
| ViolationEditForm: code, name, description | Code 1-20 printable ASCII with letter/digit; name required <=150; description required <=500, normal line breaks allowed; historical code protected. Violation titles may contain digits. | violations, violations-ui, hardening |
| ViolationEditForm: category, fine | Approved project category or unchanged legacy value; fine PHP 0..9999999999.99 with <=2 decimal places; UI parser rejects currency ambiguity/rounding. | violations, violations-ui, hardening |
| TrafficEnforcersForm: badge, name, status | Badge <=30/name <=200, no controls, defined status; literal search. | enforcers, enforcers-ui |
| TrafficEnforcerEditForm: badge | 1-30 printable ASCII with letter/digit, uniqueness retained; no invented official badge format. | enforcers, hardening; historical enforcers-sql |
| TrafficEnforcerEditForm: first, middle, last, suffix | Same personal-name policy and field-specific validation as Drivers. | hardening; extended enforcers-ui Save test |

## Ticket recording, search, editing and photographs

| Form / every input group | Validation and safe behavior | Evidence |
| --- | --- | --- |
| TicketEditForm: ticket number | Required 1-40 printable ASCII with letter/digit; normalize; unique including deleted tickets. | tickets, hardening, tickets-sql |
| TicketEditForm: driver-license search/choice, plate search/choice, badge/name search/choice | Bounded literal searches; actual explicit active driver/vehicle/enforcer selection; changing lookup input invalidates selection; driver need not equal vehicle owner. | tickets-ui, tickets-ui-readonly-sql, tickets-sql |
| TicketEditForm: date and time | Manila wall time, not future, second precision; SQL independently rechecks. | tickets, hardening, tickets-sql |
| TicketEditForm: barangay filter/choice, street | Bounded barangay filter; actual Manila barangay selection; required street <=200 without controls. | tickets, tickets-ui, tickets-sql, hardening |
| TicketEditForm: plate-confiscated, towed, impounded | Boolean controls; independently carried through request/header, not inferred from each other. | tickets-sql |
| TicketEditForm: remarks | Optional <=500; normal line breaks accepted; other controls rejected. | tickets, hardening |
| TicketEditForm: catalog search, selected charges | Bounded literal search/paging; one or more distinct active charges; current selected name/fine revalidated; total calculated/read-only. | tickets, tickets-ui, tickets-sql, hardening |
| TicketEditForm: photo selection/removal | Cancel preserves choice; JPEG/PNG content decoding, <=5 MiB, pixel/dimension limits; invalid/corrupt/inaccessible files rejected before SQL. | photos, photos-ui |
| TicketsForm: ticket number, charged violation ID, incident date, location | Number <=40, optional strictly positive integer charge ID, optional calendar date, location <=200; literal matching/paging. | ticket-read, ticket-read-ui, ticket-read-readonly-sql |
| TicketDetailsForm | Ticket fields and photo are read-only. Action buttons require current selection/session; missing photo does not invalidate ticket. | ticket-read-ui, ticket-read-readonly-sql |
| TicketUpdateForm: driver, vehicle, enforcer queries/selections | Existing historical references may remain inactive; replacements must be eligible active selections; stale snapshot rejected. | ticket-update, ticket-update-ui, ticket-update-sql |
| TicketUpdateForm: incident, barangay, street, remarks, three flags | Same date/location/text rules; unchanged nullable/legacy values retain their contract; full-state conflict checks. | ticket-update, ticket-update-ui, ticket-update-sql |
| TicketUpdateForm: catalog search and charge changes | Nonempty distinct charges; cannot forge retained IDs/name/fine; retained snapshots unchanged; deliberate remove/re-add uses reviewed current price. | ticket-update, ticket-update-ui, ticket-update-sql |
| TicketUpdateForm: photo action/selection | Keep/remove/replace consistency checked; retained old image never deleted; missing existing image permits unrelated edit; staged evidence retained for uncertain outcomes. | ticket-update, ticket-update-ui, ticket-update-sql |
| TicketUpdateForm: history/review, ticket number/encoder | Read-only; original number, encoder and creation metadata cannot be edited. | ticket-update-ui, ticket-update-readonly-sql |

## Report Center, PDF preview and export

| Input group | Validation and safe behavior | Evidence |
| --- | --- | --- |
| All report tabs: report selector, status, search, paging | Only ten approved report IDs and valid applicable status; management search <=150; pending/unapplied filters prevent exporting stale results; grids/details read-only. | reports, reports-ui, hardening |
| Driver reports: age, gender | Optional bounded whole age; populated gender choices; only applicable filters accepted. | reports, hardening |
| Vehicle reports: color, make | Populated choices, <=50/80; report-specific filter applicability. | reports, hardening |
| Personnel report: surname/search | Bounded surname <=60 and management search <=150, literal matching. | reports, hardening |
| Catalog reports: text, category, minimum/maximum fine and enabling checkboxes | Text <=150/category <=60; fine bounds and precision; minimum <=maximum; disabled filters not applied. | reports, reports-ui, hardening |
| Charge reports: driver search/selection, from/through dates, barangay, street | Exact selected DriverID; selection invalidated after search change; from <=through; positive Manila barangay; street <=200; stale/inapplicable filters rejected. | reports, reports-ui, reports-readonly-sql, hardening |
| ReportPdfPreviewForm: page number, previous/next, zoom/fit | Page bounded by prepared count; fixed zoom choices; no edited report data; close/cancel/logout release window and prevent unadmitted saves. | reports-pdf-ui |
| SaveFileDialog: destination and overwrite confirmation | Existing directory, .pdf extension, accessible target; capture before explicit overwrite confirmation; destination change/locked/read-only failure preserves original; atomic publication. | reports-pdf, reports-pdf-ui |

## Limits

This is a source/service/UI automation review with the actual command evidence in
P7_A_VERIFICATION.md. It is not independent manual acceptance of every keyboard,
IME, accessibility, DPI or Visual Studio Designer interaction. No existing form
Designer/resource is edited by Codex. The owner's nine customized Designer/resource
files were separately baselined on continuation and are preserved byte-for-byte.
New naming restrictions do not alter database rows
or SQL schema. Predefined personnel names are read-only in the application and
were neither edited nor retroactively constrained.

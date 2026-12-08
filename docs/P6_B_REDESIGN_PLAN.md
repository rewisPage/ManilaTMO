# P6-B — approved Report Center redesign

Approved by the owner on 7 December 2026 (Asia/Manila): “I approve recreating
the P6-B now.” Approval includes the revised tabbed layout and the subsequently
discussed management searches and exact-driver charged-history filter.

The owner reviewed the first P6-B interface and requested a usability redesign
using the supplied Report Center screenshot. This is not acceptance of the first
layout and is not evidence of a Visual Studio save/close/reopen round trip.
The original [P6_B_PLAN.md](P6_B_PLAN.md) is retained as historical planning.

## Management tabs and sources

| Tab | Required reports | Primary source | Search |
|---|---|---|---|
| Drivers | R-01 Age; R-02 City/Municipality; R-03 Gender | Drivers; GeographicLocations for residences | Name/license for R-01/R-03; municipality name for R-02 |
| Vehicles | R-04 Color; R-05 Make | Vehicles, joined to registered owner in Drivers | Plate, owner license or owner name |
| Agency Personnel | R-06 Last Name | AgencyPersonnel | Personnel number or full name |
| Violation Catalog | R-07 Name; R-08 Fine Amount | Violations | Violation code or name |
| Driver Violations | R-09 Date; R-10 Location | TicketViolations joined to Tickets | Find by driver name/license, then explicitly select a driver ID |

Keep the ten exact report titles, typed columns and prescribed ordering. The
city/municipality report remains based on driver residential addresses. Charge
reports retain one row per charge, recorded fine/name, current linked identities,
inactive historical references and exclusion of deleted tickets.

## Layout and interaction

One ReportsForm with a standard Designer-editable TabControl, five pages and
named controls for each page. Reuse the existing Manila-TMO icon/branding, green
accents, light background, white filter cards, readable table headers and compact
footer. Existing MainForm navigation remains the entry point and is preserved.

Each tab has its own report choices, appropriate labeled filters, search input,
Apply Filters, Reset, disabled Export PDF, results grid, applied-filter/updated
metadata, total count and Previous/Next navigation. Agency Personnel has only
one report and hides its redundant report selector. Driver history additionally
has Find Driver, a name-plus-license selection and Clear controls.

- Automatically load default results on the first visit to a tab and on report
  variant changes. Defaults remain Active for master reports, All for personnel;
  charge history has no active-status filter.
- Retain each tab's chosen report, filter inputs, complete snapshot, page position
  and expanded-cell preference for the lifetime of the form. Returning to a tab
  shows its cached timestamp. Switching tabs cancels pending work.
- Editing filters marks them not applied while retaining the displayed snapshot.
  Apply captures normalized filters. Refresh reloads applied filters and is
  disabled while inputs differ. Reset restores defaults and reloads.
- Search Enter applies ordinary filters; Enter in the driver-history search
  runs Find Driver. A typed driver name alone cannot apply an ambiguous filter:
  choose a matching name/license explicitly. Include inactive drivers in lookup.
  Editing that search invalidates its old selection and stale lookup results.
- Display 50 rows per page from the complete immutable snapshot. No SQL paging or
  truncation. The footer distinguishes page rows, all matching charge rows and
  distinct tickets. Future PDF export will use the entire applied result.
- Use an expandable full-cell textbox rather than a permanently occupied text
  area. Keep horizontal scrolling for wide charge reports. Filter cards wrap
  with window width; narrow windows preserve access to every field.
- Maintain authentication, retryable errors/empty states, cancellation and stale
  completion guards. Logout clears all tab snapshots and disposes the service.

## Approved technical changes

- Replace ReportsForm.cs/Designer layout; add Forms/ReportTabState.cs.
- Extend ReportRequest with bounded Search and nullable DriverId; add typed
  driver selection metadata. Extend normalization, allowed filters and immutable
  snapshot descriptions/enrichment.
- Extend only the existing SELECT queries with typed parameters and escaped
  contains patterns. Driver history filters by Tickets.DriverID. Reuse the
  protected R-01 All-status query to find candidate drivers; no new endpoint,
  authentication bypass or name-only charge filter.
- Extend service, independent raw-table SQL and actual UI/grid tests. Retain the
  existing rebuilding all-module runner and earlier assertions. Update README,
  verification, status, handoff and changelog; preserve original planning files.

Existing .NET 8 WinForms, report services/repositories, SQL configuration and
diagnostics provide all dependencies. No package, schema/table, data migration,
SQL mutation, new database fixture, photo change, Git publication or P6-C work.

## Verification

Before changes compare the previous final-tree manifest and capture a new
baseline. Verify all ten reports, five tab states, search criteria, driver
namesakes and inactive-driver selection, combined filters, exact row/cell values,
paging boundaries/order/full coverage, metadata, cancellation/retry and logout.
Inspect normal/minimum screenshots and check actual control bounds. Use read-only
SQL comparisons against an independent inventory and all-ten-table/photo hashes.

Finish with Test-ImplementedModules.ps1 -IncludeReadOnlySql, which rebuilds and
runs every implemented module. No write-path change requires a SQL mutation test
for this redesign; no scratch/durable suite is included in this approval.
Request owner review of the actual new UI and Visual Studio Designer. Rerun the
gate after a Designer save. Stop before P6-C and await separate publication
approval.

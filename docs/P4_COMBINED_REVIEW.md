# P4 combined checkpoint review

Owner-authorized checkpoint branch: **P4**, 4 December 2026. Combined commit subject:

`Implement P4 ticket recording, entry forms and optional photo recovery`

## Final scope for review

P4-A adds the ticket repository/service, normalized manual ticket number, locked
eligibility checks, atomic header/detail writes, exact historical charge snapshots,
session commit admission, conservative unknown-outcome handling and narrow recovery.

P4-B exposes the authenticated workflow through the existing Driver Violations
navigation, independent driver/vehicle/enforcer selection, Manila place/time,
catalog paging, reviewed charges/flags and duplicate-save prevention. Owned-form
lifetimes preserve logout and stale-result protections.

P4-C adds the optional fifth Photo tab with captured JPEG/PNG bytes and detached
previews. Staging and an atomic marker precede SQL; finalization follows confirmed
commit. SQL uses the existing PhotoRelativePath column. Separate photo status keeps
committed tickets successful when media is unavailable; recovery retains uncertain
files and never reinserts a confirmed ticket. No schema, master-form, reporting,
search-browser or P5 feature was added.

Tests and phase documentation cover offline, runtime UI, read-only SQL, rollback
SQL and separately gated durable execution. Current automated gate: 25/25 entries,
24 baseline warnings/zero errors; backend rollback 33/33, UI rollback 6/6, photo
rollback 6/6. The separately approved photo durable package has now passed **7/7**,
with exactly 23 new isolated rows/four photos retained and original rows preserved.
The owner subsequently reviewed the updated form and successfully attached a photo.
Read-only verification confirmed application ticket VIOLATION-0022, two charges
totaling PHP 3,500.00 and its readable finalized JPEG. Actual IDE close/reopen actions
were not independently observed; current Designer/resource changes are preserved.
See P4_VERIFICATION for acceptance rather than assuming all planned checks passed.

## Owner work included and preserved

The checkpoint includes owner edits to VehicleEditForm (code/Designer/resource),
VehiclesForm.Designer, ViolationEditForm (Designer/resource) and
ViolationsForm.Designer. These are preserved exactly against the P4-C baseline;
they are not attributed to agent implementation. The owner's latest TicketEditForm
Designer/resource changes are also included. Earlier Main/session/test changes belong
to P4-A/B. Existing Designer trailing whitespace and nullable warnings are retained.
No reset or blanket formatting was used to obtain test passes.

The owner explicitly authorized committing all P4 work and pushing to GitHub on
the new checkpoint **P4**, created from codex/p4-a-ticket-recording without discarding
pending work. This replaces the earlier deferred-commit instruction. Only source,
Designer/resources, tests, tools and documentation are included; local SQL data,
production photos, credentials, build output and ignored evidence remain outside Git.
No main merge or P5 implementation is included.

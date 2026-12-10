# P7-C approved executable publishing and installation plan

9 December 2026 (Asia/Manila). The owner explicitly approved implementing the
P7-C plan presented in chat. Earlier stop-before-P7-C text is historical.

## Scope and boundary

The approved four-part roadmap remains P7-A hardening, P7-B database/backup/demo
readiness, P7-C executable publishing and installation validation, then P7-D final
acceptance/documentation/live rehearsal. P8 is optional and unauthorized.

Publish a Release Windows x64 self-contained .NET 8 folder and ZIP, without
trimming, single-file bundling or ReadyToRun. Include adjacent configuration,
managed/native dependencies, fonts, owner resources and license notices. Exclude
SQL data, credentials, runtime photos/logs, test dependencies and development tools.
Install by extraction to a new versioned directory; preserve existing releases.

Keep the existing Forms/Services/Data/Models architecture and ten-table schema.
No business behavior, Designer/resource, SQL script or data changes are planned.
Windows authentication and per-user LocalAppData photo/log paths stay unchanged.

## Approved affected files

- New tools/Publish-ManilaTMO.ps1 and tools/Test-PublishedApplication.ps1.
- New PublishedDeploymentTests.cs, existing smoke Program.cs/README integration.
- Conditional project RuntimeIdentifiers and RID-specific lock metadata only;
  existing package versions/content hashes stay fixed.
- New DEPLOYMENT_GUIDE.md, P7_C_PLAN.md and P7_C_VERIFICATION.md.
- README, PROJECT_STATUS, CHANGELOG and CODEX_START_HERE handoff updates.
- Unique ignored tmp/p7-c artifact/evidence directories and ordinary build outputs.

## Verification and expected results

Capture entry file/photo hashes and Git state. Compare read-only ten-table
fingerprints before/after SQL checks. Run the existing full rebuilding gate with
`-IncludeReadOnlySql`, recording each result and warnings rather than assuming pass.
Use locked RID restores after validating any necessary metadata addition.

Publish only the application; checksum/archive all package files. Extract into a
new path with spaces. A separate verification copy receives test-only components;
shared files must match the package exactly. Verify the actual loaded production
assembly, managed dependencies, native PDF components and bundled CLR locations.
Launch the actual EXE from a different working directory. Exercise missing and
malformed settings, an unavailable loopback SQL endpoint, Retry and login-screen
transition without service changes. Existing synthetic authentication/navigation
tests remain distinct from a private owner login.

Validate populated driver/vehicle grids, existing ticket/photo reads and all ten
SQL/grid/PDF report comparisons. All SQL modes are read-only. Save PDFs only to
new test destinations. Expect identical database rows/photos and release bytes.

A local package pass on a computer with .NET installed is not clean-machine
acceptance. Check loaded bundled-runtime paths locally and separately record an
available clean Windows x64 environment without SDK/Desktop Runtime. If unavailable,
leave that check pending. Record owner private-login, Designer/printing/DPI checks
only when actually performed/reported.

## Risks and separately gated operations

Missing native DLLs/fonts, unavailable restore feeds, wrong Windows-user photo
root, SQL permissions, and uncommitted owner edits are material deployment risks.
Use explicit runtime settings, package-level tests, unique destinations and hashes.
Never reset existing data or change assertions to obtain a pass.

Fresh SQL setup/provisioning, SQL mutations (including rollback fixtures), backups,
photo migration/copy, restore, service/permission changes, software installation,
code signing and Git changes/publication require separate concrete approval.
No P7-D/P8 starts automatically. Stop after the authorized P7-C implementation,
verification and handoff; retain pending environment/manual checks honestly.

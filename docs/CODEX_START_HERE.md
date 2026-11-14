# Codex handoff — Manila-TMO Driver Violations Management System

## Files to provide Codex

1. `docs/System_Planning_Analysis.md` — implementation contract (approved design; see [CS]/[AG]/[DES]/[DEF] tags).
2. `docs/Case_Study_7.pdf` — authoritative professor-provided requirements.
3. `docs/CODEX_START_HERE.md` — phase instructions.
4. `docs/diagrams/` — diagram sources for the final project documentary.

## Nonnegotiable priorities

- Preserve **all five case-study modules, exact mandatory search criteria, and all ten summary lists**.
- Core is C# Windows Forms + .NET 8 + local SQL Server; **not ASP.NET/web**.
- Use multiple **predefined** Agency Personnel accounts, one local interactive session, no Add Account/Admin/RBAC feature.
- Do not implement payments, owner-history, remote sync, a runtime PSGC dependency, or automatic backup.
- Separate Traffic Enforcers and Agency Personnel; enforcers have CRUD/deactivation **without user accounts**.
- Physical ticket number entered manually, globally unique even after soft deletion; allow multiple charged violations per ticket and one optional photo; preserve historical fine snapshots.
- Accept ticket locations **only in City of Manila**, while permitting nationwide residence addresses.
- Use `VARCHAR`-style identifiers for licenses, plates, PSGC codes, phones, ZIPs; do not numerically transform license number strings.
- Document the **case-study's 12-digit license statement versus selected A00-00-000000 regular license pattern**, and don't silently apply the regular license regex to Student/Conductor credentials.
- Treat any violation catalog and fine amounts in seed data as *fictional sample data* unless a verified official schedule is supplied.

## First prompt for Codex

> Read `docs/Case_Study_7.pdf` and `docs/System_Planning_Analysis.md` in full, using the PDF as the authoritative source for explicit course requirements and the planning document for approved project adaptations. Before coding, produce a short requirements traceability checklist of the five modules, mandatory search fields, and ten summary lists. Then implement **Phase P0 only**: a compiling .NET 8 C# Windows Forms solution, logical separation of Forms/services/data/models, local SQL Server connectivity check with Retry UI, basic error logging, and reproducible run instructions. Do not implement any CRUD, ticket entry, dashboard, or reports yet. Build the solution and report what passed, any deviations, and exact commands to run. Ask for confirmation before proceeding to P1.

## Workflow for subsequent phases

1. Review changes against the specific phase's exit test and scope tags in the main plan.
2. Have Codex run or provide build/test steps; never accept “should work” as verification.
3. Inspect errors, log any design changes in `docs/CHANGELOG.md`, and commit milestone.
4. Continue to the next phase **only after** the previous milestone works.
5. Prioritize P0–P7. P8 (Dashboard/Activity Log) is strictly optional.

## Final PDF documentary instruction (later, after code works)

> Convert `docs/System_Planning_Analysis.md` into a polished PDF with cover page, table of contents, numbered sections, consistent tables, readable fonts, page numbering, rendered ERD/use-case/flowchart diagrams, and references. Include the case-study PDF as a separate accompanying reference rather than silently editing the professor's text. Add implementation evidence and test results only after verifying them. Do not claim planned functionality is implemented merely because it appears in the planning document.

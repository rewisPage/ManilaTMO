# Manila-TMO project instructions

Start each conversation by reading docs/PROJECT_STATUS.md,
docs/CODEX_START_HERE.md, docs/CHANGELOG.md, and the relevant phase
requirements and verification reports.

1. docs/Case_Study_7.pdf is authoritative for course requirements.
2. docs/System_Planning_Analysis.md defines approved implementation scope;
   preserve its distinctions between requirements, adaptations, and deferred work.
3. Preserve the C# Windows Forms .NET 8 architecture and existing
   Forms/Services/Data/Models separation.
4. Implement only the phase explicitly authorized in the current conversation.
   A planned next phase in documentation is not authorization.
5. Ask before adding features or database tables outside approved scope.
6. Preserve working functionality, existing forms, user-provided logos,
   images, resources, and other assets.
7. Build and run the relevant existing tests after implementation changes.
8. Report commands actually executed and their results, including failures,
   blocked checks, and unverified behavior. Never assume a pass.
9. Never delete or overwrite existing data without explicit approval.
10. Update PROJECT_STATUS.md, CHANGELOG.md, and relevant phase handoff/
    verification files after authorized work. Preserve original planning documents.
11. Stop after the authorized phase; never start the next phase automatically.

## Regression protection

- Before and after authorized implementation, inspect Git changes and preserve
  owner Designer edits and unrelated pending work; do not reset files to fix tests.
- After changes to a form, its bindings, shared navigation, or a new module, run
  `powershell.exe -NoProfile -ExecutionPolicy Bypass -File tools/Test-ImplementedModules.ps1`.
  This rebuilds first and checks all implemented modules, not just the new module.
  Extend the runner when another phase is implemented. Report failures rather than
  weakening assertions or claiming earlier results cover the new tree.
- For grid repairs, also use `-IncludeReadOnlySql` when the local database is
  available. It verifies displayed driver/vehicle cell values, not only row counts.
  The runner never executes SQL mutation suites; run relevant approved rollback-only
  SQL suites separately when repository/write behavior changes.
- Keep explicit grid columns and typed Designer BindingSource components for
  Drivers/Vehicles/Violations. Preserve DataPropertyName values and component
  initialization/disposal. Validate constructor binding and populated cell values.
- After a Visual Studio Designer save/close/reopen, rebuild and rerun the gate.
  A successful build alone cannot detect lost columns. Record actual IDE checks
  separately from automated constructor tests; no test can guarantee all regressions.

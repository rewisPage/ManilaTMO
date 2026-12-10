# P7-D approved acceptance and delivery plan

9 December 2026 (Asia/Manila). The owner approved the plan presented in chat:
"I approve implementing the P7-D plan."

## Scope and authorization

The four-part roadmap is P7-A hardening; P7-B database, backup and demo readiness;
P7-C executable publishing and installation validation; P7-D final acceptance,
documentation and live demonstration rehearsal. This approval supersedes earlier
stop-before-P7-D wording only for the bounded work below. Optional P8 is not authorized.

Authorized: repository documentation, new build/test/evidence/PDF output, read-only
database inventories, the existing full regression and published-package verifiers,
and owner-assisted read-only acceptance. Prepare a concrete isolated write-rehearsal
proposal; execute it only after separate approval. No current record is disposable.

SQL writes (including rollback suites), provisioning, backup/photo copying,
restore, service/permission changes, republishing and Git mutations remain gated.
No source, Designer/resource, SQL script, dependency or test-runner change is planned.
Any reproduced defect needing a repair receives a bounded proposal first.

Preserve Case_Study_7.pdf, System_Planning_Analysis.md and original diagrams, their
[CS]/[AG]/[DES]/[DEF] distinctions, .NET 8 Forms/Services/Data/Models separation,
ten-table schema, owner layouts/assets, account records, photos and recorded fines.

## Deliverables

- [Final acceptance checklist](FINAL_ACCEPTANCE_CHECKLIST.md): required modules,
  searches, ten reports, AT-01 through AT-24, evidence types and manual status.
- [Demo script](DEMO_SCRIPT.md): timed read-only walkthrough and separately gated
  create/edit/delete rehearsal proposal, without resetting data.
- [Capstone delivery index](CAPSTONE_DELIVERY.md): source, SQL, diagrams, package,
  checksum, guides, evidence and explicit limitations.
- [P7-D verification](P7_D_VERIFICATION.md) and [combined P7 receipt](P7_VERIFICATION.md).
- README, PROJECT_STATUS, CHANGELOG and CODEX_START_HERE handoff updates.
- Unique ignored evidence under `tmp/p7-d/`; existing runners retain their own
  established output directories. Existing evidence is never overwritten.

## Execution and expected results

1. Inspect Git and capture entry source/Designer/asset/photo hashes. Compare the
   prior P7-C manifest without resetting newer owner files.
2. Capture SELECT-only table fingerprints without writing row contents or hashes
   of individual passwords into evidence. Keep an unchanged before/after baseline.
3. Run `powershell.exe -NoProfile -ExecutionPolicy Bypass -File tools/Test-ImplementedModules.ps1 -IncludeReadOnlySql`.
   Expected: 43 current entries pass; report actual warnings, errors and timeouts.
4. Run `powershell.exe -NoProfile -ExecutionPolicy Bypass -File tools/Test-PublishedApplication.ps1 -PublishReceipt tmp/p7-c/publish-d679b4136369480487cf08befed5893b/publish-receipt.json -IncludeReadOnlySql`.
   Expected: 11 entries pass; original ZIP/extracted production bytes preserved.
   Test-host restore/publish and temporary test configuration belong to separate
   verification copies; this does not republish the distributable.
5. Obtain owner private-login and read-only walkthrough results. Distinguish those
   from synthetic UI checks, hidden EXE probes and historical P6 acceptance.
6. Validate documentation links/scope, source/photo/database preservation and Git
   state. Record exact command outcomes and pending work; do not infer acceptance.

No mutation suite is part of either runner. A restricted SQL authentication failure
may require normal Windows authentication; record both attempts without weakening
encryption, changing credentials or adjusting assertions.

## Completion criteria and risks

Documentation and automated verification can finish while manual acceptance or the
live write rehearsal remains pending. Do not call all of P7 accepted until the
owner has reviewed those results and the remaining rehearsal has actually occurred
or an explicit acceptance decision records its omission.

Owner Designer saves invalidate prior constructor/grid evidence and require the
full gate again. A passing constructor test is not a Visual Studio round trip.
No separate clean Windows environment is available per the owner in P7-C; retain
that limitation. Printing/DPI, actual service interruption and full recovery are
not implied by synthetic tests or documentation.

The release is based on an uncommitted source tree. Preserve its input manifest
and checksum, and do not label HEAD alone as the packaged implementation. Runtime
photos are per Windows profile, independent of database selection. Demo records
must be approved for display; original fixture names do not prove all current
records fictional. Stop after P7-D; no P8 or publication is automatic.

# Capstone delivery index

P7-D, 9 December 2026 (Asia/Manila). This index identifies the local deliverables.
It is not a GitHub publication, signed installer, backup set or claim that the
remaining isolated write rehearsal has passed. See [P7-D verification](P7_D_VERIFICATION.md)
and [combined P7 status](P7_VERIFICATION.md) for actual results.

## Source and requirements

| Deliverable | Location / purpose |
| --- | --- |
| Windows Forms solution | [ManilaTMO.sln](../ManilaTMO.sln), [application](../src/ManilaTMO.WinForms/ManilaTMO.WinForms.csproj); net8.0-windows, C# and local SQL Server |
| Course requirements | [Original two-page PDF](Case_Study_7.pdf); unchanged authoritative requirements |
| Approved planning | [System Planning and Analysis](System_Planning_Analysis.md); unchanged [CS]/[AG]/[DES]/[DEF] baseline |
| ERD | [Mermaid source](diagrams/ManilaTMO_ERD.mmd) |
| Use cases | [PlantUML source](diagrams/ManilaTMO_UseCase.puml) |
| Ticket flow | [Mermaid source](diagrams/ManilaTMO_Ticket_Flowchart.mmd) |
| SQL schema and verification | [Database README](../database/README.md); versioned preflight, schema, indexes/guards and read-only verification |
| Fictional seed/geography/provisioning | [P1-B guide](../database/p1-b/README.md); original fixtures and secure interactive provisioning |
| Reviewed coursework catalog | [P3.5 guide](../database/p3-5/README.md); provenance, approved dataset/expansion and qualifications |
| Test infrastructure | [Smoke-test README](../tests/ManilaTMO.SmokeTests/README.md), [full gate](../tools/Test-ImplementedModules.ps1), [package verifier](../tools/Test-PublishedApplication.ps1) |

Diagrams are delivered in their existing editable text formats; no new rendered
PDF/deck is claimed. Source is the current working tree, including retained owner
changes. Branch `codex/p7-a-hardening`, HEAD `864c404` identifies the P6 base, not
all uncommitted P7 implementation. Nothing is staged or published by P7-D.

## Release identity

- [Complete Windows x64 ZIP](../tmp/p7-c/publish-d679b4136369480487cf08befed5893b/ManilaTMO-win-x64.zip)
- [Publish receipt](../tmp/p7-c/publish-d679b4136369480487cf08befed5893b/publish-receipt.json)
- [Publication-time source manifest](../tmp/p7-c/publish-d679b4136369480487cf08befed5893b/source-manifest.json)
- [Payload hash manifest](../tmp/p7-c/publish-d679b4136369480487cf08befed5893b/ManilaTMO-win-x64/SHA256.json)

ZIP SHA-256: `75C37D5A14ADE96AF5FBB29EC175C1C6DBA5107C5AE3913943076251ACCA86F9`.
ZIP length: **101,536,961 bytes**. The package contains **591 payload files** plus
SHA256.json and **217,346,568 payload bytes**. Release/win-x64, self-contained
Microsoft.NETCore.App and Microsoft.WindowsDesktop.App **8.0.32**, no trimming,
single-file bundling or ReadyToRun. These are recorded package facts, not a claim
about the latest available runtime. No P7-D republish or dependency update occurred.

The full directory is required, including adjacent configuration, native PDF
components, fonts, owner resources and notices. SQL Server/data, runtime photos,
credentials, private logs, smoke-test host and PdfPig are excluded. Follow the
[deployment guide](DEPLOYMENT_GUIDE.md); retain [third-party notices](THIRD_PARTY_NOTICES.md)
and packaged `Licenses/`. The package is unsigned; no installer is supplied.

These artifact links resolve locally under ignored `tmp/`; they will not travel
with a Git checkout. Any later submission/transfer must explicitly include the
identified ZIP and checksum, plus the required source/documentation and selected
non-sensitive evidence. P7-D does not upload or create another distribution archive.
Original manifests and ZIP remain preserved; new P7-D documents are separate from
the already packaged INSTALL guide and publication-time source manifest.

## Operator and assessor documents

- [Database setup / existing installation](DATABASE_SETUP_GUIDE.md)
- [Paired SQL and whole-photo-tree backup / isolated restore](BACKUP_RESTORE_GUIDE.md)
- [Deployment / troubleshooting](DEPLOYMENT_GUIDE.md)
- [Demonstration-data readiness](DEMO_DATA_READINESS.md)
- [Timed demonstration and separately gated write-rehearsal proposal](DEMO_SCRIPT.md)
- [Final acceptance and requirement-to-evidence checklist](FINAL_ACCEPTANCE_CHECKLIST.md)
- [P6 reports and owner acceptance](P6_VERIFICATION.md)
- [P7-A hardening](P7_A_VERIFICATION.md), [field validation](P7_A_FIELD_VALIDATION.md),
  [P7-B operations](P7_B_VERIFICATION.md), [P7-C deployment](P7_C_VERIFICATION.md),
  [P7-D final verification](P7_D_VERIFICATION.md), [P7 consolidation](P7_VERIFICATION.md)

## Disclosures for the capstone defense

The regular license pattern `A00-00-000000` differs from the PDF's 12-numeric-character
wording. Student/Conductor identifier rules remain provisional. The registered
owner must be an existing driver; ownership-transfer history is excluded. R-02
is interpreted as residential city/municipality. Incidents are limited to Manila;
residences can be nationwide. Multiple charges, enforcers, login, photos and PDF
export are approved adaptations. The reviewed national LTO coursework references
are not certified current Manila ordinance rates or a legal fine calculator.

Master deactivation and ticket soft deletion preserve history. R-09/R-10 report
recorded charge names/fines, while R-07/R-08 report current definitions. No payments,
RBAC, staff-registration UI, cloud/multi-PC deployment, automatic backup, dashboard
or detailed Activity Log is delivered. P8 remains optional and unauthorized.

Owner-reported published EXE acceptance was received on 9 December for the listed
login/navigation/search/photo/report/PDF/logout/restart checks. Clean-machine
testing is unavailable; physical printing, other DPI settings and a new Designer
round trip are unverified. Backup and restore are documented procedures only.
No timed full live write rehearsal is claimed. Refer to the acceptance register
for the exact remaining checks rather than treating automation as manual sign-off.

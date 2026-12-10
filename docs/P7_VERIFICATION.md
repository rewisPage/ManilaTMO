# P7 hardening, deployment and capstone delivery

10 December 2026 (Asia/Manila). **P7-D core live rehearsal is complete.** Owner
accepted the listed published-app checks and completed the short isolated core
walkthrough. The ten-report live export pass and fresh photo-tree byte check remain
unverified; this receipt does not claim those checks.

## Four-sub-phase outcome

| Sub-phase | Delivered | Evidence / limits |
| --- | --- | --- |
| P7-A Reliability, security and negative testing | Name validation, safe logging, diagnostic metadata and report-grid invariant; field validation inventory | [Receipt](P7_A_VERIFICATION.md), [field review](P7_A_FIELD_VALIDATION.md); 73/73 hardening; prior separately approved rollback creation 33/33, edit 26/26, deletion 29/29, reports 23/23; not rerun as writes in P7-D |
| P7-B Database, backup and demo readiness | Setup, paired backup/restore and fictional-data guides | [Receipt](P7_B_VERIFICATION.md); prior setup self-tests 20/20, deployed catalog 5/5, expansion 6/6; no actual fresh setup, backup/photo copy or restore |
| P7-C Executable publishing and installation | Guarded self-contained Windows x64 folder/ZIP with manifests, notices and deployment verification | [Receipt](P7_C_VERIFICATION.md); runtime 8.0.32; clean-machine unavailable; original release retained |
| P7-D Acceptance, documentation and rehearsal | Traceable checklist, delivery index, demo script, regression/package verification and isolated core rehearsal | [Receipt](P7_D_VERIFICATION.md); 43/43 and 11/11; 17-row rehearsal verified; live ten-report export omitted |

## Current evidence

The P7-D full rebuilding gate at
`tmp/regression-20261209-211303-b59801df/` passed **43/43**, exit **0**, zero timeouts,
**26 existing warnings/zero errors**. Published package verification at
`tmp/p7-c/verification-241f832db6b24a95a9cc0aa08c1ab2bc/` passed **11/11**, exit **0**,
zero timeouts. It verifies the same P7-C ZIP and deployed production bytes.
All ten reports have independent SQL/grid/preview/PDF comparisons on both paths.
No new SQL mutation/rollback suites were executed in P7-D.

P7-D before/after fingerprints preserve all ten tables/**42,098 rows**. File/photo
preservation and current Git state are recorded in its receipt. The restricted
fingerprint failed SSPI authentication; unchanged normal-authentication retry
succeeded. Earlier P7 failures and qualifications remain in their original receipts.
Do not erase them or replace actual outcomes with a blanket "all tests passed".

## Owner acceptance

The owner reports final P6 manual acceptance as recorded in [P6 verification](P6_VERIFICATION.md).
During P7-D the owner confirmed **"Completed all listed checks successfully"** for
the published EXE's private login, navigation/searches, stored photos, report
previews/PDF saving and logout/restart. This is owner-reported, not independent
agent observation, and does not supply per-search/all-ten manual enumeration.

The remaining [acceptance register](FINAL_ACCEPTANCE_CHECKLIST.md) keeps the full
live write rehearsal, actual Designer round trip, printing/DPI and unavailable
clean-machine check distinct. Backup/restore execution has not occurred.
Owner progression approval is not a claim that each unreported P7-A/B checklist
item or operational exercise has been completed.

## Delivery and boundaries

Use [CAPSTONE_DELIVERY.md](CAPSTONE_DELIVERY.md) for the exact ZIP/checksum,
source/SQL/diagram index, guides and limitations. Use [DEMO_SCRIPT.md](DEMO_SCRIPT.md)
for the timed walkthrough and concrete 17-row isolated write-rehearsal proposal.
That proposal requires separate approval; the helper is not implemented and no
write rehearsal has run. No existing owner/test record is expendable.

Source, original course/planning documents, Forms/Services/Data/Models architecture,
ten-table schema, owner layouts/assets, photos and historical fine snapshots remain
preserved. Retain current uncommitted P7/owner changes on `codex/p7-a-hardening` at
base `864c404`; no branch/index/commit/push/merge/tag operation was performed.

Optional P8, new features/tables, Git publication, SQL writes, backup/copy/restore,
service/permission changes and release replacement are not authorized by this
receipt. Close the remaining P7 acceptance items explicitly before calling the
whole phase accepted; stop before P8.

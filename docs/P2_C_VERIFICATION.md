# P2-C verification — personnel directory and own profile

21 November 2026 (Asia/Manila). Owner approved implementing P2_C_PLAN.md after
reviewing the plan. **P2-C complete: implementation and automated verification
passed, and the owner confirmed both new forms work.** Manual evidence limits
are recorded below. No P3 or publication work.

## Implemented scope

- Main opens/reuses owned personnel directory and My Profile windows; closing a
  child returns to Main, saving refreshes an open directory, and logout disposes
  children without a dirty-editor prompt blocking logout.
- Read-only grid reads AgencyPersonnel joined to geography. Exact business
  personnel-number search and literal contains-last-name search support blank
  show-all, no-results, loading and safe errors. Identity keys/accounts/hashes are
  excluded from display. No row creation/edit/deletion or account administration.
- My Profile derives its personnel/account target from the session. Only house,
  street/subdivision, geographic location, ZIP, mobile, landline and email are
  editable. Identity/name/active fields are immutable. Service validation, typed
  parameters, active-account matching and original-value comparison guard saves.
  UpdatedAt changes on success; no account field changes.
- Local nationwide Region -> City/Municipality -> Barangay selectors handle nullable
  provinces. Conflicts/uncertain saves require reload. Session-bound services reject
  old editors after logout/relogin and suppress late results.
- Existing assets, Login artwork/StretchImage, checker resources, Main resources
  and poster placeholders are preserved. No package, schema, constraint, seed or
  authentication-logic changes. Small related model/interface types share files;
  one SQL repository implements both personnel and geographic access.

## Commands actually run and final results

Working directory: `C:\Users\A. Alberto\Documents\ManilaTMO`.
Live SQL checks used normal Windows authentication outside the restricted sandbox
after the initial connection failure described below. All listed commands exited 0
on their final run; incremental builds were also run between corrections.

| Command | Final result |
|---|---|
| `dotnet build ManilaTMO.sln --no-restore --no-incremental -c Debug` | Passed, zero errors, seven existing CS8600 Designer warnings |
| `dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --personnel` | 15/15 |
| `dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --personnel-sql --allow-scratch-writes` | 14/14 |
| `dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --personnel-ui` | 8/8 |
| `dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --auth` | 24/24 |
| `dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --auth-sql --allow-scratch-writes` | 13/13 |
| `dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --ui` | 12/12, including process-exit checks |
| `dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --sql --sql-failure` | 15/15 |
| `powershell.exe -NoProfile -ExecutionPolicy Bypass -File database/verification/Test-SchemaDictionary.ps1` | 107 columns / 10 tables, declared PK/FK/UQ checks passed |
| `powershell.exe -NoProfile -ExecutionPolicy Bypass -File database/verification/Test-SqlSyntax.ps1` | 16 SQL files / 93 embedded batches / 2 parser self-checks passed |
| `dotnet run --project tools/ManilaTMO.DatabaseSetup --no-build -- self-test` | 20/20 |
| `sqlcmd -S '.\SQLEXPRESS' -E -C -b -i database/verification/003_seeded_scratch_behavior.sql -v AllowDatabaseChanges=ALLOW` | 4/4 rollback cases |

For each of `ManilaTMO_P1A_Verification` and `ManilaTMO`, ran:

```powershell
sqlcmd -S '.\SQLEXPRESS' -E -C -b -i database/p1-b/030_verify.sql -v DatabaseName=$verificationDatabase
dotnet run --project tools/ManilaTMO.DatabaseSetup --no-build -- verify $verificationDatabase
```

Both passed: complete metadata (10 tables, 10 PKs, 13 FKs, 11 UQs, 26 CHECKs,
18 defaults), seed values/counts and DBCC integrity; 42,010 geographic rows matched
the pinned CSV, both account hashes retained supported formats. Each database has
42,030 rows in total. Format verification is not password-knowledge verification.
Existing owner-private authentication evidence remains in P2_A_VERIFICATION.md.

Static SQL validation covers the existing script set; the new composed profile
UPDATE was validated by execution in rolled-back scratch fixtures.

## Evidence and acceptance coverage

Ignored local artifact directories (relative to repository root):

- Service: `tmp/p2-c/02209ec6817448129a3ad07563676ba7/`.
- SQL: `tmp/p2-c/ddf546c87bde48aaaa99c27585863c62/`.
- UI/captures: `tmp/p2-c/1dc13363ab06464c8aede168df3fc6b2/`.
- Authentication offline: `tmp/authentication-tests/08685d86891e4737baf5cfe2ebf8ff28/`.
- Authentication SQL: `tmp/authentication-tests/194e2bde53b74caa91b346bf9a47bedd/`.
- P2-B UI: `tmp/p2-b/fa907e6e937e4c78a216f37579c763d6/`.
- P0/P1 smoke: `tmp/smoke-tests/450d5cd4cdec426cbed0ba5fa0bf09c4/`.

| P2-C exit requirement | Evidence |
|---|---|
| Directory loads and searches by ID/last name | Actual application reads, SQL fixtures and UI tests |
| Correct own profile | Session mapping, SQL own read, synthetic UI identity; owner overall form confirmation recorded below |
| Authorized edits persist | All seven fields saved through production repository inside scratch transaction; nullable resets and UpdatedAt checked |
| Other-person edits denied | DTO/API has no target ID; stale editor and mismatched account/personnel tests; other fixture unchanged |
| Concurrency/errors | Case-only original-value conflict; invalid FK selection; failure/cancellation/overlap tests |
| Login/logout and P0 preserved | Existing authentication/UI/SQL regression suites plus logout with dirty child windows |
| Schema/seed/accounts intact | Both complete verifiers; account values equal even before rollback; full personnel/account fingerprints equal after rollback |
| No account creation UI | Source/UI review and restricted grid/identity tests |
| Assets/Designer preserved | Git asset/resource diff empty; constructor/resource/disposal tests; owner confirmed opening/checking both new forms |

The P2-C SQL mode creates two new synthetic personnel/account rows only inside a
transaction on the revalidated scratch database. No existing seeded row is updated.
All fixture changes roll back; full pre/post account/personnel fingerprints match
on both databases. P2-A and P1 scratch regressions likewise roll back their fixtures.
Identity counters on scratch can advance. No application data write, deployment,
provisioning, import or password change was performed by the agent.

## Failures found and corrected

1. Initial full build passed with eight warnings: seven baseline Designer CS8600
   warnings and one new directory CS8602 warning. Corrected the new nullable warning.
   Final full build retains only the seven baseline warnings.
2. Initial UI run passed 7/8. Calling Close during unbound OnLoad could leave a blank
   window visible. Protected forms now disable themselves and schedule closure on
   the UI queue. Final run passed 8/8.
3. Initial profile minimum-size captures showed scrolling/clipped labels. Adjusted
   the minimum height and label docking; reviewed corrected default/minimum images.
4. First SQL attempt failed before tests during connection setup (`SqlException`,
   SQL number 20) in the restricted sandbox: 0/1 infrastructure checks. Retried
   with normal Windows authentication used by previous phases.
5. First connected SQL run passed 8/13. A missing whitespace separator before the
   session predicate in the composed UPDATE caused SQL 102/156 syntax errors.
   Fixed explicit separators. Rerun passed 13/13; added the pre-rollback account
   comparison and final run passed 14/14. Even failing runs rolled back successfully
   and confirmed both databases' account/personnel data unchanged.

Initial failures remain in `tmp/p2-c/4ba4ab66f8f348a4abee99b0cb6b62f5/` (UI),
`140df691a1fa4a2897ddb1a91a6d900f/` (sandbox connection), and
`e0b8d55a6c954b62b90cf6529dbb3d86/` (UPDATE syntax), under the same `tmp/p2-c/` root.

## Manual limits and handoff

Requested owner checks: open both new forms in Visual Studio Designer; privately
sign in with both predefined accounts; check both directory searches, correct own
identity, address cascades, keyboard traversal/resizing and logout with children
open. Avoid saving demo changes solely to test; scratch tests cover persistence.
On 21 November, the owner replied: **"I opened both new forms on and checked it,
It is working"**. Record this as overall confirmation that both forms were opened,
checked and work, closing the pending owner-feedback item. The response does not
separately enumerate Designer actions, both-account checks, searches, save behavior
or other checklist steps; do not infer individual manual passes beyond that report.
Automated constructor checks alone do not establish actual IDE Designer behavior.
Different DPI scales/monitors, screen readers and interactive discard-confirmation
buttons remain unverified manually.

Reviewed synthetic-data default/minimum captures; directory retains horizontal
scrolling for its complete set of columns. No new secrets or real profile inputs
are written into logs or tracked test artifacts. Protected existing assets and
original SQL/planning documents have no diff. Git changes are confined to planned
P2-C source/tests and handoff files, including the prior uncommitted planning docs.

No staging, commit, push, merge or branch change. Current branch remains P2-B.
Owner form confirmation is recorded; publication still requires separate approval.
Stop before P3. This confirmation update changed documentation only; no build,
tests or database operations were repeated. `git diff --check` passed.


## 2026-11-22 - P2-C local checkpoint

Owner authorized a new local P2-C checkpoint branch from P2-B at 7973afc,
including all reviewed added/edited implementation, test and documentation files.
The checkpoint commit is titled `Complete P2-C personnel checkpoint`.
Git inspection found only the expected P2-C changes; whitespace checks passed.
Owner Designer output is preserved; staged checking found trailing whitespace,
which was normalized without changing form behavior. A fresh build and personnel
UI check were run for checkpoint verification; no SQL operations were performed.
Ignored evidence/build output is excluded. No push, merge or P3 work is included.

Checkpoint checks: `dotnet build ManilaTMO.sln --no-restore -c Debug` passed
with zero errors and 17 warnings (seven CS8600 resource casts and ten CS0414
unused directory-column fields in current Designer output).
`dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --personnel-ui`
passed 8/8; evidence: `tmp/p2-c/4d7e69ffc53e4ebfba96709d5be04177/`.
The earlier seven-warning result is historical; this is the current build result.


## 2026-11-22 - P2-C GitHub publication completed

Owner explicitly approved pushing P2-C. `git push --set-upstream origin P2-C`
succeeded for checkpoint `80cf8da88c50cddb991ac46d263fd726449e19c6`.
`git ls-remote origin refs/heads/P2-C` matched local HEAD; the clean local branch
tracks origin/P2-C at https://github.com/rewisPage/ManilaTMO.
This publication record is saved in a follow-up documentation commit. Earlier
local-only/push-unauthorized statements describe the state before this approval.
No application changes, test reruns, database operations, merge or P3 work occurred.

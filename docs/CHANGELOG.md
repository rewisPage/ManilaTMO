# Implementation changelog

## 2026-11-13 - Phase P0

- Read both pages of the authoritative professor PDF and the complete approved plan
  and handoff; summarized five modules, exact searches and all ten reports before coding.
- Created a .NET 8 C# Windows Forms solution with Forms, Services, Data, Models,
  Configuration and Infrastructure folders, choosing the single-project educational
  option explicitly allowed in plan section 5.1.
- Added an asynchronous, read-only local SQL Server probe against existing `master`,
  Retry/Exit, fresh configuration loading and cancellation on close.
- Added daily local technical exception logging, safe diagnostic fields and global
  exception hooks. Logging errors are reported without replacing the connection error.
- Added reproducible VS 2022/CLI instructions and a focused P0 smoke harness.
- Fixed a designer nullable warning and repeated-disposal lifecycle issue found in review.
- Final build: zero warnings/errors. All 15 smoke checks passed. Live accessibility
  checks verified SQL success, failure, Retry recovery and Exit during a pending check.
- Screenshot capture could not be completed; VS 2022 IDE/designer not tested on this
  machine (VS 2026 installed). See `P0_VERIFICATION.md` for commands and limitations.
- No schema, CRUD, authentication, ticket recording, reports, dashboard or Activity
  Log implemented. Original approved documents remain unchanged. P1 awaits approval.

## 2026-11-14 - P0 workflow and version-control setup

- Added root `AGENTS.md` with permanent scope, preservation, verification, and
  phase-approval rules, and `docs/PROJECT_STATUS.md` as the cross-conversation handoff.
- Extended `.gitignore` for local/sensitive configuration, credential/key files,
  publishing profiles, log directories, and additional database artifacts.
- Fresh restore passed. Current Debug build passed with **6 nullable-reference
  warnings and 0 errors** in the existing branded form; no application source or
  assets were changed. This differs from the historical warning-free P0 build.
- The sandboxed smoke run passed 14/15 checks; the real Windows-authenticated
  SQL connection failed there. Repeating the same command outside the sandbox
  passed **15/15**, including the read-only `SELECT 1` and failure-path checks.
- Preserved the original planning documents and dated P0 verification report.
  Current warnings, unverified UI behavior, and unresolved decisions are recorded
  in `PROJECT_STATUS.md`. P1 remains **not started and not authorized**.
- Initialized local Git on `main` and created the approved private GitHub
  repository `rewisPage/ManilaTMO`. Baseline commit `3d8d410` was pushed;
  `main` tracks `origin/main`, and the remote hash matched the local baseline.
  This outcome is recorded in a follow-up documentation commit.
  Ignore checks passed for 24 excluded and 11 retained path cases;
  SHA-256 checks confirmed all 34 protected original files were unchanged.

## 2026-11-15 - P0 nullable-warning fix

- Fixed the three CS8618 warnings by using the existing designer field-initialization
  convention for the PictureBox controls created by `InitializeComponent`.
- Fixed the three CS8600 warnings by casting optional image resources to `Image?`.
  Nullable checking remains enabled; layout, assets, and runtime behavior are unchanged.
- Full non-incremental Debug build passed with **0 warnings / 0 errors**.
  All **15/15 smoke checks passed** with normal Windows authentication, including
  form construction/repeated disposal and the real SQL success/failure checks.
- Ran the requested Git status/history commands. Before editing, the working tree
  was clean and HEAD was `75e086a`. These maintenance changes remain uncommitted.
  `PROJECT_STATUS.md` records exact commands and artifacts. P1 remains not started.

## 2026-11-15 - P1-A schema artifacts; execution awaiting approval

- Prepared the ten-table SQL dictionary: 10 PKs, 13 NO ACTION FKs, 11 UQs,
  26 CHECKs, 18 defaults, eight search indexes and six database guards.
  Preserved all 107 approved columns and original planning documents.
- Added explicit SQLCMD target/approval gates, non-destructive schema comparison,
  transactional setup, read-only preflight/metadata checks, and 85 rollback-isolated
  behavioral cases restricted to an empty scratch database.
- Resumed interrupted artifacts after a change audit, retaining completed work.
  Fixed checker type/nullability parsing, a permission-name false positive,
  and a reserved-word column in the metadata entry script.
- Offline SQL parsing passed: nine files, 93 complete embedded batches and two
  parser self-checks. Independent dictionary comparison passed.
- Full build passed with zero warnings/errors. P0 smoke passed 14/15 inside the
  sandbox (Windows-authenticated connection failure), then 15/15 outside it.
- Read-only preflight confirmed SQL Server 2017 Express and absence of both
  proposed databases. No database-changing SQL, imports, application seeds,
  usable-account provisioning or P1-C connection changes were executed.
- Added P1-A verification/setup documentation. Live schema, constraint, rollback
  and rerun checks await separate approval. P1-B/P1-C remain unauthorized.
  No commit or push was made.

## 2026-11-15 - P1-A authorized database execution complete

- Executed scripts 001–003 for ManilaTMO and ManilaTMO_P1A_Verification after
  explicit approval. Both schemas and matching reruns passed verification.
- Corrected expected NOT LIKE catalog formatting after 51018 verifier failures;
  failed schema transactions rolled back, confirmed by zero remaining tables.
- Fixed the database rerun check to open an auto-closed Express target before
  inspecting its catalog properties; no database settings were changed.
- All 85 behavioral cases passed, each rolled back. Final COMPLETE metadata
  checks passed and all ten tables in each database have zero rows.
- Post-fix offline checks passed; full build had zero warnings/errors; P0 smoke
  passed 15/15. Detailed commands, failures and evidence are in P1_A_VERIFICATION.md.
- App configuration, original plans, assets and P0 source remain preserved.
  P1-B/P1-C were not started. No commit or push was made.

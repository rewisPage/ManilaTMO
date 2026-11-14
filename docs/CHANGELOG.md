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

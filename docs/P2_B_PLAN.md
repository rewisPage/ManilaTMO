# P2-B execution plan - Login interface and application navigation

20 November 2026 (Asia/Manila). The owner explicitly approved executing P2-B after
the published P2-A checkpoint (`9dc48b1`) and requested PictureBox placeholders
for future poster assets. This approval supersedes the earlier planning-only gate
in the pasted phase instructions. The owner subsequently approved checkpoint publication on P2-B. P2-C remains unauthorized.

Execution is complete: full build, 12/12 UI checks, 24/24 authentication checks,
15/15 P0/P1 checks and visual layout review passed. The owner confirmed all three
forms are working well. See P2_B_VERIFICATION.md for actual results and limits.

## Reviewed scope and design

Reviewed the original P2-B section in the pasted request, project status, start-here,
changelog, approved planning requirements, P2-A verification and current source.
Starting tree is clean on P2-A. Keep the existing single WinForms .NET 8 project,
Forms/Services/Data/Models separation, P0 SQL checker, P2-A authentication and assets.

- Add Designer-compatible `LoginForm.cs/.Designer.cs/.resx`: username, masked
  password, validation/error label, async Login Click, cancellation on close, Exit,
  existing logo/icon and a large `loginPosterPictureBox` beside credentials.
- Add `MainForm.cs/.Designer.cs/.resx`: current identity, existing logo/icon,
  disabled future-module navigation, Logout, a wide `mainBannerPictureBox` and
  portrait `mainPosterPictureBox`. Empty picture boxes use neutral background,
  borders and Zoom; images can be assigned in Designer without runtime overwrite.
  Layout uses docked/anchored containers, sensible minimum sizes and keyboard order.
- Add `Forms/ManilaApplicationContext.cs`: one active form, shared authentication
  service/session, connection success -> Login -> Main; Logout/session invalidation
  disposes Main and creates a clean Login. Closing the active form clears session
  and exits the message loop. No hidden authenticated forms remain after logout.
- Existing ConnectionCheckForm raises a success event; preserve its layout,
  resources, Retry/Exit, async probe, cancellation and logger behavior.
- Add a session-ended notification for immediate Main invalidation, including
  marshaling to the UI thread. Runtime Main requires a session. Parameterless
  constructors support Designer and never authenticate a runtime caller.
- Program composes dependencies once and runs the application context. No SQL in
  Forms, database writes, new schema, account management, or P2-C/P3-P6 features.

## Verification and handoff

Extend the existing smoke executable with a P2-B UI lifecycle mode using a real STA
message loop and synthetic credentials in memory. Exercise connection success,
failure/Retry, invalid/valid login, correct identity, logout/relogin, invalidation,
closing active forms/pending operations, protected-form access and construction/
disposal. Capture Login/Main at default and minimum sizes for visual review.
Run full solution build, P2-A offline authentication and existing P0/P1 SQL smoke
regressions. No existing account changes are needed for UI automation.

Ask the owner to verify both forms in Visual Studio Designer and privately test
real credentials, keyboard navigation, resizing, poster assignment and clean exit.
Record actual results and any unverified behavior in P2_B_VERIFICATION.md; update
PROJECT_STATUS, CHANGELOG and test instructions. Stop before P2-C.

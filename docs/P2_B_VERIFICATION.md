# P2-B verification - Login interface and application navigation

Date: **20 November 2026 (Asia/Manila)**.

**P2-B is complete.** Implementation, automated checks and visual layout review
passed. In response to the Visual Studio Designer/runtime checklist, the owner
reported: **"All 3 form is working well."** P2-C is not started or authorized.

## Authorization and delivered scope

The owner approved executing P2-B, requested review of the original pasted P2-B
requirements first, and added poster PictureBox placeholders to both new forms.
The starting checkpoint was clean `P2-A` / `9dc48b1`. The execution plan is recorded
in P2_B_PLAN.md. The owner subsequently approved Git publication on the exact new branch P2-B; no further phase is authorized.

- `LoginForm` has username, masked password, input validation, safe status messages,
  asynchronous sign-in, disabled duplicate submission, Exit and cancellation on
  close. Password input is cleared when submitted and when closing; temporary
  character buffers are cleared after authentication finishes. Existing logo/icon
  resources are reused. SQL and password verification remain in P2-A layers.
- `MainForm` shows the authenticated personnel name/number, branding, Logout and
  disabled navigation placeholders for later approved modules. No personnel
  directory, profile editing, CRUD, tickets or reports are implemented here.
- `ManilaApplicationContext` owns one active form and shared authentication/session
  dependencies. The preserved connection checker raises a success event, then is
  disposed as Login opens. Successful login disposes Login and opens Main. Logout
  invalidates the session, disposes Main and creates a fresh empty Login. Closing
  any active screen clears session and exits the message loop.
- `SessionContext.SessionEnded` notifies protected UI after identity is cleared.
  Main marshals worker-thread notifications to its UI thread, clears displayed
  identity, disables/hides itself and closes. It rejects runtime construction
  without a session and checks identity again on load/activation. Its parameterless
  constructor supports Designer but cannot grant runtime access.
- Program composes existing P0/P2-A services and the new ApplicationContext. The
  startup checker retains Retry/Exit, configuration reload, cancellation, logging,
  existing layout and original resources. No authentication/schema changes or
  database writes were added.

## Poster-ready layouts

| Form / control name | Location and behavior | Suggested future artwork |
|---|---|---|
| Login / `loginPosterPictureBox` | Large left column beside credentials; empty image, neutral fill, border, Zoom | Portrait, roughly 3:4, e.g. 900 x 1200 |
| Main / `mainBannerPictureBox` | Wide banner above workspace content; empty image, border, Zoom | Wide landscape, roughly 6:1, e.g. 1800 x 300 |
| Main / `mainPosterPictureBox` | Right-side poster below banner; empty image, border, Zoom | Portrait, roughly 3:4, e.g. 900 x 1200 |

These are suggested source proportions, not enforced image dimensions. Docked
containers resize with the window; Zoom preserves artwork proportions and may
leave margins. Assign Image through each PictureBox's Designer properties/resource
selector. Runtime logic never replaces those poster images. Existing logo controls
and source assets are separate and preserved. No new artwork was generated.

Login client size is 960 x 620 with a 900 x 630 minimum outer window. Main client
size is 1160 x 760 with a 980 x 660 minimum outer window. Both use DPI autoscaling.
Future module navigation remains disabled. Login supports username/password
mnemonics, Enter via AcceptButton, Escape via Exit/CancelButton and normal tab order.

## Actual commands, failures and results

Commands ran from the repository root. Existing SQL smoke checks used normal
Windows authentication outside the restricted sandbox. The UI test mode uses
synthetic credentials generated in memory and fake repositories/probes; it does
not read or modify provisioned accounts or execute SQL.

| Command / check | Actual result |
|---|---|
| `dotnet build ManilaTMO.sln --no-restore --no-incremental -c Debug` - initial build | Exit 0, six warnings / zero errors. Four preserved checker CS8600 warnings and two new CS0649 component-field warnings. Explicit null initialization removed the two new warnings. |
| Same full-build command after warning fix, and again after UI review fixes | Both exit 0, **four existing CS8600 warnings / zero errors**. No new warnings. |
| `dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --ui` - first run | Exit 1, **11/12 passed**. Retry test observed the initially enabled button before Shown/startup processing and asserted the failure message too soon. Corrected the test to wait for the first probe call as well as button re-enablement. |
| Same `--ui` command after correction and visual contrast improvement | Exit 0, **12/12 passed**. Includes three child-process checks confirming the actual application message loop/process exits when closing connection, Login or Main. |
| `dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --auth` | Exit 0, **24/24 P2-A authentication checks passed**, including session lifecycle, cancellation and credential privacy. |
| `dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --sql --sql-failure` | Exit 0, **15/15 P0/P1 regressions passed**, including real ManilaTMO connection, unavailable endpoint, Retry/configuration/cancellation/logging and checker construction/disposal. |
| Image inspection with local `view_image` | Reviewed Login/Main default and minimum captures. No clipped/overlapping primary controls; poster spaces remain visible. Improved disabled navigation contrast after initial Main review, then inspected updated captures. |
| `git diff --check` | Passed, line-ending notices only. |
| Targeted `git diff --name-only HEAD -- ...` preservation check | No differences in assets, database scripts, setup tooling, original plan/PDF, configuration, original checker Designer/resources or shared resources. |

The authentication and P0/P1 checks ran after session-notification/startup changes.
The final changes were limited to Main constructor resource ordering, disabled
navigation background contrast and the UI-test wait; the full build/UI suite
were rerun after those changes. No restore or new dependencies were needed.
No database-mutating regressions or schema deployment were run for P2-B.

Retained ignored local evidence:

- Initial UI run (11/12, diagnostic stack): `tmp/p2-b/8efabb2c0c754ffe984871726ed75584/`.
- Final UI run (12/12 and four layout PNGs): `tmp/p2-b/fe4c1ed5c9db4798aafd40c7ccc91358/`.
- P2-A regressions: `tmp/authentication-tests/9468cfc26c764aec92f93ad6b1d4a5b0/`.
- P0/P1 smoke: `tmp/smoke-tests/3f218bdb61c14dc0bf8c9f978fe17d48/`.

The 12 UI groups cover constructors/resources/repeated disposal; unauthenticated
Main rejection; failed connection and successful Retry navigation; empty/incorrect
login; successful identity, logout and another-personnel relogin; worker-thread
session invalidation; close during pending authentication; close during pending
connection; Main close clearing session; and separate process exits from all three
screens. Screenshots use synthetic identities, not provisioned personnel data.

## Owner verification and remaining limits

The owner was asked to open Login/Main in Visual Studio Designer, confirm all three
poster controls are editable, run the application with invalid and both valid
accounts privately, check logout/relogin/resizing, and close the application.
The response was **"All 3 form is working well."** This is recorded as the owner's
overall confirmation of the three-form workflow. No individual per-step results,
Designer screenshots or numeric process exit codes were supplied by the owner.
Automated checks and process exit codes above are independently recorded.

The agent reviewed rendered default/minimum windows at the current display scale;
other DPI settings, multiple monitors and screen-reader behavior were not manually
tested. Parameterless construction/resource loading passed automatically; actual
IDE behavior is covered by the owner's general confirmation, not an agent-driven
Visual Studio session. The new poster images remain intentionally empty until the
owner supplies artwork. P2-A's successful private checks for both existing accounts
remain recorded in its separate verification report.

## Files and next boundary

Added Login/Main `.cs`, `.Designer.cs`, `.resx`, `ManilaApplicationContext.cs`,
`P2BUiTests.cs`, P2_B_PLAN and this report. Updated production Program,
ConnectionCheckForm code-behind, SessionContext, test dispatcher/README, root
README, PROJECT_STATUS and CHANGELOG. The original checker Designer/resources,
all user assets, P2-A hashing/data access, SQL schema and account data are preserved.

The owner approved staging and publication of all new/edited files on P2-B.
**Stop after P2-B. P2-C planning/implementation requires explicit approval.**

## Publication review - owner artwork

The owner added assets/ManilaTMO-Login-Image.jfif and assigned Login artwork in
Designer, choosing StretchImage. These edits are preserved unchanged. Earlier
empty-image/Zoom descriptions and captures describe the initial implementation.
The UI tests now permit assigned Login artwork and Zoom or StretchImage sizing;
Main poster placeholders remain unchanged. No functional application code changed
during publication. Full `dotnet build ManilaTMO.sln --no-restore --no-incremental -c Debug`
passed with seven CS8600 warnings / zero errors (four checker and three Login
resource casts). The subsequent incremental build after test adjustment passed
with zero emitted warnings/errors; it does not supersede the full-build warning count.
`dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --ui` passed 12/12 again, exit 0. Evidence: tmp/p2-b/a832eae2463445be8f1375b5b24045ea/. No SQL or authentication logic changed; prior regression evidence remains applicable.

Staged whitespace check initially flagged Designer-generated trailing spaces and
a test-file blank EOF line; normalized whitespace only, preserving layout/code.

## P2-B published checkpoint

Created P2-B from 9dc48b1, staged 19 reviewed files, and committed as 08b918a.
Staged whitespace check passed after whitespace-only cleanup.
`git push --set-upstream origin P2-B` succeeded and established remote tracking.
This publication record is saved in a follow-up documentation commit.
No database operations, merge or P2-C work occurred.

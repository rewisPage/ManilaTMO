# P7-C executable publishing and installation verification

9 December 2026 (Asia/Manila). **Implementation and local automated verification
complete; owner acceptance pending.** Executed under explicit approval of
[P7_C_PLAN.md](P7_C_PLAN.md). Clean-machine testing is unavailable as confirmed by
the owner; private login/visual acceptance is not claimed. Stop before P7-D/P8.

## Authorization and baseline

The owner approved implementing the presented P7-C plan. This includes local
package/test artifacts, bounded publishing/test/documentation changes and read-only
SQL verification. It does not authorize SQL writes, provisioning, backup/photo
migration, restore, service/permissions changes, software installation or Git writes.
P7-D/P8 remain unauthorized. Earlier stop-before-P7-C text is historical.

Branch `codex/p7-a-hardening`, HEAD `864c4049872ec6fe288cec8330c451b0e0e82144`.
Entry: 33 modified, ten untracked files, nothing staged. Captured 370 source files
and four runtime images in `tmp/p7-c/implementation-bb7861e4469f4ef1866a2ce2310aacae/`.
All 275 P7-B tested-manifest entries and 41 Designer/resource entries matched at
planning. Owner records/assets/forms and pending P7-A/P7-B work were retained.

## Retained initial failures and corrections

- Read-only before fingerprint in restricted context: exit 1, SQL SSPI failure.
  Same command with normal Windows authentication: exit 0, ten tables/42,098 rows.
- Initial restricted full gate: **31/43**, no timeouts; twelve SQL modes failed
  authentication/connectivity. Offline/build checks passed; no settings/assertions
  were weakened. Evidence `tmp/regression-20261209-103245-1e82c9e5/`.
- Initial `dotnet restore src/ManilaTMO.WinForms/ManilaTMO.WinForms.csproj -r win-x64
  --locked-mode -p:SelfContained=true`: exit 1, NU1004 because the lock lacked RID
  metadata, plus restricted network NU1900 audit warning. Added `RuntimeIdentifiers`
  to application/tests and ran `dotnet restore ManilaTMO.sln -p:RestoreLockedMode=false`
  with normal network access: exit 0. Lock diffs only add win-x64 entries; existing
  dependency versions/content hashes remain unchanged. Later restores use locked mode.
- First package published successfully; self-contained runtime is **8.0.32**, while
  the development machine also has installed .NET 8.0.19. Target remains .NET 8.
- First verifier stopped on PowerShell 5.1 array wrapping before any test execution:
  `verification-18fbe4b8280f4d3d8b49658da58a0cef`. Corrected JSON-array assignment.
- Second verifier: package restore/build and three deployment checks passed, including
  all ten PDFs/previews; hidden-child window detection/closure failed. Evidence
  `verification-46afb0886dcc4ba99b57f0e455a286e7`, suite
  `checks-45f60a163a0a497bbc59a6f196324fd8` (3/4). Corrected the test to inspect
  enabled hidden controls and close only its child windows with WM_CLOSE. Added
  explicit safe-error-message assertions. No production Form change.
- Corrected first-package verifier passed **11/11**, no timeouts, under
  `verification-e601cbb68a6e49d1af5e1008ec507334`. That run exposed no application defect.
- Adding runtime-pack notices exposed a Windows PowerShell 5.1 extraction path-length
  failure before tests: `verification-ce42bb07cb1f4c3698362a7b0974526d`. Shortened only
  duplicated package metadata filenames to `package.nuspec`, retaining their bytes
  and package/version directory. Published a new ZIP; previous artifacts remain.
- Negative guard tests deliberately returned exit 1: a copied receipt with an invalid
  ZIP checksum was rejected before extraction, and `--published --deployment` from
  development output was rejected before any permitted deployment mode. These are
  expected rejections, not failed application checks. Logs are in the entry-evidence
  directory; no ZIP or source file was corrupted for these checks.

## Environment and manual limits

`dotnet --info`: SDK 10.0.402, Windows 10.0.19045, win-x64; no global.json.
The SDK builds the existing net8.0-windows target. Publish settings explicitly select
Release/win-x64/self-contained, no trimming/single-file/ReadyToRun. Runtime patch
selection is recorded in the receipt rather than assumed from the installed runtime.

The owner answered **No separate environment available** for clean-machine testing.
No VM or OS/software installation was attempted. Local loaded-runtime checks do not
substitute for a clean machine. Private owner credential entry/login, visual launch
review, physical printing, universal DPI/OS support and a Visual Studio Designer
round trip are not inferred. P6 owner acceptance remains historical evidence.

## Final results and preservation

The completed package is at:

`tmp/p7-c/publish-d679b4136369480487cf08befed5893b/ManilaTMO-win-x64.zip`

- ZIP bytes: **101,536,961**. SHA-256:
  `75C37D5A14ADE96AF5FBB29EC175C1C6DBA5107C5AE3913943076251ACCA86F9`.
- **591** payload files plus `SHA256.json`; payload bytes **217,346,568**.
- Runtime: Microsoft.NETCore.App and Microsoft.WindowsDesktop.App **8.0.32**.
- `publish-receipt.json` records the branch, HEAD, uncommitted-tree flag, SDK log,
  runtime and ZIP checksum; `source-manifest.json` records the publishing inputs.
- Core/desktop runtime licenses and package-supplied root notices/NuGet metadata are
  retained under `Licenses/Packages`; original QuestPDF notices remain. Only pinned
  application dependencies are used; PdfPig/test-host files are not in the ZIP.
- Generated packages/evidence remain ignored. No public upload, code signing,
  installer/service registration, SQL deployment or Git publication occurred.

### Executed command receipts

All commands ran from the repository root. Paths below are relative to it.

| Command/check | Actual outcome |
| --- | --- |
| `git status --short --branch`, `git log -5 --oneline`, `git diff --stat`, `git diff --cached --stat`, branch/HEAD and scoped source inspections | Read-only; retained owner/P7 work; no stage, reset, branch switch, commit, push or merge |
| `dotnet --info` | Exit 0; SDK/OS/installed-runtime observations above |
| `Get-FileHash` entry and comparison inventories | 370 existing files, four photos; protected comparisons described below |
| `powershell.exe -NoProfile -ExecutionPolicy Bypass -File tmp/p7-c/implementation-bb7861e4469f4ef1866a2ce2310aacae/Capture-ReadOnlyState.ps1 -Label before` | Restricted exit 1; normal-authentication retry exit 0, ten tables/42,098 rows |
| Initial RID locked restore and bounded lock refresh | Failure/correction recorded above; existing lock entries unchanged |
| `powershell.exe -NoProfile -ExecutionPolicy Bypass -File tools/Publish-ManilaTMO.ps1` | Three successful fresh publish runs: original package, notices package with long metadata names, final corrected package. Locked restore and Release publish exited 0 in each. Original production code/Designers are unchanged |
| `powershell.exe -NoProfile -ExecutionPolicy Bypass -File tools/Test-PublishedApplication.ps1 -PublishReceipt tmp/p7-c/publish-d679b4136369480487cf08befed5893b/publish-receipt.json -IncludeReadOnlySql` | **11/11**, exit 0, zero timeouts. Final evidence `tmp/p7-c/verification-998da5243296491a8bef0a3d2fd1e04d/` |
| `powershell.exe -NoProfile -ExecutionPolicy Bypass -File tools/Test-ImplementedModules.ps1 -IncludeReadOnlySql` | Restricted baseline **31/43**, then normal-authentication **43/43**, exit 0, no timeouts, 26 warnings/zero errors at `tmp/regression-20261209-104048-f884ebbc/`. Final current-source results: **43/43**, all entry exit codes 0, no timeouts, 26 warnings/zero errors at `tmp/regression-20261209-104627-deb0c5f3/`; resumed-shell qualification below |
| `powershell.exe -NoProfile -ExecutionPolicy Bypass -File tmp/p7-c/implementation-bb7861e4469f4ef1866a2ce2310aacae/Capture-ReadOnlyState.ps1 -Label after` | Exit 0 with normal Windows authentication; all stored values across ten tables/42,098 rows match the before fingerprint |
| Verifier with `invalid-checksum-receipt.json`; development DLL with `--published --deployment` | Both exit 1 as required; guard driver exits 0 after checking both rejection codes |
| PowerShell parser API on both new scripts | Zero parse errors |
| Bundled Python `-B -X utf8 .../Check-Preservation.py` | Entry-file scope, protected files/photos, package lock equality and local Markdown links pass; final receipt updated after handoff |
| Scoped `git diff --check` | Exit 0 for P7-C tracked changes |
| Whole-tree `git diff --check` | Exit 2; **674 preserved owner whitespace findings**; no owner formatting cleanup |

The publisher's exact build commands are locked `dotnet restore
src/ManilaTMO.WinForms/ManilaTMO.WinForms.csproj --locked-mode -r win-x64
-p:SelfContained=true`, followed by `dotnet publish` on the same project with
`--no-restore -c Release -r win-x64 --self-contained true -p:PublishSingleFile=false
-p:PublishTrimmed=false -p:PublishReadyToRun=false -o <new-package-directory>`.
The verifier uses matching restore/publish flags for the smoke-test project, in a
different output directory. All shared files must match; only twelve test-host and
PdfPig files were added to the verification copy. Source Debug builds remain separate.

### Final published-package test detail

| Mode/check | Actual result |
| --- | --- |
| Extraction, manifest, test-host locked restore/publish, final package preservation | All pass as part of the 11-entry wrapper |
| `--published --deployment` | **4/4**: every packaged file hash and assembly/runtime path; adjacent config independent of CWD; all ten synthetic PDF/preview outputs; actual child EXE negative settings and Retry |
| `--published --ui` | **12/12** existing synthetic authentication/navigation/logout/lifecycle UI checks |
| `--published --deployment-readonly-sql` | **1/1**: actual EXE transitions from safe connection errors to Login after corrected configuration/Retry; its bundled coreclr path verified |
| `--published --drivers-ui-sql` | **1/1** populated real driver cells/statuses |
| `--published --vehicles-ui-sql` | **1/1** populated real vehicle cells/statuses |
| `--published --ticket-read-readonly-sql` | **6/6**, including existing ticket/charge cells and all four finalized photographs; no recovery promotion/cleanup |
| `--published --reports-integration-readonly-sql` | **14/14**, all ten independent SQL/grid/preview/saved-PDF comparisons and preservation checks |

Final deployment suites: `tmp/p7-c/checks-cd6fb1b9a21d40098cb08703a51bc0ac/`
and `checks-50abe216fd474ed3bddeee0beaa01b0b/`. Each records loaded assembly/runtime
locations. Final live report matrix: `tmp/p6-d/5741db3e9eb34f1cbd2b25ae99535da3/`.
Tests launched the EXE hidden and inspected control state. These checks establish
execution from packaged files, not a visual/manual credential-entry result.

### Final regression, preservation and handoff

Final full-gate evidence: `tmp/regression-20261209-104627-deb0c5f3/results.csv`.
All **43** build/test entries have exit code **0** and `TimedOut=False`. The build
has **26 warnings/zero errors**; normalized distinct warning messages match P7-B
exactly (18 distinct messages, zero additions/removals). Hardening **73/73**, PDF
**27/27**, final report integration **14/14**, connection checks **15/15**.
Final report integration evidence: `tmp/p6-d/fa018c26d4b84ef38ae4bcfc15c47b3b/`.

The final shell session had already been released when the owner requested
continuation. A `write_stdin` poll returned `Unknown process id 81465`. The
completed CSV and final report/connection logs were then read directly and the
**278/278** final source hashes rechecked. The per-check exit codes and complete
results establish the reported pass; the final wrapper's terminal exit receipt was
not recovered. No unnecessary rebuild/test rerun or inferred terminal exit is claimed.

The before/after database fingerprints match every stored value in all ten tables,
including password hashes, existing owner records, soft-deletion metadata and
historical fine/name snapshots. All **four photos** retain their exact paths,
lengths and hashes; no additional photo file appeared. All **41 Designer/resource
files** and **75 protected files** (including assets, SQL scripts and original
planning/course documents) match entry. No production C# source or Form layout changed.

Of **370** entry files, **360** are unchanged and **ten** changed within the approved
project/RID/test/readme/handoff scope; none were removed. Six P7-C files are additive.
Original lock target entries are identical; the added RID entries use the same
resolved package versions and content hashes. The final source manifest has **278**
entries. The entry/evidence directory contains `preservation-and-documentation.json`
and `final-source-manifest.json`; final documentation checks include local links,
code fences, new-file whitespace and scoped Git whitespace.

The publisher's input manifest captures its publication-time documentation.
Subsequent verification/status receipts are documentation-only updates; the
packaged INSTALL guide, production/test/tool source and final ZIP remain unchanged.
The original ZIP and extracted package remained byte-identical throughout the
final package verification; the ZIP checksum was checked again on continuation.

The owner may now extract the delivered ZIP into a new short path and privately
review login, navigation, stored photos and PDF previews without saving changes.
That acceptance remains pending, as does any future clean-machine opportunity.
No software install, SQL write, reset, backup/photo migration, restore, service or
permission change, Git mutation, P7-D rehearsal/documentary or optional P8 occurred.
Remain on `codex/p7-a-hardening`, HEAD `864c404`, with all work uncommitted and
nothing staged. **Stop after P7-C; do not infer authorization for P7-D or P8.**

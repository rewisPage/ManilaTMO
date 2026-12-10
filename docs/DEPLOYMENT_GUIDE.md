# Manila-TMO executable deployment

P7-C. Windows x64, .NET 8 Windows Forms, local SQL Server. This folder package
contains the application and its .NET runtime. It does not install SQL Server,
create a database, provision accounts, copy ticket photographs, or restore data.

## Install and run

1. Obtain the complete `ManilaTMO-win-x64.zip` and its separately recorded SHA-256
   from the delivery receipt. Compare with `Get-FileHash -Algorithm SHA256`.
2. Extract every file to a **new** versioned folder, for example a ManilaTMO
   release folder under your Documents directory. Keep the extraction path short
   for Windows tools that retain the 260-character path limit. Do not run inside the ZIP or
   copy only the EXE. Keep DLLs, native libraries, fonts, configuration and notices.
3. Confirm a local SQL Server Database Engine is running and the intended database
   already exists. SSMS alone is not a database engine. Fresh setup or recovery
   requires the separately reviewed database setup or paired backup/restore guide
   in the source repository; never reset existing records to match sample seeds.
4. Review `appsettings.json` next to `ManilaTMO.exe`. The default target is
   `.\SQLEXPRESS`, database `ManilaTMO`, Windows Integrated Security. Preserve
   `Encrypt=True;TrustServerCertificate=True`; do not add SQL passwords. JSON
   escapes a backslash as `\\`. Only local SQL targets are accepted. There is no
   automatic `appsettings.local.json` or environment-variable override.
5. Run `ManilaTMO.exe` as the intended Windows user. Normal operation does not
   require running as administrator. Windows/SQL permissions are prerequisites;
   do not automatically grant privileges after a connection failure.
6. Enter the existing predefined personnel credentials privately. Verify navigation,
   searches, stored-photo viewing and the ten reports. Deployment validation does
   not authorize creating, editing or deleting records.

## Data, photographs and logs

The database is external to the application folder. Photographs remain under
`%LOCALAPPDATA%\ManilaTMO\TicketPhotos`; diagnostics use
`%LOCALAPPDATA%\ManilaTMO\Logs`. These paths belong to the Windows user, not the
personnel login. Switching Windows users does not transfer photos or SQL access.
Preserve the whole photo tree, including recovery markers and staging files.
Do not run recovery/cleanup against another database identity. SQL stores relative
photo paths, so a database backup alone is not a complete recovery set.

Use a new output filename for PDF exports during verification. No PDF reader is
needed for the application's own preview. Existing owner artwork and the report
logo remain embedded. PDF rendering uses the bundled Lato font/native libraries.

## Upgrade and revert

Close the app normally. Extract the next approved package into a separate folder,
review its adjacent connection settings, then launch it under the same Windows
user. Retain the previous folder. Reverting means launching that retained version
after closing the new one, provided its database compatibility has been confirmed.
This P7-C package includes no migration. Never overwrite configuration, database
files, photographs or an existing release as an upgrade shortcut.

## Troubleshooting

- Connection failure: confirm local instance/database, Windows authentication and
  intended user permissions. Fix only the intended package's settings and use
  Retry; the application rereads the file. Do not weaken encryption or stop services.
- Missing/malformed settings: restore a reviewed copy beside the executable.
- Missing PDF/native library: re-extract the **whole** verified package to a new
  folder. Do not download random DLLs or rely on development-machine folders.
- Missing photo: check the intended Windows user's photo tree and approved paired
  recovery procedure. Viewing does not recreate a missing original photograph.
- Access denied: select a user-writable PDF destination and inspect local diagnostic
  logs. Do not publish logs or personal records as part of a software ZIP.
- Windows trust/security prompt: the coursework package is unsigned. Verify its
  origin/checksum and follow local policy; do not disable security protections.

## Build and verify from source

From the repository root, with the .NET SDK and pinned dependencies available:

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File tools/Publish-ManilaTMO.ps1
powershell.exe -NoProfile -ExecutionPolicy Bypass -File tools/Test-PublishedApplication.ps1 -PublishReceipt <publish-receipt.json> -IncludeReadOnlySql
```

The publisher uses Release/win-x64/self-contained, no trimming, no single-file
bundling and no ReadyToRun. Locked restore may need network access to fetch pinned
packages/runtime packs. Record the SDK and bundled runtime from the receipt;
self-contained runtime updates require a new tested package. The target remains
.NET 8; the SDK version is not the application's framework version.

The verifier uses a new extraction directory containing spaces, checks every file
hash, and uses a separate verification copy for test-only components. It never
adds smoke tests/PdfPig to the distributable. Read-only SQL checks do not provision
accounts, update login timestamps, or run mutation/rollback fixture suites.

Development and local published-package checks do not prove every clean-machine,
Windows version, display scale, printer, or private-login scenario. Consult the
P7-C verification record for actual results and pending manual/clean-machine checks.
Final acceptance and full demonstration rehearsal are P7-D and need separate approval.

## Notices

Preserve `Licenses/QuestPDF/` and `Licenses/Packages/`. The latter retains original
runtime-pack licenses and package-supplied top-level notices/NuGet metadata.
`THIRD_PARTY_NOTICES.md` records the pinned coursework PDF dependencies. Its source
paths refer to the repository; deployed QuestPDF notices are under `Licenses/`.
No new rights to the owner-provided artwork are granted by this package.

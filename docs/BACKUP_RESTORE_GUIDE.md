# Manual database and photograph backup/restore

P7-B, 9 December 2026 (Asia/Manila).

**Procedure only: no backup, photograph copy or restore was executed in P7-B.**
The owner must separately approve the exact operation, server/database, paths,
quiet window and disposable rehearsal target before execution. Permission to
write this guide is not permission to replace data or files.

## What a recovery set contains

1. A full SQL backup of the intended `ManilaTMO` database, including all ten tables,
   accounts/hashes, soft-deleted tickets and recorded charge names/fines.
2. The entire photo tree from the Windows profile actually used to run the app:
   `%LOCALAPPDATA%\ManilaTMO\TicketPhotos\`, including hidden `.staging` and
   `.pending` subdirectories, JSON markers and lock files if present.
3. An inventory of relative paths, lengths and SHA-256 file hashes; the backup's
   identity, timestamps/timezone, SQL version, database name, Windows profile and
   relevant application/source version. Keep this private with the recovery set.

The database contains relative photo paths, not image bytes. SQL backup cannot
include files from the Windows user's photo directory. Logs and exported PDFs
are separate outputs; neither substitutes for this paired recovery set.

## Consistency and privacy before copying

- Arrange a quiet application window. Let saves/reconciliation finish; exit the
  application normally and confirm no other application/test/writer is using the
  database or photo store. Do not kill a process mid-save or stop SQL Server.
- Inventory the complete photo tree before backup. If pending work remains, retain
  its files and document the condition. Do not purge files or force recovery as a
  backup-preparation step; recovery can mutate the file tree and needs its own review.
- Keep the application/writers closed through SQL backup, photo copy and comparison.
  If source rows/files change during the window, mark the pair inconsistent and
  arrange another approved capture. Timestamps alone do not prove consistency.
- Choose a new, uniquely named destination outside the repository, with adequate
  space and access restricted to the owner/maintainer and necessary SQL service
  account. Do not put backups into a source/publication folder or public share.
- A SQL backup contains personal records and password hashes even if filenames
  look harmless. Treat backups, manifests and recovery markers as private.
- Existing Git rules ignore `.bak`, `.mdf`, `.ldf`, `.ndf`, `.trn`, logs and `tmp/`.
  They intentionally do not ignore every image, because owner artwork is source.
  Keep runtime photos/recovery sets outside the repository; an arbitrary image
  copied into a tracked folder is not automatically protected from publication.
  Inspect the exact staged file list before any separately authorized release.

## Manual SSMS SQL backup

After separate approval:

1. Connect SSMS to the intended Database Engine using Windows authentication.
   Confirm the server is `.\SQLEXPRESS`, then select **ManilaTMO** explicitly.
   Record the actual server/version/database; do not rely only on a query tab title.
2. Right-click the database: **Tasks > Back Up**. Select **Full**, component
   **Database**, and **Copy-only backup** for this standalone recovery capture.
   Copy-only full backup does not change the differential backup base.
   [Microsoft copy-only guidance](https://learn.microsoft.com/en-us/sql/relational-databases/backup-restore/copy-only-backups-sql-server)
3. Use one approved, new `.bak` destination. Remove unwanted entries from the dialog's
   destination list (this is not deletion of their files). Verify the destination
   filename does not already exist. Do not select overwrite/format-existing-media
   options and do not reuse a backup filename.
4. Enable **Perform checksum before writing to media** and **Verify backup when
   finished** where exposed by the installed SSMS version. Do not enable
   continue-on-error. Review the generated SQL before execution if any option is
   unclear. Confirm Full/Copy-only, the one target database and the one new path.
5. Execute and record the completion message or exact failure. Confirm the new file
   exists, has nonzero length and is readable by the authorized operator. SQL
   Server's service account needs access to the destination; the SSMS user's access
   alone does not prove this. Do not change permissions automatically on failure.
   [Microsoft full-backup procedure](https://learn.microsoft.com/en-us/sql/relational-databases/backup-restore/create-a-full-database-backup-sql-server)

Verify the actual approved file with SQL tools, substituting its exact path:

```sql
-- Reads backup metadata/content; does not restore a database.
RESTORE HEADERONLY FROM DISK = N'<approved absolute backup path>';
RESTORE FILELISTONLY FROM DISK = N'<approved absolute backup path>';
RESTORE VERIFYONLY FROM DISK = N'<approved absolute backup path>'
    WITH FILE = 1, CHECKSUM, STOP_ON_ERROR;
```

For a new one-set backup, `FILE=1` is expected; confirm the actual Position in
HEADERONLY. Check the database identity, Full type, copy-only/checksum indicators,
backup start/finish and source engine version. Record file length and SHA-256;
compare that hash after transferring the `.bak` to separate storage. A file hash
establishes identical copied bytes, not database recoverability.

`VERIFYONLY` checks completeness/readability and applicable checksums; it does not
perform a restore or validate the internal data structure. Record **backup verified**
separately from **restore rehearsed**.
[Microsoft VERIFYONLY reference](https://learn.microsoft.com/en-us/sql/t-sql/statements/restore-statements-verifyonly-transact-sql)

## Separate whole-photo-tree copy

After approval of the source profile and new destination, while writers remain closed:

1. Resolve `%LOCALAPPDATA%` as the application's Windows user, not the SQL service
   account or another administrator. Record the full source path privately.
2. Enable viewing hidden items. Inventory every file recursively, including hidden
   files; retain relative path, length and SHA-256. Do not follow a junction or
   symbolic link outside the intended tree: stop and inspect unexpected reparse points.
3. Copy the **whole** `TicketPhotos` directory to a fresh empty destination in the
   same recovery set as the `.bak`. Preserve generated names, extension, subdirectories
   and recovery metadata. Copy; do not move. Do not use mirror/purge/delete options.
4. Compare the source and copy by relative path, file count, length and hash. Recheck
   the source inventory after copying to detect changes during capture. Report
   missing, extra or mismatched files; a count-only match is insufficient.
5. Retain both originals and the new copy. No old image is removed because it lacks
   a current ticket reference: retained evidence and uncertain-operation files may
   still matter. Record completion and any inaccessible file as a failure/limit.

P7-B observed four finalized image files (three JPEGs and one PNG) in the current
profile; this is an observation, not a fixed expected count or a claim that all four
are referenced. Future backups must enumerate the actual entire tree.

## Isolated restore rehearsal: separate approval required

Restoring can replace an entire database. **Never restore over the owner's
ManilaTMO or either existing verification/fixture database by default.** The
approval must name the source backup, absent disposable destination database,
all new MDF/LDF paths, isolated Windows profile/photo destination and allowed
validation actions. No deletion of that rehearsal environment is implied.

Preferred full application rehearsal: an isolated Windows machine/VM with a fresh
profile, compatible SQL Server, and the original database name. This avoids sharing
the owner's profile-local photo root. Installing/configuring that environment is
not part of P7-B execution. On the same server, a new database name can be used for
SQL validation, but existing setup/deployed-test allowlists do not accept arbitrary
names; do not remove their guards or redirect application tests blindly.

Procedure after approval:

1. Verify the recovery-set inventory and SQL backup metadata/checksum first. A
   backup from a newer SQL Server cannot be restored to an older engine. Review
   version/feature compatibility and Windows-login mapping before application use.
2. Confirm the disposable destination database and **every** physical database file
   path are absent. Inspect FILELISTONLY for all logical files. In SSMS choose
   **Databases > Restore Database > Device**, select the approved `.bak`, set the
   explicit new destination and relocate every logical file to the approved paths.
3. Review the generated RESTORE statement: correct source/backup position,
   destination and `MOVE` mapping for each file; no `WITH REPLACE`, file overwrite,
   owner-database disconnect, SINGLE_USER or service-control operation. Stop if
   SSMS proposes an existing destination or paths. Recovery of an existing damaged
   production database is a different plan, not an extension of this rehearsal.
   [Microsoft relocation procedure](https://learn.microsoft.com/en-us/sql/relational-databases/backup-restore/restore-a-database-to-a-new-location-sql-server)
4. Restore, retain its actual result, confirm ONLINE, then run `DBCC CHECKDB` with
   no repair options and `DBCC CHECKCONSTRAINTS`. Compare all ten table counts,
   schema/guards and data fingerprints with the captured source baseline. Check
   historical charges, deleted tickets, number uniqueness and account mappings;
   do not print hashes or full personal records. Backup verification alone does
   not establish these results.
5. Copy the photo backup into the **isolated app user's** original relative
   `ManilaTMO\TicketPhotos` location only when that destination is new/empty and
   separately approved. Compare its full manifest. Never merge over the current
   owner's photo root or point a rehearsal at it.
6. Use an isolated application/configuration copy after explicit configuration
   approval. Confirm connection identity before private owner login. Read existing
   tickets with photographs, missing-media behavior and historical fines, then
   preview reports without editing records. Record login/photo/report observations
   separately from SQL integrity and automated tests.

Finalized photo references are relative filenames. Pending creation markers also
bind the normalized configured server alias and database name, ticket/attempt,
personnel/account, request hash and bytes; changing the server alias or database
name can invalidate reconciliation, even if aliases resolve to the same server. The photo root is not
selected by a JSON configuration key: production uses the current Windows profile.
Do not rename/edit markers or call a recovery action on copied uncertain files to
make a renamed-target rehearsal pass. Preserve and report that recovery limitation.

## Evidence and stop conditions

Retain: approved scope; quiet-window times; source/destination identities; SQL
completion/verification output; backup size/hash; complete photo comparison;
restore/DBCC results if actually performed; table/history/account comparison;
manual app/photo-link observations; deviations and failures. Mark each item
Executed / Passed / Failed / Not executed, rather than treating instructions as proof.

Stop on target ambiguity, source changes, missing files, checksum/DBCC errors,
permission failures, incompatible versions or proposed overwrite. Do not repair,
reset, purge, disable encryption/constraints or rerun durable fixtures. Existing
owner data and the original recovery set remain intact for review.

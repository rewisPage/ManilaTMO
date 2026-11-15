:ON ERROR EXIT
-- Required SQLCMD variables: DatabaseName, AllowDatabaseChanges.
-- Missing variables fail closed. ALLOW must only be supplied after separate owner approval.
-- CREATE DATABASE is deliberately outside a transaction. No DROP/ALTER or data reset.
USE [master];
GO
SET NOCOUNT ON;
IF @@TRANCOUNT <> 0
    THROW 51005, 'Run P1-A setup in a session without an existing transaction.', 1;
SET IMPLICIT_TRANSACTIONS OFF;
IF N'$(DatabaseName)' COLLATE Latin1_General_100_BIN2 NOT IN (N'ManilaTMO', N'ManilaTMO_P1A_Verification')
    THROW 51000, 'P1-A target must be ManilaTMO or ManilaTMO_P1A_Verification.', 1;
IF N'$(AllowDatabaseChanges)' COLLATE Latin1_General_100_BIN2 <> N'ALLOW'
    THROW 51001, 'Database changes are denied. Separate execution approval and AllowDatabaseChanges=ALLOW are required.', 1;
IF CONVERT(int, SERVERPROPERTY('ProductMajorVersion')) < 14
    THROW 51006, 'P1-A scripts require SQL Server 2017 or later.', 1;
IF NOT EXISTS (SELECT 1 FROM sys.fn_helpcollations() WHERE name = N'Latin1_General_100_CI_AS_SC')
    THROW 51007, 'The approved Latin1_General_100_CI_AS_SC collation is unavailable.', 1;
IF ISNULL(HAS_PERMS_BY_NAME(NULL, NULL, 'VIEW ANY DATABASE'), 0) <> 1
    THROW 51008, 'Database visibility is insufficient to establish target absence. No database will be created.', 1;

IF DB_ID(N'$(DatabaseName)') IS NULL
BEGIN
    IF ISNULL(HAS_PERMS_BY_NAME(NULL, NULL, 'CREATE ANY DATABASE'), 0) <> 1
        THROW 51009, 'This Windows login lacks CREATE ANY DATABASE permission.', 1;
    -- Fixed statements avoid generating arbitrary database identifiers.
    IF N'$(DatabaseName)' COLLATE Latin1_General_100_BIN2 = N'ManilaTMO'
        EXEC sys.sp_executesql N'CREATE DATABASE [ManilaTMO] COLLATE Latin1_General_100_CI_AS_SC;';
    ELSE
        EXEC sys.sp_executesql N'CREATE DATABASE [ManilaTMO_P1A_Verification] COLLATE Latin1_General_100_CI_AS_SC;';
    PRINT 'Created the explicitly approved empty P1-A database.';
END
ELSE
    PRINT 'Target already exists; no database creation, replacement, or configuration change was performed.';

-- Express databases may auto-close; opening the target makes catalog properties
-- available without changing AUTO_CLOSE or any other database setting.
GO
USE [$(DatabaseName)];
GO
IF NOT EXISTS
(
    SELECT 1 FROM sys.databases WHERE name = N'$(DatabaseName)' AND database_id > 4
      AND state_desc = N'ONLINE' AND is_read_only = 0
      AND collation_name = N'Latin1_General_100_CI_AS_SC' AND compatibility_level >= 140
)
    THROW 51004, 'Target state, collation, or compatibility differs from the P1-A contract; inspect it without automatic repair.', 1;
SELECT name, state_desc, is_read_only, collation_name, compatibility_level
FROM sys.databases WHERE name = N'$(DatabaseName)';

:ON ERROR EXIT
-- Read-only. Required SQLCMD variable: DatabaseName.
-- Run from the repository root. This script never creates a database or objects.
USE [master];
GO
SET NOCOUNT ON;
IF N'$(DatabaseName)' COLLATE Latin1_General_100_BIN2 NOT IN (N'ManilaTMO', N'ManilaTMO_P1A_Verification')
    THROW 51000, 'P1-A target must be ManilaTMO or ManilaTMO_P1A_Verification.', 1;
IF CONVERT(int, SERVERPROPERTY('ProductMajorVersion')) < 14
    THROW 51006, 'P1-A scripts require SQL Server 2017 or later.', 1;
IF NOT EXISTS (SELECT 1 FROM sys.fn_helpcollations() WHERE name = N'Latin1_General_100_CI_AS_SC')
    THROW 51007, 'The approved Latin1_General_100_CI_AS_SC collation is unavailable.', 1;

SELECT CONVERT(nvarchar(128), SERVERPROPERTY('ServerName')) AS ServerName,
       CONVERT(nvarchar(128), SERVERPROPERTY('ProductVersion')) AS ProductVersion,
       CONVERT(nvarchar(128), SERVERPROPERTY('Edition')) AS Edition,
       CONVERT(nvarchar(128), SERVERPROPERTY('Collation')) AS ServerCollation,
       HAS_PERMS_BY_NAME(NULL, NULL, 'CREATE ANY DATABASE') AS CanCreateDatabase,
       HAS_PERMS_BY_NAME(NULL, NULL, 'VIEW ANY DATABASE') AS CanViewDatabases,
       IS_SRVROLEMEMBER('sysadmin') AS IsSysadmin;
SELECT N'$(DatabaseName)' AS RequestedDatabase,
       DB_ID(N'$(DatabaseName)') AS DatabaseID,
       CASE WHEN DB_ID(N'$(DatabaseName)') IS NULL THEN N'ABSENT OR NOT VISIBLE' ELSE N'EXISTS' END AS TargetStatus;
SELECT name, state_desc, user_access_desc, is_read_only, collation_name, compatibility_level
FROM sys.databases WHERE name = N'$(DatabaseName)';

IF ISNULL(HAS_PERMS_BY_NAME(NULL, NULL, 'VIEW ANY DATABASE'), 0) <> 1
    THROW 51008, 'Database visibility is insufficient to establish target absence. Obtain read access before creation.', 1;
PRINT 'Read-only preflight completed. Permissions do not grant owner approval to execute database-changing SQL.';

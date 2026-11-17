:ON ERROR EXIT
-- Run from repository root in SQLCMD mode. Separate owner execution approval required.
USE [master];
GO
IF N'$(DatabaseName)' COLLATE Latin1_General_100_BIN2 NOT IN (N'ManilaTMO',N'ManilaTMO_P1A_Verification')
    THROW 51100, 'P1-B target is not allowlisted.', 1;
IF DB_ID(N'$(DatabaseName)') IS NULL
    THROW 51101, 'P1-A schema must already exist.', 1;
GO
USE [$(DatabaseName)];
GO
SET NOCOUNT ON;
SET XACT_ABORT ON;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
IF @@TRANCOUNT <> 0 THROW 51102, 'Use a session without an existing transaction.', 1;
:setvar SchemaStage "COMPLETE"
:r database/verification/expected_schema.sql
:r database/verification/expected_indexes_and_guards.sql
:r database/verification/assert_schema.sql
DECLARE @Apply bit = 0;
:r database/p1-b/fixtures/license_types.sql
:r database/p1-b/fixtures/demonstration.sql
-- No hash values are returned. The setup tool additionally validates hash encoding.
IF (SELECT COUNT(*) FROM dbo.UserAccounts u JOIN dbo.AgencyPersonnel p ON p.PersonnelID=u.PersonnelID
    WHERE (p.PersonnelNumber='DEMO-P001' AND u.Username=N'demo.encoder01'
        OR p.PersonnelNumber='DEMO-P002' AND u.Username=N'demo.encoder02') AND p.IsActive=1 AND u.IsActive=1
        AND u.PasswordHash LIKE N'PBKDF2-SHA256$v1$600000$%') <> 2
    THROW 51125, 'Provision both predefined personnel accounts before final acceptance.', 1;
-- Capture integrity failures so a violated existing constraint gives a nonzero exit.
CREATE TABLE #ConstraintFailures ([Table] nvarchar(max), [Constraint] nvarchar(max), [Where] nvarchar(max));
INSERT #ConstraintFailures EXEC (N'DBCC CHECKCONSTRAINTS WITH ALL_CONSTRAINTS, ALL_ERRORMSGS;');
IF EXISTS (SELECT 1 FROM #ConstraintFailures)
    THROW 51126, 'DBCC detected constraint violations. Existing data was not changed.', 1;
SELECT N'GeographicLocations' AS TableName,COUNT_BIG(*) AS ActualRows FROM dbo.GeographicLocations
UNION ALL SELECT N'LicenseTypes',COUNT_BIG(*) FROM dbo.LicenseTypes
UNION ALL SELECT N'Drivers',COUNT_BIG(*) FROM dbo.Drivers
UNION ALL SELECT N'Vehicles',COUNT_BIG(*) FROM dbo.Vehicles
UNION ALL SELECT N'Violations',COUNT_BIG(*) FROM dbo.Violations
UNION ALL SELECT N'AgencyPersonnel',COUNT_BIG(*) FROM dbo.AgencyPersonnel
UNION ALL SELECT N'TrafficEnforcers',COUNT_BIG(*) FROM dbo.TrafficEnforcers
UNION ALL SELECT N'Tickets',COUNT_BIG(*) FROM dbo.Tickets
UNION ALL SELECT N'TicketViolations',COUNT_BIG(*) FROM dbo.TicketViolations
UNION ALL SELECT N'UserAccounts',COUNT_BIG(*) FROM dbo.UserAccounts;
PRINT 'PASS: seed values/counts and DBCC integrity. Acceptance also requires setup-tool verify.';

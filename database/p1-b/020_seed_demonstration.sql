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
IF N'$(AllowDatabaseChanges)' COLLATE Latin1_General_100_BIN2 <> N'ALLOW'
    THROW 51103, 'Separate P1-B execution approval and AllowDatabaseChanges=ALLOW required.', 1;
SET TRANSACTION ISOLATION LEVEL SERIALIZABLE;
BEGIN TRY
BEGIN TRANSACTION;
DECLARE @Apply bit = 1;
:r database/p1-b/fixtures/license_types.sql
:r database/p1-b/fixtures/demonstration.sql
COMMIT TRANSACTION;
PRINT 'PASS: P1-B seed transaction committed. Existing matching records retained.';
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;

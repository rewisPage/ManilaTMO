:ON ERROR EXIT
-- Required SQLCMD variables: DatabaseName, AllowDatabaseChanges.
-- Run after 002. Only a verified base-only or complete schema is accepted.
-- No replacement/ALTER of existing indexes or triggers, and no data changes.
USE [master];
GO
IF N'$(DatabaseName)' COLLATE Latin1_General_100_BIN2 NOT IN (N'ManilaTMO', N'ManilaTMO_P1A_Verification')
    THROW 51000, 'P1-A target must be ManilaTMO or ManilaTMO_P1A_Verification.', 1;
IF N'$(AllowDatabaseChanges)' COLLATE Latin1_General_100_BIN2 <> N'ALLOW'
    THROW 51001, 'Database changes are denied. Separate execution approval and AllowDatabaseChanges=ALLOW are required.', 1;
IF DB_ID(N'$(DatabaseName)') IS NULL
    THROW 51002, 'Target database does not exist. Run the separately approved database creation script first.', 1;
GO
USE [$(DatabaseName)];
GO
SET NOCOUNT ON;
SET XACT_ABORT ON;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
IF @@TRANCOUNT <> 0
    THROW 51005, 'Run P1-A setup in a session without an existing transaction.', 1;

-- Pre-validate without mutations. GO gives the post-validation fresh variable scope.
:r database/verification/expected_schema.sql
:r database/verification/expected_indexes_and_guards.sql
:setvar SchemaStage "BASE"
:r database/verification/assert_schema.sql
GO
BEGIN TRY
BEGIN TRANSACTION;
:r database/verification/expected_schema.sql
:r database/verification/expected_indexes_and_guards.sql

IF NOT EXISTS
(
    SELECT 1 FROM sys.indexes AS i JOIN sys.tables AS t ON t.object_id = i.object_id
    WHERE t.is_ms_shipped = 0 AND i.is_primary_key = 0 AND i.is_unique_constraint = 0
)
AND NOT EXISTS (SELECT 1 FROM sys.triggers WHERE is_ms_shipped = 0)
BEGIN
    DECLARE @CreateTable sysname, @CreateIndex sysname, @CreateKeys nvarchar(200), @CreateSql nvarchar(max);
    DECLARE IndexCursor CURSOR LOCAL FAST_FORWARD FOR
        SELECT TableName, IndexName, KeyColumns FROM @ExpectedIndexes ORDER BY TableName, IndexName;
    OPEN IndexCursor;
    FETCH NEXT FROM IndexCursor INTO @CreateTable, @CreateIndex, @CreateKeys;
    WHILE @@FETCH_STATUS = 0
    BEGIN
        -- Identifiers come only from the checked-in contract, never user data.
        SET @CreateSql = N'CREATE NONCLUSTERED INDEX ' + QUOTENAME(@CreateIndex)
            + N' ON dbo.' + QUOTENAME(@CreateTable) + N' ([' + REPLACE(@CreateKeys, N',', N'],[') + N']);';
        EXEC sys.sp_executesql @CreateSql;
        FETCH NEXT FROM IndexCursor INTO @CreateTable, @CreateIndex, @CreateKeys;
    END;
    CLOSE IndexCursor;
    DEALLOCATE IndexCursor;

    DECLARE GuardCursor CURSOR LOCAL FAST_FORWARD FOR
        SELECT Definition FROM @ExpectedGuards ORDER BY TriggerName;
    OPEN GuardCursor;
    FETCH NEXT FROM GuardCursor INTO @CreateSql;
    WHILE @@FETCH_STATUS = 0
    BEGIN
        EXEC sys.sp_executesql @CreateSql;
        FETCH NEXT FROM GuardCursor INTO @CreateSql;
    END;
    CLOSE GuardCursor;
    DEALLOCATE GuardCursor;
END;

-- Also detects concurrent/incompatible changes between preflight and this transaction.
-- Failure rolls back only the changes made by this invocation.
:setvar SchemaStage "COMPLETE"
:r database/verification/assert_schema.sql
COMMIT TRANSACTION;
PRINT 'P1-A complete schema verified: eight search indexes and six guards. No application data was inserted.';
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;

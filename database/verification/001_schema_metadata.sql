:ON ERROR EXIT
-- Read-only entry point; required SQLCMD variables: DatabaseName, SchemaStage.
-- Use COMPLETE for acceptance. BASE permits base-only or fully complete schemas.
USE [master];
GO
IF N'$(DatabaseName)' COLLATE Latin1_General_100_BIN2 NOT IN (N'ManilaTMO', N'ManilaTMO_P1A_Verification')
    THROW 51000, 'P1-A target must be ManilaTMO or ManilaTMO_P1A_Verification.', 1;
IF DB_ID(N'$(DatabaseName)') IS NULL
    THROW 51002, 'Target database does not exist; metadata verification cannot pass.', 1;
GO
USE [$(DatabaseName)];
GO
SET NOCOUNT ON;
:r database/verification/expected_schema.sql
:r database/verification/expected_indexes_and_guards.sql
:r database/verification/assert_schema.sql

-- Actual counts, not approximate catalog estimates. This remains useful after P1-B;
-- the P1-A execution record must additionally confirm all ten counts are zero.
DECLARE @RowCounts TABLE (TableName sysname NOT NULL, [RowCount] bigint NOT NULL);
DECLARE @CountTable sysname, @CountSql nvarchar(max), @Rows bigint;
DECLARE CountCursor CURSOR LOCAL FAST_FORWARD FOR
    SELECT name FROM sys.tables WHERE is_ms_shipped = 0 ORDER BY name;
OPEN CountCursor;
FETCH NEXT FROM CountCursor INTO @CountTable;
WHILE @@FETCH_STATUS = 0
BEGIN
    SET @CountSql = N'SELECT @Rows = COUNT_BIG(*) FROM dbo.' + QUOTENAME(@CountTable) + N';';
    EXEC sys.sp_executesql @CountSql, N'@Rows bigint OUTPUT', @Rows = @Rows OUTPUT;
    INSERT @RowCounts (TableName, [RowCount]) VALUES (@CountTable, @Rows);
    FETCH NEXT FROM CountCursor INTO @CountTable;
END;
CLOSE CountCursor;
DEALLOCATE CountCursor;
SELECT TableName, [RowCount] FROM @RowCounts ORDER BY TableName;
SELECT SUM([RowCount]) AS TotalApplicationRows FROM @RowCounts;

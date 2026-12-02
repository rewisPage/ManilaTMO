-- Approved expansion dataset; application execution separately gated.
:ON ERROR EXIT
-- SQLCMD, repository root. Required: DatabaseName, ImportMode, ExecutionApproval.
-- VALIDATE is scratch-only and rolls back. APPLY needs the target-specific token.
USE [master];
GO
IF N'$(DatabaseName)' COLLATE Latin1_General_100_BIN2 NOT IN (N'ManilaTMO',N'ManilaTMO_P1A_Verification')
    THROW 51357, 'P3.5 target not allowlisted.', 1;
IF DB_ID(N'$(DatabaseName)') IS NULL THROW 51358, 'P3.5 target must already exist.', 1;
IF NOT (
    (N'$(DatabaseName)'=N'ManilaTMO_P1A_Verification' AND N'$(ImportMode)' IN (N'VALIDATE',N'APPLY') AND N'$(ExecutionApproval)'=N'SCRATCH_APPROVED')
 OR (N'$(DatabaseName)'=N'ManilaTMO' AND N'$(ImportMode)'=N'APPLY' AND N'$(ExecutionApproval)'=N'APPLICATION_EXPANSION_APPROVED')
)
    THROW 51359, 'P3.5 requires explicit target-specific execution approval.', 1;
GO
USE [$(DatabaseName)];
GO
SET NOCOUNT ON;
SET XACT_ABORT ON;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
IF @@TRANCOUNT<>0 THROW 51360, 'Use a dedicated session without an existing transaction.', 1;
:setvar SchemaStage "COMPLETE"
:r database/verification/expected_schema.sql
:r database/verification/expected_indexes_and_guards.sql
:r database/verification/assert_schema.sql
:r database/p3-5/expansion_catalog.sql
DECLARE @P35Inserted int;
SET TRANSACTION ISOLATION LEVEL SERIALIZABLE;
BEGIN TRY
    BEGIN TRANSACTION;
    SELECT * INTO #P35Before FROM dbo.Violations;
    SELECT * INTO #P35ChargesBefore FROM dbo.TicketViolations;
    :r database/p3-5/apply_expansion.sql
    IF EXISTS (SELECT * FROM #P35Before EXCEPT SELECT * FROM dbo.Violations)
       OR EXISTS (SELECT v.* FROM dbo.Violations v JOIN #P35Before b ON b.ViolationID=v.ViolationID EXCEPT SELECT * FROM #P35Before)
        THROW 51361, 'P3.5 changed an existing violation.', 1;
    IF EXISTS (SELECT * FROM #P35ChargesBefore EXCEPT SELECT * FROM dbo.TicketViolations)
       OR EXISTS (SELECT * FROM dbo.TicketViolations EXCEPT SELECT * FROM #P35ChargesBefore)
        THROW 51362, 'P3.5 changed historical ticket charges.', 1;
    SELECT DB_NAME() AS TargetDatabase,N'$(ImportMode)' AS ImportMode,@P35Inserted AS InsertedRows,47-@P35Inserted AS MatchingRows;
    SELECT v.ViolationID,v.ViolationCode,v.ViolationName,v.Category,v.FineAmount,v.IsActive
    FROM dbo.Violations v JOIN #P35Catalog p ON v.ViolationCode=p.ViolationCode COLLATE Latin1_General_100_CI_AS_SC
    ORDER BY v.ViolationCode;
    IF N'$(ImportMode)'=N'VALIDATE'
    BEGIN
        ROLLBACK TRANSACTION;
        PRINT 'PASS: P3.5 scratch validation rolled back; identity allocation may advance.';
    END
    ELSE
    BEGIN
        COMMIT TRANSACTION;
        PRINT 'PASS: P3.5 approved import committed; matching records retained.';
    END;
END TRY
BEGIN CATCH
    IF XACT_STATE()<>0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;

:ON ERROR EXIT
-- Owner requested removal of demos. Deactivate, preserving referenced history.
USE [master];
GO
IF N'$(DatabaseName)' COLLATE Latin1_General_100_BIN2 NOT IN (N'ManilaTMO',N'ManilaTMO_P1A_Verification')
    THROW 51370, 'Demo retirement target not allowlisted.', 1;
IF NOT ((N'$(DatabaseName)'=N'ManilaTMO_P1A_Verification' AND N'$(ImportMode)'=N'VALIDATE' AND N'$(ExecutionApproval)'=N'SCRATCH_APPROVED')
     OR (N'$(DatabaseName)'=N'ManilaTMO' AND N'$(ImportMode)'=N'APPLY' AND N'$(ExecutionApproval)'=N'DEMO_REMOVAL_APPROVED'))
    THROW 51371, 'Demo removal requires target-specific owner authorization.', 1;
GO
USE [$(DatabaseName)];
GO
SET NOCOUNT ON;
SET XACT_ABORT ON;
IF @@TRANCOUNT<>0 THROW 51372, 'Use a dedicated session.', 1;
:setvar SchemaStage "COMPLETE"
:r database/verification/expected_schema.sql
:r database/verification/expected_indexes_and_guards.sql
:r database/verification/assert_schema.sql
DECLARE @Demos TABLE(Code varchar(20) PRIMARY KEY, Name nvarchar(150), Fine decimal(12,2));
INSERT @Demos VALUES ('DEMO-V01',N'FICTIONAL - Sample parking violation',100),('DEMO-V02',N'FICTIONAL - Sample sign violation',250),('DEMO-V03',N'FICTIONAL - Sample obstruction',500);
SET TRANSACTION ISOLATION LEVEL SERIALIZABLE;
BEGIN TRY
    BEGIN TRANSACTION;
    SELECT * INTO #BeforeCatalog FROM dbo.Violations;
    SELECT * INTO #BeforeCharges FROM dbo.TicketViolations;
    IF (SELECT COUNT(*) FROM dbo.Violations v JOIN @Demos d ON v.ViolationCode=d.Code)<>3
       OR EXISTS (SELECT 1 FROM dbo.Violations v JOIN @Demos d ON v.ViolationCode=d.Code
          WHERE CONVERT(varbinary(max),v.ViolationCode)<>CONVERT(varbinary(max),d.Code)
             OR CONVERT(varbinary(max),v.ViolationName)<>CONVERT(varbinary(max),d.Name)
             OR v.FineAmount<>d.Fine
             OR v.Category<>N'Fictional sample'
             OR v.ViolationDescription<>N'Coursework demonstration only; not an official offense or legal fine.')
        THROW 51373, 'Demonstration definitions differ; no automatic replacement allowed.', 1;
    UPDATE v SET IsActive=0,UpdatedAt=DATEADD(hour,8,SYSUTCDATETIME())
    FROM dbo.Violations v JOIN @Demos d ON v.ViolationCode=d.Code
    WHERE v.IsActive=1;
    DECLARE @Changed int=@@ROWCOUNT;
    IF EXISTS (SELECT ViolationID,ViolationCode,ViolationName,ViolationDescription,Category,FineAmount,CreatedAt FROM #BeforeCatalog
               EXCEPT SELECT ViolationID,ViolationCode,ViolationName,ViolationDescription,Category,FineAmount,CreatedAt FROM dbo.Violations)
       OR (SELECT COUNT(*) FROM #BeforeCatalog)<>(SELECT COUNT(*) FROM dbo.Violations)
        THROW 51374, 'Catalog definition or row count changed unexpectedly.', 1;
    IF EXISTS (SELECT * FROM #BeforeCatalog WHERE ViolationCode NOT IN (SELECT Code FROM @Demos)
               EXCEPT SELECT * FROM dbo.Violations WHERE ViolationCode NOT IN (SELECT Code FROM @Demos))
        THROW 51375, 'Non-demo rows changed unexpectedly.', 1;
    IF EXISTS (SELECT * FROM #BeforeCharges EXCEPT SELECT * FROM dbo.TicketViolations)
       OR EXISTS (SELECT * FROM dbo.TicketViolations EXCEPT SELECT * FROM #BeforeCharges)
        THROW 51376, 'Historical snapshots changed unexpectedly.', 1;
    IF EXISTS (SELECT 1 FROM dbo.Violations v JOIN @Demos d ON v.ViolationCode=d.Code WHERE v.IsActive<>0)
        THROW 51377, 'A demo is still active.', 1;
    SELECT DB_NAME() AS TargetDatabase,@Changed AS DeactivatedRows;
    IF N'$(ImportMode)'=N'VALIDATE'
    BEGIN
        ROLLBACK TRANSACTION;
        PRINT 'PASS: scratch demo retirement rolled back.';
    END
    ELSE
    BEGIN
        COMMIT TRANSACTION;
        PRINT 'PASS: demos retired from Active; historical references preserved.';
    END;
END TRY
BEGIN CATCH
    IF XACT_STATE()<>0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;

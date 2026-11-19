:ON ERROR EXIT
USE [ManilaTMO_P1A_Verification];
GO
SET NOCOUNT ON;
IF DB_NAME() <> 'ManilaTMO_P1A_Verification' OR @@TRANCOUNT <> 0 OR N'$(AllowDatabaseChanges)' <> 'ALLOW'
    THROW 51800,'Use the approved scratch database and a fresh session.',1;
DECLARE @case int=1, @ticket int, @violation int, @person int, @expected int, @actual int, @message nvarchar(4000);
DECLARE @outside int=(SELECT TOP(1) GeographicLocationID FROM dbo.GeographicLocations WHERE CityMunicipalityCode<>'1380600000');
IF @outside IS NULL THROW 51801,'Missing outside-Manila fixture reference.',1;
WHILE @case<=4
BEGIN
    BEGIN TRY
        BEGIN TRANSACTION;
        INSERT dbo.Tickets(TicketNumber,DriverID,VehicleID,TrafficEnforcerID,EncodedByPersonnelID,ViolationDateTime,GeographicLocationID,StreetLandmark)
        SELECT 'P1C-ROLLBACK',DriverID,VehicleID,TrafficEnforcerID,EncodedByPersonnelID,ViolationDateTime,GeographicLocationID,N'P1C test'
        FROM dbo.Tickets WHERE TicketNumber='DEMO-T001';
        IF @@ROWCOUNT<>1 THROW 51802,'Expected demo ticket.',1;
        SET @ticket=CONVERT(int,SCOPE_IDENTITY());
        SELECT @person=EncodedByPersonnelID FROM dbo.Tickets WHERE TicketID=@ticket;
        INSERT dbo.Violations(ViolationCode,ViolationName,ViolationDescription,Category,FineAmount)
        VALUES('P1C-ROLLBACK',N'Test',N'Rollback fixture',N'Test',25);
        SET @violation=CONVERT(int,SCOPE_IDENTITY());
        INSERT dbo.TicketViolations(TicketID,ViolationID,ViolationNameAtRecording,FineAmountAtRecording)
        VALUES(@ticket,@violation,N'Test',25);
        SET @expected=CASE @case WHEN 1 THEN 2627 WHEN 2 THEN 547 WHEN 3 THEN 51102 END;
        SET @actual=NULL;
        BEGIN TRY
            IF @case=1 INSERT dbo.TicketViolations(TicketID,ViolationID,ViolationNameAtRecording,FineAmountAtRecording) VALUES(@ticket,@violation,N'Test',25);
            IF @case=2 UPDATE dbo.Tickets SET DriverID=-1 WHERE TicketID=@ticket;
            IF @case=3 UPDATE dbo.Tickets SET GeographicLocationID=@outside WHERE TicketID=@ticket;
            IF @case=4
            BEGIN
                UPDATE dbo.Violations SET IsActive=0,ViolationName=N'Changed',FineAmount=99 WHERE ViolationID=@violation;
                UPDATE dbo.Tickets SET IsDeleted=1,DeletedAt=EncodedAt,DeletedByPersonnelID=@person WHERE TicketID=@ticket;
                IF NOT EXISTS(SELECT 1 FROM dbo.TicketViolations c JOIN dbo.Tickets t ON t.TicketID=c.TicketID
                    JOIN dbo.Violations v ON v.ViolationID=c.ViolationID WHERE t.TicketID=@ticket AND v.ViolationID=@violation
                    AND t.IsDeleted=1 AND t.DeletedByPersonnelID=@person AND v.IsActive=0 AND v.FineAmount=99
                    AND c.FineAmountAtRecording=25 AND c.ViolationNameAtRecording=N'Test')
                    THROW 51803,'Historical snapshot or references lost.',1;
            END;
        END TRY
        BEGIN CATCH
            SELECT @actual=ERROR_NUMBER(),@message=ERROR_MESSAGE();
        END CATCH;
        IF XACT_STATE()<>0 ROLLBACK;
        IF ISNULL(@actual,0)<>ISNULL(@expected,0) OR (@case=1 AND @message NOT LIKE '%UQ_TicketViolations_TicketID_ViolationID%')
            OR (@case=2 AND @message NOT LIKE '%FK_Tickets_DriverID%')
            THROW 51804,'Unexpected test result. Inspect the constraint and fixture.',1;
        IF EXISTS(SELECT 1 FROM dbo.Tickets WHERE TicketNumber='P1C-ROLLBACK') OR EXISTS(SELECT 1 FROM dbo.Violations WHERE ViolationCode='P1C-ROLLBACK')
            THROW 51805,'Fixture persisted.',1;
        PRINT CONCAT('PASS rollback case ',@case);
        SET @case+=1;
    END TRY
    BEGIN CATCH
        IF XACT_STATE()<>0 ROLLBACK;
        THROW;
    END CATCH;
END;

:ON ERROR EXIT
-- P1-A behavioral verification. WRITES SYNTHETIC FIXTURES, THEN ROLLS THEM BACK.
-- Run only after separate, explicit approval for database-changing execution.
-- Required SQLCMD variables (there are deliberately no permissive defaults):
--   DatabaseName=ManilaTMO_P1A_Verification  AllowDatabaseChanges=ALLOW
-- An omitted variable is a SQLCMD error; any other value is rejected below.
-- The scratch database must already have the complete P1-A schema and NO ROWS.
-- This script never creates/drops databases, truncates/deletes existing data,
-- reseeds identities, imports PSGC, or provisions a usable login account.
-- Rollback removes fixture rows but DOES NOT rewind identity counters.

IF CONVERT(varbinary(max), N'$(AllowDatabaseChanges)') <> CONVERT(varbinary(max), N'ALLOW')
    THROW 51980, 'Fixture writes require explicit AllowDatabaseChanges=ALLOW approval.', 1;
IF CONVERT(varbinary(max), N'$(DatabaseName)') <> CONVERT(varbinary(max), N'ManilaTMO_P1A_Verification')
    THROW 51981, 'Behavioral tests are restricted to ManilaTMO_P1A_Verification.', 1;
GO
USE [$(DatabaseName)];
GO
SET NOCOUNT ON;
SET XACT_ABORT ON;

IF DB_ID() <= 4 OR CONVERT(varbinary(max), DB_NAME()) <> CONVERT(varbinary(max), N'ManilaTMO_P1A_Verification')
    THROW 51982, 'Unexpected current database; no fixture writes are allowed.', 1;
IF @@TRANCOUNT <> 0
    THROW 51983, 'Run this script without an existing transaction.', 1;
IF (SELECT COUNT(*) FROM sys.tables WHERE is_ms_shipped = 0) <> 10
    THROW 51984, 'Expected exactly the ten P1-A application tables.', 1;

-- Validate the complete contract before any fixture writes. A mere table count
-- does not prove that keys, CHECKs, indexes, and guard triggers are present.
:r database/verification/expected_schema.sql
:r database/verification/expected_indexes_and_guards.sql
:setvar SchemaStage "COMPLETE"
:r database/verification/assert_schema.sql
GO

-- Empty-only preflight prevents test mutations of any existing application data.
IF EXISTS (SELECT 1 FROM dbo.LicenseTypes)
 OR EXISTS (SELECT 1 FROM dbo.GeographicLocations)
 OR EXISTS (SELECT 1 FROM dbo.Drivers)
 OR EXISTS (SELECT 1 FROM dbo.Vehicles)
 OR EXISTS (SELECT 1 FROM dbo.Violations)
 OR EXISTS (SELECT 1 FROM dbo.AgencyPersonnel)
 OR EXISTS (SELECT 1 FROM dbo.UserAccounts)
 OR EXISTS (SELECT 1 FROM dbo.TrafficEnforcers)
 OR EXISTS (SELECT 1 FROM dbo.Tickets)
 OR EXISTS (SELECT 1 FROM dbo.TicketViolations)
    THROW 51985, 'Scratch database contains rows. Stop; do not clear or overwrite them.', 1;

DECLARE @Cases TABLE
(
    TestID int IDENTITY(1,1) PRIMARY KEY,
    TestName nvarchar(160) NOT NULL,
    ExpectedError int NULL,
    ExpectedConstraint sysname NULL,
    ActionSql nvarchar(max) NOT NULL
);

-- NULL ExpectedError means the action must succeed and satisfy its assertions.
-- Values below are synthetic inputs to exercise storage rules, not legal fines,
-- official geography, an account-provisioning seed, or demonstration records.
INSERT @Cases (TestName, ExpectedError, ExpectedConstraint, ActionSql) VALUES
(N'Two charges, independent vehicle owner, nationwide residences and derived total', NULL, NULL,
 N'IF (SELECT COUNT(*) FROM dbo.TicketViolations WHERE TicketID=@t1)<>2 THROW 51990, ''Expected two charges.'',1;
 IF (SELECT SUM(FineAmountAtRecording) FROM dbo.TicketViolations WHERE TicketID=@t1)<>30.75 THROW 51990, ''Incorrect snapshot total.'',1;
 IF NOT EXISTS(SELECT 1 FROM dbo.Tickets t JOIN dbo.Drivers d ON d.DriverID=t.DriverID JOIN dbo.Vehicles v ON v.VehicleID=t.VehicleID WHERE t.TicketID=@t1 AND d.LicenseNumber<>v.OwnerLicenseNumber) THROW 51990, ''Owner and offending driver must be independent.'',1;
 IF NOT EXISTS(SELECT 1 FROM dbo.Drivers WHERE DriverID=@owner AND GeographicLocationID=@outside) OR NOT EXISTS(SELECT 1 FROM dbo.AgencyPersonnel WHERE PersonnelID=@p1 AND GeographicLocationID=@outside) THROW 51990, ''Nationwide residential links failed.'',1;'),
(N'Catalog fine and name edits preserve historical charge snapshots', NULL, NULL,
 N'UPDATE dbo.Violations SET FineAmount=999.99,ViolationName=N''SYNTHETIC CHANGED NAME'' WHERE ViolationID=@v1;
 IF EXISTS(SELECT 1 FROM dbo.TicketViolations WHERE ViolationID=@v1 AND (FineAmountAtRecording<>10.25 OR ViolationNameAtRecording<>N''SYNTHETIC VIOLATION ONE'')) THROW 51990, ''Catalog edit changed historical snapshot.'',1;'),
(N'Soft deletion preserves two charges, snapshot total and historical references', NULL, NULL,
 N'UPDATE dbo.Tickets SET IsDeleted=1,DeletedAt=CONVERT(datetime2(0),DATEADD(hour,8,SYSUTCDATETIME())),DeletedByPersonnelID=@p1 WHERE TicketID=@t1;
 IF (SELECT COUNT(*) FROM dbo.TicketViolations WHERE TicketID=@t1)<>2 OR (SELECT SUM(FineAmountAtRecording) FROM dbo.TicketViolations WHERE TicketID=@t1)<>30.75 THROW 51990, ''Soft deletion lost charge history.'',1;
 IF NOT EXISTS(SELECT 1 FROM dbo.Tickets t JOIN dbo.AgencyPersonnel p ON p.PersonnelID=t.DeletedByPersonnelID JOIN dbo.Drivers d ON d.DriverID=t.DriverID JOIN dbo.Vehicles v ON v.VehicleID=t.VehicleID WHERE t.TicketID=@t1 AND t.IsDeleted=1) THROW 51990, ''Historical references were lost.'',1;'),
(N'Deactivation retains existing historical joins and charge values', NULL, NULL,
 N'UPDATE dbo.Drivers SET IsActive=0;
 UPDATE dbo.Vehicles SET IsActive=0;
 UPDATE dbo.Violations SET IsActive=0;
 UPDATE dbo.TrafficEnforcers SET IsActive=0;
 UPDATE dbo.AgencyPersonnel SET IsActive=0;
 IF (SELECT COUNT(*) FROM dbo.Tickets t JOIN dbo.Drivers d ON d.DriverID=t.DriverID JOIN dbo.Vehicles v ON v.VehicleID=t.VehicleID JOIN dbo.TrafficEnforcers e ON e.TrafficEnforcerID=t.TrafficEnforcerID JOIN dbo.AgencyPersonnel p ON p.PersonnelID=t.EncodedByPersonnelID JOIN dbo.TicketViolations tv ON tv.TicketID=t.TicketID JOIN dbo.Violations x ON x.ViolationID=tv.ViolationID WHERE t.TicketID=@t1 AND d.IsActive=0 AND v.IsActive=0 AND e.IsActive=0 AND p.IsActive=0 AND x.IsActive=0)<>2 THROW 51990, ''Deactivation broke history.'',1;'),
(N'Zero fines are accepted without an invented minimum penalty', NULL, NULL,
 N'UPDATE dbo.Violations SET FineAmount=0 WHERE ViolationID=@v3;
 UPDATE dbo.TicketViolations SET FineAmountAtRecording=0 WHERE TicketID=@t1 AND ViolationID=@v2;'),
(N'Unreferenced violation code may be corrected', NULL, NULL,
 N'UPDATE dbo.Violations SET ViolationCode=''SYNTH-CORRECTED'' WHERE ViolationID=@v3;'),
(N'No-op identifier updates do not block ordinary saves', NULL, NULL,
 N'UPDATE dbo.Tickets SET TicketNumber=TicketNumber WHERE TicketID IN(@t1,@t2);
 UPDATE dbo.Drivers SET LicenseNumber=LicenseNumber WHERE DriverID IN(@owner,@student);
 UPDATE dbo.Violations SET ViolationCode=ViolationCode WHERE ViolationID IN(@v1,@v3);'),
(N'Student and conductor identifiers are not forced through the regular mask', NULL, NULL,
 N'IF NOT EXISTS(SELECT 1 FROM dbo.Drivers WHERE DriverID=@student AND LicenseNumber=''SYNTHETIC-STUDENT'') OR NOT EXISTS(SELECT 1 FROM dbo.Drivers WHERE DriverID=@conductor AND LicenseNumber=''SYNTHETIC-CONDUCTOR'') THROW 51990, ''Non-regular credential storage failed.'',1;');

INSERT @Cases (TestName, ExpectedError, ExpectedConstraint, ActionSql) VALUES
(N'Master activity, ticket flags and Manila creation-time defaults',NULL,NULL,
 N'IF EXISTS(SELECT 1 FROM dbo.LicenseTypes WHERE IsActive<>1)
 OR EXISTS(SELECT 1 FROM dbo.Drivers WHERE IsActive<>1)
 OR EXISTS(SELECT 1 FROM dbo.Vehicles WHERE IsActive<>1)
 OR EXISTS(SELECT 1 FROM dbo.Violations WHERE IsActive<>1)
 OR EXISTS(SELECT 1 FROM dbo.AgencyPersonnel WHERE IsActive<>1)
 OR EXISTS(SELECT 1 FROM dbo.TrafficEnforcers WHERE IsActive<>1)
 THROW 51990, ''A master IsActive default failed.'',1;
 IF EXISTS(SELECT 1 FROM dbo.Tickets WHERE IsDeleted<>0 OR PlateConfiscated<>0 OR Towed<>0 OR Impounded<>0 OR DeletedAt IS NOT NULL OR DeletedByPersonnelID IS NOT NULL)
 THROW 51990, ''Ticket flag or deletion defaults failed.'',1;
 IF EXISTS(SELECT 1 FROM dbo.UserAccounts WHERE IsActive<>0)
 THROW 51990, ''Synthetic account fixture must remain inactive.'',1;
 DECLARE @finishedAt datetime2(0)=CONVERT(datetime2(0),DATEADD(hour,8,SYSUTCDATETIME()));
 IF EXISTS(SELECT CreatedAt FROM dbo.Drivers WHERE CreatedAt<@fixtureStartedAt OR CreatedAt>@finishedAt
 UNION ALL SELECT CreatedAt FROM dbo.Vehicles WHERE CreatedAt<@fixtureStartedAt OR CreatedAt>@finishedAt
 UNION ALL SELECT CreatedAt FROM dbo.Violations WHERE CreatedAt<@fixtureStartedAt OR CreatedAt>@finishedAt
 UNION ALL SELECT CreatedAt FROM dbo.AgencyPersonnel WHERE CreatedAt<@fixtureStartedAt OR CreatedAt>@finishedAt
 UNION ALL SELECT CreatedAt FROM dbo.UserAccounts WHERE CreatedAt<@fixtureStartedAt OR CreatedAt>@finishedAt
 UNION ALL SELECT CreatedAt FROM dbo.TrafficEnforcers WHERE CreatedAt<@fixtureStartedAt OR CreatedAt>@finishedAt
 UNION ALL SELECT EncodedAt FROM dbo.Tickets WHERE EncodedAt<@fixtureStartedAt OR EncodedAt>@finishedAt)
 THROW 51990, ''Automatic timestamp is outside the Manila fixture time interval.'',1;');

-- Every approved natural unique key, plus the explicit lookup primary key.
INSERT @Cases (TestName, ExpectedError, ExpectedConstraint, ActionSql) VALUES
(N'Duplicate license type primary key',2627,N'PK_LicenseTypes',N'INSERT dbo.LicenseTypes(LicenseTypeID,TypeName) VALUES(1,N''SYNTHETIC OTHER TYPE'');'),
(N'Duplicate license type name',2627,N'UQ_LicenseTypes_TypeName',N'INSERT dbo.LicenseTypes(LicenseTypeID,TypeName) VALUES(9,N''Professional'');'),
(N'Duplicate barangay code',2627,N'UQ_GeographicLocations_BarangayCode',N'UPDATE dbo.GeographicLocations SET BarangayCode=''9999999001'' WHERE GeographicLocationID=@outside;'),
(N'Duplicate driver license number',2627,N'UQ_Drivers_LicenseNumber',N'INSERT dbo.Drivers(LicenseNumber,LicenseTypeID,FirstName,LastName,StreetSubdivision,GeographicLocationID,ZipCode,DateOfBirth,Gender,CivilStatus) VALUES(''A00-00-000001'',1,N''SYNTHETIC'',N''DUPLICATE'',N''TEST STREET'',@outside,''0000'',''19900101'',N''TEST'',N''TEST'');'),
(N'Duplicate plate number',2627,N'UQ_Vehicles_PlateNumber',N'INSERT dbo.Vehicles(PlateNumber,VehicleType,VehicleColor,VehicleMake,OwnerLicenseNumber) VALUES(''SYNTH-PLATE-1'',N''TEST'',N''TEST'',N''TEST'',''A00-00-000001'');'),
(N'Duplicate violation code',2627,N'UQ_Violations_ViolationCode',N'INSERT dbo.Violations(ViolationCode,ViolationName,ViolationDescription,Category,FineAmount) VALUES(''SYNTH-V1'',N''TEST'',N''TEST'',N''TEST'',0);'),
(N'Duplicate personnel number',2627,N'UQ_AgencyPersonnel_PersonnelNumber',N'UPDATE dbo.AgencyPersonnel SET PersonnelNumber=''SYNTH-P1'' WHERE PersonnelID=@p2;'),
(N'Duplicate username uses a different personnel FK',2627,N'UQ_UserAccounts_Username',N'INSERT dbo.UserAccounts(PersonnelID,Username,PasswordHash,IsActive) VALUES(@p2,N''SYNTHETIC-UNUSABLE-ACCOUNT'',N''UNUSABLE_SCHEMA_TEST_MARKER_NOT_A_PASSWORD_HASH'',0);'),
(N'Duplicate account per personnel uses a different username',2627,N'UQ_UserAccounts_PersonnelID',N'INSERT dbo.UserAccounts(PersonnelID,Username,PasswordHash,IsActive) VALUES(@p1,N''SYNTHETIC-OTHER-ACCOUNT'',N''UNUSABLE_SCHEMA_TEST_MARKER_NOT_A_PASSWORD_HASH'',0);'),
(N'Duplicate enforcer badge number',2627,N'UQ_TrafficEnforcers_BadgeNumber',N'INSERT dbo.TrafficEnforcers(BadgeNumber,FirstName,LastName) VALUES(''SYNTH-BADGE'',N''TEST'',N''TEST'');'),
(N'Duplicate ticket number',2627,N'UQ_Tickets_TicketNumber',N'INSERT dbo.Tickets(TicketNumber,DriverID,VehicleID,TrafficEnforcerID,EncodedByPersonnelID,ViolationDateTime,GeographicLocationID,StreetLandmark) VALUES(''SYNTH-TICKET-1'',@offender,@vehicle1,@enforcer,@p1,''20200101'',@manila1,N''SYNTHETIC LANDMARK'');'),
(N'Soft-deleted ticket number cannot be reused',2627,N'UQ_Tickets_TicketNumber',N'UPDATE dbo.Tickets SET IsDeleted=1,DeletedAt=CONVERT(datetime2(0),DATEADD(hour,8,SYSUTCDATETIME())),DeletedByPersonnelID=@p1 WHERE TicketID=@t1;
 INSERT dbo.Tickets(TicketNumber,DriverID,VehicleID,TrafficEnforcerID,EncodedByPersonnelID,ViolationDateTime,GeographicLocationID,StreetLandmark) VALUES(''SYNTH-TICKET-1'',@offender,@vehicle1,@enforcer,@p1,''20200101'',@manila1,N''SYNTHETIC LANDMARK'');'),
(N'Duplicate charge within a ticket',2627,N'UQ_TicketViolations_TicketID_ViolationID',N'INSERT dbo.TicketViolations(TicketID,ViolationID,ViolationNameAtRecording,FineAmountAtRecording) VALUES(@t1,@v1,N''SYNTHETIC VIOLATION ONE'',10.25);'),
(N'Case-insensitive duplicate ticket number',2627,N'UQ_Tickets_TicketNumber',N'INSERT dbo.Tickets(TicketNumber,DriverID,VehicleID,TrafficEnforcerID,EncodedByPersonnelID,ViolationDateTime,GeographicLocationID,StreetLandmark) VALUES(''synth-ticket-1'',@offender,@vehicle1,@enforcer,@p1,''20200101'',@manila1,N''SYNTHETIC LANDMARK'');');

-- All thirteen FK relationships, including both personnel roles on Tickets.
INSERT @Cases (TestName, ExpectedError, ExpectedConstraint, ActionSql) VALUES
(N'Driver requires an existing license type',547,N'FK_Drivers_LicenseTypeID',N'UPDATE dbo.Drivers SET LicenseTypeID=255 WHERE DriverID=@student;'),
(N'Driver requires an existing residential geography',547,N'FK_Drivers_GeographicLocationID',N'UPDATE dbo.Drivers SET GeographicLocationID=-1 WHERE DriverID=@student;'),
(N'Vehicle owner must be an existing driver license',547,N'FK_Vehicles_OwnerLicenseNumber',N'UPDATE dbo.Vehicles SET OwnerLicenseNumber=''Z00-00-999999'' WHERE VehicleID=@vehicle1;'),
(N'Personnel requires an existing residential geography',547,N'FK_AgencyPersonnel_GeographicLocationID',N'UPDATE dbo.AgencyPersonnel SET GeographicLocationID=-1 WHERE PersonnelID=@p2;'),
(N'Account requires an existing personnel row',547,N'FK_UserAccounts_PersonnelID',N'INSERT dbo.UserAccounts(PersonnelID,Username,PasswordHash,IsActive) VALUES(-1,N''SYNTHETIC-MISSING-PERSON'',N''UNUSABLE_SCHEMA_TEST_MARKER_NOT_A_PASSWORD_HASH'',0);'),
(N'Ticket driver FK rejects missing row',547,N'FK_Tickets_DriverID',N'UPDATE dbo.Tickets SET DriverID=-1 WHERE TicketID=@t1;'),
(N'Ticket vehicle FK rejects missing row',547,N'FK_Tickets_VehicleID',N'UPDATE dbo.Tickets SET VehicleID=-1 WHERE TicketID=@t1;'),
(N'Ticket enforcer FK rejects missing row',547,N'FK_Tickets_TrafficEnforcerID',N'UPDATE dbo.Tickets SET TrafficEnforcerID=-1 WHERE TicketID=@t1;'),
(N'Ticket encoder FK rejects missing row',547,N'FK_Tickets_EncodedByPersonnelID',N'UPDATE dbo.Tickets SET EncodedByPersonnelID=-1 WHERE TicketID=@t1;'),
(N'Ticket geography FK rejects missing row',547,N'FK_Tickets_GeographicLocationID',N'UPDATE dbo.Tickets SET GeographicLocationID=-1 WHERE TicketID=@t1;'),
(N'Ticket deletion actor FK rejects missing row',547,N'FK_Tickets_DeletedByPersonnelID',N'UPDATE dbo.Tickets SET IsDeleted=1,DeletedAt=CONVERT(datetime2(0),DATEADD(hour,8,SYSUTCDATETIME())),DeletedByPersonnelID=-1 WHERE TicketID=@t1;'),
(N'Charge requires an existing ticket',547,N'FK_TicketViolations_TicketID',N'INSERT dbo.TicketViolations(TicketID,ViolationID,ViolationNameAtRecording,FineAmountAtRecording) VALUES(-1,@v1,N''SYNTHETIC'',10.25);'),
(N'Charge requires an existing violation',547,N'FK_TicketViolations_ViolationID',N'INSERT dbo.TicketViolations(TicketID,ViolationID,ViolationNameAtRecording,FineAmountAtRecording) VALUES(@t1,-1,N''SYNTHETIC'',10.25);'),
(N'Referenced vehicle owner cannot be physically deleted',547,N'FK_Vehicles_OwnerLicenseNumber',N'DELETE dbo.Drivers WHERE DriverID=@owner;'),
(N'Referenced catalog violation cannot be physically deleted',547,N'FK_TicketViolations_ViolationID',N'DELETE dbo.Violations WHERE ViolationID=@v1;');

INSERT @Cases (TestName, ExpectedError, ExpectedConstraint, ActionSql) VALUES
(N'Negative catalog fine',547,N'CK_Violations_FineAmount',N'UPDATE dbo.Violations SET FineAmount=-0.01 WHERE ViolationID=@v3;'),
(N'Negative historical charged fine',547,N'CK_TicketViolations_FineAmount',N'UPDATE dbo.TicketViolations SET FineAmountAtRecording=-0.01 WHERE TicketID=@t1 AND ViolationID=@v1;'),
(N'Non-numeric region code',547,N'CK_GeographicLocations_Codes',N'UPDATE dbo.GeographicLocations SET RegionCode=''X000000000'' WHERE GeographicLocationID=@outside;'),
(N'Non-numeric province code',547,N'CK_GeographicLocations_Codes',N'UPDATE dbo.GeographicLocations SET ProvinceCode=''X000000000'',ProvinceName=N''SYNTHETIC'' WHERE GeographicLocationID=@outside;'),
(N'Non-numeric city code',547,N'CK_GeographicLocations_Codes',N'UPDATE dbo.GeographicLocations SET CityMunicipalityCode=''X000000000'' WHERE GeographicLocationID=@outside;'),
(N'Non-numeric barangay code',547,N'CK_GeographicLocations_Codes',N'UPDATE dbo.GeographicLocations SET BarangayCode=''X000000000'' WHERE GeographicLocationID=@outside;'),
(N'Invalid driver ZIP code',547,N'CK_Drivers_ZipCode',N'UPDATE dbo.Drivers SET ZipCode=''A000'' WHERE DriverID=@student;'),
(N'Invalid personnel ZIP code',547,N'CK_AgencyPersonnel_ZipCode',N'UPDATE dbo.AgencyPersonnel SET ZipCode=''A000'' WHERE PersonnelID=@p2;'),
(N'Deleted ticket requires timestamp and actor',547,N'CK_Tickets_DeletionMetadata',N'UPDATE dbo.Tickets SET IsDeleted=1 WHERE TicketID=@t1;'),
(N'Deleted ticket requires actor even with timestamp',547,N'CK_Tickets_DeletionMetadata',N'UPDATE dbo.Tickets SET IsDeleted=1,DeletedAt=CONVERT(datetime2(0),DATEADD(hour,8,SYSUTCDATETIME())) WHERE TicketID=@t1;'),
(N'Deleted ticket requires timestamp even with actor',547,N'CK_Tickets_DeletionMetadata',N'UPDATE dbo.Tickets SET IsDeleted=1,DeletedByPersonnelID=@p1 WHERE TicketID=@t1;'),
(N'Live ticket rejects stray deletion timestamp',547,N'CK_Tickets_DeletionMetadata',N'UPDATE dbo.Tickets SET DeletedAt=CONVERT(datetime2(0),DATEADD(hour,8,SYSUTCDATETIME())) WHERE TicketID=@t1;'),
(N'Live ticket rejects stray deletion actor',547,N'CK_Tickets_DeletionMetadata',N'UPDATE dbo.Tickets SET DeletedByPersonnelID=@p1 WHERE TicketID=@t1;'),
(N'Blank required driver name',547,N'CK_Drivers_RequiredText',N'UPDATE dbo.Drivers SET FirstName=N''   '' WHERE DriverID=@student;'),
(N'Blank required geographic source version',547,N'CK_GeographicLocations_RequiredText',N'UPDATE dbo.GeographicLocations SET SourceVersion=N'''' WHERE GeographicLocationID=@outside;'),
(N'Blank required charge snapshot name',547,N'CK_TicketViolations_RequiredText',N'UPDATE dbo.TicketViolations SET ViolationNameAtRecording=N'''' WHERE TicketID=@t1 AND ViolationID=@v1;'),
(N'Whitespace around a vehicle plate is rejected',547,N'CK_Vehicles_IdentifiersTrimmed',N'UPDATE dbo.Vehicles SET PlateNumber='' SYNTH-PLATE-1'' WHERE VehicleID=@vehicle1;');

-- Fixed-width, optional-province, and Manila-time boundary checks.
INSERT @Cases (TestName, ExpectedError, ExpectedConstraint, ActionSql) VALUES
(N'Short region code cannot be accepted through CHAR padding',547,N'CK_GeographicLocations_Codes',N'UPDATE dbo.GeographicLocations SET RegionCode=''123'' WHERE GeographicLocationID=@outside;'),
(N'Short province code cannot be accepted through CHAR padding',547,N'CK_GeographicLocations_Codes',N'UPDATE dbo.GeographicLocations SET ProvinceCode=''123'',ProvinceName=N''SYNTHETIC'' WHERE GeographicLocationID=@outside;'),
(N'Short city code cannot be accepted through CHAR padding',547,N'CK_GeographicLocations_Codes',N'UPDATE dbo.GeographicLocations SET CityMunicipalityCode=''123'' WHERE GeographicLocationID=@outside;'),
(N'Short barangay code cannot be accepted through CHAR padding',547,N'CK_GeographicLocations_Codes',N'UPDATE dbo.GeographicLocations SET BarangayCode=''123'' WHERE GeographicLocationID=@outside;'),
(N'Short driver ZIP cannot be accepted through CHAR padding',547,N'CK_Drivers_ZipCode',N'UPDATE dbo.Drivers SET ZipCode=''123'' WHERE DriverID=@student;'),
(N'Short personnel ZIP cannot be accepted through CHAR padding',547,N'CK_AgencyPersonnel_ZipCode',N'UPDATE dbo.AgencyPersonnel SET ZipCode=''123'' WHERE PersonnelID=@p2;'),
(N'Province code requires a province name',547,N'CK_GeographicLocations_ProvincePair',N'UPDATE dbo.GeographicLocations SET ProvinceCode=''9999999999'' WHERE GeographicLocationID=@outside;'),
(N'Province name requires a province code',547,N'CK_GeographicLocations_ProvincePair',N'UPDATE dbo.GeographicLocations SET ProvinceName=N''SYNTHETIC PROVINCE'' WHERE GeographicLocationID=@outside;'),
(N'Province pair rejects a blank name',547,N'CK_GeographicLocations_ProvincePair',N'UPDATE dbo.GeographicLocations SET ProvinceCode=''9999999999'',ProvinceName=N''   '' WHERE GeographicLocationID=@outside;'),
(N'Future driver birth date is rejected in Manila local time',547,N'CK_Drivers_Dates',N'UPDATE dbo.Drivers SET DateOfBirth=CONVERT(date,DATEADD(day,1,DATEADD(hour,8,SYSUTCDATETIME()))) WHERE DriverID=@student;'),
(N'Future ticket incident is rejected in Manila local time',547,N'CK_Tickets_Dates',N'UPDATE dbo.Tickets SET ViolationDateTime=DATEADD(day,1,DATEADD(hour,8,SYSUTCDATETIME())) WHERE TicketID=@t1;');

-- Custom guards must emit their documented error, not any arbitrary SQL failure.
INSERT @Cases (TestName, ExpectedError, ExpectedConstraint, ActionSql) VALUES
(N'Ticket number is immutable',51101,NULL,N'UPDATE dbo.Tickets SET TicketNumber=''SYNTH-CHANGED'' WHERE TicketID=@t1;'),
(N'Ticket number case-only change is immutable',51101,NULL,N'UPDATE dbo.Tickets SET TicketNumber=LOWER(TicketNumber) WHERE TicketID=@t1;'),
(N'Multirow ticket number update detects one changed row',51101,NULL,N'UPDATE dbo.Tickets SET TicketNumber=CASE WHEN TicketID=@t1 THEN TicketNumber ELSE ''SYNTH-CHANGED'' END WHERE TicketID IN(@t1,@t2);'),
(N'Non-Manila ticket insertion is rejected',51102,NULL,N'INSERT dbo.Tickets(TicketNumber,DriverID,VehicleID,TrafficEnforcerID,EncodedByPersonnelID,ViolationDateTime,GeographicLocationID,StreetLandmark) VALUES(''SYNTH-OUTSIDE'',@offender,@vehicle1,@enforcer,@p1,''20200101'',@outside,N''SYNTHETIC LANDMARK'');'),
(N'Existing ticket cannot move outside Manila',51102,NULL,N'UPDATE dbo.Tickets SET GeographicLocationID=@outside WHERE TicketID=@t1;'),
(N'Mixed multirow ticket insertion rejects outside location',51102,NULL,N'INSERT dbo.Tickets(TicketNumber,DriverID,VehicleID,TrafficEnforcerID,EncodedByPersonnelID,ViolationDateTime,GeographicLocationID,StreetLandmark) VALUES(''SYNTH-MULTI-OK'',@offender,@vehicle1,@enforcer,@p1,''20200101'',@manila1,N''SYNTHETIC LANDMARK''),(''SYNTH-MULTI-BAD'',@offender,@vehicle1,@enforcer,@p1,''20200101'',@outside,N''SYNTHETIC LANDMARK'');'),
(N'Mixed multirow ticket location update is rejected',51102,NULL,N'UPDATE dbo.Tickets SET GeographicLocationID=CASE WHEN TicketID=@t1 THEN GeographicLocationID ELSE @outside END WHERE TicketID IN(@t1,@t2);'),
(N'Referenced geography cannot be reclassified outside Manila',51103,NULL,N'UPDATE dbo.GeographicLocations SET CityMunicipalityCode=''9999999900'' WHERE GeographicLocationID=@manila1;'),
(N'Deleted tickets still block geography reclassification',51103,NULL,N'UPDATE dbo.Tickets SET IsDeleted=1,DeletedAt=CONVERT(datetime2(0),DATEADD(hour,8,SYSUTCDATETIME())),DeletedByPersonnelID=@p1 WHERE TicketID=@t1;
 UPDATE dbo.GeographicLocations SET CityMunicipalityCode=''9999999900'' WHERE GeographicLocationID=@manila1;'),
(N'Multirow geography update detects one invalid reclassification',51103,NULL,N'UPDATE dbo.GeographicLocations SET CityMunicipalityCode=CASE WHEN GeographicLocationID=@manila1 THEN ''9999999900'' ELSE CityMunicipalityCode END WHERE GeographicLocationID IN(@manila1,@manila2);'),
(N'Unreferenced driver license is immutable',51104,NULL,N'UPDATE dbo.Drivers SET LicenseNumber=''SYNTHETIC-STUDENT-EDIT'' WHERE DriverID=@student;'),
(N'Driver license case-only change is immutable',51104,NULL,N'UPDATE dbo.Drivers SET LicenseNumber=LOWER(LicenseNumber) WHERE DriverID=@student;'),
(N'Multirow driver update detects one changed license',51104,NULL,N'UPDATE dbo.Drivers SET LicenseNumber=CASE WHEN DriverID=@owner THEN LicenseNumber ELSE ''SYNTHETIC-STUDENT-EDIT'' END WHERE DriverID IN(@owner,@student);'),
(N'Referenced violation code is immutable',51105,NULL,N'UPDATE dbo.Violations SET ViolationCode=''SYNTH-CHANGED'' WHERE ViolationID=@v1;'),
(N'Referenced violation code case-only change is immutable',51105,NULL,N'UPDATE dbo.Violations SET ViolationCode=LOWER(ViolationCode) WHERE ViolationID=@v1;'),
(N'Multirow catalog update detects one changed referenced code',51105,NULL,N'UPDATE dbo.Violations SET ViolationCode=CASE WHEN ViolationID=@v1 THEN ''SYNTH-CHANGED'' ELSE ViolationCode END WHERE ViolationID IN(@v1,@v3);'),
(N'Ticket physical deletion is rejected',51106,NULL,N'DELETE dbo.Tickets WHERE TicketID=@t1;'),
(N'Multirow ticket physical deletion is rejected',51106,NULL,N'DELETE dbo.Tickets WHERE TicketID IN(@t1,@t2);'),
(N'Header-only ticket physical deletion is also rejected',51106,NULL,N'INSERT dbo.Tickets(TicketNumber,DriverID,VehicleID,TrafficEnforcerID,EncodedByPersonnelID,ViolationDateTime,GeographicLocationID,StreetLandmark) VALUES(''SYNTH-HEADER-ONLY'',@offender,@vehicle1,@enforcer,@p1,''20200101'',@manila1,N''SYNTHETIC LANDMARK'');
 DELETE dbo.Tickets WHERE TicketNumber=''SYNTH-HEADER-ONLY'';');

DECLARE @Results TABLE
(
    TestID int NOT NULL,
    TestName nvarchar(160) NOT NULL,
    Passed bit NOT NULL,
    ActualError int NULL,
    Detail nvarchar(2048) NOT NULL
);
DECLARE @TestID int=1, @TestCount int=(SELECT COUNT(*) FROM @Cases);
DECLARE @TestName nvarchar(160), @ExpectedError int, @ExpectedConstraint sysname,
        @ActionSql nvarchar(max), @Passed bit, @ActualError int, @Detail nvarchar(2048);
DECLARE @manila1 int,@manila2 int,@outside int,@owner int,@offender int,
        @student int,@conductor int,@vehicle1 int,@vehicle2 int,@p1 int,@p2 int,
        @enforcer int,@v1 int,@v2 int,@v3 int,@t1 int,@t2 int;
DECLARE @fixtureStartedAt datetime2(0);

WHILE @TestID<=@TestCount
BEGIN
    SELECT @TestName=TestName,@ExpectedError=ExpectedError,
           @ExpectedConstraint=ExpectedConstraint,@ActionSql=ActionSql
    FROM @Cases WHERE TestID=@TestID;
    SELECT @Passed=0,@ActualError=NULL,@Detail=N'Action was not reached.';

    BEGIN TRY
        BEGIN TRANSACTION;
        SET @fixtureStartedAt=CONVERT(datetime2(0),DATEADD(hour,8,SYSUTCDATETIME()));
        -- Each case gets a fresh fixture, so a doomed expected-error transaction
        -- is rolled back in full rather than incorrectly reused through a savepoint.
        INSERT dbo.LicenseTypes(LicenseTypeID,TypeName) VALUES
            (1,N'Professional'),(2,N'Non-Professional'),
            (3,N'Student Permit'),(4,N'Conductor''s License');

        INSERT dbo.GeographicLocations(RegionCode,RegionName,CityMunicipalityCode,
            CityMunicipalityName,BarangayCode,BarangayName,SourceVersion)
        VALUES('9999999000',N'SYNTHETIC REGION - NOT PSGC','1380600000',
            N'SYNTHETIC MANILA TEST ROW','9999999001',N'SYNTHETIC BARANGAY ONE - NOT PSGC',N'P1A-SYNTHETIC-NOT-PSGC');
        SET @manila1=CONVERT(int,SCOPE_IDENTITY());
        INSERT dbo.GeographicLocations(RegionCode,RegionName,CityMunicipalityCode,
            CityMunicipalityName,BarangayCode,BarangayName,SourceVersion)
        VALUES('9999999000',N'SYNTHETIC REGION - NOT PSGC','1380600000',
            N'SYNTHETIC MANILA TEST ROW','9999999002',N'SYNTHETIC BARANGAY TWO - NOT PSGC',N'P1A-SYNTHETIC-NOT-PSGC');
        SET @manila2=CONVERT(int,SCOPE_IDENTITY());
        INSERT dbo.GeographicLocations(RegionCode,RegionName,CityMunicipalityCode,
            CityMunicipalityName,BarangayCode,BarangayName,SourceVersion)
        VALUES('9999999000',N'SYNTHETIC REGION - NOT PSGC','9999999900',
            N'SYNTHETIC OUTSIDE CITY','9999999003',N'SYNTHETIC OUTSIDE BARANGAY - NOT PSGC',N'P1A-SYNTHETIC-NOT-PSGC');
        SET @outside=CONVERT(int,SCOPE_IDENTITY());

        INSERT dbo.Drivers(LicenseNumber,LicenseTypeID,FirstName,LastName,
            StreetSubdivision,GeographicLocationID,ZipCode,DateOfBirth,Gender,CivilStatus)
        VALUES('A00-00-000001',1,N'SYNTHETIC',N'OWNER',N'TEST STREET',@outside,'0000','19900101',N'TEST',N'TEST');
        SET @owner=CONVERT(int,SCOPE_IDENTITY());
        INSERT dbo.Drivers(LicenseNumber,LicenseTypeID,FirstName,LastName,
            StreetSubdivision,GeographicLocationID,ZipCode,DateOfBirth,Gender,CivilStatus)
        VALUES('B00-00-000002',2,N'SYNTHETIC',N'OFFENDER',N'TEST STREET',@outside,'0000','19900101',N'TEST',N'TEST');
        SET @offender=CONVERT(int,SCOPE_IDENTITY());
        INSERT dbo.Drivers(LicenseNumber,LicenseTypeID,FirstName,LastName,
            StreetSubdivision,GeographicLocationID,ZipCode,DateOfBirth,Gender,CivilStatus)
        VALUES('SYNTHETIC-STUDENT',3,N'SYNTHETIC',N'STUDENT',N'TEST STREET',@outside,'0000','19900101',N'TEST',N'TEST');
        SET @student=CONVERT(int,SCOPE_IDENTITY());
        INSERT dbo.Drivers(LicenseNumber,LicenseTypeID,FirstName,LastName,
            StreetSubdivision,GeographicLocationID,ZipCode,DateOfBirth,Gender,CivilStatus)
        VALUES('SYNTHETIC-CONDUCTOR',4,N'SYNTHETIC',N'CONDUCTOR',N'TEST STREET',@outside,'0000','19900101',N'TEST',N'TEST');
        SET @conductor=CONVERT(int,SCOPE_IDENTITY());

        INSERT dbo.Vehicles(PlateNumber,VehicleType,VehicleColor,VehicleMake,OwnerLicenseNumber)
        VALUES('SYNTH-PLATE-1',N'TEST',N'TEST',N'TEST','A00-00-000001');
        SET @vehicle1=CONVERT(int,SCOPE_IDENTITY());
        INSERT dbo.Vehicles(PlateNumber,VehicleType,VehicleColor,VehicleMake,OwnerLicenseNumber)
        VALUES('SYNTH-PLATE-2',N'TEST',N'TEST',N'TEST','A00-00-000001');
        SET @vehicle2=CONVERT(int,SCOPE_IDENTITY());

        INSERT dbo.AgencyPersonnel(PersonnelNumber,FirstName,LastName,
            StreetSubdivision,GeographicLocationID,ZipCode)
        VALUES('SYNTH-P1',N'SYNTHETIC',N'PERSON ONE',N'TEST STREET',@outside,'0000');
        SET @p1=CONVERT(int,SCOPE_IDENTITY());
        INSERT dbo.AgencyPersonnel(PersonnelNumber,FirstName,LastName,
            StreetSubdivision,GeographicLocationID,ZipCode)
        VALUES('SYNTH-P2',N'SYNTHETIC',N'PERSON TWO',N'TEST STREET',@outside,'0000');
        SET @p2=CONVERT(int,SCOPE_IDENTITY());
        -- Deliberately inactive and deliberately NOT a valid password hash.
        -- No password is supplied, generated, retained or made usable for login.
        INSERT dbo.UserAccounts(PersonnelID,Username,PasswordHash,IsActive)
        VALUES(@p1,N'SYNTHETIC-UNUSABLE-ACCOUNT',N'UNUSABLE_SCHEMA_TEST_MARKER_NOT_A_PASSWORD_HASH',0);

        INSERT dbo.TrafficEnforcers(BadgeNumber,FirstName,LastName)
        VALUES('SYNTH-BADGE',N'SYNTHETIC',N'ENFORCER');
        SET @enforcer=CONVERT(int,SCOPE_IDENTITY());
        INSERT dbo.Violations(ViolationCode,ViolationName,ViolationDescription,Category,FineAmount)
        VALUES('SYNTH-V1',N'SYNTHETIC VIOLATION ONE',N'NOT AN OFFICIAL VIOLATION OR PENALTY',N'SYNTHETIC TEST',10.25);
        SET @v1=CONVERT(int,SCOPE_IDENTITY());
        INSERT dbo.Violations(ViolationCode,ViolationName,ViolationDescription,Category,FineAmount)
        VALUES('SYNTH-V2',N'SYNTHETIC VIOLATION TWO',N'NOT AN OFFICIAL VIOLATION OR PENALTY',N'SYNTHETIC TEST',20.50);
        SET @v2=CONVERT(int,SCOPE_IDENTITY());
        INSERT dbo.Violations(ViolationCode,ViolationName,ViolationDescription,Category,FineAmount)
        VALUES('SYNTH-V3',N'SYNTHETIC VIOLATION THREE',N'NOT AN OFFICIAL VIOLATION OR PENALTY',N'SYNTHETIC TEST',0);
        SET @v3=CONVERT(int,SCOPE_IDENTITY());

        INSERT dbo.Tickets(TicketNumber,DriverID,VehicleID,TrafficEnforcerID,
            EncodedByPersonnelID,ViolationDateTime,GeographicLocationID,StreetLandmark)
        VALUES('SYNTH-TICKET-1',@offender,@vehicle1,@enforcer,@p1,'20200101',@manila1,N'SYNTHETIC LANDMARK');
        SET @t1=CONVERT(int,SCOPE_IDENTITY());
        INSERT dbo.Tickets(TicketNumber,DriverID,VehicleID,TrafficEnforcerID,
            EncodedByPersonnelID,ViolationDateTime,GeographicLocationID,StreetLandmark)
        VALUES('SYNTH-TICKET-2',@offender,@vehicle2,@enforcer,@p1,'20200101',@manila2,N'SYNTHETIC LANDMARK');
        SET @t2=CONVERT(int,SCOPE_IDENTITY());
        INSERT dbo.TicketViolations(TicketID,ViolationID,ViolationNameAtRecording,FineAmountAtRecording)
        VALUES(@t1,@v1,N'SYNTHETIC VIOLATION ONE',10.25),
              (@t1,@v2,N'SYNTHETIC VIOLATION TWO',20.50),
              (@t2,@v1,N'SYNTHETIC VIOLATION ONE',10.25);

        BEGIN TRY
            EXEC sys.sp_executesql @ActionSql,
                N'@manila1 int,@manila2 int,@outside int,@owner int,@offender int,
                  @student int,@conductor int,@vehicle1 int,@vehicle2 int,
                  @p1 int,@p2 int,@enforcer int,@v1 int,@v2 int,@v3 int,@t1 int,@t2 int,@fixtureStartedAt datetime2(0)',
                @manila1,@manila2,@outside,@owner,@offender,@student,@conductor,
                @vehicle1,@vehicle2,@p1,@p2,@enforcer,@v1,@v2,@v3,@t1,@t2,@fixtureStartedAt;
            IF @ExpectedError IS NULL
                SELECT @Passed=1,@Detail=N'Action and assertions succeeded.';
            ELSE
                SET @Detail=CONCAT(N'Expected SQL error ',@ExpectedError,N' but action succeeded.');
        END TRY
        BEGIN CATCH
            SELECT @ActualError=ERROR_NUMBER(),@Detail=ERROR_MESSAGE();
            IF @ActualError=@ExpectedError
               AND (@ExpectedConstraint IS NULL OR CHARINDEX(@ExpectedConstraint,@Detail)>0)
                SET @Passed=1;
        END CATCH;

        IF XACT_STATE()<>0 ROLLBACK TRANSACTION;
    END TRY
    BEGIN CATCH
        -- Fixture/setup/cleanup failures never count as expected rejection passes.
        SELECT @Passed=0,@ActualError=ERROR_NUMBER(),
               @Detail=CONCAT(N'Fixture or cleanup failed: ',ERROR_MESSAGE());
        IF XACT_STATE()<>0 ROLLBACK TRANSACTION;
    END CATCH;

    IF @@TRANCOUNT<>0
        THROW 51986, 'Transaction cleanup failed; stop without continuing fixtures.',1;
    IF EXISTS(SELECT 1 FROM dbo.LicenseTypes) OR EXISTS(SELECT 1 FROM dbo.GeographicLocations)
       OR EXISTS(SELECT 1 FROM dbo.Drivers) OR EXISTS(SELECT 1 FROM dbo.Vehicles)
       OR EXISTS(SELECT 1 FROM dbo.Violations) OR EXISTS(SELECT 1 FROM dbo.AgencyPersonnel)
       OR EXISTS(SELECT 1 FROM dbo.UserAccounts) OR EXISTS(SELECT 1 FROM dbo.TrafficEnforcers)
       OR EXISTS(SELECT 1 FROM dbo.Tickets) OR EXISTS(SELECT 1 FROM dbo.TicketViolations)
        THROW 51987, 'Fixture rows remain after rollback; stop without deleting any rows.',1;

    INSERT @Results(TestID,TestName,Passed,ActualError,Detail)
    VALUES(@TestID,@TestName,@Passed,@ActualError,@Detail);
    SET @TestID+=1;
END;

SELECT TestID,TestName,CASE WHEN Passed=1 THEN N'PASS' ELSE N'FAIL' END AS Result,
       ActualError,Detail FROM @Results ORDER BY TestID;
SELECT COUNT(*) AS ExecutedCases,SUM(CONVERT(int,Passed)) AS PassedCases,
       SUM(CASE WHEN Passed=0 THEN 1 ELSE 0 END) AS FailedCases FROM @Results;
SELECT N'All ten scratch tables have zero rows after fixture rollback. Identity values may have advanced.' AS CleanupResult;
IF EXISTS(SELECT 1 FROM @Results WHERE Passed=0)
    THROW 51999, 'One or more P1-A behavioral checks failed. See result rows.',1;

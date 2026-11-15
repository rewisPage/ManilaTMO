-- Shared index/guard contract. Include only; no persistent objects are created here.
-- The guard bodies below are both the creation input and the exact metadata-verification expectation.
DECLARE @ExpectedIndexes TABLE (TableName sysname, IndexName sysname, KeyColumns nvarchar(200));
INSERT @ExpectedIndexes VALUES
(N'Drivers',N'IX_Drivers_LastName',N'LastName'),
(N'Drivers',N'IX_Drivers_DateOfBirth',N'DateOfBirth'),
(N'Vehicles',N'IX_Vehicles_OwnerLicenseNumber',N'OwnerLicenseNumber'),
(N'AgencyPersonnel',N'IX_AgencyPersonnel_LastName',N'LastName'),
(N'Tickets',N'IX_Tickets_ViolationDateTime',N'ViolationDateTime'),
(N'Tickets',N'IX_Tickets_GeographicLocationID',N'GeographicLocationID'),
(N'TicketViolations',N'IX_TicketViolations_ViolationID',N'ViolationID'),
(N'GeographicLocations',N'IX_GeographicLocations_CityMunicipalityCode_BarangayName',N'CityMunicipalityCode,BarangayName');

DECLARE @ExpectedGuards TABLE
(
    TableName sysname, TriggerName sysname, Events varchar(30), IsInsteadOf bit, Definition nvarchar(max)
);
INSERT @ExpectedGuards VALUES
(N'Tickets',N'TR_Tickets_ImmutableNumber',N'UPDATE',0,N'CREATE TRIGGER dbo.TR_Tickets_ImmutableNumber
ON dbo.Tickets
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS
    (
        SELECT 1 FROM inserted AS i
        INNER JOIN deleted AS d ON d.TicketID = i.TicketID
        WHERE CONVERT(varbinary(max), i.TicketNumber) <> CONVERT(varbinary(max), d.TicketNumber)
    )
        THROW 51101, ''TicketNumber is immutable, including case changes.'', 1;
END;'),
(N'Tickets',N'TR_Tickets_ManilaLocation',N'INSERT,UPDATE',0,N'CREATE TRIGGER dbo.TR_Tickets_ManilaLocation
ON dbo.Tickets
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    -- Serialize ticket writes with geography changes. Include soft-deleted tickets.
    IF EXISTS
    (
        SELECT 1 FROM inserted AS i
        INNER JOIN dbo.GeographicLocations AS g WITH (UPDLOCK, HOLDLOCK)
            ON g.GeographicLocationID = i.GeographicLocationID
        WHERE g.CityMunicipalityCode <> ''1380600000''
    )
        THROW 51102, ''Ticket location must belong to the approved City of Manila code.'', 1;
END;'),
(N'GeographicLocations',N'TR_GeographicLocations_PreserveTicketCity',N'UPDATE',0,N'CREATE TRIGGER dbo.TR_GeographicLocations_PreserveTicketCity
ON dbo.GeographicLocations
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS
    (
        SELECT 1 FROM inserted AS i
        INNER JOIN dbo.Tickets AS t WITH (UPDLOCK, HOLDLOCK)
            ON t.GeographicLocationID = i.GeographicLocationID
        WHERE i.CityMunicipalityCode <> ''1380600000''
    )
        THROW 51103, ''Geography changes cannot move an existing ticket outside City of Manila.'', 1;
END;'),
(N'Drivers',N'TR_Drivers_ImmutableLicenseNumber',N'UPDATE',0,N'CREATE TRIGGER dbo.TR_Drivers_ImmutableLicenseNumber
ON dbo.Drivers
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS
    (
        SELECT 1 FROM inserted AS i
        INNER JOIN deleted AS d ON d.DriverID = i.DriverID
        WHERE CONVERT(varbinary(max), i.LicenseNumber) <> CONVERT(varbinary(max), d.LicenseNumber)
    )
        THROW 51104, ''LicenseNumber is immutable; a separate correction workflow is not implemented.'', 1;
END;'),
(N'Violations',N'TR_Violations_ReferencedCodeImmutable',N'UPDATE',0,N'CREATE TRIGGER dbo.TR_Violations_ReferencedCodeImmutable
ON dbo.Violations
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS
    (
        SELECT 1 FROM inserted AS i
        INNER JOIN deleted AS d ON d.ViolationID = i.ViolationID
        WHERE CONVERT(varbinary(max), i.ViolationCode) <> CONVERT(varbinary(max), d.ViolationCode)
          AND EXISTS
          (
              SELECT 1 FROM dbo.TicketViolations AS tv WITH (UPDLOCK, HOLDLOCK)
              WHERE tv.ViolationID = i.ViolationID
          )
    )
        THROW 51105, ''A referenced ViolationCode is immutable.'', 1;
END;'),
(N'Tickets',N'TR_Tickets_PreventHardDelete',N'DELETE',1,N'CREATE TRIGGER dbo.TR_Tickets_PreventHardDelete
ON dbo.Tickets
INSTEAD OF DELETE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM deleted)
        THROW 51106, ''Tickets must be soft-deleted; physical deletion would allow number reuse.'', 1;
END;');


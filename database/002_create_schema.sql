:ON ERROR EXIT
-- Run from the repository root with both required -v parameters; undefined approval fails closed.
-- No seeds, account provisioning, ALTER, DROP, DELETE, or automatic repair of existing objects.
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
IF DB_NAME() COLLATE Latin1_General_100_BIN2 NOT IN (N'ManilaTMO', N'ManilaTMO_P1A_Verification') OR DB_ID() <= 4
    THROW 51003, 'Unexpected database context.', 1;
IF CONVERT(sysname, DATABASEPROPERTYEX(DB_NAME(), 'Collation')) <> N'Latin1_General_100_CI_AS_SC'
    THROW 51004, 'Existing database collation differs from the approved contract; no automatic ALTER is allowed.', 1;

BEGIN TRY
BEGIN TRANSACTION;
-- An existing nonempty schema is verified as-is. A partial or incompatible schema fails without repair.
IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE is_ms_shipped = 0)
BEGIN
    CREATE TABLE dbo.[LicenseTypes]
    (
        [LicenseTypeID] TINYINT NOT NULL,
        [TypeName] NVARCHAR(40) COLLATE Latin1_General_100_CI_AS_SC NOT NULL,
        [IsActive] BIT NOT NULL CONSTRAINT [DF_LicenseTypes_IsActive] DEFAULT (1),
        CONSTRAINT [PK_LicenseTypes] PRIMARY KEY CLUSTERED ([LicenseTypeID] ASC),
        CONSTRAINT [UQ_LicenseTypes_TypeName] UNIQUE NONCLUSTERED ([TypeName] ASC),
        CONSTRAINT [CK_LicenseTypes_RequiredText] CHECK (LEN([TypeName])>(0))
    );

    CREATE TABLE dbo.[GeographicLocations]
    (
        [GeographicLocationID] INT IDENTITY(1,1) NOT NULL,
        [RegionCode] CHAR(10) COLLATE Latin1_General_100_CI_AS_SC NOT NULL,
        [RegionName] NVARCHAR(100) COLLATE Latin1_General_100_CI_AS_SC NOT NULL,
        [ProvinceCode] CHAR(10) COLLATE Latin1_General_100_CI_AS_SC NULL,
        [ProvinceName] NVARCHAR(100) COLLATE Latin1_General_100_CI_AS_SC NULL,
        [CityMunicipalityCode] CHAR(10) COLLATE Latin1_General_100_CI_AS_SC NOT NULL,
        [CityMunicipalityName] NVARCHAR(120) COLLATE Latin1_General_100_CI_AS_SC NOT NULL,
        [BarangayCode] CHAR(10) COLLATE Latin1_General_100_CI_AS_SC NOT NULL,
        [BarangayName] NVARCHAR(150) COLLATE Latin1_General_100_CI_AS_SC NOT NULL,
        [SourceVersion] NVARCHAR(40) COLLATE Latin1_General_100_CI_AS_SC NOT NULL,
        CONSTRAINT [PK_GeographicLocations] PRIMARY KEY CLUSTERED ([GeographicLocationID] ASC),
        CONSTRAINT [UQ_GeographicLocations_BarangayCode] UNIQUE NONCLUSTERED ([BarangayCode] ASC),
        CONSTRAINT [CK_GeographicLocations_RequiredText] CHECK (LEN([RegionName])>(0) AND LEN([CityMunicipalityName])>(0) AND LEN([BarangayName])>(0) AND LEN([SourceVersion])>(0)),
        CONSTRAINT [CK_GeographicLocations_Codes] CHECK (LEN([RegionCode])=(10) AND [RegionCode] COLLATE Latin1_General_100_BIN2 NOT LIKE '%[^0-9]%' AND LEN([CityMunicipalityCode])=(10) AND [CityMunicipalityCode] COLLATE Latin1_General_100_BIN2 NOT LIKE '%[^0-9]%' AND LEN([BarangayCode])=(10) AND [BarangayCode] COLLATE Latin1_General_100_BIN2 NOT LIKE '%[^0-9]%' AND ([ProvinceCode] IS NULL OR LEN([ProvinceCode])=(10) AND [ProvinceCode] COLLATE Latin1_General_100_BIN2 NOT LIKE '%[^0-9]%')),
        CONSTRAINT [CK_GeographicLocations_ProvincePair] CHECK ([ProvinceCode] IS NULL AND [ProvinceName] IS NULL OR [ProvinceCode] IS NOT NULL AND [ProvinceName] IS NOT NULL AND LEN([ProvinceName])>(0))
    );

    CREATE TABLE dbo.[Drivers]
    (
        [DriverID] INT IDENTITY(1,1) NOT NULL,
        [LicenseNumber] VARCHAR(25) COLLATE Latin1_General_100_CI_AS_SC NOT NULL,
        [LicenseTypeID] TINYINT NOT NULL,
        [FirstName] NVARCHAR(60) COLLATE Latin1_General_100_CI_AS_SC NOT NULL,
        [MiddleName] NVARCHAR(60) COLLATE Latin1_General_100_CI_AS_SC NULL,
        [LastName] NVARCHAR(60) COLLATE Latin1_General_100_CI_AS_SC NOT NULL,
        [Suffix] NVARCHAR(15) COLLATE Latin1_General_100_CI_AS_SC NULL,
        [HouseNumber] NVARCHAR(30) COLLATE Latin1_General_100_CI_AS_SC NULL,
        [StreetSubdivision] NVARCHAR(150) COLLATE Latin1_General_100_CI_AS_SC NOT NULL,
        [GeographicLocationID] INT NOT NULL,
        [ZipCode] CHAR(4) COLLATE Latin1_General_100_CI_AS_SC NOT NULL,
        [DateOfBirth] DATE NOT NULL,
        [Gender] NVARCHAR(30) COLLATE Latin1_General_100_CI_AS_SC NOT NULL,
        [CivilStatus] NVARCHAR(30) COLLATE Latin1_General_100_CI_AS_SC NOT NULL,
        [MobileNumber] VARCHAR(25) COLLATE Latin1_General_100_CI_AS_SC NULL,
        [LandlineNumber] VARCHAR(25) COLLATE Latin1_General_100_CI_AS_SC NULL,
        [Email] NVARCHAR(254) COLLATE Latin1_General_100_CI_AS_SC NULL,
        [IsActive] BIT NOT NULL CONSTRAINT [DF_Drivers_IsActive] DEFAULT (1),
        [CreatedAt] DATETIME2(0) NOT NULL CONSTRAINT [DF_Drivers_CreatedAt] DEFAULT (DATEADD(hour,(8),SYSUTCDATETIME())),
        [UpdatedAt] DATETIME2(0) NULL,
        CONSTRAINT [PK_Drivers] PRIMARY KEY CLUSTERED ([DriverID] ASC),
        CONSTRAINT [UQ_Drivers_LicenseNumber] UNIQUE NONCLUSTERED ([LicenseNumber] ASC),
        CONSTRAINT [FK_Drivers_LicenseTypeID] FOREIGN KEY ([LicenseTypeID]) REFERENCES dbo.[LicenseTypes] ([LicenseTypeID]) ON DELETE NO ACTION ON UPDATE NO ACTION,
        CONSTRAINT [FK_Drivers_GeographicLocationID] FOREIGN KEY ([GeographicLocationID]) REFERENCES dbo.[GeographicLocations] ([GeographicLocationID]) ON DELETE NO ACTION ON UPDATE NO ACTION,
        CONSTRAINT [CK_Drivers_RequiredText] CHECK (LEN([FirstName])>(0) AND LEN([LastName])>(0) AND LEN([StreetSubdivision])>(0) AND LEN([Gender])>(0) AND LEN([CivilStatus])>(0)),
        CONSTRAINT [CK_Drivers_IdentifiersTrimmed] CHECK (LEN([LicenseNumber])>(0) AND DATALENGTH([LicenseNumber])=DATALENGTH(LTRIM(RTRIM([LicenseNumber])))),
        CONSTRAINT [CK_Drivers_ZipCode] CHECK (LEN([ZipCode])=(4) AND [ZipCode] COLLATE Latin1_General_100_BIN2 NOT LIKE '%[^0-9]%'),
        CONSTRAINT [CK_Drivers_Dates] CHECK ([DateOfBirth]<=CONVERT([date],DATEADD(hour,(8),SYSUTCDATETIME())))
    );

    CREATE TABLE dbo.[Vehicles]
    (
        [VehicleID] INT IDENTITY(1,1) NOT NULL,
        [PlateNumber] VARCHAR(20) COLLATE Latin1_General_100_CI_AS_SC NOT NULL,
        [VehicleType] NVARCHAR(50) COLLATE Latin1_General_100_CI_AS_SC NOT NULL,
        [VehicleColor] NVARCHAR(50) COLLATE Latin1_General_100_CI_AS_SC NOT NULL,
        [VehicleMake] NVARCHAR(80) COLLATE Latin1_General_100_CI_AS_SC NOT NULL,
        [OwnerLicenseNumber] VARCHAR(25) COLLATE Latin1_General_100_CI_AS_SC NOT NULL,
        [IsActive] BIT NOT NULL CONSTRAINT [DF_Vehicles_IsActive] DEFAULT (1),
        [CreatedAt] DATETIME2(0) NOT NULL CONSTRAINT [DF_Vehicles_CreatedAt] DEFAULT (DATEADD(hour,(8),SYSUTCDATETIME())),
        [UpdatedAt] DATETIME2(0) NULL,
        CONSTRAINT [PK_Vehicles] PRIMARY KEY CLUSTERED ([VehicleID] ASC),
        CONSTRAINT [UQ_Vehicles_PlateNumber] UNIQUE NONCLUSTERED ([PlateNumber] ASC),
        CONSTRAINT [FK_Vehicles_OwnerLicenseNumber] FOREIGN KEY ([OwnerLicenseNumber]) REFERENCES dbo.[Drivers] ([LicenseNumber]) ON DELETE NO ACTION ON UPDATE NO ACTION,
        CONSTRAINT [CK_Vehicles_RequiredText] CHECK (LEN([VehicleType])>(0) AND LEN([VehicleColor])>(0) AND LEN([VehicleMake])>(0)),
        CONSTRAINT [CK_Vehicles_IdentifiersTrimmed] CHECK (LEN([PlateNumber])>(0) AND DATALENGTH([PlateNumber])=DATALENGTH(LTRIM(RTRIM([PlateNumber]))) AND LEN([OwnerLicenseNumber])>(0) AND DATALENGTH([OwnerLicenseNumber])=DATALENGTH(LTRIM(RTRIM([OwnerLicenseNumber]))))
    );

    CREATE TABLE dbo.[Violations]
    (
        [ViolationID] INT IDENTITY(1,1) NOT NULL,
        [ViolationCode] VARCHAR(20) COLLATE Latin1_General_100_CI_AS_SC NOT NULL,
        [ViolationName] NVARCHAR(150) COLLATE Latin1_General_100_CI_AS_SC NOT NULL,
        [ViolationDescription] NVARCHAR(500) COLLATE Latin1_General_100_CI_AS_SC NOT NULL,
        [Category] NVARCHAR(60) COLLATE Latin1_General_100_CI_AS_SC NOT NULL,
        [FineAmount] DECIMAL(12,2) NOT NULL,
        [IsActive] BIT NOT NULL CONSTRAINT [DF_Violations_IsActive] DEFAULT (1),
        [CreatedAt] DATETIME2(0) NOT NULL CONSTRAINT [DF_Violations_CreatedAt] DEFAULT (DATEADD(hour,(8),SYSUTCDATETIME())),
        [UpdatedAt] DATETIME2(0) NULL,
        CONSTRAINT [PK_Violations] PRIMARY KEY CLUSTERED ([ViolationID] ASC),
        CONSTRAINT [UQ_Violations_ViolationCode] UNIQUE NONCLUSTERED ([ViolationCode] ASC),
        CONSTRAINT [CK_Violations_RequiredText] CHECK (LEN([ViolationName])>(0) AND LEN([ViolationDescription])>(0) AND LEN([Category])>(0)),
        CONSTRAINT [CK_Violations_IdentifiersTrimmed] CHECK (LEN([ViolationCode])>(0) AND DATALENGTH([ViolationCode])=DATALENGTH(LTRIM(RTRIM([ViolationCode])))),
        CONSTRAINT [CK_Violations_FineAmount] CHECK ([FineAmount]>=(0))
    );

    CREATE TABLE dbo.[AgencyPersonnel]
    (
        [PersonnelID] INT IDENTITY(1,1) NOT NULL,
        [PersonnelNumber] VARCHAR(20) COLLATE Latin1_General_100_CI_AS_SC NOT NULL,
        [FirstName] NVARCHAR(60) COLLATE Latin1_General_100_CI_AS_SC NOT NULL,
        [MiddleName] NVARCHAR(60) COLLATE Latin1_General_100_CI_AS_SC NULL,
        [LastName] NVARCHAR(60) COLLATE Latin1_General_100_CI_AS_SC NOT NULL,
        [Suffix] NVARCHAR(15) COLLATE Latin1_General_100_CI_AS_SC NULL,
        [HouseNumber] NVARCHAR(30) COLLATE Latin1_General_100_CI_AS_SC NULL,
        [StreetSubdivision] NVARCHAR(150) COLLATE Latin1_General_100_CI_AS_SC NOT NULL,
        [GeographicLocationID] INT NOT NULL,
        [ZipCode] CHAR(4) COLLATE Latin1_General_100_CI_AS_SC NOT NULL,
        [MobileNumber] VARCHAR(25) COLLATE Latin1_General_100_CI_AS_SC NULL,
        [LandlineNumber] VARCHAR(25) COLLATE Latin1_General_100_CI_AS_SC NULL,
        [Email] NVARCHAR(254) COLLATE Latin1_General_100_CI_AS_SC NULL,
        [IsActive] BIT NOT NULL CONSTRAINT [DF_AgencyPersonnel_IsActive] DEFAULT (1),
        [CreatedAt] DATETIME2(0) NOT NULL CONSTRAINT [DF_AgencyPersonnel_CreatedAt] DEFAULT (DATEADD(hour,(8),SYSUTCDATETIME())),
        [UpdatedAt] DATETIME2(0) NULL,
        CONSTRAINT [PK_AgencyPersonnel] PRIMARY KEY CLUSTERED ([PersonnelID] ASC),
        CONSTRAINT [UQ_AgencyPersonnel_PersonnelNumber] UNIQUE NONCLUSTERED ([PersonnelNumber] ASC),
        CONSTRAINT [FK_AgencyPersonnel_GeographicLocationID] FOREIGN KEY ([GeographicLocationID]) REFERENCES dbo.[GeographicLocations] ([GeographicLocationID]) ON DELETE NO ACTION ON UPDATE NO ACTION,
        CONSTRAINT [CK_AgencyPersonnel_RequiredText] CHECK (LEN([FirstName])>(0) AND LEN([LastName])>(0) AND LEN([StreetSubdivision])>(0)),
        CONSTRAINT [CK_AgencyPersonnel_IdentifiersTrimmed] CHECK (LEN([PersonnelNumber])>(0) AND DATALENGTH([PersonnelNumber])=DATALENGTH(LTRIM(RTRIM([PersonnelNumber])))),
        CONSTRAINT [CK_AgencyPersonnel_ZipCode] CHECK (LEN([ZipCode])=(4) AND [ZipCode] COLLATE Latin1_General_100_BIN2 NOT LIKE '%[^0-9]%')
    );

    CREATE TABLE dbo.[UserAccounts]
    (
        [UserAccountID] INT IDENTITY(1,1) NOT NULL,
        [PersonnelID] INT NOT NULL,
        [Username] NVARCHAR(50) COLLATE Latin1_General_100_CI_AS_SC NOT NULL,
        [PasswordHash] NVARCHAR(255) COLLATE Latin1_General_100_CI_AS_SC NOT NULL,
        [IsActive] BIT NOT NULL CONSTRAINT [DF_UserAccounts_IsActive] DEFAULT (1),
        [LastLoginAt] DATETIME2(0) NULL,
        [CreatedAt] DATETIME2(0) NOT NULL CONSTRAINT [DF_UserAccounts_CreatedAt] DEFAULT (DATEADD(hour,(8),SYSUTCDATETIME())),
        CONSTRAINT [PK_UserAccounts] PRIMARY KEY CLUSTERED ([UserAccountID] ASC),
        CONSTRAINT [UQ_UserAccounts_PersonnelID] UNIQUE NONCLUSTERED ([PersonnelID] ASC),
        CONSTRAINT [UQ_UserAccounts_Username] UNIQUE NONCLUSTERED ([Username] ASC),
        CONSTRAINT [FK_UserAccounts_PersonnelID] FOREIGN KEY ([PersonnelID]) REFERENCES dbo.[AgencyPersonnel] ([PersonnelID]) ON DELETE NO ACTION ON UPDATE NO ACTION,
        CONSTRAINT [CK_UserAccounts_RequiredText] CHECK (LEN([PasswordHash])>(0)),
        CONSTRAINT [CK_UserAccounts_IdentifiersTrimmed] CHECK (LEN([Username])>(0) AND DATALENGTH([Username])=DATALENGTH(LTRIM(RTRIM([Username]))))
    );

    CREATE TABLE dbo.[TrafficEnforcers]
    (
        [TrafficEnforcerID] INT IDENTITY(1,1) NOT NULL,
        [BadgeNumber] VARCHAR(30) COLLATE Latin1_General_100_CI_AS_SC NOT NULL,
        [FirstName] NVARCHAR(60) COLLATE Latin1_General_100_CI_AS_SC NOT NULL,
        [MiddleName] NVARCHAR(60) COLLATE Latin1_General_100_CI_AS_SC NULL,
        [LastName] NVARCHAR(60) COLLATE Latin1_General_100_CI_AS_SC NOT NULL,
        [Suffix] NVARCHAR(15) COLLATE Latin1_General_100_CI_AS_SC NULL,
        [IsActive] BIT NOT NULL CONSTRAINT [DF_TrafficEnforcers_IsActive] DEFAULT (1),
        [CreatedAt] DATETIME2(0) NOT NULL CONSTRAINT [DF_TrafficEnforcers_CreatedAt] DEFAULT (DATEADD(hour,(8),SYSUTCDATETIME())),
        [UpdatedAt] DATETIME2(0) NULL,
        CONSTRAINT [PK_TrafficEnforcers] PRIMARY KEY CLUSTERED ([TrafficEnforcerID] ASC),
        CONSTRAINT [UQ_TrafficEnforcers_BadgeNumber] UNIQUE NONCLUSTERED ([BadgeNumber] ASC),
        CONSTRAINT [CK_TrafficEnforcers_RequiredText] CHECK (LEN([FirstName])>(0) AND LEN([LastName])>(0)),
        CONSTRAINT [CK_TrafficEnforcers_IdentifiersTrimmed] CHECK (LEN([BadgeNumber])>(0) AND DATALENGTH([BadgeNumber])=DATALENGTH(LTRIM(RTRIM([BadgeNumber]))))
    );

    CREATE TABLE dbo.[Tickets]
    (
        [TicketID] INT IDENTITY(1,1) NOT NULL,
        [TicketNumber] VARCHAR(40) COLLATE Latin1_General_100_CI_AS_SC NOT NULL,
        [DriverID] INT NOT NULL,
        [VehicleID] INT NOT NULL,
        [TrafficEnforcerID] INT NOT NULL,
        [EncodedByPersonnelID] INT NOT NULL,
        [ViolationDateTime] DATETIME2(0) NOT NULL,
        [EncodedAt] DATETIME2(0) NOT NULL CONSTRAINT [DF_Tickets_EncodedAt] DEFAULT (DATEADD(hour,(8),SYSUTCDATETIME())),
        [GeographicLocationID] INT NOT NULL,
        [StreetLandmark] NVARCHAR(200) COLLATE Latin1_General_100_CI_AS_SC NOT NULL,
        [PlateConfiscated] BIT NOT NULL CONSTRAINT [DF_Tickets_PlateConfiscated] DEFAULT (0),
        [Towed] BIT NOT NULL CONSTRAINT [DF_Tickets_Towed] DEFAULT (0),
        [Impounded] BIT NOT NULL CONSTRAINT [DF_Tickets_Impounded] DEFAULT (0),
        [PhotoRelativePath] NVARCHAR(500) COLLATE Latin1_General_100_CI_AS_SC NULL,
        [Remarks] NVARCHAR(500) COLLATE Latin1_General_100_CI_AS_SC NULL,
        [UpdatedAt] DATETIME2(0) NULL,
        [IsDeleted] BIT NOT NULL CONSTRAINT [DF_Tickets_IsDeleted] DEFAULT (0),
        [DeletedAt] DATETIME2(0) NULL,
        [DeletedByPersonnelID] INT NULL,
        CONSTRAINT [PK_Tickets] PRIMARY KEY CLUSTERED ([TicketID] ASC),
        CONSTRAINT [UQ_Tickets_TicketNumber] UNIQUE NONCLUSTERED ([TicketNumber] ASC),
        CONSTRAINT [FK_Tickets_DriverID] FOREIGN KEY ([DriverID]) REFERENCES dbo.[Drivers] ([DriverID]) ON DELETE NO ACTION ON UPDATE NO ACTION,
        CONSTRAINT [FK_Tickets_VehicleID] FOREIGN KEY ([VehicleID]) REFERENCES dbo.[Vehicles] ([VehicleID]) ON DELETE NO ACTION ON UPDATE NO ACTION,
        CONSTRAINT [FK_Tickets_TrafficEnforcerID] FOREIGN KEY ([TrafficEnforcerID]) REFERENCES dbo.[TrafficEnforcers] ([TrafficEnforcerID]) ON DELETE NO ACTION ON UPDATE NO ACTION,
        CONSTRAINT [FK_Tickets_EncodedByPersonnelID] FOREIGN KEY ([EncodedByPersonnelID]) REFERENCES dbo.[AgencyPersonnel] ([PersonnelID]) ON DELETE NO ACTION ON UPDATE NO ACTION,
        CONSTRAINT [FK_Tickets_GeographicLocationID] FOREIGN KEY ([GeographicLocationID]) REFERENCES dbo.[GeographicLocations] ([GeographicLocationID]) ON DELETE NO ACTION ON UPDATE NO ACTION,
        CONSTRAINT [FK_Tickets_DeletedByPersonnelID] FOREIGN KEY ([DeletedByPersonnelID]) REFERENCES dbo.[AgencyPersonnel] ([PersonnelID]) ON DELETE NO ACTION ON UPDATE NO ACTION,
        CONSTRAINT [CK_Tickets_RequiredText] CHECK (LEN([StreetLandmark])>(0)),
        CONSTRAINT [CK_Tickets_IdentifiersTrimmed] CHECK (LEN([TicketNumber])>(0) AND DATALENGTH([TicketNumber])=DATALENGTH(LTRIM(RTRIM([TicketNumber])))),
        CONSTRAINT [CK_Tickets_Dates] CHECK ([ViolationDateTime]<=CONVERT([datetime2](0),DATEADD(hour,(8),SYSUTCDATETIME()))),
        CONSTRAINT [CK_Tickets_DeletionMetadata] CHECK ([IsDeleted]=(0) AND [DeletedAt] IS NULL AND [DeletedByPersonnelID] IS NULL OR [IsDeleted]=(1) AND [DeletedAt] IS NOT NULL AND [DeletedByPersonnelID] IS NOT NULL)
    );

    CREATE TABLE dbo.[TicketViolations]
    (
        [TicketViolationID] INT IDENTITY(1,1) NOT NULL,
        [TicketID] INT NOT NULL,
        [ViolationID] INT NOT NULL,
        [ViolationNameAtRecording] NVARCHAR(150) COLLATE Latin1_General_100_CI_AS_SC NOT NULL,
        [FineAmountAtRecording] DECIMAL(12,2) NOT NULL,
        CONSTRAINT [PK_TicketViolations] PRIMARY KEY CLUSTERED ([TicketViolationID] ASC),
        CONSTRAINT [UQ_TicketViolations_TicketID_ViolationID] UNIQUE NONCLUSTERED ([TicketID] ASC, [ViolationID] ASC),
        CONSTRAINT [FK_TicketViolations_TicketID] FOREIGN KEY ([TicketID]) REFERENCES dbo.[Tickets] ([TicketID]) ON DELETE NO ACTION ON UPDATE NO ACTION,
        CONSTRAINT [FK_TicketViolations_ViolationID] FOREIGN KEY ([ViolationID]) REFERENCES dbo.[Violations] ([ViolationID]) ON DELETE NO ACTION ON UPDATE NO ACTION,
        CONSTRAINT [CK_TicketViolations_RequiredText] CHECK (LEN([ViolationNameAtRecording])>(0)),
        CONSTRAINT [CK_TicketViolations_FineAmount] CHECK ([FineAmountAtRecording]>=(0))
    );
END;

:r database/verification/expected_schema.sql
:r database/verification/expected_indexes_and_guards.sql
:setvar SchemaStage "BASE"
:r database/verification/assert_schema.sql
COMMIT TRANSACTION;
PRINT 'P1-A base schema matches the contract. No reference or demonstration rows were inserted.';
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;


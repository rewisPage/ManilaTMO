-- Included only by guarded entry points. @Apply=0 verifies; @Apply=1 inserts.
-- ALL people, vehicles, license identifiers, streets, violations, fines and tickets
-- below are FICTIONAL coursework examples. No sample legal fine schedule is asserted.
IF (SELECT COUNT_BIG(*) FROM dbo.GeographicLocations) <> 42010
 OR EXISTS (SELECT 1 FROM dbo.GeographicLocations WHERE SourceVersion <> N'PSA PSGC 2026-Q3 (2026-09-30)')
 OR (SELECT COUNT(*) FROM dbo.GeographicLocations WHERE CityMunicipalityCode='1380600000') <> 897
    THROW 51122, 'Import and verify the full pinned PSGC release before demonstration seeds.', 1;
DECLARE @ManilaGeo int = (SELECT TOP (1) GeographicLocationID FROM dbo.GeographicLocations WHERE CityMunicipalityCode='1380600000' ORDER BY BarangayCode);
DECLARE @OtherGeo int = (SELECT TOP (1) GeographicLocationID FROM dbo.GeographicLocations WHERE CityMunicipalityCode='1380100000' ORDER BY BarangayCode);
IF @ManilaGeo IS NULL OR @OtherGeo IS NULL THROW 51123, 'Required official Manila/Caloocan reference rows missing.', 1;

-- Drivers: exact values; identifiers/timestamps supplied by SQL defaults are excluded.
SELECT TOP (0) LicenseNumber,LicenseTypeID,FirstName,MiddleName,LastName,Suffix,HouseNumber,StreetSubdivision,GeographicLocationID,ZipCode,DateOfBirth,Gender,CivilStatus,MobileNumber,LandlineNumber,Email,IsActive,UpdatedAt INTO #SeedDrivers FROM dbo.Drivers;
INSERT #SeedDrivers (LicenseNumber,LicenseTypeID,FirstName,MiddleName,LastName,Suffix,HouseNumber,StreetSubdivision,GeographicLocationID,ZipCode,DateOfBirth,Gender,CivilStatus,MobileNumber,LandlineNumber,Email,IsActive,UpdatedAt) VALUES
('Z00-00-000001',1,N'Alon',NULL,N'Demo',NULL,N'1',N'FICTIONAL Demo Street',@ManilaGeo,'1000','19900115',N'Male',N'Single',NULL,NULL,N'alon@example.invalid',1,NULL),
('Z00-00-000002',2,N'Bituin',NULL,N'Demo',NULL,N'2',N'FICTIONAL Sample Street',@OtherGeo,'1400','19950620',N'Female',N'Single',NULL,NULL,N'bituin@example.invalid',1,NULL);
IF EXISTS (SELECT CONVERT(varbinary(max),d.LicenseNumber), CONVERT(varbinary(max),d.LicenseTypeID), CONVERT(varbinary(max),d.FirstName), CONVERT(varbinary(max),d.MiddleName), CONVERT(varbinary(max),d.LastName), CONVERT(varbinary(max),d.Suffix), CONVERT(varbinary(max),d.HouseNumber), CONVERT(varbinary(max),d.StreetSubdivision), CONVERT(varbinary(max),d.GeographicLocationID), CONVERT(varbinary(max),d.ZipCode), CONVERT(varbinary(max),d.DateOfBirth), CONVERT(varbinary(max),d.Gender), CONVERT(varbinary(max),d.CivilStatus), CONVERT(varbinary(max),d.MobileNumber), CONVERT(varbinary(max),d.LandlineNumber), CONVERT(varbinary(max),d.Email), CONVERT(varbinary(max),d.IsActive), CONVERT(varbinary(max),d.UpdatedAt) FROM dbo.Drivers d WITH (UPDLOCK,HOLDLOCK)
    JOIN #SeedDrivers s ON s.LicenseNumber=d.LicenseNumber
    EXCEPT SELECT CONVERT(varbinary(max),s.LicenseNumber), CONVERT(varbinary(max),s.LicenseTypeID), CONVERT(varbinary(max),s.FirstName), CONVERT(varbinary(max),s.MiddleName), CONVERT(varbinary(max),s.LastName), CONVERT(varbinary(max),s.Suffix), CONVERT(varbinary(max),s.HouseNumber), CONVERT(varbinary(max),s.StreetSubdivision), CONVERT(varbinary(max),s.GeographicLocationID), CONVERT(varbinary(max),s.ZipCode), CONVERT(varbinary(max),s.DateOfBirth), CONVERT(varbinary(max),s.Gender), CONVERT(varbinary(max),s.CivilStatus), CONVERT(varbinary(max),s.MobileNumber), CONVERT(varbinary(max),s.LandlineNumber), CONVERT(varbinary(max),s.Email), CONVERT(varbinary(max),s.IsActive), CONVERT(varbinary(max),s.UpdatedAt) FROM #SeedDrivers s)
    THROW 51120, 'Existing Drivers seed key has conflicting values. No overwrite allowed.', 1;
IF @Apply = 1
    INSERT dbo.Drivers (LicenseNumber,LicenseTypeID,FirstName,MiddleName,LastName,Suffix,HouseNumber,StreetSubdivision,GeographicLocationID,ZipCode,DateOfBirth,Gender,CivilStatus,MobileNumber,LandlineNumber,Email,IsActive,UpdatedAt)
    SELECT LicenseNumber,LicenseTypeID,FirstName,MiddleName,LastName,Suffix,HouseNumber,StreetSubdivision,GeographicLocationID,ZipCode,DateOfBirth,Gender,CivilStatus,MobileNumber,LandlineNumber,Email,IsActive,UpdatedAt FROM #SeedDrivers s
    WHERE NOT EXISTS (SELECT 1 FROM dbo.Drivers d WITH (UPDLOCK,HOLDLOCK) WHERE s.LicenseNumber=d.LicenseNumber);
IF EXISTS (SELECT CONVERT(varbinary(max),s.LicenseNumber), CONVERT(varbinary(max),s.LicenseTypeID), CONVERT(varbinary(max),s.FirstName), CONVERT(varbinary(max),s.MiddleName), CONVERT(varbinary(max),s.LastName), CONVERT(varbinary(max),s.Suffix), CONVERT(varbinary(max),s.HouseNumber), CONVERT(varbinary(max),s.StreetSubdivision), CONVERT(varbinary(max),s.GeographicLocationID), CONVERT(varbinary(max),s.ZipCode), CONVERT(varbinary(max),s.DateOfBirth), CONVERT(varbinary(max),s.Gender), CONVERT(varbinary(max),s.CivilStatus), CONVERT(varbinary(max),s.MobileNumber), CONVERT(varbinary(max),s.LandlineNumber), CONVERT(varbinary(max),s.Email), CONVERT(varbinary(max),s.IsActive), CONVERT(varbinary(max),s.UpdatedAt) FROM #SeedDrivers s
    EXCEPT SELECT CONVERT(varbinary(max),d.LicenseNumber), CONVERT(varbinary(max),d.LicenseTypeID), CONVERT(varbinary(max),d.FirstName), CONVERT(varbinary(max),d.MiddleName), CONVERT(varbinary(max),d.LastName), CONVERT(varbinary(max),d.Suffix), CONVERT(varbinary(max),d.HouseNumber), CONVERT(varbinary(max),d.StreetSubdivision), CONVERT(varbinary(max),d.GeographicLocationID), CONVERT(varbinary(max),d.ZipCode), CONVERT(varbinary(max),d.DateOfBirth), CONVERT(varbinary(max),d.Gender), CONVERT(varbinary(max),d.CivilStatus), CONVERT(varbinary(max),d.MobileNumber), CONVERT(varbinary(max),d.LandlineNumber), CONVERT(varbinary(max),d.Email), CONVERT(varbinary(max),d.IsActive), CONVERT(varbinary(max),d.UpdatedAt) FROM dbo.Drivers d)
    THROW 51121, 'Required Drivers seeds are missing or differ.', 1;
SELECT N'Drivers' AS SeedTable, COUNT(*) AS VerifiedSeedRows FROM #SeedDrivers;

-- Vehicles: exact values; identifiers/timestamps supplied by SQL defaults are excluded.
SELECT TOP (0) PlateNumber,VehicleType,VehicleColor,VehicleMake,OwnerLicenseNumber,IsActive,UpdatedAt INTO #SeedVehicles FROM dbo.Vehicles;
INSERT #SeedVehicles (PlateNumber,VehicleType,VehicleColor,VehicleMake,OwnerLicenseNumber,IsActive,UpdatedAt) VALUES
('DEMO-0001',N'Sedan',N'Blue',N'Fictional Demo Motors','Z00-00-000001',1,NULL),
('DEMO-0002',N'Motorcycle',N'Red',N'Fictional Sample Motors','Z00-00-000002',1,NULL);
IF EXISTS (SELECT CONVERT(varbinary(max),d.PlateNumber), CONVERT(varbinary(max),d.VehicleType), CONVERT(varbinary(max),d.VehicleColor), CONVERT(varbinary(max),d.VehicleMake), CONVERT(varbinary(max),d.OwnerLicenseNumber), CONVERT(varbinary(max),d.IsActive), CONVERT(varbinary(max),d.UpdatedAt) FROM dbo.Vehicles d WITH (UPDLOCK,HOLDLOCK)
    JOIN #SeedVehicles s ON s.PlateNumber=d.PlateNumber
    EXCEPT SELECT CONVERT(varbinary(max),s.PlateNumber), CONVERT(varbinary(max),s.VehicleType), CONVERT(varbinary(max),s.VehicleColor), CONVERT(varbinary(max),s.VehicleMake), CONVERT(varbinary(max),s.OwnerLicenseNumber), CONVERT(varbinary(max),s.IsActive), CONVERT(varbinary(max),s.UpdatedAt) FROM #SeedVehicles s)
    THROW 51120, 'Existing Vehicles seed key has conflicting values. No overwrite allowed.', 1;
IF @Apply = 1
    INSERT dbo.Vehicles (PlateNumber,VehicleType,VehicleColor,VehicleMake,OwnerLicenseNumber,IsActive,UpdatedAt)
    SELECT PlateNumber,VehicleType,VehicleColor,VehicleMake,OwnerLicenseNumber,IsActive,UpdatedAt FROM #SeedVehicles s
    WHERE NOT EXISTS (SELECT 1 FROM dbo.Vehicles d WITH (UPDLOCK,HOLDLOCK) WHERE s.PlateNumber=d.PlateNumber);
IF EXISTS (SELECT CONVERT(varbinary(max),s.PlateNumber), CONVERT(varbinary(max),s.VehicleType), CONVERT(varbinary(max),s.VehicleColor), CONVERT(varbinary(max),s.VehicleMake), CONVERT(varbinary(max),s.OwnerLicenseNumber), CONVERT(varbinary(max),s.IsActive), CONVERT(varbinary(max),s.UpdatedAt) FROM #SeedVehicles s
    EXCEPT SELECT CONVERT(varbinary(max),d.PlateNumber), CONVERT(varbinary(max),d.VehicleType), CONVERT(varbinary(max),d.VehicleColor), CONVERT(varbinary(max),d.VehicleMake), CONVERT(varbinary(max),d.OwnerLicenseNumber), CONVERT(varbinary(max),d.IsActive), CONVERT(varbinary(max),d.UpdatedAt) FROM dbo.Vehicles d)
    THROW 51121, 'Required Vehicles seeds are missing or differ.', 1;
SELECT N'Vehicles' AS SeedTable, COUNT(*) AS VerifiedSeedRows FROM #SeedVehicles;

-- Violations: exact values; identifiers/timestamps supplied by SQL defaults are excluded.
SELECT TOP (0) ViolationCode,ViolationName,ViolationDescription,Category,FineAmount,IsActive,UpdatedAt INTO #SeedViolations FROM dbo.Violations;
INSERT #SeedViolations (ViolationCode,ViolationName,ViolationDescription,Category,FineAmount,IsActive,UpdatedAt) VALUES
('DEMO-V01',N'FICTIONAL - Sample parking violation',N'Coursework demonstration only; not an official offense or legal fine.',N'Fictional sample',100.00,1,NULL),
('DEMO-V02',N'FICTIONAL - Sample sign violation',N'Coursework demonstration only; not an official offense or legal fine.',N'Fictional sample',250.00,1,NULL),
('DEMO-V03',N'FICTIONAL - Sample obstruction',N'Coursework demonstration only; not an official offense or legal fine.',N'Fictional sample',500.00,1,NULL);
IF EXISTS (SELECT CONVERT(varbinary(max),d.ViolationCode), CONVERT(varbinary(max),d.ViolationName), CONVERT(varbinary(max),d.ViolationDescription), CONVERT(varbinary(max),d.Category), CONVERT(varbinary(max),d.FineAmount), CONVERT(varbinary(max),d.IsActive), CONVERT(varbinary(max),d.UpdatedAt) FROM dbo.Violations d WITH (UPDLOCK,HOLDLOCK)
    JOIN #SeedViolations s ON s.ViolationCode=d.ViolationCode
    EXCEPT SELECT CONVERT(varbinary(max),s.ViolationCode), CONVERT(varbinary(max),s.ViolationName), CONVERT(varbinary(max),s.ViolationDescription), CONVERT(varbinary(max),s.Category), CONVERT(varbinary(max),s.FineAmount), CONVERT(varbinary(max),s.IsActive), CONVERT(varbinary(max),s.UpdatedAt) FROM #SeedViolations s)
    THROW 51120, 'Existing Violations seed key has conflicting values. No overwrite allowed.', 1;
IF @Apply = 1
    INSERT dbo.Violations (ViolationCode,ViolationName,ViolationDescription,Category,FineAmount,IsActive,UpdatedAt)
    SELECT ViolationCode,ViolationName,ViolationDescription,Category,FineAmount,IsActive,UpdatedAt FROM #SeedViolations s
    WHERE NOT EXISTS (SELECT 1 FROM dbo.Violations d WITH (UPDLOCK,HOLDLOCK) WHERE s.ViolationCode=d.ViolationCode);
IF EXISTS (SELECT CONVERT(varbinary(max),s.ViolationCode), CONVERT(varbinary(max),s.ViolationName), CONVERT(varbinary(max),s.ViolationDescription), CONVERT(varbinary(max),s.Category), CONVERT(varbinary(max),s.FineAmount), CONVERT(varbinary(max),s.IsActive), CONVERT(varbinary(max),s.UpdatedAt) FROM #SeedViolations s
    EXCEPT SELECT CONVERT(varbinary(max),d.ViolationCode), CONVERT(varbinary(max),d.ViolationName), CONVERT(varbinary(max),d.ViolationDescription), CONVERT(varbinary(max),d.Category), CONVERT(varbinary(max),d.FineAmount), CONVERT(varbinary(max),d.IsActive), CONVERT(varbinary(max),d.UpdatedAt) FROM dbo.Violations d)
    THROW 51121, 'Required Violations seeds are missing or differ.', 1;
SELECT N'Violations' AS SeedTable, COUNT(*) AS VerifiedSeedRows FROM #SeedViolations;

-- AgencyPersonnel: exact values; identifiers/timestamps supplied by SQL defaults are excluded.
SELECT TOP (0) PersonnelNumber,FirstName,MiddleName,LastName,Suffix,HouseNumber,StreetSubdivision,GeographicLocationID,ZipCode,MobileNumber,LandlineNumber,Email,IsActive,UpdatedAt INTO #SeedAgencyPersonnel FROM dbo.AgencyPersonnel;
INSERT #SeedAgencyPersonnel (PersonnelNumber,FirstName,MiddleName,LastName,Suffix,HouseNumber,StreetSubdivision,GeographicLocationID,ZipCode,MobileNumber,LandlineNumber,Email,IsActive,UpdatedAt) VALUES
('DEMO-P001',N'Amihan',NULL,N'Demo',NULL,N'3',N'FICTIONAL Office Street',@ManilaGeo,'1000',NULL,NULL,N'amihan@example.invalid',1,NULL),
('DEMO-P002',N'Habagat',NULL,N'Demo',NULL,N'4',N'FICTIONAL Office Street',@ManilaGeo,'1000',NULL,NULL,N'habagat@example.invalid',1,NULL);
IF EXISTS (SELECT CONVERT(varbinary(max),d.PersonnelNumber), CONVERT(varbinary(max),d.FirstName), CONVERT(varbinary(max),d.MiddleName), CONVERT(varbinary(max),d.LastName), CONVERT(varbinary(max),d.Suffix), CONVERT(varbinary(max),d.HouseNumber), CONVERT(varbinary(max),d.StreetSubdivision), CONVERT(varbinary(max),d.GeographicLocationID), CONVERT(varbinary(max),d.ZipCode), CONVERT(varbinary(max),d.MobileNumber), CONVERT(varbinary(max),d.LandlineNumber), CONVERT(varbinary(max),d.Email), CONVERT(varbinary(max),d.IsActive), CONVERT(varbinary(max),d.UpdatedAt) FROM dbo.AgencyPersonnel d WITH (UPDLOCK,HOLDLOCK)
    JOIN #SeedAgencyPersonnel s ON s.PersonnelNumber=d.PersonnelNumber
    EXCEPT SELECT CONVERT(varbinary(max),s.PersonnelNumber), CONVERT(varbinary(max),s.FirstName), CONVERT(varbinary(max),s.MiddleName), CONVERT(varbinary(max),s.LastName), CONVERT(varbinary(max),s.Suffix), CONVERT(varbinary(max),s.HouseNumber), CONVERT(varbinary(max),s.StreetSubdivision), CONVERT(varbinary(max),s.GeographicLocationID), CONVERT(varbinary(max),s.ZipCode), CONVERT(varbinary(max),s.MobileNumber), CONVERT(varbinary(max),s.LandlineNumber), CONVERT(varbinary(max),s.Email), CONVERT(varbinary(max),s.IsActive), CONVERT(varbinary(max),s.UpdatedAt) FROM #SeedAgencyPersonnel s)
    THROW 51120, 'Existing AgencyPersonnel seed key has conflicting values. No overwrite allowed.', 1;
IF @Apply = 1
    INSERT dbo.AgencyPersonnel (PersonnelNumber,FirstName,MiddleName,LastName,Suffix,HouseNumber,StreetSubdivision,GeographicLocationID,ZipCode,MobileNumber,LandlineNumber,Email,IsActive,UpdatedAt)
    SELECT PersonnelNumber,FirstName,MiddleName,LastName,Suffix,HouseNumber,StreetSubdivision,GeographicLocationID,ZipCode,MobileNumber,LandlineNumber,Email,IsActive,UpdatedAt FROM #SeedAgencyPersonnel s
    WHERE NOT EXISTS (SELECT 1 FROM dbo.AgencyPersonnel d WITH (UPDLOCK,HOLDLOCK) WHERE s.PersonnelNumber=d.PersonnelNumber);
IF EXISTS (SELECT CONVERT(varbinary(max),s.PersonnelNumber), CONVERT(varbinary(max),s.FirstName), CONVERT(varbinary(max),s.MiddleName), CONVERT(varbinary(max),s.LastName), CONVERT(varbinary(max),s.Suffix), CONVERT(varbinary(max),s.HouseNumber), CONVERT(varbinary(max),s.StreetSubdivision), CONVERT(varbinary(max),s.GeographicLocationID), CONVERT(varbinary(max),s.ZipCode), CONVERT(varbinary(max),s.MobileNumber), CONVERT(varbinary(max),s.LandlineNumber), CONVERT(varbinary(max),s.Email), CONVERT(varbinary(max),s.IsActive), CONVERT(varbinary(max),s.UpdatedAt) FROM #SeedAgencyPersonnel s
    EXCEPT SELECT CONVERT(varbinary(max),d.PersonnelNumber), CONVERT(varbinary(max),d.FirstName), CONVERT(varbinary(max),d.MiddleName), CONVERT(varbinary(max),d.LastName), CONVERT(varbinary(max),d.Suffix), CONVERT(varbinary(max),d.HouseNumber), CONVERT(varbinary(max),d.StreetSubdivision), CONVERT(varbinary(max),d.GeographicLocationID), CONVERT(varbinary(max),d.ZipCode), CONVERT(varbinary(max),d.MobileNumber), CONVERT(varbinary(max),d.LandlineNumber), CONVERT(varbinary(max),d.Email), CONVERT(varbinary(max),d.IsActive), CONVERT(varbinary(max),d.UpdatedAt) FROM dbo.AgencyPersonnel d)
    THROW 51121, 'Required AgencyPersonnel seeds are missing or differ.', 1;
SELECT N'AgencyPersonnel' AS SeedTable, COUNT(*) AS VerifiedSeedRows FROM #SeedAgencyPersonnel;

-- TrafficEnforcers: exact values; identifiers/timestamps supplied by SQL defaults are excluded.
SELECT TOP (0) BadgeNumber,FirstName,MiddleName,LastName,Suffix,IsActive,UpdatedAt INTO #SeedTrafficEnforcers FROM dbo.TrafficEnforcers;
INSERT #SeedTrafficEnforcers (BadgeNumber,FirstName,MiddleName,LastName,Suffix,IsActive,UpdatedAt) VALUES
('DEMO-E001',N'Tala',NULL,N'Demo',NULL,1,NULL),
('DEMO-E002',N'Sinag',NULL,N'Demo',NULL,1,NULL);
IF EXISTS (SELECT CONVERT(varbinary(max),d.BadgeNumber), CONVERT(varbinary(max),d.FirstName), CONVERT(varbinary(max),d.MiddleName), CONVERT(varbinary(max),d.LastName), CONVERT(varbinary(max),d.Suffix), CONVERT(varbinary(max),d.IsActive), CONVERT(varbinary(max),d.UpdatedAt) FROM dbo.TrafficEnforcers d WITH (UPDLOCK,HOLDLOCK)
    JOIN #SeedTrafficEnforcers s ON s.BadgeNumber=d.BadgeNumber
    EXCEPT SELECT CONVERT(varbinary(max),s.BadgeNumber), CONVERT(varbinary(max),s.FirstName), CONVERT(varbinary(max),s.MiddleName), CONVERT(varbinary(max),s.LastName), CONVERT(varbinary(max),s.Suffix), CONVERT(varbinary(max),s.IsActive), CONVERT(varbinary(max),s.UpdatedAt) FROM #SeedTrafficEnforcers s)
    THROW 51120, 'Existing TrafficEnforcers seed key has conflicting values. No overwrite allowed.', 1;
IF @Apply = 1
    INSERT dbo.TrafficEnforcers (BadgeNumber,FirstName,MiddleName,LastName,Suffix,IsActive,UpdatedAt)
    SELECT BadgeNumber,FirstName,MiddleName,LastName,Suffix,IsActive,UpdatedAt FROM #SeedTrafficEnforcers s
    WHERE NOT EXISTS (SELECT 1 FROM dbo.TrafficEnforcers d WITH (UPDLOCK,HOLDLOCK) WHERE s.BadgeNumber=d.BadgeNumber);
IF EXISTS (SELECT CONVERT(varbinary(max),s.BadgeNumber), CONVERT(varbinary(max),s.FirstName), CONVERT(varbinary(max),s.MiddleName), CONVERT(varbinary(max),s.LastName), CONVERT(varbinary(max),s.Suffix), CONVERT(varbinary(max),s.IsActive), CONVERT(varbinary(max),s.UpdatedAt) FROM #SeedTrafficEnforcers s
    EXCEPT SELECT CONVERT(varbinary(max),d.BadgeNumber), CONVERT(varbinary(max),d.FirstName), CONVERT(varbinary(max),d.MiddleName), CONVERT(varbinary(max),d.LastName), CONVERT(varbinary(max),d.Suffix), CONVERT(varbinary(max),d.IsActive), CONVERT(varbinary(max),d.UpdatedAt) FROM dbo.TrafficEnforcers d)
    THROW 51121, 'Required TrafficEnforcers seeds are missing or differ.', 1;
SELECT N'TrafficEnforcers' AS SeedTable, COUNT(*) AS VerifiedSeedRows FROM #SeedTrafficEnforcers;

DECLARE @Driver int=(SELECT DriverID FROM dbo.Drivers WHERE LicenseNumber='Z00-00-000002');
DECLARE @Vehicle int=(SELECT VehicleID FROM dbo.Vehicles WHERE PlateNumber='DEMO-0001');
DECLARE @Enforcer int=(SELECT TrafficEnforcerID FROM dbo.TrafficEnforcers WHERE BadgeNumber='DEMO-E001');
DECLARE @Encoder int=(SELECT PersonnelID FROM dbo.AgencyPersonnel WHERE PersonnelNumber='DEMO-P001');
-- Tickets: exact values; identifiers/timestamps supplied by SQL defaults are excluded.
SELECT TOP (0) TicketNumber,DriverID,VehicleID,TrafficEnforcerID,EncodedByPersonnelID,ViolationDateTime,GeographicLocationID,StreetLandmark,PlateConfiscated,Towed,Impounded,PhotoRelativePath,Remarks,UpdatedAt,IsDeleted,DeletedAt,DeletedByPersonnelID INTO #SeedTickets FROM dbo.Tickets;
INSERT #SeedTickets (TicketNumber,DriverID,VehicleID,TrafficEnforcerID,EncodedByPersonnelID,ViolationDateTime,GeographicLocationID,StreetLandmark,PlateConfiscated,Towed,Impounded,PhotoRelativePath,Remarks,UpdatedAt,IsDeleted,DeletedAt,DeletedByPersonnelID) VALUES
('DEMO-T001',@Driver,@Vehicle,@Enforcer,@Encoder,'2026-09-15T10:30:00',@ManilaGeo,N'FICTIONAL demonstration intersection',0,0,0,NULL,N'FICTIONAL coursework ticket. Driver differs from registered owner. Fines are sample values only.',NULL,0,NULL,NULL);
IF EXISTS (SELECT CONVERT(varbinary(max),d.TicketNumber), CONVERT(varbinary(max),d.DriverID), CONVERT(varbinary(max),d.VehicleID), CONVERT(varbinary(max),d.TrafficEnforcerID), CONVERT(varbinary(max),d.EncodedByPersonnelID), CONVERT(varbinary(max),d.ViolationDateTime), CONVERT(varbinary(max),d.GeographicLocationID), CONVERT(varbinary(max),d.StreetLandmark), CONVERT(varbinary(max),d.PlateConfiscated), CONVERT(varbinary(max),d.Towed), CONVERT(varbinary(max),d.Impounded), CONVERT(varbinary(max),d.PhotoRelativePath), CONVERT(varbinary(max),d.Remarks), CONVERT(varbinary(max),d.UpdatedAt), CONVERT(varbinary(max),d.IsDeleted), CONVERT(varbinary(max),d.DeletedAt), CONVERT(varbinary(max),d.DeletedByPersonnelID) FROM dbo.Tickets d WITH (UPDLOCK,HOLDLOCK)
    JOIN #SeedTickets s ON s.TicketNumber=d.TicketNumber
    EXCEPT SELECT CONVERT(varbinary(max),s.TicketNumber), CONVERT(varbinary(max),s.DriverID), CONVERT(varbinary(max),s.VehicleID), CONVERT(varbinary(max),s.TrafficEnforcerID), CONVERT(varbinary(max),s.EncodedByPersonnelID), CONVERT(varbinary(max),s.ViolationDateTime), CONVERT(varbinary(max),s.GeographicLocationID), CONVERT(varbinary(max),s.StreetLandmark), CONVERT(varbinary(max),s.PlateConfiscated), CONVERT(varbinary(max),s.Towed), CONVERT(varbinary(max),s.Impounded), CONVERT(varbinary(max),s.PhotoRelativePath), CONVERT(varbinary(max),s.Remarks), CONVERT(varbinary(max),s.UpdatedAt), CONVERT(varbinary(max),s.IsDeleted), CONVERT(varbinary(max),s.DeletedAt), CONVERT(varbinary(max),s.DeletedByPersonnelID) FROM #SeedTickets s)
    THROW 51120, 'Existing Tickets seed key has conflicting values. No overwrite allowed.', 1;
IF @Apply = 1
    INSERT dbo.Tickets (TicketNumber,DriverID,VehicleID,TrafficEnforcerID,EncodedByPersonnelID,ViolationDateTime,GeographicLocationID,StreetLandmark,PlateConfiscated,Towed,Impounded,PhotoRelativePath,Remarks,UpdatedAt,IsDeleted,DeletedAt,DeletedByPersonnelID)
    SELECT TicketNumber,DriverID,VehicleID,TrafficEnforcerID,EncodedByPersonnelID,ViolationDateTime,GeographicLocationID,StreetLandmark,PlateConfiscated,Towed,Impounded,PhotoRelativePath,Remarks,UpdatedAt,IsDeleted,DeletedAt,DeletedByPersonnelID FROM #SeedTickets s
    WHERE NOT EXISTS (SELECT 1 FROM dbo.Tickets d WITH (UPDLOCK,HOLDLOCK) WHERE s.TicketNumber=d.TicketNumber);
IF EXISTS (SELECT CONVERT(varbinary(max),s.TicketNumber), CONVERT(varbinary(max),s.DriverID), CONVERT(varbinary(max),s.VehicleID), CONVERT(varbinary(max),s.TrafficEnforcerID), CONVERT(varbinary(max),s.EncodedByPersonnelID), CONVERT(varbinary(max),s.ViolationDateTime), CONVERT(varbinary(max),s.GeographicLocationID), CONVERT(varbinary(max),s.StreetLandmark), CONVERT(varbinary(max),s.PlateConfiscated), CONVERT(varbinary(max),s.Towed), CONVERT(varbinary(max),s.Impounded), CONVERT(varbinary(max),s.PhotoRelativePath), CONVERT(varbinary(max),s.Remarks), CONVERT(varbinary(max),s.UpdatedAt), CONVERT(varbinary(max),s.IsDeleted), CONVERT(varbinary(max),s.DeletedAt), CONVERT(varbinary(max),s.DeletedByPersonnelID) FROM #SeedTickets s
    EXCEPT SELECT CONVERT(varbinary(max),d.TicketNumber), CONVERT(varbinary(max),d.DriverID), CONVERT(varbinary(max),d.VehicleID), CONVERT(varbinary(max),d.TrafficEnforcerID), CONVERT(varbinary(max),d.EncodedByPersonnelID), CONVERT(varbinary(max),d.ViolationDateTime), CONVERT(varbinary(max),d.GeographicLocationID), CONVERT(varbinary(max),d.StreetLandmark), CONVERT(varbinary(max),d.PlateConfiscated), CONVERT(varbinary(max),d.Towed), CONVERT(varbinary(max),d.Impounded), CONVERT(varbinary(max),d.PhotoRelativePath), CONVERT(varbinary(max),d.Remarks), CONVERT(varbinary(max),d.UpdatedAt), CONVERT(varbinary(max),d.IsDeleted), CONVERT(varbinary(max),d.DeletedAt), CONVERT(varbinary(max),d.DeletedByPersonnelID) FROM dbo.Tickets d)
    THROW 51121, 'Required Tickets seeds are missing or differ.', 1;
SELECT N'Tickets' AS SeedTable, COUNT(*) AS VerifiedSeedRows FROM #SeedTickets;

DECLARE @Ticket int=(SELECT TicketID FROM dbo.Tickets WHERE TicketNumber='DEMO-T001');
DECLARE @Violation1 int=(SELECT ViolationID FROM dbo.Violations WHERE ViolationCode='DEMO-V01');
DECLARE @Violation2 int=(SELECT ViolationID FROM dbo.Violations WHERE ViolationCode='DEMO-V02');
-- TicketViolations: exact values; identifiers/timestamps supplied by SQL defaults are excluded.
SELECT TOP (0) TicketID,ViolationID,ViolationNameAtRecording,FineAmountAtRecording INTO #SeedTicketViolations FROM dbo.TicketViolations;
INSERT #SeedTicketViolations (TicketID,ViolationID,ViolationNameAtRecording,FineAmountAtRecording) VALUES
(@Ticket,@Violation1,N'FICTIONAL - Sample parking violation',100.00),
(@Ticket,@Violation2,N'FICTIONAL - Sample sign violation',250.00);
IF EXISTS (SELECT CONVERT(varbinary(max),d.TicketID), CONVERT(varbinary(max),d.ViolationID), CONVERT(varbinary(max),d.ViolationNameAtRecording), CONVERT(varbinary(max),d.FineAmountAtRecording) FROM dbo.TicketViolations d WITH (UPDLOCK,HOLDLOCK)
    JOIN #SeedTicketViolations s ON s.TicketID=d.TicketID AND s.ViolationID=d.ViolationID
    EXCEPT SELECT CONVERT(varbinary(max),s.TicketID), CONVERT(varbinary(max),s.ViolationID), CONVERT(varbinary(max),s.ViolationNameAtRecording), CONVERT(varbinary(max),s.FineAmountAtRecording) FROM #SeedTicketViolations s)
    THROW 51120, 'Existing TicketViolations seed key has conflicting values. No overwrite allowed.', 1;
IF @Apply = 1
    INSERT dbo.TicketViolations (TicketID,ViolationID,ViolationNameAtRecording,FineAmountAtRecording)
    SELECT TicketID,ViolationID,ViolationNameAtRecording,FineAmountAtRecording FROM #SeedTicketViolations s
    WHERE NOT EXISTS (SELECT 1 FROM dbo.TicketViolations d WITH (UPDLOCK,HOLDLOCK) WHERE s.TicketID=d.TicketID AND s.ViolationID=d.ViolationID);
IF EXISTS (SELECT CONVERT(varbinary(max),s.TicketID), CONVERT(varbinary(max),s.ViolationID), CONVERT(varbinary(max),s.ViolationNameAtRecording), CONVERT(varbinary(max),s.FineAmountAtRecording) FROM #SeedTicketViolations s
    EXCEPT SELECT CONVERT(varbinary(max),d.TicketID), CONVERT(varbinary(max),d.ViolationID), CONVERT(varbinary(max),d.ViolationNameAtRecording), CONVERT(varbinary(max),d.FineAmountAtRecording) FROM dbo.TicketViolations d)
    THROW 51121, 'Required TicketViolations seeds are missing or differ.', 1;
SELECT N'TicketViolations' AS SeedTable, COUNT(*) AS VerifiedSeedRows FROM #SeedTicketViolations;

IF (SELECT COUNT(*) FROM dbo.TicketViolations WHERE TicketID=@Ticket) <> 2
    THROW 51124, 'Demonstration ticket must have exactly two charges; no existing charges removed.', 1;
SELECT N'DEMO-T001' AS TicketNumber,SUM(FineAmountAtRecording) AS FictionalTotalFine FROM dbo.TicketViolations WHERE TicketID=@Ticket;

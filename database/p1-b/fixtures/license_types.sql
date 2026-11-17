-- Include requires @Apply bit supplied by an approval-gated entry point.
-- LicenseTypes: exact values; identifiers/timestamps supplied by SQL defaults are excluded.
SELECT TOP (0) LicenseTypeID,TypeName,IsActive INTO #SeedLicenseTypes FROM dbo.LicenseTypes;
INSERT #SeedLicenseTypes (LicenseTypeID,TypeName,IsActive) VALUES
(1,N'Professional',1),
(2,N'Non-Professional',1),
(3,N'Student Permit',1),
(4,N'Conductor''s License',1);
IF EXISTS (SELECT CONVERT(varbinary(max),d.LicenseTypeID), CONVERT(varbinary(max),d.TypeName), CONVERT(varbinary(max),d.IsActive) FROM dbo.LicenseTypes d WITH (UPDLOCK,HOLDLOCK)
    JOIN #SeedLicenseTypes s ON s.LicenseTypeID=d.LicenseTypeID
    EXCEPT SELECT CONVERT(varbinary(max),s.LicenseTypeID), CONVERT(varbinary(max),s.TypeName), CONVERT(varbinary(max),s.IsActive) FROM #SeedLicenseTypes s)
    THROW 51120, 'Existing LicenseTypes seed key has conflicting values. No overwrite allowed.', 1;
IF @Apply = 1
    INSERT dbo.LicenseTypes (LicenseTypeID,TypeName,IsActive)
    SELECT LicenseTypeID,TypeName,IsActive FROM #SeedLicenseTypes s
    WHERE NOT EXISTS (SELECT 1 FROM dbo.LicenseTypes d WITH (UPDLOCK,HOLDLOCK) WHERE s.LicenseTypeID=d.LicenseTypeID);
IF EXISTS (SELECT CONVERT(varbinary(max),s.LicenseTypeID), CONVERT(varbinary(max),s.TypeName), CONVERT(varbinary(max),s.IsActive) FROM #SeedLicenseTypes s
    EXCEPT SELECT CONVERT(varbinary(max),d.LicenseTypeID), CONVERT(varbinary(max),d.TypeName), CONVERT(varbinary(max),d.IsActive) FROM dbo.LicenseTypes d)
    THROW 51121, 'Required LicenseTypes seeds are missing or differ.', 1;
SELECT N'LicenseTypes' AS SeedTable, COUNT(*) AS VerifiedSeedRows FROM #SeedLicenseTypes;

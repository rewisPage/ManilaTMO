-- Internal setup-tool batch; requires its parameter, populated #PSGC and transaction.
-- This is not a SQLCMD entry point. Never run it by itself.
IF @AllowChanges <> 1 OR @AllowChanges IS NULL OR @@TRANCOUNT <> 1
    THROW 51112, 'Explicit setup-tool execution gate and transaction required.', 1;
IF DB_NAME() COLLATE Latin1_General_100_BIN2 NOT IN (N'ManilaTMO',N'ManilaTMO_P1A_Verification')
    THROW 51113, 'Unexpected import target.', 1;
IF (SELECT COUNT_BIG(*) FROM #PSGC) <> 42010
    THROW 51114, 'Complete verified staging dataset required.', 1;
IF EXISTS (SELECT 1 FROM dbo.GeographicLocations g WITH (UPDLOCK,HOLDLOCK)
    LEFT JOIN #PSGC s ON s.BarangayCode=g.BarangayCode
    WHERE s.BarangayCode IS NULL)
    THROW 51110, 'Existing geography contains codes outside this release; no replacement allowed.', 1;
IF EXISTS (
    SELECT CONVERT(varbinary(max),g.RegionCode),
        CONVERT(varbinary(max),g.RegionName),
        CONVERT(varbinary(max),g.ProvinceCode),
        CONVERT(varbinary(max),g.ProvinceName),
        CONVERT(varbinary(max),g.CityMunicipalityCode),
        CONVERT(varbinary(max),g.CityMunicipalityName),
        CONVERT(varbinary(max),g.BarangayCode),
        CONVERT(varbinary(max),g.BarangayName),
        CONVERT(varbinary(max),g.SourceVersion)
    FROM dbo.GeographicLocations g WITH (UPDLOCK,HOLDLOCK)
    JOIN #PSGC s ON s.BarangayCode=g.BarangayCode
    EXCEPT SELECT CONVERT(varbinary(max),s.RegionCode),
        CONVERT(varbinary(max),s.RegionName),
        CONVERT(varbinary(max),s.ProvinceCode),
        CONVERT(varbinary(max),s.ProvinceName),
        CONVERT(varbinary(max),s.CityMunicipalityCode),
        CONVERT(varbinary(max),s.CityMunicipalityName),
        CONVERT(varbinary(max),s.BarangayCode),
        CONVERT(varbinary(max),s.BarangayName),
        CONVERT(varbinary(max),s.SourceVersion) FROM #PSGC s)
    THROW 51111, 'Existing geography conflicts with this release; no overwrite allowed.', 1;
INSERT dbo.GeographicLocations (RegionCode,RegionName,ProvinceCode,ProvinceName,CityMunicipalityCode,CityMunicipalityName,BarangayCode,BarangayName,SourceVersion)
    SELECT RegionCode,RegionName,ProvinceCode,ProvinceName,CityMunicipalityCode,CityMunicipalityName,BarangayCode,BarangayName,SourceVersion FROM #PSGC s WHERE NOT EXISTS
    (SELECT 1 FROM dbo.GeographicLocations g WITH (UPDLOCK,HOLDLOCK) WHERE g.BarangayCode=s.BarangayCode);
SELECT @@ROWCOUNT;

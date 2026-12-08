param([switch]$ExecuteApproved, [switch]$ResumeEmptyApproved)

# Default prepares reviewable copies only. Execution requires separate owner approval.
# No DROP, cleanup, account copying, existing-data update, or original-script edit.
$ErrorActionPreference = 'Stop'
$projectRoot = Split-Path -Parent $PSScriptRoot
Set-Location -LiteralPath $projectRoot
$target = 'ManilaTMO_P4A_CommitVerification'
$outputDirectory = Join-Path $projectRoot 'tmp\p4-a\isolated-package'
New-Item -ItemType Directory -Path $outputDirectory -Force | Out-Null
$oldGate = "N'ManilaTMO', N'ManilaTMO_P1A_Verification'"
$assertSource = Get-Content -LiteralPath (Join-Path $projectRoot 'database\verification\assert_schema.sql') -Raw
if (-not $assertSource.Contains($oldGate)) { throw 'Expected metadata target guard is absent; inspect the contract.' }
[IO.File]::WriteAllText((Join-Path $outputDirectory 'assert_schema.sql'), $assertSource.Replace($oldGate, "N'$target'"), (New-Object Text.UTF8Encoding($false)))
foreach ($name in @('002_create_schema.sql','003_indexes_and_guards.sql')) {
    $source = Get-Content -LiteralPath (Join-Path $projectRoot ('database\' + $name)) -Raw
    if (-not $source.Contains($oldGate)) { throw 'Expected source target guard is absent; inspect the contract.' }
    $copy = $source.Replace($oldGate, "N'$target'").Replace(':r database/verification/assert_schema.sql', ':r tmp/p4-a/isolated-package/assert_schema.sql')
    [IO.File]::WriteAllText((Join-Path $outputDirectory $name), $copy, (New-Object Text.UTF8Encoding($false)))
}
$seed = @'
:ON ERROR EXIT
USE [ManilaTMO_P4A_CommitVerification];
GO
IF DB_NAME() <> N'ManilaTMO_P4A_CommitVerification' OR DB_ID() <= 4
    THROW 51400, 'Wrong isolated target.', 1;
IF EXISTS(SELECT 1 FROM dbo.LicenseTypes) OR EXISTS(SELECT 1 FROM dbo.GeographicLocations)
    THROW 51401, 'Reference fixtures already exist; no replacement allowed.', 1;
SET XACT_ABORT ON;
BEGIN TRANSACTION;
INSERT dbo.LicenseTypes(LicenseTypeID,TypeName,IsActive)
SELECT LicenseTypeID,TypeName,IsActive FROM ManilaTMO.dbo.LicenseTypes;
INSERT dbo.GeographicLocations(RegionCode,RegionName,ProvinceCode,ProvinceName,CityMunicipalityCode,
    CityMunicipalityName,BarangayCode,BarangayName,SourceVersion)
SELECT RegionCode,RegionName,ProvinceCode,ProvinceName,CityMunicipalityCode,CityMunicipalityName,BarangayCode,BarangayName,SourceVersion
FROM (SELECT TOP(1) * FROM ManilaTMO.dbo.GeographicLocations WHERE CityMunicipalityCode='1380600000' ORDER BY GeographicLocationID) a
UNION ALL
SELECT RegionCode,RegionName,ProvinceCode,ProvinceName,CityMunicipalityCode,CityMunicipalityName,BarangayCode,BarangayName,SourceVersion
FROM (SELECT TOP(1) * FROM ManilaTMO.dbo.GeographicLocations WHERE CityMunicipalityCode<>'1380600000' ORDER BY GeographicLocationID) b;
COMMIT;
'@
[IO.File]::WriteAllText((Join-Path $outputDirectory 'reference-fixtures.sql'), $seed, (New-Object Text.UTF8Encoding($false)))
Get-ChildItem -LiteralPath $outputDirectory -Filter '*.sql' | Get-FileHash -Algorithm SHA256 |
    Select-Object Path,Hash | ConvertTo-Json | Set-Content -LiteralPath (Join-Path $outputDirectory 'manifest.json')
Write-Output ('Prepared package: ' + $outputDirectory)
if (-not $ExecuteApproved) {
    Write-Output 'PREPARE ONLY: no SQL connection or database changes. Review and obtain separate execution approval.'
    exit 0
}

# Fixed name, fail if anything already exists. Never reset/reuse an existing DB.
$create = @'
IF ISNULL(HAS_PERMS_BY_NAME(NULL,NULL,'VIEW ANY DATABASE'),0)<>1
    THROW 51402, 'Cannot establish target absence.', 1;
IF DB_ID(N'ManilaTMO_P4A_CommitVerification') IS NOT NULL
    THROW 51403, 'Isolated target already exists; stop without replacement.', 1;
CREATE DATABASE [ManilaTMO_P4A_CommitVerification] COLLATE Latin1_General_100_CI_AS_SC;
'@
if ($ResumeEmptyApproved) {
    # Recovery only for this run's failed creation. Never reuse a populated or
    # partially installed database and never remove objects to make this pass.
    $resume = @'
IF DB_ID(N'ManilaTMO_P4A_CommitVerification') IS NULL
    THROW 51404, 'Expected isolated database does not exist.', 1;
USE [ManilaTMO_P4A_CommitVerification];
IF DB_NAME()<>N'ManilaTMO_P4A_CommitVerification' OR DB_ID()<=4
    THROW 51405, 'Wrong recovery target.', 1;
IF EXISTS(SELECT 1 FROM sys.objects WHERE is_ms_shipped=0)
    THROW 51406, 'Recovery requires zero user objects; no reset allowed.', 1;
IF CONVERT(sysname,DATABASEPROPERTYEX(DB_NAME(),'Collation'))<>N'Latin1_General_100_CI_AS_SC'
    THROW 51407, 'Unexpected isolated database collation.', 1;
PRINT 'Verified empty isolated database; resuming without replacement.';
'@
    & sqlcmd -S '.\SQLEXPRESS' -E -C -b -l 5 -t 30 -d master -Q $resume
} else {
    & sqlcmd -S '.\SQLEXPRESS' -E -C -b -l 5 -t 30 -d master -Q $create
}
if ($LASTEXITCODE -ne 0) { throw 'Isolated creation failed; existing databases were not reset.' }
foreach ($name in @('002_create_schema.sql','003_indexes_and_guards.sql')) {
    & sqlcmd -S '.\SQLEXPRESS' -E -C -b -l 5 -t 60 -i (Join-Path $outputDirectory $name) -v "DatabaseName=$target" 'AllowDatabaseChanges=ALLOW'
    if ($LASTEXITCODE -ne 0) { throw 'Isolated schema setup failed; retain the database for inspection.' }
}
& sqlcmd -S '.\SQLEXPRESS' -E -C -b -l 5 -t 30 -i (Join-Path $outputDirectory 'reference-fixtures.sql')
if ($LASTEXITCODE -ne 0) { throw 'Isolated reference setup failed; retain the database for inspection.' }
& dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --tickets-commit-sql --allow-isolated-writes
$testExit = $LASTEXITCODE
Write-Output 'Isolated database and fictional fixtures retained. No DROP or cleanup is authorized by this script.'
exit $testExit

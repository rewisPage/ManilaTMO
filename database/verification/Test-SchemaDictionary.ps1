param()

# Read-only comparison against the original approved Markdown dictionary.
# This does not connect to SQL Server or prove that SQL deployment succeeds.
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
$repoRoot = [IO.Directory]::GetParent([IO.Directory]::GetParent($PSScriptRoot).FullName).FullName
$planPath = Join-Path $repoRoot 'docs/System_Planning_Analysis.md'
$ddlPath = Join-Path $repoRoot 'database/002_create_schema.sql'
$expected = [ordered]@{}
$tableName = $null
foreach ($line in [IO.File]::ReadAllLines($planPath)) {
    if ($line -match '^### 3\.2\.\d+ `(?<table>\w+)`') {
        $tableName = $Matches['table']
        $expected[$tableName] = [ordered]@{}
        continue
    }
    if ($line -match '^## 3\.3') { break }
    if ($null -eq $tableName) { continue }
    if ($line -match '^\| (?<column>\w+) \| (?<type>(?:TINYINT|INT|BIT|CHAR|VARCHAR|NVARCHAR|DATETIME2|DATE|DECIMAL)(?:\([0-9,]+\))?(?: IDENTITY)?) \| (?<rules>.+) \|$') {
        $columnName = $Matches['column']
        $typeName = $Matches['type']
        $rules = $Matches['rules']
        $expected[$tableName][$columnName] = @{
            Type = $typeName.Replace(' IDENTITY', '')
            Identity = $typeName.EndsWith(' IDENTITY')
            Nullable = $rules -match '^NULL\b'
        }
    }
}

$actual = [ordered]@{}
$tableName = $null
$ddl = [IO.File]::ReadAllText($ddlPath)
foreach ($line in ($ddl -split '\r?\n')) {
    if ($line -match '^\s*CREATE TABLE dbo\.\[(?<table>\w+)\]') {
        $tableName = $Matches['table']
        if ($actual.Contains($tableName)) { throw "Duplicate CREATE TABLE: $tableName" }
        $actual[$tableName] = [ordered]@{}
        continue
    }
    if ($null -eq $tableName) { continue }
    if ($line -match '^\s*\[(?<column>\w+)\]\s+(?<type>(?:TINYINT|INT|BIT|CHAR|VARCHAR|NVARCHAR|DATETIME2|DATE|DECIMAL)(?:\([0-9,]+\))?)(?=\s)(?<rest>.*)$') {
        $columnName = $Matches['column']
        $typeName = $Matches['type']
        $rest = $Matches['rest']
        if ($actual[$tableName].Contains($columnName)) { throw "Duplicate column: $tableName.$columnName" }
        $actual[$tableName][$columnName] = @{
            Type = $typeName
            Identity = $rest -match '\bIDENTITY\(1,1\)'
            Nullable = $rest -notmatch '\bNOT NULL\b'
        }
    }
}

if ($expected.Count -ne 10 -or $actual.Count -ne 10) {
    throw "Expected exactly ten tables; dictionary=$($expected.Count), SQL=$($actual.Count)."
}
$columnCount = 0
foreach ($expectedTable in $expected.Keys) {
    if (-not $actual.Contains($expectedTable)) { throw "Missing SQL table: $expectedTable" }
    $expectedNames = @($expected[$expectedTable].Keys)
    $actualNames = @($actual[$expectedTable].Keys)
    if (($expectedNames -join '|') -cne ($actualNames -join '|')) {
        throw "Column names/order differ from the dictionary: $expectedTable"
    }
    foreach ($columnName in $expectedNames) {
        foreach ($property in @('Type', 'Identity', 'Nullable')) {
            if ($expected[$expectedTable][$columnName][$property] -cne $actual[$expectedTable][$columnName][$property]) {
                throw "Dictionary mismatch: $expectedTable.$columnName $property"
            }
        }
        $columnCount++
    }
}

foreach ($item in @(
    @{ Label = 'primary keys'; Pattern = '\bCONSTRAINT \[PK_\w+\] PRIMARY KEY'; Count = 10 },
    @{ Label = 'foreign keys'; Pattern = '\bCONSTRAINT \[FK_\w+\] FOREIGN KEY'; Count = 13 },
    @{ Label = 'unique constraints'; Pattern = '\bCONSTRAINT \[UQ_\w+\] UNIQUE'; Count = 11 },
    @{ Label = 'NO ACTION foreign keys'; Pattern = '\bON DELETE NO ACTION ON UPDATE NO ACTION'; Count = 13 }
)) {
    $found = [regex]::Matches($ddl, $item.Pattern).Count
    if ($found -ne $item.Count) { throw "Expected $($item.Count) $($item.Label), found $found." }
}
Write-Output "PASS: all $columnCount columns across 10 tables match the approved dictionary's names, order, types, nullability and identity declarations."
Write-Output 'PASS: 10 primary keys, 13 NO ACTION foreign keys, and 11 unique constraints declared.'
Write-Output 'Static source comparison only: SQL execution and runtime schema acceptance remain unverified.'

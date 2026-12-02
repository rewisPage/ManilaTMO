param(
    [string]$ScriptDomPath = 'C:\Program Files\Microsoft SQL Server Management Studio 22\Release\Common7\IDE\Extensions\Application\Microsoft.SqlServer.TransactSql.ScriptDom.dll',
    [ValidateSet(130, 140, 150, 160, 170)]
    [int]$ParserVersion = 140,
    [string[]]$Paths = @()
)

# Offline only: this script loads a parser assembly and reads SQL source files.
# It never opens a SQL connection or executes the SQL that it parses.
# SQL Server 2017 (the inspected local instance) corresponds to TSql140Parser.
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
$repoRoot = [IO.Directory]::GetParent([IO.Directory]::GetParent($PSScriptRoot).FullName).FullName
$databaseRoot = [IO.Path]::GetFullPath((Join-Path $repoRoot 'database'))

if (-not (Test-Path -LiteralPath $ScriptDomPath -PathType Leaf)) {
    throw 'ScriptDom was not found. Supply -ScriptDomPath for an already installed Microsoft.SqlServer.TransactSql.ScriptDom.dll; no dependency is installed automatically.'
}
$assembly = [Reflection.Assembly]::LoadFrom((Resolve-Path -LiteralPath $ScriptDomPath).Path)
$parserType = $assembly.GetType("Microsoft.SqlServer.TransactSql.ScriptDom.TSql${ParserVersion}Parser", $true)
$parser = [Activator]::CreateInstance($parserType, @($true))

function Get-SqlLiteralValues {
    param($Fragment)

    # Reflection avoids compiling a visitor against an SSMS .NET Framework DLL
    # from PowerShell 7's .NET runtime. Only AST child fragments are traversed.
    $fragmentBase = $assembly.GetType('Microsoft.SqlServer.TransactSql.ScriptDom.TSqlFragment', $true)
    $pending = [Collections.Generic.Stack[object]]::new()
    $visited = [Collections.Generic.HashSet[object]]::new()
    $pending.Push($Fragment)
    while ($pending.Count -gt 0) {
        $node = $pending.Pop()
        if (-not $visited.Add($node)) { continue }
        if ($node.GetType().Name -eq 'StringLiteral') {
            Write-Output $node.Value
            continue
        }
        foreach ($property in $node.GetType().GetProperties()) {
            if ($property.Name -eq 'ScriptTokenStream' -or $property.GetIndexParameters().Length -gt 0) { continue }
            $value = $property.GetValue($node, $null)
            if ($null -eq $value) { continue }
            if ($fragmentBase.IsInstanceOfType($value)) { $pending.Push($value) }
            elseif ($value -is [Collections.IEnumerable] -and $value -isnot [string]) {
                foreach ($child in $value) {
                    if ($null -ne $child -and $fragmentBase.IsInstanceOfType($child)) { $pending.Push($child) }
                }
            }
        }
    }
}

function Read-SqlSource {
    param([string]$Path, [hashtable]$Variables, [string[]]$IncludeStack = @())

    $absolutePath = if ([IO.Path]::IsPathRooted($Path)) {
        [IO.Path]::GetFullPath($Path)
    } else {
        [IO.Path]::GetFullPath((Join-Path $repoRoot $Path))
    }
    if (-not $absolutePath.StartsWith($databaseRoot + [IO.Path]::DirectorySeparatorChar, [StringComparison]::OrdinalIgnoreCase) -or
        [IO.Path]::GetExtension($absolutePath) -ne '.sql') {
        throw "SQL input must be a .sql file inside the database directory: $absolutePath"
    }
    if ($IncludeStack -contains $absolutePath) { throw "Recursive SQLCMD include: $absolutePath" }
    $nextStack = @($IncludeStack) + $absolutePath
    $lines = [IO.File]::ReadAllLines($absolutePath)
    $expanded = [Text.StringBuilder]::new()
    foreach ($line in $lines) {
        if ($line -match '^\s*:ON\s+ERROR\s+EXIT\s*$') {
            [void]$expanded.AppendLine('-- SQLCMD :ON ERROR EXIT (offline parser)')
            continue
        }
        if ($line -match '^\s*:setvar\s+(\w+)\s+(?:"([^"]*)"|(\S+))\s*$') {
            $variableName = $Matches[1]
            if (-not $Variables.ContainsKey($variableName)) { throw "Unknown SQLCMD variable: $variableName" }
            $Variables[$variableName] = if ($Matches.ContainsKey(2) -and $Matches[2] -ne '') { $Matches[2] } else { $Matches[3] }
            [void]$expanded.AppendLine('-- SQLCMD variable assignment (offline parser)')
            continue
        }
        $resolvedLine = [regex]::Replace($line, '\$\(([A-Za-z_][A-Za-z0-9_]*)\)', {
            param($match)
            $variableName = $match.Groups[1].Value
            if (-not $Variables.ContainsKey($variableName)) { throw "Unknown SQLCMD variable: $variableName" }
            return [string]$Variables[$variableName]
        })
        if ($resolvedLine.Contains('$(')) { throw "Unresolved SQLCMD substitution in $absolutePath" }
        if ($resolvedLine -match '^\s*:r\s+(?:"([^"]+)"|(\S+))\s*$') {
            $includePath = if ($Matches.ContainsKey(1) -and $Matches[1] -ne '') { $Matches[1] } else { $Matches[2] }
            [void]$expanded.AppendLine((Read-SqlSource -Path $includePath -Variables $Variables -IncludeStack $nextStack))
            continue
        }
        if ($resolvedLine -match '^\s*:') { throw "Unsupported SQLCMD directive in ${absolutePath}: $resolvedLine" }
        [void]$expanded.AppendLine($resolvedLine)
    }
    return $expanded.ToString()
}

function Read-SqlFragment {
    param([string]$Sql, [string]$Label, [switch]$ExpectError)

    $reader = [IO.StringReader]::new($Sql)
    $parseErrors = $null
    try { $fragment = $parser.Parse($reader, [ref]$parseErrors) }
    finally { $reader.Dispose() }
    if ($ExpectError) {
        if ($parseErrors.Count -eq 0) { throw "Parser self-check failed: invalid SQL was accepted ($Label)." }
        return
    }
    if ($parseErrors.Count -ne 0) {
        $details = ($parseErrors | ForEach-Object { "line $($_.Line), column $($_.Column): $($_.Message)" }) -join [Environment]::NewLine
        throw "Syntax errors in ${Label}:`n$details"
    }
    return $fragment
}

# These self-checks ensure the parser rejects invalid syntax; they are not DB tests.
$null = Read-SqlFragment -Sql 'SELECT 1;' -Label 'valid parser self-check'
Read-SqlFragment -Sql 'CREATE TABLE dbo.Broken (ID INT NOT NULL;' -Label 'invalid parser self-check' -ExpectError

$inputs = if ($Paths.Count -gt 0) {
    @($Paths)
} else {
    @(Get-ChildItem -LiteralPath $databaseRoot -Filter '*.sql' -Recurse -File | Sort-Object FullName | ForEach-Object FullName)
}
if ($inputs.Count -eq 0) { throw 'No SQL files were found to check.' }

$literalCount = 0
$uniqueLiterals = [Collections.Generic.HashSet[string]]::new([StringComparer]::Ordinal)
foreach ($inputPath in $inputs) {
    $variables = @{ DatabaseName = 'ManilaTMO_P1A_Verification'; AllowDatabaseChanges = 'ALLOW'; SchemaStage = 'COMPLETE'; ImportMode = 'VALIDATE'; ExecutionApproval = 'SCRATCH_APPROVED' }
    $source = Read-SqlSource -Path $inputPath -Variables $variables
    $fragment = Read-SqlFragment -Sql $source -Label $inputPath
    foreach ($literal in @(Get-SqlLiteralValues -Fragment $fragment)) {
        # Manifests and fixtures use complete SQL literals. Names/messages/default
        # expressions are not SQL batches and are intentionally not parsed here.
        $withoutLeadingComments = [regex]::Replace($literal, '(?s)^\s*(?:(?:--[^\r\n]*(?:\r?\n|$)|/\*.*?\*/)\s*)*', '')
        # Only complete statement literals are batches. Permission names such as
        # CREATE ANY DATABASE and fragments of composed dynamic SQL are not.
        if ($withoutLeadingComments.TrimEnd().EndsWith(';') -and
            $withoutLeadingComments -match '^\s*(?:CREATE|ALTER|DROP|SELECT|INSERT|UPDATE|DELETE|MERGE|DECLARE|BEGIN|IF|WITH|SET|THROW|EXEC(?:UTE)?)\s' -and
            $uniqueLiterals.Add($literal)) {
            $literalCount++
            $null = Read-SqlFragment -Sql $literal -Label "$inputPath embedded SQL literal $literalCount"
        }
    }
    Write-Output "PASS syntax: $inputPath"
}
Write-Output "PASS: $($inputs.Count) SQL files (including expanded SQLCMD includes), $literalCount distinct embedded SQL batches, and 2 parser self-checks. Parser: TSql${ParserVersion}; assembly: $($assembly.GetName().Version)."
Write-Output 'Offline syntax only: composed dynamic SQL, execution, object binding, permissions, constraint behavior, and schema deployment remain unverified.'

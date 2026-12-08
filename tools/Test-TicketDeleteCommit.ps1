param([switch]$ExecuteApproved)

$ErrorActionPreference = 'Stop'
if (-not $ExecuteApproved) {
    Write-Output 'Prepared only. No SQL connection or test execution.'
    Write-Output 'P5-C approved scope: 19 new isolated rows, three soft-deleted tickets/six charges, two source images/two final photos.'
    Write-Output 'ExecuteApproved requires separate package approval; a fixed marker prevents repeating the 6 December run.'
    exit 0
}
$projectRoot = Split-Path -Parent $PSScriptRoot
if (Test-Path -LiteralPath (Join-Path $projectRoot 'tmp/p5-c/durable-20261206.started')) {
    throw 'This approved package already started. Preserve its evidence; do not create another fixture set.'
}
Push-Location -LiteralPath $projectRoot
try {
    & dotnet build ManilaTMO.sln --no-restore -c Debug
    if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
    & dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --ticket-delete-commit-sql --allow-isolated-writes
    exit $LASTEXITCODE
} finally { Pop-Location }

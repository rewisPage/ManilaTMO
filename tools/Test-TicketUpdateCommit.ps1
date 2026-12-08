param([switch]$ExecuteApproved)

# Prepared separately; P5-B implementation approval does not authorize durable fixtures.
$ErrorActionPreference = 'Stop'
if (-not $ExecuteApproved) {
    Write-Output 'Prepared only. No SQL connection or test execution.'
    Write-Output 'Review docs/P5_B_COMMIT_TEST_PLAN.md: 13 new retained isolated rows, 3 final photos, 2 source images.'
    Write-Output 'ExecuteApproved requires separate owner approval of this P5-B package.'
    exit 0
}
$projectRoot = Split-Path -Parent $PSScriptRoot
Push-Location -LiteralPath $projectRoot
try {
    & dotnet build ManilaTMO.sln --no-restore -c Debug
    if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
    & dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --ticket-update-commit-sql --allow-isolated-writes
    exit $LASTEXITCODE
} finally { Pop-Location }

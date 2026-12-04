param([switch]$ExecuteApproved)

# Separate owner execution approval is required; no database creation/reset/cleanup.
$ErrorActionPreference = 'Stop'
if (-not $ExecuteApproved) {
    Write-Output 'Prepared only. No SQL connection or test execution.'
    Write-Output 'Review docs/P4_C_COMMIT_TEST_PLAN.md: 23 new isolated rows, four stored photos, two source images, all retained.'
    Write-Output 'ExecuteApproved requires separate owner approval of this P4-C package.'
    exit 0
}
$projectRoot = Split-Path -Parent $PSScriptRoot
Push-Location -LiteralPath $projectRoot
try {
    & dotnet build ManilaTMO.sln --no-restore -c Debug
    if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
    & dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --photos-commit-sql --allow-isolated-writes
    exit $LASTEXITCODE
} finally { Pop-Location }

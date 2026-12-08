param([switch]$ExecuteApproved)

# Separate owner execution approval is required. No database creation or cleanup.
$ErrorActionPreference = 'Stop'
if (-not $ExecuteApproved) {
    Write-Output 'Not executed. Review docs/P4_B_COMMIT_TEST_PLAN.md and obtain execution approval first.'
    exit 1
}
$projectRoot = Split-Path -Parent $PSScriptRoot
Push-Location -LiteralPath $projectRoot
try {
    & dotnet build ManilaTMO.sln --no-restore -c Debug
    if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
    & dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --tickets-ui-commit-sql --allow-isolated-writes
    exit $LASTEXITCODE
} finally { Pop-Location }

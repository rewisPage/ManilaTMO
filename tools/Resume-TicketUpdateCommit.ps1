param([switch]$ExecuteApproved)
$ErrorActionPreference = 'Stop'
if (-not $ExecuteApproved) {
    Write-Output 'Prepared only. No SQL connection or continuation execution.'
    Write-Output 'Review docs/P5_B_COMMIT_TEST_PLAN.md: resume only retained ticket 18; no new SQL rows; one additional PNG.'
    Write-Output 'ExecuteApproved requires owner approval of the original package; this resumes only its unfinished checks within the same fixture/photo limit.'
    exit 0
}
$projectRoot = Split-Path -Parent $PSScriptRoot
Push-Location -LiteralPath $projectRoot
try {
    & dotnet build ManilaTMO.sln --no-restore -c Debug
    if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
    & dotnet run --project tests/ManilaTMO.SmokeTests --no-build -- --ticket-update-resume-sql --allow-isolated-resume
    exit $LASTEXITCODE
} finally { Pop-Location }

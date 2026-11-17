param(
    [Parameter(Mandatory)]
    [ValidateSet('ALLOW')]
    [string]$AllowDatabaseChanges
)

# Run interactively only after the owner's P1-B execution approval.
# No transcript, password arguments, password file, or redirected stdin.
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
$p1bRoot = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../..'))
$p1bLogRoot = Join-Path $p1bRoot 'tmp/p1-b'
$p1bRunName = 'interactive-' + [DateTimeOffset]::UtcNow.ToString('yyyyMMdd-HHmmss')
$p1bRunPath = Join-Path $p1bLogRoot $p1bRunName

function Invoke-P1BStep {
    param([string]$Label, [string]$Executable, [string[]]$Arguments)
    Write-Host "`n$Label"
    # Inherit the terminal directly so Console.ReadKey can keep secrets off-screen.
    & $Executable @Arguments
    $p1bExit = $LASTEXITCODE
    Add-Content -LiteralPath (Join-Path $p1bRunPath 'steps.txt') -Value "$Label : exit $p1bExit" -Encoding utf8
    if ($p1bExit -ne 0) { throw "$Label failed (exit $p1bExit). Stop and review; existing data has not been reset." }
}

Push-Location $p1bRoot
try {
    if ([Console]::IsInputRedirected) { throw 'Run this in a local interactive terminal, without piping input.' }
    New-Item -ItemType Directory -Path $p1bRunPath | Out-Null
    Set-Content -LiteralPath (Join-Path $p1bLogRoot 'latest-interactive.txt') -Value $p1bRunPath -Encoding utf8
    Write-Host 'P1-B execution is approved. Scratch runs first; ManilaTMO follows only if scratch passes.'
    Write-Host 'Enter passphrases only at the hidden prompts. Nothing is echoed. Escape cancels provisioning.'
    Write-Host 'Existing matching rows/accounts are retained; no passwords are reset.'
    Write-Host "Result directory: $p1bRunPath"
    $p1bTool = @('run','--project','tools/ManilaTMO.DatabaseSetup','--no-build','--')
    foreach ($p1bTarget in @('ManilaTMO_P1A_Verification','ManilaTMO')) {
        $p1bSql = @('-S','.\SQLEXPRESS','-E','-C','-d','master','-l','5','-b')
        Invoke-P1BStep "$p1bTarget schema preflight" 'sqlcmd' ($p1bSql + @('-i','database/verification/001_schema_metadata.sql','-v',"DatabaseName=$p1bTarget",'SchemaStage=COMPLETE','-o',(Join-Path $p1bRunPath "$p1bTarget-preflight.txt")))
        Invoke-P1BStep "$p1bTarget geographic import" 'dotnet' ($p1bTool + @('import-psgc',$p1bTarget,'--execute'))
        foreach ($p1bScript in @('010_seed_license_types','020_seed_demonstration')) {
            Invoke-P1BStep "$p1bTarget $p1bScript" 'sqlcmd' ($p1bSql + @('-i',"database/p1-b/$p1bScript.sql",'-v',"DatabaseName=$p1bTarget",'AllowDatabaseChanges=ALLOW','-o',(Join-Path $p1bRunPath "$p1bTarget-$p1bScript.txt")))
        }
        Write-Host "`nPassphrases for $p1bTarget (demo.encoder01 and demo.encoder02):"
        Invoke-P1BStep "$p1bTarget provision accounts" 'dotnet' ($p1bTool + @('provision',$p1bTarget,'--execute'))
        Invoke-P1BStep "$p1bTarget SQL acceptance" 'sqlcmd' ($p1bSql + @('-i','database/p1-b/030_verify.sql','-v',"DatabaseName=$p1bTarget",'-o',(Join-Path $p1bRunPath "$p1bTarget-acceptance.txt")))
        Invoke-P1BStep "$p1bTarget geography/account acceptance" 'dotnet' ($p1bTool + @('verify',$p1bTarget))
    }
    Set-Content -LiteralPath (Join-Path $p1bRunPath 'completed.txt') -Value 'PASS: both targets imported, seeded, provisioned and verified. P1-C not started.' -Encoding utf8
    Write-Host "`nPASS: both targets verified. Tell Codex that local entry is complete so it can perform final rerun checks and update the handoff."
}
catch {
    if (Test-Path -LiteralPath $p1bRunPath) {
        Set-Content -LiteralPath (Join-Path $p1bRunPath 'stopped.txt') -Value 'Stopped before completion. See steps.txt for the last completed step; no reset was performed.' -Encoding utf8
    }
    Write-Error $_
    exit 1
}
finally { Pop-Location }

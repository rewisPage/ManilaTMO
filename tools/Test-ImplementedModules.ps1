param([switch]$IncludeReadOnlySql)

# Windows PowerShell 5.1 compatible. No database mutation suites or Git writes.
$ErrorActionPreference = 'Stop'
$projectRoot = Split-Path -Parent $PSScriptRoot
$runDirectory = Join-Path $projectRoot ('tmp\regression-' + (Get-Date -Format 'yyyyMMdd-HHmmss') + '-' + [guid]::NewGuid().ToString('N').Substring(0, 8))
New-Item -ItemType Directory -Path $runDirectory -Force | Out-Null
$results = New-Object System.Collections.Generic.List[object]

function Invoke-Check([string]$Name, [string[]]$Arguments) {
    $stdout = Join-Path $runDirectory ($Name + '.out.log')
    $stderr = Join-Path $runDirectory ($Name + '.err.log')
    $process = Start-Process -FilePath 'dotnet' -ArgumentList $Arguments -WorkingDirectory $projectRoot -WindowStyle Hidden -PassThru -RedirectStandardOutput $stdout -RedirectStandardError $stderr
    # Keep the native handle open so Windows PowerShell retains ExitCode after exit.
    $null = $process.Handle
    $timedOut = -not $process.WaitForExit(180000)
    if ($timedOut) {
        # Terminate only the test/build process tree started by this invocation.
        & taskkill.exe /PID $process.Id /T /F | Out-Null
        $exitCode = -1
    } else {
        $process.WaitForExit()
        $exitCode = $process.ExitCode
    }
    $results.Add([pscustomobject]@{ Check = $Name; ExitCode = $exitCode; TimedOut = $timedOut })
    Write-Output ('{0}: exit {1}, timeout {2}' -f $Name, $exitCode, $timedOut)
    if ($exitCode -ne 0) { Get-Content -LiteralPath $stdout -Tail 18; Get-Content -LiteralPath $stderr -Tail 10 }
}

try {
    Invoke-Check 'build' @('build', 'ManilaTMO.sln', '--no-restore', '--no-incremental', '-c', 'Debug')
    if ($results[0].ExitCode -eq 0) {
        # Keep this manifest current as phases are accepted. A new module must not
        # replace verification of earlier modules. Every test runs in its own process.
        foreach ($mode in @('auth', 'ui', 'personnel', 'personnel-ui', 'drivers', 'drivers-ui', 'vehicles', 'vehicles-ui', 'violations', 'violations-ui', 'enforcers', 'enforcers-ui', 'catalog', 'catalog-expansion', 'tickets', 'tickets-ui', 'photos', 'photos-ui', 'ticket-read', 'ticket-read-ui', 'ticket-update', 'ticket-update-ui', 'ticket-delete', 'ticket-delete-ui', 'reports', 'reports-ui', 'reports-pdf', 'reports-pdf-ui')) {
            Invoke-Check $mode @('run', '--project', 'tests/ManilaTMO.SmokeTests', '--no-build', '--', ('--' + $mode))
        }
        Invoke-Check 'startup-offline' @('run', '--project', 'tests/ManilaTMO.SmokeTests', '--no-build')
        Invoke-Check 'hardening' @('run', '--project', 'tests/ManilaTMO.SmokeTests', '--no-build', '--', '--hardening')
        if ($IncludeReadOnlySql) {
            foreach ($mode in @('drivers-ui-sql', 'vehicles-ui-sql', 'tickets-readonly-sql', 'tickets-ui-readonly-sql', 'ticket-read-readonly-sql', 'ticket-update-readonly-sql', 'ticket-delete-readonly-sql', 'reports-readonly-sql', 'reports-ui-readonly-sql', 'reports-pdf-readonly-sql', 'reports-integration-readonly-sql')) {
                Invoke-Check $mode @('run', '--project', 'tests/ManilaTMO.SmokeTests', '--no-build', '--', ('--' + $mode))
            }
            Invoke-Check 'connection-sql' @('run', '--project', 'tests/ManilaTMO.SmokeTests', '--no-build', '--', '--sql', '--sql-failure')
        }
    }
} catch {
    $results.Add([pscustomobject]@{ Check = 'runner'; ExitCode = 1; TimedOut = $false })
    Write-Output $_.Exception.Message
} finally {
    $results | Export-Csv -LiteralPath (Join-Path $runDirectory 'results.csv') -NoTypeInformation
    Write-Output ('Evidence: ' + $runDirectory)
}
if (@($results | Where-Object { $_.ExitCode -ne 0 }).Count -gt 0) { exit 1 }
exit 0

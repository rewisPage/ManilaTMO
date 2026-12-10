param(
    [Parameter(Mandatory)][string]$PublishReceipt,
    [switch]$IncludeReadOnlySql
)

# Never launches mutation modes, installs software, edits the release, or changes Git.
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
$root = Split-Path -Parent $PSScriptRoot
$run = Join-Path $root ('tmp\p7-c\verification-' + [guid]::NewGuid().ToString('N'))
$extracted = Join-Path $run 'Extracted package with spaces'
$hostOutput = Join-Path $run 'Test host'
$verification = Join-Path $run 'Verification copy with spaces'
$results = New-Object System.Collections.Generic.List[object]
$oldTestRoot = $env:MANILATMO_PUBLISHED_TEST_ROOT
New-Item -ItemType Directory -Path $run | Out-Null

function Invoke-Process([string]$Name, [string]$Executable, [string[]]$Arguments, [string]$WorkingDirectory) {
    $process = Start-Process -FilePath $Executable -ArgumentList $Arguments -WorkingDirectory $WorkingDirectory -WindowStyle Hidden -PassThru -RedirectStandardOutput (Join-Path $run ($Name+'.out.log')) -RedirectStandardError (Join-Path $run ($Name+'.err.log'))
    $null = $process.Handle
    $timeout = -not $process.WaitForExit(300000)
    if ($timeout) { & taskkill.exe /PID $process.Id /T /F | Out-Null; $code = -1 }
    else { $process.WaitForExit(); $code = $process.ExitCode }
    $results.Add([pscustomobject]@{Check=$Name;ExitCode=$code;TimedOut=$timeout})
    Write-Output ("{0}: exit {1}, timeout {2}" -f $Name,$code,$timeout)
    if ($code -ne 0) { throw "$Name failed; inspect $run" }
}

function Assert-Manifest([string]$Directory, [switch]$Exact) {
    $prefix = [IO.Path]::GetFullPath($Directory).TrimEnd('\')+'\'
    $entries = Get-Content -LiteralPath (Join-Path $Directory 'SHA256.json') -Raw | ConvertFrom-Json
    foreach ($entry in $entries) {
        $path = [IO.Path]::GetFullPath((Join-Path $Directory $entry.Path))
        if (-not $path.StartsWith($prefix,[StringComparison]::OrdinalIgnoreCase)) { throw 'Manifest path escapes package.' }
        if (-not (Test-Path -LiteralPath $path -PathType Leaf)) { throw "Missing package file: $($entry.Path)" }
        if ((Get-Item -LiteralPath $path).Length -ne $entry.Length -or (Get-FileHash -LiteralPath $path -Algorithm SHA256).Hash -ne $entry.SHA256) { throw "Package hash/length mismatch: $($entry.Path)" }
    }
    if ($Exact) {
        $actual = @(Get-ChildItem -LiteralPath $Directory -Recurse -File | ForEach-Object { $_.FullName.Substring($prefix.Length).Replace('\','/') } | Where-Object { $_ -ne 'SHA256.json' })
        if (@(Compare-Object @($entries.Path) $actual).Count) { throw 'Unexpected package files.' }
    }
}

try {
    $receipt = Get-Content -LiteralPath $PublishReceipt -Raw | ConvertFrom-Json
    if ((Get-FileHash -LiteralPath $receipt.Zip -Algorithm SHA256).Hash -ne $receipt.ZipSHA256) { throw 'ZIP checksum differs from receipt.' }
    Add-Type -AssemblyName System.IO.Compression.FileSystem
    [IO.Compression.ZipFile]::ExtractToDirectory($receipt.Zip,$extracted)
    Assert-Manifest $extracted -Exact
    $results.Add([pscustomobject]@{Check='extracted-manifest';ExitCode=0;TimedOut=$false})
    Invoke-Process 'restore-test-host' 'dotnet' @('restore','tests/ManilaTMO.SmokeTests','--locked-mode','-r','win-x64','-p:SelfContained=true') $root
    Invoke-Process 'publish-test-host' 'dotnet' @('publish','tests/ManilaTMO.SmokeTests','--no-restore','-c','Release','-r','win-x64','--self-contained','true','-p:PublishSingleFile=false','-p:PublishTrimmed=false','-p:PublishReadyToRun=false','-o',('"'+$hostOutput+'"')) $root
    Copy-Item -LiteralPath $extracted -Destination $verification -Recurse
    $added = @()
    foreach ($file in Get-ChildItem -LiteralPath $hostOutput -Recurse -File) {
        $relative = $file.FullName.Substring($hostOutput.Length+1)
        $destination = Join-Path $verification $relative
        if (Test-Path -LiteralPath $destination) {
            if ((Get-FileHash -LiteralPath $destination).Hash -ne (Get-FileHash -LiteralPath $file.FullName).Hash) { throw "Test host conflicts with deployed bytes: $relative" }
        } else {
            $parent = Split-Path -Parent $destination
            if (-not (Test-Path -LiteralPath $parent)) { New-Item -ItemType Directory -Path $parent | Out-Null }
            Copy-Item -LiteralPath $file.FullName -Destination $destination
            $added += $relative
        }
    }
    $added | ConvertTo-Json | Set-Content (Join-Path $run 'test-only-additions.json') -Encoding UTF8
    Assert-Manifest $verification
    $env:MANILATMO_PUBLISHED_TEST_ROOT = $verification
    $modes = @('deployment','ui')
    if ($IncludeReadOnlySql) { $modes += @('deployment-readonly-sql','drivers-ui-sql','vehicles-ui-sql','ticket-read-readonly-sql','reports-integration-readonly-sql') }
    foreach ($mode in $modes) {
        Invoke-Process $mode (Join-Path $verification 'ManilaTMO.SmokeTests.exe') @('--published',('--'+$mode)) $run
    }
    Assert-Manifest $verification
    Assert-Manifest $extracted -Exact
    Assert-Manifest $receipt.Package -Exact
    if ((Get-FileHash -LiteralPath $receipt.Zip).Hash -ne $receipt.ZipSHA256) { throw 'Release ZIP changed during verification.' }
    $results.Add([pscustomobject]@{Check='release-preservation';ExitCode=0;TimedOut=$false})
    Write-Output 'PASS: original ZIP, extracted package and production bytes in verification copy preserved.'
} catch {
    $results.Add([pscustomobject]@{Check='verification-infrastructure';ExitCode=1;TimedOut=$false})
    Write-Output $_.Exception.Message
    Write-Output $_.ScriptStackTrace
} finally {
    $env:MANILATMO_PUBLISHED_TEST_ROOT = $oldTestRoot
    $results | Export-Csv (Join-Path $run 'results.csv') -NoTypeInformation
    Write-Output ('Evidence: '+$run)
}
if (@($results | Where-Object { $_.ExitCode -ne 0 }).Count) { exit 1 }

param()

# Folder deployment only. Never installs software, changes SQL, or replaces a release.
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
$root = Split-Path -Parent $PSScriptRoot
$run = Join-Path $root ('tmp\p7-c\publish-' + [guid]::NewGuid().ToString('N'))
$package = Join-Path $run 'ManilaTMO-win-x64'
New-Item -ItemType Directory -Path $run | Out-Null

function Invoke-Dotnet([string]$Label, [string[]]$Arguments) {
    $process = Start-Process dotnet -ArgumentList $Arguments -WorkingDirectory $root -WindowStyle Hidden -PassThru -RedirectStandardOutput (Join-Path $run ($Label + '.out.log')) -RedirectStandardError (Join-Path $run ($Label + '.err.log'))
    $null = $process.Handle
    $process.WaitForExit()
    if ($process.ExitCode -ne 0) { throw "$Label failed (exit $($process.ExitCode)); inspect $run" }
}

try {
    Push-Location $root
    $source = @(git ls-files --cached --others --exclude-standard | Sort-Object -Unique | Where-Object { Test-Path -LiteralPath $_ -PathType Leaf } | ForEach-Object { [pscustomobject]@{Path=$_;Hash=(Get-FileHash -LiteralPath $_ -Algorithm SHA256).Hash} })
    $source | ConvertTo-Json | Set-Content (Join-Path $run 'source-manifest.json') -Encoding UTF8
    $head = git rev-parse HEAD
    $branch = git branch --show-current
    $dirty = @(git status --porcelain=v1).Count -gt 0
    Invoke-Dotnet 'sdk' @('--info')
    Invoke-Dotnet 'restore' @('restore','src/ManilaTMO.WinForms/ManilaTMO.WinForms.csproj','--locked-mode','-r','win-x64','-p:SelfContained=true')
    # Quote only the generated output argument; all other arguments are fixed literals.
    Invoke-Dotnet 'publish' @('publish','src/ManilaTMO.WinForms/ManilaTMO.WinForms.csproj','--no-restore','-c','Release','-r','win-x64','--self-contained','true','-p:PublishSingleFile=false','-p:PublishTrimmed=false','-p:PublishReadyToRun=false','-o',('"'+$package+'"'))
    foreach ($required in @('ManilaTMO.exe','ManilaTMO.dll','ManilaTMO.deps.json','ManilaTMO.runtimeconfig.json','appsettings.json','coreclr.dll','hostfxr.dll','hostpolicy.dll','System.Windows.Forms.dll','Microsoft.Data.SqlClient.dll','QuestPDF.dll','Licenses/QuestPDF/LICENSE.md')) {
        if (-not (Test-Path -LiteralPath (Join-Path $package $required) -PathType Leaf)) { throw "Missing published file: $required" }
    }
    $config = Get-Content (Join-Path $package 'ManilaTMO.runtimeconfig.json') -Raw | ConvertFrom-Json
    if (@($config.runtimeOptions.includedFrameworks | Where-Object { $_.name -eq 'Microsoft.WindowsDesktop.App' -and $_.version -like '8.0.*' }).Count -ne 1) { throw 'Expected bundled .NET 8 Desktop runtime.' }
    $forbidden = @(Get-ChildItem -LiteralPath $package -Recurse -File | Where-Object { $_.Name -match '\.(bak|mdf|ldf|ndf|trn|log|pfx|p12|key)$|^secrets|^credentials|SmokeTests|PdfPig' })
    if ($forbidden.Count) { throw 'Unexpected private, database or test artifact in publish output.' }
    Copy-Item -LiteralPath (Join-Path $root 'docs/DEPLOYMENT_GUIDE.md') -Destination (Join-Path $package 'INSTALL.md')
    Copy-Item -LiteralPath (Join-Path $root 'docs/THIRD_PARTY_NOTICES.md') -Destination (Join-Path $package 'THIRD_PARTY_NOTICES.md')
    # dotnet publish does not copy the runtime-pack licenses automatically. Retain
    # their original bytes plus package-supplied notices/metadata, without guessing
    # a license from a package name or downloading replacement legal text.
    $assets = Get-Content (Join-Path $root 'src/ManilaTMO.WinForms/obj/project.assets.json') -Raw | ConvertFrom-Json
    $packagePaths = @($assets.libraries.PSObject.Properties | Where-Object { $_.Value.type -eq 'package' } | ForEach-Object { $_.Value.path })
    foreach ($framework in $config.runtimeOptions.includedFrameworks) {
        $packagePaths += ($framework.name.ToLowerInvariant()+'.runtime.win-x64/'+$framework.version)
    }
    foreach ($relativePackage in ($packagePaths | Sort-Object -Unique)) {
        $cacheDirectory = $null
        foreach ($cache in $assets.packageFolders.PSObject.Properties.Name) {
            $candidate = Join-Path $cache $relativePackage
            if (Test-Path -LiteralPath $candidate -PathType Container) { $cacheDirectory=$candidate; break }
        }
        if (-not $cacheDirectory) { throw "Missing restored package metadata: $relativePackage" }
        $noticeDirectory = Join-Path $package ('Licenses/Packages/'+$relativePackage)
        New-Item -ItemType Directory -Path $noticeDirectory | Out-Null
        $notices = @(Get-ChildItem -LiteralPath $cacheDirectory -File | Where-Object { $_.Name -match '^(LICENSE|NOTICE|THIRD.PARTY.NOTICES)' -or $_.Extension -eq '.nuspec' })
        foreach ($notice in $notices) {
            # The package id/version already identifies the nuspec. A short name
            # avoids MAX_PATH failures in Windows PowerShell 5.1 ZIP extraction.
            $noticeName = if ($notice.Extension -eq '.nuspec') { 'package.nuspec' } else { $notice.Name }
            Copy-Item -LiteralPath $notice.FullName -Destination (Join-Path $noticeDirectory $noticeName)
        }
        if ($relativePackage -match '\.runtime\.win-x64/' -and $relativePackage -match '^microsoft\.(netcore|windowsdesktop)\.app' -and @($notices | Where-Object { $_.Name -match '^LICENSE' }).Count -eq 0) { throw "Runtime license missing: $relativePackage" }
    }
    $changed = @($source | Where-Object { -not (Test-Path -LiteralPath $_.Path) -or (Get-FileHash -LiteralPath $_.Path -Algorithm SHA256).Hash -ne $_.Hash })
    if ($changed.Count) { throw 'Source changed during publish; do not certify this package.' }
    $manifest = @(Get-ChildItem -LiteralPath $package -Recurse -File | Sort-Object FullName | ForEach-Object {
        [pscustomobject]@{Path=$_.FullName.Substring($package.Length+1).Replace('\','/');Length=$_.Length;SHA256=(Get-FileHash -LiteralPath $_.FullName -Algorithm SHA256).Hash}
    })
    $manifest | ConvertTo-Json | Set-Content (Join-Path $package 'SHA256.json') -Encoding UTF8
    # ZipArchive includes all files, including hidden entries; no existing destination is reused.
    Add-Type -AssemblyName System.IO.Compression.FileSystem
    $zip = Join-Path $run 'ManilaTMO-win-x64.zip'
    [IO.Compression.ZipFile]::CreateFromDirectory($package,$zip,[IO.Compression.CompressionLevel]::Optimal,$false)
    $receipt = [ordered]@{Package=$package;Zip=$zip;ZipSHA256=(Get-FileHash -LiteralPath $zip).Hash;Branch=$branch;Head=$head;UncommittedChanges=$dirty;Frameworks=$config.runtimeOptions.includedFrameworks;Files=$manifest.Count;Bytes=($manifest | Measure-Object Length -Sum).Sum;CreatedUtc=[DateTimeOffset]::UtcNow.ToString('O')}
    $receipt | ConvertTo-Json -Depth 6 | Set-Content (Join-Path $run 'publish-receipt.json') -Encoding UTF8
    Write-Output ('PASS: published ' + $zip)
    Write-Output ('Receipt: ' + (Join-Path $run 'publish-receipt.json'))
} catch {
    Write-Error $_
    exit 1
} finally { Pop-Location }

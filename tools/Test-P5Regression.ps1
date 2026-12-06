param(
    [switch]$ExecuteApprovedScratch,
    [ValidateSet('auth','personnel','drivers','vehicles','violations','enforcers','catalog','catalog-expansion','tickets','tickets-ui','photos','ticket-read','ticket-update','ticket-delete')]
    [string[]]$Modes=@('auth','personnel','drivers','vehicles','violations','enforcers','catalog','catalog-expansion','tickets','tickets-ui','photos','ticket-read','ticket-update','ticket-delete')
)
$ErrorActionPreference='Stop'
$root=Split-Path -Parent $PSScriptRoot
Set-Location -LiteralPath $root
if (-not $ExecuteApprovedScratch) { Write-Output 'Preparation only. ExecuteApprovedScratch runs the approved P5-D rollback suites; no durable packages.'; exit 0 }
$run=Join-Path $root ('tmp/p5-d/'+[guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Path $run -Force | Out-Null
$results=New-Object System.Collections.Generic.List[object]
function Fingerprint([string]$database) {
    if ($database -notin @('ManilaTMO','ManilaTMO_P1A_Verification','ManilaTMO_P4A_CommitVerification')) { throw 'Unexpected target' }
    $connection=New-Object System.Data.SqlClient.SqlConnection("Server=.\SQLEXPRESS;Database=$database;Integrated Security=True;Encrypt=True;TrustServerCertificate=True")
    $connection.Open()
    try {
        $cmd=$connection.CreateCommand()
        $cmd.CommandText='SELECT name FROM sys.tables WHERE is_ms_shipped=0 ORDER BY name'
        $reader=$cmd.ExecuteReader(); $tables=@()
        while($reader.Read()) { $tables+=$reader.GetString(0) }; $reader.Close()
        if($tables.Count -ne 10){throw 'Expected ten tables'}
        $hashes=@()
        foreach($table in $tables){
            $cmd.CommandText="SELECT * FROM dbo.[$table] ORDER BY 1 FOR JSON PATH, INCLUDE_NULL_VALUES"
            $reader=$cmd.ExecuteReader(); $json=New-Object System.Text.StringBuilder
            while($reader.Read()){[void]$json.Append($reader.GetString(0))};$reader.Close()
            $sha=[Security.Cryptography.SHA256]::Create()
            try {$hashes+= $table+':'+[BitConverter]::ToString($sha.ComputeHash([Text.Encoding]::UTF8.GetBytes($json.ToString())))} finally {$sha.Dispose()}
        }
        return $hashes
    } finally {$connection.Dispose()}
}
$databases=@('ManilaTMO','ManilaTMO_P1A_Verification','ManilaTMO_P4A_CommitVerification')
$before=@{}
foreach($db in $databases){$before[$db]=@(Fingerprint $db)}
$before|ConvertTo-Json|Set-Content (Join-Path $run 'database-before.json')
$mediaRoot=Join-Path ([Environment]::GetFolderPath('LocalApplicationData')) 'ManilaTMO/TicketPhotos'
$media=@{}
foreach($base in @((Join-Path $root 'src'),(Join-Path $root 'tmp'),$mediaRoot)){
    if(Test-Path -LiteralPath $base){
        Get-ChildItem -LiteralPath $base -File -Recurse | Where-Object {$_.Extension -match '^\.(png|jpg|jpeg|gif|ico|bmp)$'} | ForEach-Object {
            $media[$_.FullName]=(Get-FileHash -LiteralPath $_.FullName).Hash
        }
    }
}
$media|ConvertTo-Json|Set-Content (Join-Path $run 'media-before.json')
try {
    foreach($mode in $Modes){
        $out=Join-Path $run ($mode+'.out.log');$err=Join-Path $run ($mode+'.err.log')
        $p=Start-Process dotnet -ArgumentList @('run','--project','tests/ManilaTMO.SmokeTests','--no-build','--',("--$mode-sql"),'--allow-scratch-writes') -WindowStyle Hidden -PassThru -RedirectStandardOutput $out -RedirectStandardError $err
        $null=$p.Handle
        $timeout= -not $p.WaitForExit(180000)
        if($timeout){& taskkill.exe /PID $p.Id /T /F|Out-Null;$code=-1}else{$p.WaitForExit();$code=$p.ExitCode}
        $results.Add([pscustomobject]@{Check=$mode;ExitCode=$code;TimedOut=$timeout})
        Write-Output "$mode : $code"
    }
    & sqlcmd -S '.\SQLEXPRESS' -E -b -d ManilaTMO_P1A_Verification -Q "IF (SELECT COUNT(*) FROM dbo.Tickets WHERE TicketNumber='DEMO-T001')<>1 OR NOT EXISTS(SELECT 1 FROM dbo.GeographicLocations WHERE CityMunicipalityCode<>'1380600000') OR EXISTS(SELECT 1 FROM dbo.Tickets WHERE TicketNumber='P1C-ROLLBACK') OR EXISTS(SELECT 1 FROM dbo.Violations WHERE ViolationCode='P1C-ROLLBACK') THROW 51999,'Fixture preflight failed',1;" *> (Join-Path $run 'p1-preflight.log')
    $preflight=$LASTEXITCODE
    if($preflight -eq 0){
        & sqlcmd -S '.\SQLEXPRESS' -E -b -i database/verification/003_seeded_scratch_behavior.sql -v AllowDatabaseChanges=ALLOW *> (Join-Path $run 'p1-rollback.log')
        $code=$LASTEXITCODE
    }else{$code=$preflight}
    $results.Add([pscustomobject]@{Check='p1-rollback';ExitCode=$code;TimedOut=$false})
} finally {
    $mediaChanged=@($media.Keys|Where-Object { -not(Test-Path -LiteralPath $_) -or (Get-FileHash -LiteralPath $_).Hash -ne $media[$_] })
    $results.Add([pscustomobject]@{Check="preserve-media-$($media.Count)";ExitCode=$(if($mediaChanged.Count){1}else{0});TimedOut=$false})
    foreach($db in $databases){
        $same= -not (Compare-Object $before[$db] @(Fingerprint $db))
        $results.Add([pscustomobject]@{Check="preserve-$db";ExitCode=$(if($same){0}else{1});TimedOut=$false})
    }
    $results|Export-Csv (Join-Path $run 'results.csv') -NoTypeInformation
    Write-Output "Evidence: $run"
}
if(@($results|Where-Object ExitCode -ne 0).Count){exit 1}
exit 0

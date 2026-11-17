param(
    [Parameter(Mandatory)]
    [ValidateSet('ManilaTMO_P1A_Verification', 'ManilaTMO')]
    [string]$DatabaseName,
    [Parameter(Mandatory)]
    [ValidateSet('ALLOW')]
    [string]$AllowDatabaseChanges
)

# Windows PowerShell 5.1; run only after approved setup has completed.
# Re-executes insertion-only operations, comparing all stored fields before/after.
# Neither stored account hashes nor table fingerprints are printed or written.
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
Add-Type -AssemblyName System.Data
$p1bRoot = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../..'))
$p1bKeys = [ordered]@{
    LicenseTypes='LicenseTypeID'; GeographicLocations='GeographicLocationID'
    Drivers='DriverID'; Vehicles='VehicleID'; Violations='ViolationID'
    AgencyPersonnel='PersonnelID'; TrafficEnforcers='TrafficEnforcerID'
    Tickets='TicketID'; TicketViolations='TicketViolationID'; UserAccounts='UserAccountID'
}

function Invoke-Checked {
    param([string]$Executable, [string[]]$Arguments)
    & $Executable @Arguments
    if ($LASTEXITCODE -ne 0) { throw "$Executable exited $LASTEXITCODE; rerun acceptance failed." }
}

function Get-DataState {
    $p1bConnection = New-Object System.Data.SqlClient.SqlConnection
    $p1bConnection.ConnectionString = "Server=.\SQLEXPRESS;Database=$DatabaseName;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;Connect Timeout=5;Pooling=False"
    $p1bState = @{}
    try {
        $p1bConnection.Open()
        foreach ($p1bTable in $p1bKeys.Keys) {
            $p1bKey = $p1bKeys[$p1bTable]
            $p1bCommand = $p1bConnection.CreateCommand()
            $p1bCommand.CommandTimeout = 120
            # Table/key names come exclusively from the fixed dictionary above.
            # Ordered XML includes identity, timestamps, NULLs, and password hashes.
            # SHA-256 is computed on SQL Server; only the digest enters process memory.
            $p1bCommand.CommandText = @"
SELECT (SELECT COUNT_BIG(*) FROM dbo.[$p1bTable]),
CONVERT(varchar(64), HASHBYTES('SHA2_256', CONVERT(varbinary(max),
    (SELECT * FROM dbo.[$p1bTable] ORDER BY [$p1bKey]
     FOR XML RAW, ELEMENTS XSINIL, BINARY BASE64))), 2);
"@
            try {
                $p1bReader = $p1bCommand.ExecuteReader()
                try {
                    if (-not $p1bReader.Read() -or $p1bReader.IsDBNull(1)) { throw 'Unable to fingerprint table.' }
                    $p1bState[$p1bTable] = @($p1bReader.GetInt64(0), $p1bReader.GetString(1))
                }
                finally { $p1bReader.Dispose() }
            }
            finally { $p1bCommand.Dispose() }
        }
        return $p1bState
    }
    finally { $p1bConnection.Dispose() }
}

Push-Location $p1bRoot
try {
    $p1bTool = @('run','--project','tools/ManilaTMO.DatabaseSetup','--no-build','--')
    # Require existing complete accounts before rerunning provisioning; no new secrets needed.
    Invoke-Checked 'dotnet' ($p1bTool + @('verify',$DatabaseName))
    $p1bBefore = Get-DataState
    Invoke-Checked 'dotnet' ($p1bTool + @('import-psgc',$DatabaseName,'--execute'))
    foreach ($p1bScript in @('010_seed_license_types','020_seed_demonstration')) {
        Invoke-Checked 'sqlcmd' @('-S','.\SQLEXPRESS','-E','-C','-d','master','-l','5','-b',
            '-i',"database/p1-b/$p1bScript.sql",'-v',"DatabaseName=$DatabaseName",'AllowDatabaseChanges=ALLOW')
    }
    Invoke-Checked 'dotnet' ($p1bTool + @('provision',$DatabaseName,'--execute'))
    $p1bAfter = Get-DataState
    foreach ($p1bTable in $p1bKeys.Keys) {
        if ($p1bBefore[$p1bTable][0] -ne $p1bAfter[$p1bTable][0] -or
            $p1bBefore[$p1bTable][1] -cne $p1bAfter[$p1bTable][1]) {
            throw "Rerun changed $p1bTable. Stop and review; no automatic reset is attempted."
        }
        Write-Output "PASS unchanged: $p1bTable ($($p1bAfter[$p1bTable][0]) rows)"
    }
    Invoke-Checked 'sqlcmd' @('-S','.\SQLEXPRESS','-E','-C','-d','master','-l','5','-b',
        '-i','database/p1-b/030_verify.sql','-v',"DatabaseName=$DatabaseName")
    Invoke-Checked 'dotnet' ($p1bTool + @('verify',$DatabaseName))
    Write-Output "PASS: $DatabaseName rerun preserved all ten tables, including account hashes, identity values and timestamps."
}
finally { Pop-Location }

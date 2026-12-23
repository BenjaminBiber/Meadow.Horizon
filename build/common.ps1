$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest

function Wait-Until([string]$What, [int]$Seconds, [scriptblock]$Condition) {
    $deadline = (Get-Date).AddSeconds($Seconds)
    while ((Get-Date) -lt $deadline) {
        $result = & $Condition
        if ($result) { return $result }
        Start-Sleep -Milliseconds 500
    }
    throw "Nach $Seconds Sekunden noch nicht: $What"
}

function Get-Health([int]$Port = 5760) {
    try { Invoke-RestMethod "http://localhost:$Port/api/health" -TimeoutSec 5 } catch { $null }
}

function Get-StatusCode([string]$Url, [hashtable]$Headers = @{}) {
    (Invoke-WebRequest $Url -Headers $Headers -SkipHttpErrorCheck -TimeoutSec 60).StatusCode
}

function Save-Screenshot([string]$Path) {
    Add-Type -AssemblyName System.Windows.Forms, System.Drawing
    New-Item -ItemType Directory -Force (Split-Path $Path) | Out-Null
    $bounds = [System.Windows.Forms.Screen]::PrimaryScreen.Bounds
    $bitmap = [System.Drawing.Bitmap]::new($bounds.Width, $bounds.Height)
    $graphics = [System.Drawing.Graphics]::FromImage($bitmap)
    $graphics.CopyFromScreen($bounds.Location, [System.Drawing.Point]::Empty, $bounds.Size)
    $bitmap.Save((Join-Path (Get-Location) $Path))
    $graphics.Dispose(); $bitmap.Dispose()
}

function Show-Logs([string]$Data) {
    Get-ChildItem "$Data/logs" -ErrorAction SilentlyContinue | ForEach-Object { Write-Host "--- $_"; Get-Content $_ | Write-Host }
}

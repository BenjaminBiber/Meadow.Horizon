# Startet die fertige EXE wie ein Benutzer und prueft, was ohne Horizon-Datenbank pruefbar ist.
param([string]$Exe, [string]$Version, [string]$Screenshot)
. "$PSScriptRoot/common.ps1"

$data = Join-Path ([IO.Path]::GetTempPath()) "mh-$(New-Guid)"
$env:MEADOW_HORIZON_DATA = $data
$process = Start-Process $Exe -PassThru
try {
    $health = Wait-Until 'API antwortet' 60 { Get-Health }
    if ($health.version -ne $Version) { throw "Version $($health.version) statt $Version" }

    $settings = Get-Content "$data/settings.json" -Raw | ConvertFrom-Json
    $key = @{ 'X-Api-Key' = $settings.apiKey }
    $base = "http://localhost:$($settings.port)"

    if ((Get-StatusCode "$base/api/v1/animals") -ne 401) { throw 'Ohne Schluessel haette 401 kommen muessen.' }
    # Hier gibt es keine Horizon-Datenbank: das muss sauber gemeldet werden, nicht abstuerzen.
    $status = Invoke-RestMethod "$base/api/v1/status" -Headers $key -TimeoutSec 60
    if ($status.databaseReachable -or -not $status.error) { throw "Unerwarteter Status: $($status | ConvertTo-Json)" }
    Write-Host "Meldung ohne Datenbank: $($status.error)"
    if ((Get-StatusCode "$base/api/v1/animals" $key) -ne 503) { throw 'Ohne Datenbank haette 503 kommen muessen.' }

    $lan = Get-NetTCPConnection -State Listen -LocalPort $settings.port | Where-Object LocalAddress -NotIn '127.0.0.1', '::1'
    if ($lan) { throw "Lauscht ohne Freigabe im Netz: $($lan.LocalAddress)" }

    $run = (Get-ItemProperty 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Run').'Meadow.Horizon'
    if ($run -notlike '*Meadow.Horizon.exe" --tray') { throw "Autostart fehlt: $run" }

    $window = Wait-Until 'Fenster ist offen' 20 { $process.Refresh(); $process.MainWindowTitle }
    if ($window -ne 'Meadow.Horizon') { throw "Unerwartetes Fenster: $window" }
    Save-Screenshot $Screenshot
    Add-Type -AssemblyName UIAutomationClient, UIAutomationTypes
    $root = [System.Windows.Automation.AutomationElement]::FromHandle($process.MainWindowHandle)
    $tab = $root.FindFirst('Descendants', [System.Windows.Automation.PropertyCondition]::new(
        [System.Windows.Automation.AutomationElement]::NameProperty, 'Einstellungen'))
    $tab.GetCurrentPattern([System.Windows.Automation.SelectionItemPattern]::Pattern).Select()
    $save = Wait-Until 'Knopf Speichern ist da' 10 {
        $root.FindFirst('Descendants', [System.Windows.Automation.PropertyCondition]::new(
            [System.Windows.Automation.AutomationElement]::NameProperty, 'Speichern'))
    }
    Save-Screenshot ($Screenshot -replace '\.png$', '-einstellungen.png')
    # Das Fenster muss auf einen kleinen Bildschirm passen.
    if ($save.Current.IsOffscreen) { throw 'Speichern liegt ausserhalb des Fensters.' }
    $height = $root.Current.BoundingRectangle.Height
    if ($height -gt 700) { throw "Das Fenster ist $height Pixel hoch." }

    # Ein zweiter Start darf keine zweite Instanz ergeben.
    $second = Start-Process $Exe -PassThru
    if (-not $second.WaitForExit(30000)) { throw 'Die zweite Instanz laeuft weiter.' }
    if ($process.HasExited) { throw 'Die erste Instanz ist weg.' }
    Write-Host 'Alles in Ordnung.'
}
finally {
    Show-Logs $data
    if (-not $process.HasExited) { $process.Kill() }
}

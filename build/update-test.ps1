# Laesst eine aeltere EXE sich ueber den Knopf im Fenster auf das neueste Release aktualisieren.
param([string]$Exe, [string]$Version, [string]$Screenshot)
. "$PSScriptRoot/common.ps1"
Add-Type -AssemblyName UIAutomationClient, UIAutomationTypes

$data = Join-Path ([IO.Path]::GetTempPath()) "mh-$(New-Guid)"
$env:MEADOW_HORIZON_DATA = $data
$process = Start-Process $Exe -PassThru
try {
    $health = Wait-Until 'alte Version antwortet' 60 { Get-Health }
    Write-Host "Laeuft mit Version $($health.version)"
    $key = (Get-Content "$data/settings.json" -Raw | ConvertFrom-Json).apiKey

    $byName = [System.Windows.Automation.PropertyCondition]::new(
        [System.Windows.Automation.AutomationElement]::NameProperty, "Update auf $Version installieren")
    $byProcess = [System.Windows.Automation.PropertyCondition]::new(
        [System.Windows.Automation.AutomationElement]::ProcessIdProperty, $process.Id)
    $button = Wait-Until 'Update wird angeboten' 120 {
        $window = [System.Windows.Automation.AutomationElement]::RootElement.FindFirst('Children', $byProcess)
        if ($window) { $window.FindFirst('Descendants', $byName) }
    }
    Save-Screenshot $Screenshot
    $button.GetCurrentPattern([System.Windows.Automation.InvokePattern]::Pattern).Invoke()

    Wait-Until "Version $Version antwortet" 240 { (Get-Health)?.version -eq $Version } | Out-Null
    if (-not $process.WaitForExit(60000)) { throw 'Die alte Version laeuft weiter.' }
    if ((Get-Item $Exe).VersionInfo.ProductVersion -ne $Version) { throw 'Die EXE wurde nicht ausgetauscht.' }
    if ((Get-Content "$data/settings.json" -Raw | ConvertFrom-Json).apiKey -ne $key) { throw 'Der Schluessel hat sich geaendert.' }
    Write-Host "Aktualisiert auf $Version."
}
finally {
    Show-Logs $data
    Get-Process 'Meadow.Horizon' -ErrorAction SilentlyContinue | Stop-Process -Force
}

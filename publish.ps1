param(
    [string]$OutDir = "$PSScriptRoot\publish",
    [switch]$SelfContained
)

$ErrorActionPreference = "Stop"

if (Test-Path $OutDir) {
    Remove-Item $OutDir -Recurse -Force
}

$extraArgs = @()
if ($SelfContained) {
    $extraArgs += "-p:SelfContained=true"
    $extraArgs += "-p:IncludeNativeLibrariesForSelfExtract=true"
    $extraArgs += "-p:EnableCompressionInSingleFile=true"
}

Write-Host "Publishing PingaWin.exe..." -ForegroundColor Cyan
dotnet publish "$PSScriptRoot\Pinga.Gui\Pinga.Gui.csproj" -c Release -o $OutDir -v minimal @extraArgs

Write-Host "Publishing pinga.exe..." -ForegroundColor Cyan
dotnet publish "$PSScriptRoot\Pinga.Cli\Pinga.Cli.csproj" -c Release -o $OutDir -v minimal @extraArgs

Write-Host "`nPublished to ${OutDir}:" -ForegroundColor Green
Get-ChildItem $OutDir | Select-Object Name, @{Name="SizeKB";Expression={[math]::Round($_.Length / 1KB, 1)}} | Format-Table -AutoSize


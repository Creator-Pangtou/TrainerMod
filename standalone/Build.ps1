#requires -Version 7.0
param(
    [Parameter(Mandatory)][string]$GameData,
    [Parameter(Mandatory)][string]$BaseLibDir,
    [Parameter(Mandatory)][string]$Godot
)
$ErrorActionPreference = 'Stop'
$GameData = (Resolve-Path $GameData).Path
$BaseLibDir = (Resolve-Path $BaseLibDir).Path
$Godot = (Resolve-Path $Godot).Path
foreach ($file in "$GameData/sts2.dll","$GameData/GodotSharp.dll","$GameData/0Harmony.dll","$BaseLibDir/BaseLib.dll") {
    if (!(Test-Path -LiteralPath $file)) { throw "Missing $file" }
}
$out = "$PSScriptRoot/../dist/TrainerMod"
dotnet build "$PSScriptRoot/TrainerMod.csproj" -c Release "-p:GameData=$GameData" "-p:BaseLibDir=$BaseLibDir" -clp:ErrorsOnly
if ($LASTEXITCODE) { throw 'Build failed' }
New-Item -ItemType Directory -Force -Path $out | Out-Null
$out = (Resolve-Path $out).Path
$pck = "$out/TrainerMod.pck"
& $Godot --headless --path "$PSScriptRoot/game" --import
if ($LASTEXITCODE) { throw 'Import failed' }
& $Godot --headless --path "$PSScriptRoot/game" --script res://pack.gd -- $pck
if ($LASTEXITCODE) { throw 'Pack failed' }
$cards = @(Get-ChildItem "$PSScriptRoot/game/TrainerMod/images/card_portraits/trainer" -File -Filter "*.png" | Select-Object -ExpandProperty Name)
& $Godot --headless --path "$PSScriptRoot/probe" --script res://verify.gd -- $pck @cards
if ($LASTEXITCODE) { throw 'Resource validation failed' }
Copy-Item "$PSScriptRoot/bin/Release/net9.0/TrainerMod.dll","$PSScriptRoot/bin/Release/net9.0/TrainerMod.pdb","$PSScriptRoot/mod.json" -Destination $out -Force
Copy-Item "$PSScriptRoot/game/TrainerMod/sounds/credits.txt" -Destination "$out/SOUND-CREDITS.txt" -Force
Write-Output $out

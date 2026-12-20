#requires -Version 7.0
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot
$main = Join-Path $root 'StS2Mod-beta'
$stage = Join-Path $root 'builds/trainer-test'
$source = Join-Path $main 'StS2Mod/localization'
# Build a temporary view of the tables as merged by TrainerLocInjector.
$strings = Get-Content "$PSScriptRoot/TrainerModCode/Localization/TrainerStrings.cs" -Raw
$ns = "Preview" + [guid]::NewGuid().ToString('N')
$type = Add-Type -TypeDefinition $strings.Replace('namespace TrainerMod.Localization;', "namespace $ns;") -CompilerOptions '/nullable:enable' -PassThru
$fields = @{cards='Cards'; powers='Powers'; characters='Characters'; monsters='Monsters'; relics='Relics'; card_keywords='Keywords'; ancients='Ancients'}
foreach ($lang in 'eng','zhs') {
    $dest = "$stage/localization/$lang"
    New-Item -ItemType Directory -Force -Path $dest | Out-Null
    Copy-Item "$source/$lang/*.json" $dest -Force
    foreach ($table in $fields.Keys) {
        $path = "$dest/$table.json"
        $merged = @{}
        if (Test-Path "$source/$lang/$table.json") {
            $merged = Get-Content $path -Raw | ConvertFrom-Json -AsHashtable
        }
        $field = $fields[$table] + $lang
        $entries = $type::$field
        if (!$entries.Count) { throw "Empty $field" }
        foreach ($key in $entries.Keys) {
            if ($merged.Contains($key)) { throw "Duplicate $table key $key" }
            $merged[$key] = $entries[$key]
        }
        ConvertTo-Json $merged -Depth 30 | Set-Content $path
    }
}
dotnet build "$main/StS2Mod.csproj" --no-restore "-p:CustomAfterMicrosoftCommonTargets=$PSScriptRoot/TrainerIntegration.targets" "-p:TrainerStage=$stage" "-p:ModsPath=$stage/" "-p:OutputPath=$stage/bin/" -p:IsInnerGodotExport=true -p:GodotPath= -clp:ErrorsOnly "-flp:logfile=$stage/build.log;verbosity=normal"
if ($LASTEXITCODE) { throw 'Trainer integration build failed' }

# Inspect metadata without loading the game or running its module initializer.
$stream = [IO.File]::OpenRead("$stage/StS2ModBeta/StS2ModBeta.dll")
try {
    $pe = [Reflection.PortableExecutable.PEReader]::new($stream)
    $metadata = [Reflection.Metadata.PEReaderExtensions]::GetMetadataReader($pe)
    $names = foreach ($handle in $metadata.TypeDefinitions) {
        $def = $metadata.GetTypeDefinition($handle)
        $metadata.GetString($def.Namespace) + '.' + $metadata.GetString($def.Name)
    }
    foreach ($name in 'StS2Mod.StS2ModCode.MainFile','TrainerMod.Content.Trainer','TrainerMod.Content.Cards.TrainerCommandCard','TrainerMod.Patches.BeastBlockTransferPatch') {
        if ($name -notin $names) { throw "Missing $name" }
    }
    foreach ($removed in 'TrainerMod.Content.Cards.Train','TrainerMod.Patches.TrainedCommandPatch','TrainerMod.Systems.BeastExecution') {
        if ($removed -in $names) { throw "Removed type included in build: $removed" }
    }
    if ('TrainerMod.ModEntry' -in $names -or 'TrainerMod.PatchBootstrap' -in $names) {
        throw 'Standalone bootstrap included in main mod'
    }
} finally {
    if ($pe) { $pe.Dispose() }
    $stream.Dispose()
}

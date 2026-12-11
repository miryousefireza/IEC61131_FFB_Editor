[CmdletBinding()]
param(
    [string]$CatalogPath,
    [string]$BuilderPath,
    [string]$LegacyProjectPath,
    [string]$TestProjectPath,
    [string]$TestProgramPath
)

$ErrorActionPreference = "Stop"
$scriptDirectory = Split-Path -Parent $PSCommandPath
if ([string]::IsNullOrWhiteSpace($CatalogPath)) { $CatalogPath = Join-Path $scriptDirectory '..\Main\Migrate\NativeToolbarCommandCatalog.cs' }
if ([string]::IsNullOrWhiteSpace($BuilderPath)) { $BuilderPath = Join-Path $scriptDirectory '..\Main\Migrate\NativeToolbarBuilder.cs' }
if ([string]::IsNullOrWhiteSpace($LegacyProjectPath)) { $LegacyProjectPath = Join-Path $scriptDirectory '..\PCE_1.csproj' }
if ([string]::IsNullOrWhiteSpace($TestProjectPath)) { $TestProjectPath = Join-Path $scriptDirectory '..\PCE.Modern.Tests\PCE.Modern.Tests.csproj' }
if ([string]::IsNullOrWhiteSpace($TestProgramPath)) { $TestProgramPath = Join-Path $scriptDirectory '..\PCE.Modern.Tests\Program.cs' }
foreach ($path in @($CatalogPath, $BuilderPath, $LegacyProjectPath, $TestProjectPath, $TestProgramPath)) {
    if (-not (Test-Path -LiteralPath $path -PathType Leaf)) { throw "Required native toolbar source was not found: $path" }
}

$catalog = Get-Content -LiteralPath $CatalogPath -Raw
$builder = Get-Content -LiteralPath $BuilderPath -Raw
$legacyProject = Get-Content -LiteralPath $LegacyProjectPath -Raw
$testProject = Get-Content -LiteralPath $TestProjectPath -Raw
$tests = Get-Content -LiteralPath $TestProgramPath -Raw
function Assert-Pattern {
    param([string]$Source, [string]$Pattern, [string]$Message)
    if (-not [regex]::IsMatch($Source, $Pattern)) { throw $Message }
}
$expected = @(
    @{ Key = "barZoom"; Items = @("biZoomin", "biZoomout") },
    @{ Key = "barFile"; Items = @("biNewProject", "biOpen", "biSaveProject") },
    @{ Key = "barBuild"; Items = @("biCheckPage", "biBuildProject", "biRebuildProject") },
    @{ Key = "barEdit"; Items = @("biCut", "biCopy", "biPaste", "biDelete", "biFind", "biUndo", "biRedo") },
    @{ Key = "barViewToolboxes"; Items = @("biViewToolbox", "biViewPropertyGrid", "biViewProjectExplorer", "biViewOutput", "biViewErrorlist") },
    @{ Key = "barHelp"; Items = @("biHelp") },
    @{ Key = "tbSelect"; Items = @("biSelectPointer", "biSelectArea") }
)
$catalogEntries = [regex]::Matches($catalog, 'new\s+NativeToolbarDefinition\(')
if ($catalogEntries.Count -ne 7) { throw "Expected seven native toolbar definitions, found $($catalogEntries.Count)." }
foreach ($toolbar in $expected) {
    $itemsPattern = ($toolbar.Items | ForEach-Object { '"' + [regex]::Escape($_) + '"' }) -join '\s*,\s*'
    $definitionPattern = 'new\s+NativeToolbarDefinition\("' + [regex]::Escape($toolbar.Key) + '",\s*"[^"]+",\s*new\[\]\s*\{\s*' + $itemsPattern + '\s*\}\s*\)'
    Assert-Pattern $catalog $definitionPattern "Native toolbar item order changed for $($toolbar.Key)."
}
Assert-Pattern $builder 'ToolStripDropDownButton' "The Open toolbar dropdown must be represented by a native ToolStripDropDownButton."
Assert-Pattern $builder 'CreateMenuCommand\("biOpenLocalProject"' "The Open toolbar dropdown must preserve the Local Project command."
Assert-Pattern $builder 'button\.Click\s*\+=\s*handler' "Native toolbar buttons must invoke the existing MainFormNew handlers."
Assert-Pattern $builder 'item\.Click\s*\+=\s*handler' "Native toolbar dropdown items must invoke the existing MainFormNew handlers."
Assert-Pattern $legacyProject 'Main\\Migrate\\NativeToolbarCommandCatalog\.cs' "The native toolbar catalog must be compiled by the Legacy PCE project."
Assert-Pattern $legacyProject 'Main\\Migrate\\NativeToolbarBuilder\.cs' "The native toolbar builder must be compiled by the Legacy PCE project."
Assert-Pattern $testProject 'NativeToolbarCommandCatalog\.cs' "The native toolbar catalog must be linked into the regression harness."
Assert-Pattern $testProject 'NativeToolbarBuilder\.cs' "The native toolbar builder must be linked into the regression harness."
Assert-Pattern $tests 'TestNativeToolbarCommandCatalog' "The regression harness is missing the native toolbar catalog test."
Assert-Pattern $tests 'TestNativeToolbarBuilder' "The regression harness is missing the native toolbar builder test."
Write-Host "Native toolbar catalog order and builder source contract passed. Runtime behavior still requires the Windows .NET Framework test harness."

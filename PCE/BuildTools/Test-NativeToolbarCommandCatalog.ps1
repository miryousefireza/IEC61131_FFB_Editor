[CmdletBinding()]
param(
    [string]$DesignerPath = (Join-Path $PSScriptRoot "..\Main\Migrate\MainFormNew.Designer.cs"),
    [string]$CatalogPath = (Join-Path $PSScriptRoot "..\Main\Migrate\NativeToolbarCommandCatalog.cs"),
    [string]$BuilderPath = (Join-Path $PSScriptRoot "..\Main\Migrate\NativeToolbarBuilder.cs"),
    [string]$LegacyProjectPath = (Join-Path $PSScriptRoot "..\PCE_1.csproj"),
    [string]$TestProjectPath = (Join-Path $PSScriptRoot "..\PCE.Modern.Tests\PCE.Modern.Tests.csproj"),
    [string]$TestProgramPath = (Join-Path $PSScriptRoot "..\PCE.Modern.Tests\Program.cs")
)

$ErrorActionPreference = "Stop"
foreach ($path in @($DesignerPath, $CatalogPath, $BuilderPath, $LegacyProjectPath, $TestProjectPath, $TestProgramPath)) {
    if (-not (Test-Path -LiteralPath $path -PathType Leaf)) { throw "Required native toolbar source was not found: $path" }
}

$designer = Get-Content -LiteralPath $DesignerPath -Raw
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

foreach ($toolbar in $expected) {
    $itemsPattern = ($toolbar.Items | ForEach-Object { "this\.$_" }) -join "\s*,\s*"
    Assert-Pattern $designer ("this\." + [regex]::Escape($toolbar.Key) + "\.Items\.AddRange\([\s\S]*?" + $itemsPattern + "\s*\}\);") "Legacy toolbar item order changed for $($toolbar.Key)."
    Assert-Pattern $catalog ("new\s+NativeToolbarDefinition\(""" + [regex]::Escape($toolbar.Key) + """") "Native toolbar catalog is missing $($toolbar.Key)."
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

Write-Host "Native toolbar catalog and builder source contract passed. Runtime behavior still requires the Windows .NET Framework test harness."

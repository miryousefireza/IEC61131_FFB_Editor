[CmdletBinding()]
param(
    [string]$MainFormPath,
    [string]$DesignerPath
)

$ErrorActionPreference = "Stop"
$scriptDirectory = Split-Path -Parent $PSCommandPath
if ([string]::IsNullOrWhiteSpace($MainFormPath)) { $MainFormPath = Join-Path $scriptDirectory '..\Main\Migrate\MainFormNew.cs' }
if ([string]::IsNullOrWhiteSpace($DesignerPath)) { $DesignerPath = Join-Path $scriptDirectory '..\Main\Migrate\MainFormNew.Designer.cs' }
foreach ($path in @($MainFormPath, $DesignerPath)) {
    if (-not (Test-Path -LiteralPath $path -PathType Leaf)) { throw "Required native shell source was not found: $path" }
}

$mainForm = Get-Content -LiteralPath $MainFormPath -Raw
$designer = Get-Content -LiteralPath $DesignerPath -Raw
function Assert-Pattern {
    param([string]$Source, [string]$Pattern, [string]$Message)
    if (-not [regex]::IsMatch($Source, $Pattern)) { throw $Message }
}

Assert-Pattern $mainForm 'NativeToolbarBuilder\.Build\([\s\S]*?out\s+nativeToolbarItems[\s\S]*?imageListHelp\s*\)' "MainFormNew must build native toolbars from the existing six ImageLists."
Assert-Pattern $mainForm 'nativeToolbarPanel\s*=\s*new\s+ToolStripPanel\s*\{[\s\S]*?Dock\s*=\s*DockStyle\.Top' "The native toolbar panel must retain the top docking position."
Assert-Pattern $mainForm 'nativeToolbarPanel\.Join\(unifiedToolbar\)' "The merged native toolbar must be joined to the native ToolStripPanel."
Assert-Pattern $mainForm 'foreach\s*\(var\s+sourceStrip\s+in\s+nativeToolStrips\)[\s\S]*?sourceStrip\.Dispose\(\)' "The original command groups must be merged into the unified toolbar and disposed after transfer."
Assert-Pattern $mainForm 'MainMenuStrip\s*=\s*nativeMainMenuStrip\s*;[\s\S]*?Controls\.Add\(nativeToolbarPanel\)\s*;[\s\S]*?Controls\.Add\(nativeMainMenuStrip\)\s*;[\s\S]*?nativeMainMenuStrip\.BringToFront\(\)' "The native MenuStrip must be placed above the native toolbar panel."
Assert-Pattern $mainForm 'nativeMainMenuItems\.TryGetValue\(key,\s*out\s+menuItem\)[\s\S]*?menuItem\.Enabled\s*=\s*enabled[\s\S]*?nativeToolbarItems\.TryGetValue\(key,\s*out\s+toolbarItem\)[\s\S]*?toolbarItem\.Enabled\s*=\s*enabled' "MainManager enabled-state callbacks must update both native menu and toolbar items."
Assert-Pattern $mainForm 'nativeMainMenuItems\.TryGetValue\(key,\s*out\s+menuItem\)[\s\S]*?menuItem\.Visible\s*=\s*visible[\s\S]*?nativeToolbarItems\.TryGetValue\(key,\s*out\s+toolbarItem\)[\s\S]*?toolbarItem\.Visible\s*=\s*visible' "Visibility callbacks must update both native menu and toolbar items."
Assert-Pattern $mainForm 'MainManager\.Instance\.SetSaveEnabled\s*=\s*enabled\s*=>' "The legacy Save enabled-state callback must remain connected."
Assert-Pattern $mainForm 'MainManager\.Instance\.SetOpenLocalProjectEnabled\s*=\s*enabled\s*=>' "The legacy Open Local Project enabled-state callback must remain connected."
Assert-Pattern $mainForm 'MainManager\.SetBuildProjectEnabled\s*=\s*enabled\s*=>' "The legacy Build Project enabled-state callback must remain connected."
Assert-Pattern $mainForm 'SetNativeDocumentHost\(new\s+NativeDocumentHost\(MainManager\.DesktopManager\.DocumentLayout\)\)' "The production MDI host must use the native document-group host and shared layout model."
Assert-Pattern $mainForm 'void\s+IMdiWindowLayoutHost\.HostMdiChild\(Form\s+child\)[\s\S]*?nativeDocumentHost\.AddDocument\(child\)' "New MDI children must be routed into the native document host."

$runtimeWithoutComments = [regex]::Replace($mainForm, '/\*.*?\*/|//[^\r\n]*', '', [System.Text.RegularExpressions.RegexOptions]::Singleline)
$designerWithoutComments = [regex]::Replace($designer, '/\*.*?\*/|//[^\r\n]*', '', [System.Text.RegularExpressions.RegexOptions]::Singleline)
if ($runtimeWithoutComments -match '(?i)Syncfusion\.|\b(?:BarItem|ParentBarItem|MainFrameBarManager|TabbedMDIManager|DockingManager)\b') {
    throw "MainFormNew runtime code must remain independent of Syncfusion shell types."
}
if ($designerWithoutComments -match '(?i)Syncfusion\.|\b(?:BarItem|ParentBarItem|MainFrameBarManager|TabbedMDIManager|DockingManager)\b') {
    throw "MainFormNew Designer must remain independent of Syncfusion shell types."
}

Write-Host "Native toolbar, menu state, and native document-host integration source contract passed. Runtime layout and command behavior still require Windows validation."

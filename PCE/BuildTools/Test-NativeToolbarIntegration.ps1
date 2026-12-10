[CmdletBinding()]
param(
    [string]$MainFormPath = (Join-Path $PSScriptRoot "..\Main\Migrate\MainFormNew.cs")
)

$ErrorActionPreference = "Stop"
if (-not (Test-Path -LiteralPath $MainFormPath -PathType Leaf)) {
    throw "MainFormNew source was not found: $MainFormPath"
}

$mainForm = Get-Content -LiteralPath $MainFormPath -Raw
function Assert-Pattern {
    param([string]$Pattern, [string]$Message)
    if (-not [regex]::IsMatch($mainForm, $Pattern)) { throw $Message }
}

Assert-Pattern 'NativeToolbarBuilder\.Build\([\s\S]*?out\s+nativeToolbarItems[\s\S]*?imageListHelp\s*\)' "MainFormNew must build native toolbars from the existing six ImageLists."
Assert-Pattern 'nativeToolbarPanel\s*=\s*new\s+ToolStripPanel' "MainFormNew must host native ToolStrips in a standard WinForms ToolStripPanel."
Assert-Pattern 'nativeToolbarPanel\.Join\(toolStrip\)' "Every native toolbar must be joined to the native ToolStripPanel."
Assert-Pattern 'nativeToolbarPanel\.Dock\s*=\s*DockStyle\.Top' "The native toolbar panel must retain the top docking position."
Assert-Pattern 'Controls\.Add\(nativeToolbarPanel\);\s*Controls\.Add\(nativeMainMenuStrip\);\s*nativeMainMenuStrip\.BringToFront\(\)' "The native MenuStrip must be placed above the native toolbar panel."

foreach ($bar in @("bar1", "barZoom", "barFile", "barBuild", "barEdit", "barViewToolboxes", "barHelp", "tbSelect")) {
    Assert-Pattern ([regex]::Escape($bar) + '\.BarStyle\s*&=\s*hiddenStyle') "Legacy XPMenus bar $bar must be hidden after native controls are installed."
}
Assert-Pattern 'private\s+void\s+HideLegacyXpmenuBars\(\)' "Legacy XPMenus bars must be hidden through one explicit migration boundary."
Assert-Pattern 'nativeMainMenuItems\.TryGetValue\(key,\s*out\s+menuItem\)[\s\S]*?menuItem\.Enabled\s*=\s*enabled[\s\S]*?nativeToolbarItems\.TryGetValue\(key,\s*out\s+toolbarItem\)[\s\S]*?toolbarItem\.Enabled\s*=\s*enabled' "MainManager enabled-state callbacks must update both native menu and toolbar items."
Assert-Pattern 'nativeMainMenuItems\.TryGetValue\(key,\s*out\s+menuItem\)[\s\S]*?menuItem\.Visible\s*=\s*visible[\s\S]*?nativeToolbarItems\.TryGetValue\(key,\s*out\s+toolbarItem\)[\s\S]*?toolbarItem\.Visible\s*=\s*visible' "Visibility callbacks must update both native menu and toolbar items."
Assert-Pattern 'MainManager\.Instance\.SetSaveEnabled\s*=\s*enabled\s*=>' "The legacy Save enabled-state callback must remain connected."
Assert-Pattern 'MainManager\.Instance\.SetOpenLocalProjectEnabled\s*=\s*enabled\s*=>' "The legacy Open Local Project enabled-state callback must remain connected."
Assert-Pattern 'MainManager\.SetBuildProjectEnabled\s*=\s*enabled\s*=>' "The legacy Build Project enabled-state callback must remain connected."
Assert-Pattern 'tabbedMDIManager\.AttachToMdiContainer\(this\)' "The production MDI host must remain unchanged until its lifecycle tests pass."

Write-Host "Native toolbar MainFormNew integration source contract passed. Runtime layout and command-state behavior still require Windows validation."

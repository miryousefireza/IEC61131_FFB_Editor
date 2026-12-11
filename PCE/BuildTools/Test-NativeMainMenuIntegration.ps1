[CmdletBinding()]
param(
    [string]$RepositoryRoot = (Resolve-Path (Join-Path $PSScriptRoot "..\..")).Path
)

$ErrorActionPreference = 'Stop'
$mainPath = Join-Path $RepositoryRoot 'PCE\Main\Migrate\MainFormNew.cs'
$catalogPath = Join-Path $RepositoryRoot 'PCE\Main\Migrate\NativeMainMenuCommandCatalog.cs'
$builderPath = Join-Path $RepositoryRoot 'PCE\Main\Migrate\NativeMainMenuBuilder.cs'
$designerPath = Join-Path $RepositoryRoot 'PCE\Main\Migrate\MainFormNew.Designer.cs'

foreach ($path in @($mainPath, $catalogPath, $builderPath, $designerPath)) {
    if (-not (Test-Path -LiteralPath $path -PathType Leaf)) {
        throw "Required native menu integration source was not found: $path"
    }
}

$main = Get-Content -LiteralPath $mainPath -Raw
$catalog = Get-Content -LiteralPath $catalogPath -Raw
$builder = Get-Content -LiteralPath $builderPath -Raw
$designer = Get-Content -LiteralPath $designerPath -Raw
$violations = New-Object System.Collections.Generic.List[string]

$requiredMainPatterns = @(
    'NativeMainMenuBuilder\.Build\(',
    'MainMenuStrip\s*=\s*nativeMainMenuStrip\s*;',
    'Controls\.Add\(nativeMainMenuStrip\)\s*;',
    'SetNativeDocumentHost\(new\s+NativeDocumentHost\(MainManager\.DesktopManager\.DocumentLayout\)\)',
    'bool\s+IMdiWindowLayoutHost\.IsNativeDocumentHostActive[\s\S]*?return\s+nativeDocumentHost\s*!=\s*null',
    'ResolveNativeMenuHandler\(string handlerName\)',
    'nativeMainMenuItems\["pbiWindow"\]'
)

foreach ($pattern in $requiredMainPatterns) {
    if (-not [regex]::IsMatch($main, $pattern)) {
        $violations.Add("MainFormNew is missing required native menu integration contract: $pattern")
    }
}

if (-not [regex]::IsMatch($builder, 'new\s+MenuStrip')) {
    $violations.Add('The native menu builder does not create a standard WinForms MenuStrip.')
}
if (-not [regex]::IsMatch($builder, 'new\s+ToolStripMenuItem')) {
    $violations.Add('The native menu builder does not create standard WinForms ToolStripMenuItem controls.')
}
if ($designer -match 'Syncfusion\.Windows\.Forms\.Tools\.XPMenus\.Bar\s+\w+\s*;' -or $designer -match 'new\s+Syncfusion\.Windows\.Forms\.Tools\.XPMenus\.Bar\s*\(') {
    $violations.Add('The legacy XPMenus Bar controls must not be constructed by MainFormNew Designer.')
}
if ($designer -match 'Syncfusion\.Windows\.Forms\.Tools\.XPMenus\.(BarItem|ParentBarItem)\s+\w+\s*;' -or $designer -match 'new\s+Syncfusion\.Windows\.Forms\.Tools\.XPMenus\.(BarItem|ParentBarItem)\s*\(') {
    $violations.Add('The legacy XPMenus menu items must not be constructed by MainFormNew Designer.')
}
if ($designer -match 'Syncfusion\.Windows\.Forms\.Tools\.XPMenus\.') {
    $violations.Add('MainFormNew Designer must not retain any XPMenus components.')
}
if ($designer -match 'Syncfusion\.') {
    $violations.Add('MainFormNew Designer must not retain any Syncfusion type after the MDI manager moved to its adapter.')
}
if (-not [regex]::IsMatch($main, 'SetNativeCommandEnabled\("biSaveProject",\s*enabled\)')) {
    $violations.Add('The Save enabled-state callback is not routed to the native menu.')
}
if (-not [regex]::IsMatch($main, 'SetNativeCommandVisible\("biCancelLoadProject",\s*visible\)')) {
    $violations.Add('The Cancel Load visibility callback is not routed to the native menu.')
}
if (-not [regex]::IsMatch($main, 'SetNativeCommandEnabled\("biPrint",\s*false\)')) {
    $violations.Add('The legacy disabled Print state is not preserved on the native menu.')
}
if (-not [regex]::IsMatch($main, 'documentItem\.Click\s*\+=\s*\(sender,\s*args\)\s*=>')) {
    $violations.Add('The native Window menu does not provide document activation handlers.')
}
if (-not [regex]::IsMatch($main, 'nativeWindowMenu\.DropDownItems\.Add\(documentItem\)')) {
    $violations.Add('The native Window menu does not rebuild its dynamic MDI document list.')
}

$handlerPattern = 'new\s+NativeMainMenuCommandDefinition\("[^"]+",\s*"[^"]+",\s*"[^"]*",\s*"(?<handler>[^"]+)"'
$handlers = [regex]::Matches($catalog, $handlerPattern)
if ($handlers.Count -ne 47) {
    $violations.Add("Expected 47 catalogued click handlers, found $($handlers.Count).")
}
foreach ($match in $handlers) {
    $handler = [regex]::Escape($match.Groups['handler'].Value)
    if (-not [regex]::IsMatch($main, 'private\s+void\s+' + $handler + '\s*\(')) {
        $violations.Add("MainFormNew does not define catalogued handler '$($match.Groups['handler'].Value)'.")
    }
}

if ($violations.Count -gt 0) {
    Write-Host 'Native MainFormNew menu integration validation failed:' -ForegroundColor Red
    $violations | ForEach-Object { Write-Host ("  - " + $_) -ForegroundColor Red }
    exit 1
}

Write-Host 'PASS: MainFormNew hosts the native MenuStrip, routes all 47 legacy handlers, preserves key state callbacks, and rebuilds the MDI Window list.' -ForegroundColor Green
Write-Host 'PASS: the production document-tab host is NativeDocumentHost; no Syncfusion MDI manager is required by MainFormNew.' -ForegroundColor Green

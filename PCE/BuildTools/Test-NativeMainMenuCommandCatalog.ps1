[CmdletBinding()]
param(
    [string]$RepositoryRoot = (Resolve-Path (Join-Path $PSScriptRoot "..\\..")).Path
)

$ErrorActionPreference = 'Stop'
$designerPath = Join-Path $RepositoryRoot 'PCE\\Main\\Migrate\\MainFormNew.Designer.cs'
$mainPath = Join-Path $RepositoryRoot 'PCE\\Main\\Migrate\\MainFormNew.cs'
$catalogPath = Join-Path $RepositoryRoot 'PCE\\Main\\Migrate\\NativeMainMenuCommandCatalog.cs'
$builderPath = Join-Path $RepositoryRoot 'PCE\\Main\\Migrate\\NativeMainMenuBuilder.cs'

foreach ($path in @($designerPath, $mainPath, $catalogPath, $builderPath)) {
    if (-not (Test-Path -LiteralPath $path -PathType Leaf)) {
        throw "Required native menu migration source was not found: $path"
    }
}

$designer = Get-Content -LiteralPath $designerPath -Raw
$main = Get-Content -LiteralPath $mainPath -Raw
$catalog = Get-Content -LiteralPath $catalogPath -Raw
$builder = Get-Content -LiteralPath $builderPath -Raw
$violations = New-Object System.Collections.Generic.List[string]

# MainFormNew.Designer intentionally no longer owns legacy menu Click events.
# NativeMainMenuBuilder wires the 47 command handlers from the catalog at runtime.
if ($designer -match 'Syncfusion\\.Windows\\.Forms\\.Tools\\.XPMenus\\.|Syncfusion\\.') {
    $violations.Add('MainFormNew Designer must not retain Syncfusion/XPMenus components.')
}
$designerClickPattern = 'this\\.(?<key>bi[A-Za-z0-9_]+)\\.Click\\s*\\+=\\s*new\\s+System\\.EventHandler'
$designerClickBindings = [regex]::Matches($designer, $designerClickPattern)
if ($designerClickBindings.Count -gt 0) {
    $violations.Add('Legacy menu command Click bindings must be owned by NativeMainMenuBuilder, not the Designer.')
}

$catalogPattern = 'new\\s+NativeMainMenuCommandDefinition\\("(?<key>[^"]+)",\\s*"(?<group>[^"]+)",\\s*"(?<text>[^"]*)",\\s*"(?<handler>[^"]+)",\\s*(?<visible>true|false)\\s*\\)'
$catalogMatches = [regex]::Matches($catalog, $catalogPattern)
$catalogBindings = @{}
$expectedGroups = [ordered]@{
    File = 9
    Edit = 13
    View = 11
    Build = 3
    Tools = 2
    Window = 5
    Help = 4
}
$actualGroups = @{}

foreach ($match in $catalogMatches) {
    $key = $match.Groups['key'].Value
    $group = $match.Groups['group'].Value
    $text = $match.Groups['text'].Value
    $handler = $match.Groups['handler'].Value

    if ($catalogBindings.ContainsKey($key)) {
        $violations.Add("Native catalog command '$key' is duplicated.")
        continue
    }
    $catalogBindings[$key] = $handler

    if (-not $expectedGroups.Contains($group)) {
        $violations.Add("Native catalog command '$key' uses unknown menu group '$group'.")
    }
    if ([string]::IsNullOrWhiteSpace($text)) {
        $violations.Add("Native catalog command '$key' has no caption.")
    }
    if ([string]::IsNullOrWhiteSpace($handler)) {
        $violations.Add("Native catalog command '$key' has no handler.")
    }

    if (-not $actualGroups.ContainsKey($group)) { $actualGroups[$group] = 0 }
    $actualGroups[$group]++

    $handlerPattern = '(?m)private\\s+void\\s+' + [regex]::Escape($handler) + '\\s*\\('
    if (-not [regex]::IsMatch($main, $handlerPattern)) {
        $violations.Add("MainFormNew does not define catalogued handler '$handler' for '$key'.")
    }
}

if ($catalogMatches.Count -ne 47) {
    $violations.Add("Expected 47 native catalog entries, found $($catalogMatches.Count).")
}
foreach ($group in $expectedGroups.Keys) {
    $actual = if ($actualGroups.ContainsKey($group)) { $actualGroups[$group] } else { 0 }
    if ($actual -ne $expectedGroups[$group]) {
        $violations.Add("Native menu group '$group' must contain $($expectedGroups[$group]) commands; found $actual.")
    }
}
foreach ($group in $actualGroups.Keys) {
    if (-not $expectedGroups.Contains($group)) {
        $violations.Add("Native catalog has unexpected group '$group'.")
    }
}

$requiredBuilderPatterns = @(
    'foreach\\s*\\(\\s*var\\s+definition\\s+in\\s+NativeMainMenuCommandCatalog\\.All\\s*\\)',
    'new\\s+ToolStripMenuItem\\(definition\\.Text\\)',
    'resolveHandler\\(definition\\.HandlerName\\)',
    'item\\.Click\\s*\\+=\\s*handler',
    'destination\\.Add\\(item\\)',
    'commandItems\\.Add\\(definition\\.Key,\\s*item\\)'
)
foreach ($pattern in $requiredBuilderPatterns) {
    if (-not [regex]::IsMatch($builder, $pattern)) {
        $violations.Add("NativeMainMenuBuilder is missing the catalog-driven menu wiring contract: $pattern")
    }
}

if ($violations.Count -gt 0) {
    Write-Host 'Native menu command catalog validation failed:' -ForegroundColor Red
    $violations | ForEach-Object { Write-Host ("  - " + $_) -ForegroundColor Red }
    exit 1
}

Write-Host 'PASS: all 47 native menu catalog entries have unique IDs, expected group counts, captions, existing MainFormNew handlers, and runtime Click wiring.' -ForegroundColor Green
Write-Host 'NOTE: MainFormNew Designer intentionally has no legacy XPMenus menu Click bindings; NativeMainMenuBuilder owns native command wiring.' -ForegroundColor Yellow

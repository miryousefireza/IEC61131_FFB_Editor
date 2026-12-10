[CmdletBinding()]
param(
    [string]$RepositoryRoot = (Resolve-Path (Join-Path $PSScriptRoot "..\..")).Path
)

$ErrorActionPreference = 'Stop'
$designerPath = Join-Path $RepositoryRoot 'PCE\Main\Migrate\MainFormNew.Designer.cs'
$catalogPath = Join-Path $RepositoryRoot 'PCE\Main\Migrate\NativeMainMenuCommandCatalog.cs'

foreach ($path in @($designerPath, $catalogPath)) {
    if (-not (Test-Path -LiteralPath $path -PathType Leaf)) {
        throw "Required menu migration source file was not found: $path"
    }
}

$designer = Get-Content -LiteralPath $designerPath -Raw
$catalog = Get-Content -LiteralPath $catalogPath -Raw

$designerPattern = 'this\.(?<key>bi[A-Za-z0-9_]+)\.Click\s*\+=\s*new\s+System\.EventHandler\(this\.(?<handler>[A-Za-z0-9_]+)\)\s*;'
$catalogPattern = 'new\s+NativeMainMenuCommandDefinition\("(?<key>[^"]+)",\s*"(?<group>[^"]+)",\s*"(?<text>[^"]*)",\s*"(?<handler>[^"]+)",\s*(?<visible>true|false)\s*\)'

$designerMatches = [regex]::Matches($designer, $designerPattern)
$catalogMatches = [regex]::Matches($catalog, $catalogPattern)
$designerBindings = @{}
$catalogBindings = @{}
$violations = New-Object System.Collections.Generic.List[string]

foreach ($match in $designerMatches) {
    $key = $match.Groups['key'].Value
    $handler = $match.Groups['handler'].Value
    if ($designerBindings.ContainsKey($key)) {
        $violations.Add("Designer command '$key' has more than one Click binding.")
    }
    else {
        $designerBindings[$key] = $handler
    }
}

foreach ($match in $catalogMatches) {
    $key = $match.Groups['key'].Value
    $handler = $match.Groups['handler'].Value
    if ($catalogBindings.ContainsKey($key)) {
        $violations.Add("Native catalog command '$key' is duplicated.")
        continue
    }

    $catalogBindings[$key] = $handler
    if (-not $match.Groups['group'].Value -or -not $match.Groups['text'].Value -or -not $handler) {
        $violations.Add("Native catalog command '$key' is missing its group, caption, or handler.")
    }

    $designerTextPattern = 'this\\.' + [regex]::Escape($key) + '\\.Text\\s*=\\s*"(?<text>[^"]*)"'
    $designerTextMatch = [regex]::Match($designer, $designerTextPattern)
    if (-not $designerTextMatch.Success) {
        $violations.Add("Legacy Designer command '$key' has no explicit Text caption.")
    }
    elseif ($designerTextMatch.Groups['text'].Value -cne $match.Groups['text'].Value) {
        $violations.Add("Command '$key' caption differs between the native catalog and legacy Designer.")
    }

    $designerHiddenPattern = 'this\\.' + [regex]::Escape($key) + '\\.Visible\\s*=\\s*false'
    $designerIsHidden = [regex]::IsMatch($designer, $designerHiddenPattern)
    $catalogIsVisible = $match.Groups['visible'].Value -eq 'true'
    if ($designerIsHidden -eq $catalogIsVisible) {
        $violations.Add("Command '$key' visibility differs between the native catalog and legacy Designer.")
    }

    if ($designerBindings.ContainsKey($key)) {
        if ($designerBindings[$key] -ne $handler) {
            $violations.Add("Command '$key' maps to '$handler' in the catalog but '$($designerBindings[$key])' in the legacy Designer.")
        }
    }
}

foreach ($key in $designerBindings.Keys) {
    if (-not $catalogBindings.ContainsKey($key)) {
        $violations.Add("Legacy Designer Click command '$key' is missing from the native catalog.")
    }
}

foreach ($key in $catalogBindings.Keys) {
    if (-not $designerBindings.ContainsKey($key)) {
        $violations.Add("Native catalog command '$key' has no matching legacy Designer Click binding.")
    }
}

if ($designerMatches.Count -ne 47) {
    $violations.Add("Expected 47 legacy Designer Click bindings, found $($designerMatches.Count).")
}
if ($catalogMatches.Count -ne 47) {
    $violations.Add("Expected 47 native catalog entries, found $($catalogMatches.Count).")
}

if ($violations.Count -gt 0) {
    Write-Host 'Native menu command catalog validation failed:' -ForegroundColor Red
    $violations | ForEach-Object { Write-Host ("  - " + $_) -ForegroundColor Red }
    exit 1
}

Write-Host 'PASS: all 47 native menu catalog entries match the legacy Designer Click handlers.' -ForegroundColor Green
Write-Host 'NOTE: This source contract does not prove MenuStrip/ToolStrip runtime behavior or replace the live XPMenus host.' -ForegroundColor Yellow

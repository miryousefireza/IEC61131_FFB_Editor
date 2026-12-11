[CmdletBinding()]
param(
    [string]$RepositoryRoot = (Resolve-Path (Join-Path $PSScriptRoot "..\..")).Path
)

$ErrorActionPreference = 'Stop'
$knownConsumers = @(
    'PCE\Main\Migrate\LegacySyncfusionMdiAdapter.cs',
    'PCE\PCE_1.csproj',
    'PCE\app.config',
    'PCE\licenses.licx'
)
$extensions = @('.cs', '.csproj', '.config', '.licx', '.xml')
$pattern = '(?i)\bSyncfusion(?:\.[A-Za-z_][A-Za-z0-9_]*)*\b'
$violations = New-Object System.Collections.Generic.List[object]
$counts = @{}

$sourceRoot = Join-Path $RepositoryRoot 'PCE'
$files = Get-ChildItem -LiteralPath $sourceRoot -Recurse -File |
    Where-Object { $extensions -contains $_.Extension.ToLowerInvariant() }

foreach ($file in $files) {
    $relative = $file.FullName.Substring($RepositoryRoot.Length).TrimStart('\', '/') -replace '/', '\'
    $source = Get-Content -LiteralPath $file.FullName -Raw

    if ($file.Extension -eq '.cs') {
        $source = [regex]::Replace($source, '/\*.*?\*/|//[^\r\n]*', '', [System.Text.RegularExpressions.RegexOptions]::Singleline)
    }
    else {
        $source = [regex]::Replace($source, '<!--.*?-->', '', [System.Text.RegularExpressions.RegexOptions]::Singleline)
    }

    $matches = [regex]::Matches($source, $pattern)
    if ($matches.Count -eq 0) { continue }

    if ($knownConsumers -notcontains $relative) {
        $violations.Add([pscustomobject]@{ File = $relative; References = $matches.Count })
    }
    else {
        $counts[$relative] = $matches.Count
    }
}

if ($violations.Count -gt 0) {
    Write-Host 'Unexpected legacy Syncfusion consumers were found:' -ForegroundColor Red
    $violations | Sort-Object File | Format-Table -AutoSize
    throw 'Syncfusion references must remain isolated to the tracked compatibility boundary.'
}

$activeSourceConsumers = @($counts.Keys | Where-Object { $_.EndsWith('.cs', [StringComparison]::OrdinalIgnoreCase) })
if ($activeSourceConsumers.Count -ne 1 -or $activeSourceConsumers[0] -ne 'PCE\Main\Migrate\LegacySyncfusionMdiAdapter.cs') {
    throw "Expected LegacySyncfusionMdiAdapter.cs to be the only remaining Syncfusion C# consumer; found: $($activeSourceConsumers -join ', ')"
}

$adapterPath = Join-Path $RepositoryRoot 'PCE\Main\Migrate\LegacySyncfusionMdiAdapter.cs'
$adapterSource = Get-Content -LiteralPath $adapterPath -Raw
foreach ($requiredAdapterApi in @('TabbedMDIManager', 'TabRendererOffice2007', 'TabRendererWhidbey', 'BeforeDropDownPopup')) {
    if ($adapterSource -notmatch [regex]::Escape($requiredAdapterApi)) {
        throw "The legacy MDI adapter is missing required compatibility API: $requiredAdapterApi"
    }
}
if ($adapterSource -match 'Syncfusion\.Windows\.Forms\.Tools\.XPMenus|MainFrameBarManager|BarItem') {
    throw 'The remaining MDI adapter must not reintroduce XPMenus or MainFrameBarManager.'
}

$projectPath = Join-Path $RepositoryRoot 'PCE\PCE_1.csproj'
[xml]$project = Get-Content -LiteralPath $projectPath -Raw
$syncfusionReferences = @($project.Project.ItemGroup.Reference | Where-Object { $_.Include -match '(?i)^syncfusion\.' })
if ($syncfusionReferences.Count -eq 0) {
    throw 'The compatibility adapter still requires Syncfusion references; do not remove them before replacing the adapter.'
}

Write-Host 'PASS: Syncfusion C# usage is isolated to LegacySyncfusionMdiAdapter.cs.'
Write-Host ("Tracked project/config/license references: {0}" -f (($knownConsumers | Where-Object { $counts.ContainsKey($_) }) -join ', '))

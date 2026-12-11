[CmdletBinding()]
param(
    [string]$RepositoryRoot = (Resolve-Path (Join-Path $PSScriptRoot "..\..")).Path
)

$ErrorActionPreference = 'Stop'
$knownConsumers = @(
    'PCE\Main\Migrate\MainFormNew.Designer.cs',
    'PCE\Main\Migrate\LegacySyncfusionMdiAdapter.cs',
    'PCE\Main\Migrate\MainFormNew.LegacyAdapter.cs',
    'PCE\PCE_1.csproj',
    'PCE\app.config',
    'PCE\licenses.licx',
    'PCE\PkgsDef.xml',
)
$extensions = @('.cs', '.csproj', '.config', '.licx', '.xml')
$pattern = '(?i)\bSyncfusion(?:\.[A-Za-z_][A-Za-z0-9_]*)*\b'
$violations = New-Object System.Collections.Generic.List[object]
$counts = @{}

$files = Get-ChildItem -LiteralPath (Join-Path $RepositoryRoot 'PCE') -Recurse -File |
    Where-Object { $extensions -contains $_.Extension.ToLowerInvariant() }

foreach ($file in $files) {
    $relative = $file.FullName.Substring($RepositoryRoot.Length).TrimStart('\', '/') -replace '/', '\'
    $source = Get-Content -LiteralPath $file.FullName -Raw

    if ($file.Extension -eq '.cs') {
        # Remove comments before checking. This is a dependency boundary guard,
        # not a full C# parser; the allowlist records the known active consumers.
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
    exit 1
}

Write-Host 'Known active legacy Syncfusion consumers:' -ForegroundColor Yellow
foreach ($path in $knownConsumers) {
    if ($counts.ContainsKey($path)) {
        Write-Host ("  {0}: {1} source/project references" -f $path, $counts[$path])
    }
    else {
        Write-Host ("  {0}: no active source reference (candidate for allowlist removal)" -f $path)
    }
}
$vendorArtifactRoot = Join-Path $RepositoryRoot 'PCE_DLL'
$expectedVendorArtifacts = @(
    'PCE_DLL\syncfusion.shared.base.xml',
    'PCE_DLL\syncfusion.shared.windows.xml',
    'PCE_DLL\syncfusion.tools.base.xml',
    'PCE_DLL\syncfusion.tools.windows.dll',
    'PCE_DLL\syncfusion.tools.windows.xml'
)
$actualVendorArtifacts = @(
    Get-ChildItem -LiteralPath $vendorArtifactRoot -Recurse -File |
        Where-Object { $_.Name -match '(?i)^syncfusion.*\.(dll|xml)
 } |
        ForEach-Object {
            $_.FullName.Substring($RepositoryRoot.Length).TrimStart('\', '/') -replace '/', '\'
        } |
        Sort-Object
)
$unexpectedVendorArtifacts = Compare-Object -ReferenceObject ($expectedVendorArtifacts | Sort-Object) -DifferenceObject $actualVendorArtifacts |
    Where-Object { $_.SideIndicator -eq '=>' }
if ($unexpectedVendorArtifacts) {
    $unexpectedVendorArtifacts | ForEach-Object { Write-Host ("Unexpected vendor artifact: {0}" -f $_.InputObject) -ForegroundColor Red }
    throw 'PCE_DLL contains untracked or orphaned Syncfusion binaries/documentation.'
}

Write-Host 'PASS: no new legacy Syncfusion consumers exist outside the tracked migration boundary.' -ForegroundColor Green

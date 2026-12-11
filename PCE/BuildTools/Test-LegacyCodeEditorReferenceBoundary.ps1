[CmdletBinding()]
param(
    [string]$RepositoryRoot
)

$ErrorActionPreference = 'Stop'
if ([string]::IsNullOrWhiteSpace($RepositoryRoot)) {
    $scriptDirectory = Split-Path -Parent $PSCommandPath
    $RepositoryRoot = (Resolve-Path (Join-Path $scriptDirectory '..\..')).Path
}
$knownLegacyFiles = @()

$projectFile = Get-Content -LiteralPath (Join-Path $RepositoryRoot 'PCE\PCE_1.csproj') -Raw
$appConfig = Get-Content -LiteralPath (Join-Path $RepositoryRoot 'PCE\app.config') -Raw
if ($projectFile -match '(?i)<Compile Include="FFB\\ST_IL\\Editor\\CodeEditor\.cs"') {
    throw 'The retired Syncfusion CodeEditor must not be compiled into PCE.'
}
if ($projectFile -match '(?i)<Reference Include="syncfusion\.edit\.windows') {
    throw 'The retired Syncfusion Edit.Windows assembly reference must be removed.'
}
if ($appConfig -match '(?i)Syncfusion\.Edit\.Windows') {
    throw 'The retired Syncfusion Edit.Windows binding redirect must be removed.'
}
if ($projectFile -notmatch '(?i)<Compile Include="FFB\\ST_IL\\Editor\\NativeTextualEditorAdapter\.cs"') {
    throw 'The native textual editor adapter must remain part of the PCE build.'
}
$extensions = @('.cs', '.csproj', '.resx', '.config', '.xml')
$retiredSourcePath = Join-Path $RepositoryRoot 'PCE\FFB\ST_IL\Editor\CodeEditor.cs'
if (Test-Path -LiteralPath $retiredSourcePath) {
    throw 'The retired Syncfusion CodeEditor source must be deleted after its project registration was removed.'
}
$pattern = '(?<![A-Za-z0-9_])CodeEditor(?![A-Za-z0-9_])'
$violations = New-Object System.Collections.Generic.List[object]
$knownReferences = @{}

$files = Get-ChildItem -LiteralPath (Join-Path $RepositoryRoot 'PCE') -Recurse -File |
    Where-Object {
        $extensions -contains $_.Extension.ToLowerInvariant() -and
        $_.FullName -notmatch '[\\/](bin|obj|packages)[\\/]'
    }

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

    if ($knownLegacyFiles -contains $relative) {
        $knownReferences[$relative] = $matches.Count
        continue
    }

    foreach ($match in $matches) {
        $line = ($source.Substring(0, $match.Index) -split "\r?\n").Count
        $violations.Add([pscustomobject]@{ File = $relative; Line = $line })
    }
}

if ($violations.Count -gt 0) {
    Write-Host 'Unexpected references to the legacy CodeEditor type were found:' -ForegroundColor Red
    $violations | Sort-Object File, Line | Format-Table -AutoSize
    exit 1
}

Write-Host 'Retired CodeEditor source boundary:' -ForegroundColor Yellow
foreach ($path in $knownLegacyFiles) {
    if ($knownReferences.ContainsKey($path)) {
        Write-Host ("  {0}: {1} symbol references" -f $path, $knownReferences[$path])
    }
    else {
        Write-Host ("  {0}: no symbol references" -f $path)
    }
}
Write-Host 'PASS: no in-repository source/config references to the retired CodeEditor symbol remain.' -ForegroundColor Green
Write-Host 'NOTE: This source scan does not prove that external plugins or separately deployed assemblies do not load the retired public type by name.' -ForegroundColor Yellow

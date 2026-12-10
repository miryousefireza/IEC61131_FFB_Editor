[CmdletBinding()]
param(
    [string]$RepositoryRoot = (Resolve-Path (Join-Path $PSScriptRoot "..\..")).Path
)

$ErrorActionPreference = 'Stop'
$knownLegacyFiles = @(
    'PCE\FFB\ST_IL\Editor\CodeEditor.cs',
    'PCE\FFB\ST_IL\Editor\CodeEditor.resx',
    'PCE\PCE_1.csproj'
)

$projectFile = Get-Content -LiteralPath (Join-Path $RepositoryRoot 'PCE\PCE_1.csproj') -Raw
$appConfig = Get-Content -LiteralPath (Join-Path $RepositoryRoot 'PCE\app.config') -Raw
if ($projectFile -match '(?i)<Compile Include="FFB\\ST_IL\\Editor\\CodeEditor\.cs"') {
    throw 'The retired Syncfusion CodeEditor must not be compiled into PCE.'
}
if ($projectFile -match '(?i)<EmbeddedResource Include="FFB\\ST_IL\\Editor\\CodeEditor\.resx"') {
    throw 'The retired Syncfusion CodeEditor resource must not be embedded into PCE.'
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

Write-Host 'Known legacy CodeEditor implementation/resource/project registration:' -ForegroundColor Yellow
foreach ($path in $knownLegacyFiles) {
    if ($knownReferences.ContainsKey($path)) {
        Write-Host ("  {0}: {1} symbol references" -f $path, $knownReferences[$path])
    }
    else {
        Write-Host ("  {0}: no symbol references" -f $path)
    }
}
Write-Host 'PASS: no in-repository source/config references to the legacy CodeEditor symbol exist outside its implementation, resource, and project registration.' -ForegroundColor Green
Write-Host 'NOTE: This source scan does not prove that external plugins or separately deployed assemblies do not load the public type by name.' -ForegroundColor Yellow

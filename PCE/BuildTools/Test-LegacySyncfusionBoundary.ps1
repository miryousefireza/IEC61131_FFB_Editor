[CmdletBinding()]
param(
    [string]$RepositoryRoot
)

$ErrorActionPreference = 'Stop'
if ([string]::IsNullOrWhiteSpace($RepositoryRoot)) {
    $scriptDirectory = Split-Path -Parent $PSCommandPath
    $RepositoryRoot = (Resolve-Path (Join-Path $scriptDirectory '..\..')).Path
}

$auditScriptPath = Join-Path $PSScriptRoot 'Find-SyncfusionUsage.ps1'
$auditScript = Get-Content -LiteralPath $auditScriptPath -Raw
if ($auditScript -match '(?i)\$matches\b') {
    throw 'Find-SyncfusionUsage.ps1 must not reuse PowerShell automatic $Matches as its result collection.'
}
if ($auditScript -notmatch '\$syncfusionMatches\s*=\s*New-Object') {
    throw 'Find-SyncfusionUsage.ps1 must retain an explicit Syncfusion result collection.'
}
if ($auditScript -notmatch 'TrimStart\(\[char\[\]\]@\(\[char\]92,\s*\[char\]47\)\)') {
    throw 'Find-SyncfusionUsage.ps1 must trim path separators with an explicit char array.'
}
$extensions = @('.cs', '.csproj', '.config', '.licx', '.xml', '.resx', '.settings', '.manifest', '.props', '.targets', '.json', '.yml', '.yaml', '.nuspec', '.runsettings')
$pattern = '(?i)\bSyncfusion(?:\.[A-Za-z_][A-Za-z0-9_]*)*\b'
$sourceRoot = Join-Path $RepositoryRoot 'PCE'
$violations = New-Object System.Collections.Generic.List[object]

$files = Get-ChildItem -LiteralPath $sourceRoot -Recurse -File |
    Where-Object { $extensions -contains $_.Extension.ToLowerInvariant() }

foreach ($file in $files) {
    $relative = $file.FullName.Substring($RepositoryRoot.Length).TrimStart([char[]]@([char]92, [char]47)) -replace '/', '\'
    $source = Get-Content -LiteralPath $file.FullName -Raw

    if ($file.Extension -eq '.cs') {
        $source = [regex]::Replace($source, '/\*.*?\*/|//[^\r\n]*', '', [System.Text.RegularExpressions.RegexOptions]::Singleline)
    }
    else {
        $source = [regex]::Replace($source, '<!--.*?-->', '', [System.Text.RegularExpressions.RegexOptions]::Singleline)
    }

    $matches = [regex]::Matches($source, $pattern)
    if ($matches.Count -gt 0) {
        $violations.Add([pscustomobject]@{ File = $relative; References = $matches.Count })
    }
}

$vendorRoot = Join-Path $RepositoryRoot 'PCE_DLL'
$vendorRoots = @($sourceRoot, $vendorRoot) | Where-Object { Test-Path -LiteralPath $_ }
$vendorArtifacts = @(
    foreach ($root in $vendorRoots) {
        Get-ChildItem -LiteralPath $root -Recurse -File |
            Where-Object { $_.Name -match '(?i)^syncfusion.*\.(dll|xml|nupkg|pdb)$' }
    }
)
if ($vendorArtifacts.Count -gt 0) {
    foreach ($artifact in $vendorArtifacts) {
        $relative = $artifact.FullName.Substring($RepositoryRoot.Length).TrimStart([char[]]@([char]92, [char]47)) -replace '/', '\'
        $violations.Add([pscustomobject]@{ File = $relative; References = 1 })
    }
}

if ($violations.Count -gt 0) {
    Write-Host 'Syncfusion remnants were found:' -ForegroundColor Red
    $violations | Sort-Object File | Format-Table -AutoSize
    throw 'The native WinForms migration must not retain Syncfusion source, project, config, license, or vendor artifacts.'
}

$installerPackagePath = Join-Path $RepositoryRoot 'PCE_DLL\PkgsDef.xml'
if (Test-Path -LiteralPath $installerPackagePath) {
    $installerPackage = Get-Content -LiteralPath $installerPackagePath -Raw
    if ($installerPackage -match '(?i)Syncfusion') {
        throw 'PCE_DLL package metadata still declares the obsolete Syncfusion installer prerequisite.'
    }
}

$projectPath = Join-Path $RepositoryRoot 'PCE\PCE_1.csproj'
[xml]$project = Get-Content -LiteralPath $projectPath -Raw
$syncfusionReferences = @($project.Project.ItemGroup.Reference | Where-Object { $_.Include -match '(?i)^syncfusion\.' })
if ($syncfusionReferences.Count -gt 0) {
    throw 'PCE_1.csproj still references Syncfusion assemblies.'
}

$mainFormPath = Join-Path $RepositoryRoot 'PCE\Main\Migrate\MainFormNew.cs'
$mainForm = Get-Content -LiteralPath $mainFormPath -Raw
$mainFormCode = [regex]::Replace($mainForm, '/\*.*?\*/|//[^\r\n]*', '', [System.Text.RegularExpressions.RegexOptions]::Singleline)
$designerPath = Join-Path $RepositoryRoot 'PCE\Main\Migrate\MainFormNew.Designer.cs'
$designer = Get-Content -LiteralPath $designerPath -Raw
$designerCode = [regex]::Replace($designer, '/\*.*?\*/|//[^\r\n]*', '', [System.Text.RegularExpressions.RegexOptions]::Singleline)
$legacyShellPattern = '\b(?:TabbedMDIManager|DockingManager|XPMenus)\b'
if ($mainFormCode -match $legacyShellPattern -or $designerCode -match $legacyShellPattern) {
    throw 'MainFormNew or its designer still contains active legacy Syncfusion shell types.'
}
$mainFormResourcePath = Join-Path $RepositoryRoot 'PCE\Main\Migrate\MainFormNew.resx'
if (Test-Path -LiteralPath $mainFormResourcePath) {
    $mainFormResources = Get-Content -LiteralPath $mainFormResourcePath -Raw
    if ($mainFormResources -match '(?i)<metadata\s+name="(?:mainFrameBarManager1|tabbedMDIManager)\.TrayLocation"') {
        throw 'MainFormNew.resx still contains tray metadata for removed Syncfusion shell components.'
    }
}

if ($mainForm -match 'IMdiDocumentHostAdapter|LegacySyncfusionMdiAdapter|mdiDocumentHostAdapter') {
    throw 'MainFormNew still depends on the legacy Syncfusion MDI adapter.'
}
if ($mainForm -notmatch 'SetNativeDocumentHost\(new NativeDocumentHost\(MainManager\.DesktopManager\.DocumentLayout\)\)') {
    throw 'MainFormNew must activate NativeDocumentHost using the shared document layout model.'
}

Write-Host 'PASS: no Syncfusion source, project, runtime, license, package metadata, or vendor artifacts remain.'

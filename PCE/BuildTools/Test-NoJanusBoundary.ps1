$ErrorActionPreference = 'Stop'

$repositoryRoot = (Resolve-Path (Join-Path $PSScriptRoot '..\..')).Path
$scanExtensions = @('.cs', '.csproj', '.vb', '.resx', '.config', '.xml', '.props', '.targets', '.sln', '.licx', '.manifest')
$excludedSegments = @('\bin\', '\obj\', '\packages\', '\.git\')
$patterns = @('Janus', '\bGridEX\b', 'GridEXExporter', 'licenses\.licx', 'DXS\.PCE\.TableReport', 'EventViewer')

$sourceFiles = Get-ChildItem -Path $repositoryRoot -Recurse -File |
    Where-Object {
        $filePath = $_.FullName
        ($scanExtensions -contains $_.Extension.ToLowerInvariant()) -and
        -not ($excludedSegments | Where-Object { $filePath.Contains($_, [System.StringComparison]::OrdinalIgnoreCase) })
    }

$matches = $sourceFiles | Select-String -Pattern $patterns
if ($matches) {
    $details = $matches | ForEach-Object { '{0}:{1}: {2}' -f $_.Path, $_.LineNumber, $_.Line.Trim() }
    throw ("Janus source/project references remain:" + [Environment]::NewLine + ($details -join [Environment]::NewLine))
}

$janusAssemblyDirectory = Join-Path $repositoryRoot 'PCE_DLL\Janus'
if (Test-Path $janusAssemblyDirectory) {
    throw "Janus assembly directory still exists: $janusAssemblyDirectory"
}

$janusDependentAssemblies = @(
    (Join-Path $repositoryRoot 'PCE_DLL\EventViewer.dll'),
    (Join-Path $repositoryRoot 'PCE_DLL\DXS.PCE.TableReport.dll')
) | Where-Object { Test-Path $_ }
if ($janusDependentAssemblies) {
    throw ("Assemblies with Janus dependencies remain: " + ($janusDependentAssemblies -join [Environment]::NewLine))
}

$licenseResources = Get-ChildItem -Path $repositoryRoot -Recurse -File -Filter 'licenses.licx' |
    Where-Object { $_.FullName.StartsWith($repositoryRoot, [System.StringComparison]::OrdinalIgnoreCase) }
if ($licenseResources) {
    throw ("Legacy license resources remain:" + [Environment]::NewLine + (($licenseResources.FullName) -join [Environment]::NewLine))
}

$nativeGrid = Join-Path $repositoryRoot 'PCE\DXSEventLogger\ViewManager\NativeLogGrid.cs'
$eventLoggerProject = Join-Path $repositoryRoot 'PCE\DXSEventLogger\DXS.EventLogger.csproj'
if (!(Test-Path $nativeGrid)) {
    throw 'Native WinForms event logger grid implementation is missing.'
}
if (!(Test-Path $eventLoggerProject)) {
    throw 'DXS.EventLogger project is missing.'
}

$projectText = Get-Content -Path $eventLoggerProject -Raw
if ($projectText -notmatch 'ViewManager\\NativeLogGrid\.cs') {
    throw 'DXS.EventLogger does not compile the native log grid implementation.'
}

Write-Host 'PASS: No Janus references, assemblies, or license resources remain in active project/source files.'
Write-Host 'PASS: DXS.EventLogger includes the native WinForms log grid implementation.'

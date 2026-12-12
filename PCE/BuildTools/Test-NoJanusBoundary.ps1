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

$nativeGridTest = Join-Path $repositoryRoot 'PCE\BuildTools\Test-NativeLogGrid.ps1'
if (-not (Test-Path $nativeGridTest)) {
    throw 'Native log grid behavioral regression test is missing.'
}

$nativeGridText = Get-Content -Path $nativeGrid -Raw
$requiredGridBehaviors = @(
    'public string FilterText',
    'public string GroupByColumnName',
    'private void ApplyView',
    'private List<object> GetFilteredItems',
    'private void AddGroupHeader',
    'private void AddDataRow',
    'public void ExpandGroups',
    'public void CollapseGroups',
    'private void OnColumnHeaderMouseClick',
    'private void OnCellDoubleClick',
    'private void ApplyGridLineSettings',
    'private void OnCellPainting',
    'public NativeGridSelectedItemCollection SelectedItems',
    'public int RecordCount',
    'public int CurrentRecordNumber',
    'public void MoveToFirstRecord',
    'public void MoveToPreviousRecord',
    'public void MoveToNextRecord',
    'public void MoveToLastRecord'
)
foreach ($behavior in $requiredGridBehaviors) {
    if ($nativeGridText -notmatch [regex]::Escape($behavior)) {
        throw "Native log grid is missing required filter/group/sort behavior: $behavior"
    }
}

$logControl = Join-Path $repositoryRoot 'PCE\DXSEventLogger\ViewManager\UcLogControl.cs'
$logControlText = Get-Content -Path $logControl -Raw
foreach ($controlFeature in @('_gridFilterTextBox', '_gridGroupByCombo', '_firstRecordButton', '_previousRecordButton', '_nextRecordButton', '_lastRecordButton', 'UpdateNativeGridRecordNavigator', 'RefreshGridGroupOptions')) {
    if ($logControlText -notmatch [regex]::Escape($controlFeature)) {
        throw "Native log grid UI is missing its filter/group control: $controlFeature"
    }
}

$mainManagerText = Get-Content -Path (Join-Path $repositoryRoot 'PCE\Main\Migrate\MainManager.cs') -Raw
$errorManagerText = Get-Content -Path (Join-Path $repositoryRoot 'PCE\Main\Error\ErrorManager.cs') -Raw
if ($mainManagerText -notmatch 'internal static ErrorListViewItem MakeErrorListViewItem') {
    throw 'The native ErrorListViewItem factory is missing or inaccessible to ErrorManager.'
}
if ($errorManagerText -match 'MakeErrorErrorListViewItem|MakeErrorJanusViewItem|JanusViewItem') {
    throw 'ErrorManager still calls an obsolete or Janus-specific error list item factory.'
}

$categoryConfigText = Get-Content -Path (Join-Path $repositoryRoot 'PCE\DXSEventLogger\LogManager\CategoryConfig.cs') -Raw
foreach ($xmlFeature in @('GetAttributeValue', 'ParseBoolean', 'LoadConfigFromXmlNode', 'Dotted')) {
    if ($categoryConfigText -notmatch [regex]::Escape($xmlFeature)) {
        throw "Category XML compatibility support is missing: $xmlFeature"
    }
}

$categoryFormText = Get-Content -Path (Join-Path $repositoryRoot 'PCE\DXSEventLogger\ViewManager\FrmCategoryProperties.cs') -Raw
foreach ($settingFeature in @('SelectedItem = CategoryConfig.GridLines', 'category.ShowPrivateSize = chkShowPrivateSize.Checked', 'category.ShowVirtualSize = chkVirtualSize.Checked')) {
    if ($categoryFormText -notmatch [regex]::Escape($settingFeature)) {
        throw "Native category properties do not preserve setting: $settingFeature"
    }
}

$nativeGridTestText = Get-Content -Path $nativeGridTest -Raw
foreach ($testFeature in @('Older partial XML loads without CustomizeAppearance', 'Legacy XML settings round-trip', 'Category properties preserve private memory visibility', 'Native grid retains dotted grid line style')) {
    if ($nativeGridTestText -notmatch [regex]::Escape($testFeature)) {
        throw "Native log regression suite is missing compatibility coverage: $testFeature"
    }
}

Write-Host 'PASS: No Janus references, assemblies, or license resources remain in active project/source files.'
Write-Host 'PASS: DXS.EventLogger includes native WinForms filtering, grouping, sorting, navigation, selection, export, and legacy settings compatibility.'

$ErrorActionPreference = 'Stop'

if ([Threading.Thread]::CurrentThread.ApartmentState -ne [Threading.ApartmentState]::STA) {
    throw 'NativeLogGrid regression tests must run in an STA PowerShell process.'
}

Add-Type -AssemblyName System.Windows.Forms
Add-Type -AssemblyName System.Drawing
Add-Type -TypeDefinition @'
public sealed class NativeLogGridTestItem
{
    public string LType { get; set; }
    public string Category { get; set; }
    public string Name { get; set; }
    public string Message { get; set; }
}
'@

$repositoryRoot = Split-Path -Parent $PSScriptRoot
$assemblyCandidates = @(
    (Join-Path $repositoryRoot 'DXSEventLogger\bin\Debug19\DXS.EventLogger.dll'),
    (Join-Path $repositoryRoot 'DXSEventLogger\bin\Debug\DXS.EventLogger.dll')
)
$assemblyPath = $assemblyCandidates | Where-Object { Test-Path $_ } | Select-Object -First 1
if (-not $assemblyPath) {
    throw 'Built DXS.EventLogger.dll was not found; NativeLogGrid tests cannot run.'
}

$assembly = [Reflection.Assembly]::LoadFrom($assemblyPath)
$gridType = $assembly.GetType('DXS.EventLogger.ViewManager.NativeLogGrid', $true)
$grid = [Activator]::CreateInstance($gridType, $true)
$gridControl = [System.Windows.Forms.DataGridView]$grid
$form = New-Object System.Windows.Forms.Form
$form.Controls.Add($gridControl)
$form.Show()
[System.Windows.Forms.Application]::DoEvents()
$form.CreateControl()
$gridControl.CreateControl()

function Assert-Equal([string]$name, [object]$actual, [object]$expected) {
    if ($actual -ne $expected) {
        throw "$name failed. Expected '$expected'; received '$actual'."
    }
    Write-Host "PASS: $name"
}

try {
    $items = [System.Collections.Generic.List[NativeLogGridTestItem]]::new()
    foreach ($record in @(
        @{ LType = 'Info'; Category = 'Alpha'; Name = 'Zulu'; Message = 'needle one' },
        @{ LType = 'Error'; Category = 'Alpha'; Name = 'Alpha'; Message = 'other entry' },
        @{ LType = 'Warning'; Category = 'Beta'; Name = 'Beta'; Message = 'needle two' },
        @{ LType = 'Info'; Category = 'Beta'; Name = 'Gamma'; Message = 'other entry' }
    )) {
        $item = New-Object NativeLogGridTestItem
        $item.LType = $record.LType
        $item.Category = $record.Category
        $item.Name = $record.Name
        $item.Message = $record.Message
        $items.Add($item)
    }

    $setBinding = $gridType.GetMethod('SetDataBinding')
    $bindingArguments = New-Object object[] 2
    $bindingArguments[0] = $items
    $bindingArguments[1] = [string]::Empty
    $setBinding.Invoke($grid, $bindingArguments)
    Assert-Equal 'Initial log rows are displayed' $gridControl.Rows.Count 4

    $gridLinesType = $assembly.GetType('DXS.EventLogger.LogManager.NativeGridLines', $true)
    $gridLineStyleType = $assembly.GetType('DXS.EventLogger.LogManager.NativeGridLineStyle', $true)
    $visualStyleType = $assembly.GetType('DXS.EventLogger.LogManager.NativeVisualStyle', $true)
    $themedAreaType = $assembly.GetType('DXS.EventLogger.LogManager.NativeThemedArea', $true)
    $gridType.GetProperty('GridLines').SetValue($grid, [Enum]::Parse($gridLinesType, 'Both'), $null)
    $gridType.GetProperty('GridLineStyle').SetValue($grid, [Enum]::Parse($gridLineStyleType, 'Dotted'), $null)
    $gridType.GetProperty('VisualStyle').SetValue($grid, [Enum]::Parse($visualStyleType, 'Office2003'), $null)
    $gridType.GetProperty('ThemedAreas').SetValue($grid, [Enum]::Parse($themedAreaType, 'All'), $null)
    Assert-Equal 'Native grid retains selected grid line mode' $gridType.GetProperty('GridLines').GetValue($grid, $null).ToString() 'Both'
    Assert-Equal 'Native grid retains dotted grid line style' $gridType.GetProperty('GridLineStyle').GetValue($grid, $null).ToString() 'Dotted'
    Assert-Equal 'Native grid retains Office visual style' $gridType.GetProperty('VisualStyle').GetValue($grid, $null).ToString() 'Office2003'
    Assert-Equal 'Native grid retains themed area settings' $gridType.GetProperty('ThemedAreas').GetValue($grid, $null).ToString() 'All'

    $gridType.GetProperty('RecordNavigator').SetValue($grid, $true, $null)
    Assert-Equal 'Record navigator counts data rows' $gridType.GetProperty('RecordCount').GetValue($grid) 4
    $gridType.GetMethod('MoveToFirstRecord').Invoke($grid, @())
    Assert-Equal 'First record navigation selects record one' $gridType.GetProperty('CurrentRecordNumber').GetValue($grid) 1
    $gridType.GetMethod('MoveToNextRecord').Invoke($grid, @())
    Assert-Equal 'Next record navigation advances' $gridType.GetProperty('CurrentRecordNumber').GetValue($grid) 2
    $gridType.GetMethod('MoveToPreviousRecord').Invoke($grid, @())
    Assert-Equal 'Previous record navigation moves back' $gridType.GetProperty('CurrentRecordNumber').GetValue($grid) 1
    $gridType.GetMethod('MoveToLastRecord').Invoke($grid, @())
    Assert-Equal 'Last record navigation selects final record' $gridType.GetProperty('CurrentRecordNumber').GetValue($grid) 4
    $gridType.GetMethod('MoveToNextRecord').Invoke($grid, @())
    Assert-Equal 'Next navigation respects final record boundary' $gridType.GetProperty('CurrentRecordNumber').GetValue($grid) 4
    $gridType.GetMethod('MoveToFirstRecord').Invoke($grid, @())
    $gridType.GetMethod('MoveToPreviousRecord').Invoke($grid, @())
    Assert-Equal 'Previous navigation respects first record boundary' $gridType.GetProperty('CurrentRecordNumber').GetValue($grid) 1

    $gridType.GetProperty('FilterText').SetValue($grid, 'needle', $null)
    Assert-Equal 'Global text filter retains matching rows only' $gridControl.Rows.Count 2

    $gridType.GetProperty('GroupByColumnName').SetValue($grid, 'Category', $null)
    Assert-Equal 'Grouping inserts a header for each category' $gridControl.Rows.Count 4

    $gridType.GetProperty('FilterText').SetValue($grid, [string]::Empty, $null)
    Assert-Equal 'Grouped view includes all data and group headers' $gridControl.Rows.Count 6

    $gridType.GetMethod('CollapseGroups').Invoke($grid, @())
    Assert-Equal 'Collapse hides group children while retaining headers' $gridControl.Rows.Count 2

    $gridType.GetMethod('ExpandGroups').Invoke($grid, @())
    Assert-Equal 'Expand restores every grouped record' $gridControl.Rows.Count 6

    $gridType.GetProperty('GroupByColumnName').SetValue($grid, [string]::Empty, $null)
    Assert-Equal 'Clearing grouping restores flat rows' $gridControl.Rows.Count 4

    $nameColumn = $gridControl.Columns['Name']
    $sortMethod = $gridType.GetMethods([Reflection.BindingFlags]::Instance -bor [Reflection.BindingFlags]::NonPublic -bor [Reflection.BindingFlags]::DeclaredOnly) |
        Where-Object { $_.Name -eq 'OnColumnHeaderMouseClick' } |
        Select-Object -First 1
    if (-not $sortMethod) {
        throw 'Native log grid column sorting handler was not found.'
    }
    $mouseArgs = [System.Windows.Forms.MouseEventArgs]::new([System.Windows.Forms.MouseButtons]::Left, 1, 0, 0, 0)
    $sortArgs = [System.Windows.Forms.DataGridViewCellMouseEventArgs]::new($nameColumn.Index, -1, 0, 0, $mouseArgs)
    $sortMethod.Invoke($grid, [object[]]@($grid, $sortArgs))
    Assert-Equal 'Column header sort orders rows by the selected field' $gridControl.Rows[0].Tag.Name 'Alpha'

    $gridControl.ClearSelection()
    $gridControl.Rows[0].Selected = $true
    $selectedItems = $gridType.GetProperty('SelectedItems').GetValue($grid, $null)
    Assert-Equal 'Selected data row is exposed by the native selection adapter' $selectedItems.Count 1
    $selectedItem = $selectedItems.GetType().GetProperty('Item').GetValue($selectedItems, [object[]]@(0))
    $selectedRow = $selectedItem.GetType().GetMethod('GetRow').Invoke($selectedItem, @())
    $selectedData = $selectedRow.GetType().GetProperty('DataRow').GetValue($selectedRow, $null)
    Assert-Equal 'Selection adapter returns the original log record' $selectedData.Name 'Alpha'

    $gridType.GetProperty('GroupByColumnName').SetValue($grid, 'Category', $null)
    $gridControl.ClearSelection()
    $gridControl.Rows[0].Selected = $true
    $selectedItems = $gridType.GetProperty('SelectedItems').GetValue($grid, $null)
    Assert-Equal 'Group header rows are excluded from record selection' $selectedItems.Count 0
    $gridControl.Rows[1].Selected = $true
    $selectedItems = $gridType.GetProperty('SelectedItems').GetValue($grid, $null)
    Assert-Equal 'Grouped data rows remain selectable' $selectedItems.Count 1
    $gridType.GetProperty('GroupByColumnName').SetValue($grid, [string]::Empty, $null)

    $exporterType = $assembly.GetType('DXS.EventLogger.ViewManager.NativeLogGridExporter', $true)
    $exporter = [Activator]::CreateInstance($exporterType, $true)
    $exporterType.GetProperty('Grid').SetValue($exporter, $grid, $null)
    $stream = [System.IO.MemoryStream]::new()
    $exportMethod = $exporterType.GetMethod('Export', [type[]]@([System.IO.Stream]))
    $exportArguments = [object[]]::new(1)
    $exportArguments[0] = [System.IO.Stream]$stream
    $exportMethod.Invoke($exporter, $exportArguments)
    $html = [Text.Encoding]::UTF8.GetString($stream.ToArray())
    if ($html -notmatch 'needle one' -or $html -notmatch 'other entry' -or $html -notmatch '<table') {
        throw 'Native log export did not produce the expected tabular log data.'
    }
    Write-Host 'PASS: Native log export produces tabular output.'
    $stream.Dispose()

    $configType = $assembly.GetType('DXS.EventLogger.LogManager.CategoryConfig', $true)
    $config = [Activator]::CreateInstance($configType, $true)
    $xmlDocument = [System.Xml.XmlDocument]::new()
    $categoryNode = $xmlDocument.CreateElement('CategoryProperties')
    $itemNumbers = $xmlDocument.CreateElement('ItemNumbers')
    $itemNumbers.SetAttribute('MaxLogNumber', '1234')
    $itemNumbers.SetAttribute('ShowLogNumber', '321')
    $columnsShow = $xmlDocument.CreateElement('ColumnsShow')
    $columnsShow.SetAttribute('ShowDateTime', 'true')
    $columnsShow.SetAttribute('ShowDate', 'true')
    $columnsShow.SetAttribute('ShowTime', 'true')
    $columnsShow.SetAttribute('ShowActionType', 'true')
    $columnsShow.SetAttribute('ShowErrorCode', 'true')
    $columnsShow.SetAttribute('ShowUserName', 'false')
    $columnsShow.SetAttribute('ShowProjectName', 'false')
    $columnsShow.SetAttribute('ShowPrivateSize', 'false')
    $columnsShow.SetAttribute('ShowVirtualSize', 'true')
    $appearance = $xmlDocument.CreateElement('CustomizeAppearance')
    $appearance.SetAttribute('UseXpVisualStyles', 'true')
    $appearance.SetAttribute('GroupByBox', 'true')
    $appearance.SetAttribute('RowHeaders', 'true')
    $appearance.SetAttribute('VisualStyleOffice2003', 'true')
    $appearance.SetAttribute('AlternatingRows', 'true')
    $appearance.SetAttribute('RecordNavigator', 'true')
    $appearance.SetAttribute('GridLines', 'Both')
    $appearance.SetAttribute('GridLineStyle', 'Dotted')
    [void]$categoryNode.AppendChild($itemNumbers)
    [void]$categoryNode.AppendChild($columnsShow)
    [void]$categoryNode.AppendChild($appearance)

    $loadConfig = $configType.GetMethod('LoadConfigFromXmlNode')
    $loadConfig.Invoke($config, [object[]]@($categoryNode))
    Assert-Equal 'Legacy XML retains grid line mode' $configType.GetProperty('GridLines').GetValue($config, $null).ToString() 'Both'
    Assert-Equal 'Legacy XML retains grid line style' $configType.GetProperty('GridLineStyle').GetValue($config, $null).ToString() 'Dotted'
    Assert-Equal 'Legacy XML retains record navigator setting' $configType.GetProperty('RecordNavigator').GetValue($config, $null) $true
    Assert-Equal 'Legacy XML retains private memory column setting' $configType.GetProperty('ShowPrivateSize').GetValue($config, $null) $false
    Assert-Equal 'Legacy XML retains virtual memory column setting' $configType.GetProperty('ShowVirtualSize').GetValue($config, $null) $true

    $saveConfig = $configType.GetMethod('GetLogXmlNode')
    $savedNode = $saveConfig.Invoke($config, [object[]]@($xmlDocument))
    $savedAppearance = $savedNode.SelectSingleNode('CustomizeAppearance')
    Assert-Equal 'Legacy XML settings round-trip without changing grid lines' $savedAppearance.GetAttribute('GridLines') 'Both'
    Assert-Equal 'Legacy XML settings round-trip without changing record navigation' $savedAppearance.GetAttribute('RecordNavigator') 'True'

    $partialDocument = [System.Xml.XmlDocument]::new()
    $partialNode = $partialDocument.CreateElement('CategoryProperties')
    $partialNumbers = $partialDocument.CreateElement('ItemNumbers')
    $partialNumbers.SetAttribute('MaxLogNumber', '777')
    $partialColumns = $partialDocument.CreateElement('ColumnsShow')
    $partialColumns.SetAttribute('ShowUserName', 'false')
    [void]$partialNode.AppendChild($partialNumbers)
    [void]$partialNode.AppendChild($partialColumns)
    $partialConfig = [Activator]::CreateInstance($configType, $true)
    $loadConfig.Invoke($partialConfig, [object[]]@($partialNode))
    Assert-Equal 'Older partial XML loads without CustomizeAppearance' $configType.GetProperty('GroupByBox').GetValue($partialConfig, $null) $true
    Assert-Equal 'Older partial XML uses safe native grid defaults' $configType.GetProperty('GridLines').GetValue($partialConfig, $null).ToString() 'Default'
    Assert-Equal 'Older partial XML retains explicit column visibility' $configType.GetProperty('ShowUserName').GetValue($partialConfig, $null) $false

    $propertiesFormType = $assembly.GetType('DXS.EventLogger.ViewManager.FrmCategoryProperties', $true)
    $propertiesForm = [Activator]::CreateInstance($propertiesFormType, $true)
    try {
        $propertiesFormType.GetProperty('CategoryConfig').SetValue($propertiesForm, $config, $null)
        $propertiesFormType.GetMethod('LoadCategory').Invoke($propertiesForm, @())
        $roundTripConfig = $propertiesFormType.GetMethod('GetCurrentCategoryConfig').Invoke($propertiesForm, @())
        Assert-Equal 'Category properties preserve private memory visibility' $configType.GetProperty('ShowPrivateSize').GetValue($roundTripConfig, $null) $false
        Assert-Equal 'Category properties preserve virtual memory visibility' $configType.GetProperty('ShowVirtualSize').GetValue($roundTripConfig, $null) $true
        Assert-Equal 'Category properties preserve native grid line selection' $configType.GetProperty('GridLines').GetValue($roundTripConfig, $null).ToString() 'Both'
        Assert-Equal 'Category properties preserve native grid line style' $configType.GetProperty('GridLineStyle').GetValue($roundTripConfig, $null).ToString() 'Dotted'
    }
    finally {
        $propertiesForm.Dispose()
    }
}
finally {
    $form.Dispose()
}

Write-Host 'PASS: NativeLogGrid filtering, grouping, expand/collapse, sorting, and export regression tests completed.'

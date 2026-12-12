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
}
finally {
    $form.Dispose()
}

Write-Host 'PASS: NativeLogGrid filtering, grouping, expand/collapse, sorting, and export regression tests completed.'

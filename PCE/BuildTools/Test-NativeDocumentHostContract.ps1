[CmdletBinding()]
param(
    [string]$HostPath = (Join-Path $PSScriptRoot "..\Main\Docking\NativeDocumentHost.cs"),
    [string]$ModelPath = (Join-Path $PSScriptRoot "..\Main\Docking\DocumentGroupLayoutModel.cs"),
    [string]$LegacyProjectPath = (Join-Path $PSScriptRoot "..\PCE_1.csproj"),
    [string]$TestProjectPath = (Join-Path $PSScriptRoot "..\PCE.Modern.Tests\PCE.Modern.Tests.csproj"),
    [string]$TestProgramPath = (Join-Path $PSScriptRoot "..\PCE.Modern.Tests\Program.cs")
)

$ErrorActionPreference = "Stop"
foreach ($path in @($HostPath, $ModelPath, $LegacyProjectPath, $TestProjectPath, $TestProgramPath)) {
    if (-not (Test-Path -LiteralPath $path -PathType Leaf)) { throw "Required native document-host source was not found: $path" }
}

$nativeHostSource = Get-Content -LiteralPath $HostPath -Raw
$model = Get-Content -LiteralPath $ModelPath -Raw
$legacyProject = Get-Content -LiteralPath $LegacyProjectPath -Raw
$testProject = Get-Content -LiteralPath $TestProjectPath -Raw
$tests = Get-Content -LiteralPath $TestProgramPath -Raw

function Assert-Pattern {
    param([string]$Source, [string]$Pattern, [string]$Message)
    if (-not [regex]::IsMatch($Source, $Pattern)) { throw $Message }
}

function Get-SourceSection {
    param([string]$Source, [string]$StartMarker, [string]$EndMarker, [string]$SectionName)

    $start = $Source.IndexOf($StartMarker, [StringComparison]::Ordinal)
    if ($start -lt 0) { throw "Could not locate start of $SectionName." }

    $end = $Source.IndexOf($EndMarker, $start + $StartMarker.Length, [StringComparison]::Ordinal)
    if ($end -le $start) { throw "Could not locate end of $SectionName." }

    return $Source.Substring($start, $end - $start)
}

Assert-Pattern $nativeHostSource 'class\s+NativeDocumentHost\s*:\s*UserControl' "The native document host must be a WinForms UserControl."
Assert-Pattern $nativeHostSource 'DocumentGroupLayoutModel\s+model' "The native host must use the shared document-group model."
Assert-Pattern $nativeHostSource 'public\s+void\s+AddDocument\(Form\s+document\)' "The native host must expose a public AddDocument facade."
Assert-Pattern $nativeHostSource 'public\s+interface\s+INativeDocumentPageHost' "The native document surface must expose a shell-neutral Page host contract."
Assert-Pattern $nativeHostSource 'public\s+interface\s+INativeDocumentPageHost[\s\S]*?event\s+EventHandler\s+ActiveDocumentChanged;[\s\S]*?Form\s+ActiveDocument\s*\{\s*get;\s*\}[\s\S]*?bool\s+IsShuttingDown\s*\{\s*get;\s*\}[\s\S]*?void\s+AddDocument\(Form\s+document\);[\s\S]*?Form\[\]\s+GetDocuments\(\);[\s\S]*?bool\s+ContainsDocument\(Form\s+document\);[\s\S]*?bool\s+SelectDocument\(Form\s+document\);[\s\S]*?bool\s+CanCreateHorizontalGroup\(Form\s+document\);[\s\S]*?bool\s+CanCreateVerticalGroup\(Form\s+document\);[\s\S]*?bool\s+CreateNewHorizontalGroup\(Form\s+document\);[\s\S]*?bool\s+CreateNewVerticalGroup\(Form\s+document\);[\s\S]*?bool\s+CanMoveDocumentToAdjacentGroup\(Form\s+document,\s*bool\s+next\);[\s\S]*?bool\s+MoveDocumentToAdjacentGroup\(Form\s+document,\s*bool\s+next\);[\s\S]*?bool\s+RequestDocumentClose\(Form\s+document\);[\s\S]*?bool\s+CloseAllDocuments\(\);' "The Page host interface must retain its lifecycle, group operations, enumeration, activation and shutdown contract."
Assert-Pattern $nativeHostSource 'public\s+interface\s+INativeDocumentPageHost[\s\S]*?CanCreateHorizontalGroup\(Form\s+document\);[\s\S]*?CanCreateVerticalGroup\(Form\s+document\);[\s\S]*?CreateNewHorizontalGroup\(Form\s+document\);[\s\S]*?CreateNewVerticalGroup\(Form\s+document\);[\s\S]*?CanMoveDocumentToAdjacentGroup\(Form\s+document,\s*bool\s+next\);[\s\S]*?MoveDocumentToAdjacentGroup\(Form\s+document,\s*bool\s+next\);' "The Page host interface must expose native group creation and adjacent-group movement."
Assert-Pattern $nativeHostSource 'public\s+sealed\s+class\s+NativeDocumentHost\s*:\s*UserControl,\s*INativeDocumentPageHost' "NativeDocumentHost must implement the Page host contract."
Assert-Pattern $tests 'TestNativeDocumentHostPageContract' "The regression harness must exercise the shell-neutral Page host contract."
Assert-Pattern $tests 'CanCreateHorizontalGroup\(second\)[\s\S]*?CreateNewHorizontalGroup\(second\)[\s\S]*?MoveDocumentToAdjacentGroup\(second,\s*false\)[\s\S]*?CreateNewVerticalGroup\(second\)' "The Page host regression must cover horizontal/vertical group creation and adjacent-group movement through the interface."
Assert-Pattern $nativeHostSource 'public\s+Form\[\]\s+GetDocuments\(\)' "The native host must enumerate hosted Forms through its public API."
Assert-Pattern $nativeHostSource 'public\s+bool\s+ContainsDocument\(Form\s+document\)' "The native host must expose reference-based document membership."
Assert-Pattern $nativeHostSource 'public\s+bool\s+SelectDocument\(Form\s+document\)' "The native host must expose exact-Form tab selection."
Assert-Pattern $nativeHostSource 'class\s+NativeDocumentTabControl\s*:\s*TabControl' "Native document groups must use the owner-drawn native tab control."
Assert-Pattern $nativeHostSource 'DrawMode\s*=\s*TabDrawMode\.OwnerDrawFixed' "Native document tabs must draw their close affordance."
Assert-Pattern $nativeHostSource 'CloseButtonVisible' "Native document tabs must support the legacy close-button setting."
Assert-Pattern $nativeHostSource 'CloseOnMiddleButtonClick' "Native document tabs must support middle-click close."
Assert-Pattern $nativeHostSource 'public\s+bool\s+RequestCloseTab\(int\s+tabIndex\)' "Native document tabs must route close requests through the host delegate."
Assert-Pattern $nativeHostSource 'ToolStripDropDownButton\("Documents"\)' "The native document host must provide a document-list dropdown."
Assert-Pattern $nativeHostSource 'public\s+bool\s+DropDownButtonVisible' "The native document host must expose the legacy dropdown visibility setting."
Assert-Pattern $nativeHostSource 'RefreshDocumentList\(\)' "The native document list must refresh as documents and captions change."
Assert-Pattern $nativeHostSource 'public\s+ToolStripDropDownButton\s+DocumentListButton' "The native document dropdown must expose its exact Form menu items for the regression harness."
Assert-Pattern $nativeHostSource 'CreateDocumentTabContextMenu\(\)' "The native host must provide a document tab context menu."
Assert-Pattern $nativeHostSource 'New Horizontal Tab Group' "The native tab context menu must expose horizontal group creation."
Assert-Pattern $nativeHostSource 'New Vertical Tab Group' "The native tab context menu must expose vertical group creation."
Assert-Pattern $nativeHostSource 'Move Next' "The native tab context menu must expose moving to the next group."
Assert-Pattern $nativeHostSource 'Move Previous' "The native tab context menu must expose moving to the previous group."
Assert-Pattern $nativeHostSource 'public\s+bool\s+MoveDocumentToAdjacentGroup\(Form\s+document,\s*bool\s+next\)' "The native host must move exact Forms between adjacent groups."
Assert-Pattern $nativeHostSource 'GetCloseButtonBounds\(int\s+tabIndex\)' "Native document tabs must expose the close glyph hit target."
Assert-Pattern $nativeHostSource 'model\.GetLayoutTree\(\)' "The native host must render the model's recursive split tree."
Assert-Pattern $nativeHostSource 'new\s+SplitContainer' "Nested document groups must use standard WinForms SplitContainer controls."
Assert-Pattern $nativeHostSource 'new\s+NativeDocumentTabControl' "Each document group must use the native owner-drawn WinForms TabControl."
Assert-Pattern $nativeHostSource 'new\s+TabPage\(document\.Text\)\s*\{\s*Tag\s*=\s*document\s*\}' "Tab identity must retain the exact Form instance, not its caption."
Assert-Pattern $nativeHostSource 'document\.MdiParent\s*=\s*null' "Native hosting must detach a Form from its MDI parent before embedding it."
Assert-Pattern $nativeHostSource 'document\.TopLevel\s*=\s*false' "The original Form must become embeddable without a proxy Form."
Assert-Pattern $nativeHostSource 'tab\.Controls\.Add\(document\)' "The actual document Form must be parented into its TabPage."
Assert-Pattern $nativeHostSource 'document\.FormClosed\s*\+=\s*OnDocumentFormClosed' "Accepted document closes must remove native host membership."
Assert-Pattern $nativeHostSource 'document\.Disposed\s*\+=\s*OnDocumentDisposed' "Direct Form.Dispose must remove native host membership."
Assert-Pattern $nativeHostSource 'document\.Close\(\)' "User close requests must pass through Form.Close so FormClosing can cancel."
Assert-Pattern $nativeHostSource 'Form\[\]\s+snapshot\s*=\s*documents\.Keys\.ToArray\(\)' "Host shutdown must close a stable snapshot of original document Forms."
Assert-Pattern $nativeHostSource 'shuttingDown\s*=\s*true' "Host shutdown state must be set before requesting document closes."
Assert-Pattern $nativeHostSource 'shuttingDown\s*=\s*false' "Host shutdown state must be reset even when close handlers fail."
Assert-Pattern $nativeHostSource 'model\.RemoveDocument\(document\)' "Closed or disposed Forms must be removed from the group model."
Assert-Pattern $nativeHostSource 'model\.ActivateDocument\(document\)' "Selecting a tab must activate the exact document in the model."
Assert-Pattern $nativeHostSource 'model\.ActivateGroup\(tabs\.Tag\s+as\s+string\)' "Focusing an empty group must still activate that group."
Assert-Pattern $nativeHostSource 'document\.FormBorderStyle\s*=\s*FormBorderStyle\.None' "Embedded Forms must not retain a second top-level window border."
Assert-Pattern $nativeHostSource 'document\.TextChanged\s*\+=\s*OnDocumentTextChanged' "Document caption changes must update the native tab header."
Assert-Pattern $nativeHostSource 'DetachAndForgetDocument\(document,\s*true\)' "Disposing the host must detach Forms and restore their original parentage."
Assert-Pattern $nativeHostSource 'document\.TopLevel\s*=\s*true;\s*document\.MdiParent\s*=\s*entry\.OriginalMdiParent' "The original MDI parent must be restored only after the embedded Form becomes top-level again."
if ($nativeHostSource -match 'document\.MdiParent\s*=\s*entry\.OriginalMdiParent;\s*document\.TopLevel\s*=') {
    throw "WinForms must establish the MDI child TopLevel state when MdiParent is restored; do not override it afterward."
}
if ($nativeHostSource -match 'document\.MdiParent\s*=\s*entry\.OriginalMdiParent;\s*document\.TopLevel\s*=') {
    throw "Do not override TopLevel after restoring MdiParent; WinForms establishes the MDI child state."
}
Assert-Pattern $nativeHostSource 'document\.WindowState\s*=\s*entry\.OriginalWindowState' "Host disposal must restore the document's original window state."
Assert-Pattern $nativeHostSource 'else\s+if\s*\(!entry\.OriginalVisible\s+&&\s+document\.Visible\)\s+document\.Hide\(\)' "Host disposal must restore originally hidden Forms to their hidden state."
Assert-Pattern $model 'public\s+bool\s+ActivateGroup\(string\s+groupId\)' "The group model must expose explicit group activation for native surfaces."
Assert-Pattern $model 'public\s+bool\s+UpdateSplitRatio\(string\s+firstGroupId,\s*string\s+secondGroupId,\s*double\s+splitRatio\)' "The group model must persist user-adjusted split ratios by stable group identity."
Assert-Pattern $nativeHostSource 'split\.SplitterMoved\s*\+=\s*OnSplitterMoved' "User splitter movement must update the model's split ratio."
Assert-Pattern $nativeHostSource 'model\.UpdateSplitRatio\(pair\.FirstGroupId,\s*pair\.SecondGroupId,\s*ratio\)' "Native splitter movement must update the corresponding model split."
Assert-Pattern $model 'SplitRatioChanged' "Split ratio updates must publish a persistence event."
Assert-Pattern $legacyProject 'Main\\Docking\\NativeDocumentHost\.cs' "The native document host must be compiled by the Legacy PCE project."
Assert-Pattern (Get-Content -LiteralPath (Join-Path $PSScriptRoot "..\Main\Docking\DesktopManager.cs") -Raw) 'documentLayout\.SplitRatioChanged\s*\+=\s*OnDocumentLayoutChanged' "DesktopManager must persist user-adjusted split ratios."
Assert-Pattern $testProject 'NativeDocumentHost\.cs' "The native document host source must be linked into the Windows Forms regression harness."
foreach ($testName in @(
    'TestNativeDocumentHostEmbedsOriginalForm',
    'TestNativeDocumentHostTheme',
    'TestNativeDocumentHostRetainsThemeAcrossLayoutRebuild',
    'TestNativeDocumentHostCloseCancellation',
    'TestNativeDocumentHostRemovalPaths',
    'TestNativeDocumentHostNestedGroups',
    'TestNativeDocumentHostRetainsUserSplitRatioAfterResize',
    'TestNativeDocumentHostRetainsEmptyGroupAfterLastDocumentCloses',
    'TestNativeDocumentHostTabSelection',
    'TestNativeDocumentHostDocumentFacade',
    'TestNativeDocumentTabCloseAffordances',
    'TestNativeDocumentHostDropDownDocumentList',
    'TestNativeDocumentHostContextMenuAndGroupOperations',
    'TestNativeDocumentHostCloseMaintainsActiveDocument',
    'TestNativeDocumentHostShutdownSnapshot',
    'TestNativeDocumentHostShutdownResetsAfterException',
    'TestNativeDocumentHostCanBeRecreated',
    'TestNativeDocumentHostDisposalDetachesModelEvents',
    'TestLegacyLanguageConfigurationSnapshots',
    'TestNativeDocumentHostRestoresMdiParent',
    'TestNativeDocumentHostRestoresOriginalParent',
    'TestNativeDocumentHostPageContract',
    'TestNativeDocumentHostTracksModelMembershipAutomatically',
    'TestNativeDocumentHostPublishesActiveDocumentChanges'
)) {
    Assert-Pattern $tests ([regex]::Escape($testName)) "The regression harness is missing $testName."
}

$registeredRunCount = [regex]::Matches($tests, '(?m)^\s*Run\(').Count
if ($registeredRunCount -ne 90) {
    throw "The Modern regression runner has $registeredRunCount registered tests; expected 90."
}
Assert-Pattern $tests 'return\s+passed\s*==\s*90\s*\?\s*0\s*:\s*1' "The Modern regression runner must fail unless all 90 registered tests pass."
Assert-Pattern $tests 'Modern editor and POU tests passed:[\s\S]*?passed\s*\+\s*"/90"' "The Modern regression runner summary must report the same 90-test total."


# Production integration: MainFormNew now activates the tested native host.
$mainFormPath = Join-Path $PSScriptRoot "..\Main\Migrate\MainFormNew.cs"
$mainManagerPath = Join-Path $PSScriptRoot "..\Main\Migrate\MainManager.cs"
$desktopManagerPath = Join-Path $PSScriptRoot "..\Main\Docking\DesktopManager.cs"
$mainForm = Get-Content -LiteralPath $mainFormPath -Raw
$mainManager = Get-Content -LiteralPath $mainManagerPath -Raw
$desktopManager = Get-Content -LiteralPath $desktopManagerPath -Raw

Assert-Pattern $mainManager 'bool\s+IsClosingDocumentsForMainWindowShutdown\s*\{\s*get;\s*\}' "The MDI host contract must expose the scoped main-window shutdown state."
Assert-Pattern $mainForm 'bool\s+IMdiWindowLayoutHost\.IsClosingDocumentsForMainWindowShutdown\s*\{\s*get\s*\{\s*return\s+closingDocumentsForMainWindowShutdown\s*\|\|\s*\(nativeDocumentHost\s*!=\s*null\s*&&\s*nativeDocumentHost\.IsShuttingDown\);\s*\}\s*\}' "MainFormNew must expose legacy and native-host shutdown state through the MDI host contract."
Assert-Pattern $mainForm 'closingDocumentsForMainWindowShutdown\s*=\s*true;\s*try\s*\{\s*if\s*\(!DoMainPageClosing\(\)\)\s*e\.Cancel\s*=\s*true;\s*\}\s*finally\s*\{\s*closingDocumentsForMainWindowShutdown\s*=\s*false;' "Main-window shutdown state must be scoped, propagate canceled document closes, and reset in finally."
Assert-Pattern $desktopManager 'mdiReason\s*==\s*CloseReason\.MdiFormClosing\s*\|\|[\s\S]*?WindowLayoutHost\.IsClosingDocumentsForMainWindowShutdown' "PageClosing must preserve MDI-parent shutdown behavior when hosted Forms are closed explicitly."
Assert-Pattern $desktopManager 'private\s+static\s+void\s+ShowEditor\(Page\s+editorPage,\s*Form\s+mainPage\)[\s\S]*?windowHost\.IsNativeDocumentHostActive[\s\S]*?windowHost\.HostMdiChild\(editorPage\)' "The production Page path must host the original Page Form through NativeDocumentHost."
Assert-Pattern $desktopManager 'public\s+void\s+PageClosing\(object\s+sender,\s*CancelEventArgs\s+e\)[\s\S]*?CheckIsSaved\(\)[\s\S]*?e\.Cancel\s*=\s*true' "The dependent-change close guard and cancellation path must remain present."
Assert-Pattern $mainForm 'private\s+NativeDocumentHost\s+nativeDocumentHost\s*;' "MainFormNew must own the native document host."
Assert-Pattern $mainForm 'void\s+IMdiWindowLayoutHost\.RestoreTabGroupStates\(\)\s*\{\s*if\s*\(nativeDocumentHost\s*==\s*null\)\s*return;\s*nativeDocumentHost\.RefreshLayout\(\);\s*\}' "Native layout restore must safely no-op when the document host is unavailable and refresh only an active host."
Assert-Pattern $mainForm 'SetNativeDocumentHost\(new\s+NativeDocumentHost\(MainManager\.DesktopManager\.DocumentLayout\)\)' "MainFormNew must instantiate NativeDocumentHost using the shared DesktopManager model."
Assert-Pattern $mainForm 'bool\s+IMdiWindowLayoutHost\.IsNativeDocumentHostActive[\s\S]*?return\s+nativeDocumentHost\s*!=\s*null' "The host contract must report native hosting from the active instance."
Assert-Pattern $mainForm 'protected\s+override\s+void\s+OnHandleCreated\(EventArgs\s+e\)[\s\S]*?SetNativeDocumentHost\(nativeDocumentHost\)' "Native host parenting must be refreshed after WinForms creates the MDI client."
Assert-Pattern $mainForm 'documentSurface\s+as\s+MdiClient|control\s+is\s+MdiClient' "Native documents must be parented within the MDI client workspace."
Assert-Pattern $mainForm 'void\s+IMdiWindowLayoutHost\.HostMdiChild\(Form\s+child\)[\s\S]*?nativeDocumentHost\.AddDocument\(child\)' "The shell-neutral host must attach the exact Page Form instance."
Assert-Pattern $mainForm 'Form\[\]\s+IMdiWindowLayoutHost\.GetMdiChildren\(\)[\s\S]*?nativeDocumentHost\.GetDocuments\(\)' "Document enumeration must use NativeDocumentHost."
Assert-Pattern $mainForm 'Form\s+IMdiWindowLayoutHost\.GetActiveMdiChild\(\)[\s\S]*?nativeDocumentHost\.ActiveDocument' "Active-document lookup must use NativeDocumentHost."
Assert-Pattern $mainForm 'bool\s+IMdiWindowLayoutHost\.CloseMdiChild\(Form\s+child\)[\s\S]*?nativeDocumentHost\.RequestDocumentClose\(child\)' "Document close requests must use the native host's cancellable Form.Close path."
Assert-Pattern $mainForm 'void\s+IMdiWindowLayoutHost\.SelectMdiChildTab\(Form\s+child\)[\s\S]*?nativeDocumentHost\.SelectDocument\(child\)' "Document selection must use the exact native Form instance."
Assert-Pattern $mainForm 'bool\s+IMdiWindowLayoutHost\.CloseAllMdiChildren\(\)[\s\S]*?nativeDocumentHost\.CloseAllDocuments\(\)' "Close All must use the native host's coordinated close snapshot."
Assert-Pattern $mainForm 'private\s+bool\s+DoMainPageClosing\(\)[\s\S]*?nativeDocumentHost\.CloseAllDocuments\(\)' "Main-window shutdown must report whether NativeDocumentHost closed every hosted document."
Assert-Pattern $mainManager 'if\s*\(WindowLayoutHost\.IsNativeDocumentHostActive\)[\s\S]*?WindowLayoutHost\.CloseAllMdiChildren\(\)[\s\S]*?return;' "Close All must use the native host when active."
Assert-Pattern $mainForm 'NativeDocumentHost_ActiveDocumentChanged\(object sender, EventArgs e\)[\s\S]*?MainManager\.Instance\.OnMdiChildActivate\(sender, e\)' "Native tab selection must reuse the existing active-document refresh pipeline."
if ($mainForm -match 'Syncfusion\.|IMdiDocumentHostAdapter|LegacySyncfusionMdiAdapter|mdiDocumentHostAdapter') {
    throw "MainFormNew must be vendor-neutral and must not retain a legacy MDI adapter."
}
Assert-Pattern $mainForm 'SetNativeDocumentHost\(null\)[\s\S]*?host\.Dispose\(\)' "FormClosed must detach and dispose the native document host."
Write-Host "Native document-host source contract passed. Runtime behavior is validated by the Windows .NET Framework CI harness."

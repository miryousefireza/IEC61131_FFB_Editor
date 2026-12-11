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
Assert-Pattern $nativeHostSource 'public\\s+interface\\s+INativeDocumentPageHost[\\s\\S]*?CanCreateHorizontalGroup\\(Form\\s+document\\);[\\s\\S]*?CanCreateVerticalGroup\\(Form\\s+document\\);[\\s\\S]*?CreateNewHorizontalGroup\\(Form\\s+document\\);[\\s\\S]*?CreateNewVerticalGroup\\(Form\\s+document\\);[\\s\\S]*?CanMoveDocumentToAdjacentGroup\\(Form\\s+document,\\s*bool\\s+next\\);[\\s\\S]*?MoveDocumentToAdjacentGroup\\(Form\\s+document,\\s*bool\\s+next\\);' "The Page host interface must expose native group creation and adjacent-group movement."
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
Assert-Pattern $nativeHostSource 'new\s+TabControl' "Each document group must use a standard WinForms TabControl."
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
Assert-Pattern $tests 'return\s+passed\s*==\s*90\s*\?\s*0\s*:\s*1' "The Modern regression runner must fail unless all 89 registered tests pass."
Assert-Pattern $tests 'Modern editor and POU tests passed:[\s\S]*?passed\s*\+\s*"/90"' "The Modern regression runner summary must report the same 89-test total."


# Keep the first implementation isolated until the lifecycle tests run on Windows.
$mainFormPath = Join-Path $PSScriptRoot "..\Main\Migrate\MainFormNew.cs"
$mainManagerPath = Join-Path $PSScriptRoot "..\Main\Migrate\MainManager.cs"
$desktopManagerPath = Join-Path $PSScriptRoot "..\Main\Docking\DesktopManager.cs"
$mainForm = Get-Content -LiteralPath $mainFormPath -Raw
$mainManager = Get-Content -LiteralPath $mainManagerPath -Raw
$desktopManager = Get-Content -LiteralPath $desktopManagerPath -Raw
Assert-Pattern $mainManager 'bool\s+IsClosingDocumentsForMainWindowShutdown\s*\{\s*get;\s*\}' "The MDI host contract must expose the scoped main-window shutdown state."
Assert-Pattern $mainForm 'bool\s+IMdiWindowLayoutHost\.IsClosingDocumentsForMainWindowShutdown\s*\{\s*get\s*\{\s*return\s+closingDocumentsForMainWindowShutdown\s*\|\|\s*\(nativeDocumentHost\s*!=\s*null\s*&&\s*nativeDocumentHost\.IsShuttingDown\);\s*\}\s*\}' "MainFormNew must expose legacy and prepared native-host shutdown state through the MDI host contract."
Assert-Pattern $mainForm 'closingDocumentsForMainWindowShutdown\s*=\s*true;\s*try\s*\{\s*DoMainPageClosing\(\);\s*\}\s*finally\s*\{\s*closingDocumentsForMainWindowShutdown\s*=\s*false;' "Main-window shutdown state must be scoped around the child-close snapshot and reset in finally."
Assert-Pattern $desktopManager 'mdiReason\s*==\s*CloseReason\.MdiFormClosing\s*\|\|[\s\S]*?WindowLayoutHost\.IsClosingDocumentsForMainWindowShutdown' "PageClosing must preserve MDI-parent shutdown behavior when hosted Forms are closed explicitly."
Assert-Pattern $desktopManager 'private\s+static\s+void\s+ShowEditor\(Page\s+editorPage,\s*Form\s+mainPage\)[\s\S]*?editorPage\.MdiParent\s*=\s*mainPage' "The production Page path must remain on the legacy MDI host until the native host integration contract is implemented."
Assert-Pattern $desktopManager 'private\s+static\s+void\s+ShowEditor\(Page\s+editorPage,\s*Form\s+mainPage\)[\s\S]*?editorPage\.Show\(\);\s*editorPage\.Activate\(\);' "Newly opened legacy Pages must still be shown and activated while the native host remains isolated."
Assert-Pattern $desktopManager 'public\s+void\s+PageClosing\(object\s+sender,\s*CancelEventArgs\s+e\)[\s\S]*?CheckIsSaved\(\)[\s\S]*?e\.Cancel\s*=\s*true' "The legacy dependent-change close guard and its cancellation path must remain present during the MDI migration."
Assert-Pattern $mainForm 'private\s+NativeDocumentHost\s+nativeDocumentHost\s*;' "MainFormNew may declare the inactive native-host bridge before production migration."
$nativeHostSetter = Get-SourceSection -Source $mainForm -StartMarker "internal void SetNativeDocumentHost(NativeDocumentHost host)" -EndMarker "void IMdiWindowLayoutHost.SubscribeMdiChildActivate" -SectionName "MainFormNew controlled native-host injection seam"
$mainFormWithoutSetter = $mainForm.Replace($nativeHostSetter, "")
Assert-Pattern $nativeHostSetter 'nativeDocumentHost\s*=\s*host' "The only live-host assignment must remain inside the controlled injection seam."
if ($mainFormWithoutSetter -match 'new\s+NativeDocumentHost\s*\(' -or $mainFormWithoutSetter -match 'nativeDocumentHost\s*=\s*(?!\s*null\b)') {
    throw "NativeDocumentHost must not be instantiated or assigned outside the controlled injection seam before its Windows lifecycle tests pass."
}

# MainFormNew must keep the legacy MDI manager as the fallback while exposing the
# equivalent native-host path for each operation already covered by the shell-neutral contract.
Assert-Pattern $mainForm 'CanCreateHorizontalTabGroup\(\)[\s\S]*?nativeDocumentHost\.CanCreateHorizontalGroup\(activeDocument\)[\s\S]*?mdiDocumentHostAdapter\.CanCreateHorizontalGroup\(\)' "Horizontal-group eligibility must delegate to the native host when present and retain the legacy fallback."
Assert-Pattern $mainForm 'CreateHorizontalTabGroup\(\)[\s\S]*?nativeDocumentHost\.CreateNewHorizontalGroup\(activeDocument\)[\s\S]*?mdiDocumentHostAdapter\.CreateHorizontalGroup\(\)' "Horizontal-group creation must delegate to the native host when present and retain the legacy fallback."
Assert-Pattern $mainForm 'CanCreateVerticalTabGroup\(\)[\s\S]*?nativeDocumentHost\.CanCreateVerticalGroup\(activeDocument\)[\s\S]*?mdiDocumentHostAdapter\.CanCreateVerticalGroup\(\)' "Vertical-group eligibility must delegate to the native host when present and retain the legacy fallback."
Assert-Pattern $mainForm 'CreateVerticalTabGroup\(\)[\s\S]*?nativeDocumentHost\.CreateNewVerticalGroup\(activeDocument\)[\s\S]*?mdiDocumentHostAdapter\.CreateVerticalGroup\(\)' "Vertical-group creation must delegate to the native host when present and retain the legacy fallback."
Assert-Pattern $legacyAdapter 'manager\.CanCreateNewHorizontalGroup\(\)[\s\S]*?manager\.CreateNewHorizontalGroup\(\)[\s\S]*?manager\.CanCreateNewVerticalGroup\(\)[\s\S]*?manager\.CreateNewVerticalGroup\(\)' "The legacy adapter must preserve all four TabbedMDIManager group operations."
if ($mainForm -match 'Syncfusion\.' -or $mainForm -match 'tabbedMDIManager' -or $legacyAdapter -match 'MainFrameBarManager|XPMenus') {
    throw "MainFormNew must remain vendor-neutral; all legacy MDI API access must stay inside the adapter."
}
Assert-Pattern $mainForm 'GetMdiChildren\(\)[\s\S]*?nativeDocumentHost\.GetDocuments\(\)[\s\S]*?mdiDocumentHostAdapter\.GetMdiChildren\(\)' "Document enumeration must use the native host when present and preserve the legacy fallback."
Assert-Pattern $mainForm 'GetActiveMdiChild\(\)[\s\S]*?nativeDocumentHost\.ActiveDocument[\s\S]*?this\.ActiveMdiChild' "Active-document lookup must use the native host when present and preserve the legacy fallback."
Assert-Pattern $mainForm 'CloseMdiChild\(Form child\)[\s\S]*?nativeDocumentHost\.ContainsDocument\(child\)[\s\S]*?nativeDocumentHost\.RequestDocumentClose\(child\)[\s\S]*?mdiDocumentHostAdapter\.GetMdiChildren\(\)' "Close requests must route through the native host when present and retain legacy Form.Close behavior."
Assert-Pattern $mainForm 'SelectMdiChildTab\(Form child\)[\s\S]*?nativeDocumentHost\.SelectDocument\(child\)[\s\S]*?child\.Activate\(\)' "Document selection must route through the native host when present and retain the legacy fallback."
Assert-Pattern $mainManager 'bool\s+IsNativeDocumentHostActive\s*\{\s*get;\s*\}' "The MDI host contract must expose whether document activation is native-hosted."
Assert-Pattern $mainForm 'bool\s+IMdiWindowLayoutHost\.IsNativeDocumentHostActive[\s\S]*?return\s+nativeDocumentHost\s*!=\s*null' "MainFormNew must report native document-host activation from the actual host instance."
Assert-Pattern $mainForm 'NativeDocumentHost_ActiveDocumentChanged\(object sender, EventArgs e\)[\s\S]*?MainManager\.Instance\.OnMdiChildActivate\(sender, e\)' "Native tab selection must reuse the existing active-document refresh pipeline."
Assert-Pattern $mainManager 'if\s*\(WindowLayoutHost\s*==\s*null\s*\|\|\s*!WindowLayoutHost\.IsNativeDocumentHostActive\)\s*ActiveMdiChild\.Activate\(\)' "The active-document callback must not call Form.Activate on a Form embedded in the native host."
Assert-Pattern $mainManager 'private\s+void\s+closeWindows\(\)[\s\S]*?if\s*\(WindowLayoutHost\.IsNativeDocumentHostActive\)[\s\S]*?WindowLayoutHost\.CloseAllMdiChildren\(\)[\s\S]*?return;[\s\S]*?DetachFromMdiContainer\(true\)' "Close All must use the native host's coordinated snapshot when native-hosted and retain legacy detach/reattach otherwise."
Assert-Pattern $mainManager 'bool\s+CloseAllMdiChildren\(\);' "The MDI host contract must expose coordinated close-all."
Assert-Pattern $mainForm 'bool\s+IMdiWindowLayoutHost\.CloseAllMdiChildren\(\)[\s\S]*?nativeDocumentHost\.CloseAllDocuments\(\)[\s\S]*?GetMdiChildren\(\)' "MainFormNew must route close-all to the native host when present and enumerate legacy documents through the host facade.";

Assert-Pattern $mainForm 'if\s*\(nativeDocumentHost\s*!=\s*null\)[\s\S]*?nativeDocumentHost\.CloseAllDocuments\(\)[\s\S]*?mdiDocumentHostAdapter\.DetachFromMdiContainer\(false\)' "Shutdown must close native-host documents through its stable snapshot and retain the legacy detach path."

Write-Host "Native document-host source contract passed. Runtime behavior still requires the Windows .NET Framework test harness."

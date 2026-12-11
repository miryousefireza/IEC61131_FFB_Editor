[CmdletBinding()]
param(
    [string]$DesignerPath = (Join-Path $PSScriptRoot "..\Main\Migrate\MainFormNew.Designer.cs"),
    [string]$CodePath = (Join-Path $PSScriptRoot "..\Main\Migrate\MainFormNew.cs")
)

$ErrorActionPreference = "Stop"

$guardSource = Get-Content -LiteralPath $PSCommandPath -Raw
$doubleBackslash = ([string]([char]92)) + [char]92
if ($guardSource.Contains($doubleBackslash)) {
    throw "PowerShell guard source must not contain doubled backslashes in regex or path literals."
}

foreach ($path in @($DesignerPath, $CodePath)) {
    if (-not (Test-Path -LiteralPath $path -PathType Leaf)) {
        throw "Required source file was not found: $path"
    }
}

$designer = Get-Content -LiteralPath $DesignerPath -Raw
$code = Get-Content -LiteralPath $CodePath -Raw
$legacyAdapterComposition = $designer

# Match designer-generated event hookups such as:
# this.biSaveProject.Click += new System.EventHandler(this.biSaveProject_Click);
$pattern = 'this\.(?<control>[A-Za-z_]\w*)\.(?<event>[A-Za-z_]\w*)\s*\+=\s*new\s+[A-Za-z_][\w\.<>]*\s*\(\s*this\.(?<handler>[A-Za-z_]\w*)\s*\)'
$designerEventMatches = [regex]::Matches($designer, $pattern)
$legacyXpmenuFields = [regex]::Matches($designer, 'private\s+Syncfusion\.Windows\.Forms\.Tools\.XPMenus\.\w+\s+(?<name>\w+)\s*;') |
    ForEach-Object { $_.Groups['name'].Value }
foreach ($legacyField in $legacyXpmenuFields) {
    $legacyClickPattern = 'this\.' + [regex]::Escape($legacyField) + '\.Click\s*\+='
    if ([regex]::IsMatch($designer, $legacyClickPattern)) {
        throw "Hidden legacy XPMenus field still has a Click event binding: $legacyField"
    }
    $legacyStatePattern = 'this\.' + [regex]::Escape($legacyField) + '\.(Enabled|Visible)\s*='
    if ([regex]::IsMatch($designer, $legacyStatePattern)) {
        throw "Hidden legacy XPMenus field still has an initial Enabled/Visible assignment: $legacyField"
    }
}
if ($designer -match 'Syncfusion\.Windows\.Forms\.Tools\.XPMenus\.') {
    throw "MainFormNew Designer must not retain any XPMenus component."
}


# The main Form can subscribe directly to its own events (for example,
# this.MdiChildActivate += ...); those bindings do not match the control.event
# pattern above, so audit them separately.
$formEventPattern = 'this\.(?<event>[A-Za-z_]\w*)\s*\+=\s*new\s+[A-Za-z_][\w\.<>]*\s*\(\s*this\.(?<handler>[A-Za-z_]\w*)\s*\)'
$formEventMatches = [regex]::Matches($designer, $formEventPattern)

$missing = @()
foreach ($match in $designerEventMatches) {
    $handler = $match.Groups["handler"].Value
    $methodPattern = '(?m)\b' + [regex]::Escape($handler) + '\s*\('
    if (-not [regex]::IsMatch($code, $methodPattern)) {
        $missing += [pscustomobject]@{
            Control = $match.Groups["control"].Value
            Event   = $match.Groups["event"].Value
            Handler = $handler
        }
    }
}

foreach ($match in $formEventMatches) {
    $handler = $match.Groups["handler"].Value
    $methodPattern = '(?m)\b' + [regex]::Escape($handler) + '\s*\('
    if (-not [regex]::IsMatch($code, $methodPattern)) {
        $missing += [pscustomobject]@{
            Control = '$this'
            Event   = $match.Groups["event"].Value
            Handler = $handler
        }
    }
}

# MDI activation and the focus-owned Undo target live in MainManager,
# not in MainFormNew. Audit the method at its actual production source.
$mainManagerPath = Join-Path $PSScriptRoot "..\Main\Migrate\MainManager.cs"
if (-not (Test-Path -LiteralPath $mainManagerPath -PathType Leaf)) {
    throw "MainManager source was not found: $mainManagerPath"
}
$mainManager = Get-Content -LiteralPath $mainManagerPath -Raw
$activationStart = $mainManager.IndexOf("internal void OnMdiChildActivate")
if ($activationStart -lt 0) {
    throw "Could not locate MainManager.OnMdiChildActivate for lifecycle validation."
}
$activationEnd = $mainManager.IndexOf("internal static void DoBindToServerClicked", $activationStart)
if ($activationEnd -le $activationStart) {
    throw "Could not isolate MainManager.OnMdiChildActivate for lifecycle validation."
}
$activationHandler = $mainManager.Substring($activationStart, $activationEnd - $activationStart)
$refreshIndex = $activationHandler.IndexOf("DoMdiChildActivated(ActiveMdiChild)")
$menuIndex = $activationHandler.IndexOf("SelectMdiChildMenuItem")
if ($refreshIndex -lt 0 -or ($menuIndex -ge 0 -and $refreshIndex -gt $menuIndex)) {
    throw "OnMdiChildActivate must refresh the active document before updating the Window menu."
}

# Repeated tab activation must not register duplicate mouse handlers.
foreach ($eventName in @("MouseDown", "MouseUp", "MouseMove")) {
    $escapedEvent = [regex]::Escape($eventName)
    $handlerPattern = '(?s)' + $escapedEvent + '\s*-=\s*Instance\.ActiveMdiChild_' + $escapedEvent +
        '\s*;.*?' + $escapedEvent + '\s*\+=\s*Instance\.ActiveMdiChild_' + $escapedEvent + '\s*;'
    if (-not [regex]::IsMatch($mainManager, $handlerPattern)) {
        throw "DoMdiChildActivated must remove then add the $eventName handler to keep activation idempotent."
    }
}

# Direct ClosePage callers include temporary import/save pages and editor-count eviction.
# Cleanup must tolerate missing optional editor/undo state and detach all page-owned links.
$desktopManagerPath = Join-Path $PSScriptRoot "..\Main\Docking\DesktopManager.cs"
$desktopManager = Get-Content -LiteralPath $desktopManagerPath -Raw
$closePageStart = $desktopManager.IndexOf("public void ClosePage(Page page)")
$closePageEnd = $desktopManager.IndexOf("private delegate void DoSetMdiPageDelegate", $closePageStart)
if ($closePageStart -lt 0 -or $closePageEnd -le $closePageStart) {
    throw "Could not isolate DesktopManager.ClosePage for lifecycle validation."
}
$closePage = $desktopManager.Substring($closePageStart, $closePageEnd - $closePageStart)
$requiredClosePagePatterns = @(
    'if\s*\(page\s*==\s*null\)',
    'IEditor\s+editor\s*=\s*page\.Editor',
    'IUndoable\s+undoable\s*=\s*editor',
    'undoable\s*!=\s*null\s*&&\s*undoable\.UndoManager\s*!=\s*null',
    'RemoveEditorChangedListener\(editor\)',
    'undoStacksToPages\.Remove\(undoable\.UndoManager\)',
    'page\.Closing\s*-=\s*PageClosing',
    'page\.Closed\s*-=\s*PageClosed',
    'editor\.BodyBase\.Page\s*==\s*page',
    'pages\.Remove\(page\)',
    'page\.Dispose\(\)'
)
foreach ($pattern in $requiredClosePagePatterns) {
    if (-not [regex]::IsMatch($closePage, $pattern)) {
        throw "DesktopManager.ClosePage is missing required cleanup guard: $pattern"
    }
}

if ($closePage -notmatch '(?s)try\s*\{\s*if\s*\(pages\.Contains\(page\)\)\s*pages\.Remove\(page\)\s*;\s*\}\s*catch\s*\(Exception\s+e\)\s*\{\s*MainManager\.WriteError\(e\)\s*;\s*\}') {
    throw "ClosePage must isolate and report registry-removal failures."
}
if ($closePage -notmatch '(?s)try\s*\{\s*page\.Dispose\(\)\s*;\s*\}\s*catch\s*\(Exception\s+e\)\s*\{\s*MainManager\.WriteError\(e\)\s*;\s*\}') {
    throw "ClosePage must attempt Page disposal even when registry removal fails."
}

# Bulk project/import close must release each page's optional Undo and Body links
# before CleanUpEditor can clear the editor's Body reference.
$closeAllStart = $desktopManager.IndexOf("public void CloseAll()")
$closeAllEnd = $desktopManager.IndexOf("public void ClosePage(Page page)", $closeAllStart)
if ($closeAllStart -lt 0 -or $closeAllEnd -le $closeAllStart) {
    throw "Could not isolate DesktopManager.CloseAll for lifecycle validation."
}
$closeAll = $desktopManager.Substring($closeAllStart, $closeAllEnd - $closeAllStart)
$requiredCloseAllPatterns = @(
    'new\s+List<Page>\s*\(\s*pages\s*\)',
    'IEditor\s+editor\s*=\s*page\.Editor',
    'IUndoable\s+undoable\s*=\s*editor',
    'undoable\s*!=\s*null\s*&&\s*undoable\.UndoManager\s*!=\s*null',
    'RemoveEditorChangedListener\(editor\)',
    'undoStacksToPages\.Remove\(undoable\.UndoManager\)',
    'page\.Closing\s*-=\s*PageClosing',
    'page\.Closed\s*-=\s*PageClosed',
    'editor\.BodyBase\.Page\s*==\s*page',
    'editor\.BodyBase\.Page\s*=\s*null',
    'editor\.CleanUpEditor\(\)',
    'page\.SetEditorToNull\(\)',
    'page\.Dispose\(\)',
    'pages\.Clear\(\)'
)
foreach ($pattern in $requiredCloseAllPatterns) {
    if (-not [regex]::IsMatch($closeAll, $pattern)) {
        throw "DesktopManager.CloseAll is missing required cleanup guard: $pattern"
    }
}
if ($closeAll -notmatch '(?s)try\s*\{\s*editor\.CleanUpEditor\(\)\s*;\s*\}\s*catch\s*\(Exception\s+e\)\s*\{\s*MainManager\.WriteError\(e\)\s*;\s*\}') {
    throw "CloseAll must report cleanup failures and continue closing the remaining pages."
}
if ($closeAll -notmatch '(?s)try\s*\{\s*editor\.Dispose\(\)\s*;\s*\}\s*catch\s*\(Exception\s+e\)\s*\{\s*MainManager\.WriteError\(e\)\s*;\s*\}') {
    throw "CloseAll must attempt editor disposal even when cleanup fails."
}
$editorDisposeIndex = $closeAll.IndexOf("editor.Dispose()")
$pageNullIndex = $closeAll.IndexOf("page.SetEditorToNull()")
if ($editorDisposeIndex -lt 0 -or $pageNullIndex -le $editorDisposeIndex) {
    throw "CloseAll must dispose the captured editor before clearing the Page editor reference."
}
if ($closeAll -notmatch '(?s)try\s*\{\s*page\.Dispose\(\)\s*;\s*\}\s*catch\s*\(Exception\s+e\)\s*\{\s*MainManager\.WriteError\(e\)\s*;\s*\}') {
    throw "CloseAll must report Page disposal failures and continue closing the remaining pages."
}
$bodyDetachIndex = $closeAll.IndexOf("editor.BodyBase.Page = null")
$cleanupIndex = $closeAll.IndexOf("editor.CleanUpEditor()")
if ($bodyDetachIndex -lt 0 -or $cleanupIndex -le $bodyDetachIndex) {
    throw "CloseAll must clear BodyBase.Page before CleanUpEditor can clear the editor's Body reference."
}

# RemovePage is used after a successful FormClosing decision. It must tolerate
# pages without an editor/UndoManager and release only links owned by this Page.
$removePageStart = $desktopManager.IndexOf("private void RemovePage(Page page, bool save, bool closeHostedChild)")
$removePageEnd = $desktopManager.IndexOf("private void SetEditorChangedListener", $removePageStart)
if ($removePageStart -lt 0 -or $removePageEnd -le $removePageStart) {
    throw "Could not isolate DesktopManager.RemovePage for lifecycle validation."
}
$removePage = $desktopManager.Substring($removePageStart, $removePageEnd - $removePageStart)
$requiredRemovePagePatterns = @(
    'if\s*\(page\s*==\s*null\)',
    'IEditor\s+editor\s*=\s*page\.Editor',
    'IUndoable\s+undoable\s*=\s*editor',
    'undoable\s*==\s*null\s*\?\s*null\s*:\s*undoable\.UndoManager',
    'undoManager\s*!=\s*null\s*&&\s*!undoManager\.IsSaved\(\)',
    'page\.Closing\s*-\s*=\s*PageClosing',
    'page\.Closed\s*-\s*=\s*PageClosed',
    'undoStacksToPages\.Remove\(undoManager\)',
    'editor\.BodyBase\.Page\s*==\s*page',
    'Pages\.Remove\(page\)',
    'page\.Dispose\(\)'
)
foreach ($pattern in $requiredRemovePagePatterns) {
    if (-not [regex]::IsMatch($removePage, $pattern)) {
        throw "DesktopManager.RemovePage is missing required cleanup guard: $pattern"
    }
}

if ($removePage -notmatch '(?s)try\s*\{\s*if\s*\(Pages\.Contains\(page\)\)\s*Pages\.Remove\(page\)\s*;\s*\}\s*catch\s*\(Exception\s+ee\)\s*\{\s*MainManager\.WriteError\(ee\)\s*;\s*\}') {
    throw "RemovePage must isolate and report collection-removal failures."
}
if ($removePage -notmatch '(?s)try\s*\{\s*if\s*\(MainManager\.WindowLayoutHost\s*!=\s*null\)\s*MainManager\.WindowLayoutHost\.CloseMdiChild\(page\)\s*;\s*\}\s*catch\s*\(Exception\s+ee\)\s*\{\s*MainManager\.WriteError\(ee\)\s*;\s*\}') {
    throw "RemovePage must isolate and report MDI-host close failures."
}
if ($removePage -notmatch '(?s)try\s*\{\s*page\.Dispose\(\)\s*;\s*\}\s*catch\s*\(Exception\s+ee\)\s*\{\s*MainManager\.WriteError\(ee\)\s*;\s*\}') {
    throw "RemovePage must still attempt Page disposal after earlier teardown failures."
}
# EditorPageCollection.Remove must not strand a Page if editor cleanup throws.
$editorPageCollectionPath = Join-Path $PSScriptRoot "..\Main\Docking\EditorPageCollection.cs"
$editorPageCollection = Get-Content -LiteralPath $editorPageCollectionPath -Raw
$collectionRemoveStart = $editorPageCollection.IndexOf("public new void Remove(Page value)")
if ($collectionRemoveStart -lt 0) {
    throw "Could not isolate EditorPageCollection.Remove for disposal validation."
}
$collectionRemove = $editorPageCollection.Substring($collectionRemoveStart)
if ($collectionRemove -notmatch 'if\s*\(\s*value\s*==\s*null\s*\|\|\s*!Items\.Contains\(value\)\s*\)') {
    throw "EditorPageCollection.Remove must preserve normal collection semantics for pages that are not members."
}
$requiredCollectionRemovePatterns = @(
    'value\.OnChange\s*-=\s*OnChangeValue',
    'var\s+editor\s*=\s*value\.Editor',
    'editor\.CleanUpEditor\(\)',
    'editor\.Dispose\(\)',
    'value\.SetEditorToNull\(\)',
    'base\.Remove\(value\)'
)
foreach ($pattern in $requiredCollectionRemovePatterns) {
    if (-not [regex]::IsMatch($collectionRemove, $pattern)) {
        throw "EditorPageCollection.Remove is missing required cleanup: $pattern"
    }
}
if ($collectionRemove -notmatch '(?s)try\s*\{\s*editor\.CleanUpEditor\(\)\s*;\s*\}\s*catch\s*\(System\.Exception\s+e\)\s*\{\s*Main\.Migrate\.MainManager\.WriteError\(e\)\s*;\s*\}') {
    throw "EditorPageCollection.Remove must catch and report editor cleanup failures before continuing."
}
if ($collectionRemove -notmatch '(?s)try\s*\{\s*editor\.Dispose\(\)\s*;\s*\}\s*catch\s*\(System\.Exception\s+e\)\s*\{\s*Main\.Migrate\.MainManager\.WriteError\(e\)\s*;\s*\}') {
    throw "EditorPageCollection.Remove must catch and report editor disposal failures before removing the Page."
}
$collectionCleanIndex = $collectionRemove.IndexOf("editor.CleanUpEditor()")
$collectionDisposeIndex = $collectionRemove.IndexOf("editor.Dispose()")
$collectionRemoveIndex = $collectionRemove.IndexOf("base.Remove(value)")
if ($collectionCleanIndex -lt 0 -or $collectionDisposeIndex -le $collectionCleanIndex -or
    $collectionRemoveIndex -le $collectionDisposeIndex) {
    throw "EditorPageCollection.Remove must attempt cleanup and disposal before removing the Page from the collection."
}

# Native ST/IL editors must participate in the same focus-driven Undo/Redo routing as
# the legacy graphical editors. Verify both focus transitions and symmetric cleanup.
$nativeTextualAdapterPath = Join-Path $PSScriptRoot "..\FFB\ST_IL\Editor\NativeTextualEditorAdapter.cs"
$nativeTextualAdapter = Get-Content -LiteralPath $nativeTextualAdapterPath -Raw
$requiredNativeTextualFocusPatterns = @(
    'Enter\s*\+=\s*FocusEntered\s*;',
    'Leave\s*\+=\s*FocusLeft\s*;',
    'MainManager\.Instance\.SetCurFocusedUndoableTo\(this\)',
    'MainManager\.Instance\.ClearCurFocusedUndoable\(\)',
    'Enter\s*-=\s*FocusEntered\s*;',
    'Leave\s*-=\s*FocusLeft\s*;'
)
foreach ($pattern in $requiredNativeTextualFocusPatterns) {
    if (-not [regex]::IsMatch($nativeTextualAdapter, $pattern)) {
        throw "NativeTextualEditorAdapter is missing required focus/Undo routing: $pattern"
    }
}

# The native Window menu uses stable command identifiers and the shared document host.
$mainManagerPath = Join-Path $PSScriptRoot "..\Main\Migrate\MainManager.cs"
$mainManager = Get-Content -LiteralPath $mainManagerPath -Raw
$windowCommandStart = $mainManager.IndexOf("private void ApplyBarItemClick(string barItemID)")
$windowCommandEnd = $mainManager.IndexOf("private void closeWindows()", $windowCommandStart)
if ($windowCommandStart -lt 0 -or $windowCommandEnd -le $windowCommandStart) {
    throw "Could not isolate MainManager.ApplyBarItemClick for native Window command validation."
}
$windowCommandHandler = $mainManager.Substring($windowCommandStart, $windowCommandEnd - $windowCommandStart)
$requiredWindowCommandIds = @(
    'case "NewHorizontalTabGroup":',
    'case "NewVerticalTabGroup":',
    'case "biWindowTileVertical":',
    'case "biWindowTileHorizental":',
    'case "biWindowCascade":',
    'case "biTabbedMDI":',
    'case "biCloseAllWindow":'
)
foreach ($commandId in $requiredWindowCommandIds) {
    if (-not $windowCommandHandler.Contains($commandId)) {
        throw "MainManager.ApplyBarItemClick is missing native Window command mapping: $commandId"
    }
}
$requiredWindowHandlerRoutes = @(
    'MainManager\.Instance\.DoOnBarClick\(WindowTabbedMdiCommandId\)',
    'MainManager\.Instance\.DoOnBarClick\(WindowCascadeCommandId\)',
    'MainManager\.Instance\.DoOnBarClick\(WindowTileHorizontalCommandId\)',
    'MainManager\.Instance\.DoOnBarClick\(WindowTileVerticalCommandId\)',
    'MainManager\.Instance\.DoOnBarClick\(WindowCloseAllCommandId\)'
)
foreach ($pattern in $requiredWindowHandlerRoutes) {
    if (-not [regex]::IsMatch($code, $pattern)) {
        throw "MainFormNew is missing a native Window command route: $pattern"
    }
}
$windowMenuStart = $code.IndexOf("void IMdiWindowLayoutHost.SelectMdiChildMenuItem(Form activeChild)")
$windowMenuEnd = $code.IndexOf("void IDockPanelLayoutHost.LoadDefaultDockLayout", $windowMenuStart)
if ($windowMenuStart -lt 0 -or $windowMenuEnd -le $windowMenuStart) {
    throw "Could not isolate the native Window menu document synchronization method."
}
$windowMenuSelection = $code.Substring($windowMenuStart, $windowMenuEnd - $windowMenuStart)
if ($windowMenuSelection -notmatch 'GetMdiChildren\(\)' -or
    $windowMenuSelection -notmatch 'ReferenceEquals\(document,\s*activeChild\)' -or
    $windowMenuSelection -notmatch 'nativeWindowMenu\.DropDownItems\.Add\(documentItem\)') {
    throw "The native Window menu must enumerate hosted documents and mark the active Form by identity."
}

# Native docking owns the visible theme. Do not keep styling the hidden Syncfusion bar manager.
$dockingStyleStart = $code.IndexOf("void IMdiWindowLayoutHost.SetDockingVisualStyle(DockingHostVisualStyle style)")
$dockingStyleEnd = $code.IndexOf("void IDockPanelLayoutHost.SetDockingOffice2007Theme", $dockingStyleStart)
if ($dockingStyleStart -lt 0 -or $dockingStyleEnd -le $dockingStyleStart) {
    throw "Could not isolate MainFormNew.SetDockingVisualStyle for native theme validation."
}
$dockingStyle = $code.Substring($dockingStyleStart, $dockingStyleEnd - $dockingStyleStart)
if ($dockingStyle -notmatch 'nativeDockPanelHost\.SetDockingVisualStyle\(style\)' -or
    $dockingStyle -match 'mainFrameBarManager1\.Style\s*=') {
    throw "Docking theme must be applied to the native host, not hidden Syncfusion bars."
}

# Command availability is driven by MainManager callbacks. Preserve every existing
# state-to-menu binding while the BarItem fields are replaced with native ToolStrip items.
$managerControlsStart = $code.IndexOf("private void SetMainManagerControls()")
$managerControlsEnd = $code.IndexOf("private static void MainPage_Closed", $managerControlsStart)
if ($managerControlsStart -lt 0 -or $managerControlsEnd -le $managerControlsStart) {
    throw "Could not isolate MainFormNew.SetMainManagerControls for command-state validation."
}
$managerControls = $code.Substring($managerControlsStart, $managerControlsEnd - $managerControlsStart)
$requiredMenuStateBindings = @(
    'SetExportToExcelEnabled\s*=\s*enabled\s*=>\s*\{[\s\S]*?SetNativeCommandEnabled\("biExportToExcel",\s*enabled\)',
    'SetImportFromExcelEnabled\s*=\s*enabled\s*=>\s*\{[\s\S]*?SetNativeCommandEnabled\("biImportFromExcel",\s*enabled\)',
    'SetSaveEnabled\s*=\s*enabled\s*=>\s*\{[\s\S]*?SetNativeCommandEnabled\("biSaveProject",\s*enabled\)',
    'SetSaveAsEnabled\s*=\s*enabled\s*=>\s*\{[\s\S]*?SetNativeCommandEnabled\("biSaveAs",\s*enabled\)',
    'SetPrintEnabled\s*=\s*enabled\s*=>\s*\{[\s\S]*?SetNativeCommandEnabled\("biPrint",\s*enabled\)',
    'SetBuildProjectEnabled\s*=\s*enabled\s*=>\s*\{[\s\S]*?SetNativeCommandEnabled\("biBuildProject",\s*enabled\)',
    'SetRebuildProjectEnabled\s*=\s*enabled\s*=>\s*\{[\s\S]*?SetNativeCommandEnabled\("biRebuildProject",\s*enabled\)',
    'SetCheckPageEnabled\s*=\s*enabled\s*=>\s*\{[\s\S]*?SetNativeCommandEnabled\("biCheckPage",\s*enabled\)',
    'SetCopyEnabled\s*=\s*enabled\s*=>\s*\{[\s\S]*?SetNativeCommandEnabled\("biCopy",\s*enabled\)',
    'SetPasteEnabled\s*=\s*enabled\s*=>\s*\{[\s\S]*?SetNativeCommandEnabled\("biPaste",\s*enabled\)',
    'SetCloseProjectEnabled\s*=\s*enabled\s*=>\s*\{[\s\S]*?SetNativeCommandEnabled\("biCloseProject",\s*enabled\)',
    'SetCancelLoadProjectVisible\s*=\s*visible\s*=>\s*\{[\s\S]*?SetNativeCommandVisible\("biCancelLoadProject",\s*visible\)',
    'SetCloseCurrentPageEnabled\s*=\s*enabled\s*=>\s*\{[\s\S]*?SetNativeCommandEnabled\("biCloseCurrentPage",\s*enabled\)',
    'SetOpenLocalProjectEnabled\s*=\s*enabled\s*=>\s*\{[\s\S]*?SetNativeCommandEnabled\("biOpenLocalProject",\s*enabled\)',
    'SetNewProjectEnabled\s*=\s*enabled\s*=>\s*\{[\s\S]*?SetNativeCommandEnabled\("biNewProject",\s*enabled\)',
    'MainManager\.WindowLayoutHost\s*=\s*this',
    'MainManager\.DockPanelHost\s*=\s*this'
)
foreach ($pattern in $requiredMenuStateBindings) {
    if (-not [regex]::IsMatch($managerControls, $pattern)) {
        throw "SetMainManagerControls is missing a required menu state/host binding: $pattern"
    }
}

if ($managerControls -match '(?i)\bbi[A-Z]\w*\.(Enabled|Visible)\s*=') {
    throw "MainManager command state must be routed through native ToolStrip controls."
}

# The current BodyTextual page factory creates the native ST/IL adapter.
# The retired Syncfusion CodeEditor is intentionally excluded from the PCE build.
$legacyProjectPath = Join-Path $PSScriptRoot "..\PCE_1.csproj"
$legacyProject = Get-Content -LiteralPath $legacyProjectPath -Raw
$windowsPathSeparatorPattern = [regex]::Escape([string][char]92)
$legacyCodeEditorCompilePattern = '(?i)<Compile Include="FFB' + $windowsPathSeparatorPattern +
    'ST_IL' + $windowsPathSeparatorPattern + 'Editor' + $windowsPathSeparatorPattern + 'CodeEditor\.cs"'
$nativeTextualAdapterCompilePattern = '(?i)<Compile Include="FFB' + $windowsPathSeparatorPattern +
    'ST_IL' + $windowsPathSeparatorPattern + 'Editor' + $windowsPathSeparatorPattern + 'NativeTextualEditorAdapter\.cs"'
if ($legacyProject -match $legacyCodeEditorCompilePattern) {
    throw "The retired Syncfusion CodeEditor must not be compiled into PCE."
}
if ($legacyProject -notmatch $nativeTextualAdapterCompilePattern) {
    throw "The native ST/IL editor adapter must remain compiled into PCE."
}
$bodyTextualPath = Join-Path $PSScriptRoot "..\FFB\ST_IL\BodyTextual.cs"
$bodyTextual = Get-Content -LiteralPath $bodyTextualPath -Raw
$bodyPageStart = $bodyTextual.IndexOf("public override Page GetPage()")
$bodyPageEnd = $bodyTextual.IndexOf("public override void RenameVariableInstances", $bodyPageStart)
if ($bodyPageStart -lt 0 -or $bodyPageEnd -le $bodyPageStart) {
    throw "Could not isolate BodyTextual.GetPage for native ST/IL adapter validation."
}
$bodyPageFactory = $bodyTextual.Substring($bodyPageStart, $bodyPageEnd - $bodyPageStart)
$requiredNativeTextualFactoryPatterns = @(
    'new\s+NativeTextualEditorAdapter\s*\(\s*this',
    'Page\.Editor\s*=\s*Editor',
    'Page\.Editor\.PropertyGrid\s*=\s*MainManager\.PropertyGrid',
    'EditorBase\s*=\s*Page\.Editor'
)
foreach ($pattern in $requiredNativeTextualFactoryPatterns) {
    if (-not [regex]::IsMatch($bodyPageFactory, $pattern)) {
        throw "BodyTextual.GetPage is missing required native editor factory behavior: $pattern"
    }
}

$requiredNativeDocumentHostPatterns = @(
    'SetNativeDocumentHost\(new\s+NativeDocumentHost\(MainManager\.DesktopManager\.DocumentLayout\)\)',
    'private\s+NativeDocumentHost\s+nativeDocumentHost\s*;',
    'bool\s+IMdiWindowLayoutHost\.IsNativeDocumentHostActive[\s\S]*?return\s+nativeDocumentHost\s*!=\s*null',
    'nativeDocumentHost\.ActiveDocumentChanged\s*\+=\s*NativeDocumentHost_ActiveDocumentChanged',
    'nativeDocumentHost\.ActiveDocumentChanged\s*-=\s*NativeDocumentHost_ActiveDocumentChanged',
    'void\s+IMdiWindowLayoutHost\.HostMdiChild\(Form\s+child\)[\s\S]*?nativeDocumentHost\.AddDocument\(child\)',
    'Form\[\]\s+IMdiWindowLayoutHost\.GetMdiChildren\(\)[\s\S]*?nativeDocumentHost\.GetDocuments\(\)',
    'Form\s+IMdiWindowLayoutHost\.GetActiveMdiChild\(\)[\s\S]*?nativeDocumentHost\.ActiveDocument',
    'bool\s+IMdiWindowLayoutHost\.CloseMdiChild\(Form\s+child\)[\s\S]*?nativeDocumentHost\.RequestDocumentClose\(child\)',
    'bool\s+IMdiWindowLayoutHost\.CloseAllMdiChildren\(\)[\s\S]*?nativeDocumentHost\.CloseAllDocuments\(\)',
    'SetNativeDocumentHost\(null\)[\s\S]*?host\.Dispose\(\)'
)
foreach ($pattern in $requiredNativeDocumentHostPatterns) {
    if (-not [regex]::IsMatch($code, $pattern)) {
        throw "MainFormNew is missing required native document-host lifecycle behavior: $pattern"
    }
}
$mainFormCode = [regex]::Replace($code, '/\*.*?\*/|//[^\r\n]*', '', [System.Text.RegularExpressions.RegexOptions]::Singleline)
$designerCode = [regex]::Replace($designer, '/\*.*?\*/|//[^\r\n]*', '', [System.Text.RegularExpressions.RegexOptions]::Singleline)
if ($mainFormCode -match '(?i)Syncfusion\.|\b(?:BarItem|ParentBarItem|MainFrameBarManager|TabbedMDIManager|DockingManager)\b') {
    throw "MainFormNew runtime code must remain independent of Syncfusion shell types."
}
if ($designerCode -match '(?i)Syncfusion\.|\b(?:BarItem|ParentBarItem|MainFrameBarManager|TabbedMDIManager|DockingManager)\b') {
    throw "MainFormNew Designer must remain independent of Syncfusion shell types."
}
$xpMenusDesignerCount = ([regex]::Matches($designerCode, 'XPMenus')).Count
$xpMenusRuntimeCount = ([regex]::Matches($mainFormCode, 'XPMenus')).Count

Write-Host "MainFormNew designer event bindings: $($designerEventMatches.Count + $formEventMatches.Count)"
Write-Host "XPMenus references in Designer: $xpMenusDesignerCount"
Write-Host "XPMenus/type references in runtime code: $xpMenusRuntimeCount"

if ($missing.Count -gt 0) {
    Write-Error "Found $($missing.Count) designer event handler(s) with no matching method reference in MainFormNew.cs:"
    $missing | Format-Table -AutoSize | Out-String | Write-Host
    exit 1
}

Write-Host "All designer event handlers, native menu bindings, and document-host lifecycle guards passed."
exit 0

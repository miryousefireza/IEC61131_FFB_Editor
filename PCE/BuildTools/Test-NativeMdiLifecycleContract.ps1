[CmdletBinding()]
param(
    [string]$DesktopManagerPath = (Join-Path $PSScriptRoot "..\Main\Docking\DesktopManager.cs"),
    [string]$MainFormPath = (Join-Path $PSScriptRoot "..\Main\Migrate\MainFormNew.cs"),
    [string]$MainManagerPath = (Join-Path $PSScriptRoot "..\Main\Migrate\MainManager.cs"),
    [string]$DocumentLayoutStorePath = (Join-Path $PSScriptRoot "..\Main\Docking\DocumentGroupLayoutStore.cs"),
    [string]$BodyContainerPath = (Join-Path $PSScriptRoot "..\Interfaces\BodyContainer.cs"),
    [string]$ProjectImportPath = (Join-Path $PSScriptRoot "..\ProjectExplorer\XmlTreeNodeType\Project.cs"),
    [string]$NativeDocumentHostPath = (Join-Path $PSScriptRoot "..\Main\Docking\NativeDocumentHost.cs")
)

$ErrorActionPreference = "Stop"

foreach ($path in @($DesktopManagerPath, $MainFormPath, $MainManagerPath, $DocumentLayoutStorePath, $BodyContainerPath, $ProjectImportPath, $NativeDocumentHostPath)) {
    if (-not (Test-Path -LiteralPath $path -PathType Leaf)) {
        throw "Required source file was not found: $path"
    }
}

$desktop = Get-Content -LiteralPath $DesktopManagerPath -Raw
$mainForm = Get-Content -LiteralPath $MainFormPath -Raw
$manager = Get-Content -LiteralPath $MainManagerPath -Raw
$layoutStore = Get-Content -LiteralPath $DocumentLayoutStorePath -Raw
$bodyContainer = Get-Content -LiteralPath $BodyContainerPath -Raw
$projectImport = Get-Content -LiteralPath $ProjectImportPath -Raw
$nativeDocumentHostSource = Get-Content -LiteralPath $NativeDocumentHostPath -Raw

function Get-SourceSection {
    param([string]$Source, [string]$StartMarker, [string]$EndMarker, [string]$SectionName)

    $start = $Source.IndexOf($StartMarker, [StringComparison]::Ordinal)
    if ($start -lt 0) { throw "Could not locate start of $SectionName." }

    $end = $Source.IndexOf($EndMarker, $start + $StartMarker.Length, [StringComparison]::Ordinal)
    if ($end -le $start) { throw "Could not locate end of $SectionName." }

    return $Source.Substring($start, $end - $start)
}

function Assert-Pattern {
    param([string]$Source, [string]$Pattern, [string]$FailureMessage)
    if (-not [regex]::IsMatch($Source, $Pattern)) { throw $FailureMessage }
}

# A native-host shutdown must be visible to the existing PageClosing bypass,
# while the legacy main-form shutdown flag remains authoritative during shell teardown.
Assert-Pattern $mainForm 'private NativeDocumentHost nativeDocumentHost\s*;' "MainFormNew must retain the native document-host shutdown bridge."
if ($mainForm -match 'LockHostedFormForMdiChanges' -or $mainManager -match 'LockHostedFormForMdiChanges') {
    throw "The obsolete XPMenus hosted-form lock must not remain after removal of all legacy bars and menu items."
}
Assert-Pattern $mainForm 'closingDocumentsForMainWindowShutdown\s*\|\|[\s\S]*?nativeDocumentHost\s*!=\s*null\s*&&\s*nativeDocumentHost\.IsShuttingDown' "PageClosing must observe both legacy shell shutdown and native document-host shutdown."

# The real Page form is hosted, not replaced by a proxy document.
$showEditor = Get-SourceSection -Source $desktop -StartMarker "private static void ShowEditor(Page editorPage, Form mainPage)" -EndMarker "internal static void ShowEditor(Page editorPage)" -SectionName "DesktopManager.ShowEditor"
Assert-Pattern $showEditor 'editorPage\.TopLevel\s*=\s*false\s*;' "ShowEditor must make the existing Page form embeddable."
Assert-Pattern $showEditor 'editorPage\.MdiParent\s*=\s*mainPage\s*;' "ShowEditor must parent the existing Page form to the main host."
Assert-Pattern $showEditor 'form\.Activate\(\)' "ShowEditor must activate the existing document instance."
Assert-Pattern $showEditor 'MainManager\.WindowLayoutHost\?\.SelectMdiChildTab\(form\)' "ShowEditor must select the exact existing document through the host."
Assert-Pattern $showEditor 'editorPage\.Show\(\)' "ShowEditor must show a new document page."

# Document layout identity must come from the BodyContainer UID,
# never from mutable captions, names, or a POU-only identity.
$documentIdentity = Get-SourceSection -Source $desktop -StartMarker "internal static bool TryGetDocumentLayoutKey(Page page, out string key)" -EndMarker "public void OpenEditor(Page page, string newClickedPath, FBInstance parentFB)" -SectionName "DesktopManager stable document identity"
Assert-Pattern $documentIdentity 'page\s*==\s*null' "Document identity must tolerate a null Page."
Assert-Pattern $documentIdentity 'page\.Editor\s*==\s*null' "Document identity must reject Pages without an editor."
Assert-Pattern $documentIdentity 'page\.Editor\.BodyBase\s*==\s*null' "Document identity must reject Pages without a Body."
Assert-Pattern $documentIdentity 'page\.Editor\.BodyBase\.Parent\s*==\s*null' "Document identity must reject Pages without a BodyContainer owner."
Assert-Pattern $documentIdentity 'BodyBase\.Parent\.ExistingUId' "Document identity must use only an already-persisted BodyContainer UID."
Assert-Pattern $documentIdentity 'body-container:' "Document identity must namespace BodyContainer keys."
if ($documentIdentity -match 'BodyBase\.Parent\.UId\b|key\s*=\s*page\.Text|key\s*=\s*page\.Editor\.BodyBase\.BodyName|PouFarinehType\.Guid') { throw "Document identity must not create a UID or fall back to mutable captions, names, or POU-only identifiers." }

# A close request must pass through PageClosing and may be cancelled.
$pageClosing = Get-SourceSection -Source $desktop -StartMarker "public void PageClosing(object sender, CancelEventArgs e)" -EndMarker "private void PageClosed(object sender, EventArgs e)" -SectionName "DesktopManager.PageClosing"
Assert-Pattern $pageClosing 'FormClosingEventArgs' "PageClosing must retain the WinForms close-reason contract."
Assert-Pattern $pageClosing 'CloseReason\.MdiFormClosing' "PageClosing must distinguish parent MDI shutdown from individual document close."
Assert-Pattern $pageClosing 'e\.Cancel\s*=\s*true' "PageClosing must be able to cancel a document close."
Assert-Pattern $pageClosing 'MainManager\.SaveProject\(false\)' "PageClosing must preserve dependent-change project-save behavior."
Assert-Pattern $pageClosing 'undoable\.Undo\(\)' "PageClosing must preserve targeted dependent tree undo."

# Post-close cleanup belongs to PageClosed and only runs after a successful close.
# It must not issue a second Form.Close request for the already-closed Page.
$pageClosed = Get-SourceSection -Source $desktop -StartMarker "private void PageClosed(object sender, EventArgs e)" -EndMarker "public static void TestShowBlock()" -SectionName "DesktopManager.PageClosed"
Assert-Pattern $pageClosed 'RemovePage\(page,\s*/\*dialogResult == DialogResult\.Yes\*/false,\s*false\)' "PageClosed must request cleanup without repeating the host close."
Assert-Pattern $pageClosed 'undoable\.UndoManager\.ClearStack\(\)' "PageClosed must clear the closed document Undo stack."
if ($pageClosed -match 'CloseMdiChild|\.Close\s*\(') { throw "PageClosed must not issue a second close request after FormClosed." }

# Explicit SaveAndClosePage still asks the host to close; post-close cleanup does not.
Assert-Pattern $desktop 'RemovePage\(page,\s*true,\s*true\)' "SaveAndClosePage must retain the explicit host-close path."
$removePage = Get-SourceSection -Source $desktop -StartMarker "private void RemovePage(Page page, bool save, bool closeHostedChild)" -EndMarker "private void SetEditorChangedListener" -SectionName "DesktopManager.RemovePage"
$hostCloseIndex = $removePage.IndexOf("MainManager.WindowLayoutHost.CloseMdiChild(page)", [StringComparison]::Ordinal)
$pageDisposeIndex = $removePage.IndexOf("page.Dispose()", [StringComparison]::Ordinal)
$hostConditionIndex = $removePage.IndexOf("if (closeHostedChild)", [StringComparison]::Ordinal)
if ($hostConditionIndex -lt 0 -or $hostCloseIndex -le $hostConditionIndex -or $pageDisposeIndex -le $hostCloseIndex) { throw "RemovePage must conditionally request host close before disposal." }
Assert-Pattern $removePage 'page\.Closing\s*-\s*=\s*PageClosing' "RemovePage must detach the PageClosing handler during teardown."
Assert-Pattern $removePage 'page\.Closed\s*-\s*=\s*PageClosed' "RemovePage must detach the PageClosed handler during teardown."

# The host close operation must use Form.Close(), not Dispose().
$closeMdiChild = Get-SourceSection -Source $mainForm -StartMarker "bool IMdiWindowLayoutHost.CloseMdiChild(Form child)" -EndMarker "void IMdiWindowLayoutHost.SelectMdiChildTab(Form child)" -SectionName "MainFormNew.CloseMdiChild"
Assert-Pattern $closeMdiChild 'if\s*\(child\s*==\s*null\)' "CloseMdiChild must tolerate a null form."
Assert-Pattern $closeMdiChild 'GetMdiChildren\(\)' "CloseMdiChild must enumerate documents through the host facade."
Assert-Pattern $closeMdiChild 'mdiChild\s*==\s*child' "CloseMdiChild must identify the exact form instance."
Assert-Pattern $closeMdiChild 'mdiChild\.Close\(\)' "CloseMdiChild must use the normal cancellable Form.Close lifecycle."
if ($closeMdiChild -match '\.Dispose\s*\(') { throw "CloseMdiChild must not bypass FormClosing by disposing the child directly." }

Assert-Pattern $mainForm 'child\.MdiParent\s*!=\s*this' "SelectMdiChildTab must reject forms not hosted by this MDI parent."
Assert-Pattern $mainForm 'child\.Activate\(\)' "SelectMdiChildTab must activate the exact child form."

# Project import must enumerate documents through the shell-neutral host,
# not through the concrete Syncfusion TabbedMDIManager singleton.
Assert-Pattern $projectImport 'MainManager\.WindowLayoutHost\?\.GetMdiChildren\(\)' "Project import must snapshot open documents through IMdiWindowLayoutHost."
if ($projectImport -match 'MainManager\.tabbedMDIManager') { throw "Project import must not access the Syncfusion TabbedMDIManager directly." }

# Window menu layout commands are part of the migration contract. A native host
# must map these commands to a defined tab-group layout instead of silently dropping them.
$windowCommands = Get-SourceSection -Source $manager -StartMarker "private void ApplyBarItemClick(string barItemID)" -EndMarker "private void closeWindows()" -SectionName "MainManager window layout commands"
Assert-Pattern $windowCommands 'case "biWindowTileVertical"[\s\S]*?WindowLayoutHost\.LayoutMdi\(MdiLayout\.TileVertical\)' "Tile Vertical must remain routed through the shell-neutral window host."
Assert-Pattern $windowCommands 'case "biWindowTileHorizental"[\s\S]*?WindowLayoutHost\.LayoutMdi\(MdiLayout\.TileHorizontal\)' "Tile Horizontal must remain routed through the shell-neutral window host."
Assert-Pattern $windowCommands 'case "biWindowCascade"[\s\S]*?WindowLayoutHost\.LayoutMdi\(MdiLayout\.Cascade\)' "Cascade must remain routed through the shell-neutral window host."
Assert-Pattern $windowCommands 'case "biTabbedMDI"[\s\S]*?WindowLayoutHost\?\.AttachToMdiContainer\(\)' "The tabbed-document command must remain represented in the host contract until its native behavior is defined."

# Shutdown snapshots the child list before detach, then closes the stable snapshot.
# A canceled child close must cancel the main window close and resume layout persistence.
$mainFormClosing = Get-SourceSection -Source $mainForm -StartMarker "private void MainFormNew_FormClosing(object sender, FormClosingEventArgs e)" -EndMarker "private void MainFormNew_FormClosed" -SectionName "MainFormNew.FormClosing"
Assert-Pattern $mainFormClosing 'if\s*\(!DoMainPageClosing\(\)\)\s*e\.Cancel\s*=\s*true' "A canceled native document close must cancel the main-window close."
$shutdown = Get-SourceSection -Source $mainForm -StartMarker "private bool DoMainPageClosing()" -EndMarker "private void biFileExit_Click" -SectionName "MainFormNew.DoMainPageClosing"
Assert-Pattern $shutdown 'nativeDocumentHost\s*!=\s*null\s*&&\s*!nativeDocumentHost\.CloseAllDocuments\(\)' "Shutdown must detect a canceled native document close."
Assert-Pattern $shutdown 'if\s*\(nativeDocumentHost\s*!=\s*null\s*&&\s*!nativeDocumentHost\.CloseAllDocuments\(\)\)\s*\{\s*DesktopManager\.Instance\.ResumeDocumentLayoutPersistence\(\)\s*;\s*DesktopManager\.Instance\.SaveDocumentLayoutState\(\)\s*;\s*return\s+false\s*;\s*\}' "A canceled child close must resume and persist the surviving document layout before canceling main-window shutdown."
Assert-Pattern $shutdown 'return\s+true\s*;' "Shutdown must report success only after every native document has closed."
Assert-Pattern $shutdown 'DesktopManager\.Instance\.ResumeDocumentLayoutPersistence\(\)' "A canceled or failed shutdown must resume document-layout persistence."
Assert-Pattern $shutdown 'DesktopManager\.Instance\.SaveDocumentLayoutState\(\)' "A canceled or failed shutdown must persist the surviving document layout."
Assert-Pattern $shutdown 'catch\s*\(Exception\s+e\)[\s\S]*?ResumeDocumentLayoutPersistence\(\)[\s\S]*?SaveDocumentLayoutState\(\)[\s\S]*?return\s+false' "A failed native document close must leave the main window open and restore persistence."
if ($shutdown -match 'DetachFromMdiContainer') {
    throw "Native shutdown must not detach a legacy MDI manager."
}


# Internal cleanup is a separate, intentional path: ClosePage is used for
# temporary compatibility-save pages and saved-page eviction. It must not
# be converted into a user Form.Close request with PageClosing prompts.
# Document group model membership must follow the actual Page object lifecycle.
$activation = Get-SourceSection -Source $manager -StartMarker "internal void OnMdiChildActivate(object sender, EventArgs e)" -EndMarker "internal static void DoBindToServerClicked()" -SectionName "MainManager.OnMdiChildActivate"
Assert-Pattern $activation 'DesktopManager\.Instance\.ActivateDocumentLayoutPage\(ActiveMdiChild\s+as\s+Page\)' "MDI tab activation must update the document-group model using the exact active Page."
Assert-Pattern $activation 'DoMdiChildActivated\(ActiveMdiChild\)' "Changing the active document must continue synchronizing document-dependent panes and editor toolbars."
Assert-Pattern $manager 'void SelectMdiChildMenuItem\(Form activeChild\)' "The Window menu selection contract must receive the exact active Form instance."
$windowMenuSelection = Get-SourceSection -Source $mainForm -StartMarker "void IMdiWindowLayoutHost.SelectMdiChildMenuItem(Form activeChild)" -EndMarker "void IDockPanelLayoutHost.LoadDefaultDockLayout" -SectionName "MainFormNew exact Window menu selection"
Assert-Pattern $windowMenuSelection 'ReferenceEquals\(document,\s*activeChild\)' "The native Window menu must check the exact active Form, not compare potentially duplicated captions."
if ($windowMenuSelection -match 'document\.Text\s*==') { throw "The native Window menu must not infer active document identity from captions." }
Assert-Pattern $activation 'WindowLayoutHost\?\.SelectMdiChildMenuItem\(ActiveMdiChild\)' "Changing the active document must continue updating the native Window menu selection using exact Form identity."

$nativeDocumentTheme = Get-SourceSection -Source $mainForm -StartMarker "void IMdiWindowLayoutHost.SetDockingVisualStyle(DockingHostVisualStyle style)" -EndMarker "void IDockPanelLayoutHost.SetDockingOffice2007Theme" -SectionName "MainFormNew native document theme bridge"
Assert-Pattern $nativeDocumentTheme 'nativeDocumentHost\.SetDockingVisualStyle\(nativeStyle\)' "An active native document host must receive the selected docking visual style."
Assert-Pattern $mainForm 'SetNativeDocumentHost\(new NativeDocumentHost\(MainManager\.DesktopManager\.DocumentLayout\)\)' "MainFormNew must activate NativeDocumentHost using the shared document layout model."
$nativeEventOwnership = Get-SourceSection -Source $mainForm -StartMarker "internal void SetNativeDocumentHost(NativeDocumentHost host)" -EndMarker "void IMdiWindowLayoutHost.SubscribeMdiChildActivate" -SectionName "MainFormNew native host event ownership"
Assert-Pattern $nativeEventOwnership 'nativeDocumentHost\.ActiveDocumentChanged\s*-=\s*NativeDocumentHost_ActiveDocumentChanged' "Replacing the native document host must detach the old event subscription."
Assert-Pattern $nativeEventOwnership 'nativeDocumentHost\.ActiveDocumentChanged\s*\+=\s*NativeDocumentHost_ActiveDocumentChanged' "Assigning a native document host must subscribe its active-document event."
Assert-Pattern $nativeEventOwnership 'documentSurface\s+as\s+MdiClient|control\s+is\s+MdiClient' "The native document host must locate the existing MDI client workspace before positioning its overlay surface."
Assert-Pattern $mainForm 'protected override void OnHandleCreated\(EventArgs e\)[\s\S]*?SetNativeDocumentHost\(nativeDocumentHost\)' "Native document hosting must rebind after WinForms creates the MDI client handle."
Assert-Pattern $mainForm 'SetNativeDocumentHost\(null\)[\s\S]*?host\.Dispose\(\)' "FormClosed must unsubscribe the native document event before disposing the host."

Assert-Pattern $nativeDocumentTheme 'nativeDockPanelHost\.SetDockingVisualStyle\(style\)' "The native dock panes must continue receiving the selected visual style."
Assert-Pattern $nativeDocumentHostSource 'public void SetDockingVisualStyle\(NativeDocumentVisualStyle style\)' "NativeDocumentHost must implement native document tab styling."
Assert-Pattern $nativeDocumentHostSource 'public void SetDockingOffice2007Theme\(NativeDocumentOffice2007Theme theme\)' "NativeDocumentHost must support the shared Office 2007 theme palette."
Assert-Pattern $nativeDocumentHostSource 'ControlPaint\.Dark\(BackColor\)' "Native document tab borders must derive from the active native theme."
Assert-Pattern $nativeDocumentHostSource 'ControlPaint\.Light\(BackColor\)' "Selected native document tabs must remain distinguishable in light and dark themes."
Assert-Pattern $nativeDocumentHostSource 'DrawCloseGlyph\(e\.Graphics,\s*GetCloseButtonBounds\(e\.Index\),\s*ForeColor\)' "Native tab close glyphs must use the active theme foreground color."

$restoreBridge = Get-SourceSection -Source $mainForm -StartMarker "void IMdiWindowLayoutHost.RestoreTabGroupStates()" -EndMarker "void IDockPanelLayoutHost.SaveDockLayout" -SectionName "MainFormNew document group restore bridge"
Assert-Pattern $restoreBridge 'nativeDocumentHost\.RefreshLayout\(\)' "Native document restore must rebuild from the shared document-group model."
$officeThemeBridge = Get-SourceSection -Source $mainForm -StartMarker "void IDockPanelLayoutHost.SetDockingOffice2007Theme(DockingHostOffice2007Theme theme)" -EndMarker "void IMdiWindowLayoutHost.SelectMdiChildMenuItem" -SectionName "MainFormNew Office 2007 theme bridge"
Assert-Pattern $officeThemeBridge 'nativeDocumentHost\.SetDockingOffice2007Theme\(nativeTheme\)' "Office 2007 theme changes must reach the native document host."
Assert-Pattern $mainForm 'foreach\s*\(Form mdiChild in \(\(IMdiWindowLayoutHost\)this\)\.GetMdiChildren\(\)\)' "Cursor propagation must enumerate the active document host rather than the legacy MDI manager."


Assert-Pattern $activation 'mdiChildren\.Length\s*==\s*0[\s\S]*?variableBrowser1\.Clear\(\)' "Closing the last document must continue clearing the variable browser."
if ($activation -match 'SetCurFocusedUndoableTo|ClearCurFocusedUndoable') { throw "MDI activation must not replace the focus-based Undo/Redo ownership contract." }
Assert-Pattern $manager 'public\s+Form\s+ActiveMdiChild\s*\{\s*get\s*\{\s*return\s+WindowLayoutHost\?\.GetActiveMdiChild\(\);\s*\}\s*\}' "Legacy commands must resolve the active document through the shell-neutral host contract."
$closeCommand = Get-SourceSection -Source $manager -StartMarker "private void ApplyBarItemClick(string barItemID)" -EndMarker "private void " -SectionName "MainManager.ApplyBarItemClick"
Assert-Pattern $closeCommand 'case\s+"Close":\s*\{[\s\S]*?WindowLayoutHost\.CloseMdiChild\(activeDocument\)' "The Close command must request the active document close through the host contract."
if ($closeCommand -match 'case\s+"Close":[\s\S]*?ActiveMdiChild\.Close\s*\(') {
    throw "The Close command must not bypass the host's cancellable Form.Close lifecycle."
}
$openEditor = Get-SourceSection -Source $desktop -StartMarker "public void OpenEditor(Page page, string newClickedPath, FBInstance parentFB)" -EndMarker "public void PageClosing(object sender, CancelEventArgs e)" -SectionName "DesktopManager.OpenEditor"
Assert-Pattern $openEditor 'RegisterDocumentLayoutPage\(page\)' "OpenEditor must register/activate the real Page in the document group model."
Assert-Pattern $desktop 'private readonly DocumentGroupLayoutModel documentLayout' "DesktopManager must own one document layout model."
Assert-Pattern $desktop 'internal DocumentGroupLayoutModel DocumentLayout' "The future native host must consume the same lifecycle model."
Assert-Pattern $desktop 'private PendingDocumentGroupLayoutRestore pendingDocumentLayoutRestore' "DesktopManager must retain the pending restore handle while Pages are opened incrementally."
Assert-Pattern $desktop 'internal void BeginDocumentLayoutRestore\(DocumentGroupLayoutState state\)' "The native host must be able to begin restoring the saved group topology before Pages exist."
$registerPage = Get-SourceSection -Source $desktop -StartMarker "private void RegisterDocumentLayoutPage(Page page)" -EndMarker "private void RemoveDocumentLayoutPage(Page page)" -SectionName "DesktopManager delayed Page registration"
Assert-Pattern $registerPage 'TryGetDocumentLayoutKey\(page,\s*out documentKey\)' "Delayed Page registration must resolve the stable BodyContainer key."
Assert-Pattern $registerPage 'TryRegisterRestoredDocument\(pendingDocumentLayoutRestore,\s*documentKey,\s*page\)' "Open Page instances must be assigned to their saved document groups."
Assert-Pattern $registerPage 'pendingDocumentLayoutRestore\.IsComplete' "The pending restore handle must be released after all saved documents are registered."
Assert-Pattern $desktop 'documentLayout\.ActiveGroupChanged\s*\+=\s*OnDocumentLayoutChanged' "DesktopManager must persist active-group changes."
Assert-Pattern $desktop 'documentLayout\.ActiveDocumentChanged\s*\+=\s*OnDocumentLayoutChanged' "DesktopManager must persist active-document changes."
Assert-Pattern $desktop 'documentLayout\.DocumentMembershipChanged\s*\+=\s*OnDocumentLayoutChanged' "DesktopManager must persist document membership changes."
Assert-Pattern $desktop 'DocumentGroupLayoutStore\.Save\(MainManager\.CurrentProject\.FileName,\s*state\)' "DesktopManager must persist layout state under the exact active project file identity."
Assert-Pattern $desktop 'String\.IsNullOrWhiteSpace\(MainManager\.CurrentProject\.FileName\)' "Layout persistence must wait for a stable project file path."
Assert-Pattern $desktop 'pendingDocumentLayoutRestore\s*!=\s*null' "Document persistence must wait for delayed restore registration to finish."
$restorePages = Get-SourceSection -Source $desktop -StartMarker "internal void RestorePendingDocumentPages()" -EndMarker "private void OnDocumentLayoutChanged" -SectionName "DesktopManager automatic saved Page restoration"
Assert-Pattern $restorePages 'BlockDepository\.Instance\.DefaultDevicePous' "Saved document keys must be resolved against the loaded project's POU model."
Assert-Pattern $restorePages 'container\.ExistingUId' "Restore lookup must use already-persisted BodyContainer UIDs."
Assert-Pattern $restorePages 'container\.Body\.GetPage\(\)' "Saved documents must be recreated as their actual Page Forms."
Assert-Pattern $restorePages 'OpenEditor\(page,\s*String\.Empty,\s*null\)' "Restored Page Forms must use the existing DesktopManager lifecycle."
Assert-Pattern $restorePages 'CompleteRestoreSkippingMissing' "Deleted or unavailable saved documents must be skipped without removing their groups."
Assert-Pattern $restorePages 'SelectMdiChildTab\(activePage\)' "The saved active Page must be selected after restore."
Assert-Pattern $layoutStore 'DtdProcessing\s*=\s*DtdProcessing\.Prohibit' "Layout persistence must reject DTD declarations."
Assert-Pattern $layoutStore 'XmlResolver\s*=\s*null' "Layout persistence must disable external XML resolution."
Assert-Pattern $layoutStore 'File\.Replace\(temporaryPath,\s*path,\s*null\)' "Layout persistence must replace files atomically."
Assert-Pattern $layoutStore 'DocumentGroupLayoutNodeSnapshot' "Layout persistence must serialize and restore split topology."
Assert-Pattern $layoutStore 'Path\.Combine\(projectDirectory,\s*projectName\s*\+\s*FileSuffix\)' "Layout persistence must be scoped to the exact project file name."
Assert-Pattern $bodyContainer 'internal string ExistingUId' "Restore lookup must read an existing UID without generating new IDs."
Assert-Pattern $layoutStore 'DocumentGroup|Document' "Layout persistence must include group and document records."
$projectOpen = Get-SourceSection -Source $manager -StartMarker "public static bool OpenProject(string filePath)" -EndMarker "private static bool isLargeProject" -SectionName "MainManager project-scoped document layout restore"
Assert-Pattern $projectOpen 'CurrentProject\.LoadProject\(filePath,\s*doc\)' "Document layout restore must wait until the current project identity is known."
Assert-Pattern $projectOpen 'DocumentGroupLayoutStore\.Load\(CurrentProject\.FileName\)' "Project opening must load its own saved document layout."
Assert-Pattern $projectOpen 'BeginDocumentLayoutRestore\(savedLayout\)' "Project opening must initialize delayed Page restore."
Assert-Pattern $projectOpen 'ResetDocumentLayoutForProject\(\)' "Projects without saved layout must start with an empty document layout."
$loadWorker = Get-SourceSection -Source $manager -StartMarker "private static void LoadPouUsingThread()" -EndMarker "public static void DoCancelLoad()" -SectionName "MainManager post-load Page restoration"
Assert-Pattern $loadWorker 'CurrentProject\.LoadUnloadedPous\(\)' "Saved Page restoration must wait until unloaded project Pous have been loaded."
Assert-Pattern $loadWorker 'projectModelLoadCompleted\s*=\s*true' "Automatic document restore must run only after the complete project model load succeeds."
Assert-Pattern $loadWorker 'BeginInvokeOnMainWindow\(' "Saved Page Forms must be created on the UI thread after project loading."
Assert-Pattern $loadWorker 'RestorePendingDocumentPages' "The project load worker must invoke automatic saved Page restoration."
$saveProject = Get-SourceSection -Source $manager -StartMarker "public static void SaveProject(bool changeCursor,bool SaveDIS=true)" -EndMarker "public static void WaitCursor()" -SectionName "MainManager project and layout save ordering"
Assert-Pattern $saveProject 'SaveDocumentLayoutState\(\)' "Project save must persist the layout after project XML has stored lazy BodyContainer UIDs."
$projectSerializationIndex = $saveProject.IndexOf("Save(fileName,SaveDIS)")
$layoutPersistenceIndex = $saveProject.IndexOf("SaveDocumentLayoutState")
if ($projectSerializationIndex -lt 0 -or $layoutPersistenceIndex -le $projectSerializationIndex) {
    throw "Document layout must be saved after project serialization so BodyContainer UIDs are durable."
}
$newProject = Get-SourceSection -Source $manager -StartMarker "public static void DoNewProjectClicked()" -EndMarker "internal void UpdateFormCaption()" -SectionName "MainManager new project layout initialization"
Assert-Pattern $newProject 'ResumeDocumentLayoutPersistence\(\)' "Creating a new project must resume layout persistence after any previous project close."
Assert-Pattern $newProject 'ResetDocumentLayoutForProject\(\)' "A new project must not inherit the previous project's document groups."
$closeProject = Get-SourceSection -Source $manager -StartMarker "private static void CloseProjectResetIDE()" -EndMarker "private readonly PCEEventLogger" -SectionName "MainManager project close layout persistence"
Assert-Pattern $closeProject 'SaveDocumentLayoutState\(\)' "The current project's document layout must be saved before project teardown."
Assert-Pattern $closeProject 'SuspendDocumentLayoutPersistence\(\)' "Project teardown must not overwrite the saved layout while Pages are disposed."

$shutdown = Get-SourceSection -Source $mainForm -StartMarker "private bool DoMainPageClosing()" -EndMarker "private void biFileExit_Click" -SectionName "MainFormNew.DoMainPageClosing"
Assert-Pattern $shutdown 'SuspendDocumentLayoutPersistence\(\)' "Shutdown must prevent child teardown events from overwriting the pre-close document layout snapshot."

$pagesProperty = Get-SourceSection -Source $desktop -StartMarker "public EditorPageCollection Pages" -EndMarker "internal DocumentGroupLayoutModel DocumentLayout" -SectionName "DesktopManager.Pages registry replacement"
Assert-Pattern $pagesProperty 'ReferenceEquals\(pages,\s*value\)' "Pages replacement must avoid unnecessary reconciliation when the collection instance is unchanged."
Assert-Pattern $pagesProperty 'RemoveDocumentLayoutPage\(previousPage\)' "Pages replacement must remove documents no longer in the registry from group membership."
Assert-Pattern $pagesProperty 'value\.Contains\(previousPage\)' "Pages replacement must retain Page instances that remain in the replacement registry."
Assert-Pattern $pagesProperty 'RegisterDocumentLayoutPage\(page\)' "Pages replacement must register Pages introduced through the registry setter."
Assert-Pattern $desktop 'documentLayout\.ActivateDocument\(page\)' "Existing Page instances must retain their current group when reopened."
Assert-Pattern $desktop 'documentLayout\.AddDocument\(page,\s*documentLayout\.ActiveGroupId\)' "New Pages must enter the active document group."

$closeAll = Get-SourceSection -Source $desktop -StartMarker "public void CloseAll()" -EndMarker "public void ClosePage(Page page)" -SectionName "DesktopManager.CloseAll"
Assert-Pattern $closeAll 'RemoveDocumentLayoutPage\(page\)' "CloseAll must remove each disposed Page from document membership."
$closePage = Get-SourceSection -Source $desktop -StartMarker "public void ClosePage(Page page)" -EndMarker "private delegate void DoSetMdiPageDelegate" -SectionName "DesktopManager.ClosePage"
Assert-Pattern $closePage 'RemoveDocumentLayoutPage\(page\)' "Internal ClosePage disposal must remove document membership."
$removePage = Get-SourceSection -Source $desktop -StartMarker "private void RemovePage(Page page, bool save, bool closeHostedChild)" -EndMarker "private void SetEditorChangedListener" -SectionName "DesktopManager.RemovePage"
Assert-Pattern $removePage 'RemoveDocumentLayoutPage\(page\)' "User close cleanup must remove document membership."
$closePage = Get-SourceSection -Source $desktop -StartMarker "public void ClosePage(Page page)" -EndMarker "private delegate void DoSetMdiPageDelegate" -SectionName "DesktopManager.ClosePage"
Assert-Pattern $closePage 'page\.Closing\s*-=\s*PageClosing' "ClosePage must detach the user-close callback for internal teardown."
Assert-Pattern $closePage 'page\.Closed\s*-=\s*PageClosed' "ClosePage must detach the post-user-close callback for internal teardown."
Assert-Pattern $closePage 'pages\.Remove\(page\)' "ClosePage must remove the internal page from the application registry."
Assert-Pattern $closePage 'page\.Dispose\(\)' "ClosePage must retain direct disposal for internal teardown."
Assert-Pattern $closePage 'RemoveEditorChangedListener\(editor\)' "ClosePage must detach the editor Undo listener."
$registryRemoveIndex = $closePage.IndexOf("pages.Remove(page)", [StringComparison]::Ordinal)
$disposeIndex = $closePage.IndexOf("page.Dispose()", [StringComparison]::Ordinal)
if ($registryRemoveIndex -lt 0 -or $disposeIndex -le $registryRemoveIndex) {
    throw "ClosePage must remove the Page from the application registry before disposing it."
}
if ($closePage -match 'WindowLayoutHost\?*\.CloseMdiChild|\.Close\(\)') {
    throw "ClosePage is an internal teardown path and must not be changed into a cancellable user close."
}

# The editor-count limit evicts only saved pages through the internal path.
$openEditor = Get-SourceSection -Source $desktop -StartMarker "public void OpenEditor(Page page, string newClickedPath, FBInstance parentFB)" -EndMarker "public void PageClosing(object sender, CancelEventArgs e)" -SectionName "DesktopManager.OpenEditor"
Assert-Pattern $openEditor 'Pages\.Count\s*>\s*MaxEditorCounts' "OpenEditor must retain its editor-count limit."
Assert-Pattern $openEditor 'UndoManager\.IsSaved\(\)' "Editor-count eviction must only select saved pages."
Assert-Pattern $openEditor 'ClosePage\(savePage\)' "Editor-count eviction must use the internal ClosePage path."

# Compatibility-save iteration also opens, saves, and internally closes pages.
$compatibilitySave = Get-SourceSection -Source $manager -StartMarker "private static void LoadPouUsingThread()" -EndMarker "public static void DoCancelLoad()" -SectionName "MainManager.LoadPouUsingThread compatibility save"
Assert-Pattern $compatibilitySave 'DesktopManager\.Instance\.OpenEditor\(page,\s*""\s*,\s*null\)' "Compatibility save must open the temporary editor page."
Assert-Pattern $compatibilitySave 'page\.Editor\.SaveEditorData\(\)' "Compatibility save must save the temporary editor data."
Assert-Pattern $compatibilitySave 'DesktopManager\.Instance\.ClosePage\(mustBeClosePage\)' "Compatibility save must internally close the previous temporary page."
Assert-Pattern $compatibilitySave 'if\s*\(mustBeClosePage\s*!=\s*null\)' "Compatibility save must close the final temporary page after iteration."
$saveIndex = $compatibilitySave.IndexOf("page.Editor.SaveEditorData()", [StringComparison]::Ordinal)
$previousCloseIndex = $compatibilitySave.IndexOf("DesktopManager.Instance.ClosePage(mustBeClosePage)", [StringComparison]::Ordinal)
$finalCloseIndex = $compatibilitySave.LastIndexOf("DesktopManager.Instance.ClosePage(mustBeClosePage)", [StringComparison]::Ordinal)
if ($saveIndex -lt 0 -or $previousCloseIndex -le $saveIndex -or $finalCloseIndex -lt $previousCloseIndex) {
    throw "Compatibility save must save the current Page before closing the previous Page, then close the final Page after iteration."
}

$showEditor = Get-SourceSection -Source $desktop -StartMarker "private static void ShowEditor(Page editorPage, Form mainPage)" -EndMarker "internal static void ShowEditor(Page editorPage)" -SectionName "DesktopManager native Page hosting bridge"
Assert-Pattern $showEditor 'windowHost\.IsNativeDocumentHostActive[\s\S]*?windowHost\.HostMdiChild\(editorPage\)' "Native Page display must attach the original Page Form through the host contract."
Assert-Pattern $showEditor 'else\s*\{[\s\S]*?editorPage\.MdiParent\s*=\s*mainPage' "Legacy MDI Page display must remain available as the fallback."
Assert-Pattern $manager 'void\s+HostMdiChild\(Form\s+child\);' "The shell-neutral MDI contract must expose original-Form hosting."
Assert-Pattern $mainForm 'void\s+IMdiWindowLayoutHost\.HostMdiChild\(Form\s+child\)[\s\S]*?nativeDocumentHost\.AddDocument\(child\)' "MainFormNew must attach the exact Page Form to NativeDocumentHost."
Assert-Pattern $mainForm 'documentSurface\s+as\s+MdiClient|control\s+is\s+MdiClient' "Native documents must occupy the existing MDI client workspace."

$nativeEventOwnership = Get-SourceSection -Source $mainForm -StartMarker "internal void SetNativeDocumentHost(NativeDocumentHost host)" -EndMarker "void IMdiWindowLayoutHost.SubscribeMdiChildActivate" -SectionName "MainFormNew native host control ownership"
# NativeDocumentHost cannot be parented to MdiClient because that collection accepts
# only MDI child Forms. It is layered over the MdiClient in MainFormNew and follows
# the MdiClient's bounds on every owner resize.
Assert-Pattern $nativeEventOwnership 'nativeDocumentHost\.Dock\s*=\s*DockStyle\.None' "The native document host must use explicit bounds outside the MDI-only control collection."
Assert-Pattern $nativeEventOwnership 'nativeDocumentHost\.Bounds\s*=\s*mdiClient\.Bounds' "The native document host must initially match the document workspace bounds."
$documentHostResize = Get-SourceSection -Source $mainForm -StartMarker "private void NativeDocumentHostOwner_Resize(object sender, EventArgs e)" -EndMarker "internal void SetNativeDocumentHost(NativeDocumentHost host)" -SectionName "MainFormNew native document workspace resize"
Assert-Pattern $documentHostResize 'nativeDocumentHost\.Bounds\s*=\s*control\.Bounds' "The native document host must continue filling the MDI workspace after resize."
Assert-Pattern $nativeEventOwnership 'if\s*\(nativeDocumentHost\.Parent\s*!=\s*this\)\s*Controls\.Add\(nativeDocumentHost\)' "The native document host must be layered on the main form rather than inserted into the MDI-only child-form collection."
Assert-Pattern $nativeEventOwnership 'mdiClient\.SizeChanged\s*\+=\s*NativeDocumentHostOwner_Resize' "The native document host must track changes to the existing MDI client workspace."
Assert-Pattern $nativeEventOwnership 'nativeDocumentHost\.Parent\.Controls\.Remove\(nativeDocumentHost\)' "Replacing the native document host must detach its previous control parent."

Write-Host "Native MDI lifecycle source contract checks passed."
Write-Host "Validated: Page hosting, cancellable user close, internal disposal/eviction, compatibility-save cleanup, post-close cleanup, exact-child activation, and snapshot-based shutdown."

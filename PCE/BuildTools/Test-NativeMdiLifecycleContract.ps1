[CmdletBinding()]
param(
    [string]$DesktopManagerPath = (Join-Path $PSScriptRoot "..\Main\Docking\DesktopManager.cs"),
    [string]$MainFormPath = (Join-Path $PSScriptRoot "..\Main\Migrate\MainFormNew.cs")
)

$ErrorActionPreference = "Stop"

foreach ($path in @($DesktopManagerPath, $MainFormPath)) {
    if (-not (Test-Path -LiteralPath $path -PathType Leaf)) {
        throw "Required source file was not found: $path"
    }
}

$desktop = Get-Content -LiteralPath $DesktopManagerPath -Raw
$mainForm = Get-Content -LiteralPath $MainFormPath -Raw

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

# The real Page form is hosted, not replaced by a proxy document.
$showEditor = Get-SourceSection -Source $desktop -StartMarker "private static void ShowEditor(Page editorPage, Form mainPage)" -EndMarker "internal static void ShowEditor(Page editorPage)" -SectionName "DesktopManager.ShowEditor"
Assert-Pattern $showEditor 'editorPage\.TopLevel\s*=\s*false\s*;' "ShowEditor must make the existing Page form embeddable."
Assert-Pattern $showEditor 'editorPage\.MdiParent\s*=\s*mainPage\s*;' "ShowEditor must parent the existing Page form to the main host."
Assert-Pattern $showEditor 'form\.Activate\(\)' "ShowEditor must activate the existing document instance."
Assert-Pattern $showEditor 'MainManager\.WindowLayoutHost\?\.SelectMdiChildTab\(form\)' "ShowEditor must select the exact existing document through the host."
Assert-Pattern $showEditor 'editorPage\.Show\(\)' "ShowEditor must show a new document page."

# A close request must pass through PageClosing and may be cancelled.
$pageClosing = Get-SourceSection -Source $desktop -StartMarker "public void PageClosing(object sender, CancelEventArgs e)" -EndMarker "private void PageClosed(object sender, EventArgs e)" -SectionName "DesktopManager.PageClosing"
Assert-Pattern $pageClosing 'FormClosingEventArgs' "PageClosing must retain the WinForms close-reason contract."
Assert-Pattern $pageClosing 'CloseReason\.MdiFormClosing' "PageClosing must distinguish parent MDI shutdown from individual document close."
Assert-Pattern $pageClosing 'e\.Cancel\s*=\s*true' "PageClosing must be able to cancel a document close."
Assert-Pattern $pageClosing 'MainManager\.SaveProject\(false\)' "PageClosing must preserve dependent-change project-save behavior."
Assert-Pattern $pageClosing 'undoable\.Undo\(\)' "PageClosing must preserve targeted dependent tree undo."

# Post-close cleanup belongs to PageClosed and only runs after a successful close.
$pageClosed = Get-SourceSection -Source $desktop -StartMarker "private void PageClosed(object sender, EventArgs e)" -EndMarker "public static void TestShowBlock()" -SectionName "DesktopManager.PageClosed"
Assert-Pattern $pageClosed 'RemovePage\(page,' "PageClosed must delegate document teardown to RemovePage."
Assert-Pattern $pageClosed 'undoable\.UndoManager\.ClearStack\(\)' "PageClosed must clear the closed document Undo stack."

# RemovePage asks the host to close the form normally, then disposes it.
$removePage = Get-SourceSection -Source $desktop -StartMarker "private void RemovePage(Page page, bool save)" -EndMarker "private void SetEditorChangedListener" -SectionName "DesktopManager.RemovePage"
$hostCloseIndex = $removePage.IndexOf("MainManager.WindowLayoutHost.CloseMdiChild(page)", [StringComparison]::Ordinal)
$pageDisposeIndex = $removePage.IndexOf("page.Dispose()", [StringComparison]::Ordinal)
if ($hostCloseIndex -lt 0 -or $pageDisposeIndex -le $hostCloseIndex) { throw "RemovePage must request normal host close before disposing the Page." }
Assert-Pattern $removePage 'page\.Closing\s*-\s*=\s*PageClosing' "RemovePage must detach the PageClosing handler during teardown."
Assert-Pattern $removePage 'page\.Closed\s*-\s*=\s*PageClosed' "RemovePage must detach the PageClosed handler during teardown."

# The host close operation must use Form.Close(), not Dispose().
$closeMdiChild = Get-SourceSection -Source $mainForm -StartMarker "bool IMdiWindowLayoutHost.CloseMdiChild(Form child)" -EndMarker "void IMdiWindowLayoutHost.SelectMdiChildTab(Form child)" -SectionName "MainFormNew.CloseMdiChild"
Assert-Pattern $closeMdiChild 'if\s*\(child\s*==\s*null\)' "CloseMdiChild must tolerate a null form."
Assert-Pattern $closeMdiChild 'mdiChild\s*==\s*child' "CloseMdiChild must identify the exact form instance."
Assert-Pattern $closeMdiChild 'mdiChild\.Close\(\)' "CloseMdiChild must use the normal cancellable Form.Close lifecycle."
if ($closeMdiChild -match '\.Dispose\s*\(') { throw "CloseMdiChild must not bypass FormClosing by disposing the child directly." }

Assert-Pattern $mainForm 'child\.MdiParent\s*!=\s*this' "SelectMdiChildTab must reject forms not hosted by this MDI parent."
Assert-Pattern $mainForm 'child\.Activate\(\)' "SelectMdiChildTab must activate the exact child form."

# Shutdown snapshots the child list before detach, then closes the stable snapshot.
$shutdown = Get-SourceSection -Source $mainForm -StartMarker "private void DoMainPageClosing()" -EndMarker "private void biFileExit_Click" -SectionName "MainFormNew.DoMainPageClosing"
$snapshotIndex = $shutdown.IndexOf("Form[] mdiChildren = tabbedMDIManager.MdiChildren", [StringComparison]::Ordinal)
$detachIndex = $shutdown.IndexOf("tabbedMDIManager.DetachFromMdiContainer(this, false)", [StringComparison]::Ordinal)
$loopIndex = $shutdown.IndexOf("foreach (Form child in mdiChildren)", [StringComparison]::Ordinal)
$closeIndex = $shutdown.IndexOf("child.Close()", [StringComparison]::Ordinal)
if ($snapshotIndex -lt 0 -or $detachIndex -le $snapshotIndex -or $loopIndex -le $detachIndex -or $closeIndex -le $loopIndex) {
    throw "Shutdown must snapshot MDI children before detach and close the stable snapshot afterward."
}

Write-Host "Native MDI lifecycle source contract checks passed."
Write-Host "Validated: Page hosting, cancellable close, post-close cleanup, exact-child activation, and snapshot-based shutdown."

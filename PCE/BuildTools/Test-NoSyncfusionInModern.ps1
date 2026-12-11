[CmdletBinding()]
param(
    [string]$RepositoryRoot = (Resolve-Path (Join-Path $PSScriptRoot "..\..")).Path
)

$ErrorActionPreference = 'Stop'
$scanRoots = @(
    (Join-Path $RepositoryRoot 'PCE\PCE.Modern'),
    (Join-Path $RepositoryRoot 'PCE\PCE.Modern.Tests'),
    (Join-Path $RepositoryRoot 'PCE\PCE.Completion.Contracts'),
    (Join-Path $RepositoryRoot 'PCE\Shared')
)
$extensions = @('.cs', '.csproj', '.props', '.targets')
$violations = New-Object System.Collections.Generic.List[object]

foreach ($root in $scanRoots) {
    if (-not (Test-Path -LiteralPath $root)) {
        throw "Required modernization source directory was not found: $root"
    }

    Get-ChildItem -LiteralPath $root -Recurse -File |
        Where-Object { $extensions -contains $_.Extension.ToLowerInvariant() } |
        ForEach-Object {
            $file = $_
            $lineNumber = 0
            $insideBlockComment = $false

            Get-Content -LiteralPath $file.FullName | ForEach-Object {
                $lineNumber++
                $line = $_
                $code = $line

                # Remove comments before checking dependency tokens. This is a
                # guard against compile-time coupling, not a general C# parser.
                if ($file.Extension -eq '.cs') {
                    if ($insideBlockComment) {
                        if ($code -match '\*/') {
                            $code = $code -replace '^.*?\*/', ''
                            $insideBlockComment = $false
                        }
                        else {
                            $code = ''
                        }
                    }
                    $code = $code -replace '/\*.*?\*/', ''
                    if ($code -match '/\*') {
                        $code = $code -replace '/\*.*$', ''
                        $insideBlockComment = $true
                    }
                    $code = $code -replace '//.*$', ''
                }

                if ($code -match '(?i)\bSyncfusion(?:\.[A-Za-z_][A-Za-z0-9_]*)*\b') {
                    $relative = $file.FullName.Substring($RepositoryRoot.Length).TrimStart('\', '/')
                    $violations.Add([pscustomobject]@{
                        File = $relative
                        Line = $lineNumber
                        Text = $line.Trim()
                    })
                }
            }
        }
}

if ($violations.Count -gt 0) {
    Write-Host 'Syncfusion compile-time references were found in the vendor-neutral modernization layer:' -ForegroundColor Red
    $violations | Sort-Object File, Line | Format-Table -AutoSize -Wrap
    exit 1
}

Write-Host 'PASS: PCE.Modern, PCE.Completion.Contracts, and PCE.Shared contain no Syncfusion source/project references.' -ForegroundColor Green
Write-Host 'Legacy Syncfusion consumers are intentionally tracked separately until their replacements are integrated.'


# The standalone native shell must preflight a bulk close before removing tabs.
# This keeps Cancel from leaving a partially closed workspace.
$mainFormPath = Join-Path $RepositoryRoot 'PCE\PCE.Modern\Forms\MainForm.cs'
if (-not (Test-Path -LiteralPath $mainFormPath -PathType Leaf)) {
    throw "Required native workspace form was not found: $mainFormPath"
}
$mainForm = Get-Content -LiteralPath $mainFormPath -Raw
$closeAllStart = $mainForm.IndexOf("private void CloseAllDocumentTabs()")
$closeAllEnd = $mainForm.IndexOf("private bool ConfirmDiscard", $closeAllStart)
if ($closeAllStart -lt 0 -or $closeAllEnd -le $closeAllStart) {
    throw "Could not isolate MainForm.CloseAllDocumentTabs."
}
$closeAll = $mainForm.Substring($closeAllStart, $closeAllEnd - $closeAllStart)
$preflightIndex = $closeAll.IndexOf(".ToList()")
$firstLoopIndex = $closeAll.IndexOf("foreach (var page in documents)")
$secondLoopIndex = if ($firstLoopIndex -ge 0) {
    $closeAll.IndexOf("foreach (var page in documents)", $firstLoopIndex + 1)
}
else {
    -1
}
$firstPromptIndex = $closeAll.IndexOf("ConfirmDiscard(document)")
$firstRemovalIndex = $closeAll.IndexOf("workspaceTabs.TabPages.Remove(page)")
if ($preflightIndex -lt 0 -or $firstLoopIndex -le $preflightIndex -or
    $firstPromptIndex -le $firstLoopIndex -or $secondLoopIndex -le $firstPromptIndex -or
    $firstRemovalIndex -le $secondLoopIndex) {
    throw "CloseAllDocumentTabs must preflight every dirty document in a first pass before its separate tab-removal pass."
}

$closeTabStart = $mainForm.IndexOf("private void CloseTabPage(TabPage? page)")
$closeTabEnd = $mainForm.IndexOf("private bool ConfirmDiscard", $closeTabStart)
if ($closeTabStart -lt 0 -or $closeTabEnd -le $closeTabStart) {
    throw "Could not isolate MainForm.CloseTabPage."
}
$closeTab = $mainForm.Substring($closeTabStart, $closeTabEnd - $closeTabStart)
if ($closeTab.IndexOf("ConfirmDiscard(document)") -lt 0 -or
    $closeTab.IndexOf("workspaceTabs.TabPages.Remove(page)") -le $closeTab.IndexOf("ConfirmDiscard(document)")) {
    throw "CloseTabPage must honor the dirty-document close decision before removing the tab."
}

$closingStart = $mainForm.IndexOf("private void MainFormClosing")
$closingEnd = $mainForm.IndexOf("private ", $closingStart + 1)
if ($closingStart -lt 0 -or $closingEnd -le $closingStart) {
    throw "Could not isolate MainForm.MainFormClosing."
}
$closing = $mainForm.Substring($closingStart, $closingEnd - $closingStart)
if ($closing.IndexOf("e.Cancel = true") -lt 0 -or
    $closing.IndexOf("e.Cancel = true") -gt $closing.IndexOf("return;") -or
    $closing.IndexOf("SaveWindowLayout()") -lt 0) {
    throw "MainFormClosing must cancel exit when a document rejects close and persist layout only after preflight."
}

Write-Host 'PASS: native workspace close/cancel lifecycle guards.'

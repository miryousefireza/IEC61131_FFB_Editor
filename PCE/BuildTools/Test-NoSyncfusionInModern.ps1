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

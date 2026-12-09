[CmdletBinding()]
param(
    [string]$ProjectRoot = (Split-Path -Parent $PSScriptRoot),
    [string]$OutputPath = ""
)

$ErrorActionPreference = 'Stop'
$extensions = @('.cs', '.csproj', '.config', '.licx', '.props', '.targets')
$matches = New-Object System.Collections.Generic.List[object]

Get-ChildItem -LiteralPath $ProjectRoot -Recurse -File |
    Where-Object { $extensions -contains $_.Extension.ToLowerInvariant() } |
    ForEach-Object {
        $file = $_
        $lineNumber = 0
        Get-Content -LiteralPath $file.FullName | ForEach-Object {
            $lineNumber++
            if ($_ -match '(?i)syncfusion') {
                $matches.Add([pscustomobject]@{
                    File = $file.FullName.Substring($ProjectRoot.Length).TrimStart('\', '/')
                    Line = $lineNumber
                    Text = $_.Trim()
                })
            }
        }
    }

$matches | Sort-Object File, Line | Format-Table -AutoSize -Wrap
if ($OutputPath) {
    $matches | Sort-Object File, Line | Export-Csv -LiteralPath $OutputPath -NoTypeInformation -Encoding UTF8
    Write-Host "Wrote $($matches.Count) matches to $OutputPath"
}
Write-Host "Total textual matches: $($matches.Count)"
Write-Host "Note: inspect each match; comments and vendor-neutral contracts are not compile dependencies."

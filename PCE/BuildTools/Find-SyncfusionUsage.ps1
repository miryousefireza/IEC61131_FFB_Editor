[CmdletBinding()]
param(
    [string]$ProjectRoot = (Split-Path -Parent $PSScriptRoot),
    [string]$OutputPath = ""
)

$ErrorActionPreference = 'Stop'
$extensions = @('.cs', '.csproj', '.config', '.licx', '.props', '.targets')
$syncfusionMatches = New-Object System.Collections.Generic.List[object]

Get-ChildItem -LiteralPath $ProjectRoot -Recurse -File |
    Where-Object { $extensions -contains $_.Extension.ToLowerInvariant() } |
    ForEach-Object {
        $file = $_
        $lineNumber = 0
        Get-Content -LiteralPath $file.FullName | ForEach-Object {
            $lineNumber++
            if ($_ -match '(?i)syncfusion') {
                $syncfusionMatches.Add([pscustomobject]@{
                    File = $file.FullName.Substring($ProjectRoot.Length).TrimStart([char[]]@([char]92, [char]47))
                    Line = $lineNumber
                    Text = $_.Trim()
                })
            }
        }
    }

$syncfusionMatches | Sort-Object File, Line | Format-Table -AutoSize -Wrap
if ($OutputPath) {
    $syncfusionMatches | Sort-Object File, Line | Export-Csv -LiteralPath $OutputPath -NoTypeInformation -Encoding UTF8
    Write-Host "Wrote $($syncfusionMatches.Count) matches to $OutputPath"
}
Write-Host "Total textual matches: $($syncfusionMatches.Count)"
Write-Host "Note: inspect each match; comments and vendor-neutral contracts are not compile dependencies."

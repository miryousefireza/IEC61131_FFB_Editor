[CmdletBinding()]
param()

$ErrorActionPreference = 'Stop'
$repoRoot = (Resolve-Path (Join-Path $PSScriptRoot '..\..')).Path
$testProject = Join-Path $repoRoot 'PCE\PCE.Modern.Tests'
$resultsDir = Join-Path $testProject 'TestResults'
New-Item -ItemType Directory -Force -Path $resultsDir | Out-Null
$stamp = Get-Date -Format 'yyyyMMdd_HHmmss'
$logPath = Join-Path $resultsDir "ModernTestResults_$stamp.txt"
$failed = [System.Collections.Generic.List[string]]::new()

Start-Transcript -Path $logPath -Force | Out-Null
try {
    Write-Host "Repository: $repoRoot"
    Write-Host "Started: $(Get-Date -Format o)"
    Write-Host "Log: $logPath"

    function Invoke-ValidationStep {
        param([string]$Name, [scriptblock]$Action)
        Write-Host ""
        Write-Host "========== $Name =========="
        try {
            & $Action
            Write-Host "STEP PASS: $Name"
        }
        catch {
            Write-Host "STEP FAIL: $Name"
            Write-Host $_
            $failed.Add($Name)
        }
    }

    $guards = @(
        'Test-NoSyncfusionInModern.ps1',
        'Test-LegacyCodeEditorReferenceBoundary.ps1',
        'Test-LegacySyncfusionBoundary.ps1',
        'Test-MainFormNew-DesignerEventBindings.ps1',
        'Test-NativeMainMenuCommandCatalog.ps1',
        'Test-NativeToolbarCommandCatalog.ps1',
        'Test-NativeToolbarIntegration.ps1',
        'Test-NativeMainMenuIntegration.ps1',
        'Test-NativeMdiLifecycleContract.ps1',
        'Test-NativeDocumentHostContract.ps1'
    )

    foreach ($guard in $guards) {
        $guardPath = Join-Path $PSScriptRoot $guard
        Invoke-ValidationStep "Guard: $guard" {
            if (-not (Test-Path -LiteralPath $guardPath)) { throw "Guard not found: $guardPath" }
            $guardOutput = & powershell.exe -NoLogo -NoProfile -ExecutionPolicy Bypass -File $guardPath 2>&1
            $guardExitCode = $LASTEXITCODE
            $guardOutput | ForEach-Object { Write-Host $_ }
            if ($guardExitCode -ne 0) { throw "Guard process exit code: $guardExitCode" }
        }
    }

    Invoke-ValidationStep 'dotnet restore' {
        Push-Location $repoRoot
        try {
            dotnet restore '.\PCE\PCE.Modern.sln'
            if ($LASTEXITCODE -ne 0) { throw "dotnet restore exit code: $LASTEXITCODE" }
        }
        finally { Pop-Location }
    }

    Invoke-ValidationStep 'dotnet build Release' {
        Push-Location $repoRoot
        try {
            dotnet build '.\PCE\PCE.Modern.sln' --configuration Release --no-restore
            if ($LASTEXITCODE -ne 0) { throw "dotnet build exit code: $LASTEXITCODE" }
        }
        finally { Pop-Location }
    }

    Invoke-ValidationStep 'Modern regression executable (90 tests)' {
        $exe = Join-Path $testProject 'bin\Release\net48\DXS.PCE.Modern.Tests.exe'
        if (-not (Test-Path -LiteralPath $exe)) { throw "Test executable not found: $exe" }
        & $exe
        if ($LASTEXITCODE -ne 0) { throw "Modern test executable exit code: $LASTEXITCODE" }
    }

    Write-Host ""
    Write-Host "========== SUMMARY =========="
    if ($failed.Count -eq 0) {
        Write-Host 'RESULT: PASS'
        Write-Host 'All guards, build, and Modern regression tests passed.'
    } else {
        Write-Host 'RESULT: FAIL'
        Write-Host ("Failed steps: " + ($failed -join ', '))
    }
}
finally {
    Write-Host "Finished: $(Get-Date -Format o)"
    Stop-Transcript | Out-Null
}
Write-Host ""
Write-Host "Result file: $logPath"
if ($failed.Count -gt 0) { exit 1 }
exit 0

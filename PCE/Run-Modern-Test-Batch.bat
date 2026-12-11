@echo off
setlocal
cd /d "%~dp0"
echo Running Syncfusion migration validation batch...
echo.
powershell.exe -NoLogo -NoProfile -ExecutionPolicy Bypass -File "%~dp0BuildTools\Run-Modern-Test-Batch.ps1"
set "RESULT=%ERRORLEVEL%"
echo.
if "%RESULT%"=="0" (
  echo ALL VALIDATIONS PASSED.
) else (
  echo VALIDATION FAILED. Send the generated TestResults log to ChatGPT.
)
echo.
pause
exit /b %RESULT%

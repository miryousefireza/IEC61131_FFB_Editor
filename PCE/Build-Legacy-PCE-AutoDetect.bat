@echo off
setlocal EnableExtensions
title PCE Legacy Rebuild

REM Put this file in the PCE folder beside PCE_1.sln.
set "ROOT=%~dp0"
set "SLN=%ROOT%PCE_1.sln"
set "LOG=%ROOT%LegacyBuildResult.txt"
set "VSWHERE=%ProgramFiles(x86)%\Microsoft Visual Studio\Installer\vswhere.exe"
set "MSBUILD="

echo ============================================================
echo PCE LEGACY REBUILD - AUTO DETECT MSBUILD
echo ============================================================
echo Solution: "%SLN%"
echo.

if not exist "%SLN%" (
  echo ERROR: PCE_1.sln not found beside this batch file.
  pause
  exit /b 2
)

REM Discover MSBuild from installed Visual Studio instances.
if exist "%VSWHERE%" (
  for /f "usebackq delims=" %%I in (\`"%VSWHERE%" -latest -products * -requires Microsoft.Component.MSBuild -find "MSBuild\**\Bin\MSBuild.exe"\`) do if not defined MSBUILD set "MSBUILD=%%I"
)

REM Fallback for common installations when vswhere is missing.
if not defined MSBUILD if exist "%ProgramFiles%\Microsoft Visual Studio\2022\Enterprise\MSBuild\Current\Bin\MSBuild.exe" set "MSBUILD=%ProgramFiles%\Microsoft Visual Studio\2022\Enterprise\MSBuild\Current\Bin\MSBuild.exe"
if not defined MSBUILD if exist "%ProgramFiles(x86)%\Microsoft Visual Studio\2019\Enterprise\MSBuild\Current\Bin\MSBuild.exe" set "MSBUILD=%ProgramFiles(x86)%\Microsoft Visual Studio\2019\Enterprise\MSBuild\Current\Bin\MSBuild.exe"
if not defined MSBUILD if exist "%ProgramFiles%\Microsoft Visual Studio\2019\Enterprise\MSBuild\Current\Bin\MSBuild.exe" set "MSBUILD=%ProgramFiles%\Microsoft Visual Studio\2019\Enterprise\MSBuild\Current\Bin\MSBuild.exe"

if not defined MSBUILD (
  echo ERROR: Could not locate MSBuild.
  echo Check Visual Studio Installer and install the MSBuild component.
  echo vswhere path checked: "%VSWHERE%"
  pause
  exit /b 3
)

if not exist "%MSBUILD%" (
  echo ERROR: Discovered MSBuild path does not exist:
  echo "%MSBUILD%"
  pause
  exit /b 4
)

echo Selected MSBuild:
echo "%MSBUILD%"
echo.
(
  echo ============================================================
  echo PCE LEGACY REBUILD
  echo Date: %DATE% %TIME%
  echo Solution: %SLN%
  echo MSBuild: %MSBUILD%
  echo ============================================================
  echo.
) > "%LOG%"

echo Rebuilding solution. Full output is being written to:
echo "%LOG%"
echo.

"%MSBUILD%" "%SLN%" /t:Rebuild /m /p:Configuration=Debug "/p:Platform=Any CPU" /v:minimal /nologo >> "%LOG%" 2>&1
set "BUILD_EXIT=%ERRORLEVEL%"

(
  echo.
  echo ============================================================
  echo BUILD EXIT CODE: %BUILD_EXIT%
  echo FINISHED: %DATE% %TIME%
  echo ============================================================
) >> "%LOG%"

echo.
if "%BUILD_EXIT%"=="0" (
  echo BUILD SUCCEEDED
) else (
  echo BUILD FAILED - Exit code %BUILD_EXIT%
)
echo Result: "%LOG%"
echo.
echo Send the complete LegacyBuildResult.txt file.
pause
exit /b %BUILD_EXIT%

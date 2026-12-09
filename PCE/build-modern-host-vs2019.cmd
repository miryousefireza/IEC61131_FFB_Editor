@echo off
setlocal
set "SOLUTION=%~dp0PCE.Modern.sln"
set "MSBUILD=%ProgramFiles(x86)%\Microsoft Visual Studio\2019\Community\MSBuild\Current\Bin\MSBuild.exe"
if not exist "%MSBUILD%" set "MSBUILD=%ProgramFiles(x86)%\Microsoft Visual Studio\2019\Professional\MSBuild\Current\Bin\MSBuild.exe"
if not exist "%MSBUILD%" set "MSBUILD=%ProgramFiles(x86)%\Microsoft Visual Studio\2019\Enterprise\MSBuild\Current\Bin\MSBuild.exe"
if not exist "%MSBUILD%" (
  echo ERROR: Visual Studio 2019 MSBuild was not found.
  echo Install Visual Studio 2019 16.11 with .NET desktop development and the .NET Framework 4.8 Developer Pack.
  exit /b 2
)
echo Building the native PCE WinForms host for .NET Framework 4.8...
"%MSBUILD%" "%SOLUTION%" /m /t:Build /p:Configuration=Debug /p:Platform="Any CPU" /verbosity:minimal
exit /b %ERRORLEVEL%

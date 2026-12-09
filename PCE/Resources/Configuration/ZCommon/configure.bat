@echo off

REM Check if first argument is empty
if "%~1"=="" (
    echo No argument provided.
    echo Usage: %~nx0 filename
    exit /b 1
)
if "%~2"=="" (
    echo No argument provided.
    echo Usage: %~nx0 filename
    exit /b 1
)
echo preparing files for %2 ...

powershell -Command "(Get-Content src\mainExt.cpp) -replace '%1','%2' | Set-Content src\mainExt.cpp"
powershell -Command "(Get-Content src\interface.cpp) -replace '%1','%2' | Set-Content src\interface.cpp"
powershell -Command "(Get-Content include\headers.h) -replace '%1','%2' | Set-Content include\headers.h"
powershell -Command "(Get-Content CMakeLists.txt) -replace '%1','%2' | Set-Content CMakeLists.txt"
REM ren src\%1.cpp %2.cpp



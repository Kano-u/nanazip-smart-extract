@echo off
setlocal
set "EXE=%~dp0SmartExtract.exe"
if not exist "%EXE%" (
    echo SmartExtract.exe not found next to this script.
    exit /b 1
)
"%EXE%" --uninstall
if errorlevel 1 (
    echo Uninstall failed.
    exit /b 1
)
echo Uninstalled.
endlocal

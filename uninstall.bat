@echo off
chcp 65001 >nul
setlocal
set "EXE=%~dp0SmartExtract.exe"
if not exist "%EXE%" (
    echo 未找到 SmartExtract.exe，请确保它与本脚本位于同一目录。
    exit /b 1
)
"%EXE%" --uninstall
if errorlevel 1 (
    echo 卸载失败。
    exit /b 1
)
echo 卸载完成。
endlocal

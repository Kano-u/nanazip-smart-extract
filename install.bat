@echo off
chcp 65001 >nul
setlocal
set "EXE=%~dp0SmartExtract.exe"
if not exist "%EXE%" (
    echo 未找到 SmartExtract.exe，请确保它与本脚本位于同一目录。
    exit /b 1
)
"%EXE%" --install
if errorlevel 1 (
    echo 安装失败。
    exit /b 1
)
echo 安装完成。
endlocal

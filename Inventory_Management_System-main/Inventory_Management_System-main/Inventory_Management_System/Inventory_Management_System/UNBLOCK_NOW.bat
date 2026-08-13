@echo off
REM Unblock all .resx and .cs files from internet zone
REM Run as Administrator

echo Removing "mark of the web" from project files...
echo.

cd /d "%~dp0"

REM Use PowerShell to unblock files
powershell -NoProfile -ExecutionPolicy Bypass -Command "Get-ChildItem -Recurse -Include *.resx,*.cs,*.csproj | Unblock-File -ErrorAction SilentlyContinue; Write-Host 'Files unblocked successfully'"

echo.
echo Done! You can now build the project.
pause

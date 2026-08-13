@echo off
REM Batch script to unblock .resx files
REM This removes the "mark of the web" from downloaded files

echo Unblocking .resx files...
echo This may take a moment...

cd /d "C:\Users\diwas\Downloads\Inventory_Management_System-main\Inventory_Management_System-main\Inventory_Management_System"

REM Use PowerShell to unblock files
powershell -NoProfile -Command "Get-ChildItem -Path '.' -Recurse -Include *.resx | ForEach-Object { Unblock-File -Path $_.FullName -ErrorAction SilentlyContinue }"

echo.
echo Unblocking complete!
echo You can now build the project in Visual Studio.
pause

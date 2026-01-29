@echo off
cd /d "%~dp0"
echo ==========================================
echo   Fixing Category Table Migration
echo ==========================================
echo.
echo 1. Stopping running dotnet instances...
taskkill /IM dotnet.exe /F 2>nul
echo.
echo 2. Removing incomplete migration file...
if exist "Migrations\20260129121700_AddCategoryTable.cs" (
    del /F /Q "Migrations\20260129121700_AddCategoryTable.cs"
    echo    - Deleted incomplete file.
) else (
    echo    - File not found (clean).
)
echo.
echo 3. Creating new migration...
dotnet ef migrations add AddCategoryTable
if %ERRORLEVEL% NEQ 0 (
    echo    ERROR: Failed to add migration.
    pause
    exit /b
)
echo.
echo 4. Updating database...
dotnet ef database update
if %ERRORLEVEL% NEQ 0 (
    echo    ERROR: Failed to update database.
    pause
    exit /b
)
echo.
echo ==========================================
echo   SUCCESS! Database updated.
echo   You can now run the app.
echo ==========================================
pause

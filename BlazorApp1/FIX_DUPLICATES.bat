@echo off
REM ========================================
REM FIX DUPLICATE BUILDINGS
REM Removes duplicate building names
REM ========================================

echo.
echo ========================================
echo   FIX DUPLICATE BUILDINGS
echo ========================================
echo.
echo This will remove duplicate building names
echo from the database, keeping only the first one.
echo.
pause

sqlcmd -S localhost -d CafmDb -E -i "Fix_Duplicate_Buildings.sql"

if %ERRORLEVEL% EQU 0 (
    echo.
    echo ========================================
    echo   SUCCESS!
    echo ========================================
    echo.
    echo Duplicate buildings have been removed.
    echo You can now run the application without errors.
    echo.
) else (
    echo.
    echo ========================================
    echo   ERROR!
    echo ========================================
    echo.
    echo Failed to fix duplicates. Check the error messages above.
    echo.
)

pause

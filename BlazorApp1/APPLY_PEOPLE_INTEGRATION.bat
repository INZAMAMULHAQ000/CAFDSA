@echo off
REM ====================================================
REM PEOPLE MANAGEMENT INTEGRATION
REM ====================================================
REM Quick batch file to apply People Management integration
REM ====================================================

echo.
echo =====================================================
echo PEOPLE MANAGEMENT INTEGRATION
echo =====================================================
echo.

powershell -ExecutionPolicy Bypass -File "Apply-PeopleManagement-Integration.ps1"

if %ERRORLEVEL% NEQ 0 (
    echo.
    echo ✗ Integration failed
    pause
    exit /b 1
)

echo.
echo ✓ Integration complete!
echo.
pause

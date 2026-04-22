@echo off
REM ========================================
REM VERIFY PRESENTATION DATA
REM ========================================

echo.
echo ========================================
echo    DATA VERIFICATION REPORT
echo ========================================
echo.

sqlcmd -S localhost -d CafmDb -E -i "verify_presentation_data.sql"

echo.
echo ========================================
echo    VERIFICATION COMPLETE!
echo ========================================
echo.
pause

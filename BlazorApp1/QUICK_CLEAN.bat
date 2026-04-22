@echo off
REM ========================================
REM QUICK CLEAN - For Demo Reset
REM ========================================

echo.
echo ========================================
echo    QUICK CLEAN FOR DEMO RESET
echo ========================================
echo.
echo This will clean job plans and PPM plans only.
echo Assets and other data remain intact.
echo.
pause

sqlcmd -S localhost -d CafmDb -E -i "prepare_presentation_clean.sql"

echo.
echo ========================================
echo    CLEAN COMPLETE!
echo ========================================
echo.
echo System is ready for fresh data upload.
echo Run PREPARE_FOR_PRESENTATION.bat to seed data.
echo.
pause

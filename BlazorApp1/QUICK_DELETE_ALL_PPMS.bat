@echo off
REM ========================================
REM QUICK DELETE ALL PPM PLANS
REM Fast SQL-based cleanup
REM ========================================

echo.
echo ========================================
echo    QUICK DELETE ALL PPM PLANS
echo ========================================
echo.
echo This will delete:
echo   - All PPM Plans
echo   - All Job Plans
echo   - All Job Plan Steps
echo   - All Work Order Steps
echo.
echo This is MUCH FASTER than UI bulk delete!
echo.
pause

sqlcmd -S localhost -d CafmDb -E -i "quick_delete_all_ppms.sql"

echo.
echo ========================================
echo    DELETION COMPLETE!
echo ========================================
echo.
echo System is clean and ready for fresh data.
echo You can now upload new PPM plans.
echo.
pause

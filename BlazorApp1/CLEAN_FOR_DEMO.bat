@echo off
REM Quick cleanup script for demo presentation
REM Double-click this file to clean job plans

echo.
echo ========================================
echo    CLEAN JOB PLANS FOR DEMO
echo ========================================
echo.
echo This will delete all job plans and steps.
echo.
pause

sqlcmd -S localhost -d CafmDb -E -i "clean_job_plans_for_demo.sql"

echo.
echo ========================================
echo    CLEANUP COMPLETE!
echo ========================================
echo.
echo System is ready for fresh upload!
echo.
pause

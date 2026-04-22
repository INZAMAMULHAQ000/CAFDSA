@echo off
REM ========================================
REM EXPORT JOB PLANS TO CSV FOR EXCEL
REM ========================================

echo.
echo ========================================
echo    EXPORT JOB PLANS TO CSV
echo ========================================
echo.
echo This will export all job plans to a CSV file
echo that can be opened in Excel.
echo.
pause

sqlcmd -S localhost -d CafmDb -E -i "export_jobplans_template.sql" -o "JobPlans_Export.csv" -s"," -W

echo.
echo ========================================
echo    EXPORT COMPLETE!
echo ========================================
echo.
echo File saved as: JobPlans_Export.csv
echo.
echo You can now:
echo   1. Open JobPlans_Export.csv in Excel
echo   2. Format and modify as needed
echo   3. Use for presentation or upload demo
echo.
pause

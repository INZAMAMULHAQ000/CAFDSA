@echo off
echo.
echo ========================================
echo  SEED 10 ASSETS + GENERATE EXCEL FILES
echo ========================================
echo.
echo Step 1: Seeding PPM and Job Plans...
sqlcmd -S localhost -d CafmDb -E -i "seed_10_ppm_jobplans.sql"
if %ERRORLEVEL% NEQ 0 (
    echo ERROR in seeding! Check above.
    pause
    exit /b 1
)
echo.
echo Step 2: Generating Excel files...
powershell -ExecutionPolicy Bypass -File "generate_bulk_excel.ps1"
if %ERRORLEVEL% NEQ 0 (
    echo ERROR generating Excel! Check above.
    pause
    exit /b 1
)
echo.
echo ========================================
echo  DONE! Check Excel_Bulk_Output folder
echo ========================================
echo.
pause

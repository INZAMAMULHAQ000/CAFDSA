@echo off
REM ========================================
REM SEED 10 ASSETS WITH PPM & JOB PLANS
REM Creates PPM Plans and Job Plans for 10 assets
REM All 4 frequencies (1M, 3M, 6M, 12M)
REM ========================================

echo.
echo ========================================
echo   SEED 10 ASSETS WITH PPM ^& JOB PLANS
echo ========================================
echo.
echo This will:
echo   - Select first 10 assets from database
echo   - Create PPM Plans for all 4 frequencies
echo   - Create Job Plans for all 4 frequencies
echo   - Link PPM Plans to Job Plans
echo.
echo WARNING: This will delete existing PPM and Job Plans for these 10 assets!
echo.
pause

echo.
echo Running SQL script...
sqlcmd -S localhost -d CafmDb -E -i "Seed_10_Assets_PPM_JobPlans.sql"

if %ERRORLEVEL% EQU 0 (
    echo.
    echo ========================================
    echo   SUCCESS!
    echo ========================================
    echo.
    echo 10 assets now have:
    echo   - 4 PPM Plans each (1M, 3M, 6M, 12M)
    echo   - 4 Job Plans each (1M, 3M, 6M, 12M)
    echo   - All linked together
    echo.
    echo Next steps:
    echo   1. Run GENERATE_PPM_EXCEL.bat
    echo   2. Run GENERATE_JOBPLANS_EXCEL.bat
    echo.
) else (
    echo.
    echo ========================================
    echo   ERROR!
    echo ========================================
    echo.
    echo Failed to seed data. Check the error messages above.
    echo.
)

pause

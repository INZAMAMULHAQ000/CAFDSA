@echo off
REM ========================================
REM PREPARE PROJECT FOR PRESENTATION
REM Complete data seeding for demo
REM ========================================

echo.
echo ========================================
echo    PRESENTATION DATA PREPARATION
echo ========================================
echo.
echo This will:
echo   1. Clean all existing job plans and PPM plans
echo   2. Seed comprehensive test data
echo   3. Create all 4 frequencies for each asset
echo   4. Generate 5-10 steps per job plan
echo.
echo Press any key to continue or Ctrl+C to cancel...
pause > nul

echo.
echo [1/3] Cleaning existing data...
sqlcmd -S localhost -d CafmDb -E -i "prepare_presentation_clean.sql"

echo.
echo [2/3] Seeding job plans with all frequencies...
sqlcmd -S localhost -d CafmDb -E -i "prepare_presentation_seed_jobplans.sql"

echo.
echo [3/3] Seeding PPM plans with all frequencies...
sqlcmd -S localhost -d CafmDb -E -i "prepare_presentation_seed_ppm.sql"

echo.
echo ========================================
echo    PREPARATION COMPLETE!
echo ========================================
echo.
echo Summary:
echo   - All assets have 4 job plans (1M, 3M, 6M, 12M)
echo   - Each job plan has 5-10 steps
echo   - All assets have 4 PPM plans (1M, 3M, 6M, 12M)
echo   - System ready for Excel upload demo
echo.
echo You can now:
echo   1. Upload job plans via Excel
echo   2. View all PPM plans in the system
echo   3. Demonstrate multi-frequency PPM
echo.
pause

@echo off
REM ========================================
REM FIX DATABASE AND PREPARE PRESENTATION
REM Complete workflow with duplicate fix
REM ========================================

COLOR 0B
echo.
echo ========================================
echo   FIX DATABASE ^& PREPARE PRESENTATION
echo ========================================
echo.
echo This will execute the complete workflow:
echo.
echo   [Step 0] Fix duplicate buildings (if any)
echo   [Step 1] Seed 10 assets with PPM and Job Plans
echo   [Step 2] Generate PPM Excel files (5 files)
echo   [Step 3] Generate Job Plans Excel files (5 files)
echo.
echo Result: Clean database + Two folders ready for presentation
echo.
echo Press any key to start or Ctrl+C to cancel...
pause > nul

REM ========================================
REM STEP 0: FIX DUPLICATES
REM ========================================
COLOR 0E
echo.
echo ========================================
echo   [STEP 0/4] FIXING DUPLICATES
echo ========================================
echo.
echo Checking and fixing duplicate buildings...
echo.

sqlcmd -S localhost -d CafmDb -E -i "Fix_Duplicate_Buildings.sql"

if %ERRORLEVEL% NEQ 0 (
    COLOR 0C
    echo.
    echo ERROR: Failed to fix duplicates!
    echo Check the error messages above.
    pause
    exit /b 1
)

COLOR 0A
echo.
echo ✓ Database cleaned successfully
echo.
timeout /t 2 /nobreak > nul

REM ========================================
REM STEP 1: SEED DATA
REM ========================================
COLOR 0E
echo.
echo ========================================
echo   [STEP 1/4] SEEDING DATA
echo ========================================
echo.
echo Seeding 10 assets with PPM and Job Plans...
echo.

sqlcmd -S localhost -d CafmDb -E -i "Seed_10_Assets_PPM_JobPlans.sql"

if %ERRORLEVEL% NEQ 0 (
    COLOR 0C
    echo.
    echo ERROR: Failed to seed data!
    echo Check the error messages above.
    pause
    exit /b 1
)

COLOR 0A
echo.
echo ✓ Data seeded successfully
echo.
timeout /t 2 /nobreak > nul

REM ========================================
REM STEP 2: GENERATE PPM EXCEL FILES
REM ========================================
COLOR 0E
echo.
echo ========================================
echo   [STEP 2/4] GENERATING PPM EXCEL FILES
echo ========================================
echo.

powershell -ExecutionPolicy Bypass -File "Generate-PPM-Excel.ps1"

if %ERRORLEVEL% NEQ 0 (
    COLOR 0C
    echo.
    echo ERROR: Failed to generate PPM Excel files!
    pause
    exit /b 1
)

COLOR 0A
echo.
echo ✓ PPM Excel files generated successfully
echo.
timeout /t 2 /nobreak > nul

REM ========================================
REM STEP 3: GENERATE JOB PLANS EXCEL FILES
REM ========================================
COLOR 0E
echo.
echo ========================================
echo   [STEP 3/4] GENERATING JOB PLANS EXCEL
echo ========================================
echo.

powershell -ExecutionPolicy Bypass -File "Generate-JobPlans-Excel.ps1"

if %ERRORLEVEL% NEQ 0 (
    COLOR 0C
    echo.
    echo ERROR: Failed to generate Job Plans Excel files!
    pause
    exit /b 1
)

COLOR 0A
echo.
echo ✓ Job Plans Excel files generated successfully
echo.

REM ========================================
REM SUCCESS SUMMARY
REM ========================================
COLOR 0A
echo.
echo ========================================
echo   ✓ PRESENTATION DATA READY!
echo ========================================
echo.
echo Database:
echo   ✓ Duplicates removed
echo   ✓ 10 assets seeded
echo   ✓ 40 PPM Plans created (4 per asset)
echo   ✓ 40 Job Plans created (4 per asset)
echo   ✓ All plans linked together
echo.
echo Excel Files Created:
echo.
echo   Folder: Excel_PPM_For_Presentation
echo   ✓ PPM_Bulk_1M_Frequency.xlsx
echo   ✓ PPM_Bulk_3M_Frequency.xlsx
echo   ✓ PPM_Bulk_6M_Frequency.xlsx
echo   ✓ PPM_Bulk_12M_Frequency.xlsx
echo   ✓ PPM_Bulk_ALL_Frequencies.xlsx
echo.
echo   Folder: Excel_JobPlans_For_Presentation
echo   ✓ JobPlans_1M_Frequency.xlsx
echo   ✓ JobPlans_3M_Frequency.xlsx
echo   ✓ JobPlans_6M_Frequency.xlsx
echo   ✓ JobPlans_12M_Frequency.xlsx
echo   ✓ JobPlans_ALL_Frequencies.xlsx
echo.
echo ========================================
echo   READY FOR PRESENTATION!
echo ========================================
echo.
echo You can now:
echo   1. Open Excel files for bulk upload demo
echo   2. View PPM schedules in the application
echo   3. View Job Plans in the application
echo   4. Export individual asset schedules
echo.

pause

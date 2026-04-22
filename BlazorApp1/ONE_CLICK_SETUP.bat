@echo off
REM ========================================
REM ONE-CLICK PRESENTATION SETUP
REM Complete automated setup for demo
REM ========================================

COLOR 0A
echo.
echo ========================================
echo    ONE-CLICK PRESENTATION SETUP
echo ========================================
echo.
echo This will automatically:
echo   [1] Clean existing data
echo   [2] Seed PPM plans (all 4 frequencies)
echo   [3] Create job plans (5-10 steps each)
echo   [4] Verify data completeness
echo   [5] Show readiness report
echo.
echo Estimated time: 3-5 minutes
echo.
echo ========================================
echo.
pause

echo.
echo [Step 1/4] Cleaning existing data...
echo ----------------------------------------
sqlcmd -S localhost -d CafmDb -E -i "prepare_presentation_clean.sql"
if %ERRORLEVEL% NEQ 0 (
    COLOR 0C
    echo.
    echo ERROR: Failed to clean data!
    echo Please check SQL Server connection.
    pause
    exit /b 1
)
echo ✓ Data cleaned successfully
timeout /t 2 /nobreak > nul

echo.
echo [Step 2/4] Seeding PPM plans...
echo ----------------------------------------
sqlcmd -S localhost -d CafmDb -E -i "prepare_presentation_seed_ppm.sql"
if %ERRORLEVEL% NEQ 0 (
    COLOR 0C
    echo.
    echo ERROR: Failed to seed PPM plans!
    pause
    exit /b 1
)
echo ✓ PPM plans created successfully
timeout /t 2 /nobreak > nul

echo.
echo [Step 3/4] Creating job plans with steps...
echo ----------------------------------------
sqlcmd -S localhost -d CafmDb -E -i "prepare_presentation_seed_jobplans.sql"
if %ERRORLEVEL% NEQ 0 (
    COLOR 0C
    echo.
    echo ERROR: Failed to create job plans!
    pause
    exit /b 1
)
echo ✓ Job plans created successfully
timeout /t 2 /nobreak > nul

echo.
echo [Step 4/4] Verifying data...
echo ----------------------------------------
sqlcmd -S localhost -d CafmDb -E -i "verify_presentation_data.sql"
if %ERRORLEVEL% NEQ 0 (
    COLOR 0C
    echo.
    echo WARNING: Verification had issues
    echo Please review the output above
    pause
    exit /b 1
)

echo.
echo.
COLOR 0A
echo ========================================
echo    ✓ SETUP COMPLETE!
echo ========================================
echo.
echo Your system is now ready for presentation!
echo.
echo What you have:
echo   ✓ All assets with 4 PPM plans (1M, 3M, 6M, 12M)
echo   ✓ All PPM plans with job plans
echo   ✓ All job plans with 5-10 detailed steps
echo   ✓ 100%% coverage verified
echo.
echo Next steps:
echo   1. Run: dotnet run
echo   2. Navigate to PPM section
echo   3. Start your presentation!
echo.
echo Quick commands:
echo   - VERIFY_DATA.bat     : Check data anytime
echo   - QUICK_CLEAN.bat     : Reset for demo
echo   - EXPORT_TO_EXCEL.bat : Export to CSV
echo.
echo ========================================
echo.
pause

@echo off
REM ========================================
REM GENERATE ALL EXCEL FILES FOR PRESENTATION
REM Creates both Job Plans and PPM Excel files
REM ========================================

COLOR 0A
echo.
echo ========================================
echo    GENERATE ALL EXCEL FILES
echo ========================================
echo.
echo This will create:
echo   1. Job Plans Excel files (all frequencies)
echo   2. Bulk PPM Excel files (all frequencies)
echo.
echo Ready for real-time upload during presentation!
echo.
pause

echo.
echo [1/2] Generating Job Plans Excel files...
echo ----------------------------------------
powershell -ExecutionPolicy Bypass -File "Generate-JobPlans-Excel.ps1"

echo.
echo [2/2] Generating Bulk PPM Excel files...
echo ----------------------------------------
powershell -ExecutionPolicy Bypass -File "Generate-PPM-Excel.ps1"

echo.
echo.
COLOR 0A
echo ========================================
echo    ALL EXCEL FILES READY!
echo ========================================
echo.
echo Folders created:
echo   - Excel_JobPlans_For_Presentation
echo   - Excel_PPM_For_Presentation
echo.
echo Each folder contains:
echo   - 4 separate files (1M, 3M, 6M, 12M)
echo   - 1 combined file (ALL frequencies)
echo.
echo You can now:
echo   1. Open files in Excel
echo   2. Upload via your application
echo   3. Demonstrate real-time import
echo.
echo ========================================
echo.
pause

@echo off
REM ========================================
REM GENERATE BULK PPM EXCEL FILES
REM Creates CSV files for Excel upload
REM ========================================

echo.
echo ========================================
echo    GENERATE BULK PPM EXCEL FILES
echo ========================================
echo.
echo This will create CSV files for bulk PPM upload:
echo   - Separate file for each frequency (1M, 3M, 6M, 12M)
echo   - One combined file with all frequencies
echo   - Ready to open in Excel and upload
echo.
pause

powershell -ExecutionPolicy Bypass -File "Generate-PPM-Excel.ps1"

echo.
echo ========================================
echo    FILES READY!
echo ========================================
echo.
echo Check the Excel_PPM_For_Presentation folder
echo.
pause

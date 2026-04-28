@echo off
REM ====================================================
REM PEOPLE MANAGEMENT API TEST RUNNER
REM ====================================================
echo.
echo =====================================================
echo PEOPLE MANAGEMENT API TEST SUITE
echo =====================================================
echo.
echo This script will:
echo 1. Start the application
echo 2. Wait for it to be ready
echo 3. Run API tests
echo 4. Display results
echo.
pause

REM Start the application in background
echo Starting BlazorApp1...
start /B dotnet run --no-build > nul 2>&1

REM Wait for application to start
echo Waiting for application to start (15 seconds)...
timeout /t 15 /nobreak > nul

REM Run tests
echo.
echo Running API tests...
echo.
powershell -ExecutionPolicy Bypass -File "Test-PeopleManagementAPI.ps1"

REM Capture exit code
set TEST_RESULT=%ERRORLEVEL%

echo.
echo =====================================================
if %TEST_RESULT% EQU 0 (
    echo [SUCCESS] All tests passed!
) else (
    echo [FAILED] Some tests failed.
)
echo =====================================================
echo.
echo Press any key to stop the application and exit...
pause > nul

REM Stop the application
echo Stopping BlazorApp1...
taskkill /F /IM BlazorApp1.exe > nul 2>&1

exit /b %TEST_RESULT%

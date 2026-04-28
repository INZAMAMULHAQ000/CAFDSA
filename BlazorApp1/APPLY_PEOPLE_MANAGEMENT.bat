@echo off
REM ====================================================
REM Apply People Management System to Database
REM ====================================================

echo.
echo ====================================================
echo PEOPLE MANAGEMENT SYSTEM - DATABASE SETUP
echo ====================================================
echo.

REM Get connection details
set /p SERVER="Enter SQL Server name (e.g., localhost or .\SQLEXPRESS): "
set /p DATABASE="Enter Database name (default: CAFSD): "
if "%DATABASE%"=="" set DATABASE=CAFSD

echo.
echo Connecting to: %SERVER%
echo Database: %DATABASE%
echo.
echo Applying People Management System...
echo.

REM Apply the complete setup script
sqlcmd -S %SERVER% -d %DATABASE% -i "Database\Apply_PeopleManagement_Complete.sql" -E

if %ERRORLEVEL% EQU 0 (
    echo.
    echo ====================================================
    echo SUCCESS! People Management System has been applied.
    echo ====================================================
    echo.
    echo Next Steps:
    echo 1. Review the implementation documentation in People-Management\IMPLEMENTATION_COMPLETE.md
    echo 2. Start creating People records with roles
    echo 3. Implement UI pages for People management
    echo 4. Implement authentication using UserAccounts
    echo.
) else (
    echo.
    echo ====================================================
    echo ERROR! Failed to apply People Management System.
    echo ====================================================
    echo.
    echo Please check:
    echo 1. SQL Server is running
    echo 2. Database exists
    echo 3. You have proper permissions
    echo 4. Connection details are correct
    echo.
)

pause

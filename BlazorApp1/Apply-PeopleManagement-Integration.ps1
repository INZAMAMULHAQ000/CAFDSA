# ====================================================
# PEOPLE MANAGEMENT INTEGRATION SCRIPT
# ====================================================
# This script integrates People Management with existing user_accounts
# ====================================================

param(
    [string]$Server = "localhost",
    [string]$Database = "CafmDb",
    [switch]$UseWindowsAuth = $true
)

Write-Host "=====================================================" -ForegroundColor Cyan
Write-Host "PEOPLE MANAGEMENT INTEGRATION" -ForegroundColor Cyan
Write-Host "=====================================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "Server: $Server" -ForegroundColor Gray
Write-Host "Database: $Database" -ForegroundColor Gray
Write-Host "Auth: Windows Authentication" -ForegroundColor Gray
Write-Host ""

# Build sqlcmd connection string
$sqlcmdArgs = @("-S", $Server, "-d", $Database, "-E")

# Step 1: Apply People Management tables (without UserAccounts)
Write-Host "Step 1: Creating People Management tables..." -ForegroundColor Yellow
& sqlcmd @sqlcmdArgs -i "Database\Apply_PeopleManagement_Complete.sql"

if ($LASTEXITCODE -ne 0) {
    Write-Host "[ERROR] Failed to create People Management tables" -ForegroundColor Red
    Write-Host ""
    Write-Host "Troubleshooting:" -ForegroundColor Yellow
    Write-Host "1. Verify SQL Server is running" -ForegroundColor Gray
    Write-Host "2. Check database name: $Database" -ForegroundColor Gray
    Write-Host "3. Verify Windows Authentication permissions" -ForegroundColor Gray
    Write-Host "4. Try running SQL scripts manually in SSMS" -ForegroundColor Gray
    Write-Host ""
    exit 1
}

Write-Host "[SUCCESS] People Management tables created" -ForegroundColor Green
Write-Host ""

# Step 2: Add PersonId to existing user_accounts table
Write-Host "Step 2: Integrating with existing user_accounts table..." -ForegroundColor Yellow
& sqlcmd @sqlcmdArgs -i "Database\Add_PersonId_To_UserAccounts.sql"

if ($LASTEXITCODE -ne 0) {
    Write-Host "[ERROR] Failed to add PersonId to user_accounts" -ForegroundColor Red
    Write-Host ""
    Write-Host "Note: If user_accounts table does not exist, this is expected." -ForegroundColor Yellow
    Write-Host "The table will be created when you run the application." -ForegroundColor Yellow
    Write-Host ""
    exit 1
}

Write-Host "[SUCCESS] PersonId added to user_accounts" -ForegroundColor Green
Write-Host ""

Write-Host "=====================================================" -ForegroundColor Cyan
Write-Host "[SUCCESS] INTEGRATION COMPLETE!" -ForegroundColor Green
Write-Host "=====================================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "SUMMARY:" -ForegroundColor Yellow
Write-Host "- People, PersonRoles, EmployeeDetails, CustomerDetails, VendorDetails tables created"
Write-Host "- PersonId column added to existing user_accounts table"
Write-Host "- Foreign key and unique index created"
Write-Host "- Existing user accounts preserved (PersonId = NULL)"
Write-Host "- New people with login will link to user_accounts via PersonId"
Write-Host ""
Write-Host "NEXT STEPS:" -ForegroundColor Yellow
Write-Host "1. Build the application: dotnet build"
Write-Host "2. Test the API: POST /api/people"
Write-Host "3. Existing login system continues to work normally"
Write-Host ""

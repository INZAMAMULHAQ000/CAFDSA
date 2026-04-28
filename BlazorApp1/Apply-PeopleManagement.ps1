# ====================================================
# Apply People Management System to Database
# ====================================================

Write-Host ""
Write-Host "====================================================" -ForegroundColor Cyan
Write-Host "PEOPLE MANAGEMENT SYSTEM - DATABASE SETUP" -ForegroundColor Cyan
Write-Host "====================================================" -ForegroundColor Cyan
Write-Host ""

# Get connection details
$Server = Read-Host "Enter SQL Server name (e.g., localhost or .\SQLEXPRESS)"
$Database = Read-Host "Enter Database name (default: CAFSD)"
if ([string]::IsNullOrWhiteSpace($Database)) {
    $Database = "CAFSD"
}

Write-Host ""
Write-Host "Connecting to: $Server" -ForegroundColor Yellow
Write-Host "Database: $Database" -ForegroundColor Yellow
Write-Host ""
Write-Host "Applying People Management System..." -ForegroundColor Yellow
Write-Host ""

# Build the sqlcmd command
$SqlFile = Join-Path $PSScriptRoot "Database\Apply_PeopleManagement_Complete.sql"

if (-not (Test-Path $SqlFile)) {
    Write-Host "ERROR: SQL file not found at: $SqlFile" -ForegroundColor Red
    Write-Host ""
    pause
    exit 1
}

try {
    # Execute the SQL script
    $result = sqlcmd -S $Server -d $Database -i $SqlFile -E 2>&1
    
    if ($LASTEXITCODE -eq 0) {
        Write-Host ""
        Write-Host "====================================================" -ForegroundColor Green
        Write-Host "SUCCESS! People Management System has been applied." -ForegroundColor Green
        Write-Host "====================================================" -ForegroundColor Green
        Write-Host ""
        Write-Host "Next Steps:" -ForegroundColor Cyan
        Write-Host "1. Review the implementation documentation in People-Management\IMPLEMENTATION_COMPLETE.md"
        Write-Host "2. Start creating People records with roles"
        Write-Host "3. Implement UI pages for People management"
        Write-Host "4. Implement authentication using UserAccounts"
        Write-Host ""
        
        # Display the result
        Write-Host "Script Output:" -ForegroundColor Cyan
        Write-Host $result
    }
    else {
        throw "SQL execution failed with exit code: $LASTEXITCODE"
    }
}
catch {
    Write-Host ""
    Write-Host "====================================================" -ForegroundColor Red
    Write-Host "ERROR! Failed to apply People Management System." -ForegroundColor Red
    Write-Host "====================================================" -ForegroundColor Red
    Write-Host ""
    Write-Host "Error Details:" -ForegroundColor Red
    Write-Host $_.Exception.Message -ForegroundColor Red
    Write-Host ""
    Write-Host "Please check:" -ForegroundColor Yellow
    Write-Host "1. SQL Server is running"
    Write-Host "2. Database exists"
    Write-Host "3. You have proper permissions"
    Write-Host "4. Connection details are correct"
    Write-Host "5. sqlcmd is installed and in PATH"
    Write-Host ""
}

Write-Host ""
Read-Host "Press Enter to exit"

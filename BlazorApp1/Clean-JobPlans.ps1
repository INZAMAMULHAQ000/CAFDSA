# PowerShell script to clean job plans for demo
# Quick and easy way to reset before presentation

$serverName = "localhost"
$databaseName = "CafmDb"

Write-Host "`n========================================" -ForegroundColor Cyan
Write-Host "   CLEANING JOB PLANS FOR DEMO" -ForegroundColor Yellow
Write-Host "========================================`n" -ForegroundColor Cyan

# Confirm before cleaning
Write-Host "This will delete:" -ForegroundColor Yellow
Write-Host "  - All Job Plans" -ForegroundColor White
Write-Host "  - All Job Plan Steps" -ForegroundColor White
Write-Host "  - All Work Order Steps" -ForegroundColor White
Write-Host ""

$confirm = Read-Host "Are you sure? (yes/no)"

if ($confirm -ne "yes") {
    Write-Host "`nCancelled. No changes made." -ForegroundColor Red
    exit
}

Write-Host "`nCleaning..." -ForegroundColor Cyan

try {
    # Execute cleanup script
    sqlcmd -S $serverName -d $databaseName -E -i "BlazorApp1/clean_job_plans_for_demo.sql"
    
    Write-Host "`n========================================" -ForegroundColor Cyan
    Write-Host "   CLEANUP COMPLETE! ✅" -ForegroundColor Green
    Write-Host "========================================`n" -ForegroundColor Cyan
    
    Write-Host "System is ready for fresh upload!" -ForegroundColor Green
    Write-Host "You can now upload your Excel files.`n" -ForegroundColor White
    
} catch {
    Write-Host "`nError: $_" -ForegroundColor Red
    Write-Host "Please check your database connection.`n" -ForegroundColor Yellow
}

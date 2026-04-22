# ====================================================
# GENERATE JOB PLANS EXCEL FILES (.XLSX)
# Creates separate Excel files for each frequency
# Format: Asset Code, Frequency, Step Number, Step Description
# ====================================================

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "  GENERATING JOB PLANS EXCEL FILES" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Check if ImportExcel module is installed
Write-Host "Checking ImportExcel module..." -ForegroundColor Yellow
if (-not (Get-Module -ListAvailable -Name ImportExcel)) {
    Write-Host "Installing ImportExcel module..." -ForegroundColor Yellow
    Install-Module -Name ImportExcel -Force -Scope CurrentUser -AllowClobber
    Write-Host "ImportExcel module installed successfully" -ForegroundColor Green
}
Import-Module ImportExcel
Write-Host "ImportExcel module loaded" -ForegroundColor Green
Write-Host ""

# Fetch assets from database
Write-Host "Fetching assets from database..." -ForegroundColor Yellow
$assets = @()

$query = "SELECT AssetCode, AssetName FROM [dbo].[Assets] WHERE AssetCode IS NOT NULL AND AssetCode != '' ORDER BY AssetCode"
$result = sqlcmd -S localhost -d CafmDb -E -Q $query -W -s"," -h-1

foreach ($line in $result) {
    if ($line -and $line.Trim() -ne "" -and -not $line.Contains("rows affected")) {
        $parts = $line.Split(',')
        if ($parts.Count -ge 2) {
            $assets += [PSCustomObject]@{
                AssetCode = $parts[0].Trim()
                AssetName = $parts[1].Trim()
            }
        }
    }
}

Write-Host "Found $($assets.Count) assets" -ForegroundColor Green
Write-Host ""

if ($assets.Count -eq 0) {
    Write-Host "No assets found in database!" -ForegroundColor Red
    exit 1
}

# Define frequencies and their step counts
$frequencies = @(
    @{ Code = "1M"; Name = "Monthly"; Steps = 5 }
    @{ Code = "3M"; Name = "Quarterly"; Steps = 7 }
    @{ Code = "6M"; Name = "Semi-annual"; Steps = 8 }
    @{ Code = "12M"; Name = "Annual"; Steps = 10 }
)

# Step descriptions template
$stepDescriptions = @(
    "Initial Safety Check: Verify {0} is safe to work on. Check for hazards and lock out tag out if required.",
    "Visual Inspection: Conduct thorough visual inspection of {0} for any signs of damage wear corrosion or leaks.",
    "Operational Test: Test all operational functions of {0}. Verify normal operation and record any anomalies.",
    "Cleaning and Lubrication: Clean all accessible components. Lubricate moving parts as per manufacturer specifications.",
    "Measurement and Recording: Take and record all relevant measurements for {0}.",
    "Component Inspection: Inspect critical components including bearings seals gaskets and connections for wear or damage.",
    "Calibration Check: Verify calibration of instruments and controls. Adjust if necessary to maintain accuracy.",
    "Filter and Consumables: Check and replace filters belts or other consumables as needed. Document replacements.",
    "Performance Verification: Run performance tests to ensure {0} meets operational specifications.",
    "Documentation and Sign-off: Complete all maintenance documentation update asset records and obtain supervisor sign-off."
)

# Create output directory
$outputDir = "Excel_JobPlans_For_Presentation"
if (Test-Path $outputDir) {
    Remove-Item $outputDir -Recurse -Force
}
New-Item -ItemType Directory -Path $outputDir | Out-Null

Write-Host "Creating Job Plan Excel files..." -ForegroundColor Yellow
Write-Host ""

# Generate a file for each frequency
foreach ($freq in $frequencies) {
    $fileName = "$outputDir/JobPlans_$($freq.Code)_Frequency.xlsx"
    $data = @()
    
    # Generate rows for each asset
    foreach ($asset in $assets) {
        for ($step = 1; $step -le $freq.Steps; $step++) {
            $description = $stepDescriptions[$step - 1] -f $asset.AssetName
            $data += [PSCustomObject]@{
                'Asset Code' = $asset.AssetCode
                'Frequency' = $freq.Code
                'Step Number' = $step
                'Step Description' = $description
            }
        }
    }
    
    # Export to Excel with formatting
    $data | Export-Excel -Path $fileName -AutoSize -TableName "JobPlans" -TableStyle Medium2 -FreezeTopRow -BoldTopRow
    
    $totalRows = $assets.Count * $freq.Steps
    Write-Host "Created: $fileName" -ForegroundColor Green
    Write-Host "  Frequency: $($freq.Code) - $($freq.Name)" -ForegroundColor Gray
    Write-Host "  Assets: $($assets.Count)" -ForegroundColor Gray
    Write-Host "  Steps per asset: $($freq.Steps)" -ForegroundColor Gray
    Write-Host "  Total rows: $totalRows" -ForegroundColor Gray
    Write-Host ""
}

# Create a combined file with all frequencies
Write-Host "Creating combined file with all frequencies..." -ForegroundColor Yellow
$combinedFileName = "$outputDir/JobPlans_ALL_Frequencies.xlsx"
$combinedData = @()

foreach ($freq in $frequencies) {
    foreach ($asset in $assets) {
        for ($step = 1; $step -le $freq.Steps; $step++) {
            $description = $stepDescriptions[$step - 1] -f $asset.AssetName
            $combinedData += [PSCustomObject]@{
                'Asset Code' = $asset.AssetCode
                'Frequency' = $freq.Code
                'Step Number' = $step
                'Step Description' = $description
            }
        }
    }
}

$combinedData | Export-Excel -Path $combinedFileName -AutoSize -TableName "AllJobPlans" -TableStyle Medium2 -FreezeTopRow -BoldTopRow

Write-Host "Created: $combinedFileName" -ForegroundColor Green
Write-Host "  Total rows: $($combinedData.Count)" -ForegroundColor Gray
Write-Host ""

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "  GENERATION COMPLETE!" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "Files created in: $outputDir" -ForegroundColor Green
Write-Host ""
Write-Host "Files:" -ForegroundColor Yellow
Write-Host "  1. JobPlans_1M_Frequency.xlsx" -ForegroundColor White
Write-Host "  2. JobPlans_3M_Frequency.xlsx" -ForegroundColor White
Write-Host "  3. JobPlans_6M_Frequency.xlsx" -ForegroundColor White
Write-Host "  4. JobPlans_12M_Frequency.xlsx" -ForegroundColor White
Write-Host "  5. JobPlans_ALL_Frequencies.xlsx" -ForegroundColor White
Write-Host ""
Write-Host "Features:" -ForegroundColor Yellow
Write-Host "  - Proper Excel format (.xlsx)" -ForegroundColor White
Write-Host "  - Auto-sized columns" -ForegroundColor White
Write-Host "  - Formatted as tables" -ForegroundColor White
Write-Host "  - Frozen header row" -ForegroundColor White
Write-Host "  - Bold headers" -ForegroundColor White
Write-Host ""

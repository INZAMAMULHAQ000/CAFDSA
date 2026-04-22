# ====================================================
# GENERATE BULK PPM EXCEL FILES (.XLSX)
# Creates separate Excel files for each frequency
# Format: AssetName, AssetCode, LocationCode, BuildingCode, FloorCode, RoomCode, Frequency, Start date
# ====================================================

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "  GENERATING BULK PPM EXCEL FILES" -ForegroundColor Cyan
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
            $assetCode = $parts[0].Trim()
            $assetName = $parts[1].Trim()
            
            # Parse location codes from asset code
            $codeParts = $assetCode.Split('-')
            
            $locationCode = "SITE01"
            $buildingCode = "SITE01-01"
            $floorCode = "SITE01-01-01"
            $roomCode = "SITE01-01-01-R01"
            
            if ($codeParts.Count -ge 2) {
                $locationCode = $codeParts[0]
                $buildingCode = "$($codeParts[0])-$($codeParts[1])"
            }
            if ($codeParts.Count -ge 3) {
                $floorCode = "$($codeParts[0])-$($codeParts[1])-$($codeParts[2])"
            }
            if ($codeParts.Count -ge 4) {
                $roomCode = "$($codeParts[0])-$($codeParts[1])-$($codeParts[2])-$($codeParts[3])"
            }
            
            $assets += [PSCustomObject]@{
                AssetCode = $assetCode
                AssetName = $assetName
                LocationCode = $locationCode
                BuildingCode = $buildingCode
                FloorCode = $floorCode
                RoomCode = $roomCode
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

# Define frequencies with start dates
$frequencies = @(
    @{ Code = "1M"; Name = "Monthly"; StartDate = "05-06-2026" }
    @{ Code = "3M"; Name = "Quarterly"; StartDate = "22-06-2026" }
    @{ Code = "6M"; Name = "Semi-annual"; StartDate = "26-07-2026" }
    @{ Code = "12M"; Name = "Annual"; StartDate = "04-08-2026" }
)

# Create output directory
$outputDir = "Excel_PPM_For_Presentation"
if (Test-Path $outputDir) {
    Remove-Item $outputDir -Recurse -Force
}
New-Item -ItemType Directory -Path $outputDir | Out-Null

Write-Host "Creating Bulk PPM Excel files..." -ForegroundColor Yellow
Write-Host ""

# Generate a file for each frequency
foreach ($freq in $frequencies) {
    $fileName = "$outputDir/PPM_Bulk_$($freq.Code)_Frequency.xlsx"
    $data = @()
    
    # Generate rows for each asset
    foreach ($asset in $assets) {
        $data += [PSCustomObject]@{
            'AssetName' = $asset.AssetName
            'AssetCode' = $asset.AssetCode
            'LocationCode' = $asset.LocationCode
            'BuildingCode' = $asset.BuildingCode
            'FloorCode' = $asset.FloorCode
            'RoomCode' = $asset.RoomCode
            'Frequency' = $freq.Code
            'Start date' = $freq.StartDate
        }
    }
    
    # Export to Excel with formatting
    $data | Export-Excel -Path $fileName -AutoSize -TableName "PPMBulk" -TableStyle Medium2 -FreezeTopRow -BoldTopRow
    
    Write-Host "Created: $fileName" -ForegroundColor Green
    Write-Host "  Frequency: $($freq.Code) - $($freq.Name)" -ForegroundColor Gray
    Write-Host "  Assets: $($assets.Count)" -ForegroundColor Gray
    Write-Host "  Start Date: $($freq.StartDate)" -ForegroundColor Gray
    Write-Host ""
}

# Create a combined file with all frequencies
Write-Host "Creating combined file with all frequencies..." -ForegroundColor Yellow
$combinedFileName = "$outputDir/PPM_Bulk_ALL_Frequencies.xlsx"
$combinedData = @()

foreach ($freq in $frequencies) {
    foreach ($asset in $assets) {
        $combinedData += [PSCustomObject]@{
            'AssetName' = $asset.AssetName
            'AssetCode' = $asset.AssetCode
            'LocationCode' = $asset.LocationCode
            'BuildingCode' = $asset.BuildingCode
            'FloorCode' = $asset.FloorCode
            'RoomCode' = $asset.RoomCode
            'Frequency' = $freq.Code
            'Start date' = $freq.StartDate
        }
    }
}

$combinedData | Export-Excel -Path $combinedFileName -AutoSize -TableName "AllPPM" -TableStyle Medium2 -FreezeTopRow -BoldTopRow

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
Write-Host "  1. PPM_Bulk_1M_Frequency.xlsx" -ForegroundColor White
Write-Host "  2. PPM_Bulk_3M_Frequency.xlsx" -ForegroundColor White
Write-Host "  3. PPM_Bulk_6M_Frequency.xlsx" -ForegroundColor White
Write-Host "  4. PPM_Bulk_12M_Frequency.xlsx" -ForegroundColor White
Write-Host "  5. PPM_Bulk_ALL_Frequencies.xlsx" -ForegroundColor White
Write-Host ""
Write-Host "Features:" -ForegroundColor Yellow
Write-Host "  - Proper Excel format (.xlsx)" -ForegroundColor White
Write-Host "  - Auto-sized columns" -ForegroundColor White
Write-Host "  - Formatted as tables" -ForegroundColor White
Write-Host "  - Frozen header row" -ForegroundColor White
Write-Host "  - Bold headers" -ForegroundColor White
Write-Host ""

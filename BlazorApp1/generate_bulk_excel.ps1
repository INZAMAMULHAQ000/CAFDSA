# ============================================
# GENERATE BULK EXCEL FILES FOR 10 ASSETS
# Output: 2 files in Excel_Bulk_Output folder
#   1. PPM_Bulk_Upload.xlsx
#   2. JobPlans_Bulk_Upload.xlsx
# ============================================

Write-Host "Checking ImportExcel module..." -ForegroundColor Yellow
if (-not (Get-Module -ListAvailable -Name ImportExcel)) {
    Install-Module -Name ImportExcel -Force -Scope CurrentUser -AllowClobber
}
Import-Module ImportExcel
Write-Host "Ready." -ForegroundColor Green

# Output folder
$out = "Excel_Bulk_Output"
if (Test-Path $out) { Remove-Item $out -Recurse -Force }
New-Item -ItemType Directory -Path $out | Out-Null

# ============================================
# FILE 1: PPM BULK UPLOAD
# Columns: AssetCode, FrequencyType, StartDate
# Only the 10 assets that have PPM plans
# ============================================
Write-Host ""
Write-Host "Generating PPM_Bulk_Upload.xlsx..." -ForegroundColor Cyan

$ppmQuery = @"
SELECT
    a.AssetCode,
    a.AssetName,
    p.FrequencyType,
    FORMAT(p.StartDate, 'dd-MM-yyyy') AS StartDate
FROM PpmPlans p
INNER JOIN Assets a ON p.AssetId = a.Id
WHERE a.AssetCode IN (
    SELECT TOP 10 AssetCode FROM Assets WHERE AssetCode IS NOT NULL ORDER BY AssetCode
)
ORDER BY a.AssetCode, p.FrequencyType
"@

$ppmRaw = sqlcmd -S localhost -d CafmDb -E -Q $ppmQuery -W -s"|" -h-1
$ppmData = @()

foreach ($line in $ppmRaw) {
    $line = $line.Trim()
    if (-not $line -or $line -match "^\-" -or $line -match "rows affected") { continue }
    $cols = $line.Split('|')
    if ($cols.Count -lt 4) { continue }
    $ppmData += [PSCustomObject]@{
        'AssetCode'     = $cols[0].Trim()
        'AssetName'     = $cols[1].Trim()
        'FrequencyType' = $cols[2].Trim()
        'StartDate'     = $cols[3].Trim()
    }
}

Write-Host "PPM rows: $($ppmData.Count)" -ForegroundColor Green
$ppmData | Export-Excel -Path "$out/PPM_Bulk_Upload.xlsx" -AutoSize -TableName "PPMBulk" -TableStyle Medium2 -FreezeTopRow -BoldTopRow
Write-Host "Created: $out/PPM_Bulk_Upload.xlsx" -ForegroundColor Green

# ============================================
# FILE 2: JOB PLANS BULK UPLOAD
# Columns: AssetCode, Frequency, StepNumber, Description
# ============================================
Write-Host ""
Write-Host "Generating JobPlans_Bulk_Upload.xlsx..." -ForegroundColor Cyan

$jpQuery = @"
SELECT
    a.AssetCode,
    a.AssetName,
    jp.Frequency,
    jps.StepNumber,
    jps.Description
FROM JobPlanSteps jps
INNER JOIN JobPlans jp ON jps.JobPlanId = jp.JobPlanId
INNER JOIN Assets a ON jp.AssetId = a.Id
WHERE a.AssetCode IN (
    SELECT TOP 10 AssetCode FROM Assets WHERE AssetCode IS NOT NULL ORDER BY AssetCode
)
ORDER BY a.AssetCode, jp.Frequency, jps.StepNumber
"@

$jpRaw = sqlcmd -S localhost -d CafmDb -E -Q $jpQuery -W -s"|" -h-1
$jpData = @()

foreach ($line in $jpRaw) {
    $line = $line.Trim()
    if (-not $line -or $line -match "^\-" -or $line -match "rows affected") { continue }
    $cols = $line.Split('|')
    if ($cols.Count -lt 5) { continue }
    $jpData += [PSCustomObject]@{
        'AssetCode'   = $cols[0].Trim()
        'AssetName'   = $cols[1].Trim()
        'Frequency'   = $cols[2].Trim()
        'StepNumber'  = $cols[3].Trim()
        'Description' = $cols[4].Trim()
    }
}

Write-Host "Job Plan rows: $($jpData.Count)" -ForegroundColor Green
$jpData | Export-Excel -Path "$out/JobPlans_Bulk_Upload.xlsx" -AutoSize -TableName "JobPlansBulk" -TableStyle Medium6 -FreezeTopRow -BoldTopRow
Write-Host "Created: $out/JobPlans_Bulk_Upload.xlsx" -ForegroundColor Green

# ============================================
# DONE
# ============================================
Write-Host ""
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "  DONE! Files in: $out" -ForegroundColor Cyan
Write-Host "  1. PPM_Bulk_Upload.xlsx" -ForegroundColor White
Write-Host "  2. JobPlans_Bulk_Upload.xlsx" -ForegroundColor White
Write-Host "========================================" -ForegroundColor Cyan

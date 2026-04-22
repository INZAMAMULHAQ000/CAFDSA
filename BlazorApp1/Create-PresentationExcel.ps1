# PowerShell script to create a presentation-ready Excel file
# This includes summary statistics and sample data

$serverName = "localhost"
$databaseName = "CafmDb"
$outputPath = "artifacts\JobPlans_Presentation.xlsx"

Write-Host "Creating presentation Excel file..." -ForegroundColor Cyan

# SQL Queries
$allDataQuery = @"
SELECT 
    a.AssetCode,
    jp.Frequency,
    jps.StepNumber,
    jps.Description
FROM [dbo].[JobPlanSteps] jps
INNER JOIN [dbo].[JobPlans] jp ON jps.JobPlanId = jp.JobPlanId
INNER JOIN [dbo].[Assets] a ON jp.AssetId = a.Id
ORDER BY 
    a.AssetCode,
    CASE jp.Frequency
        WHEN '1M' THEN 1
        WHEN '3M' THEN 2
        WHEN '6M' THEN 3
        WHEN '12M' THEN 4
    END,
    jps.StepNumber;
"@

$summaryQuery = @"
SELECT 
    jp.Frequency,
    COUNT(DISTINCT jp.JobPlanId) AS JobPlanCount,
    COUNT(jps.StepId) AS TotalSteps,
    AVG(CAST(jps.StepNumber AS FLOAT)) AS AvgStepsPerPlan
FROM [dbo].[JobPlans] jp
LEFT JOIN [dbo].[JobPlanSteps] jps ON jp.JobPlanId = jps.JobPlanId
GROUP BY jp.Frequency
ORDER BY 
    CASE jp.Frequency
        WHEN '1M' THEN 1
        WHEN '3M' THEN 2
        WHEN '6M' THEN 3
        WHEN '12M' THEN 4
    END;
"@

$sampleQuery = @"
SELECT TOP 100
    a.AssetCode,
    jp.Frequency,
    jps.StepNumber,
    jps.Description
FROM [dbo].[JobPlanSteps] jps
INNER JOIN [dbo].[JobPlans] jp ON jps.JobPlanId = jp.JobPlanId
INNER JOIN [dbo].[Assets] a ON jp.AssetId = a.Id
WHERE a.AssetCode IN ('SITE01-B07-01-R02-AST1', 'SITE01-01-F03-R01-79', 'SITE01-01-01-R01-AST1')
ORDER BY 
    a.AssetCode,
    CASE jp.Frequency
        WHEN '1M' THEN 1
        WHEN '3M' THEN 2
        WHEN '6M' THEN 3
        WHEN '12M' THEN 4
    END,
    jps.StepNumber;
"@

# Function to execute query and return dataset
function Get-DataSet {
    param($query)
    
    $connectionString = "Server=$serverName;Database=$databaseName;Integrated Security=True;TrustServerCertificate=True"
    $connection = New-Object System.Data.SqlClient.SqlConnection($connectionString)
    $connection.Open()
    
    $command = $connection.CreateCommand()
    $command.CommandText = $query
    $adapter = New-Object System.Data.SqlClient.SqlDataAdapter($command)
    $dataSet = New-Object System.Data.DataSet
    $adapter.Fill($dataSet) | Out-Null
    
    $connection.Close()
    
    return $dataSet.Tables[0]
}

# Get data
Write-Host "Fetching data from database..." -ForegroundColor Cyan
$allData = Get-DataSet $allDataQuery
$summaryData = Get-DataSet $summaryQuery
$sampleData = Get-DataSet $sampleQuery

Write-Host "Retrieved $($allData.Rows.Count) total rows" -ForegroundColor Green

try {
    $excel = New-Object -ComObject Excel.Application
    $excel.Visible = $false
    $excel.DisplayAlerts = $false
    
    $workbook = $excel.Workbooks.Add()
    
    # ===== SHEET 1: SUMMARY =====
    Write-Host "Creating Summary sheet..." -ForegroundColor Cyan
    $summarySheet = $workbook.Worksheets.Item(1)
    $summarySheet.Name = "Summary"
    
    # Title
    $summarySheet.Cells.Item(1, 1) = "Job Plans Summary Report"
    $summarySheet.Cells.Item(1, 1).Font.Size = 16
    $summarySheet.Cells.Item(1, 1).Font.Bold = $true
    $summarySheet.Cells.Item(1, 1).Font.ColorIndex = 3
    
    # Overview
    $summarySheet.Cells.Item(3, 1) = "Overview"
    $summarySheet.Cells.Item(3, 1).Font.Bold = $true
    $summarySheet.Cells.Item(3, 1).Font.Size = 12
    
    $summarySheet.Cells.Item(4, 1) = "Total Assets:"
    $summarySheet.Cells.Item(4, 2) = "82"
    $summarySheet.Cells.Item(5, 1) = "Total Job Plans:"
    $summarySheet.Cells.Item(5, 2) = "328"
    $summarySheet.Cells.Item(6, 1) = "Total Steps:"
    $summarySheet.Cells.Item(6, 2) = $allData.Rows.Count
    
    # Frequency breakdown
    $summarySheet.Cells.Item(8, 1) = "Breakdown by Frequency"
    $summarySheet.Cells.Item(8, 1).Font.Bold = $true
    $summarySheet.Cells.Item(8, 1).Font.Size = 12
    
    $summarySheet.Cells.Item(9, 1) = "Frequency"
    $summarySheet.Cells.Item(9, 2) = "Job Plans"
    $summarySheet.Cells.Item(9, 3) = "Total Steps"
    $summarySheet.Cells.Item(9, 4) = "Steps per Plan"
    
    $headerRange = $summarySheet.Range("A9:D9")
    $headerRange.Font.Bold = $true
    $headerRange.Interior.ColorIndex = 15
    
    $row = 10
    foreach ($dataRow in $summaryData.Rows) {
        $summarySheet.Cells.Item($row, 1) = $dataRow["Frequency"]
        $summarySheet.Cells.Item($row, 2) = $dataRow["JobPlanCount"]
        $summarySheet.Cells.Item($row, 3) = $dataRow["TotalSteps"]
        $summarySheet.Cells.Item($row, 4) = [math]::Round($dataRow["AvgStepsPerPlan"], 1)
        $row++
    }
    
    $summarySheet.Columns.Item(1).AutoFit() | Out-Null
    $summarySheet.Columns.Item(2).AutoFit() | Out-Null
    $summarySheet.Columns.Item(3).AutoFit() | Out-Null
    $summarySheet.Columns.Item(4).AutoFit() | Out-Null
    
    # ===== SHEET 2: SAMPLE DATA =====
    Write-Host "Creating Sample Data sheet..." -ForegroundColor Cyan
    $sampleSheet = $workbook.Worksheets.Add()
    $sampleSheet.Name = "Sample Data"
    
    # Headers
    $sampleSheet.Cells.Item(1, 1) = "Asset Code"
    $sampleSheet.Cells.Item(1, 2) = "Frequency"
    $sampleSheet.Cells.Item(1, 3) = "Step Number"
    $sampleSheet.Cells.Item(1, 4) = "Step Description"
    
    $headerRange = $sampleSheet.Range("A1:D1")
    $headerRange.Font.Bold = $true
    $headerRange.Interior.ColorIndex = 15
    
    $row = 2
    foreach ($dataRow in $sampleData.Rows) {
        $sampleSheet.Cells.Item($row, 1) = $dataRow["AssetCode"]
        $sampleSheet.Cells.Item($row, 2) = $dataRow["Frequency"]
        $sampleSheet.Cells.Item($row, 3) = $dataRow["StepNumber"]
        $sampleSheet.Cells.Item($row, 4) = $dataRow["Description"]
        $row++
    }
    
    $sampleSheet.Columns.Item(1).AutoFit() | Out-Null
    $sampleSheet.Columns.Item(2).AutoFit() | Out-Null
    $sampleSheet.Columns.Item(3).AutoFit() | Out-Null
    $sampleSheet.Columns.Item(4).ColumnWidth = 80
    
    $dataRange = $sampleSheet.Range("A1:D$($row-1)")
    $dataRange.Borders.LineStyle = 1
    
    # ===== SHEET 3: ALL DATA =====
    Write-Host "Creating All Data sheet..." -ForegroundColor Cyan
    $allDataSheet = $workbook.Worksheets.Add()
    $allDataSheet.Name = "All Job Plans"
    
    # Headers
    $allDataSheet.Cells.Item(1, 1) = "Asset Code"
    $allDataSheet.Cells.Item(1, 2) = "Frequency"
    $allDataSheet.Cells.Item(1, 3) = "Step Number"
    $allDataSheet.Cells.Item(1, 4) = "Step Description"
    
    $headerRange = $allDataSheet.Range("A1:D1")
    $headerRange.Font.Bold = $true
    $headerRange.Interior.ColorIndex = 15
    
    $row = 2
    foreach ($dataRow in $allData.Rows) {
        $allDataSheet.Cells.Item($row, 1) = $dataRow["AssetCode"]
        $allDataSheet.Cells.Item($row, 2) = $dataRow["Frequency"]
        $allDataSheet.Cells.Item($row, 3) = $dataRow["StepNumber"]
        $allDataSheet.Cells.Item($row, 4) = $dataRow["Description"]
        $row++
        
        if ($row % 100 -eq 0) {
            Write-Host "  Processed $row rows..." -ForegroundColor Gray
        }
    }
    
    $allDataSheet.Columns.Item(1).AutoFit() | Out-Null
    $allDataSheet.Columns.Item(2).AutoFit() | Out-Null
    $allDataSheet.Columns.Item(3).AutoFit() | Out-Null
    $allDataSheet.Columns.Item(4).ColumnWidth = 80
    
    $dataRange = $allDataSheet.Range("A1:D$($row-1)")
    $dataRange.Borders.LineStyle = 1
    
    # Save file
    $fullPath = Join-Path (Get-Location) $outputPath
    $workbook.SaveAs($fullPath)
    $workbook.Close()
    $excel.Quit()
    
    # Release COM objects
    [System.Runtime.Interopservices.Marshal]::ReleaseComObject($allDataSheet) | Out-Null
    [System.Runtime.Interopservices.Marshal]::ReleaseComObject($sampleSheet) | Out-Null
    [System.Runtime.Interopservices.Marshal]::ReleaseComObject($summarySheet) | Out-Null
    [System.Runtime.Interopservices.Marshal]::ReleaseComObject($workbook) | Out-Null
    [System.Runtime.Interopservices.Marshal]::ReleaseComObject($excel) | Out-Null
    [System.GC]::Collect()
    [System.GC]::WaitForPendingFinalizers()
    
    Write-Host "`nPresentation Excel file created successfully!" -ForegroundColor Green
    Write-Host "Location: $fullPath" -ForegroundColor Yellow
    Write-Host "`nSheets included:" -ForegroundColor Cyan
    Write-Host "  1. Summary - Overview and statistics" -ForegroundColor White
    Write-Host "  2. Sample Data - 100 sample rows for demo" -ForegroundColor White
    Write-Host "  3. All Job Plans - Complete dataset ($($allData.Rows.Count) rows)" -ForegroundColor White
    
} catch {
    Write-Host "Error: $_" -ForegroundColor Red
}

Write-Host "`nDone!" -ForegroundColor Green

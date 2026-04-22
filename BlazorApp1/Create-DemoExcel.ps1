# Create a smaller demo Excel file for presentation
# Contains only 3 assets for quick demonstration

$serverName = "localhost"
$databaseName = "CafmDb"
$outputPath = "artifacts\JobPlans_Demo.xlsx"

$query = @"
SELECT 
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

Write-Host "Creating demo Excel file..." -ForegroundColor Cyan

$connectionString = "Server=$serverName;Database=$databaseName;Integrated Security=True;TrustServerCertificate=True"
$connection = New-Object System.Data.SqlClient.SqlConnection($connectionString)
$connection.Open()

$command = $connection.CreateCommand()
$command.CommandText = $query
$adapter = New-Object System.Data.SqlClient.SqlDataAdapter($command)
$dataSet = New-Object System.Data.DataSet
$adapter.Fill($dataSet) | Out-Null

$connection.Close()

Write-Host "Retrieved $($dataSet.Tables[0].Rows.Count) rows" -ForegroundColor Green

try {
    $excel = New-Object -ComObject Excel.Application
    $excel.Visible = $false
    $excel.DisplayAlerts = $false
    
    $workbook = $excel.Workbooks.Add()
    $worksheet = $workbook.Worksheets.Item(1)
    $worksheet.Name = "Job Plans Demo"
    
    # Add headers
    $worksheet.Cells.Item(1, 1) = "Asset Code"
    $worksheet.Cells.Item(1, 2) = "Frequency"
    $worksheet.Cells.Item(1, 3) = "Step Number"
    $worksheet.Cells.Item(1, 4) = "Step Description"
    
    # Format headers
    $headerRange = $worksheet.Range("A1:D1")
    $headerRange.Font.Bold = $true
    $headerRange.Interior.ColorIndex = 15
    $headerRange.Font.Size = 11
    
    # Add data
    $row = 2
    foreach ($dataRow in $dataSet.Tables[0].Rows) {
        $worksheet.Cells.Item($row, 1) = $dataRow["AssetCode"]
        $worksheet.Cells.Item($row, 2) = $dataRow["Frequency"]
        $worksheet.Cells.Item($row, 3) = $dataRow["StepNumber"]
        $worksheet.Cells.Item($row, 4) = $dataRow["Description"]
        $row++
    }
    
    # Format columns
    $worksheet.Columns.Item(1).AutoFit() | Out-Null
    $worksheet.Columns.Item(2).AutoFit() | Out-Null
    $worksheet.Columns.Item(3).AutoFit() | Out-Null
    $worksheet.Columns.Item(4).ColumnWidth = 80
    
    # Add borders
    $dataRange = $worksheet.Range("A1:D$($row-1)")
    $dataRange.Borders.LineStyle = 1
    
    # Freeze header row
    $worksheet.Range("A2").Select() | Out-Null
    $excel.ActiveWindow.FreezePanes = $true
    
    # Save
    $fullPath = Join-Path (Get-Location) $outputPath
    $workbook.SaveAs($fullPath)
    $workbook.Close()
    $excel.Quit()
    
    [System.Runtime.Interopservices.Marshal]::ReleaseComObject($worksheet) | Out-Null
    [System.Runtime.Interopservices.Marshal]::ReleaseComObject($workbook) | Out-Null
    [System.Runtime.Interopservices.Marshal]::ReleaseComObject($excel) | Out-Null
    [System.GC]::Collect()
    [System.GC]::WaitForPendingFinalizers()
    
    Write-Host "`nDemo Excel file created!" -ForegroundColor Green
    Write-Host "Location: $fullPath" -ForegroundColor Yellow
    Write-Host "Contains: 3 assets, 12 job plans, $($dataSet.Tables[0].Rows.Count) steps" -ForegroundColor Yellow
    Write-Host "`nAssets included:" -ForegroundColor Cyan
    Write-Host "  - SITE01-B07-01-R02-AST1" -ForegroundColor White
    Write-Host "  - SITE01-01-F03-R01-79" -ForegroundColor White
    Write-Host "  - SITE01-01-01-R01-AST1" -ForegroundColor White
    
} catch {
    Write-Host "Error: $_" -ForegroundColor Red
}

Write-Host "`nDone!" -ForegroundColor Green

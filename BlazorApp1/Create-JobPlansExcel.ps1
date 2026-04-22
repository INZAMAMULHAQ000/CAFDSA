# PowerShell script to export Job Plans to Excel
# This creates a properly formatted Excel file for presentation

$serverName = "localhost"
$databaseName = "CafmDb"
$outputPath = "artifacts\JobPlans_Complete_Export.xlsx"

# SQL Query
$query = @"
SELECT 
    a.AssetCode AS 'AssetCode',
    jp.Frequency AS 'Frequency',
    jps.StepNumber AS 'StepNumber',
    jps.Description AS 'StepDescription'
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

Write-Host "Connecting to database..." -ForegroundColor Cyan

# Create connection
$connectionString = "Server=$serverName;Database=$databaseName;Integrated Security=True;TrustServerCertificate=True"
$connection = New-Object System.Data.SqlClient.SqlConnection($connectionString)
$connection.Open()

# Execute query
$command = $connection.CreateCommand()
$command.CommandText = $query
$adapter = New-Object System.Data.SqlClient.SqlDataAdapter($command)
$dataSet = New-Object System.Data.DataSet
$adapter.Fill($dataSet) | Out-Null

$connection.Close()

Write-Host "Retrieved $($dataSet.Tables[0].Rows.Count) rows from database" -ForegroundColor Green

# Check if Excel is available
try {
    $excel = New-Object -ComObject Excel.Application
    $excel.Visible = $false
    $excel.DisplayAlerts = $false
    
    # Create workbook
    $workbook = $excel.Workbooks.Add()
    $worksheet = $workbook.Worksheets.Item(1)
    $worksheet.Name = "Job Plans"
    
    Write-Host "Creating Excel file..." -ForegroundColor Cyan
    
    # Add headers
    $worksheet.Cells.Item(1, 1) = "Asset Code"
    $worksheet.Cells.Item(1, 2) = "Frequency"
    $worksheet.Cells.Item(1, 3) = "Step Number"
    $worksheet.Cells.Item(1, 4) = "Step Description"
    
    # Format headers
    $headerRange = $worksheet.Range("A1:D1")
    $headerRange.Font.Bold = $true
    $headerRange.Interior.ColorIndex = 15
    $headerRange.Font.ColorIndex = 1
    
    # Add data
    $row = 2
    foreach ($dataRow in $dataSet.Tables[0].Rows) {
        $worksheet.Cells.Item($row, 1) = $dataRow["AssetCode"]
        $worksheet.Cells.Item($row, 2) = $dataRow["Frequency"]
        $worksheet.Cells.Item($row, 3) = $dataRow["StepNumber"]
        $worksheet.Cells.Item($row, 4) = $dataRow["StepDescription"]
        $row++
    }
    
    # Auto-fit columns
    $worksheet.Columns.Item(1).AutoFit() | Out-Null
    $worksheet.Columns.Item(2).AutoFit() | Out-Null
    $worksheet.Columns.Item(3).AutoFit() | Out-Null
    $worksheet.Columns.Item(4).ColumnWidth = 80
    
    # Add borders
    $dataRange = $worksheet.Range("A1:D$($row-1)")
    $dataRange.Borders.LineStyle = 1
    
    # Save file
    $fullPath = Join-Path (Get-Location) $outputPath
    $workbook.SaveAs($fullPath)
    $workbook.Close()
    $excel.Quit()
    
    # Release COM objects
    [System.Runtime.Interopservices.Marshal]::ReleaseComObject($worksheet) | Out-Null
    [System.Runtime.Interopservices.Marshal]::ReleaseComObject($workbook) | Out-Null
    [System.Runtime.Interopservices.Marshal]::ReleaseComObject($excel) | Out-Null
    [System.GC]::Collect()
    [System.GC]::WaitForPendingFinalizers()
    
    Write-Host "`nExcel file created successfully!" -ForegroundColor Green
    Write-Host "Location: $fullPath" -ForegroundColor Yellow
    Write-Host "Total rows: $($dataSet.Tables[0].Rows.Count)" -ForegroundColor Yellow
    
} catch {
    Write-Host "Excel is not available. Creating CSV instead..." -ForegroundColor Yellow
    
    # Export to CSV as fallback
    $csvPath = "artifacts\JobPlans_Complete_Export.csv"
    $fullCsvPath = Join-Path (Get-Location) $csvPath
    
    # Create CSV with proper headers
    $csv = @()
    $csv += "Asset Code,Frequency,Step Number,Step Description"
    
    foreach ($dataRow in $dataSet.Tables[0].Rows) {
        $line = '"{0}","{1}",{2},"{3}"' -f `
            $dataRow["AssetCode"], `
            $dataRow["Frequency"], `
            $dataRow["StepNumber"], `
            $dataRow["StepDescription"].Replace('"', '""')
        $csv += $line
    }
    
    $csv | Out-File -FilePath $fullCsvPath -Encoding UTF8
    
    Write-Host "`nCSV file created successfully!" -ForegroundColor Green
    Write-Host "Location: $fullCsvPath" -ForegroundColor Yellow
    Write-Host "Total rows: $($dataSet.Tables[0].Rows.Count)" -ForegroundColor Yellow
    Write-Host "`nYou can open this CSV in Excel and save as .xlsx" -ForegroundColor Cyan
}

Write-Host "`nDone!" -ForegroundColor Green

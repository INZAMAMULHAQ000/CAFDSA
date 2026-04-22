-- ====================================================
-- EXPORT JOB PLANS TO CSV FOR EXCEL TEMPLATE
-- Creates a CSV file that can be opened in Excel
-- ====================================================

SET NOCOUNT ON;

PRINT '========================================';
PRINT 'EXPORTING JOB PLANS TO CSV';
PRINT '========================================';
PRINT '';

-- Export Job Plans with Steps
SELECT 
    a.AssetCode,
    a.AssetName,
    p.FrequencyType,
    jp.Name AS JobPlanName,
    jps.StepNumber,
    jps.Description AS StepDescription
FROM [dbo].[Assets] a
INNER JOIN [dbo].[PpmPlans] p ON a.Id = p.AssetId
INNER JOIN [dbo].[JobPlans] jp ON p.Id = jp.PpmPlanId
INNER JOIN [dbo].[JobPlanSteps] jps ON jp.JobPlanId = jps.JobPlanId
WHERE p.IsActive = 1
ORDER BY 
    a.AssetCode,
    CASE p.FrequencyType
        WHEN '1M' THEN 1
        WHEN '3M' THEN 2
        WHEN '6M' THEN 3
        WHEN '12M' THEN 4
    END,
    jps.StepNumber;

PRINT '';
PRINT 'Export complete!';
PRINT '';
PRINT 'To save as CSV:';
PRINT '1. Run this script in SSMS';
PRINT '2. Click "Results to File" (Ctrl+Shift+F)';
PRINT '3. Save as JobPlans_Export.csv';
PRINT '4. Open in Excel';
PRINT '';
GO

-- Alternative: Export summary for quick reference
PRINT '========================================';
PRINT 'JOB PLANS SUMMARY';
PRINT '========================================';
PRINT '';

SELECT 
    a.AssetCode,
    a.AssetName,
    p.FrequencyType,
    jp.Name AS JobPlanName,
    COUNT(jps.StepId) AS TotalSteps,
    MIN(jps.Description) AS FirstStep
FROM [dbo].[Assets] a
INNER JOIN [dbo].[PpmPlans] p ON a.Id = p.AssetId
INNER JOIN [dbo].[JobPlans] jp ON p.Id = jp.PpmPlanId
LEFT JOIN [dbo].[JobPlanSteps] jps ON jp.JobPlanId = jps.JobPlanId
WHERE p.IsActive = 1
GROUP BY 
    a.AssetCode,
    a.AssetName,
    p.FrequencyType,
    jp.Name,
    jp.JobPlanId
ORDER BY 
    a.AssetCode,
    CASE p.FrequencyType
        WHEN '1M' THEN 1
        WHEN '3M' THEN 2
        WHEN '6M' THEN 3
        WHEN '12M' THEN 4
    END;

PRINT '';
GO

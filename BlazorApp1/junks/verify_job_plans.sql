-- ====================================================
-- VERIFY JOB PLANS DATA
-- ====================================================

PRINT 'Job Plans Summary:';
PRINT '==================';

-- Total counts
SELECT 
    'Total Assets' AS Metric,
    COUNT(*) AS Count
FROM [dbo].[Assets]
WHERE AssetCode IS NOT NULL AND AssetCode != ''

UNION ALL

SELECT 
    'Total Job Plans' AS Metric,
    COUNT(*) AS Count
FROM [dbo].[JobPlans]

UNION ALL

SELECT 
    'Total Job Plan Steps' AS Metric,
    COUNT(*) AS Count
FROM [dbo].[JobPlanSteps];

PRINT '';
PRINT 'Job Plans by Frequency:';
SELECT 
    jp.Frequency,
    COUNT(DISTINCT jp.JobPlanId) AS JobPlanCount,
    COUNT(jps.StepId) AS TotalSteps
FROM [dbo].[JobPlans] jp
LEFT JOIN [dbo].[JobPlanSteps] jps ON jp.JobPlanId = jps.JobPlanId
GROUP BY jp.Frequency
ORDER BY jp.Frequency;

PRINT '';
PRINT 'Sample: Asset SITE01-B07-01-R02-AST1 Job Plans:';
SELECT 
    jp.JobPlanId,
    jp.Name,
    a.AssetCode,
    a.AssetName,
    jp.Frequency,
    COUNT(jps.StepId) AS StepCount
FROM [dbo].[JobPlans] jp
INNER JOIN [dbo].[Assets] a ON jp.AssetId = a.Id
LEFT JOIN [dbo].[JobPlanSteps] jps ON jp.JobPlanId = jps.JobPlanId
WHERE a.AssetCode = 'SITE01-B07-01-R02-AST1'
GROUP BY jp.JobPlanId, jp.Name, a.AssetCode, a.AssetName, jp.Frequency
ORDER BY jp.Frequency;

PRINT '';
PRINT 'Sample: Steps for SITE01-B07-01-R02-AST1 (1M Frequency):';
SELECT 
    jps.StepId,
    jps.StepNumber,
    jps.Description
FROM [dbo].[JobPlanSteps] jps
INNER JOIN [dbo].[JobPlans] jp ON jps.JobPlanId = jp.JobPlanId
INNER JOIN [dbo].[Assets] a ON jp.AssetId = a.Id
WHERE a.AssetCode = 'SITE01-B07-01-R02-AST1' AND jp.Frequency = '1M'
ORDER BY jps.StepNumber;

PRINT '';
PRINT 'Check existing PPM Work Orders for SITE01-B07-01-R02-AST1:';
SELECT 
    wo.Id,
    wo.TaskNumber,
    wo.Description,
    wo.AssetCode,
    wo.ServType,
    wo.Status,
    wo.ScheduledDate,
    (SELECT COUNT(*) FROM WorkOrderSteps WHERE WorkOrderId = wo.Id) AS StepCount
FROM [dbo].[WorkOrders] wo
WHERE wo.AssetCode = 'SITE01-B07-01-R02-AST1' AND wo.ServType = 'PPM'
ORDER BY wo.Id DESC;

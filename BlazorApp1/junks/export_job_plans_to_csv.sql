-- ====================================================
-- EXPORT JOB PLANS TO CSV FORMAT
-- This will generate data in Excel-compatible format
-- ====================================================

SET NOCOUNT ON;

SELECT 
    a.AssetCode AS 'Asset Code',
    jp.Frequency AS 'Frequency',
    jps.StepNumber AS 'Step Number',
    jps.Description AS 'Step Description'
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

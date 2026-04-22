-- ====================================================
-- VERIFY PRESENTATION DATA
-- Comprehensive verification of seeded data
-- ====================================================

SET NOCOUNT ON;

PRINT '========================================';
PRINT 'PRESENTATION DATA VERIFICATION';
PRINT '========================================';
PRINT '';

-- 1. Overall Counts
PRINT '1. OVERALL DATA COUNTS';
PRINT '----------------------';
SELECT 
    'Assets' AS DataType,
    COUNT(*) AS TotalCount
FROM [dbo].[Assets]
WHERE AssetCode IS NOT NULL AND AssetCode != ''
UNION ALL
SELECT 
    'PPM Plans' AS DataType,
    COUNT(*) AS TotalCount
FROM [dbo].[PpmPlans]
WHERE IsActive = 1
UNION ALL
SELECT 
    'Job Plans' AS DataType,
    COUNT(*) AS TotalCount
FROM [dbo].[JobPlans]
UNION ALL
SELECT 
    'Job Plan Steps' AS DataType,
    COUNT(*) AS TotalCount
FROM [dbo].[JobPlanSteps];

PRINT '';
PRINT '';

-- 2. PPM Plans by Frequency
PRINT '2. PPM PLANS BY FREQUENCY';
PRINT '-------------------------';
SELECT 
    FrequencyType,
    COUNT(*) AS PlanCount,
    MIN(NextRunDate) AS EarliestNextRun,
    MAX(NextRunDate) AS LatestNextRun
FROM [dbo].[PpmPlans]
WHERE IsActive = 1
GROUP BY FrequencyType
ORDER BY 
    CASE FrequencyType
        WHEN '1M' THEN 1
        WHEN '3M' THEN 2
        WHEN '6M' THEN 3
        WHEN '12M' THEN 4
    END;

PRINT '';
PRINT '';

-- 3. Job Plans by Frequency with Step Counts
PRINT '3. JOB PLANS BY FREQUENCY';
PRINT '-------------------------';
SELECT 
    p.FrequencyType,
    COUNT(DISTINCT jp.JobPlanId) AS JobPlanCount,
    MIN(StepCounts.StepCount) AS MinSteps,
    MAX(StepCounts.StepCount) AS MaxSteps,
    AVG(CAST(StepCounts.StepCount AS FLOAT)) AS AvgSteps
FROM [dbo].[PpmPlans] p
INNER JOIN [dbo].[JobPlans] jp ON p.Id = jp.PpmPlanId
LEFT JOIN (
    SELECT JobPlanId, COUNT(*) AS StepCount
    FROM [dbo].[JobPlanSteps]
    GROUP BY JobPlanId
) StepCounts ON jp.JobPlanId = StepCounts.JobPlanId
WHERE p.IsActive = 1
GROUP BY p.FrequencyType
ORDER BY 
    CASE p.FrequencyType
        WHEN '1M' THEN 1
        WHEN '3M' THEN 2
        WHEN '6M' THEN 3
        WHEN '12M' THEN 4
    END;

PRINT '';
PRINT '';

-- 4. Asset Coverage Analysis
PRINT '4. ASSET COVERAGE ANALYSIS';
PRINT '--------------------------';

-- Assets with all 4 frequencies
DECLARE @AssetsWithAll4 INT;
SELECT @AssetsWithAll4 = COUNT(*)
FROM (
    SELECT AssetId
    FROM [dbo].[PpmPlans]
    WHERE IsActive = 1
    GROUP BY AssetId
    HAVING COUNT(DISTINCT FrequencyType) = 4
) AS Complete;

-- Assets with incomplete coverage
DECLARE @AssetsIncomplete INT;
SELECT @AssetsIncomplete = COUNT(*)
FROM (
    SELECT a.Id
    FROM [dbo].[Assets] a
    LEFT JOIN [dbo].[PpmPlans] p ON a.Id = p.AssetId AND p.IsActive = 1
    WHERE a.AssetCode IS NOT NULL AND a.AssetCode != ''
    GROUP BY a.Id
    HAVING COUNT(DISTINCT p.FrequencyType) < 4 OR COUNT(DISTINCT p.FrequencyType) IS NULL
) AS Incomplete;

-- Total assets
DECLARE @TotalAssets INT;
SELECT @TotalAssets = COUNT(*) 
FROM [dbo].[Assets] 
WHERE AssetCode IS NOT NULL AND AssetCode != '';

SELECT 
    @TotalAssets AS TotalAssets,
    @AssetsWithAll4 AS AssetsWithAll4Frequencies,
    @AssetsIncomplete AS AssetsWithIncompleteFrequencies,
    CAST((@AssetsWithAll4 * 100.0 / NULLIF(@TotalAssets, 0)) AS DECIMAL(5,2)) AS CoveragePercentage;

PRINT '';
PRINT '';

-- 5. Assets Missing Frequencies (if any)
PRINT '5. ASSETS WITH INCOMPLETE COVERAGE';
PRINT '-----------------------------------';
IF @AssetsIncomplete > 0
BEGIN
    SELECT TOP 10
        a.AssetCode,
        a.AssetName,
        COUNT(DISTINCT p.FrequencyType) AS FrequencyCount,
        STRING_AGG(p.FrequencyType, ', ') AS ExistingFrequencies,
        CASE 
            WHEN COUNT(DISTINCT p.FrequencyType) = 0 THEN '1M, 3M, 6M, 12M'
            ELSE 'Check manually'
        END AS MissingFrequencies
    FROM [dbo].[Assets] a
    LEFT JOIN [dbo].[PpmPlans] p ON a.Id = p.AssetId AND p.IsActive = 1
    WHERE a.AssetCode IS NOT NULL AND a.AssetCode != ''
    GROUP BY a.Id, a.AssetCode, a.AssetName
    HAVING COUNT(DISTINCT p.FrequencyType) < 4
    ORDER BY FrequencyCount, a.AssetCode;
END
ELSE
BEGIN
    PRINT '✓ All assets have complete coverage (all 4 frequencies)!';
END

PRINT '';
PRINT '';

-- 6. Sample Data Preview
PRINT '6. SAMPLE DATA PREVIEW (First 5 Assets)';
PRINT '---------------------------------------';
SELECT TOP 5
    a.AssetCode,
    a.AssetName,
    p.FrequencyType,
    jp.Name AS JobPlanName,
    COUNT(jps.StepId) AS StepCount,
    p.NextRunDate
FROM [dbo].[Assets] a
INNER JOIN [dbo].[PpmPlans] p ON a.Id = p.AssetId
INNER JOIN [dbo].[JobPlans] jp ON p.Id = jp.PpmPlanId
LEFT JOIN [dbo].[JobPlanSteps] jps ON jp.JobPlanId = jps.JobPlanId
WHERE p.IsActive = 1
GROUP BY a.AssetCode, a.AssetName, p.FrequencyType, jp.Name, p.NextRunDate, jp.JobPlanId
ORDER BY a.AssetCode, 
    CASE p.FrequencyType
        WHEN '1M' THEN 1
        WHEN '3M' THEN 2
        WHEN '6M' THEN 3
        WHEN '12M' THEN 4
    END;

PRINT '';
PRINT '';

-- 7. Readiness Check
PRINT '7. PRESENTATION READINESS CHECK';
PRINT '--------------------------------';

DECLARE @ReadinessScore INT = 0;
DECLARE @MaxScore INT = 5;

-- Check 1: All assets have PPM plans
IF @AssetsWithAll4 = @TotalAssets
BEGIN
    PRINT '✓ All assets have complete PPM coverage';
    SET @ReadinessScore = @ReadinessScore + 1;
END
ELSE
BEGIN
    PRINT '✗ Some assets missing PPM plans';
END

-- Check 2: All PPM plans have job plans
DECLARE @PPMsWithJobPlans INT;
SELECT @PPMsWithJobPlans = COUNT(DISTINCT jp.PpmPlanId)
FROM [dbo].[JobPlans] jp;

DECLARE @TotalPPMs INT;
SELECT @TotalPPMs = COUNT(*) FROM [dbo].[PpmPlans] WHERE IsActive = 1;

IF @PPMsWithJobPlans = @TotalPPMs
BEGIN
    PRINT '✓ All PPM plans have job plans';
    SET @ReadinessScore = @ReadinessScore + 1;
END
ELSE
BEGIN
    PRINT '✗ Some PPM plans missing job plans';
END

-- Check 3: All job plans have steps
DECLARE @JobPlansWithSteps INT;
SELECT @JobPlansWithSteps = COUNT(DISTINCT JobPlanId)
FROM [dbo].[JobPlanSteps];

DECLARE @TotalJobPlans INT;
SELECT @TotalJobPlans = COUNT(*) FROM [dbo].[JobPlans];

IF @JobPlansWithSteps = @TotalJobPlans
BEGIN
    PRINT '✓ All job plans have steps';
    SET @ReadinessScore = @ReadinessScore + 1;
END
ELSE
BEGIN
    PRINT '✗ Some job plans missing steps';
END

-- Check 4: All 4 frequencies represented
DECLARE @FrequencyCount INT;
SELECT @FrequencyCount = COUNT(DISTINCT FrequencyType)
FROM [dbo].[PpmPlans]
WHERE IsActive = 1;

IF @FrequencyCount = 4
BEGIN
    PRINT '✓ All 4 frequency types present (1M, 3M, 6M, 12M)';
    SET @ReadinessScore = @ReadinessScore + 1;
END
ELSE
BEGIN
    PRINT '✗ Missing some frequency types';
END

-- Check 5: Adequate step counts
DECLARE @MinStepCount INT;
SELECT @MinStepCount = MIN(StepCount)
FROM (
    SELECT COUNT(*) AS StepCount
    FROM [dbo].[JobPlanSteps]
    GROUP BY JobPlanId
) AS StepCounts;

IF @MinStepCount >= 5
BEGIN
    PRINT '✓ All job plans have adequate steps (5+)';
    SET @ReadinessScore = @ReadinessScore + 1;
END
ELSE
BEGIN
    PRINT '✗ Some job plans have too few steps';
END

PRINT '';
PRINT 'READINESS SCORE: ' + CAST(@ReadinessScore AS NVARCHAR) + ' / ' + CAST(@MaxScore AS NVARCHAR);

IF @ReadinessScore = @MaxScore
BEGIN
    PRINT '';
    PRINT '========================================';
    PRINT '   ✓ SYSTEM READY FOR PRESENTATION!';
    PRINT '========================================';
END
ELSE
BEGIN
    PRINT '';
    PRINT '========================================';
    PRINT '   ⚠ SYSTEM NEEDS ATTENTION';
    PRINT '========================================';
    PRINT 'Run PREPARE_FOR_PRESENTATION.bat to fix issues.';
END

PRINT '';
GO

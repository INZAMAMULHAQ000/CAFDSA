-- ====================================================
-- SEED JOB PLANS TEST DATA
-- Clean existing job plans and seed comprehensive test data
-- for all assets with all frequency types (1M, 3M, 6M, 12M)
-- ====================================================

-- STEP 1: Clean existing job plan data
PRINT 'Cleaning existing job plan data...';

DELETE FROM [dbo].[WorkOrderSteps];
DELETE FROM [dbo].[JobPlanSteps];
DELETE FROM [dbo].[JobPlans];

PRINT 'Existing job plan data cleaned.';
GO

-- STEP 2: Seed job plans for all assets with all frequencies
PRINT 'Seeding job plans for all assets...';

DECLARE @AssetId INT;
DECLARE @AssetCode NVARCHAR(100);
DECLARE @AssetName NVARCHAR(200);
DECLARE @Frequency NVARCHAR(10);
DECLARE @JobPlanId INT;

-- Cursor to iterate through all assets
DECLARE asset_cursor CURSOR FOR
SELECT Id, AssetCode, AssetName
FROM [dbo].[Assets]
WHERE AssetCode IS NOT NULL AND AssetCode != '';

OPEN asset_cursor;
FETCH NEXT FROM asset_cursor INTO @AssetId, @AssetCode, @AssetName;

WHILE @@FETCH_STATUS = 0
BEGIN
    -- For each asset, create job plans for all 4 frequencies
    DECLARE @FrequencyIndex INT = 1;
    
    WHILE @FrequencyIndex <= 4
    BEGIN
        -- Determine frequency
        SET @Frequency = CASE @FrequencyIndex
            WHEN 1 THEN '1M'
            WHEN 2 THEN '3M'
            WHEN 3 THEN '6M'
            WHEN 4 THEN '12M'
        END;
        
        -- Insert Job Plan
        INSERT INTO [dbo].[JobPlans] (AssetId, Frequency, Name, CreatedAt)
        VALUES (
            @AssetId,
            @Frequency,
            'Job Plan for ' + @AssetCode + ' (' + @Frequency + ')',
            GETDATE()
        );
        
        SET @JobPlanId = SCOPE_IDENTITY();
        
        -- Insert Job Plan Steps (3-5 steps per frequency)
        DECLARE @StepCount INT = CASE @FrequencyIndex
            WHEN 1 THEN 3  -- 1M: 3 steps
            WHEN 2 THEN 4  -- 3M: 4 steps
            WHEN 3 THEN 5  -- 6M: 5 steps
            WHEN 4 THEN 5  -- 12M: 5 steps
        END;
        
        DECLARE @StepNumber INT = 1;
        WHILE @StepNumber <= @StepCount
        BEGIN
            INSERT INTO [dbo].[JobPlanSteps] (JobPlanId, StepNumber, Description)
            VALUES (
                @JobPlanId,
                @StepNumber,
                @Frequency + ' Maintenance - Step ' + CAST(@StepNumber AS NVARCHAR) + ': ' + 
                CASE @StepNumber
                    WHEN 1 THEN 'Visual inspection of ' + @AssetName + ' for any visible damage or wear'
                    WHEN 2 THEN 'Check and clean all accessible components and surfaces'
                    WHEN 3 THEN 'Test operational functionality and record readings'
                    WHEN 4 THEN 'Lubricate moving parts and check fluid levels'
                    WHEN 5 THEN 'Document findings and recommend any corrective actions'
                    ELSE 'Additional maintenance task ' + CAST(@StepNumber AS NVARCHAR)
                END
            );
            
            SET @StepNumber = @StepNumber + 1;
        END;
        
        SET @FrequencyIndex = @FrequencyIndex + 1;
    END;
    
    FETCH NEXT FROM asset_cursor INTO @AssetId, @AssetCode, @AssetName;
END;

CLOSE asset_cursor;
DEALLOCATE asset_cursor;

PRINT 'Job plans seeded successfully.';
GO

-- STEP 3: Verify seeded data
PRINT 'Verification Report:';
PRINT '-------------------';

SELECT 
    'Total Assets' AS Metric,
    COUNT(*) AS Count
FROM [dbo].[Assets]
WHERE AssetCode IS NOT NULL AND AssetCode != ''

UNION ALL

SELECT 
    'Total Job Plans Created' AS Metric,
    COUNT(*) AS Count
FROM [dbo].[JobPlans]

UNION ALL

SELECT 
    'Total Job Plan Steps Created' AS Metric,
    COUNT(*) AS Count
FROM [dbo].[JobPlanSteps];

PRINT '';
PRINT 'Job Plans by Frequency:';
SELECT 
    Frequency,
    COUNT(*) AS JobPlanCount
FROM [dbo].[JobPlans]
GROUP BY Frequency
ORDER BY Frequency;

PRINT '';
PRINT 'Sample Job Plans (First 10):';
SELECT TOP 10
    jp.JobPlanId,
    jp.Name,
    a.AssetCode,
    jp.Frequency,
    COUNT(jps.StepId) AS StepCount
FROM [dbo].[JobPlans] jp
INNER JOIN [dbo].[Assets] a ON jp.AssetId = a.Id
LEFT JOIN [dbo].[JobPlanSteps] jps ON jp.JobPlanId = jps.JobPlanId
GROUP BY jp.JobPlanId, jp.Name, a.AssetCode, jp.Frequency
ORDER BY jp.JobPlanId;

PRINT '';
PRINT 'Seeding completed successfully!';
GO

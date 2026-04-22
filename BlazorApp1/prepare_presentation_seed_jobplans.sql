-- ====================================================
-- SEED JOB PLANS FOR ALL ASSETS - ALL FREQUENCIES
-- Creates comprehensive job plans with 5-10 steps each
-- ====================================================

SET NOCOUNT ON;

PRINT '========================================';
PRINT 'SEEDING JOB PLANS FOR PRESENTATION';
PRINT '========================================';
PRINT '';

DECLARE @TotalPPMs INT;
DECLARE @ProcessedPPMs INT = 0;
DECLARE @TotalJobPlansCreated INT = 0;
DECLARE @TotalStepsCreated INT = 0;

-- Get total PPM count
SELECT @TotalPPMs = COUNT(*) 
FROM [dbo].[PpmPlans] 
WHERE IsActive = 1;

PRINT 'Total PPM Plans to Process: ' + CAST(@TotalPPMs AS NVARCHAR);
PRINT '';
PRINT 'Creating Job Plans with Steps...';
PRINT '';

-- Variables for cursor
DECLARE @PpmPlanId INT;
DECLARE @AssetId INT;
DECLARE @AssetCode NVARCHAR(100);
DECLARE @AssetName NVARCHAR(200);
DECLARE @FrequencyType NVARCHAR(10);
DECLARE @JobPlanId INT;

-- Cursor to iterate through all PPM plans
DECLARE ppm_cursor CURSOR FOR
SELECT 
    p.Id,
    p.AssetId,
    a.AssetCode,
    a.AssetName,
    p.FrequencyType
FROM [dbo].[PpmPlans] p
INNER JOIN [dbo].[Assets] a ON p.AssetId = a.Id
WHERE p.IsActive = 1
ORDER BY a.AssetCode, p.FrequencyType;

OPEN ppm_cursor;
FETCH NEXT FROM ppm_cursor INTO @PpmPlanId, @AssetId, @AssetCode, @AssetName, @FrequencyType;

BEGIN TRY
    WHILE @@FETCH_STATUS = 0
    BEGIN
        -- Check if job plan already exists for this PPM
        IF NOT EXISTS (
            SELECT 1 FROM [dbo].[JobPlans] 
            WHERE PpmPlanId = @PpmPlanId
        )
        BEGIN
            -- Create Job Plan
            INSERT INTO [dbo].[JobPlans] (
                PpmPlanId,
                Name,
                CreatedAt
            )
            VALUES (
                @PpmPlanId,
                'Job Plan: ' + @AssetCode + ' - ' + @FrequencyType,
                GETDATE()
            );
            
            SET @JobPlanId = SCOPE_IDENTITY();
            SET @TotalJobPlansCreated = @TotalJobPlansCreated + 1;
            
            -- Determine number of steps based on frequency
            DECLARE @StepCount INT = CASE @FrequencyType
                WHEN '1M' THEN 5   -- Monthly: 5 steps
                WHEN '3M' THEN 7   -- Quarterly: 7 steps
                WHEN '6M' THEN 8   -- Semi-annual: 8 steps
                WHEN '12M' THEN 10 -- Annual: 10 steps
                ELSE 5
            END;
            
            -- Create Job Plan Steps
            DECLARE @StepNumber INT = 1;
            WHILE @StepNumber <= @StepCount
            BEGIN
                DECLARE @StepDescription NVARCHAR(MAX);
                
                -- Generate contextual step descriptions
                SET @StepDescription = CASE @StepNumber
                    WHEN 1 THEN 'Initial Safety Check: Verify ' + @AssetName + ' is safe to work on. Check for hazards, lock out/tag out if required.'
                    WHEN 2 THEN 'Visual Inspection: Conduct thorough visual inspection of ' + @AssetName + ' for any signs of damage, wear, corrosion, or leaks.'
                    WHEN 3 THEN 'Operational Test: Test all operational functions of ' + @AssetName + '. Verify normal operation and record any anomalies.'
                    WHEN 4 THEN 'Cleaning & Lubrication: Clean all accessible components. Lubricate moving parts as per manufacturer specifications.'
                    WHEN 5 THEN 'Measurement & Recording: Take and record all relevant measurements (temperature, pressure, vibration, etc.) for ' + @AssetName + '.'
                    WHEN 6 THEN 'Component Inspection: Inspect critical components including bearings, seals, gaskets, and connections for wear or damage.'
                    WHEN 7 THEN 'Calibration Check: Verify calibration of instruments and controls. Adjust if necessary to maintain accuracy.'
                    WHEN 8 THEN 'Filter & Consumables: Check and replace filters, belts, or other consumables as needed. Document replacements.'
                    WHEN 9 THEN 'Performance Verification: Run performance tests to ensure ' + @AssetName + ' meets operational specifications.'
                    WHEN 10 THEN 'Documentation & Sign-off: Complete all maintenance documentation, update asset records, and obtain supervisor sign-off.'
                    ELSE 'Additional Maintenance Step ' + CAST(@StepNumber AS NVARCHAR) + ': Perform additional checks as required for ' + @FrequencyType + ' maintenance.'
                END;
                
                INSERT INTO [dbo].[JobPlanSteps] (
                    JobPlanId,
                    StepNumber,
                    Description
                )
                VALUES (
                    @JobPlanId,
                    @StepNumber,
                    @StepDescription
                );
                
                SET @TotalStepsCreated = @TotalStepsCreated + 1;
                SET @StepNumber = @StepNumber + 1;
            END
        END
        
        SET @ProcessedPPMs = @ProcessedPPMs + 1;
        
        -- Progress indicator every 20 PPMs
        IF @ProcessedPPMs % 20 = 0
        BEGIN
            PRINT 'Processed ' + CAST(@ProcessedPPMs AS NVARCHAR) + ' / ' + CAST(@TotalPPMs AS NVARCHAR) + ' PPM plans...';
        END
        
        FETCH NEXT FROM ppm_cursor INTO @PpmPlanId, @AssetId, @AssetCode, @AssetName, @FrequencyType;
    END
    
    CLOSE ppm_cursor;
    DEALLOCATE ppm_cursor;
    
    PRINT '';
    PRINT '========================================';
    PRINT 'JOB PLAN SEEDING COMPLETE!';
    PRINT '========================================';
    PRINT '';
    PRINT 'Summary:';
    PRINT '  PPM Plans Processed: ' + CAST(@ProcessedPPMs AS NVARCHAR);
    PRINT '  Job Plans Created: ' + CAST(@TotalJobPlansCreated AS NVARCHAR);
    PRINT '  Total Steps Created: ' + CAST(@TotalStepsCreated AS NVARCHAR);
    PRINT '';
    
END TRY
BEGIN CATCH
    IF CURSOR_STATUS('global', 'ppm_cursor') >= 0
    BEGIN
        CLOSE ppm_cursor;
        DEALLOCATE ppm_cursor;
    END
    
    PRINT '';
    PRINT 'ERROR: ' + ERROR_MESSAGE();
    PRINT 'Line: ' + CAST(ERROR_LINE() AS NVARCHAR);
END CATCH

-- Verification Report
PRINT 'Verification Report:';
PRINT '-------------------';
PRINT '';

-- Job Plans by Frequency
PRINT 'Job Plans by Frequency:';
SELECT 
    p.FrequencyType,
    COUNT(DISTINCT jp.JobPlanId) AS JobPlanCount,
    AVG(CAST(StepCounts.StepCount AS FLOAT)) AS AvgStepsPerPlan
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
PRINT 'Assets with Complete Job Plan Coverage:';
SELECT COUNT(DISTINCT a.Id) AS AssetsWithAllJobPlans
FROM [dbo].[Assets] a
INNER JOIN [dbo].[PpmPlans] p ON a.Id = p.AssetId
INNER JOIN [dbo].[JobPlans] jp ON p.Id = jp.PpmPlanId
WHERE p.IsActive = 1
GROUP BY a.Id
HAVING COUNT(DISTINCT p.FrequencyType) = 4;

PRINT '';
PRINT 'Sample Job Plans with Step Counts:';
SELECT TOP 10
    a.AssetCode,
    p.FrequencyType,
    jp.Name AS JobPlanName,
    COUNT(jps.StepId) AS StepCount
FROM [dbo].[JobPlans] jp
INNER JOIN [dbo].[PpmPlans] p ON jp.PpmPlanId = p.Id
INNER JOIN [dbo].[Assets] a ON p.AssetId = a.Id
LEFT JOIN [dbo].[JobPlanSteps] jps ON jp.JobPlanId = jps.JobPlanId
WHERE p.IsActive = 1
GROUP BY a.AssetCode, p.FrequencyType, jp.Name, jp.JobPlanId
ORDER BY a.AssetCode, 
    CASE p.FrequencyType
        WHEN '1M' THEN 1
        WHEN '3M' THEN 2
        WHEN '6M' THEN 3
        WHEN '12M' THEN 4
    END;

PRINT '';
PRINT 'Job Plans ready for presentation!';
PRINT '';
GO

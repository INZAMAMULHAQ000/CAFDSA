-- ========================================
-- SEED 10 ASSETS WITH PPM & JOB PLANS
-- Creates PPM Plans and Job Plans for 10 assets
-- All 4 frequencies (1M, 3M, 6M, 12M)
-- ========================================

USE CafmDb;
GO

PRINT '========================================';
PRINT 'SEEDING 10 ASSETS WITH PPM & JOB PLANS';
PRINT '========================================';
PRINT '';

-- Clean up existing PPM and Job Plans for these 10 assets
PRINT 'Cleaning up existing data...';

DECLARE @AssetIds TABLE (AssetId INT);

-- Get first 10 assets
INSERT INTO @AssetIds (AssetId)
SELECT TOP 10 Id 
FROM Assets 
WHERE AssetCode IS NOT NULL 
ORDER BY AssetCode;

-- Delete existing PPM plans for these assets
DELETE FROM PpmPlans WHERE AssetId IN (SELECT AssetId FROM @AssetIds);
PRINT 'Deleted existing PPM plans';

-- Delete existing Job Plans for these assets
DELETE FROM JobPlans WHERE AssetId IN (SELECT AssetId FROM @AssetIds);
PRINT 'Deleted existing Job Plans';

PRINT '';
PRINT '========================================';
PRINT 'CREATING PPM PLANS';
PRINT '========================================';

-- Create PPM Plans for each asset (all 4 frequencies)
DECLARE @AssetId INT;
DECLARE @AssetCode NVARCHAR(100);
DECLARE @AssetName NVARCHAR(255);
DECLARE @LocationId INT;
DECLARE @BuildingId INT;
DECLARE @FloorId INT;
DECLARE @RoomId INT;

DECLARE asset_cursor CURSOR FOR
SELECT a.Id, a.AssetCode, a.AssetName, a.LocationId, a.BuildingId, a.FloorId, a.RoomId
FROM Assets a
WHERE a.Id IN (SELECT AssetId FROM @AssetIds)
ORDER BY a.AssetCode;

OPEN asset_cursor;
FETCH NEXT FROM asset_cursor INTO @AssetId, @AssetCode, @AssetName, @LocationId, @BuildingId, @FloorId, @RoomId;

DECLARE @Counter INT = 1;

WHILE @@FETCH_STATUS = 0
BEGIN
    PRINT 'Asset ' + CAST(@Counter AS NVARCHAR) + ': ' + @AssetCode + ' - ' + @AssetName;
    
    -- 1M Frequency
    INSERT INTO PpmPlans (
        AssetId, LocationId, BuildingId, FloorId, RoomId,
        FrequencyType, StartDate, NextRunDate, IsActive,
        CreatedAt, UpdatedAt
    )
    VALUES (
        @AssetId, @LocationId, @BuildingId, @FloorId, @RoomId,
        '1M', 
        DATEADD(DAY, (@Counter * 2), '2026-05-01'),  -- Stagger start dates
        DATEADD(DAY, (@Counter * 2), '2026-05-01'),
        1,
        GETDATE(), GETDATE()
    );
    PRINT '  - Created 1M PPM Plan';
    
    -- 3M Frequency
    INSERT INTO PpmPlans (
        AssetId, LocationId, BuildingId, FloorId, RoomId,
        FrequencyType, StartDate, NextRunDate, IsActive,
        CreatedAt, UpdatedAt
    )
    VALUES (
        @AssetId, @LocationId, @BuildingId, @FloorId, @RoomId,
        '3M', 
        DATEADD(DAY, (@Counter * 3), '2026-06-01'),
        DATEADD(DAY, (@Counter * 3), '2026-06-01'),
        1,
        GETDATE(), GETDATE()
    );
    PRINT '  - Created 3M PPM Plan';
    
    -- 6M Frequency
    INSERT INTO PpmPlans (
        AssetId, LocationId, BuildingId, FloorId, RoomId,
        FrequencyType, StartDate, NextRunDate, IsActive,
        CreatedAt, UpdatedAt
    )
    VALUES (
        @AssetId, @LocationId, @BuildingId, @FloorId, @RoomId,
        '6M', 
        DATEADD(DAY, (@Counter * 4), '2026-07-01'),
        DATEADD(DAY, (@Counter * 4), '2026-07-01'),
        1,
        GETDATE(), GETDATE()
    );
    PRINT '  - Created 6M PPM Plan';
    
    -- 12M Frequency
    INSERT INTO PpmPlans (
        AssetId, LocationId, BuildingId, FloorId, RoomId,
        FrequencyType, StartDate, NextRunDate, IsActive,
        CreatedAt, UpdatedAt
    )
    VALUES (
        @AssetId, @LocationId, @BuildingId, @FloorId, @RoomId,
        '12M', 
        DATEADD(DAY, (@Counter * 5), '2026-08-01'),
        DATEADD(DAY, (@Counter * 5), '2026-08-01'),
        1,
        GETDATE(), GETDATE()
    );
    PRINT '  - Created 12M PPM Plan';
    
    SET @Counter = @Counter + 1;
    FETCH NEXT FROM asset_cursor INTO @AssetId, @AssetCode, @AssetName, @LocationId, @BuildingId, @FloorId, @RoomId;
END

CLOSE asset_cursor;
DEALLOCATE asset_cursor;

PRINT '';
PRINT '========================================';
PRINT 'CREATING JOB PLANS';
PRINT '========================================';

-- Create Job Plans for each asset (all 4 frequencies)
DECLARE jobplan_cursor CURSOR FOR
SELECT a.Id, a.AssetCode, a.AssetName
FROM Assets a
WHERE a.Id IN (SELECT AssetId FROM @AssetIds)
ORDER BY a.AssetCode;

OPEN jobplan_cursor;
FETCH NEXT FROM jobplan_cursor INTO @AssetId, @AssetCode, @AssetName;

SET @Counter = 1;

WHILE @@FETCH_STATUS = 0
BEGIN
    PRINT 'Asset ' + CAST(@Counter AS NVARCHAR) + ': ' + @AssetCode + ' - ' + @AssetName;
    
    DECLARE @JobPlanId INT;
    
    -- 1M Job Plan
    INSERT INTO JobPlans (AssetId, Name, Frequency, CreatedAt)
    VALUES (@AssetId, 'Monthly Maintenance - ' + @AssetCode, '1M', GETDATE());
    SET @JobPlanId = SCOPE_IDENTITY();
    
    -- Add steps for 1M
    INSERT INTO JobPlanSteps (JobPlanId, StepNumber, Description)
    VALUES 
        (@JobPlanId, 1, 'Visual inspection of asset condition'),
        (@JobPlanId, 2, 'Check for unusual sounds or vibrations'),
        (@JobPlanId, 3, 'Clean external surfaces'),
        (@JobPlanId, 4, 'Document findings and recommendations');
    
    PRINT '  - Created 1M Job Plan with 4 steps';
    
    -- 3M Job Plan
    INSERT INTO JobPlans (AssetId, Name, Frequency, CreatedAt)
    VALUES (@AssetId, 'Quarterly Maintenance - ' + @AssetCode, '3M', GETDATE());
    SET @JobPlanId = SCOPE_IDENTITY();
    
    -- Add steps for 3M
    INSERT INTO JobPlanSteps (JobPlanId, StepNumber, Description)
    VALUES 
        (@JobPlanId, 1, 'Comprehensive visual inspection'),
        (@JobPlanId, 2, 'Check all connections and fasteners'),
        (@JobPlanId, 3, 'Lubricate moving parts'),
        (@JobPlanId, 4, 'Test operational functionality'),
        (@JobPlanId, 5, 'Document and report findings');
    
    PRINT '  - Created 3M Job Plan with 5 steps';
    
    -- 6M Job Plan
    INSERT INTO JobPlans (AssetId, Name, Frequency, CreatedAt)
    VALUES (@AssetId, 'Semi-Annual Maintenance - ' + @AssetCode, '6M', GETDATE());
    SET @JobPlanId = SCOPE_IDENTITY();
    
    -- Add steps for 6M
    INSERT INTO JobPlanSteps (JobPlanId, StepNumber, Description)
    VALUES 
        (@JobPlanId, 1, 'Detailed inspection of all components'),
        (@JobPlanId, 2, 'Check electrical connections and wiring'),
        (@JobPlanId, 3, 'Clean and lubricate all moving parts'),
        (@JobPlanId, 4, 'Test safety features and alarms'),
        (@JobPlanId, 5, 'Calibrate sensors and controls'),
        (@JobPlanId, 6, 'Complete maintenance report');
    
    PRINT '  - Created 6M Job Plan with 6 steps';
    
    -- 12M Job Plan
    INSERT INTO JobPlans (AssetId, Name, Frequency, CreatedAt)
    VALUES (@AssetId, 'Annual Maintenance - ' + @AssetCode, '12M', GETDATE());
    SET @JobPlanId = SCOPE_IDENTITY();
    
    -- Add steps for 12M
    INSERT INTO JobPlanSteps (JobPlanId, StepNumber, Description)
    VALUES 
        (@JobPlanId, 1, 'Complete system inspection and assessment'),
        (@JobPlanId, 2, 'Check and test all electrical systems'),
        (@JobPlanId, 3, 'Inspect and replace worn components'),
        (@JobPlanId, 4, 'Deep clean all accessible areas'),
        (@JobPlanId, 5, 'Perform full operational testing'),
        (@JobPlanId, 6, 'Update asset documentation'),
        (@JobPlanId, 7, 'Prepare annual maintenance report');
    
    PRINT '  - Created 12M Job Plan with 7 steps';
    
    SET @Counter = @Counter + 1;
    FETCH NEXT FROM jobplan_cursor INTO @AssetId, @AssetCode, @AssetName;
END

CLOSE jobplan_cursor;
DEALLOCATE jobplan_cursor;

PRINT '';
PRINT '========================================';
PRINT 'SUMMARY';
PRINT '========================================';

SELECT 
    'PPM Plans Created' AS [Type],
    COUNT(*) AS [Count]
FROM PpmPlans
WHERE AssetId IN (SELECT AssetId FROM @AssetIds)

UNION ALL

SELECT 
    'Job Plans Created' AS [Type],
    COUNT(*) AS [Count]
FROM JobPlans
WHERE AssetId IN (SELECT AssetId FROM @AssetIds)

UNION ALL

SELECT 
    'Job Plan Steps Created' AS [Type],
    COUNT(*) AS [Count]
FROM JobPlanSteps jps
INNER JOIN JobPlans jp ON jps.JobPlanId = jp.JobPlanId
WHERE jp.AssetId IN (SELECT AssetId FROM @AssetIds);

PRINT '';
PRINT 'Verification - Assets with all 4 frequencies:';

SELECT 
    a.AssetCode,
    a.AssetName,
    COUNT(DISTINCT pp.FrequencyType) AS PPM_Frequencies,
    COUNT(DISTINCT jp.Frequency) AS JobPlan_Frequencies
FROM Assets a
LEFT JOIN PpmPlans pp ON a.Id = pp.AssetId
LEFT JOIN JobPlans jp ON a.Id = jp.AssetId
WHERE a.Id IN (SELECT AssetId FROM @AssetIds)
GROUP BY a.AssetCode, a.AssetName
ORDER BY a.AssetCode;

PRINT '';
PRINT '========================================';
PRINT 'SEEDING COMPLETE!';
PRINT '========================================';
PRINT '';
PRINT 'Next Steps:';
PRINT '1. Run GENERATE_PPM_EXCEL.bat to create PPM bulk files';
PRINT '2. Run GENERATE_JOBPLANS_EXCEL.bat to create Job Plan files';
PRINT '';

GO

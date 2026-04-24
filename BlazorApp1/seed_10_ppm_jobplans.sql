USE CafmDb;
GO

SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO

PRINT 'Step 1: Getting first 10 assets...';

-- Get first 10 assets into a temp table
SELECT TOP 10 Id, AssetCode, AssetName, RoomId
INTO #Top10Assets
FROM Assets
WHERE AssetCode IS NOT NULL
ORDER BY AssetCode;

PRINT 'Found assets:';
SELECT Id, AssetCode, AssetName FROM #Top10Assets;

-- =============================================
-- CLEAN existing PPM and Job Plans for these 10
-- =============================================
PRINT 'Cleaning existing data for these 10 assets...';

DELETE FROM JobPlanSteps
WHERE JobPlanId IN (
    SELECT JobPlanId FROM JobPlans WHERE AssetId IN (SELECT Id FROM #Top10Assets)
);

DELETE FROM JobPlans WHERE AssetId IN (SELECT Id FROM #Top10Assets);

DELETE FROM PpmPlans WHERE AssetId IN (SELECT Id FROM #Top10Assets);

PRINT 'Cleaned.';

-- =============================================
-- INSERT PPM PLANS (4 per asset)
-- PpmPlans columns: Id, Title, Description, LocationId, AssetId, FrequencyType,
--   FrequencyInterval, DayOfWeek, DayOfMonth, StartDate, EndDate, LastRunDate,
--   NextRunDate, BuildingId, FloorId, RoomId, IsActive
-- =============================================
PRINT 'Creating PPM Plans...';

INSERT INTO PpmPlans (Title, AssetId, RoomId, FrequencyType, FrequencyInterval, StartDate, NextRunDate, IsActive)
SELECT
    freq.FrequencyType + ' PPM - ' + a.AssetCode,
    a.Id,
    a.RoomId,
    freq.FrequencyType,
    freq.FrequencyInterval,
    DATEADD(DAY, ROW_NUMBER() OVER (PARTITION BY freq.FrequencyType ORDER BY a.AssetCode) * 2, '2026-05-01'),
    DATEADD(DAY, ROW_NUMBER() OVER (PARTITION BY freq.FrequencyType ORDER BY a.AssetCode) * 2, '2026-05-01'),
    1
FROM #Top10Assets a
CROSS JOIN (
    VALUES ('1M', 1), ('3M', 3), ('6M', 6), ('12M', 12)
) AS freq(FrequencyType, FrequencyInterval);

PRINT 'PPM Plans created: ' + CAST(@@ROWCOUNT AS NVARCHAR);

-- =============================================
-- INSERT JOB PLANS (4 per asset)
-- JobPlans columns: JobPlanId, Name, CreatedAt, AssetId, Frequency
-- =============================================
PRINT 'Creating Job Plans...';

INSERT INTO JobPlans (Name, AssetId, Frequency, CreatedAt)
SELECT
    freq.Frequency + ' Job Plan - ' + a.AssetCode,
    a.Id,
    freq.Frequency,
    GETDATE()
FROM #Top10Assets a
CROSS JOIN (VALUES ('1M'), ('3M'), ('6M'), ('12M')) AS freq(Frequency);

PRINT 'Job Plans created: ' + CAST(@@ROWCOUNT AS NVARCHAR);

-- =============================================
-- INSERT JOB PLAN STEPS
-- JobPlanSteps columns: StepId, JobPlanId, StepNumber, Description
-- =============================================
PRINT 'Creating Job Plan Steps...';

-- 1M: 4 steps
INSERT INTO JobPlanSteps (JobPlanId, StepNumber, Description)
SELECT jp.JobPlanId, s.StepNumber, s.Description
FROM JobPlans jp
INNER JOIN #Top10Assets a ON jp.AssetId = a.Id
CROSS JOIN (
    VALUES
        (1, 'Visual inspection of asset condition'),
        (2, 'Check for unusual sounds or vibrations'),
        (3, 'Clean external surfaces'),
        (4, 'Document findings and sign off')
) AS s(StepNumber, Description)
WHERE jp.Frequency = '1M';

-- 3M: 5 steps
INSERT INTO JobPlanSteps (JobPlanId, StepNumber, Description)
SELECT jp.JobPlanId, s.StepNumber, s.Description
FROM JobPlans jp
INNER JOIN #Top10Assets a ON jp.AssetId = a.Id
CROSS JOIN (
    VALUES
        (1, 'Comprehensive visual inspection'),
        (2, 'Check all connections and fasteners'),
        (3, 'Lubricate moving parts'),
        (4, 'Test operational functionality'),
        (5, 'Document and report findings')
) AS s(StepNumber, Description)
WHERE jp.Frequency = '3M';

-- 6M: 6 steps
INSERT INTO JobPlanSteps (JobPlanId, StepNumber, Description)
SELECT jp.JobPlanId, s.StepNumber, s.Description
FROM JobPlans jp
INNER JOIN #Top10Assets a ON jp.AssetId = a.Id
CROSS JOIN (
    VALUES
        (1, 'Detailed inspection of all components'),
        (2, 'Check electrical connections and wiring'),
        (3, 'Clean and lubricate all moving parts'),
        (4, 'Test safety features and alarms'),
        (5, 'Calibrate sensors and controls'),
        (6, 'Complete maintenance report')
) AS s(StepNumber, Description)
WHERE jp.Frequency = '6M';

-- 12M: 7 steps
INSERT INTO JobPlanSteps (JobPlanId, StepNumber, Description)
SELECT jp.JobPlanId, s.StepNumber, s.Description
FROM JobPlans jp
INNER JOIN #Top10Assets a ON jp.AssetId = a.Id
CROSS JOIN (
    VALUES
        (1, 'Complete system inspection and assessment'),
        (2, 'Check and test all electrical systems'),
        (3, 'Inspect and replace worn components'),
        (4, 'Deep clean all accessible areas'),
        (5, 'Perform full operational testing'),
        (6, 'Update asset documentation'),
        (7, 'Prepare annual maintenance report')
) AS s(StepNumber, Description)
WHERE jp.Frequency = '12M';

PRINT 'Job Plan Steps created.';

-- =============================================
-- SUMMARY
-- =============================================
PRINT '';
PRINT '=== SUMMARY ===';

SELECT 'PPM Plans' AS [Type], COUNT(*) AS [Count]
FROM PpmPlans WHERE AssetId IN (SELECT Id FROM #Top10Assets)
UNION ALL
SELECT 'Job Plans', COUNT(*)
FROM JobPlans WHERE AssetId IN (SELECT Id FROM #Top10Assets)
UNION ALL
SELECT 'Job Plan Steps', COUNT(*)
FROM JobPlanSteps
WHERE JobPlanId IN (SELECT jp.JobPlanId FROM JobPlans jp INNER JOIN #Top10Assets a ON jp.AssetId = a.Id);

DROP TABLE #Top10Assets;

PRINT 'SEEDING COMPLETE!';
GO

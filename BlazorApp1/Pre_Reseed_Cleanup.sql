-- =====================================================
-- PRE-RESEED CLEANUP SCRIPT
-- Cleans related tables that reference location hierarchy
-- Run this BEFORE the main reseed script if you have existing data
-- =====================================================

BEGIN TRANSACTION;

PRINT '========================================';
PRINT 'PRE-RESEED CLEANUP';
PRINT '========================================';
PRINT '';

-- =====================================================
-- STEP 1: Check for existing references
-- =====================================================
PRINT 'STEP 1: Checking for existing references...';
PRINT '';

DECLARE @WorkOrderCount INT;
DECLARE @JobPlanCount INT;
DECLARE @PpmCount INT;

SELECT @WorkOrderCount = COUNT(*) FROM [dbo].[WorkOrders] 
WHERE FloorId IS NOT NULL OR RoomId IS NOT NULL OR AssetId IS NOT NULL;

SELECT @JobPlanCount = COUNT(*) FROM [dbo].[JobPlans] 
WHERE AssetId IS NOT NULL;

SELECT @PpmCount = COUNT(*) FROM [dbo].[PpmWorkOrders] 
WHERE AssetId IS NOT NULL;

PRINT 'Work Orders with location references: ' + CAST(@WorkOrderCount AS VARCHAR(10));
PRINT 'Job Plans with asset references: ' + CAST(@JobPlanCount AS VARCHAR(10));
PRINT 'PPM Work Orders with asset references: ' + CAST(@PpmCount AS VARCHAR(10));
PRINT '';

-- =====================================================
-- STEP 2: Backup existing data (optional)
-- =====================================================
PRINT 'STEP 2: Creating backup tables...';

-- Backup WorkOrders with location data
IF OBJECT_ID('dbo.WorkOrders_Backup_BeforeReseed', 'U') IS NOT NULL
    DROP TABLE [dbo].[WorkOrders_Backup_BeforeReseed];

SELECT * 
INTO [dbo].[WorkOrders_Backup_BeforeReseed]
FROM [dbo].[WorkOrders]
WHERE FloorId IS NOT NULL OR RoomId IS NOT NULL OR AssetId IS NOT NULL;

PRINT 'Backed up ' + CAST(@@ROWCOUNT AS VARCHAR(10)) + ' WorkOrders to WorkOrders_Backup_BeforeReseed';

-- Backup JobPlans with asset data
IF OBJECT_ID('dbo.JobPlans_Backup_BeforeReseed', 'U') IS NOT NULL
    DROP TABLE [dbo].[JobPlans_Backup_BeforeReseed];

SELECT * 
INTO [dbo].[JobPlans_Backup_BeforeReseed]
FROM [dbo].[JobPlans]
WHERE AssetId IS NOT NULL;

PRINT 'Backed up ' + CAST(@@ROWCOUNT AS VARCHAR(10)) + ' JobPlans to JobPlans_Backup_BeforeReseed';

-- Backup PpmWorkOrders with asset data
IF OBJECT_ID('dbo.PpmWorkOrders_Backup_BeforeReseed', 'U') IS NOT NULL
    DROP TABLE [dbo].[PpmWorkOrders_Backup_BeforeReseed];

SELECT * 
INTO [dbo].[PpmWorkOrders_Backup_BeforeReseed]
FROM [dbo].[PpmWorkOrders]
WHERE AssetId IS NOT NULL;

PRINT 'Backed up ' + CAST(@@ROWCOUNT AS VARCHAR(10)) + ' PpmWorkOrders to PpmWorkOrders_Backup_BeforeReseed';
PRINT '';

-- =====================================================
-- STEP 3: Clean location references
-- =====================================================
PRINT 'STEP 3: Cleaning location references...';

-- Option A: NULL out the references (preserves work orders)
UPDATE [dbo].[WorkOrders]
SET FloorId = NULL, RoomId = NULL, AssetId = NULL
WHERE FloorId IS NOT NULL OR RoomId IS NOT NULL OR AssetId IS NOT NULL;

PRINT 'Cleared location references from ' + CAST(@@ROWCOUNT AS VARCHAR(10)) + ' WorkOrders';

-- Option B: Delete work orders with location references (uncomment if you want to delete)
-- DELETE FROM [dbo].[WorkOrders]
-- WHERE FloorId IS NOT NULL OR RoomId IS NOT NULL OR AssetId IS NOT NULL;
-- PRINT 'Deleted ' + CAST(@@ROWCOUNT AS VARCHAR(10)) + ' WorkOrders with location references';

-- Clean JobPlans
DELETE FROM [dbo].[JobPlanSteps]
WHERE JobPlanId IN (SELECT Id FROM [dbo].[JobPlans] WHERE AssetId IS NOT NULL);

PRINT 'Deleted JobPlanSteps for JobPlans with asset references';

DELETE FROM [dbo].[JobPlans]
WHERE AssetId IS NOT NULL;

PRINT 'Deleted ' + CAST(@@ROWCOUNT AS VARCHAR(10)) + ' JobPlans with asset references';

-- Clean PpmWorkOrders
DELETE FROM [dbo].[PpmWorkOrders]
WHERE AssetId IS NOT NULL;

PRINT 'Deleted ' + CAST(@@ROWCOUNT AS VARCHAR(10)) + ' PpmWorkOrders with asset references';

PRINT '';

-- =====================================================
-- STEP 4: Verification
-- =====================================================
PRINT '========================================';
PRINT 'CLEANUP VERIFICATION';
PRINT '========================================';

SELECT @WorkOrderCount = COUNT(*) FROM [dbo].[WorkOrders] 
WHERE FloorId IS NOT NULL OR RoomId IS NOT NULL OR AssetId IS NOT NULL;

SELECT @JobPlanCount = COUNT(*) FROM [dbo].[JobPlans] 
WHERE AssetId IS NOT NULL;

SELECT @PpmCount = COUNT(*) FROM [dbo].[PpmWorkOrders] 
WHERE AssetId IS NOT NULL;

PRINT 'Remaining Work Orders with location references: ' + CAST(@WorkOrderCount AS VARCHAR(10)) + ' (Should be 0)';
PRINT 'Remaining Job Plans with asset references: ' + CAST(@JobPlanCount AS VARCHAR(10)) + ' (Should be 0)';
PRINT 'Remaining PPM Work Orders with asset references: ' + CAST(@PpmCount AS VARCHAR(10)) + ' (Should be 0)';
PRINT '';

IF @WorkOrderCount = 0 AND @JobPlanCount = 0 AND @PpmCount = 0
BEGIN
    PRINT '✓ SUCCESS: All location references cleaned';
    PRINT '✓ You can now run the Reseed_Location_Hierarchy.sql script';
END
ELSE
BEGIN
    PRINT '✗ WARNING: Some references still exist';
    PRINT '✗ Please review and clean manually before reseeding';
END

COMMIT TRANSACTION;

PRINT '';
PRINT '========================================';
PRINT 'PRE-RESEED CLEANUP COMPLETED';
PRINT '========================================';
PRINT '';
PRINT 'Backup tables created:';
PRINT '  - WorkOrders_Backup_BeforeReseed';
PRINT '  - JobPlans_Backup_BeforeReseed';
PRINT '  - PpmWorkOrders_Backup_BeforeReseed';
PRINT '';
PRINT 'Next step: Run Reseed_Location_Hierarchy.sql';
PRINT '';

GO

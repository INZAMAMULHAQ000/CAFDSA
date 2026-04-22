-- ====================================================
-- CLEAN ALL DATA FOR PRESENTATION
-- Comprehensive cleanup of job plans and PPM plans
-- ====================================================

SET NOCOUNT ON;

PRINT '========================================';
PRINT 'CLEANING DATA FOR PRESENTATION';
PRINT '========================================';
PRINT '';

-- Show current counts
PRINT 'Current Data Counts:';
SELECT 
    'Work Order Steps' AS TableName,
    COUNT(*) AS RecordCount
FROM [dbo].[WorkOrderSteps]
UNION ALL
SELECT 
    'Job Plan Steps' AS TableName,
    COUNT(*) AS RecordCount
FROM [dbo].[JobPlanSteps]
UNION ALL
SELECT 
    'Job Plans' AS TableName,
    COUNT(*) AS RecordCount
FROM [dbo].[JobPlans]
UNION ALL
SELECT 
    'PPM Plans' AS TableName,
    COUNT(*) AS RecordCount
FROM [dbo].[PpmPlans]
UNION ALL
SELECT 
    'Assets' AS TableName,
    COUNT(*) AS RecordCount
FROM [dbo].[Assets];

PRINT '';
PRINT 'Cleaning tables...';

-- Clean in correct order (respecting foreign keys)
BEGIN TRY
    BEGIN TRANSACTION;
    
    -- 1. Work Order Steps (depends on WorkOrders)
    DELETE FROM [dbo].[WorkOrderSteps];
    PRINT '✓ Work Order Steps cleared';
    
    -- 2. Job Plan Steps (depends on JobPlans)
    DELETE FROM [dbo].[JobPlanSteps];
    PRINT '✓ Job Plan Steps cleared';
    
    -- 3. Job Plans (depends on PpmPlans)
    DELETE FROM [dbo].[JobPlans];
    PRINT '✓ Job Plans cleared';
    
    -- 4. PPM Plans (main table)
    DELETE FROM [dbo].[PpmPlans];
    PRINT '✓ PPM Plans cleared';
    
    COMMIT TRANSACTION;
    PRINT '';
    PRINT 'All data cleaned successfully!';
    
END TRY
BEGIN CATCH
    ROLLBACK TRANSACTION;
    PRINT '';
    PRINT 'ERROR: ' + ERROR_MESSAGE();
    PRINT 'Cleanup failed. Please check foreign key constraints.';
END CATCH

PRINT '';
PRINT '========================================';
PRINT 'CLEANUP COMPLETE!';
PRINT '========================================';
PRINT '';

-- Verify cleanup
PRINT 'Verification (all should be 0):';
SELECT 
    'Work Order Steps' AS TableName,
    COUNT(*) AS RecordCount
FROM [dbo].[WorkOrderSteps]
UNION ALL
SELECT 
    'Job Plan Steps' AS TableName,
    COUNT(*) AS RecordCount
FROM [dbo].[JobPlanSteps]
UNION ALL
SELECT 
    'Job Plans' AS TableName,
    COUNT(*) AS RecordCount
FROM [dbo].[JobPlans]
UNION ALL
SELECT 
    'PPM Plans' AS TableName,
    COUNT(*) AS RecordCount
FROM [dbo].[PpmPlans];

PRINT '';
PRINT 'Assets remain intact:';
SELECT COUNT(*) AS TotalAssets FROM [dbo].[Assets];

PRINT '';
GO

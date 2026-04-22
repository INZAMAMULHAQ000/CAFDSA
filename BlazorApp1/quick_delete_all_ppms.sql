-- ====================================================
-- QUICK DELETE ALL PPM PLANS AND RELATED DATA
-- Use this for fast cleanup instead of UI bulk delete
-- ====================================================

SET NOCOUNT ON;

PRINT '========================================';
PRINT 'DELETING ALL PPM PLANS AND RELATED DATA';
PRINT '========================================';
PRINT '';

-- Show current counts
PRINT 'Current Data Counts:';
SELECT 
    'WorkOrderSteps' AS TableName,
    COUNT(*) AS RecordCount
FROM [dbo].[WorkOrderSteps]
UNION ALL
SELECT 
    'JobPlanSteps' AS TableName,
    COUNT(*) AS RecordCount
FROM [dbo].[JobPlanSteps]
UNION ALL
SELECT 
    'JobPlans' AS TableName,
    COUNT(*) AS RecordCount
FROM [dbo].[JobPlans]
UNION ALL
SELECT 
    'PpmPlans' AS TableName,
    COUNT(*) AS RecordCount
FROM [dbo].[PpmPlans];

PRINT '';
PRINT 'Deleting data...';
PRINT '';

BEGIN TRY
    BEGIN TRANSACTION;
    
    -- Delete in correct order (respecting foreign keys)
    
    -- 1. Work Order Steps
    DELETE FROM [dbo].[WorkOrderSteps];
    PRINT '✓ Work Order Steps deleted';
    
    -- 2. Job Plan Steps
    DELETE FROM [dbo].[JobPlanSteps];
    PRINT '✓ Job Plan Steps deleted';
    
    -- 3. Job Plans
    DELETE FROM [dbo].[JobPlans];
    PRINT '✓ Job Plans deleted';
    
    -- 4. PPM Plans
    DELETE FROM [dbo].[PpmPlans];
    PRINT '✓ PPM Plans deleted';
    
    COMMIT TRANSACTION;
    
    PRINT '';
    PRINT '========================================';
    PRINT 'DELETION COMPLETE!';
    PRINT '========================================';
    
END TRY
BEGIN CATCH
    ROLLBACK TRANSACTION;
    PRINT '';
    PRINT 'ERROR: ' + ERROR_MESSAGE();
    PRINT 'Deletion failed. Transaction rolled back.';
END CATCH

PRINT '';
PRINT 'Verification (all should be 0):';
SELECT 
    'WorkOrderSteps' AS TableName,
    COUNT(*) AS RecordCount
FROM [dbo].[WorkOrderSteps]
UNION ALL
SELECT 
    'JobPlanSteps' AS TableName,
    COUNT(*) AS RecordCount
FROM [dbo].[JobPlanSteps]
UNION ALL
SELECT 
    'JobPlans' AS TableName,
    COUNT(*) AS RecordCount
FROM [dbo].[JobPlans]
UNION ALL
SELECT 
    'PpmPlans' AS TableName,
    COUNT(*) AS RecordCount
FROM [dbo].[PpmPlans];

PRINT '';
PRINT 'System is clean and ready for fresh data!';
PRINT '';
GO

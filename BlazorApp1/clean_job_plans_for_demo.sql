-- ====================================================
-- CLEAN JOB PLANS FOR DEMO/PRESENTATION
-- Run this before your presentation to start fresh
-- Safe to run multiple times during demo
-- ====================================================

PRINT '========================================';
PRINT 'CLEANING JOB PLANS FOR DEMO';
PRINT '========================================';
PRINT '';

-- Step 1: Show current counts
PRINT 'Current Data:';
SELECT 
    'Job Plans' AS TableName,
    COUNT(*) AS RecordCount
FROM [dbo].[JobPlans]
UNION ALL
SELECT 
    'Job Plan Steps' AS TableName,
    COUNT(*) AS RecordCount
FROM [dbo].[JobPlanSteps]
UNION ALL
SELECT 
    'Work Order Steps' AS TableName,
    COUNT(*) AS RecordCount
FROM [dbo].[WorkOrderSteps];

PRINT '';
PRINT 'Cleaning data...';

-- Step 2: Delete all work order steps
DELETE FROM [dbo].[WorkOrderSteps];
PRINT 'Work Order Steps cleared.';

-- Step 3: Delete all job plan steps
DELETE FROM [dbo].[JobPlanSteps];
PRINT 'Job Plan Steps cleared.';

-- Step 4: Delete all job plans
DELETE FROM [dbo].[JobPlans];
PRINT 'Job Plans cleared.';

PRINT '';
PRINT '========================================';
PRINT 'CLEANUP COMPLETE!';
PRINT '========================================';
PRINT '';
PRINT 'Verification:';

-- Step 5: Verify all tables are empty
SELECT 
    'Job Plans' AS TableName,
    COUNT(*) AS RecordCount
FROM [dbo].[JobPlans]
UNION ALL
SELECT 
    'Job Plan Steps' AS TableName,
    COUNT(*) AS RecordCount
FROM [dbo].[JobPlanSteps]
UNION ALL
SELECT 
    'Work Order Steps' AS TableName,
    COUNT(*) AS RecordCount
FROM [dbo].[WorkOrderSteps];

PRINT '';
PRINT 'System is ready for fresh upload!';
PRINT '';

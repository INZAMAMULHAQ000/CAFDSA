-- ====================================================
-- TEST: Manually Attach Job Plan to Existing Work Order
-- This simulates what the "Load Job Plan" button does
-- ====================================================

-- Work Order: WO-000165 (Id: 6064)
-- Asset: SITE01-B07-01-R02-AST1
-- Expected: Should find job plan and attach steps

DECLARE @WorkOrderId INT = 6064;
DECLARE @AssetId INT;
DECLARE @AssetCode NVARCHAR(100);
DECLARE @Frequency NVARCHAR(10);
DECLARE @JobPlanId INT;

-- Step 1: Get work order details
SELECT 
    @AssetId = AssetId,
    @AssetCode = AssetCode
FROM WorkOrders
WHERE Id = @WorkOrderId;

PRINT 'Work Order ID: ' + CAST(@WorkOrderId AS NVARCHAR);
PRINT 'Asset ID: ' + CAST(@AssetId AS NVARCHAR);
PRINT 'Asset Code: ' + @AssetCode;

-- Step 2: Determine frequency from PPM plan
SELECT TOP 1 @Frequency = FrequencyType
FROM PpmPlans
WHERE AssetId = @AssetId AND IsActive = 1;

PRINT 'Frequency: ' + ISNULL(@Frequency, 'NOT FOUND');

-- Step 3: Find matching job plan
SELECT @JobPlanId = JobPlanId
FROM JobPlans
WHERE AssetId = @AssetId AND UPPER(LTRIM(RTRIM(Frequency))) = UPPER(LTRIM(RTRIM(@Frequency)));

PRINT 'Job Plan ID: ' + ISNULL(CAST(@JobPlanId AS NVARCHAR), 'NOT FOUND');

-- Step 4: Check if job plan has steps
IF @JobPlanId IS NOT NULL
BEGIN
    PRINT '';
    PRINT 'Job Plan Steps:';
    SELECT 
        StepId,
        StepNumber,
        Description
    FROM JobPlanSteps
    WHERE JobPlanId = @JobPlanId
    ORDER BY StepNumber;
    
    -- Step 5: Clear existing work order steps (if any)
    DELETE FROM WorkOrderSteps WHERE WorkOrderId = @WorkOrderId;
    PRINT '';
    PRINT 'Cleared existing work order steps.';
    
    -- Step 6: Copy job plan steps to work order
    INSERT INTO WorkOrderSteps (WorkOrderId, StepNumber, Description, Status)
    SELECT 
        @WorkOrderId,
        StepNumber,
        Description,
        'Pending'
    FROM JobPlanSteps
    WHERE JobPlanId = @JobPlanId
    ORDER BY StepNumber;
    
    PRINT 'Copied ' + CAST(@@ROWCOUNT AS NVARCHAR) + ' steps to work order.';
    
    -- Step 7: Verify work order steps
    PRINT '';
    PRINT 'Work Order Steps (After Attach):';
    SELECT 
        Id,
        StepNumber,
        Description,
        Status
    FROM WorkOrderSteps
    WHERE WorkOrderId = @WorkOrderId
    ORDER BY StepNumber;
END
ELSE
BEGIN
    PRINT 'ERROR: Job plan not found for Asset ' + @AssetCode + ' with frequency ' + ISNULL(@Frequency, 'NULL');
END

GO

-- Verify the result
PRINT '';
PRINT '===========================================';
PRINT 'VERIFICATION: Work Order Step Count';
PRINT '===========================================';

SELECT 
    wo.Id,
    wo.TaskNumber,
    wo.AssetCode,
    wo.ServType,
    COUNT(wos.Id) AS StepCount
FROM WorkOrders wo
LEFT JOIN WorkOrderSteps wos ON wo.Id = wos.WorkOrderId
WHERE wo.Id = 6064
GROUP BY wo.Id, wo.TaskNumber, wo.AssetCode, wo.ServType;

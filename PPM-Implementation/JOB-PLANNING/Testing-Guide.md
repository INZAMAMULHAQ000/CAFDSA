# Job Plan Implementation - Testing Guide

## Overview
This guide explains how to test the job plan functionality that automatically attaches maintenance steps to PPM work orders.

## What Was Implemented

### 1. Database Schema
- **JobPlans Table**: Stores job plans linked to assets and frequencies (1M, 3M, 6M, 12M)
- **JobPlanSteps Table**: Stores individual maintenance steps for each job plan
- **WorkOrderSteps Table**: Stores maintenance steps copied to work orders at creation time

### 2. Backend Services
- **JobPlanningService**: Handles job plan upload and management
- **PpmWorkOrderService**: 
  - Automatically attaches job plans during work order generation
  - New method `AttachJobPlanToWorkOrderAsync()` to retroactively attach job plans to existing work orders

### 3. Frontend Features
- **PPMs Page**: Upload job plans via Excel (Asset Code, Frequency, Step Number, Step Description)
- **TaskDetail Page**: 
  - "Maintenance Steps" tab displays job plan steps
  - "Load Job Plan" button to fetch steps for existing work orders without steps
  - "Refresh Steps" button to reload steps

## Test Data Seeded

### Summary
- **82 Assets** in the database
- **328 Job Plans** created (82 assets × 4 frequencies)
- **1,394 Job Plan Steps** created

### Frequency Distribution
| Frequency | Job Plans | Total Steps |
|-----------|-----------|-------------|
| 1M        | 82        | 246 (3 steps each) |
| 3M        | 82        | 328 (4 steps each) |
| 6M        | 82        | 410 (5 steps each) |
| 12M       | 82        | 410 (5 steps each) |

### Sample Asset: SITE01-B07-01-R02-AST1
This asset has all 4 frequency job plans:
- **1M**: 3 steps
- **3M**: 4 steps
- **6M**: 5 steps
- **12M**: 5 steps

## Testing Scenarios

### Scenario 1: New PPM Work Order Generation
**Expected Behavior**: Job plan steps are automatically attached during work order creation.

**Steps**:
1. Navigate to PPMs page
2. Select one or more PPM plans
3. Click "Generate Work Orders"
4. Configure generation settings (date range, SLA times)
5. Generate work orders
6. Open any generated work order
7. Click "Maintenance Steps" tab
8. **Expected**: Steps should be displayed automatically

### Scenario 2: Existing Work Order Without Steps
**Expected Behavior**: User can manually load job plan steps using the "Load Job Plan" button.

**Steps**:
1. Navigate to Help Desk or Work Orders list
2. Open work order WO-000165 or WO-000166 (these were created before job plans existed)
3. Click "Maintenance Steps" tab
4. **Expected**: "No steps found" message with "Load Job Plan Steps" button
5. Click "Load Job Plan Steps" button
6. **Expected**: Steps are loaded and displayed
7. Refresh the page
8. **Expected**: Steps persist and are still displayed

### Scenario 3: Job Plan Upload
**Expected Behavior**: Job plans can be uploaded via Excel and stored in the database.

**Steps**:
1. Navigate to PPMs page
2. Click "Upload Job Plan" button
3. Select an Excel file with format:
   ```
   Asset Code | Frequency | Step Number | Step Description
   ASSET-001  | 1M        | 1           | Task 1
   ASSET-001  | 1M        | 2           | Task 2
   ```
4. **Expected**: Success message showing number of job plans imported
5. Verify in database:
   ```sql
   SELECT * FROM JobPlans WHERE AssetId = (SELECT Id FROM Assets WHERE AssetCode = 'ASSET-001')
   SELECT * FROM JobPlanSteps WHERE JobPlanId = [JobPlanId from above]
   ```

### Scenario 4: Step Status Tracking
**Expected Behavior**: Maintenance steps can be marked as "Done" or "Pending".

**Steps**:
1. Open a work order with maintenance steps
2. Click "Maintenance Steps" tab
3. Check/uncheck the checkbox next to each step
4. **Expected**: Step status changes between "Pending" and "Done"
5. **Expected**: Completed steps show with strikethrough text
6. Refresh the page
7. **Expected**: Step status persists

### Scenario 5: Frequency Matching
**Expected Behavior**: Job plan steps match the work order frequency.

**Steps**:
1. Create PPM plans with different frequencies (1M, 3M, 6M, 12M)
2. Generate work orders for each frequency
3. Open work orders and check "Maintenance Steps" tab
4. **Expected**: 
   - 1M work orders show 3 steps
   - 3M work orders show 4 steps
   - 6M work orders show 5 steps
   - 12M work orders show 5 steps

## Verification Queries

### Check Job Plans for an Asset
```sql
SELECT 
    jp.JobPlanId,
    jp.Name,
    a.AssetCode,
    jp.Frequency,
    COUNT(jps.StepId) AS StepCount
FROM JobPlans jp
INNER JOIN Assets a ON jp.AssetId = a.Id
LEFT JOIN JobPlanSteps jps ON jp.JobPlanId = jps.JobPlanId
WHERE a.AssetCode = 'SITE01-B07-01-R02-AST1'
GROUP BY jp.JobPlanId, jp.Name, a.AssetCode, jp.Frequency
ORDER BY jp.Frequency;
```

### Check Work Order Steps
```sql
SELECT 
    wo.Id,
    wo.TaskNumber,
    wo.AssetCode,
    wo.ServType,
    COUNT(wos.Id) AS StepCount
FROM WorkOrders wo
LEFT JOIN WorkOrderSteps wos ON wo.Id = wos.WorkOrderId
WHERE wo.AssetCode = 'SITE01-B07-01-R02-AST1' AND wo.ServType = 'PPM'
GROUP BY wo.Id, wo.TaskNumber, wo.AssetCode, wo.ServType
ORDER BY wo.Id DESC;
```

### View Steps for a Work Order
```sql
SELECT 
    wos.Id,
    wos.StepNumber,
    wos.Description,
    wos.Status
FROM WorkOrderSteps wos
WHERE wos.WorkOrderId = 6065
ORDER BY wos.StepNumber;
```

## Known Issues and Limitations

### Issue 1: Existing Work Orders
- Work orders created before job plans were uploaded have no steps
- **Solution**: Use the "Load Job Plan" button on the Maintenance Steps tab

### Issue 2: Frequency Detection
- The system tries to determine frequency from the PPM plan or work order description
- If frequency cannot be determined, job plan cannot be attached
- **Solution**: Ensure PPM plans have FrequencyType set correctly

### Issue 3: Multiple Job Plans
- Each asset can have only ONE job plan per frequency
- Uploading duplicate asset+frequency combinations will fail
- **Solution**: Delete existing job plan before uploading a new one

## Troubleshooting

### Steps Not Showing
1. Check if job plan exists for the asset and frequency:
   ```sql
   SELECT * FROM JobPlans WHERE AssetId = [AssetId] AND Frequency = '[Frequency]'
   ```
2. Check if work order has steps:
   ```sql
   SELECT * FROM WorkOrderSteps WHERE WorkOrderId = [WorkOrderId]
   ```
3. Try clicking "Load Job Plan" button
4. Check browser console for errors

### Job Plan Upload Fails
1. Verify Excel format matches expected structure
2. Check that asset codes exist in the database
3. Ensure step numbers are sequential (1, 2, 3...)
4. Check for duplicate asset+frequency combinations

### Steps Not Persisting
1. Check database connection
2. Verify user has write permissions
3. Check browser console for errors
4. Try refreshing the page

## Success Criteria

✅ Job plans can be uploaded via Excel
✅ Job plans are stored in the database with correct asset and frequency
✅ New PPM work orders automatically get job plan steps
✅ Existing work orders can load job plan steps via button
✅ Step status can be toggled between Pending and Done
✅ Steps persist after page refresh
✅ All 82 assets have job plans for all 4 frequencies
✅ Total of 1,394 job plan steps seeded successfully

## Next Steps

1. Test the application with the seeded data
2. Generate new PPM work orders and verify steps are attached
3. Test the "Load Job Plan" button on existing work orders
4. Verify step status tracking works correctly
5. Test job plan upload with custom Excel files
6. Document any issues or edge cases discovered during testing

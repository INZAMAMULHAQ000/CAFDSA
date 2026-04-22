SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO

-- ====================================================
-- PHASE 1: SAFE TEST (V3)
-- ====================================================

BEGIN TRANSACTION;

BEGIN TRY
    -- 1. Insert a PPM (if none exists)
    DECLARE @PpmId INT;
    
    IF NOT EXISTS (SELECT 1 FROM dbo.PpmPlans)
    BEGIN
        DECLARE @AssetId INT = (SELECT TOP 1 Id FROM dbo.Assets);
        IF @AssetId IS NULL SET @AssetId = 1;

        INSERT INTO dbo.PpmPlans (Title, FrequencyType, FrequencyInterval, StartDate, NextRunDate, IsActive, AssetId)
        VALUES ('Test PPM Plan', '1M', 1, GETDATE(), GETDATE(), 1, @AssetId);
        SET @PpmId = SCOPE_IDENTITY();
    END
    ELSE
    BEGIN
        SELECT TOP 1 @PpmId = Id FROM dbo.PpmPlans;
    END

    PRINT 'Testing with PpmPlanId: ' + CAST(@PpmId AS VARCHAR);

    -- 2. Attach a JobPlan
    INSERT INTO dbo.JobPlans (PpmPlanId, Name)
    VALUES (@PpmId, 'Maintenance Job Plan');
    DECLARE @JobPlanId INT = SCOPE_IDENTITY();
    PRINT 'JobPlan created with ID: ' + CAST(@JobPlanId AS VARCHAR);

    -- 3. Insert multiple steps under JobPlan
    INSERT INTO dbo.JobPlanSteps (JobPlanId, StepNumber, Description) VALUES (@JobPlanId, 1, 'Check oil levels');
    INSERT INTO dbo.JobPlanSteps (JobPlanId, StepNumber, Description) VALUES (@JobPlanId, 2, 'Clean filters');
    INSERT INTO dbo.JobPlanSteps (JobPlanId, StepNumber, Description) VALUES (@JobPlanId, 3, 'Tighten bolts');
    PRINT 'JobPlanSteps created.';

    -- 4. Test duplicate StepNumber (should fail)
    PRINT 'Testing duplicate StepNumber constraint...';
    BEGIN TRY
        INSERT INTO dbo.JobPlanSteps (JobPlanId, StepNumber, Description) VALUES (@JobPlanId, 1, 'Duplicate step');
        PRINT 'FAIL: Duplicate StepNumber allowed!';
    END TRY
    BEGIN CATCH
        PRINT 'SUCCESS: Duplicate StepNumber blocked: ' + ERROR_MESSAGE();
    END CATCH

    -- 5. Test One JobPlan per PPM (should fail)
    PRINT 'Testing unique JobPlan per PPM...';
    BEGIN TRY
        INSERT INTO dbo.JobPlans (PpmPlanId, Name) VALUES (@PpmId, 'Duplicate Job Plan');
        PRINT 'FAIL: Multiple JobPlans allowed per PPM!';
    END TRY
    BEGIN CATCH
        PRINT 'SUCCESS: Duplicate JobPlan blocked: ' + ERROR_MESSAGE();
    END CATCH

    -- 6. Insert WorkOrderSteps manually
    DECLARE @WoId INT;
    IF NOT EXISTS (SELECT 1 FROM dbo.WorkOrders)
    BEGIN
        INSERT INTO dbo.WorkOrders (
            TaskNumber, TaskId, LoggedBy, ReportedDate, Reporter, Email, PhoneNo, 
            TaskType, Description, Status, HistoryStatus, Category, Problem, 
            Priority, LevelOfCompletion, Discipline, Department, AssetCode, 
            AssetName, FaultCode, CostCentre, Compliance, ServType, CostCode, 
            Source, UserDefined, Item, ReqId, Supplier, Appointment, 
            ClaimStatus, ContStatus, EstTime, LockStatus, NoStaff, SchedStatus, 
            IsResponseBreached, IsResolutionBreached, SLAStatus, 
            IsResponseWarningSent, IsResolutionWarningSent, ServiceType, 
            AffectedPersonEmail, AffectedPersonName, AffectedPersonPhone, 
            ReportedByEmail, ReportedByName, ReportedByPhone
        )
        VALUES (
            'TE-001', 'TEST-001', 'System', GETDATE(), '', '', '',
            'Maintenance', 'Test description', 'New', 'New', '', '',
            'Medium', 'New Work Order', '', '', '',
            '', '', '', '', '', '',
            '', '', '', '', '', 'Not Required',
            'Not Required', 'Sent to Contractor', '00:00', 'Not Applied', 1, 'Never Schedule',
            0, 0, 'Within SLA',
            0, 0, 'CM',
            '', '', '',
            '', '', ''
        );
        SET @WoId = SCOPE_IDENTITY();
    END
    ELSE
    BEGIN
        SELECT TOP 1 @WoId = Id FROM dbo.WorkOrders;
    END

    INSERT INTO dbo.WorkOrderSteps (WorkOrderId, StepNumber, Description)
    VALUES (@WoId, 1, 'Inspect asset condition');
    PRINT 'WorkOrderStep created for WorkOrderId: ' + CAST(@WoId AS VARCHAR);

    -- 7. Test Cascade Delete
    PRINT 'Testing Cascade Delete...';
    DELETE FROM dbo.PpmPlans WHERE Id = @PpmId;
    
    IF NOT EXISTS (SELECT 1 FROM dbo.JobPlans WHERE JobPlanId = @JobPlanId)
        PRINT 'SUCCESS: JobPlan cascaded deleted.';
    ELSE
        PRINT 'FAIL: JobPlan still exists after PPM deletion!';

    IF @JobPlanId IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.JobPlanSteps WHERE JobPlanId = @JobPlanId)
        PRINT 'SUCCESS: JobPlanSteps cascaded deleted.';
    else if @JobPlanId IS NOT NULL
        PRINT 'FAIL: JobPlanSteps still exist after JobPlan deletion!';

    -- Rollback everything to keep DB clean
    ROLLBACK TRANSACTION;
    PRINT 'Safe Test Completed and Transactions Rolled Back.';

END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    PRINT 'ERROR IN TEST: ' + ERROR_MESSAGE();
END CATCH
GO

-- ====================================================
-- PHASE 1: JOB PLANNING SCHEMA
-- ====================================================

-- 1. CREATE JobPlans TABLE
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'JobPlans' AND schema_id = SCHEMA_ID('dbo'))
BEGIN
    CREATE TABLE dbo.JobPlans (
        JobPlanId INT IDENTITY(1,1) PRIMARY KEY,
        PpmPlanId INT NOT NULL,
        Name NVARCHAR(200) NULL,
        CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),

        CONSTRAINT FK_JobPlans_PpmPlans
            FOREIGN KEY (PpmPlanId)
            REFERENCES dbo.PpmPlans(Id)
            ON DELETE CASCADE
    );

    -- Ensure ONE JobPlan per PPM
    ALTER TABLE dbo.JobPlans
    ADD CONSTRAINT UQ_JobPlans_PpmPlan UNIQUE (PpmPlanId);
    
    PRINT 'Table dbo.JobPlans created.';
END
ELSE
BEGIN
    PRINT 'Table dbo.JobPlans already exists.';
END

-- 2. CREATE JobPlanSteps TABLE
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'JobPlanSteps' AND schema_id = SCHEMA_ID('dbo'))
BEGIN
    CREATE TABLE dbo.JobPlanSteps (
        StepId INT IDENTITY(1,1) PRIMARY KEY,
        JobPlanId INT NOT NULL,
        StepNumber INT NOT NULL,
        Description NVARCHAR(MAX) NOT NULL,

        CONSTRAINT FK_JobPlanSteps_JobPlans
            FOREIGN KEY (JobPlanId)
            REFERENCES dbo.JobPlans(JobPlanId)
            ON DELETE CASCADE
    );

    -- Prevent duplicate step numbers per JobPlan
    ALTER TABLE dbo.JobPlanSteps
    ADD CONSTRAINT UQ_JobPlanSteps UNIQUE (JobPlanId, StepNumber);

    PRINT 'Table dbo.JobPlanSteps created.';
END
ELSE
BEGIN
    PRINT 'Table dbo.JobPlanSteps already exists.';
END

-- 3. CREATE WorkOrderSteps TABLE
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'WorkOrderSteps' AND schema_id = SCHEMA_ID('dbo'))
BEGIN
    CREATE TABLE dbo.WorkOrderSteps (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        WorkOrderId INT NOT NULL,
        StepNumber INT NOT NULL,
        Description NVARCHAR(MAX) NOT NULL,
        Status NVARCHAR(50) NOT NULL DEFAULT 'Pending',

        CONSTRAINT FK_WorkOrderSteps_WorkOrders
            FOREIGN KEY (WorkOrderId)
            REFERENCES dbo.WorkOrders(Id)
            ON DELETE CASCADE
    );
    
    PRINT 'Table dbo.WorkOrderSteps created.';
END
ELSE
BEGIN
    PRINT 'Table dbo.WorkOrderSteps already exists.';
END

-- 4. INDEXING (PERFORMANCE)
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_JobPlans_PpmPlanId')
    CREATE INDEX IX_JobPlans_PpmPlanId ON dbo.JobPlans(PpmPlanId);

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_JobPlanSteps_JobPlanId')
    CREATE INDEX IX_JobPlanSteps_JobPlanId ON dbo.JobPlanSteps(JobPlanId);

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_WorkOrderSteps_WorkOrderId')
    CREATE INDEX IX_WorkOrderSteps_WorkOrderId ON dbo.WorkOrderSteps(WorkOrderId);

PRINT 'Indexes created.';
GO

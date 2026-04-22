OBJECTIVE:
Create Job Plan and Work Order Steps tables with proper constraints and relationships.

====================================================
STEP 1 — CREATE JobPlans TABLE
====================================================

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

----------------------------------------------------
IMPORTANT:
Ensure ONE JobPlan per PPM
----------------------------------------------------

ALTER TABLE dbo.JobPlans
ADD CONSTRAINT UQ_JobPlans_PpmPlan UNIQUE (PpmPlanId);

====================================================
STEP 2 — CREATE JobPlanSteps TABLE
====================================================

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

----------------------------------------------------
OPTIONAL (RECOMMENDED):
Prevent duplicate step numbers per JobPlan
----------------------------------------------------

ALTER TABLE dbo.JobPlanSteps
ADD CONSTRAINT UQ_JobPlanSteps UNIQUE (JobPlanId, StepNumber);

====================================================
STEP 3 — CREATE WorkOrderSteps TABLE
====================================================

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

====================================================
STEP 4 — INDEXING (PERFORMANCE)
====================================================

CREATE INDEX IX_JobPlans_PpmPlanId ON dbo.JobPlans(PpmPlanId);
CREATE INDEX IX_JobPlanSteps_JobPlanId ON dbo.JobPlanSteps(JobPlanId);
CREATE INDEX IX_WorkOrderSteps_WorkOrderId ON dbo.WorkOrderSteps(WorkOrderId);

====================================================
STEP 5 — SAFE TEST
====================================================

Verify:

1. Insert a PPM → attach a JobPlan
2. Insert multiple steps under JobPlan
3. Insert WorkOrderSteps manually

Ensure:
- FK works
- Cascade delete works
- No duplicate StepNumber per JobPlan

====================================================
EXPECTED RESULT
====================================================

✔ Each PPM can have exactly ONE JobPlan  
✔ Each JobPlan can have MANY steps  
✔ Each WorkOrder can have MANY steps  
✔ Deleting PPM removes JobPlan + Steps safely  

====================================================
DO NOT
====================================================

❌ Do NOT modify existing PPM logic yet  
❌ Do NOT touch WO engine yet  
❌ Do NOT integrate Excel yet  
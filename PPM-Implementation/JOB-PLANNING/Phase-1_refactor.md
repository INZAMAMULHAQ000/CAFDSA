OBJECTIVE:
Refactor JobPlans table to be Asset-based instead of PPM-based.

====================================================
STEP 1 — ADD NEW COLUMNS
====================================================

ALTER TABLE dbo.JobPlans
ADD AssetId INT NULL,
    Frequency NVARCHAR(10) NULL;

----------------------------------------------------
Add FK to Assets
----------------------------------------------------

ALTER TABLE dbo.JobPlans
ADD CONSTRAINT FK_JobPlans_Assets
FOREIGN KEY (AssetId)
REFERENCES dbo.Assets(Id)
ON DELETE CASCADE;

====================================================
STEP 2 — DATA MIGRATION (IF DATA EXISTS)
====================================================

-- Only if you already have JobPlans linked to PPM

UPDATE JP
SET 
    JP.AssetId = P.AssetId,
    JP.Frequency = P.Frequency
FROM dbo.JobPlans JP
INNER JOIN dbo.PpmPlans P
    ON JP.PpmPlanId = P.Id;

----------------------------------------------------
Verify:
----------------------------------------------------

SELECT * FROM dbo.JobPlans
WHERE AssetId IS NULL OR Frequency IS NULL;

-- Must return 0 rows before proceeding

====================================================
STEP 3 — MAKE NEW COLUMNS NOT NULL
====================================================

ALTER TABLE dbo.JobPlans
ALTER COLUMN AssetId INT NOT NULL;

ALTER TABLE dbo.JobPlans
ALTER COLUMN Frequency NVARCHAR(10) NOT NULL;

====================================================
STEP 4 — ADD NEW UNIQUE CONSTRAINT
====================================================

ALTER TABLE dbo.JobPlans
ADD CONSTRAINT UQ_JobPlans_Asset_Frequency
UNIQUE (AssetId, Frequency);

====================================================
STEP 5 — DROP OLD UNIQUE CONSTRAINT
====================================================

ALTER TABLE dbo.JobPlans
DROP CONSTRAINT UQ_JobPlans_PpmPlan;

====================================================
STEP 6 — DROP PPM DEPENDENCY
====================================================

ALTER TABLE dbo.JobPlans
DROP CONSTRAINT FK_JobPlans_PpmPlans;

ALTER TABLE dbo.JobPlans
DROP COLUMN PpmPlanId;

====================================================
STEP 7 — INDEXING (UPDATED)
====================================================

CREATE INDEX IX_JobPlans_AssetId_Frequency
ON dbo.JobPlans(AssetId, Frequency);

====================================================
STEP 8 — FINAL VALIDATION
====================================================

Test:

1. Insert JobPlan for:
   AssetId = 1, Frequency = '3M' → ✅

2. Insert duplicate:
   AssetId = 1, Frequency = '3M' → ❌ must fail

3. Insert:
   AssetId = 1, Frequency = '6M' → ✅

====================================================
EXPECTED RESULT
====================================================

✔ JobPlan is now independent of PPM  
✔ Each Asset can have max 4 JobPlans (1M,3M,6M,12M)  
✔ Clean FK with Assets  
✔ No dependency on PPM  

====================================================
DO NOT
====================================================

❌ Do NOT touch JobPlanSteps  
❌ Do NOT touch WorkOrderSteps  
❌ Do NOT modify PPM table  
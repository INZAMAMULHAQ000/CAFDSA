-- ====================================================
-- PHASE 1 REFACTOR: JOB PLANS TO ASSET-BASED
-- ====================================================

-- STEP 1 — ADD NEW COLUMNS
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('dbo.JobPlans') AND name = 'AssetId')
BEGIN
    ALTER TABLE dbo.JobPlans ADD AssetId INT NULL;
END
GO

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('dbo.JobPlans') AND name = 'Frequency')
BEGIN
    ALTER TABLE dbo.JobPlans ADD Frequency NVARCHAR(10) NULL;
END
GO

-- Add FK to Assets
-- Changed to NO ACTION to avoid multiple cascade path errors
IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_JobPlans_Assets')
BEGIN
    ALTER TABLE dbo.JobPlans
    ADD CONSTRAINT FK_JobPlans_Assets
    FOREIGN KEY (AssetId)
    REFERENCES dbo.Assets(Id);
END
GO

-- STEP 2 — DATA MIGRATION
UPDATE JP
SET 
    JP.AssetId = P.AssetId,
    JP.Frequency = P.FrequencyType
FROM dbo.JobPlans JP
INNER JOIN dbo.PpmPlans P
    ON JP.PpmPlanId = P.Id
WHERE JP.AssetId IS NULL;
GO

-- STEP 3 — MAKE NEW COLUMNS NOT NULL
ALTER TABLE dbo.JobPlans
ALTER COLUMN AssetId INT NOT NULL;

ALTER TABLE dbo.JobPlans
ALTER COLUMN Frequency NVARCHAR(10) NOT NULL;
GO

-- STEP 4 — ADD NEW UNIQUE CONSTRAINT
IF NOT EXISTS (SELECT * FROM sys.key_constraints WHERE name = 'UQ_JobPlans_Asset_Frequency')
BEGIN
    ALTER TABLE dbo.JobPlans
    ADD CONSTRAINT UQ_JobPlans_Asset_Frequency
    UNIQUE (AssetId, Frequency);
END
GO

-- STEP 5 — DROP OLD UNIQUE CONSTRAINT
IF EXISTS (SELECT * FROM sys.key_constraints WHERE name = 'UQ_JobPlans_PpmPlan')
BEGIN
    ALTER TABLE dbo.JobPlans
    DROP CONSTRAINT UQ_JobPlans_PpmPlan;
END
GO

-- STEP 6 — DROP PPM DEPENDENCY
IF EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_JobPlans_PpmPlans')
BEGIN
    ALTER TABLE dbo.JobPlans
    DROP CONSTRAINT FK_JobPlans_PpmPlans;
END
GO

-- DROP INDEX BEFORE DROPPING COLUMN
IF EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_JobPlans_PpmPlanId' AND object_id = OBJECT_ID('dbo.JobPlans'))
BEGIN
    DROP INDEX IX_JobPlans_PpmPlanId ON dbo.JobPlans;
END
GO

IF EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('dbo.JobPlans') AND name = 'PpmPlanId')
BEGIN
    ALTER TABLE dbo.JobPlans
    DROP COLUMN PpmPlanId;
END
GO

-- STEP 7 — INDEXING (UPDATED)
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_JobPlans_AssetId_Frequency' AND object_id = OBJECT_ID('dbo.JobPlans'))
BEGIN
    CREATE INDEX IX_JobPlans_AssetId_Frequency
    ON dbo.JobPlans(AssetId, Frequency);
END
GO

PRINT 'Refactor Step 1 Complete: JobPlans are now Asset-based.';

-- ═══════════════════════════════════════════════════════════════
-- PHASE 1: DATABASE SCHEMA CHANGES (FIXED VERSION)
-- Multi-Frequency PPM System
-- ═══════════════════════════════════════════════════════════════

-- ───────────────────────────────────────────────────────────────
-- STEP 0: CHECK CURRENT SCHEMA
-- ───────────────────────────────────────────────────────────────

-- Check FrequencyType column type
SELECT 
    COLUMN_NAME, 
    DATA_TYPE, 
    CHARACTER_MAXIMUM_LENGTH 
FROM INFORMATION_SCHEMA.COLUMNS 
WHERE TABLE_NAME = 'PpmPlans' 
  AND COLUMN_NAME = 'FrequencyType';

-- Check current data
SELECT DISTINCT FrequencyType, LEN(FrequencyType) AS Length
FROM dbo.PpmPlans;

-- ───────────────────────────────────────────────────────────────
-- STEP 1: ALTER FrequencyType COLUMN TO FIXED LENGTH
-- ───────────────────────────────────────────────────────────────

-- Change from NVARCHAR(MAX) to NVARCHAR(10)
-- This is required because NVARCHAR(MAX) cannot be used in unique constraints
ALTER TABLE dbo.PpmPlans
ALTER COLUMN FrequencyType NVARCHAR(10) NOT NULL;

-- Verify the change
SELECT 
    COLUMN_NAME, 
    DATA_TYPE, 
    CHARACTER_MAXIMUM_LENGTH 
FROM INFORMATION_SCHEMA.COLUMNS 
WHERE TABLE_NAME = 'PpmPlans' 
  AND COLUMN_NAME = 'FrequencyType';

-- ───────────────────────────────────────────────────────────────
-- STEP 2: CHECK FOR EXISTING UNIQUE CONSTRAINTS
-- ───────────────────────────────────────────────────────────────

SELECT 
    i.name AS ConstraintName,
    c.name AS ColumnName
FROM sys.indexes i
INNER JOIN sys.index_columns ic ON i.object_id = ic.object_id AND i.index_id = ic.index_id
INNER JOIN sys.columns c ON ic.object_id = c.object_id AND ic.column_id = c.column_id
WHERE i.object_id = OBJECT_ID('dbo.PpmPlans')
  AND i.is_unique = 1
  AND c.name = 'AssetId';

-- ───────────────────────────────────────────────────────────────
-- STEP 3: CHECK FOR DUPLICATE ASSET+FREQUENCY COMBINATIONS
-- ───────────────────────────────────────────────────────────────

SELECT 
    AssetId,
    FrequencyType,
    COUNT(*) AS DuplicateCount
FROM dbo.PpmPlans
GROUP BY AssetId, FrequencyType
HAVING COUNT(*) > 1;

-- If duplicates exist, you need to clean them before proceeding!

-- ───────────────────────────────────────────────────────────────
-- STEP 4: ADD COMPOSITE UNIQUE CONSTRAINT
-- ───────────────────────────────────────────────────────────────

-- This ensures:
-- ✓ One asset can have multiple PPM plans
-- ✓ But only ONE plan per frequency type
-- ✓ Prevents duplicate 1M plans for same asset

ALTER TABLE dbo.PpmPlans
ADD CONSTRAINT UQ_PpmPlans_Asset_Frequency 
UNIQUE (AssetId, FrequencyType);

-- ───────────────────────────────────────────────────────────────
-- STEP 5: ADD PERFORMANCE INDEXES
-- ───────────────────────────────────────────────────────────────

-- Index for filtering by frequency (used in year matrix filter)
CREATE NONCLUSTERED INDEX IX_PpmPlans_FrequencyType 
ON dbo.PpmPlans(FrequencyType) 
INCLUDE (IsActive, NextRunDate)
WHERE IsActive = 1;

-- Composite index for asset + frequency lookups
CREATE NONCLUSTERED INDEX IX_PpmPlans_Asset_Frequency 
ON dbo.PpmPlans(AssetId, FrequencyType) 
INCLUDE (IsActive, NextRunDate, StartDate, LastRunDate);

-- ───────────────────────────────────────────────────────────────
-- STEP 6: VERIFICATION QUERIES
-- ───────────────────────────────────────────────────────────────

-- Check constraint was created
SELECT 
    name AS ConstraintName,
    type_desc AS ConstraintType
FROM sys.objects
WHERE parent_object_id = OBJECT_ID('dbo.PpmPlans')
  AND name = 'UQ_PpmPlans_Asset_Frequency';

-- Check indexes were created
SELECT 
    i.name AS IndexName,
    i.type_desc AS IndexType,
    i.is_unique AS IsUnique
FROM sys.indexes i
WHERE i.object_id = OBJECT_ID('dbo.PpmPlans')
  AND i.name IN ('IX_PpmPlans_FrequencyType', 'IX_PpmPlans_Asset_Frequency');

-- ───────────────────────────────────────────────────────────────
-- STEP 7: TEST DATA VALIDATION
-- ───────────────────────────────────────────────────────────────

-- View current PPM distribution by asset
SELECT 
    a.AssetCode,
    a.AssetName,
    COUNT(DISTINCT p.FrequencyType) AS FrequencyCount,
    STRING_AGG(p.FrequencyType, ', ') AS Frequencies
FROM dbo.Assets a
LEFT JOIN dbo.PpmPlans p ON a.Id = p.AssetId
WHERE p.IsActive = 1
GROUP BY a.Id, a.AssetCode, a.AssetName
ORDER BY FrequencyCount DESC;

-- ───────────────────────────────────────────────────────────────
-- STEP 8: TEST THE CONSTRAINT
-- ───────────────────────────────────────────────────────────────

-- This should succeed (different frequencies for same asset)
/*
DECLARE @TestAssetId INT = (SELECT TOP 1 Id FROM dbo.Assets);

INSERT INTO dbo.PpmPlans (Title, AssetId, FrequencyType, FrequencyInterval, StartDate, NextRunDate, IsActive)
VALUES ('Test 1M Plan', @TestAssetId, '1M', 1, GETDATE(), GETDATE(), 1);

INSERT INTO dbo.PpmPlans (Title, AssetId, FrequencyType, FrequencyInterval, StartDate, NextRunDate, IsActive)
VALUES ('Test 3M Plan', @TestAssetId, '3M', 3, GETDATE(), GETDATE(), 1);

-- This should FAIL (duplicate frequency for same asset)
INSERT INTO dbo.PpmPlans (Title, AssetId, FrequencyType, FrequencyInterval, StartDate, NextRunDate, IsActive)
VALUES ('Duplicate 1M Plan', @TestAssetId, '1M', 1, GETDATE(), GETDATE(), 1);

-- Clean up test data
DELETE FROM dbo.PpmPlans WHERE Title LIKE 'Test%Plan';
*/

-- ───────────────────────────────────────────────────────────────
-- STEP 9: ROLLBACK SCRIPT (IF NEEDED)
-- ───────────────────────────────────────────────────────────────

/*
-- To rollback these changes:

-- Drop new constraint
ALTER TABLE dbo.PpmPlans 
DROP CONSTRAINT UQ_PpmPlans_Asset_Frequency;

-- Drop new indexes
DROP INDEX IX_PpmPlans_FrequencyType ON dbo.PpmPlans;
DROP INDEX IX_PpmPlans_Asset_Frequency ON dbo.PpmPlans;

-- Restore FrequencyType to NVARCHAR(MAX) if needed
ALTER TABLE dbo.PpmPlans
ALTER COLUMN FrequencyType NVARCHAR(MAX) NOT NULL;
*/

-- ═══════════════════════════════════════════════════════════════
-- EXPECTED RESULTS
-- ═══════════════════════════════════════════════════════════════

-- ✓ FrequencyType changed to NVARCHAR(10)
-- ✓ Composite unique constraint created
-- ✓ Performance indexes created
-- ✓ Can create multiple PPMs per asset (different frequencies)
-- ✓ Cannot create duplicate PPMs (same asset + frequency)
-- ✓ Queries filtered by frequency are fast

PRINT 'Database schema changes completed successfully!';

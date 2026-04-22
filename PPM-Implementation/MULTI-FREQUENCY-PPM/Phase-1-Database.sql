-- ═══════════════════════════════════════════════════════════════
-- PHASE 1: DATABASE SCHEMA CHANGES
-- Multi-Frequency PPM System
-- ═══════════════════════════════════════════════════════════════

-- ───────────────────────────────────────────────────────────────
-- STEP 1: CHECK FOR EXISTING UNIQUE CONSTRAINTS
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
-- STEP 2: DROP EXISTING UNIQUE CONSTRAINT ON AssetId (IF EXISTS)
-- ───────────────────────────────────────────────────────────────

-- IMPORTANT: Replace [UQ_PpmPlans_AssetId] with actual constraint name from Step 1
-- If no constraint exists, skip this step

-- ALTER TABLE dbo.PpmPlans 
-- DROP CONSTRAINT [UQ_PpmPlans_AssetId];

-- ───────────────────────────────────────────────────────────────
-- STEP 3: ADD COMPOSITE UNIQUE CONSTRAINT
-- ───────────────────────────────────────────────────────────────

-- This ensures:
-- ✓ One asset can have multiple PPM plans
-- ✓ But only ONE plan per frequency type
-- ✓ Prevents duplicate 1M plans for same asset

ALTER TABLE dbo.PpmPlans
ADD CONSTRAINT UQ_PpmPlans_Asset_Frequency 
UNIQUE (AssetId, FrequencyType);

-- ───────────────────────────────────────────────────────────────
-- STEP 4: ADD PERFORMANCE INDEXES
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
-- STEP 5: VERIFICATION QUERIES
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
-- STEP 6: TEST DATA VALIDATION
-- ───────────────────────────────────────────────────────────────

-- Test 1: Check for existing duplicate asset+frequency combinations
SELECT 
    AssetId,
    FrequencyType,
    COUNT(*) AS DuplicateCount
FROM dbo.PpmPlans
GROUP BY AssetId, FrequencyType
HAVING COUNT(*) > 1;

-- If duplicates exist, you need to clean them before applying constraint:
-- Option A: Keep the most recent one
-- Option B: Merge them manually
-- Option C: Delete all but one

-- Test 2: View current PPM distribution by asset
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
-- STEP 7: ROLLBACK SCRIPT (IF NEEDED)
-- ───────────────────────────────────────────────────────────────

/*
-- To rollback these changes:

-- Drop new constraint
ALTER TABLE dbo.PpmPlans 
DROP CONSTRAINT UQ_PpmPlans_Asset_Frequency;

-- Drop new indexes
DROP INDEX IX_PpmPlans_FrequencyType ON dbo.PpmPlans;
DROP INDEX IX_PpmPlans_Asset_Frequency ON dbo.PpmPlans;

-- Restore old constraint (if needed)
-- ALTER TABLE dbo.PpmPlans
-- ADD CONSTRAINT UQ_PpmPlans_AssetId UNIQUE (AssetId);
*/

-- ═══════════════════════════════════════════════════════════════
-- EXPECTED RESULTS
-- ═══════════════════════════════════════════════════════════════

-- ✓ Composite unique constraint created
-- ✓ Performance indexes created
-- ✓ Can create multiple PPMs per asset (different frequencies)
-- ✓ Cannot create duplicate PPMs (same asset + frequency)
-- ✓ Queries filtered by frequency are fast

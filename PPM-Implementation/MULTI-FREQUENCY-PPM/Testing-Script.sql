-- ═══════════════════════════════════════════════════════════════
-- MULTI-FREQUENCY PPM SYSTEM - TESTING SCRIPT
-- ═══════════════════════════════════════════════════════════════

-- This script helps you test the multi-frequency PPM implementation
-- Run each section separately and verify results

-- ───────────────────────────────────────────────────────────────
-- TEST 1: VERIFY CONSTRAINT EXISTS
-- ───────────────────────────────────────────────────────────────

SELECT 
    name AS ConstraintName,
    type_desc AS ConstraintType
FROM sys.objects
WHERE parent_object_id = OBJECT_ID('dbo.PpmPlans')
  AND name = 'UQ_PpmPlans_Asset_Frequency';

-- Expected: One row showing the unique constraint
-- If empty, constraint was not created

-- ───────────────────────────────────────────────────────────────
-- TEST 2: VERIFY INDEXES EXIST
-- ───────────────────────────────────────────────────────────────

SELECT 
    i.name AS IndexName,
    i.type_desc AS IndexType,
    i.is_unique AS IsUnique,
    COL_NAME(ic.object_id, ic.column_id) AS ColumnName
FROM sys.indexes i
INNER JOIN sys.index_columns ic ON i.object_id = ic.object_id AND i.index_id = ic.index_id
WHERE i.object_id = OBJECT_ID('dbo.PpmPlans')
  AND i.name IN ('IX_PpmPlans_FrequencyType', 'IX_PpmPlans_Asset_Frequency')
ORDER BY i.name, ic.key_ordinal;

-- Expected: Multiple rows showing both indexes with their columns

-- ───────────────────────────────────────────────────────────────
-- TEST 3: CHECK CURRENT PPM DISTRIBUTION
-- ───────────────────────────────────────────────────────────────

SELECT 
    a.Code AS AssetCode,
    a.Name AS AssetName,
    COUNT(DISTINCT p.FrequencyType) AS FrequencyCount,
    STRING_AGG(p.FrequencyType, ', ') AS Frequencies,
    COUNT(p.Id) AS TotalPPMs
FROM dbo.Assets a
LEFT JOIN dbo.PpmPlans p ON a.Id = p.AssetId
WHERE p.IsActive = 1
GROUP BY a.Id, a.Code, a.Name
HAVING COUNT(p.Id) > 0
ORDER BY FrequencyCount DESC, a.Code;

-- Expected: List of assets with their PPM frequencies
-- Assets with multiple frequencies will show at top

-- ───────────────────────────────────────────────────────────────
-- TEST 4: FIND ASSETS WITH MULTIPLE FREQUENCIES
-- ───────────────────────────────────────────────────────────────

SELECT 
    a.Code AS AssetCode,
    a.Name AS AssetName,
    COUNT(DISTINCT p.FrequencyType) AS FrequencyCount,
    STRING_AGG(p.FrequencyType, ', ') AS Frequencies
FROM dbo.Assets a
INNER JOIN dbo.PpmPlans p ON a.Id = p.AssetId
WHERE p.IsActive = 1
GROUP BY a.Id, a.Code, a.Name
HAVING COUNT(DISTINCT p.FrequencyType) > 1
ORDER BY FrequencyCount DESC;

-- Expected: Assets that have multiple PPM plans
-- If empty, no assets have multiple frequencies yet

-- ───────────────────────────────────────────────────────────────
-- TEST 5: CREATE TEST DATA (OPTIONAL)
-- ───────────────────────────────────────────────────────────────

-- WARNING: Only run this if you want to create test data
-- Uncomment to use

/*
-- Get a test asset ID
DECLARE @TestAssetId INT = (SELECT TOP 1 Id FROM dbo.Assets ORDER BY Id);

-- Try to create 4 PPM plans for same asset
BEGIN TRANSACTION;

-- 1M Plan
INSERT INTO dbo.PpmPlans (
    Title, AssetId, FrequencyType, FrequencyInterval,
    StartDate, NextRunDate, IsActive
)
VALUES (
    'Test 1M Plan', @TestAssetId, '1M', 1,
    GETDATE(), GETDATE(), 1
);

-- 3M Plan
INSERT INTO dbo.PpmPlans (
    Title, AssetId, FrequencyType, FrequencyInterval,
    StartDate, NextRunDate, IsActive
)
VALUES (
    'Test 3M Plan', @TestAssetId, '3M', 3,
    GETDATE(), GETDATE(), 1
);

-- 6M Plan
INSERT INTO dbo.PpmPlans (
    Title, AssetId, FrequencyType, FrequencyInterval,
    StartDate, NextRunDate, IsActive
)
VALUES (
    'Test 6M Plan', @TestAssetId, '6M', 6,
    GETDATE(), GETDATE(), 1
);

-- 12M Plan
INSERT INTO dbo.PpmPlans (
    Title, AssetId, FrequencyType, FrequencyInterval,
    StartDate, NextRunDate, IsActive
)
VALUES (
    'Test 12M Plan', @TestAssetId, '12M', 12,
    GETDATE(), GETDATE(), 1
);

-- Check if all 4 were created
SELECT 
    Title, 
    FrequencyType,
    StartDate
FROM dbo.PpmPlans
WHERE AssetId = @TestAssetId
ORDER BY FrequencyType;

-- If you see 4 rows, SUCCESS!
-- COMMIT TRANSACTION;

-- If there was an error, rollback
ROLLBACK TRANSACTION;
*/

-- ───────────────────────────────────────────────────────────────
-- TEST 6: TEST DUPLICATE PREVENTION
-- ───────────────────────────────────────────────────────────────

-- This should FAIL with constraint violation
-- Uncomment to test

/*
DECLARE @TestAssetId INT = (SELECT TOP 1 Id FROM dbo.Assets ORDER BY Id);

-- Try to create duplicate 1M plan
INSERT INTO dbo.PpmPlans (
    Title, AssetId, FrequencyType, FrequencyInterval,
    StartDate, NextRunDate, IsActive
)
VALUES (
    'Duplicate 1M Plan', @TestAssetId, '1M', 1,
    GETDATE(), GETDATE(), 1
);

-- Expected: ERROR - Violation of UNIQUE KEY constraint
-- If this succeeds, constraint is not working!
*/

-- ───────────────────────────────────────────────────────────────
-- TEST 7: FREQUENCY DISTRIBUTION REPORT
-- ───────────────────────────────────────────────────────────────

SELECT 
    FrequencyType,
    COUNT(*) AS PlanCount,
    COUNT(DISTINCT AssetId) AS UniqueAssets,
    CAST(COUNT(*) * 100.0 / SUM(COUNT(*)) OVER() AS DECIMAL(5,2)) AS Percentage
FROM dbo.PpmPlans
WHERE IsActive = 1
GROUP BY FrequencyType
ORDER BY 
    CASE FrequencyType
        WHEN '1M' THEN 1
        WHEN '3M' THEN 2
        WHEN '6M' THEN 3
        WHEN '12M' THEN 4
        ELSE 5
    END;

-- Expected: Distribution of PPM plans by frequency
-- Shows how many plans exist for each frequency type

-- ───────────────────────────────────────────────────────────────
-- TEST 8: ASSETS WITH MISSING FREQUENCIES
-- ───────────────────────────────────────────────────────────────

WITH AssetFrequencies AS (
    SELECT 
        a.Id AS AssetId,
        a.Code AS AssetCode,
        a.Name AS AssetName,
        MAX(CASE WHEN p.FrequencyType = '1M' THEN 1 ELSE 0 END) AS Has1M,
        MAX(CASE WHEN p.FrequencyType = '3M' THEN 1 ELSE 0 END) AS Has3M,
        MAX(CASE WHEN p.FrequencyType = '6M' THEN 1 ELSE 0 END) AS Has6M,
        MAX(CASE WHEN p.FrequencyType = '12M' THEN 1 ELSE 0 END) AS Has12M
    FROM dbo.Assets a
    LEFT JOIN dbo.PpmPlans p ON a.Id = p.AssetId AND p.IsActive = 1
    GROUP BY a.Id, a.Code, a.Name
)
SELECT 
    AssetCode,
    AssetName,
    CASE WHEN Has1M = 0 THEN '1M, ' ELSE '' END +
    CASE WHEN Has3M = 0 THEN '3M, ' ELSE '' END +
    CASE WHEN Has6M = 0 THEN '6M, ' ELSE '' END +
    CASE WHEN Has12M = 0 THEN '12M' ELSE '' END AS MissingFrequencies,
    (Has1M + Has3M + Has6M + Has12M) AS ExistingCount,
    (4 - (Has1M + Has3M + Has6M + Has12M)) AS MissingCount
FROM AssetFrequencies
WHERE (Has1M + Has3M + Has6M + Has12M) > 0  -- Has at least one PPM
  AND (Has1M + Has3M + Has6M + Has12M) < 4  -- But not all 4
ORDER BY MissingCount DESC, AssetCode;

-- Expected: Assets that have some PPMs but not all 4 frequencies
-- These are candidates for adding more frequency plans

-- ───────────────────────────────────────────────────────────────
-- TEST 9: PERFORMANCE TEST - FREQUENCY FILTER
-- ───────────────────────────────────────────────────────────────

-- Test query performance with index
SET STATISTICS TIME ON;
SET STATISTICS IO ON;

-- Query 1: Get all 1M plans (should use index)
SELECT 
    p.Id,
    p.Title,
    p.FrequencyType,
    p.NextRunDate,
    a.Code AS AssetCode,
    a.Name AS AssetName
FROM dbo.PpmPlans p
INNER JOIN dbo.Assets a ON p.AssetId = a.Id
WHERE p.IsActive = 1
  AND p.FrequencyType = '1M'
ORDER BY p.NextRunDate;

-- Query 2: Get all plans for specific asset (should use composite index)
DECLARE @TestAssetId INT = (SELECT TOP 1 Id FROM dbo.Assets ORDER BY Id);

SELECT 
    p.Id,
    p.Title,
    p.FrequencyType,
    p.NextRunDate,
    p.LastRunDate
FROM dbo.PpmPlans p
WHERE p.AssetId = @TestAssetId
ORDER BY 
    CASE p.FrequencyType
        WHEN '1M' THEN 1
        WHEN '3M' THEN 2
        WHEN '6M' THEN 3
        WHEN '12M' THEN 4
    END;

SET STATISTICS TIME OFF;
SET STATISTICS IO OFF;

-- Expected: Fast execution times (< 100ms)
-- Check execution plan to verify index usage

-- ───────────────────────────────────────────────────────────────
-- TEST 10: DATA INTEGRITY CHECK
-- ───────────────────────────────────────────────────────────────

-- Check for any data integrity issues

-- 1. PPMs without valid assets
SELECT 
    p.Id AS PpmPlanId,
    p.Title,
    p.AssetId
FROM dbo.PpmPlans p
LEFT JOIN dbo.Assets a ON p.AssetId = a.Id
WHERE a.Id IS NULL;

-- Expected: No rows (all PPMs should have valid assets)

-- 2. PPMs with invalid frequency types
SELECT 
    Id,
    Title,
    FrequencyType
FROM dbo.PpmPlans
WHERE FrequencyType NOT IN ('1M', '3M', '6M', '12M');

-- Expected: No rows (all frequencies should be valid)

-- 3. Duplicate asset+frequency combinations (should be impossible)
SELECT 
    AssetId,
    FrequencyType,
    COUNT(*) AS DuplicateCount
FROM dbo.PpmPlans
GROUP BY AssetId, FrequencyType
HAVING COUNT(*) > 1;

-- Expected: No rows (constraint prevents duplicates)

-- ───────────────────────────────────────────────────────────────
-- TEST 11: CLEANUP TEST DATA (IF NEEDED)
-- ───────────────────────────────────────────────────────────────

-- If you created test data in TEST 5, you can clean it up here
-- Uncomment to use

/*
DELETE FROM dbo.PpmPlans
WHERE Title LIKE 'Test%Plan';

SELECT @@ROWCOUNT AS DeletedRows;
*/

-- ───────────────────────────────────────────────────────────────
-- TEST SUMMARY REPORT
-- ───────────────────────────────────────────────────────────────

SELECT 
    'Total Assets' AS Metric,
    COUNT(*) AS Value
FROM dbo.Assets
UNION ALL
SELECT 
    'Total Active PPM Plans',
    COUNT(*)
FROM dbo.PpmPlans
WHERE IsActive = 1
UNION ALL
SELECT 
    'Assets with PPMs',
    COUNT(DISTINCT AssetId)
FROM dbo.PpmPlans
WHERE IsActive = 1
UNION ALL
SELECT 
    'Assets with Multiple Frequencies',
    COUNT(*)
FROM (
    SELECT AssetId
    FROM dbo.PpmPlans
    WHERE IsActive = 1
    GROUP BY AssetId
    HAVING COUNT(DISTINCT FrequencyType) > 1
) AS MultiFreq
UNION ALL
SELECT 
    'Assets with All 4 Frequencies',
    COUNT(*)
FROM (
    SELECT AssetId
    FROM dbo.PpmPlans
    WHERE IsActive = 1
    GROUP BY AssetId
    HAVING COUNT(DISTINCT FrequencyType) = 4
) AS AllFreq
UNION ALL
SELECT 
    'Average PPMs per Asset',
    CAST(AVG(PpmCount) AS DECIMAL(5,2))
FROM (
    SELECT 
        AssetId,
        COUNT(*) AS PpmCount
    FROM dbo.PpmPlans
    WHERE IsActive = 1
    GROUP BY AssetId
) AS AvgCalc;

-- ═══════════════════════════════════════════════════════════════
-- TEST RESULTS INTERPRETATION
-- ═══════════════════════════════════════════════════════════════

/*
PASS CRITERIA:

✓ TEST 1: Constraint exists
✓ TEST 2: Both indexes exist
✓ TEST 3: Shows PPM distribution
✓ TEST 4: May be empty initially (normal)
✓ TEST 5: All 4 plans created successfully
✓ TEST 6: Duplicate insert FAILS (this is good!)
✓ TEST 7: Shows frequency distribution
✓ TEST 8: Shows opportunities for more PPMs
✓ TEST 9: Fast query times (< 100ms)
✓ TEST 10: No data integrity issues
✓ TEST 11: Cleanup works if needed

FAIL INDICATORS:

✗ TEST 1: No constraint found → Re-run Phase-1-Database.sql
✗ TEST 2: Indexes missing → Re-run index creation
✗ TEST 5: Cannot create 4 plans → Constraint not working
✗ TEST 6: Duplicate succeeds → CRITICAL: Constraint missing!
✗ TEST 9: Slow queries → Indexes not being used
✗ TEST 10: Data integrity issues → Clean up data

*/

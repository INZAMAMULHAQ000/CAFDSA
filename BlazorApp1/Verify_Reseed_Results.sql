-- =====================================================
-- VERIFICATION SCRIPT FOR RESEEDED DATA
-- Run this after Reseed_Location_Hierarchy.sql
-- =====================================================

PRINT '========================================';
PRINT 'LOCATION HIERARCHY VERIFICATION';
PRINT '========================================';
PRINT '';

-- =====================================================
-- 1. RECORD COUNTS
-- =====================================================
PRINT '1. RECORD COUNTS';
PRINT '----------------------------------------';

SELECT 
    'Locations' AS [Table],
    COUNT(*) AS [Count],
    10 AS [Expected],
    CASE WHEN COUNT(*) = 10 THEN '✓ PASS' ELSE '✗ FAIL' END AS [Status]
FROM [dbo].[Locations]

UNION ALL

SELECT 
    'Buildings' AS [Table],
    COUNT(*) AS [Count],
    100 AS [Expected],
    CASE WHEN COUNT(*) = 100 THEN '✓ PASS' ELSE '✗ FAIL' END AS [Status]
FROM [dbo].[Buildings]

UNION ALL

SELECT 
    'Floors' AS [Table],
    COUNT(*) AS [Count],
    1000 AS [Expected],
    CASE WHEN COUNT(*) = 1000 THEN '✓ PASS' ELSE '✗ FAIL' END AS [Status]
FROM [dbo].[floors]

UNION ALL

SELECT 
    'Rooms' AS [Table],
    COUNT(*) AS [Count],
    10000 AS [Expected],
    CASE WHEN COUNT(*) = 10000 THEN '✓ PASS' ELSE '✗ FAIL' END AS [Status]
FROM [dbo].[Rooms]

UNION ALL

SELECT 
    'Assets' AS [Table],
    COUNT(*) AS [Count],
    100000 AS [Expected],
    CASE WHEN COUNT(*) = 100000 THEN '✓ PASS' ELSE '✗ FAIL' END AS [Status]
FROM [dbo].[Assets];

PRINT '';

-- =====================================================
-- 2. CODE FORMAT VERIFICATION
-- =====================================================
PRINT '2. CODE FORMAT VERIFICATION';
PRINT '----------------------------------------';

-- Buildings with B prefix
SELECT 
    'Buildings with B prefix' AS [Check],
    COUNT(*) AS [Count],
    100 AS [Expected],
    CASE WHEN COUNT(*) = 100 THEN '✓ PASS' ELSE '✗ FAIL' END AS [Status]
FROM [dbo].[Buildings]
WHERE BuildingCode LIKE '%-B[0-9][0-9]'

UNION ALL

-- Floors with F prefix
SELECT 
    'Floors with F prefix' AS [Check],
    COUNT(*) AS [Count],
    1000 AS [Expected],
    CASE WHEN COUNT(*) = 1000 THEN '✓ PASS' ELSE '✗ FAIL' END AS [Status]
FROM [dbo].[floors]
WHERE FloorCode LIKE '%-F[0-9][0-9]'

UNION ALL

-- Rooms with R prefix
SELECT 
    'Rooms with R prefix' AS [Check],
    COUNT(*) AS [Count],
    10000 AS [Expected],
    CASE WHEN COUNT(*) = 10000 THEN '✓ PASS' ELSE '✗ FAIL' END AS [Status]
FROM [dbo].[Rooms]
WHERE RoomCode LIKE '%-R[0-9][0-9]'

UNION ALL

-- Assets with type prefix
SELECT 
    'Assets with type prefix' AS [Check],
    COUNT(*) AS [Count],
    100000 AS [Expected],
    CASE WHEN COUNT(*) = 100000 THEN '✓ PASS' ELSE '✗ FAIL' END AS [Status]
FROM [dbo].[Assets]
WHERE AssetCode LIKE '%-HVAC[0-9][0-9]'
   OR AssetCode LIKE '%-ELEC[0-9][0-9]'
   OR AssetCode LIKE '%-PLMB[0-9][0-9]'
   OR AssetCode LIKE '%-CIV[0-9][0-9]'
   OR AssetCode LIKE '%-MEP[0-9][0-9]'
   OR AssetCode LIKE '%-ICT[0-9][0-9]'
   OR AssetCode LIKE '%-SEC[0-9][0-9]'
   OR AssetCode LIKE '%-FLS[0-9][0-9]'
   OR AssetCode LIKE '%-MECH[0-9][0-9]';

PRINT '';

-- =====================================================
-- 3. HIERARCHICAL RELATIONSHIPS
-- =====================================================
PRINT '3. HIERARCHICAL RELATIONSHIPS';
PRINT '----------------------------------------';

-- Check all buildings have a valid location
SELECT 
    'Buildings with valid Location' AS [Check],
    COUNT(*) AS [Count],
    100 AS [Expected],
    CASE WHEN COUNT(*) = 100 THEN '✓ PASS' ELSE '✗ FAIL' END AS [Status]
FROM [dbo].[Buildings] b
INNER JOIN [dbo].[Locations] l ON b.LocationId = l.Id

UNION ALL

-- Check all floors have a valid building
SELECT 
    'Floors with valid Building' AS [Check],
    COUNT(*) AS [Count],
    1000 AS [Expected],
    CASE WHEN COUNT(*) = 1000 THEN '✓ PASS' ELSE '✗ FAIL' END AS [Status]
FROM [dbo].[floors] f
INNER JOIN [dbo].[Buildings] b ON f.BuildingId = b.Id

UNION ALL

-- Check all rooms have a valid floor
SELECT 
    'Rooms with valid Floor' AS [Check],
    COUNT(*) AS [Count],
    10000 AS [Expected],
    CASE WHEN COUNT(*) = 10000 THEN '✓ PASS' ELSE '✗ FAIL' END AS [Status]
FROM [dbo].[Rooms] r
INNER JOIN [dbo].[floors] f ON r.FloorId = f.Id

UNION ALL

-- Check all assets have a valid room
SELECT 
    'Assets with valid Room' AS [Check],
    COUNT(*) AS [Count],
    100000 AS [Expected],
    CASE WHEN COUNT(*) = 100000 THEN '✓ PASS' ELSE '✗ FAIL' END AS [Status]
FROM [dbo].[Assets] a
INNER JOIN [dbo].[Rooms] r ON a.RoomId = r.Id;

PRINT '';

-- =====================================================
-- 4. CODE HIERARCHY CONSISTENCY
-- =====================================================
PRINT '4. CODE HIERARCHY CONSISTENCY';
PRINT '----------------------------------------';

-- Check building codes start with location code
SELECT 
    'Buildings code starts with Location code' AS [Check],
    COUNT(*) AS [Count],
    100 AS [Expected],
    CASE WHEN COUNT(*) = 100 THEN '✓ PASS' ELSE '✗ FAIL' END AS [Status]
FROM [dbo].[Buildings] b
INNER JOIN [dbo].[Locations] l ON b.LocationId = l.Id
WHERE b.BuildingCode LIKE l.LocationCode + '-%'

UNION ALL

-- Check floor codes start with building code
SELECT 
    'Floor code starts with Building code' AS [Check],
    COUNT(*) AS [Count],
    1000 AS [Expected],
    CASE WHEN COUNT(*) = 1000 THEN '✓ PASS' ELSE '✗ FAIL' END AS [Status]
FROM [dbo].[floors] f
INNER JOIN [dbo].[Buildings] b ON f.BuildingId = b.Id
WHERE f.FloorCode LIKE b.BuildingCode + '-%'

UNION ALL

-- Check room codes start with floor code
SELECT 
    'Room code starts with Floor code' AS [Check],
    COUNT(*) AS [Count],
    10000 AS [Expected],
    CASE WHEN COUNT(*) = 10000 THEN '✓ PASS' ELSE '✗ FAIL' END AS [Status]
FROM [dbo].[Rooms] r
INNER JOIN [dbo].[floors] f ON r.FloorId = f.Id
WHERE r.RoomCode LIKE f.FloorCode + '-%'

UNION ALL

-- Check asset codes start with room code
SELECT 
    'Asset code starts with Room code' AS [Check],
    COUNT(*) AS [Count],
    100000 AS [Expected],
    CASE WHEN COUNT(*) = 100000 THEN '✓ PASS' ELSE '✗ FAIL' END AS [Status]
FROM [dbo].[Assets] a
INNER JOIN [dbo].[Rooms] r ON a.RoomId = r.Id
WHERE a.AssetCode LIKE r.RoomCode + '-%';

PRINT '';

-- =====================================================
-- 5. SAMPLE DATA FROM EACH LOCATION
-- =====================================================
PRINT '5. SAMPLE DATA FROM EACH LOCATION';
PRINT '----------------------------------------';

SELECT TOP 10
    l.LocationCode AS [Location],
    b.BuildingCode AS [Building],
    f.FloorCode AS [Floor],
    r.RoomCode AS [Room],
    a.AssetCode AS [Asset],
    a.AssetName
FROM [dbo].[Locations] l
INNER JOIN [dbo].[Buildings] b ON l.Id = b.LocationId
INNER JOIN [dbo].[floors] f ON b.Id = f.BuildingId
INNER JOIN [dbo].[Rooms] r ON f.Id = r.FloorId
INNER JOIN [dbo].[Assets] a ON r.Id = a.RoomId
WHERE l.Id = 1 AND b.Id = 1 AND f.Id = 1 AND r.Id = 1
ORDER BY a.AssetCode;

PRINT '';

-- =====================================================
-- 6. ASSET TYPE DISTRIBUTION
-- =====================================================
PRINT '6. ASSET TYPE DISTRIBUTION';
PRINT '----------------------------------------';

SELECT 
    CASE 
        WHEN AssetCode LIKE '%-HVAC[0-9][0-9]' THEN 'HVAC'
        WHEN AssetCode LIKE '%-ELEC[0-9][0-9]' THEN 'ELEC'
        WHEN AssetCode LIKE '%-PLMB[0-9][0-9]' THEN 'PLMB'
        WHEN AssetCode LIKE '%-CIV[0-9][0-9]' THEN 'CIV'
        WHEN AssetCode LIKE '%-MEP[0-9][0-9]' THEN 'MEP'
        WHEN AssetCode LIKE '%-ICT[0-9][0-9]' THEN 'ICT'
        WHEN AssetCode LIKE '%-SEC[0-9][0-9]' THEN 'SEC'
        WHEN AssetCode LIKE '%-FLS[0-9][0-9]' THEN 'FLS'
        WHEN AssetCode LIKE '%-MECH[0-9][0-9]' THEN 'MECH'
        ELSE 'OTHER'
    END AS [Asset Type],
    COUNT(*) AS [Count],
    CAST(COUNT(*) * 100.0 / (SELECT COUNT(*) FROM [dbo].[Assets]) AS DECIMAL(5,2)) AS [Percentage]
FROM [dbo].[Assets]
GROUP BY 
    CASE 
        WHEN AssetCode LIKE '%-HVAC[0-9][0-9]' THEN 'HVAC'
        WHEN AssetCode LIKE '%-ELEC[0-9][0-9]' THEN 'ELEC'
        WHEN AssetCode LIKE '%-PLMB[0-9][0-9]' THEN 'PLMB'
        WHEN AssetCode LIKE '%-CIV[0-9][0-9]' THEN 'CIV'
        WHEN AssetCode LIKE '%-MEP[0-9][0-9]' THEN 'MEP'
        WHEN AssetCode LIKE '%-ICT[0-9][0-9]' THEN 'ICT'
        WHEN AssetCode LIKE '%-SEC[0-9][0-9]' THEN 'SEC'
        WHEN AssetCode LIKE '%-FLS[0-9][0-9]' THEN 'FLS'
        WHEN AssetCode LIKE '%-MECH[0-9][0-9]' THEN 'MECH'
        ELSE 'OTHER'
    END
ORDER BY [Count] DESC;

PRINT '';

-- =====================================================
-- 7. UNIQUE CONSTRAINT VERIFICATION
-- =====================================================
PRINT '7. UNIQUE CONSTRAINT VERIFICATION';
PRINT '----------------------------------------';

-- Check for duplicate location codes
SELECT 
    'Duplicate Location Codes' AS [Check],
    COUNT(*) AS [Count],
    0 AS [Expected],
    CASE WHEN COUNT(*) = 0 THEN '✓ PASS' ELSE '✗ FAIL' END AS [Status]
FROM (
    SELECT LocationCode, COUNT(*) AS DuplicateCount
    FROM [dbo].[Locations]
    GROUP BY LocationCode
    HAVING COUNT(*) > 1
) AS Duplicates

UNION ALL

-- Check for duplicate building codes
SELECT 
    'Duplicate Building Codes' AS [Check],
    COUNT(*) AS [Count],
    0 AS [Expected],
    CASE WHEN COUNT(*) = 0 THEN '✓ PASS' ELSE '✗ FAIL' END AS [Status]
FROM (
    SELECT BuildingCode, COUNT(*) AS DuplicateCount
    FROM [dbo].[Buildings]
    GROUP BY BuildingCode
    HAVING COUNT(*) > 1
) AS Duplicates

UNION ALL

-- Check for duplicate floor codes
SELECT 
    'Duplicate Floor Codes' AS [Check],
    COUNT(*) AS [Count],
    0 AS [Expected],
    CASE WHEN COUNT(*) = 0 THEN '✓ PASS' ELSE '✗ FAIL' END AS [Status]
FROM (
    SELECT FloorCode, COUNT(*) AS DuplicateCount
    FROM [dbo].[floors]
    GROUP BY FloorCode
    HAVING COUNT(*) > 1
) AS Duplicates

UNION ALL

-- Check for duplicate room codes
SELECT 
    'Duplicate Room Codes' AS [Check],
    COUNT(*) AS [Count],
    0 AS [Expected],
    CASE WHEN COUNT(*) = 0 THEN '✓ PASS' ELSE '✗ FAIL' END AS [Status]
FROM (
    SELECT RoomCode, COUNT(*) AS DuplicateCount
    FROM [dbo].[Rooms]
    GROUP BY RoomCode
    HAVING COUNT(*) > 1
) AS Duplicates

UNION ALL

-- Check for duplicate asset codes
SELECT 
    'Duplicate Asset Codes' AS [Check],
    COUNT(*) AS [Count],
    0 AS [Expected],
    CASE WHEN COUNT(*) = 0 THEN '✓ PASS' ELSE '✗ FAIL' END AS [Status]
FROM (
    SELECT AssetCode, COUNT(*) AS DuplicateCount
    FROM [dbo].[Assets]
    GROUP BY AssetCode
    HAVING COUNT(*) > 1
) AS Duplicates;

PRINT '';

-- =====================================================
-- 8. LOCATION LIST
-- =====================================================
PRINT '8. ALL LOCATIONS';
PRINT '----------------------------------------';

SELECT 
    Id,
    Name,
    LocationCode,
    (SELECT COUNT(*) FROM [dbo].[Buildings] WHERE LocationId = l.Id) AS [Buildings],
    (SELECT COUNT(*) FROM [dbo].[floors] f 
     INNER JOIN [dbo].[Buildings] b ON f.BuildingId = b.Id 
     WHERE b.LocationId = l.Id) AS [Floors],
    (SELECT COUNT(*) FROM [dbo].[Rooms] r 
     INNER JOIN [dbo].[floors] f ON r.FloorId = f.Id 
     INNER JOIN [dbo].[Buildings] b ON f.BuildingId = b.Id 
     WHERE b.LocationId = l.Id) AS [Rooms],
    (SELECT COUNT(*) FROM [dbo].[Assets] a 
     INNER JOIN [dbo].[Rooms] r ON a.RoomId = r.Id 
     INNER JOIN [dbo].[floors] f ON r.FloorId = f.Id 
     INNER JOIN [dbo].[Buildings] b ON f.BuildingId = b.Id 
     WHERE b.LocationId = l.Id) AS [Assets]
FROM [dbo].[Locations] l
ORDER BY l.Id;

PRINT '';
PRINT '========================================';
PRINT 'VERIFICATION COMPLETE';
PRINT '========================================';
PRINT '';
PRINT 'Review the results above to ensure all checks passed.';
PRINT 'All checks should show "✓ PASS" status.';
PRINT '';

GO

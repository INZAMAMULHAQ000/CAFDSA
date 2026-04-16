-- ============================================
-- FIX HIERARCHICAL CODE PREFIXES (V2 - Smart Deduplication)
-- ============================================
-- Database: CafmDb
-- This script intelligently fixes hierarchy codes without double-prefixing
-- Order: Buildings -> Floors -> Rooms -> Assets

USE [CafmDb];
GO

-- ============================================
-- STEP 1: Update Building codes
-- New format: LocationCode-BuildingCode (e.g., SITE01-B01)
-- ============================================

IF OBJECT_ID('tempdb..#BuildingCodeMapping') IS NOT NULL DROP TABLE #BuildingCodeMapping;
CREATE TABLE #BuildingCodeMapping (
    BuildingId INT PRIMARY KEY,
    OldBuildingCode NVARCHAR(200),
    NewBuildingCode NVARCHAR(200)
);

-- Populate mapping - extract base code and rebuild with Location prefix
INSERT INTO #BuildingCodeMapping (BuildingId, OldBuildingCode, NewBuildingCode)
SELECT
    b.Id,
    b.BuildingCode,
    CASE
        -- Already has Location prefix (e.g., SITE01-XXX or LOC001-XXX)
        WHEN b.BuildingCode LIKE l.LocationCode + '-%' THEN b.BuildingCode
        -- Has some other location prefix (e.g., LOC001-BD-01 when LocationCode is SITE01)
        WHEN b.BuildingCode LIKE '%-%' AND NOT b.BuildingCode LIKE l.LocationCode + '-%' THEN
            l.LocationCode + '-' +
            CASE
                -- If it starts with a different location code, strip that and keep rest
                WHEN b.BuildingCode LIKE '[A-Z][A-Z][A-Z][A-Z][0-9][0-9][0-9]-%' THEN
                    SUBSTRING(b.BuildingCode, CHARINDEX('-', b.BuildingCode) + 1, LEN(b.BuildingCode))
                ELSE b.BuildingCode
            END
        -- No prefix at all (e.g., B01, MC01)
        ELSE l.LocationCode + '-' + b.BuildingCode
    END as NewBuildingCode
FROM Buildings b
INNER JOIN Locations l ON b.LocationId = l.Id
WHERE l.LocationCode IS NOT NULL AND b.BuildingCode IS NOT NULL;

-- Update Building codes
UPDATE b
SET b.BuildingCode = m.NewBuildingCode,
    b.ModifiedDate = GETDATE()
FROM Buildings b
INNER JOIN #BuildingCodeMapping m ON b.Id = m.BuildingId
WHERE b.BuildingCode <> m.NewBuildingCode;

PRINT 'Buildings updated: ' + CAST(@@ROWCOUNT AS VARCHAR);

-- ============================================
-- STEP 2: Update Floor codes
-- New format: FullBuildingCode-FloorBaseCode (e.g., SITE01-B01-G)
-- ============================================

IF OBJECT_ID('tempdb..#FloorCodeMapping') IS NOT NULL DROP TABLE #FloorCodeMapping;
CREATE TABLE #FloorCodeMapping (
    FloorId INT PRIMARY KEY,
    OldFloorCode NVARCHAR(300),
    NewFloorCode NVARCHAR(300)
);

-- Populate mapping - extract base floor code and prepend full building prefix
INSERT INTO #FloorCodeMapping (FloorId, OldFloorCode, NewFloorCode)
SELECT
    f.Id,
    f.FloorCode,
    CASE
        -- Already starts with correct full building code
        WHEN f.FloorCode LIKE b.BuildingCode + '-%' THEN f.FloorCode
        -- Has old building code prefix (before we updated it) - need to strip and rebuild
        WHEN f.FloorCode LIKE '%-%' THEN
            b.BuildingCode + '-' +
            -- Extract just the floor identifier (last segment after last dash)
            REVERSE(SUBSTRING(REVERSE(f.FloorCode), 1, CHARINDEX('-', REVERSE(f.FloorCode)) - 1))
        -- No prefix - just append to building code
        ELSE b.BuildingCode + '-' + f.FloorCode
    END as NewFloorCode
FROM Floors f
INNER JOIN Buildings b ON f.BuildingId = b.Id
WHERE b.BuildingCode IS NOT NULL AND f.FloorCode IS NOT NULL;

-- Update Floor codes
UPDATE f
SET f.FloorCode = m.NewFloorCode,
    f.ModifiedDate = GETDATE()
FROM Floors f
INNER JOIN #FloorCodeMapping m ON f.Id = m.FloorId
WHERE f.FloorCode <> m.NewFloorCode;

PRINT 'Floors updated: ' + CAST(@@ROWCOUNT AS VARCHAR);

-- ============================================
-- STEP 3: Update Room codes
-- New format: FullFloorCode-RoomBaseCode (e.g., SITE01-B01-G-R01)
-- ============================================

IF OBJECT_ID('tempdb..#RoomCodeMapping') IS NOT NULL DROP TABLE #RoomCodeMapping;
CREATE TABLE #RoomCodeMapping (
    RoomId INT PRIMARY KEY,
    OldRoomCode NVARCHAR(400),
    NewRoomCode NVARCHAR(400)
);

-- Populate mapping - extract base room code and prepend full floor prefix
INSERT INTO #RoomCodeMapping (RoomId, OldRoomCode, NewRoomCode)
SELECT
    r.Id,
    r.RoomCode,
    CASE
        -- Already starts with correct full floor code
        WHEN r.RoomCode LIKE f.FloorCode + '-%' THEN r.RoomCode
        -- Has old/partial prefix - extract base room code and rebuild
        WHEN r.RoomCode LIKE '%-%' THEN
            f.FloorCode + '-' +
            -- Extract just the room identifier (last segment after last dash)
            REVERSE(SUBSTRING(REVERSE(r.RoomCode), 1, CHARINDEX('-', REVERSE(r.RoomCode)) - 1))
        -- No prefix
        ELSE f.FloorCode + '-' + r.RoomCode
    END as NewRoomCode
FROM Rooms r
INNER JOIN Floors f ON r.FloorId = f.Id
WHERE f.FloorCode IS NOT NULL AND r.RoomCode IS NOT NULL;

-- Update Room codes
UPDATE r
SET r.RoomCode = m.NewRoomCode,
    r.ModifiedDate = GETDATE()
FROM Rooms r
INNER JOIN #RoomCodeMapping m ON r.Id = m.RoomId
WHERE r.RoomCode <> m.NewRoomCode;

PRINT 'Rooms updated: ' + CAST(@@ROWCOUNT AS VARCHAR);

-- ============================================
-- STEP 4: Update Asset codes
-- New format: FullRoomCode-AssetBaseCode (e.g., SITE01-B01-G-R01-AST1)
-- ============================================

IF OBJECT_ID('tempdb..#AssetCodeMapping') IS NOT NULL DROP TABLE #AssetCodeMapping;
CREATE TABLE #AssetCodeMapping (
    AssetId INT PRIMARY KEY,
    OldAssetCode NVARCHAR(500),
    NewAssetCode NVARCHAR(500)
);

-- Populate mapping - extract base asset code and prepend full room prefix
INSERT INTO #AssetCodeMapping (AssetId, OldAssetCode, NewAssetCode)
SELECT
    a.Id,
    a.AssetCode,
    CASE
        -- Already starts with correct full room code
        WHEN a.AssetCode LIKE r.RoomCode + '-%' THEN a.AssetCode
        -- Has old/partial prefix - extract base asset code and rebuild
        WHEN a.AssetCode LIKE '%-%' THEN
            r.RoomCode + '-' +
            -- Extract just the asset identifier (last segment after last dash)
            REVERSE(SUBSTRING(REVERSE(a.AssetCode), 1, CHARINDEX('-', REVERSE(a.AssetCode)) - 1))
        -- No prefix
        ELSE r.RoomCode + '-' + a.AssetCode
    END as NewAssetCode
FROM Assets a
INNER JOIN Rooms r ON a.RoomId = r.Id
WHERE r.RoomCode IS NOT NULL AND a.AssetCode IS NOT NULL;

-- Update Asset codes
UPDATE a
SET a.AssetCode = m.NewAssetCode,
    a.ModifiedDate = GETDATE()
FROM Assets a
INNER JOIN #AssetCodeMapping m ON a.Id = m.AssetId
WHERE a.AssetCode <> m.NewAssetCode;

PRINT 'Assets updated: ' + CAST(@@ROWCOUNT AS VARCHAR);

-- ============================================
-- STEP 5: Clean up temp tables
-- ============================================
DROP TABLE IF EXISTS #BuildingCodeMapping;
DROP TABLE IF EXISTS #FloorCodeMapping;
DROP TABLE IF EXISTS #RoomCodeMapping;
DROP TABLE IF EXISTS #AssetCodeMapping;

-- ============================================
-- STEP 6: Ensure column lengths are adequate
-- ============================================

-- Check current column lengths and alter if needed
DECLARE @BuildingCodeLen INT, @FloorCodeLen INT, @RoomCodeLen INT, @AssetCodeLen INT;

SELECT @BuildingCodeLen = CHARACTER_MAXIMUM_LENGTH
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'Buildings' AND COLUMN_NAME = 'BuildingCode';

SELECT @FloorCodeLen = CHARACTER_MAXIMUM_LENGTH
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'Floors' AND COLUMN_NAME = 'FloorCode';

SELECT @RoomCodeLen = CHARACTER_MAXIMUM_LENGTH
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'Rooms' AND COLUMN_NAME = 'RoomCode';

SELECT @AssetCodeLen = CHARACTER_MAXIMUM_LENGTH
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'Assets' AND COLUMN_NAME = 'AssetCode';

IF @BuildingCodeLen IS NULL OR @BuildingCodeLen < 200
    ALTER TABLE Buildings ALTER COLUMN BuildingCode NVARCHAR(200);

IF @FloorCodeLen IS NULL OR @FloorCodeLen < 300
    ALTER TABLE Floors ALTER COLUMN FloorCode NVARCHAR(300);

IF @RoomCodeLen IS NULL OR @RoomCodeLen < 400
    ALTER TABLE Rooms ALTER COLUMN RoomCode NVARCHAR(400);

IF @AssetCodeLen IS NULL OR @AssetCodeLen < 500
    ALTER TABLE Assets ALTER COLUMN AssetCode NVARCHAR(500);

PRINT 'Column lengths adjusted.';

GO

-- ============================================
-- VERIFICATION - Show sample results
-- ============================================

PRINT '';
PRINT '=== VERIFICATION RESULTS ===';
PRINT '';

PRINT '--- Buildings (first 10) ---';
SELECT TOP 10 Id, Name, BuildingCode, LocationId
FROM Buildings
ORDER BY Id;

PRINT '';
PRINT '--- Floors (first 10) ---';
SELECT TOP 10 Id, Name, FloorCode, BuildingId
FROM Floors
ORDER BY Id;

PRINT '';
PRINT '--- Rooms (first 10) ---';
SELECT TOP 10 Id, Name, RoomCode, FloorId
FROM Rooms
ORDER BY Id;

PRINT '';
PRINT '--- Assets (first 10) ---';
SELECT TOP 10 Id, AssetName, AssetCode, RoomId
FROM Assets
ORDER BY Id;

PRINT '';
PRINT '--- Hierarchy Integrity Check ---';
PRINT 'Buildings missing Location prefix:';
SELECT COUNT(*) as Count
FROM Buildings b
JOIN Locations l ON b.LocationId = l.Id
WHERE b.BuildingCode NOT LIKE l.LocationCode + '-%';

PRINT 'Floors missing Building prefix:';
SELECT COUNT(*) as Count
FROM Floors f
JOIN Buildings b ON f.BuildingId = b.Id
WHERE f.FloorCode NOT LIKE b.BuildingCode + '-%';

PRINT 'Rooms missing Floor prefix:';
SELECT COUNT(*) as Count
FROM Rooms r
JOIN Floors f ON r.FloorId = f.Id
WHERE r.RoomCode NOT LIKE f.FloorCode + '-%';

PRINT 'Assets missing Room prefix:';
SELECT COUNT(*) as Count
FROM Assets a
JOIN Rooms r ON a.RoomId = r.Id
WHERE a.AssetCode NOT LIKE r.RoomCode + '-%';

GO

-- ============================================================
-- BUILDING MODULE: Enforce 1:1 Uniqueness on Profile Tables
-- ============================================================
-- Run this script ONLY if you are NOT using EF Core migrations.
-- If you are using EF Core migrations, run:
--   dotnet ef database update
-- from the BlazorApp1 project directory instead.
-- ============================================================

-- 1. dbo.building_details
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = 'UX_building_details_BuildingId'
    AND object_id = OBJECT_ID('dbo.building_details')
)
BEGIN
    CREATE UNIQUE INDEX UX_building_details_BuildingId
    ON dbo.building_details (BuildingId);
    PRINT 'Created UX_building_details_BuildingId';
END
ELSE
    PRINT 'UX_building_details_BuildingId already exists - skipped';

-- 2. dbo.building_general
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = 'UX_building_general_BuildingId'
    AND object_id = OBJECT_ID('dbo.building_general')
)
BEGIN
    CREATE UNIQUE INDEX UX_building_general_BuildingId
    ON dbo.building_general (BuildingId);
    PRINT 'Created UX_building_general_BuildingId';
END
ELSE
    PRINT 'UX_building_general_BuildingId already exists - skipped';

-- 3. dbo.building_geographic
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = 'UX_building_geographic_BuildingId'
    AND object_id = OBJECT_ID('dbo.building_geographic')
)
BEGIN
    CREATE UNIQUE INDEX UX_building_geographic_BuildingId
    ON dbo.building_geographic (BuildingId);
    PRINT 'Created UX_building_geographic_BuildingId';
END
ELSE
    PRINT 'UX_building_geographic_BuildingId already exists - skipped';

-- 4. dbo.building_other
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = 'UX_building_other_BuildingId'
    AND object_id = OBJECT_ID('dbo.building_other')
)
BEGIN
    CREATE UNIQUE INDEX UX_building_other_BuildingId
    ON dbo.building_other (BuildingId);
    PRINT 'Created UX_building_other_BuildingId';
END
ELSE
    PRINT 'UX_building_other_BuildingId already exists - skipped';

-- 5. dbo.building_notes
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = 'UX_building_notes_BuildingId'
    AND object_id = OBJECT_ID('dbo.building_notes')
)
BEGIN
    CREATE UNIQUE INDEX UX_building_notes_BuildingId
    ON dbo.building_notes (BuildingId);
    PRINT 'Created UX_building_notes_BuildingId';
END
ELSE
    PRINT 'UX_building_notes_BuildingId already exists - skipped';

-- ============================================================
-- Verification: List all unique indexes on building tables
-- ============================================================
SELECT
    t.name AS TableName,
    i.name AS IndexName,
    i.is_unique AS IsUnique,
    i.type_desc AS IndexType
FROM sys.indexes i
JOIN sys.tables t ON i.object_id = t.object_id
WHERE t.name IN (
    'building_details',
    'building_general',
    'building_geographic',
    'building_other',
    'building_notes'
)
AND i.is_unique = 1
ORDER BY t.name, i.name;

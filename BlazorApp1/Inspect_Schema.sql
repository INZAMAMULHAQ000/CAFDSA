-- =====================================================
-- INSPECT EXISTING SCHEMA
-- Check actual columns in all hierarchy tables
-- =====================================================

PRINT '========================================';
PRINT 'INSPECTING DATABASE SCHEMA';
PRINT '========================================';
PRINT '';

-- =====================================================
-- 1. LOCATIONS TABLE
-- =====================================================
PRINT '1. LOCATIONS TABLE COLUMNS:';
PRINT '----------------------------------------';

SELECT 
    c.name AS ColumnName,
    t.name AS DataType,
    c.max_length AS MaxLength,
    c.is_nullable AS IsNullable,
    c.is_identity AS IsIdentity
FROM sys.columns c
INNER JOIN sys.types t ON c.user_type_id = t.user_type_id
WHERE c.object_id = OBJECT_ID('dbo.Locations')
ORDER BY c.column_id;

PRINT '';

-- =====================================================
-- 2. BUILDINGS TABLE
-- =====================================================
PRINT '2. BUILDINGS TABLE COLUMNS:';
PRINT '----------------------------------------';

SELECT 
    c.name AS ColumnName,
    t.name AS DataType,
    c.max_length AS MaxLength,
    c.is_nullable AS IsNullable,
    c.is_identity AS IsIdentity
FROM sys.columns c
INNER JOIN sys.types t ON c.user_type_id = t.user_type_id
WHERE c.object_id = OBJECT_ID('dbo.Buildings')
ORDER BY c.column_id;

PRINT '';

-- =====================================================
-- 3. FLOORS TABLE
-- =====================================================
PRINT '3. FLOORS TABLE COLUMNS:';
PRINT '----------------------------------------';

SELECT 
    c.name AS ColumnName,
    t.name AS DataType,
    c.max_length AS MaxLength,
    c.is_nullable AS IsNullable,
    c.is_identity AS IsIdentity
FROM sys.columns c
INNER JOIN sys.types t ON c.user_type_id = t.user_type_id
WHERE c.object_id = OBJECT_ID('dbo.floors')
ORDER BY c.column_id;

PRINT '';

-- =====================================================
-- 4. ROOMS TABLE
-- =====================================================
PRINT '4. ROOMS TABLE COLUMNS:';
PRINT '----------------------------------------';

SELECT 
    c.name AS ColumnName,
    t.name AS DataType,
    c.max_length AS MaxLength,
    c.is_nullable AS IsNullable,
    c.is_identity AS IsIdentity
FROM sys.columns c
INNER JOIN sys.types t ON c.user_type_id = t.user_type_id
WHERE c.object_id = OBJECT_ID('dbo.Rooms')
ORDER BY c.column_id;

PRINT '';

-- =====================================================
-- 5. ASSETS TABLE
-- =====================================================
PRINT '5. ASSETS TABLE COLUMNS:';
PRINT '----------------------------------------';

SELECT 
    c.name AS ColumnName,
    t.name AS DataType,
    c.max_length AS MaxLength,
    c.is_nullable AS IsNullable,
    c.is_identity AS IsIdentity
FROM sys.columns c
INNER JOIN sys.types t ON c.user_type_id = t.user_type_id
WHERE c.object_id = OBJECT_ID('dbo.Assets')
ORDER BY c.column_id;

PRINT '';

-- =====================================================
-- 6. FOREIGN KEY RELATIONSHIPS
-- =====================================================
PRINT '6. FOREIGN KEY RELATIONSHIPS:';
PRINT '----------------------------------------';

SELECT 
    fk.name AS ForeignKeyName,
    OBJECT_NAME(fk.parent_object_id) AS TableName,
    COL_NAME(fkc.parent_object_id, fkc.parent_column_id) AS ColumnName,
    OBJECT_NAME(fk.referenced_object_id) AS ReferencedTable,
    COL_NAME(fkc.referenced_object_id, fkc.referenced_column_id) AS ReferencedColumn
FROM sys.foreign_keys fk
INNER JOIN sys.foreign_key_columns fkc ON fk.object_id = fkc.constraint_object_id
WHERE OBJECT_NAME(fk.parent_object_id) IN ('Locations', 'Buildings', 'floors', 'Rooms', 'Assets')
   OR OBJECT_NAME(fk.referenced_object_id) IN ('Locations', 'Buildings', 'floors', 'Rooms', 'Assets')
ORDER BY TableName, ForeignKeyName;

PRINT '';

-- =====================================================
-- 7. CURRENT RECORD COUNTS
-- =====================================================
PRINT '7. CURRENT RECORD COUNTS:';
PRINT '----------------------------------------';

SELECT 'Locations' AS TableName, COUNT(*) AS RecordCount FROM dbo.Locations
UNION ALL
SELECT 'Buildings' AS TableName, COUNT(*) AS RecordCount FROM dbo.Buildings
UNION ALL
SELECT 'Floors' AS TableName, COUNT(*) AS RecordCount FROM dbo.floors
UNION ALL
SELECT 'Rooms' AS TableName, COUNT(*) AS RecordCount FROM dbo.Rooms
UNION ALL
SELECT 'Assets' AS TableName, COUNT(*) AS RecordCount FROM dbo.Assets;

PRINT '';

-- =====================================================
-- 8. SAMPLE DATA FROM EACH TABLE
-- =====================================================
PRINT '8. SAMPLE DATA (Top 3 from each table):';
PRINT '----------------------------------------';

PRINT 'Locations:';
SELECT TOP 3 * FROM dbo.Locations ORDER BY 1;

PRINT '';
PRINT 'Buildings:';
SELECT TOP 3 * FROM dbo.Buildings ORDER BY 1;

PRINT '';
PRINT 'Floors:';
SELECT TOP 3 * FROM dbo.floors ORDER BY 1;

PRINT '';
PRINT 'Rooms:';
SELECT TOP 3 * FROM dbo.Rooms ORDER BY 1;

PRINT '';
PRINT 'Assets:';
SELECT TOP 3 * FROM dbo.Assets ORDER BY 1;

PRINT '';
PRINT '========================================';
PRINT 'SCHEMA INSPECTION COMPLETE';
PRINT '========================================';

GO

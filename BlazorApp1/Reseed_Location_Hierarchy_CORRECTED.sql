-- =====================================================
-- SAFE CLEANSE AND RESEED LOCATION HIERARCHY (CORRECTED)
-- Based on actual database schema inspection
-- Building codes: B prefix
-- Floor codes: F prefix
-- Room codes: R prefix
-- Asset codes: Type prefix (HVAC, CIV, MEP, ELEC, etc.)
-- =====================================================

BEGIN TRANSACTION;

PRINT '========================================';
PRINT 'Starting Location Hierarchy Cleanse & Reseed';
PRINT '========================================';
PRINT '';

-- =====================================================
-- STEP 1: SAFELY DELETE EXISTING DATA (Bottom-Up)
-- =====================================================
PRINT 'STEP 1: Cleaning existing data...';

-- Delete Assets first (grandchild)
DELETE FROM [dbo].[Assets];
PRINT 'Deleted ' + CAST(@@ROWCOUNT AS VARCHAR(10)) + ' Assets';

-- Delete Rooms (child)
DELETE FROM [dbo].[Rooms];
PRINT 'Deleted ' + CAST(@@ROWCOUNT AS VARCHAR(10)) + ' Rooms';

-- Delete Floors (parent)
DELETE FROM [dbo].[floors];
PRINT 'Deleted ' + CAST(@@ROWCOUNT AS VARCHAR(10)) + ' Floors';

-- Delete Buildings (grandparent)
DELETE FROM [dbo].[Buildings];
PRINT 'Deleted ' + CAST(@@ROWCOUNT AS VARCHAR(10)) + ' Buildings';

-- Delete Locations (super grandparent)
DELETE FROM [dbo].[Locations];
PRINT 'Deleted ' + CAST(@@ROWCOUNT AS VARCHAR(10)) + ' Locations';

PRINT '';

-- =====================================================
-- STEP 2: RESEED IDENTITY COLUMNS
-- =====================================================
PRINT 'STEP 2: Reseeding identity columns...';

DBCC CHECKIDENT ('[dbo].[Locations]', RESEED, 0);
DBCC CHECKIDENT ('[dbo].[Buildings]', RESEED, 0);
DBCC CHECKIDENT ('[dbo].[floors]', RESEED, 0);
DBCC CHECKIDENT ('[dbo].[Rooms]', RESEED, 0);
DBCC CHECKIDENT ('[dbo].[Assets]', RESEED, 0);

PRINT 'Identity columns reseeded';
PRINT '';

-- =====================================================
-- STEP 3: INSERT LOCATIONS (10 Locations)
-- =====================================================
PRINT 'STEP 3: Inserting 10 Locations...';

INSERT INTO [dbo].[Locations] ([Name], [LocationCode])
VALUES 
    ('Dubai Main Campus', 'DXB01'),
    ('Abu Dhabi Branch', 'AUH02'),
    ('Sharjah Office', 'SHJ03'),
    ('Ajman Facility', 'AJM04'),
    ('Ras Al Khaimah Site', 'RAK05'),
    ('Fujairah Complex', 'FUJ06'),
    ('Umm Al Quwain Center', 'UAQ07'),
    ('Al Ain Branch', 'AAN08'),
    ('Jebel Ali Industrial', 'JEA09'),
    ('Dubai Silicon Oasis', 'DSO10');

PRINT 'Inserted 10 Locations';
PRINT '';

-- =====================================================
-- STEP 4: INSERT BUILDINGS (10 per Location = 100 total)
-- =====================================================
PRINT 'STEP 4: Inserting 100 Buildings (10 per Location)...';

DECLARE @LocationId INT = 1;
DECLARE @LocationCode NVARCHAR(50);
DECLARE @BuildingNum INT;

WHILE @LocationId <= 10
BEGIN
    SELECT @LocationCode = LocationCode FROM [dbo].[Locations] WHERE Id = @LocationId;
    
    SET @BuildingNum = 1;
    WHILE @BuildingNum <= 10
    BEGIN
        INSERT INTO [dbo].[Buildings] ([Name], [BuildingCode], [LocationId], [IsActive], [CreatedDate])
        VALUES (
            'Building ' + RIGHT('0' + CAST(@BuildingNum AS VARCHAR(2)), 2),
            @LocationCode + '-B' + RIGHT('0' + CAST(@BuildingNum AS VARCHAR(2)), 2),
            @LocationId,
            1,
            GETUTCDATE()
        );
        
        SET @BuildingNum = @BuildingNum + 1;
    END
    
    SET @LocationId = @LocationId + 1;
END

PRINT 'Inserted 100 Buildings';
PRINT '';

-- =====================================================
-- STEP 5: INSERT FLOORS (10 per Building = 1000 total)
-- =====================================================
PRINT 'STEP 5: Inserting 1000 Floors (10 per Building)...';

DECLARE @BuildingId INT = 1;
DECLARE @BuildingCode NVARCHAR(200);
DECLARE @FloorNum INT;

WHILE @BuildingId <= 100
BEGIN
    SELECT @BuildingCode = BuildingCode FROM [dbo].[Buildings] WHERE Id = @BuildingId;
    
    SET @FloorNum = 1;
    WHILE @FloorNum <= 10
    BEGIN
        INSERT INTO [dbo].[floors] ([Name], [FloorCode], [BuildingId], [CreatedDate])
        VALUES (
            CASE 
                WHEN @FloorNum = 1 THEN 'Ground Floor'
                WHEN @FloorNum = 2 THEN 'First Floor'
                WHEN @FloorNum = 3 THEN 'Second Floor'
                WHEN @FloorNum = 4 THEN 'Third Floor'
                WHEN @FloorNum = 5 THEN 'Fourth Floor'
                WHEN @FloorNum = 6 THEN 'Fifth Floor'
                WHEN @FloorNum = 7 THEN 'Sixth Floor'
                WHEN @FloorNum = 8 THEN 'Seventh Floor'
                WHEN @FloorNum = 9 THEN 'Eighth Floor'
                WHEN @FloorNum = 10 THEN 'Ninth Floor'
            END,
            @BuildingCode + '-F' + RIGHT('0' + CAST(@FloorNum AS VARCHAR(2)), 2),
            @BuildingId,
            GETUTCDATE()
        );
        
        SET @FloorNum = @FloorNum + 1;
    END
    
    SET @BuildingId = @BuildingId + 1;
END

PRINT 'Inserted 1000 Floors';
PRINT '';

-- =====================================================
-- STEP 6: INSERT ROOMS (10 per Floor = 10,000 total)
-- =====================================================
PRINT 'STEP 6: Inserting 10,000 Rooms (10 per Floor)...';

DECLARE @FloorId INT = 1;
DECLARE @FloorCode NVARCHAR(300);
DECLARE @RoomNum INT;

WHILE @FloorId <= 1000
BEGIN
    SELECT @FloorCode = FloorCode FROM [dbo].[floors] WHERE Id = @FloorId;
    
    SET @RoomNum = 1;
    WHILE @RoomNum <= 10
    BEGIN
        INSERT INTO [dbo].[Rooms] ([Name], [RoomCode], [FloorId], [CreatedDate])
        VALUES (
            'Room ' + RIGHT('0' + CAST(@RoomNum AS VARCHAR(2)), 2),
            @FloorCode + '-R' + RIGHT('0' + CAST(@RoomNum AS VARCHAR(2)), 2),
            @FloorId,
            GETUTCDATE()
        );
        
        SET @RoomNum = @RoomNum + 1;
    END
    
    -- Print progress every 100 floors
    IF @FloorId % 100 = 0
    BEGIN
        PRINT 'Progress: ' + CAST(@FloorId AS VARCHAR(10)) + ' floors processed...';
    END
    
    SET @FloorId = @FloorId + 1;
END

PRINT 'Inserted 10,000 Rooms';
PRINT '';

-- =====================================================
-- STEP 7: INSERT ASSETS (10 per Room = 100,000 total)
-- =====================================================
PRINT 'STEP 7: Inserting 100,000 Assets (10 per Room)...';

DECLARE @RoomId INT = 1;
DECLARE @RoomCode NVARCHAR(400);
DECLARE @AssetNum INT;
DECLARE @AssetType NVARCHAR(10);
DECLARE @AssetTypeName NVARCHAR(50);

WHILE @RoomId <= 10000
BEGIN
    SELECT @RoomCode = RoomCode FROM [dbo].[Rooms] WHERE Id = @RoomId;
    
    SET @AssetNum = 1;
    WHILE @AssetNum <= 10
    BEGIN
        -- Distribute asset types evenly
        SET @AssetType = CASE (@AssetNum % 10)
            WHEN 1 THEN 'HVAC'
            WHEN 2 THEN 'ELEC'
            WHEN 3 THEN 'PLMB'
            WHEN 4 THEN 'CIV'
            WHEN 5 THEN 'MEP'
            WHEN 6 THEN 'ICT'
            WHEN 7 THEN 'SEC'
            WHEN 8 THEN 'FLS'
            WHEN 9 THEN 'MECH'
            ELSE 'HVAC'
        END;
        
        SET @AssetTypeName = CASE @AssetType
            WHEN 'HVAC' THEN 'Air Conditioning Unit'
            WHEN 'ELEC' THEN 'Electrical Panel'
            WHEN 'PLMB' THEN 'Plumbing Fixture'
            WHEN 'CIV' THEN 'Civil Structure'
            WHEN 'MEP' THEN 'MEP Equipment'
            WHEN 'ICT' THEN 'Network Equipment'
            WHEN 'SEC' THEN 'Security Camera'
            WHEN 'FLS' THEN 'Fire Alarm'
            WHEN 'MECH' THEN 'Mechanical Equipment'
            ELSE 'General Asset'
        END;
        
        INSERT INTO [dbo].[Assets] ([AssetCode], [AssetName], [RoomId], [CreatedDate])
        VALUES (
            @RoomCode + '-' + @AssetType + RIGHT('0' + CAST(@AssetNum AS VARCHAR(2)), 2),
            @AssetTypeName + ' ' + CAST(@AssetNum AS VARCHAR(2)),
            @RoomId,
            GETUTCDATE()
        );
        
        SET @AssetNum = @AssetNum + 1;
    END
    
    -- Print progress every 1000 rooms
    IF @RoomId % 1000 = 0
    BEGIN
        PRINT 'Progress: ' + CAST(@RoomId AS VARCHAR(10)) + ' rooms processed...';
    END
    
    SET @RoomId = @RoomId + 1;
END

PRINT 'Inserted 100,000 Assets';
PRINT '';

-- =====================================================
-- STEP 8: VERIFICATION
-- =====================================================
PRINT '========================================';
PRINT 'VERIFICATION RESULTS';
PRINT '========================================';

DECLARE @LocationCount INT, @BuildingCount INT, @FloorCount INT, @RoomCount INT, @AssetCount INT;

SELECT @LocationCount = COUNT(*) FROM [dbo].[Locations];
SELECT @BuildingCount = COUNT(*) FROM [dbo].[Buildings];
SELECT @FloorCount = COUNT(*) FROM [dbo].[floors];
SELECT @RoomCount = COUNT(*) FROM [dbo].[Rooms];
SELECT @AssetCount = COUNT(*) FROM [dbo].[Assets];

PRINT 'Locations: ' + CAST(@LocationCount AS VARCHAR(10)) + ' (Expected: 10)';
PRINT 'Buildings: ' + CAST(@BuildingCount AS VARCHAR(10)) + ' (Expected: 100)';
PRINT 'Floors: ' + CAST(@FloorCount AS VARCHAR(10)) + ' (Expected: 1,000)';
PRINT 'Rooms: ' + CAST(@RoomCount AS VARCHAR(10)) + ' (Expected: 10,000)';
PRINT 'Assets: ' + CAST(@AssetCount AS VARCHAR(10)) + ' (Expected: 100,000)';
PRINT '';

-- Sample data verification
PRINT '========================================';
PRINT 'SAMPLE DATA (First Location Hierarchy)';
PRINT '========================================';

SELECT TOP 20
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
PRINT '========================================';
PRINT 'CODE FORMAT VERIFICATION';
PRINT '========================================';

-- Verify Building codes have 'B' prefix
SELECT 'Buildings with B prefix' AS [Check], COUNT(*) AS [Count]
FROM [dbo].[Buildings]
WHERE BuildingCode LIKE '%-B[0-9][0-9]';

-- Verify Floor codes have 'F' prefix
SELECT 'Floors with F prefix' AS [Check], COUNT(*) AS [Count]
FROM [dbo].[floors]
WHERE FloorCode LIKE '%-F[0-9][0-9]';

-- Verify Room codes have 'R' prefix
SELECT 'Rooms with R prefix' AS [Check], COUNT(*) AS [Count]
FROM [dbo].[Rooms]
WHERE RoomCode LIKE '%-R[0-9][0-9]';

-- Verify Asset codes have type prefixes
SELECT 'Assets with type prefix' AS [Check], COUNT(*) AS [Count]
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

COMMIT TRANSACTION;

PRINT '';
PRINT '========================================';
PRINT 'RESEED COMPLETED SUCCESSFULLY!';
PRINT '========================================';
PRINT 'All tables have been safely cleansed and reseeded with uniform data.';
PRINT 'New naming convention applied:';
PRINT '  - Buildings: LocationCode-B##';
PRINT '  - Floors: LocationCode-BuildingCode-F##';
PRINT '  - Rooms: LocationCode-BuildingCode-FloorCode-R##';
PRINT '  - Assets: LocationCode-BuildingCode-FloorCode-RoomCode-TYPE##';
PRINT '';

GO

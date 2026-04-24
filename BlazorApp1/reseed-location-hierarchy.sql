-- ============================================
-- LOCATION HIERARCHY CLEANSE AND RESEED SCRIPT
-- ============================================
-- Database: CafmDb
-- Purpose: Truncate and reseed location hierarchy with cascading prefix convention
-- Order: Assets -> Rooms -> Floors -> Buildings -> Locations (delete child-first, parent-last)
-- Reseed: Locations -> Buildings -> Floors -> Rooms -> Assets (create parent-first, child-last)
-- ============================================

USE [CafmDb];
GO

-- ============================================
-- TRANSACTION START
-- ============================================
BEGIN TRANSACTION;
BEGIN TRY

PRINT 'Starting location hierarchy cleanse and reseed...';
PRINT '';

-- ============================================
-- STEP 1: CLEANSE DATA (delete child-first)
-- ============================================

PRINT 'Step 1: Cleansing existing data...';

-- Delete Assets (grandchild)
DELETE FROM Assets;
PRINT 'Assets deleted: ' + CAST(@@ROWCOUNT AS VARCHAR);

-- Delete Rooms (child)
DELETE FROM Rooms;
PRINT 'Rooms deleted: ' + CAST(@@ROWCOUNT AS VARCHAR);

-- Delete Floors (parent)
DELETE FROM Floors;
PRINT 'Floors deleted: ' + CAST(@@ROWCOUNT AS VARCHAR);

-- Delete Buildings (grandparent)
DELETE FROM Buildings;
PRINT 'Buildings deleted: ' + CAST(@@ROWCOUNT AS VARCHAR);

-- Delete Locations (super grandparent)
DELETE FROM Locations;
PRINT 'Locations deleted: ' + CAST(@@ROWCOUNT AS VARCHAR);

PRINT '';

-- ============================================
-- STEP 2: RESEED IDENTITY COLUMNS
-- ============================================

PRINT 'Step 2: Reseeding identity columns...';

DBCC CHECKIDENT('Assets', RESEED, 0);
DBCC CHECKIDENT('Rooms', RESEED, 0);
DBCC CHECKIDENT('Floors', RESEED, 0);
DBCC CHECKIDENT('Buildings', RESEED, 0);
DBCC CHECKIDENT('Locations', RESEED, 0);

PRINT 'Identity columns reseeded.';
PRINT '';

-- ============================================
-- STEP 3: RESEED LOCATIONS (10 locations)
-- ============================================

PRINT 'Step 3: Seeding Locations (10)...';

INSERT INTO Locations (LocationCode, Name, Description, Address, City, State, ZipCode, Country, IsActive, CreatedDate, ModifiedDate)
VALUES 
('LOC-01', 'Central Campus', 'Main administrative and academic hub', '123 University Drive', 'Metropolis', 'NY', '10001', 'USA', 1, GETDATE(), GETDATE()),
('LOC-02', 'East Campus', 'Research and development facilities', '456 Innovation Blvd', 'Metropolis', 'NY', '10002', 'USA', 1, GETDATE(), GETDATE()),
('LOC-03', 'West Campus', 'Athletic and recreational facilities', '789 Sports Avenue', 'Metropolis', 'NY', '10003', 'USA', 1, GETDATE(), GETDATE()),
('LOC-04', 'North Campus', 'Student housing and residential services', '321 Dormitory Road', 'Metropolis', 'NY', '10004', 'USA', 1, GETDATE(), GETDATE()),
('LOC-05', 'South Campus', 'Medical and health sciences center', '654 Health Way', 'Metropolis', 'NY', '10005', 'USA', 1, GETDATE(), GETDATE()),
('LOC-06', 'Downtown Annex', 'Executive offices and conference center', '987 Business Park', 'Metropolis', 'NY', '10006', 'USA', 1, GETDATE(), GETDATE()),
('LOC-07', 'Industrial Park', 'Engineering and manufacturing labs', '147 Tech Drive', 'Metropolis', 'NY', '10007', 'USA', 1, GETDATE(), GETDATE()),
('LOC-08', 'Arts District', 'Creative arts and performance venues', '258 Gallery Street', 'Metropolis', 'NY', '10008', 'USA', 1, GETDATE(), GETDATE()),
('LOC-09', 'Science Complex', 'Advanced research laboratories', '369 Discovery Lane', 'Metropolis', 'NY', '10009', 'USA', 1, GETDATE(), GETDATE()),
('LOC-10', 'Technology Center', 'IT and computing infrastructure', '741 Silicon Road', 'Metropolis', 'NY', '10010', 'USA', 1, GETDATE(), GETDATE());

PRINT 'Locations seeded: ' + CAST(@@ROWCOUNT AS VARCHAR);
PRINT '';

-- ============================================
-- STEP 4: RESEED BUILDINGS (10 per location = 100 total)
-- ============================================

PRINT 'Step 4: Seeding Buildings (10 per location)...';

-- Building name templates for variety
DECLARE @BuildingNames TABLE (NameTemplate NVARCHAR(100));
INSERT INTO @BuildingNames VALUES 
('Administration Building'),
('Academic Hall'),
('Research Center'),
('Library Complex'),
('Student Center'),
('Laboratory Building'),
('Conference Facility'),
('Technology Hub'),
('Innovation Center'),
('Service Building');

-- Insert buildings for each location
INSERT INTO Buildings (BuildingCode, Name, Description, LocationId, IsActive, CreatedDate, ModifiedDate)
SELECT 
    l.LocationCode + '-B' + RIGHT('0' + CAST(n.n AS VARCHAR), 2) AS BuildingCode,
    bn.NameTemplate + ' ' + CAST(n.n AS VARCHAR) AS Name,
    bn.NameTemplate + ' located at ' + l.Name AS Description,
    l.Id AS LocationId,
    1 AS IsActive,
    GETDATE() AS CreatedDate,
    GETDATE() AS ModifiedDate
FROM Locations l
CROSS JOIN (SELECT ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) as n FROM (VALUES (1),(2),(3),(4),(5),(6),(7),(8),(9),(10)) AS x(n)) n
CROSS JOIN @BuildingNames bn
WHERE n.n <= 10;

PRINT 'Buildings seeded: ' + CAST(@@ROWCOUNT AS VARCHAR);
PRINT '';

-- ============================================
-- STEP 5: RESEED FLOORS (10 per building = 1000 total)
-- ============================================

PRINT 'Step 5: Seeding Floors (10 per building)...';

INSERT INTO Floors (FloorCode, Name, Description, BuildingId, IsActive, CreatedDate, ModifiedDate)
SELECT 
    b.BuildingCode + '-F' + RIGHT('0' + CAST(n.n AS VARCHAR), 2) AS FloorCode,
    'Floor ' + CAST(n.n AS VARCHAR) AS Name,
    'Level ' + CAST(n.n AS VARCHAR) + ' of ' + b.Name AS Description,
    b.Id AS BuildingId,
    1 AS IsActive,
    GETDATE() AS CreatedDate,
    GETDATE() AS ModifiedDate
FROM Buildings b
CROSS JOIN (SELECT ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) as n FROM (VALUES (1),(2),(3),(4),(5),(6),(7),(8),(9),(10)) AS x(n)) n
WHERE n.n <= 10;

PRINT 'Floors seeded: ' + CAST(@@ROWCOUNT AS VARCHAR);
PRINT '';

-- ============================================
-- STEP 6: RESEED ROOMS (10 per floor = 10000 total)
-- ============================================

PRINT 'Step 6: Seeding Rooms (10 per floor)...';

-- Room type templates for variety
DECLARE @RoomTypes TABLE (TypeCode NVARCHAR(10), TypeName NVARCHAR(50));
INSERT INTO @RoomTypes VALUES 
('OFF', 'Office'),
('MTG', 'Meeting Room'),
('LAB', 'Laboratory'),
('CLS', 'Classroom'),
('STR', 'Storage'),
('RST', 'Restroom'),
('CAF', 'Cafeteria'),
('GYM', 'Gymnasium'),
('AUD', 'Auditorium'),
('LBY', 'Library');

INSERT INTO Rooms (RoomCode, Name, Description, FloorId, IsActive, CreatedDate, ModifiedDate)
SELECT 
    f.FloorCode + '-R' + RIGHT('0' + CAST(n.n AS VARCHAR), 2) AS RoomCode,
    rt.TypeName + ' ' + CAST(n.n AS VARCHAR) AS Name,
    rt.TypeName + ' on ' + f.Name + ' of ' + b.Name AS Description,
    f.Id AS FloorId,
    1 AS IsActive,
    GETDATE() AS CreatedDate,
    GETDATE() AS ModifiedDate
FROM Floors f
INNER JOIN Buildings b ON f.BuildingId = b.Id
CROSS JOIN (SELECT ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) as n FROM (VALUES (1),(2),(3),(4),(5),(6),(7),(8),(9),(10)) AS x(n)) n
CROSS JOIN @RoomTypes rt
WHERE n.n <= 10;

PRINT 'Rooms seeded: ' + CAST(@@ROWCOUNT AS VARCHAR);
PRINT '';

-- ============================================
-- STEP 7: RESEED ASSETS (10 per room = 100000 total)
-- ============================================

PRINT 'Step 7: Seeding Assets (10 per room)...';

-- Asset type templates for variety
DECLARE @AssetTypes TABLE (TypeCode NVARCHAR(10), TypeName NVARCHAR(50));
INSERT INTO @AssetTypes VALUES 
('HVAC', 'HVAC System'),
('MEP', 'Mechanical Equipment'),
('CIV', 'Civil Infrastructure'),
('ELEC', 'Electrical System'),
('FIRE', 'Fire Safety'),
('PLMB', 'Plumbing'),
('SEC', 'Security System'),
('IT', 'IT Equipment'),
('LIFT', 'Elevator/Lift'),
('OTH', 'Other Equipment');

-- Insert assets with varied types across rooms
INSERT INTO Assets (AssetCode, AssetName, Description, RoomId, IsActive, CreatedDate, ModifiedDate)
SELECT 
    r.RoomCode + '-' + at.TypeCode + RIGHT('0' + CAST(n.n AS VARCHAR), 2) AS AssetCode,
    at.TypeName + ' ' + CAST(n.n AS VARCHAR) AS AssetName,
    at.TypeName + ' in ' + r.Name + ' on ' + f.Name + ' of ' + b.Name AS Description,
    r.Id AS RoomId,
    1 AS IsActive,
    GETDATE() AS CreatedDate,
    GETDATE() AS ModifiedDate
FROM Rooms r
INNER JOIN Floors f ON r.FloorId = f.Id
INNER JOIN Buildings b ON f.BuildingId = b.Id
CROSS JOIN (SELECT ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) as n FROM (VALUES (1),(2),(3),(4),(5),(6),(7),(8),(9),(10)) AS x(n)) n
CROSS JOIN @AssetTypes at
WHERE n.n <= 10;

PRINT 'Assets seeded: ' + CAST(@@ROWCOUNT AS VARCHAR);
PRINT '';

-- ============================================
-- STEP 8: VERIFICATION
-- ============================================

PRINT 'Step 8: Verifying data integrity...';
PRINT '';

PRINT '--- Record Counts ---';
SELECT 'Locations' as TableName, COUNT(*) as RecordCount FROM Locations
UNION ALL
SELECT 'Buildings', COUNT(*) FROM Buildings
UNION ALL
SELECT 'Floors', COUNT(*) FROM Floors
UNION ALL
SELECT 'Rooms', COUNT(*) FROM Rooms
UNION ALL
SELECT 'Assets', COUNT(*) FROM Assets;

PRINT '';
PRINT '--- Sample Hierarchy (first record at each level) ---';
PRINT 'Locations:';
SELECT TOP 1 Id, LocationCode, Name FROM Locations ORDER BY Id;

PRINT 'Buildings:';
SELECT TOP 1 b.Id, b.BuildingCode, b.Name, l.LocationCode 
FROM Buildings b 
INNER JOIN Locations l ON b.LocationId = l.Id 
ORDER BY b.Id;

PRINT 'Floors:';
SELECT TOP 1 f.Id, f.FloorCode, f.Name, b.BuildingCode 
FROM Floors f 
INNER JOIN Buildings b ON f.BuildingId = b.Id 
ORDER BY f.Id;

PRINT 'Rooms:';
SELECT TOP 1 r.Id, r.RoomCode, r.Name, f.FloorCode 
FROM Rooms r 
INNER JOIN Floors f ON r.FloorId = f.Id 
ORDER BY r.Id;

PRINT 'Assets:';
SELECT TOP 1 a.Id, a.AssetCode, a.AssetName, r.RoomCode 
FROM Assets a 
INNER JOIN Rooms r ON a.RoomId = r.Id 
ORDER BY a.Id;

PRINT '';
PRINT '--- Hierarchy Integrity Check ---';
PRINT 'Buildings with correct Location prefix:';
SELECT COUNT(*) as Count
FROM Buildings b
JOIN Locations l ON b.LocationId = l.Id
WHERE b.BuildingCode LIKE l.LocationCode + '-B%';

PRINT 'Floors with correct Building prefix:';
SELECT COUNT(*) as Count
FROM Floors f
JOIN Buildings b ON f.BuildingId = b.Id
WHERE f.FloorCode LIKE b.BuildingCode + '-F%';

PRINT 'Rooms with correct Floor prefix:';
SELECT COUNT(*) as Count
FROM Rooms r
JOIN Floors f ON r.FloorId = f.Id
WHERE r.RoomCode LIKE f.FloorCode + '-R%';

PRINT 'Assets with correct Room prefix:';
SELECT COUNT(*) as Count
FROM Assets a
JOIN Rooms r ON a.RoomId = r.Id
WHERE a.AssetCode LIKE r.RoomCode + '-%';

PRINT '';
PRINT '============================================';
PRINT 'LOCATION HIERARCHY RESEED COMPLETE SUCCESSFULLY';
PRINT '============================================';
PRINT '';
PRINT 'Summary:';
PRINT '- 10 Locations seeded';
PRINT '- 100 Buildings seeded (10 per location)';
PRINT '- 1,000 Floors seeded (10 per building)';
PRINT '- 10,000 Rooms seeded (10 per floor)';
PRINT '- 100,000 Assets seeded (10 per room)';
PRINT '';

-- ============================================
-- COMMIT TRANSACTION
-- ============================================
COMMIT TRANSACTION;

END TRY
BEGIN CATCH
    -- ============================================
    -- ERROR HANDLING - ROLLBACK TRANSACTION
    -- ============================================
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;

    PRINT '';
    PRINT '============================================';
    PRINT 'ERROR OCCURRED - TRANSACTION ROLLED BACK';
    PRINT '============================================';
    PRINT '';
    PRINT 'Error Message: ' + ERROR_MESSAGE();
    PRINT 'Error Severity: ' + CAST(ERROR_SEVERITY() AS VARCHAR);
    PRINT 'Error State: ' + CAST(ERROR_STATE() AS VARCHAR);
    PRINT 'Error Line: ' + CAST(ERROR_LINE() AS VARCHAR);
    PRINT '';

    -- Re-throw the error to ensure it's reported
    THROW;
END CATCH;

GO

PRINT 'Script execution completed.';
GO

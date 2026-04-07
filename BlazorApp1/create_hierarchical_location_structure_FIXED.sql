-- =====================================================
-- Hierarchical Location Structure Migration (FIXED)
-- Updates existing Floors table, Creates Rooms & Assets
-- Updates: WorkOrders table with new FK columns
-- =====================================================

BEGIN TRANSACTION;

-- 1. Update existing Floors table to add BuildingId
PRINT 'Updating Floors table...';

-- Check if BuildingId column exists
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[floors]') AND name = 'BuildingId')
BEGIN
    ALTER TABLE [dbo].[floors] ADD [BuildingId] INT NULL;
    PRINT 'Added BuildingId column to Floors';
END
ELSE
BEGIN
    PRINT 'BuildingId column already exists in Floors';
END
GO

-- Check if CreatedDate column exists
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[floors]') AND name = 'CreatedDate')
BEGIN
    ALTER TABLE [dbo].[floors] ADD [CreatedDate] DATETIME2 NOT NULL DEFAULT GETUTCDATE();
    PRINT 'Added CreatedDate column to Floors';
END
ELSE
BEGIN
    PRINT 'CreatedDate column already exists in Floors';
END
GO

-- Check if ModifiedDate column exists
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[floors]') AND name = 'ModifiedDate')
BEGIN
    ALTER TABLE [dbo].[floors] ADD [ModifiedDate] DATETIME2 NULL;
    PRINT 'Added ModifiedDate column to Floors';
END
ELSE
BEGIN
    PRINT 'ModifiedDate column already exists in Floors';
END
GO

-- Add Foreign Key constraint to Floors
IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_Floors_Buildings_BuildingId')
BEGIN
    -- First, update any NULL BuildingId values to a default (assuming Building Id=1 exists)
    UPDATE [dbo].[floors] SET BuildingId = 1 WHERE BuildingId IS NULL;
    
    -- Make BuildingId NOT NULL
    ALTER TABLE [dbo].[floors] ALTER COLUMN BuildingId INT NOT NULL;
    
    -- Add FK constraint
    ALTER TABLE [dbo].[floors]
    ADD CONSTRAINT [FK_Floors_Buildings_BuildingId] FOREIGN KEY ([BuildingId])
        REFERENCES [dbo].[Buildings] ([Id]) ON DELETE NO ACTION;
    
    PRINT 'Added FK constraint FK_Floors_Buildings_BuildingId';
END
ELSE
BEGIN
    PRINT 'FK constraint FK_Floors_Buildings_BuildingId already exists';
END
GO

-- Create index on BuildingId
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Floors_BuildingId')
BEGIN
    CREATE INDEX [IX_Floors_BuildingId] ON [dbo].[floors] ([BuildingId]);
    PRINT 'Created index IX_Floors_BuildingId';
END
ELSE
BEGIN
    PRINT 'Index IX_Floors_BuildingId already exists';
END
GO

-- 2. Create Rooms Table
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Rooms]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Rooms] (
        [Id] INT IDENTITY(1,1) NOT NULL,
        [Name] NVARCHAR(200) NOT NULL,
        [FloorId] INT NOT NULL,
        [CreatedDate] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        [ModifiedDate] DATETIME2 NULL,
        CONSTRAINT [PK_Rooms] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Rooms_Floors_FloorId] FOREIGN KEY ([FloorId]) 
            REFERENCES [dbo].[floors] ([Id]) ON DELETE NO ACTION
    );

    CREATE INDEX [IX_Rooms_FloorId] ON [dbo].[Rooms] ([FloorId]);
    PRINT 'Created Rooms table';
END
ELSE
BEGIN
    PRINT 'Rooms table already exists';
END
GO

-- 3. Create Assets Table
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Assets]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Assets] (
        [Id] INT IDENTITY(1,1) NOT NULL,
        [AssetCode] NVARCHAR(100) NOT NULL,
        [AssetName] NVARCHAR(200) NOT NULL,
        [RoomId] INT NOT NULL,
        [CreatedDate] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        [ModifiedDate] DATETIME2 NULL,
        CONSTRAINT [PK_Assets] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Assets_Rooms_RoomId] FOREIGN KEY ([RoomId]) 
            REFERENCES [dbo].[Rooms] ([Id]) ON DELETE NO ACTION
    );

    CREATE INDEX [IX_Assets_RoomId] ON [dbo].[Assets] ([RoomId]);
    CREATE INDEX [IX_Assets_AssetCode] ON [dbo].[Assets] ([AssetCode]);
    PRINT 'Created Assets table';
END
ELSE
BEGIN
    PRINT 'Assets table already exists';
END
GO

-- 4. Add new columns to WorkOrders table
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[WorkOrders]') AND name = 'FloorId')
BEGIN
    ALTER TABLE [dbo].[WorkOrders] ADD [FloorId] INT NULL;
    PRINT 'Added FloorId column to WorkOrders';
END
ELSE
BEGIN
    PRINT 'FloorId column already exists in WorkOrders';
END
GO

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[WorkOrders]') AND name = 'RoomId')
BEGIN
    ALTER TABLE [dbo].[WorkOrders] ADD [RoomId] INT NULL;
    PRINT 'Added RoomId column to WorkOrders';
END
ELSE
BEGIN
    PRINT 'RoomId column already exists in WorkOrders';
END
GO

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[WorkOrders]') AND name = 'AssetId')
BEGIN
    ALTER TABLE [dbo].[WorkOrders] ADD [AssetId] INT NULL;
    PRINT 'Added AssetId column to WorkOrders';
END
ELSE
BEGIN
    PRINT 'AssetId column already exists in WorkOrders';
END
GO

-- 5. Add Foreign Key Constraints to WorkOrders
IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_WorkOrders_Floors_FloorId')
BEGIN
    ALTER TABLE [dbo].[WorkOrders]
    ADD CONSTRAINT [FK_WorkOrders_Floors_FloorId] FOREIGN KEY ([FloorId])
        REFERENCES [dbo].[floors] ([Id]) ON DELETE NO ACTION;
    PRINT 'Added FK constraint FK_WorkOrders_Floors_FloorId';
END
ELSE
BEGIN
    PRINT 'FK constraint FK_WorkOrders_Floors_FloorId already exists';
END
GO

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_WorkOrders_Rooms_RoomId')
BEGIN
    ALTER TABLE [dbo].[WorkOrders]
    ADD CONSTRAINT [FK_WorkOrders_Rooms_RoomId] FOREIGN KEY ([RoomId])
        REFERENCES [dbo].[Rooms] ([Id]) ON DELETE NO ACTION;
    PRINT 'Added FK constraint FK_WorkOrders_Rooms_RoomId';
END
ELSE
BEGIN
    PRINT 'FK constraint FK_WorkOrders_Rooms_RoomId already exists';
END
GO

IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_WorkOrders_Assets_AssetId')
BEGIN
    ALTER TABLE [dbo].[WorkOrders]
    ADD CONSTRAINT [FK_WorkOrders_Assets_AssetId] FOREIGN KEY ([AssetId])
        REFERENCES [dbo].[Assets] ([Id]) ON DELETE NO ACTION;
    PRINT 'Added FK constraint FK_WorkOrders_Assets_AssetId';
END
ELSE
BEGIN
    PRINT 'FK constraint FK_WorkOrders_Assets_AssetId already exists';
END
GO

-- 6. Seed Sample Data for Testing
PRINT 'Seeding sample data...';

-- Clear existing sample floors if any
DELETE FROM [dbo].[floors] WHERE Id BETWEEN 100 AND 200;

-- Sample Floors (using high IDs to avoid conflicts)
IF NOT EXISTS (SELECT * FROM [dbo].[floors] WHERE Id >= 100)
BEGIN
    SET IDENTITY_INSERT [dbo].[floors] ON;
    
    INSERT INTO [dbo].[floors] ([Id], [Name], [BuildingId], [CreatedDate])
    VALUES 
        (101, 'Ground Floor', 1, GETUTCDATE()),
        (102, 'First Floor', 1, GETUTCDATE()),
        (103, 'Second Floor', 1, GETUTCDATE()),
        (104, 'Ground Floor', 2, GETUTCDATE()),
        (105, 'First Floor', 2, GETUTCDATE()),
        (106, 'Basement', 3, GETUTCDATE()),
        (107, 'Ground Floor', 3, GETUTCDATE());
    
    SET IDENTITY_INSERT [dbo].[floors] OFF;
    PRINT 'Seeded sample Floors data';
END
ELSE
BEGIN
    PRINT 'Sample Floors data already exists';
END
GO

-- Sample Rooms
IF NOT EXISTS (SELECT * FROM [dbo].[Rooms])
BEGIN
    SET IDENTITY_INSERT [dbo].[Rooms] ON;
    
    INSERT INTO [dbo].[Rooms] ([Id], [Name], [FloorId], [CreatedDate])
    VALUES 
        (1, 'Room 101', 101, GETUTCDATE()),
        (2, 'Room 102', 101, GETUTCDATE()),
        (3, 'Room 103', 101, GETUTCDATE()),
        (4, 'Room 201', 102, GETUTCDATE()),
        (5, 'Room 202', 102, GETUTCDATE()),
        (6, 'Room 301', 103, GETUTCDATE()),
        (7, 'Lab A', 104, GETUTCDATE()),
        (8, 'Lab B', 104, GETUTCDATE()),
        (9, 'Conference Room', 105, GETUTCDATE()),
        (10, 'Storage', 106, GETUTCDATE());
    
    SET IDENTITY_INSERT [dbo].[Rooms] OFF;
    PRINT 'Seeded sample Rooms data';
END
ELSE
BEGIN
    PRINT 'Sample Rooms data already exists';
END
GO

-- Sample Assets
IF NOT EXISTS (SELECT * FROM [dbo].[Assets])
BEGIN
    SET IDENTITY_INSERT [dbo].[Assets] ON;
    
    INSERT INTO [dbo].[Assets] ([Id], [AssetCode], [AssetName], [RoomId], [CreatedDate])
    VALUES 
        (1, 'AC-101-001', 'Air Conditioner Unit', 1, GETUTCDATE()),
        (2, 'PC-101-001', 'Desktop Computer', 1, GETUTCDATE()),
        (3, 'AC-102-001', 'Air Conditioner Unit', 2, GETUTCDATE()),
        (4, 'PR-102-001', 'Network Printer', 2, GETUTCDATE()),
        (5, 'AC-201-001', 'Air Conditioner Unit', 4, GETUTCDATE()),
        (6, 'PC-201-001', 'Desktop Computer', 4, GETUTCDATE()),
        (7, 'EQ-LABA-001', 'Lab Equipment', 7, GETUTCDATE()),
        (8, 'EQ-LABA-002', 'Microscope', 7, GETUTCDATE()),
        (9, 'PROJ-CONF-001', 'Projector', 9, GETUTCDATE()),
        (10, 'AC-CONF-001', 'Air Conditioner Unit', 9, GETUTCDATE());
    
    SET IDENTITY_INSERT [dbo].[Assets] OFF;
    PRINT 'Seeded sample Assets data';
END
ELSE
BEGIN
    PRINT 'Sample Assets data already exists';
END
GO

COMMIT TRANSACTION;
PRINT 'Hierarchical Location Structure Migration Completed Successfully';
GO

-- Verification Queries
PRINT '';
PRINT '=== VERIFICATION ===';
PRINT 'Floors count: ';
SELECT COUNT(*) AS FloorCount FROM [dbo].[floors];

PRINT 'Rooms count: ';
SELECT COUNT(*) AS RoomCount FROM [dbo].[Rooms];

PRINT 'Assets count: ';
SELECT COUNT(*) AS AssetCount FROM [dbo].[Assets];

PRINT '';
PRINT 'Sample hierarchy:';
SELECT 
    b.Name AS Building,
    f.Name AS Floor,
    r.Name AS Room,
    a.AssetCode,
    a.AssetName
FROM [dbo].[Buildings] b
INNER JOIN [dbo].[floors] f ON b.Id = f.BuildingId
INNER JOIN [dbo].[Rooms] r ON f.Id = r.FloorId
INNER JOIN [dbo].[Assets] a ON r.Id = a.RoomId
WHERE f.Id >= 100
ORDER BY b.Name, f.Name, r.Name, a.AssetCode;

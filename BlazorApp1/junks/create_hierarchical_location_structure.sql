-- =====================================================
-- Hierarchical Location Structure Migration
-- Creates: Floors, Rooms, Assets tables
-- Updates: WorkOrders table with new FK columns
-- =====================================================

BEGIN TRANSACTION;

-- 1. Create Floors Table
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Floors]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Floors] (
        [Id] INT IDENTITY(1,1) NOT NULL,
        [Name] NVARCHAR(200) NOT NULL,
        [BuildingId] INT NOT NULL,
        [CreatedDate] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        [ModifiedDate] DATETIME2 NULL,
        CONSTRAINT [PK_Floors] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Floors_Buildings_BuildingId] FOREIGN KEY ([BuildingId]) 
            REFERENCES [dbo].[Buildings] ([Id]) ON DELETE NO ACTION
    );

    CREATE INDEX [IX_Floors_BuildingId] ON [dbo].[Floors] ([BuildingId]);
    PRINT 'Created Floors table';
END
ELSE
BEGIN
    PRINT 'Floors table already exists';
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
            REFERENCES [dbo].[Floors] ([Id]) ON DELETE NO ACTION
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
        REFERENCES [dbo].[Floors] ([Id]) ON DELETE NO ACTION;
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
-- Sample Floors
IF NOT EXISTS (SELECT * FROM [dbo].[Floors])
BEGIN
    SET IDENTITY_INSERT [dbo].[Floors] ON;
    
    INSERT INTO [dbo].[Floors] ([Id], [Name], [BuildingId], [CreatedDate])
    VALUES 
        (1, 'Ground Floor', 1, GETUTCDATE()),
        (2, 'First Floor', 1, GETUTCDATE()),
        (3, 'Second Floor', 1, GETUTCDATE()),
        (4, 'Ground Floor', 2, GETUTCDATE()),
        (5, 'First Floor', 2, GETUTCDATE()),
        (6, 'Basement', 3, GETUTCDATE()),
        (7, 'Ground Floor', 3, GETUTCDATE());
    
    SET IDENTITY_INSERT [dbo].[Floors] OFF;
    PRINT 'Seeded sample Floors data';
END
GO

-- Sample Rooms
IF NOT EXISTS (SELECT * FROM [dbo].[Rooms])
BEGIN
    SET IDENTITY_INSERT [dbo].[Rooms] ON;
    
    INSERT INTO [dbo].[Rooms] ([Id], [Name], [FloorId], [CreatedDate])
    VALUES 
        (1, 'Room 101', 1, GETUTCDATE()),
        (2, 'Room 102', 1, GETUTCDATE()),
        (3, 'Room 103', 1, GETUTCDATE()),
        (4, 'Room 201', 2, GETUTCDATE()),
        (5, 'Room 202', 2, GETUTCDATE()),
        (6, 'Room 301', 3, GETUTCDATE()),
        (7, 'Lab A', 4, GETUTCDATE()),
        (8, 'Lab B', 4, GETUTCDATE()),
        (9, 'Conference Room', 5, GETUTCDATE()),
        (10, 'Storage', 6, GETUTCDATE());
    
    SET IDENTITY_INSERT [dbo].[Rooms] OFF;
    PRINT 'Seeded sample Rooms data';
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
GO

COMMIT TRANSACTION;
PRINT 'Hierarchical Location Structure Migration Completed Successfully';
GO

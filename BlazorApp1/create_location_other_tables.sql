-- Create dbo.charge_period_types table if it doesn't exist
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[charge_period_types]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[charge_period_types] (
        [Id] INT PRIMARY KEY IDENTITY(1,1),
        [Name] NVARCHAR(100) NOT NULL,
        [IsActive] BIT NOT NULL DEFAULT 1
    );

    -- Seed data
    INSERT INTO [dbo].[charge_period_types] ([Name], [IsActive])
    VALUES ('Per Hour', 1), ('Per Day', 1), ('Per Month', 1), ('Per Year', 1);
END
GO

-- Create dbo.location_other table
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[location_other]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[location_other] (
        [Id] INT PRIMARY KEY IDENTITY(1,1),
        [LocationId] INT NOT NULL UNIQUE,

        -- USER DEFINED FIELDS SECTION
        [IsAV] BIT NOT NULL DEFAULT 0,
        [IsVideoConf] BIT NOT NULL DEFAULT 0,
        [IsTeleConf] BIT NOT NULL DEFAULT 0,
        [IsCatering] BIT NOT NULL DEFAULT 0,
        [HasWindow] BIT NOT NULL DEFAULT 0,
        [HasITFacilities] BIT NOT NULL DEFAULT 0,
        [HasDisabledAccess] BIT NOT NULL DEFAULT 0,

        -- CHARGES SECTION
        [NetUsableSpace] DECIMAL(18,2) NULL,
        [ServiceCharge] DECIMAL(18,2) NULL,
        [Rate] DECIMAL(18,2) NULL,
        [PerId] INT NULL,
        [CostCentreId] INT NULL,

        -- BIM / GIS SECTION
        [Latitude] DECIMAL(10,6) NULL,
        [Longitude] DECIMAL(10,6) NULL,
        [Elevation] DECIMAL(10,2) NULL,
        [CeilingHeight] DECIMAL(10,2) NULL,
        [ExternalSystem] NVARCHAR(200) NULL,
        [ExternalObject] NVARCHAR(200) NULL,
        [ExternalIdentifier] NVARCHAR(200) NULL,
        [GISReference] NVARCHAR(200) NULL,

        -- AUDIT
        [CreatedDate] DATETIME2 DEFAULT GETUTCDATE(),
        [ModifiedDate] DATETIME2 NULL,

        -- CONSTRAINTS
        CONSTRAINT [FK_location_other_locations] FOREIGN KEY ([LocationId]) REFERENCES [dbo].[locations]([Id]),
        CONSTRAINT [FK_location_other_charge_period_types] FOREIGN KEY ([PerId]) REFERENCES [dbo].[charge_period_types]([Id]),
        CONSTRAINT [FK_location_other_costcentres] FOREIGN KEY ([CostCentreId]) REFERENCES [dbo].[costcentres]([Id])
    );
END
GO

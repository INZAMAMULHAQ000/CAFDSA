-- BUILDINGS MODULE ARCHITECTURE (CONSOLIDATED)
-- Drop existing child tables to rebuild them correctly
IF EXISTS (SELECT * FROM sys.tables WHERE name = 'building_general') DROP TABLE dbo.building_general;
IF EXISTS (SELECT * FROM sys.tables WHERE name = 'building_details') DROP TABLE dbo.building_details;
IF EXISTS (SELECT * FROM sys.tables WHERE name = 'building_geographic') DROP TABLE dbo.building_geographic;
IF EXISTS (SELECT * FROM sys.tables WHERE name = 'building_other') DROP TABLE dbo.building_other;
IF EXISTS (SELECT * FROM sys.tables WHERE name = 'building_notes') DROP TABLE dbo.building_notes;

-- Drop new lookup tables if they exist
IF EXISTS (SELECT * FROM sys.tables WHERE name = 'building_complexes') DROP TABLE dbo.building_complexes;
IF EXISTS (SELECT * FROM sys.tables WHERE name = 'time_zone_lookups') DROP TABLE dbo.time_zone_lookups;
IF EXISTS (SELECT * FROM sys.tables WHERE name = 'building_types') DROP TABLE dbo.building_types;
IF EXISTS (SELECT * FROM sys.tables WHERE name = 'building_clients') DROP TABLE dbo.building_clients;
IF EXISTS (SELECT * FROM sys.tables WHERE name = 'building_branches') DROP TABLE dbo.building_branches;

-- Create Lookup Tables
CREATE TABLE dbo.building_complexes (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(255) NOT NULL
);

CREATE TABLE dbo.time_zone_lookups (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(255) NOT NULL,
    Offset NVARCHAR(50) NULL
);

CREATE TABLE dbo.building_types (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(255) NOT NULL
);

CREATE TABLE dbo.building_clients (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(255) NOT NULL
);

CREATE TABLE dbo.building_branches (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(255) NOT NULL
);

-- Seed Lookup Tables
INSERT INTO dbo.building_complexes (Name) VALUES ('North Campus'), ('South Industrial Park'), ('City Center Plaza');
INSERT INTO dbo.time_zone_lookups (Name, Offset) VALUES ('GST - (GMT+4) Gulf Standard Time', '+04:00'), ('GMT - Greenwich Mean Time', '+00:00'), ('EST - Eastern Standard Time', '-05:00');
INSERT INTO dbo.building_types (Name) VALUES ('Office'), ('Warehouse'), ('Retail'), ('Laboratory');
INSERT INTO dbo.building_clients (Name) VALUES ('Global Corp'), ('Local Govt'), ('Private Owner');
INSERT INTO dbo.building_branches (Name) VALUES ('Dubai Main'), ('London North'), ('New York East');

-- Consolidate everything into building_general
CREATE TABLE dbo.building_general (
    Id INT PRIMARY KEY IDENTITY(1,1),
    BuildingId INT NOT NULL UNIQUE,
    
    -- GENERAL BUILDING INFORMATION
    ComplexId INT NULL,
    TimeZoneId INT NULL,
    Address NVARCHAR(1000) NULL,
    Freeholder NVARCHAR(255) NULL,
    IsDeliveryAddress BIT NOT NULL DEFAULT 0,
    BuildingTypeId INT NULL,
    ClientId INT NULL,
    BranchId INT NULL,
    Postcode NVARCHAR(20) NULL,
    HasDisabledAccess BIT NOT NULL DEFAULT 0,
    Country NVARCHAR(100) NULL,
    SchedulingAddTime TIME NULL,
    CalendarId INT NULL,
    LackOfNetworkCoverage BIT NOT NULL DEFAULT 0,
    
    -- PROPERTY DETAILS
    PurchasePrice DECIMAL(18,2) NULL,
    PurchaseDate DATETIME2 NULL,
    PropertyValue DECIMAL(18,2) NULL,
    InsuranceValue DECIMAL(18,2) NULL,
    BuildingInsurer NVARCHAR(255) NULL,
    OccupancyType NVARCHAR(100) NULL,
    NoOfFloors INT NULL,
    NoOfOccupiedFloors INT NULL,
    IsListedBuilding BIT NOT NULL DEFAULT 0,
    CostCentreId INT NULL,
    OpenFrom TIME NULL,
    OpenTo TIME NULL,
    
    -- OPERATION DAYS
    Monday BIT NOT NULL DEFAULT 0,
    Tuesday BIT NOT NULL DEFAULT 0,
    Wednesday BIT NOT NULL DEFAULT 0,
    Thursday BIT NOT NULL DEFAULT 0,
    Friday BIT NOT NULL DEFAULT 0,
    Saturday BIT NOT NULL DEFAULT 0,
    Sunday BIT NOT NULL DEFAULT 0,
    
    CreatedDate DATETIME2 NOT NULL DEFAULT GETDATE(),
    ModifiedDate DATETIME2 NULL,
    CONSTRAINT FK_building_general_Buildings FOREIGN KEY (BuildingId) REFERENCES dbo.Buildings(Id),
    CONSTRAINT FK_building_general_Complex FOREIGN KEY (ComplexId) REFERENCES dbo.building_complexes(Id),
    CONSTRAINT FK_building_general_TimeZone FOREIGN KEY (TimeZoneId) REFERENCES dbo.time_zone_lookups(Id),
    CONSTRAINT FK_building_general_Type FOREIGN KEY (BuildingTypeId) REFERENCES dbo.building_types(Id),
    CONSTRAINT FK_building_general_Client FOREIGN KEY (ClientId) REFERENCES dbo.building_clients(Id),
    CONSTRAINT FK_building_general_Branch FOREIGN KEY (BranchId) REFERENCES dbo.building_branches(Id)
);

-- Placeholder tables
CREATE TABLE dbo.building_details (
    Id INT PRIMARY KEY IDENTITY(1,1),
    BuildingId INT NOT NULL UNIQUE,
    CreatedDate DATETIME2 NOT NULL DEFAULT GETDATE(),
    ModifiedDate DATETIME2 NULL,
    CONSTRAINT FK_building_details_Buildings FOREIGN KEY (BuildingId) REFERENCES dbo.Buildings(Id)
);

CREATE TABLE dbo.building_geographic (
    Id INT PRIMARY KEY IDENTITY(1,1),
    BuildingId INT NOT NULL UNIQUE,
    CreatedDate DATETIME2 NOT NULL DEFAULT GETDATE(),
    ModifiedDate DATETIME2 NULL,
    CONSTRAINT FK_building_geographic_Buildings FOREIGN KEY (BuildingId) REFERENCES dbo.Buildings(Id)
);

CREATE TABLE dbo.building_other (
    Id INT PRIMARY KEY IDENTITY(1,1),
    BuildingId INT NOT NULL UNIQUE,
    CreatedDate DATETIME2 NOT NULL DEFAULT GETDATE(),
    ModifiedDate DATETIME2 NULL,
    CONSTRAINT FK_building_other_Buildings FOREIGN KEY (BuildingId) REFERENCES dbo.Buildings(Id)
);

CREATE TABLE dbo.building_notes (
    Id INT PRIMARY KEY IDENTITY(1,1),
    BuildingId INT NOT NULL UNIQUE,
    CreatedDate DATETIME2 NOT NULL DEFAULT GETDATE(),
    ModifiedDate DATETIME2 NULL,
    CONSTRAINT FK_building_notes_Buildings FOREIGN KEY (BuildingId) REFERENCES dbo.Buildings(Id)
);

-- Create lookup tables
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'floors')
CREATE TABLE dbo.floors (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(255) NOT NULL
);

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'areas')
CREATE TABLE dbo.areas (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(255) NOT NULL
);

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'calendars')
CREATE TABLE dbo.calendars (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(255) NOT NULL
);

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'locational_status')
CREATE TABLE dbo.locational_status (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(255) NOT NULL
);

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'location_types')
CREATE TABLE dbo.location_types (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(255) NOT NULL
);

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'space_functions')
CREATE TABLE dbo.space_functions (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(255) NOT NULL
);

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'location_conditions')
CREATE TABLE dbo.location_conditions (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(255) NOT NULL
);

-- Create main child table
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'location_general')
CREATE TABLE dbo.location_general (
    Id INT PRIMARY KEY IDENTITY(1,1),
    LocationId INT NOT NULL UNIQUE,
    
    -- DETAILS SECTION
    BuildingId INT NULL,
    FloorId INT NULL,
    Description NVARCHAR(500) NULL,
    AreaId INT NULL,
    Telephone NVARCHAR(50) NULL,
    LocationNumber NVARCHAR(100) NULL,
    Barcode NVARCHAR(100) NULL,
    PowerPoints INT NULL,
    NetworkPoints INT NULL,
    CalendarId INT NULL,
    SchedulingWeight INT NULL,
    
    -- FACILITIES BOOKING SECTION
    Is24Hours BIT NOT NULL DEFAULT 0,
    IsExamCapable BIT NOT NULL DEFAULT 0,
    StartTime TIME NULL,
    FinishTime TIME NULL,
    SetupTimeMinutes INT NULL,
    ClosureTimeMinutes INT NULL,
    StandardSeats INT NULL,
    MaxSeats INT NULL,
    ExamSeats INT NULL,
    LocationUrl NVARCHAR(500) NULL,
    
    -- STATUS & TYPE SECTION
    LocationalStatusId INT NULL,
    LocationTypeId INT NULL,
    SpaceFunctionId INT NULL,
    ConditionId INT NULL,
    IsStockLocation BIT NOT NULL DEFAULT 0,
    IsMobileLocation BIT NOT NULL DEFAULT 0,
    IsStockIssueApprovalRequired BIT NOT NULL DEFAULT 0,
    
    CreatedDate DATETIME2 DEFAULT GETUTCDATE(),
    ModifiedDate DATETIME2 NULL,

    -- FK to parent (Note: handling case-insensitivity of SQL Server)
    CONSTRAINT FK_location_general_locations FOREIGN KEY (LocationId) REFERENCES dbo.Locations(Id)
);

-- Seed lookup data (synchronize with CafmDbContext.cs)
IF NOT EXISTS (SELECT * FROM dbo.floors)
INSERT INTO dbo.floors (Name) VALUES ('Basement'), ('Ground Floor'), ('First Floor'), ('Second Floor');

IF NOT EXISTS (SELECT * FROM dbo.areas)
INSERT INTO dbo.areas (Name) VALUES ('Common Area'), ('Restricted Area'), ('Public Space');

IF NOT EXISTS (SELECT * FROM dbo.calendars)
INSERT INTO dbo.calendars (Name) VALUES ('Academic Calendar'), ('Standard Working Days'), ('24/7 Support');

IF NOT EXISTS (SELECT * FROM dbo.locational_status)
INSERT INTO dbo.locational_status (Name) VALUES ('In Use'), ('Out of Service'), ('Under Maintenance');

IF NOT EXISTS (SELECT * FROM dbo.location_types)
INSERT INTO dbo.location_types (Name) VALUES ('Office'), ('Laboratory'), ('Classroom'), ('Warehouse');

IF NOT EXISTS (SELECT * FROM dbo.space_functions)
INSERT INTO dbo.space_functions (Name) VALUES ('Educational'), ('Administrative'), ('Storage');

IF NOT EXISTS (SELECT * FROM dbo.location_conditions)
INSERT INTO dbo.location_conditions (Name) VALUES ('Excelent'), ('Good'), ('Fair'), ('Poor');
GO

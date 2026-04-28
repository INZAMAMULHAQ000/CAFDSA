-- ====================================================
-- PEOPLE MANAGEMENT SYSTEM - COMPLETE SETUP SCRIPT
-- ====================================================
-- This script creates all tables in the correct order
-- and seeds master data for the People Management system
-- ====================================================

USE [CAFSD];
GO

PRINT 'Starting People Management System Setup...';
GO

-- ====================================================
-- STEP 1: CREATE TABLE People
-- ====================================================
PRINT 'Creating People table...';
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'People')
BEGIN
    CREATE TABLE People (
        PersonId INT PRIMARY KEY IDENTITY(1,1),
        PersonCode VARCHAR(20) UNIQUE NOT NULL,
        Name VARCHAR(150) NOT NULL,
        Email VARCHAR(150),
        Phone VARCHAR(20),
        Emirate VARCHAR(50),
        Address VARCHAR(250),
        Status BIT DEFAULT 1,
        CreatedAt DATETIME DEFAULT GETDATE()
    );

    CREATE INDEX IX_People_PersonCode ON People(PersonCode);
    CREATE INDEX IX_People_Email ON People(Email);
    CREATE INDEX IX_People_Status ON People(Status);
    
    PRINT '✓ People table created successfully';
END
ELSE
    PRINT '⚠ People table already exists';
GO

-- ====================================================
-- STEP 2: CREATE TABLE PersonRoles
-- ====================================================
PRINT 'Creating PersonRoles table...';
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'PersonRoles')
BEGIN
    CREATE TABLE PersonRoles (
        PersonRoleId INT PRIMARY KEY IDENTITY(1,1),
        PersonId INT NOT NULL,
        RoleType VARCHAR(20) NOT NULL,
        
        CONSTRAINT FK_PersonRoles_People FOREIGN KEY (PersonId) 
            REFERENCES People(PersonId) ON DELETE CASCADE,
        
        CONSTRAINT UQ_PersonRoles_PersonId_RoleType UNIQUE(PersonId, RoleType),
        
        CONSTRAINT CK_PersonRoles_RoleType 
            CHECK (RoleType IN ('Customer', 'Employee', 'Vendor'))
    );

    CREATE INDEX IX_PersonRoles_PersonId ON PersonRoles(PersonId);
    CREATE INDEX IX_PersonRoles_RoleType ON PersonRoles(RoleType);
    
    PRINT '✓ PersonRoles table created successfully';
END
ELSE
    PRINT '⚠ PersonRoles table already exists';
GO

-- ====================================================
-- STEP 3: CREATE TABLE EmployeeRoles (MASTER)
-- ====================================================
PRINT 'Creating EmployeeRoles table...';
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'EmployeeRoles')
BEGIN
    CREATE TABLE EmployeeRoles (
        EmployeeRoleId INT PRIMARY KEY IDENTITY(1,1),
        Name VARCHAR(50) NOT NULL UNIQUE
    );

    CREATE INDEX IX_EmployeeRoles_Name ON EmployeeRoles(Name);
    
    PRINT '✓ EmployeeRoles table created successfully';
END
ELSE
    PRINT '⚠ EmployeeRoles table already exists';
GO

-- ====================================================
-- STEP 4: CREATE TABLE Trades (MASTER)
-- ====================================================
PRINT 'Creating Trades table...';
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Trades')
BEGIN
    CREATE TABLE Trades (
        TradeId INT PRIMARY KEY IDENTITY(1,1),
        Name VARCHAR(50) NOT NULL UNIQUE
    );

    CREATE INDEX IX_Trades_Name ON Trades(Name);
    
    PRINT '✓ Trades table created successfully';
END
ELSE
    PRINT '⚠ Trades table already exists';
GO

-- ====================================================
-- STEP 5: CREATE TABLE EmployeeDetails
-- ====================================================
PRINT 'Creating EmployeeDetails table...';
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'EmployeeDetails')
BEGIN
    CREATE TABLE EmployeeDetails (
        EmployeeId INT PRIMARY KEY IDENTITY(1,1),
        PersonId INT NOT NULL UNIQUE,
        EmployeeCode VARCHAR(20) UNIQUE NOT NULL,
        EmployeeRoleId INT NOT NULL,
        TradeId INT NULL,
        JoinDate DATE,
        
        CONSTRAINT FK_EmployeeDetails_People FOREIGN KEY (PersonId) 
            REFERENCES People(PersonId) ON DELETE CASCADE,
        
        CONSTRAINT FK_EmployeeDetails_EmployeeRoles FOREIGN KEY (EmployeeRoleId) 
            REFERENCES EmployeeRoles(EmployeeRoleId),
        
        CONSTRAINT FK_EmployeeDetails_Trades FOREIGN KEY (TradeId) 
            REFERENCES Trades(TradeId)
    );

    CREATE INDEX IX_EmployeeDetails_PersonId ON EmployeeDetails(PersonId);
    CREATE INDEX IX_EmployeeDetails_EmployeeCode ON EmployeeDetails(EmployeeCode);
    CREATE INDEX IX_EmployeeDetails_EmployeeRoleId ON EmployeeDetails(EmployeeRoleId);
    CREATE INDEX IX_EmployeeDetails_TradeId ON EmployeeDetails(TradeId);
    
    PRINT '✓ EmployeeDetails table created successfully';
END
ELSE
    PRINT '⚠ EmployeeDetails table already exists';
GO

-- ====================================================
-- STEP 6: CREATE TABLE CustomerDetails
-- ====================================================
PRINT 'Creating CustomerDetails table...';
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'CustomerDetails')
BEGIN
    CREATE TABLE CustomerDetails (
        CustomerId INT PRIMARY KEY IDENTITY(1,1),
        PersonId INT NOT NULL UNIQUE,
        CustomerCode VARCHAR(20) UNIQUE NOT NULL,
        CompanyName VARCHAR(150),
        BillingAddress VARCHAR(250),
        
        CONSTRAINT FK_CustomerDetails_People FOREIGN KEY (PersonId) 
            REFERENCES People(PersonId) ON DELETE CASCADE
    );

    CREATE INDEX IX_CustomerDetails_PersonId ON CustomerDetails(PersonId);
    CREATE INDEX IX_CustomerDetails_CustomerCode ON CustomerDetails(CustomerCode);
    
    PRINT '✓ CustomerDetails table created successfully';
END
ELSE
    PRINT '⚠ CustomerDetails table already exists';
GO

-- ====================================================
-- STEP 7: CREATE TABLE VendorDetails
-- ====================================================
PRINT 'Creating VendorDetails table...';
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'VendorDetails')
BEGIN
    CREATE TABLE VendorDetails (
        VendorId INT PRIMARY KEY IDENTITY(1,1),
        PersonId INT NOT NULL UNIQUE,
        VendorCode VARCHAR(20) UNIQUE NOT NULL,
        CompanyName VARCHAR(150),
        TradeLicenseNo VARCHAR(100),
        ServiceCategory VARCHAR(100),
        
        CONSTRAINT FK_VendorDetails_People FOREIGN KEY (PersonId) 
            REFERENCES People(PersonId) ON DELETE CASCADE
    );

    CREATE INDEX IX_VendorDetails_PersonId ON VendorDetails(PersonId);
    CREATE INDEX IX_VendorDetails_VendorCode ON VendorDetails(VendorCode);
    
    PRINT '✓ VendorDetails table created successfully';
END
ELSE
    PRINT '⚠ VendorDetails table already exists';
GO

-- ====================================================
-- STEP 8: CREATE TABLE UserAccounts
-- ====================================================
PRINT 'Creating UserAccounts table...';
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'UserAccounts')
BEGIN
    CREATE TABLE UserAccounts (
        UserId INT PRIMARY KEY IDENTITY(1,1),
        PersonId INT NOT NULL UNIQUE,
        Username VARCHAR(100) UNIQUE NOT NULL,
        PasswordHash VARCHAR(500) NOT NULL,
        IsActive BIT DEFAULT 1,
        MustChangePassword BIT DEFAULT 1,
        LastLoginAt DATETIME NULL,
        
        CONSTRAINT FK_UserAccounts_People FOREIGN KEY (PersonId) 
            REFERENCES People(PersonId) ON DELETE CASCADE
    );

    CREATE INDEX IX_UserAccounts_PersonId ON UserAccounts(PersonId);
    CREATE INDEX IX_UserAccounts_Username ON UserAccounts(Username);
    CREATE INDEX IX_UserAccounts_IsActive ON UserAccounts(IsActive);
    
    PRINT '✓ UserAccounts table created successfully';
END
ELSE
    PRINT '⚠ UserAccounts table already exists';
GO

-- ====================================================
-- STEP 9: SEED MASTER DATA
-- ====================================================
PRINT 'Seeding master data...';
GO

-- Seed EmployeeRoles
IF NOT EXISTS (SELECT 1 FROM EmployeeRoles WHERE Name = 'Admin')
    INSERT INTO EmployeeRoles (Name) VALUES ('Admin');

IF NOT EXISTS (SELECT 1 FROM EmployeeRoles WHERE Name = 'Technician')
    INSERT INTO EmployeeRoles (Name) VALUES ('Technician');

IF NOT EXISTS (SELECT 1 FROM EmployeeRoles WHERE Name = 'Manager')
    INSERT INTO EmployeeRoles (Name) VALUES ('Manager');

PRINT '✓ EmployeeRoles seeded';

-- Seed Trades
IF NOT EXISTS (SELECT 1 FROM Trades WHERE Name = 'Plumber')
    INSERT INTO Trades (Name) VALUES ('Plumber');

IF NOT EXISTS (SELECT 1 FROM Trades WHERE Name = 'Electrician')
    INSERT INTO Trades (Name) VALUES ('Electrician');

IF NOT EXISTS (SELECT 1 FROM Trades WHERE Name = 'HVAC')
    INSERT INTO Trades (Name) VALUES ('HVAC');

PRINT '✓ Trades seeded';

-- ====================================================
-- VERIFICATION
-- ====================================================
PRINT '';
PRINT '====================================================';
PRINT 'VERIFICATION SUMMARY';
PRINT '====================================================';

SELECT 'People' AS TableName, COUNT(*) AS RecordCount FROM People
UNION ALL
SELECT 'PersonRoles', COUNT(*) FROM PersonRoles
UNION ALL
SELECT 'EmployeeRoles', COUNT(*) FROM EmployeeRoles
UNION ALL
SELECT 'Trades', COUNT(*) FROM Trades
UNION ALL
SELECT 'EmployeeDetails', COUNT(*) FROM EmployeeDetails
UNION ALL
SELECT 'CustomerDetails', COUNT(*) FROM CustomerDetails
UNION ALL
SELECT 'VendorDetails', COUNT(*) FROM VendorDetails
UNION ALL
SELECT 'UserAccounts', COUNT(*) FROM UserAccounts;

PRINT '';
PRINT '====================================================';
PRINT '✓ People Management System Setup Complete!';
PRINT '====================================================';
PRINT '';
PRINT 'NEXT STEPS:';
PRINT '1. Review the entity models in BlazorApp1/Models/';
PRINT '2. Run Entity Framework migrations if needed';
PRINT '3. Start creating People records with roles';
PRINT '4. Implement login functionality using UserAccounts';
PRINT '====================================================';
GO

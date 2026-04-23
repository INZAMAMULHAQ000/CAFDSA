-- COMPREHENSIVE COMPANY MODULE SQL SETUP
-- This script will create all necessary tables for the Company module

PRINT '==========================================';
PRINT '  COMPANY MODULE DATABASE SETUP';
PRINT '==========================================';
PRINT '';

-- Check current database
PRINT 'Current Database: ' + DB_NAME();
PRINT '';

-- Create Countries table (lookup data)
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'countries')
BEGIN
    PRINT 'Creating countries table...';
    CREATE TABLE dbo.countries (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Name NVARCHAR(100) NOT NULL,
        Code NVARCHAR(10)
    );
    INSERT INTO dbo.countries (Name, Code) VALUES 
        ('United Kingdom', 'UK'), 
        ('United States', 'USA'), 
        ('United Arab Emirates', 'UAE'), 
        ('Germany', 'DE'), 
        ('France', 'FR'),
        ('Canada', 'CA'),
        ('Australia', 'AU'),
        ('India', 'IN'),
        ('China', 'CN'),
        ('Japan', 'JP');
    PRINT '  ✓ Countries table created and seeded';
END
ELSE
BEGIN
    PRINT '  ℹ Countries table already exists';
END
PRINT '';

-- Create Companies table (main entity)
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'companies')
BEGIN
    PRINT 'Creating companies table...';
    CREATE TABLE dbo.companies (
        CompanyID INT IDENTITY(1,1) PRIMARY KEY,
        CompanyName NVARCHAR(255) NOT NULL,
        CompanyCode NVARCHAR(50),
        WebAddress NVARCHAR(255),
        Comments NVARCHAR(MAX),
        IsInternalSupplier BIT NOT NULL DEFAULT 0,
        IsOnHold BIT NOT NULL DEFAULT 0,
        CreatedDate DATETIME NOT NULL DEFAULT GETDATE(),
        ModifiedDate DATETIME NOT NULL DEFAULT GETDATE()
    );
    PRINT '  ✓ Companies table created';
END
ELSE
BEGIN
    PRINT '  ℹ Companies table already exists';
END
PRINT '';

-- Create Company Addresses table (one-to-many relationship)
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'company_addresses')
BEGIN
    PRINT 'Creating company_addresses table...';
    CREATE TABLE dbo.company_addresses (
        AddressID INT IDENTITY(1,1) PRIMARY KEY,
        CompanyID INT NOT NULL,
        AddressType NVARCHAR(50) NOT NULL, -- Correspondence / Invoice
        ContactName NVARCHAR(255),
        AddressText NVARCHAR(MAX),
        Postcode NVARCHAR(20),
        Country NVARCHAR(100),
        Telephone NVARCHAR(50),
        Fax NVARCHAR(50),
        Email NVARCHAR(255),
        CONSTRAINT FK_CompanyAddresses_Companies FOREIGN KEY (CompanyID) 
            REFERENCES dbo.companies(CompanyID) ON DELETE CASCADE
    );
    PRINT '  ✓ Company_addresses table created';
END
ELSE
BEGIN
    PRINT '  ℹ Company_addresses table already exists';
END
PRINT '';

-- Create Company Financials table (one-to-one relationship)
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'company_financials')
BEGIN
    PRINT 'Creating company_financials table...';
    CREATE TABLE dbo.company_financials (
        CompanyID INT PRIMARY KEY,
        Category NVARCHAR(100),
        TaxNumber NVARCHAR(100),
        CreditRisk DECIMAL(18,2) NOT NULL DEFAULT 0,
        InvoicePrefix NVARCHAR(50),
        NextInvoiceNumber INT NOT NULL DEFAULT 0,
        NextPONumber INT NOT NULL DEFAULT 0,
        NextPORequestNumber INT NOT NULL DEFAULT 0,
        CONSTRAINT FK_CompanyFinancials_Companies FOREIGN KEY (CompanyID) 
            REFERENCES dbo.companies(CompanyID) ON DELETE CASCADE
    );
    PRINT '  ✓ Company_financials table created';
END
ELSE
BEGIN
    PRINT '  ℹ Company_financials table already exists';
END
PRINT '';

-- Verification
PRINT '==========================================';
PRINT '  VERIFICATION';
PRINT '==========================================';
SELECT 'companies' AS TableName, COUNT(*) AS [RowCount] FROM dbo.companies
UNION ALL
SELECT 'company_addresses', COUNT(*) FROM dbo.company_addresses
UNION ALL
SELECT 'company_financials', COUNT(*) FROM dbo.company_financials
UNION ALL
SELECT 'countries', COUNT(*) FROM dbo.countries;

PRINT '';
PRINT '✓ Company Module setup complete!';
PRINT 'You can now use the Company module to create and manage companies.';

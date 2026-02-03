IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'countries')
BEGIN
    CREATE TABLE dbo.countries (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Name NVARCHAR(100) NOT NULL,
        Code NVARCHAR(10)
    );
    INSERT INTO dbo.countries (Name, Code) VALUES ('United Kingdom', 'UK'), ('United States', 'USA'), ('United Arab Emirates', 'UAE'), ('Germany', 'DE'), ('France', 'FR');
END

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'companies')
BEGIN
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
END

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'company_addresses')
BEGIN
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
        CONSTRAINT FK_CompanyAddresses_Companies FOREIGN KEY (CompanyID) REFERENCES dbo.companies(CompanyID) ON DELETE CASCADE
    );
END

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'company_financials')
BEGIN
    CREATE TABLE dbo.company_financials (
        CompanyID INT PRIMARY KEY,
        Category NVARCHAR(100),
        TaxNumber NVARCHAR(100),
        CreditRisk DECIMAL(18,2) NOT NULL DEFAULT 0,
        InvoicePrefix NVARCHAR(50),
        NextInvoiceNumber INT NOT NULL DEFAULT 0,
        NextPONumber INT NOT NULL DEFAULT 0,
        NextPORequestNumber INT NOT NULL DEFAULT 0,
        CONSTRAINT FK_CompanyFinancials_Companies FOREIGN KEY (CompanyID) REFERENCES dbo.companies(CompanyID) ON DELETE CASCADE
    );
END

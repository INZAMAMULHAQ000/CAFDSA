-- Diagnostic Script to Check Company Module Database

PRINT '=== Checking if tables exist ==='
SELECT 
    TABLE_NAME, 
    TABLE_TYPE
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_NAME IN ('companies', 'company_addresses', 'company_financials', 'countries')
ORDER BY TABLE_NAME;

PRINT ''
PRINT '=== Checking table row counts ==='
IF OBJECT_ID('dbo.companies', 'U') IS NOT NULL
    SELECT 'companies' AS TableName, COUNT(*) AS [RowCount] FROM dbo.companies
ELSE
    SELECT 'companies' AS TableName, 0 AS [RowCount], 'TABLE DOES NOT EXIST' AS Note;

IF OBJECT_ID('dbo.company_addresses', 'U') IS NOT NULL
    SELECT 'company_addresses' AS TableName, COUNT(*) AS [RowCount] FROM dbo.company_addresses
ELSE
    SELECT 'company_addresses' AS TableName, 0 AS [RowCount], 'TABLE DOES NOT EXIST' AS Note;

IF OBJECT_ID('dbo.company_financials', 'U') IS NOT NULL
    SELECT 'company_financials' AS TableName, COUNT(*) AS [RowCount] FROM dbo.company_financials
ELSE
    SELECT 'company_financials' AS TableName, 0 AS [RowCount], 'TABLE DOES NOT EXIST' AS Note;

PRINT ''
PRINT '=== Sample data from companies table (if any) ==='
IF OBJECT_ID('dbo.companies', 'U') IS NOT NULL
BEGIN
    IF EXISTS (SELECT 1 FROM dbo.companies)
        SELECT TOP 5 * FROM dbo.companies ORDER BY CompanyID DESC
    ELSE
        PRINT 'Table exists but contains no rows'
END

PRINT ''
PRINT '=== Checking database name ==='
SELECT DB_NAME() AS CurrentDatabase;

PRINT ''
PRINT '=== Checking if Entity Framework migrations applied ==='
SELECT TOP 10 * FROM sys.objects WHERE name LIKE '%Migration%' OR name LIKE '%EF%';

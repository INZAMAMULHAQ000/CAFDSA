-- SAMPLE DATA INSERT FOR COMPANY MODULE
PRINT 'Inserting sample company data...';

-- Clear existing data to avoid PK conflicts if any partial data exists
DELETE FROM dbo.company_financials;
DELETE FROM dbo.company_addresses;
DELETE FROM dbo.companies;

-- Reset Identity seeds
DBCC CHECKIDENT ('dbo.companies', RESEED, 0);
DBCC CHECKIDENT ('dbo.company_addresses', RESEED, 0);

-- 1. Insert Companies
INSERT INTO dbo.companies (CompanyName, CompanyCode, WebAddress, Comments, IsInternalSupplier, IsOnHold)
VALUES 
('Global Tech Solutions', 'SUP-001', 'https://globaltech.example.com', 'Primary IT Hardware Supplier', 0, 0),
('Precision Engineering Ltd', 'SUP-002', 'https://precision-eng.example.com', 'HVAC and Mechanical Maintenance', 0, 0),
('Internal Logistics Corp', 'INT-050', 'http://logistics.internal', 'Internal supply chain services', 1, 0);

-- Get the generated IDs
DECLARE @ID1 INT, @ID2 INT, @ID3 INT;
SELECT @ID1 = CompanyID FROM dbo.companies WHERE CompanyCode = 'SUP-001';
SELECT @ID2 = CompanyID FROM dbo.companies WHERE CompanyCode = 'SUP-002';
SELECT @ID3 = CompanyID FROM dbo.companies WHERE CompanyCode = 'INT-050';

-- 2. Insert Addresses
INSERT INTO dbo.company_addresses (CompanyID, AddressType, ContactName, AddressText, Postcode, Country, Telephone, Email)
VALUES 
(@ID1, 'Correspondence', 'John Smith', '123 Silicon Valley Road, CA', '94043', 'United States', '+1-555-0101', 'sales@globaltech.example.com'),
(@ID1, 'Invoice', 'Accounts Payable', '456 Financial Plaza, NY', '10001', 'United States', '+1-555-0202', 'billing@globaltech.example.com'),
(@ID2, 'Correspondence', 'Sarah Jones', 'Unit 5, Industrial Estate, London', 'E1 6AN', 'United Kingdom', '+44 20 7946 0000', 'info@precision.example.com'),
(@ID2, 'Invoice', 'Finance Dept', 'Unit 5, Industrial Estate, London', 'E1 6AN', 'United Kingdom', '+44 20 7946 0000', 'accounts@precision.example.com'),
(@ID3, 'Correspondence', 'Admin Manager', 'HQ Building, Dubai', '00000', 'United Arab Emirates', '+971 4 123 4567', 'admin@internal.logistics');

-- 3. Insert Financials
INSERT INTO dbo.company_financials (CompanyID, Category, TaxNumber, CreditRisk, InvoicePrefix, NextInvoiceNumber, NextPONumber, NextPORequestNumber)
VALUES 
(@ID1, 'IT Services', 'TAX-USA-12345', 50000.00, 'GTS', 100, 50, 10),
(@ID2, 'Air Handling Units', 'GB-987654321', 25000.00, 'PRE', 500, 200, 5),
(@ID3, 'Portering', 'UAE-TRN-777', 0.00, 'INT', 1, 1, 1);

PRINT 'Sample data insertion complete.';
SELECT * FROM dbo.companies;
SELECT * FROM dbo.company_addresses;
SELECT * FROM dbo.company_financials;

-- ====================================================
-- STEP 9: SEED MASTER DATA
-- ====================================================

-- Seed EmployeeRoles
IF NOT EXISTS (SELECT 1 FROM EmployeeRoles WHERE Name = 'Admin')
    INSERT INTO EmployeeRoles (Name) VALUES ('Admin');

IF NOT EXISTS (SELECT 1 FROM EmployeeRoles WHERE Name = 'Technician')
    INSERT INTO EmployeeRoles (Name) VALUES ('Technician');

IF NOT EXISTS (SELECT 1 FROM EmployeeRoles WHERE Name = 'Manager')
    INSERT INTO EmployeeRoles (Name) VALUES ('Manager');

-- Seed Trades
IF NOT EXISTS (SELECT 1 FROM Trades WHERE Name = 'Plumber')
    INSERT INTO Trades (Name) VALUES ('Plumber');

IF NOT EXISTS (SELECT 1 FROM Trades WHERE Name = 'Electrician')
    INSERT INTO Trades (Name) VALUES ('Electrician');

IF NOT EXISTS (SELECT 1 FROM Trades WHERE Name = 'HVAC')
    INSERT INTO Trades (Name) VALUES ('HVAC');

PRINT 'People Master Data seeded successfully';

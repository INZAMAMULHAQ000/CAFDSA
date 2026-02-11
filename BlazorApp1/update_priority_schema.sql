-- Create SlaTypes table
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'sla_types')
BEGIN
    CREATE TABLE sla_types (
        Id INT PRIMARY KEY,
        Name NVARCHAR(100) NOT NULL
    );
END
GO

-- Seed SlaTypes
IF NOT EXISTS (SELECT * FROM sla_types WHERE Id = 1) INSERT INTO sla_types (Id, Name) VALUES (1, 'Standard SLA');
IF NOT EXISTS (SELECT * FROM sla_types WHERE Id = 2) INSERT INTO sla_types (Id, Name) VALUES (2, 'Emergency SLA');
IF NOT EXISTS (SELECT * FROM sla_types WHERE Id = 3) INSERT INTO sla_types (Id, Name) VALUES (3, 'Planned SLA');
IF NOT EXISTS (SELECT * FROM sla_types WHERE Id = 4) INSERT INTO sla_types (Id, Name) VALUES (4, 'Contract SLA');
GO

-- Alter Priorities table
-- 1. Rename Description to Name if it exists
IF EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Priorities') AND name = 'Description')
BEGIN
    EXEC sp_rename 'Priorities.Description', 'Name', 'COLUMN';
END
GO

-- Ensure Name exists (if strictly new table or renamed)
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Priorities') AND name = 'Name')
BEGIN
    ALTER TABLE Priorities ADD Name NVARCHAR(100) NOT NULL DEFAULT '';
END
GO

-- 2. Add Code
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Priorities') AND name = 'Code')
BEGIN
    ALTER TABLE Priorities ADD Code NVARCHAR(50) NOT NULL DEFAULT '';
END
GO

-- 3. Add SchedulingWeight
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Priorities') AND name = 'SchedulingWeight')
BEGIN
    ALTER TABLE Priorities ADD SchedulingWeight INT NOT NULL DEFAULT 0;
END
GO

-- 4. Add PreSchedulingSlaTypeId
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Priorities') AND name = 'PreSchedulingSlaTypeId')
BEGIN
    ALTER TABLE Priorities ADD PreSchedulingSlaTypeId INT NULL;
    ALTER TABLE Priorities ADD CONSTRAINT FK_Priorities_PreSchedulingSlaTypes FOREIGN KEY (PreSchedulingSlaTypeId) REFERENCES sla_types(Id);
END
GO

-- 5. Add PostSchedulingSlaTypeId
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Priorities') AND name = 'PostSchedulingSlaTypeId')
BEGIN
    ALTER TABLE Priorities ADD PostSchedulingSlaTypeId INT NULL;
    ALTER TABLE Priorities ADD CONSTRAINT FK_Priorities_PostSchedulingSlaTypes FOREIGN KEY (PostSchedulingSlaTypeId) REFERENCES sla_types(Id);
END
GO

-- 6. Add Audit Columns
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Priorities') AND name = 'CreatedDate')
BEGIN
    ALTER TABLE Priorities ADD CreatedDate DATETIME2 NOT NULL DEFAULT GETDATE();
END
GO

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Priorities') AND name = 'CreatedBy')
BEGIN
    ALTER TABLE Priorities ADD CreatedBy NVARCHAR(MAX) NOT NULL DEFAULT 'System';
END
GO

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Priorities') AND name = 'ModifiedDate')
BEGIN
    ALTER TABLE Priorities ADD ModifiedDate DATETIME2 NULL;
END
GO

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Priorities') AND name = 'ModifiedBy')
BEGIN
    ALTER TABLE Priorities ADD ModifiedBy NVARCHAR(MAX) NULL;
END
GO

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Priorities') AND name = 'IsActive')
BEGIN
    ALTER TABLE Priorities ADD IsActive BIT NOT NULL DEFAULT 1;
END
GO

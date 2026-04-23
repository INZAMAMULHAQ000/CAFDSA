-- Create UserDefinedLookups table
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'UserDefinedLookups')
BEGIN
    CREATE TABLE UserDefinedLookups (
        Id INT PRIMARY KEY IDENTITY(1,1),
        Name NVARCHAR(100) NOT NULL,
        Description NVARCHAR(200) NOT NULL
    );
END

-- Seed sample data
IF NOT EXISTS (SELECT * FROM UserDefinedLookups)
BEGIN
    INSERT INTO UserDefinedLookups (Name, Description) VALUES
    ('L1', 'L1 Description'),
    ('L2', 'L2 Description'),
    ('L3', 'L3 Description'),
    ('L4', 'L4 Description'),
    ('L5', 'L5 Description'),
    ('L6', 'L6 Description'),
    ('L7', 'L7 Description'),
    ('L8', 'L8 Description'),
    ('L9', 'L9 Description'),
    ('L10', 'L10 Description');
END

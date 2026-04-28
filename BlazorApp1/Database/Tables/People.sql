-- ====================================================
-- STEP 1: CREATE TABLE People
-- ====================================================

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

CREATE TABLE reporter_profiles (
    Id INT PRIMARY KEY IDENTITY(1,1),
    FirstName NVARCHAR(MAX) NOT NULL,
    Surname NVARCHAR(MAX) NOT NULL,
    Title NVARCHAR(MAX),
    JobTitle NVARCHAR(MAX),
    StaffId NVARCHAR(MAX),
    ContactClass NVARCHAR(MAX),
    Company NVARCHAR(MAX),
    UserAccount NVARCHAR(MAX),
    DreamscapeUser NVARCHAR(MAX),
    Client NVARCHAR(MAX),
    Office NVARCHAR(MAX),
    Mobile NVARCHAR(MAX),
    Home NVARCHAR(MAX),
    Fax NVARCHAR(MAX),
    Other NVARCHAR(MAX),
    Bleeper NVARCHAR(MAX),
    Email1 NVARCHAR(MAX),
    Email2 NVARCHAR(MAX),
    LdapId NVARCHAR(MAX),
    PictureUrl NVARCHAR(MAX),
    Address NVARCHAR(255),
    Postcode NVARCHAR(MAX),
    Country NVARCHAR(MAX)
);

-- Seed some initial data
INSERT INTO reporter_profiles (FirstName, Surname, Email1, Mobile, JobTitle, Company)
VALUES ('John', 'Doe', 'john.doe@example.com', '0501234567', 'Facilities Manager', 'ABC Services');

INSERT INTO reporter_profiles (FirstName, Surname, Email1, Mobile, JobTitle, Company)
VALUES ('Jane', 'Smith', 'jane.smith@example.com', '0507654321', 'Safety Officer', 'XYZ Corp');

-- Update WorkOrders to use the new table (FK setup)
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('WorkOrders') AND name = 'ReporterProfileId')
BEGIN
    ALTER TABLE WorkOrders ADD ReporterProfileId INT;
END

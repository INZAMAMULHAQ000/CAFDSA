IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'communication_preferences')
BEGIN
    CREATE TABLE dbo.communication_preferences (
        Id INT PRIMARY KEY IDENTITY(1,1),
        Name NVARCHAR(255) NOT NULL
    );
    
    INSERT INTO dbo.communication_preferences (Name) VALUES 
    ('Email'), ('Phone'), ('SMS'), ('In Person'), ('Portal Notification');
END

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'contact_preferences')
BEGIN
    CREATE TABLE dbo.contact_preferences (
        Id INT PRIMARY KEY IDENTITY(1,1),
        Name NVARCHAR(255) NOT NULL
    );
    
    INSERT INTO dbo.contact_preferences (Name) VALUES 
    ('Office Hours Only'), ('Anytime'), ('Emergency Only'), ('No Phone Calls'), ('Email Only');
END

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'reporter_profile_communications')
BEGIN
    CREATE TABLE dbo.reporter_profile_communications (
        ReporterProfileId INT PRIMARY KEY,
        CommunicationPreferenceId INT NULL,
        ContactPreferenceId INT NULL,
        PreferredContactDate DATETIME NULL,
        CONSTRAINT FK_Comm_Profile FOREIGN KEY (ReporterProfileId) REFERENCES dbo.reporter_profiles(Id) ON DELETE CASCADE,
        CONSTRAINT FK_Comm_Pref FOREIGN KEY (CommunicationPreferenceId) REFERENCES dbo.communication_preferences(Id),
        CONSTRAINT FK_Contact_Pref FOREIGN KEY (ContactPreferenceId) REFERENCES dbo.contact_preferences(Id)
    );
END
GO

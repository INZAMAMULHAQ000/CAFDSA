IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'reporter_profile_notes')
BEGIN
    CREATE TABLE dbo.reporter_profile_notes (
        ReporterProfileId INT PRIMARY KEY,
        AdditionalNeeds NVARCHAR(MAX),
        Notes NVARCHAR(MAX),
        ImportantFlag BIT NOT NULL DEFAULT 0,
        CONSTRAINT FK_ReporterProfileNotes_ReporterProfiles FOREIGN KEY (ReporterProfileId) REFERENCES dbo.reporter_profiles(Id) ON DELETE CASCADE
    );
END
GO

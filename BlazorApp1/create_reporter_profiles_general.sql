IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'reporter_profiles_general')
BEGIN
    CREATE TABLE reporter_profiles_general (
        ReporterProfileId INT PRIMARY KEY,
        EmployeeType NVARCHAR(100),
        DeskStatus NVARCHAR(100),
        Team NVARCHAR(100),
        DirectoryQty INT DEFAULT 0,
        JoiningDate DATETIME,
        IsFirstAider BIT DEFAULT 0,
        IsFireWarden BIT DEFAULT 0,
        SecurityNo NVARCHAR(100),
        PhotoIdNo NVARCHAR(100),
        CarRegistration1 NVARCHAR(50),
        CarRegistration2 NVARCHAR(50),
        CarPark NVARCHAR(100),
        Position NVARCHAR(100),
        Grade NVARCHAR(100),
        GridReference NVARCHAR(100),
        DeskNo NVARCHAR(100),
        LeavingDate DATETIME,
        FirstAidExpiry DATETIME,
        SecNoExpiry DATETIME,
        Photograph NVARCHAR(255),
        CONSTRAINT FK_ReporterProfilesGeneral_ReporterProfiles FOREIGN KEY (ReporterProfileId) REFERENCES reporter_profiles(Id) ON DELETE CASCADE
    );
END
GO

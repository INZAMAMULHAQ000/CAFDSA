IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[departments]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[departments] (
        [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [Name] NVARCHAR(MAX) NOT NULL,
        [Code] NVARCHAR(MAX) NULL
    )
    INSERT INTO [dbo].[departments] ([Code], [Name]) VALUES ('IT', 'Information Technology'), ('HR', 'Human Resources'), ('FIN', 'Finance'), ('OPS', 'Operations')
END

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[elements]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[elements] (
        [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [Name] NVARCHAR(MAX) NOT NULL,
        [Code] NVARCHAR(MAX) NULL
    )
    INSERT INTO [dbo].[elements] ([Code], [Name]) VALUES ('EL01', 'Electrical'), ('PL01', 'Plumbing'), ('HVAC', 'HVAC')
END

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[dept_groups]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[dept_groups] (
        [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [Name] NVARCHAR(MAX) NOT NULL,
        [Code] NVARCHAR(MAX) NULL
    )
    INSERT INTO [dbo].[dept_groups] ([Code], [Name]) VALUES ('GRP-A', 'Group A'), ('GRP-B', 'Group B')
END

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[reporter_profile_employment]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[reporter_profile_employment] (
        [ReporterProfileId] INT NOT NULL PRIMARY KEY,
        [DepartmentId] INT NULL,
        [ElementId] INT NULL,
        [BuildingId] INT NULL,
        [DeptGroupId] INT NULL,
        [ManagerId] INT NULL,
        [LocationId] INT NULL,
        [CostCentreId] INT NULL,
        [CostCodeId] INT NULL,
        CONSTRAINT [FK_reporter_profile_employment_reporter_profiles] FOREIGN KEY ([ReporterProfileId]) REFERENCES [dbo].[reporter_profiles] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_reporter_profile_employment_departments] FOREIGN KEY ([DepartmentId]) REFERENCES [dbo].[departments] ([Id]),
        CONSTRAINT [FK_reporter_profile_employment_elements] FOREIGN KEY ([ElementId]) REFERENCES [dbo].[elements] ([Id]),
        CONSTRAINT [FK_reporter_profile_employment_Buildings] FOREIGN KEY ([BuildingId]) REFERENCES [dbo].[Buildings] ([Id]),
        CONSTRAINT [FK_reporter_profile_employment_dept_groups] FOREIGN KEY ([DeptGroupId]) REFERENCES [dbo].[dept_groups] ([Id]),
        CONSTRAINT [FK_reporter_profile_employment_reporter_profiles_Manager] FOREIGN KEY ([ManagerId]) REFERENCES [dbo].[reporter_profiles] ([Id]),
        CONSTRAINT [FK_reporter_profile_employment_Locations] FOREIGN KEY ([LocationId]) REFERENCES [dbo].[Locations] ([Id]),
        CONSTRAINT [FK_reporter_profile_employment_CostCentres] FOREIGN KEY ([CostCentreId]) REFERENCES [dbo].[CostCentres] ([Id]),
        CONSTRAINT [FK_reporter_profile_employment_CostCodes] FOREIGN KEY ([CostCodeId]) REFERENCES [dbo].[CostCodes] ([Id])
    )
END

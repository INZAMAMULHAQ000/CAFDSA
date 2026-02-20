IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
CREATE TABLE [Buildings] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_Buildings] PRIMARY KEY ([Id])
);

CREATE TABLE [Contracts] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_Contracts] PRIMARY KEY ([Id])
);

CREATE TABLE [Locations] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    [BuildingId] int NOT NULL,
    CONSTRAINT [PK_Locations] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Locations_Buildings_BuildingId] FOREIGN KEY ([BuildingId]) REFERENCES [Buildings] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [WorkOrders] (
    [Id] int NOT NULL IDENTITY,
    [TaskNumber] nvarchar(max) NOT NULL,
    [TaskId] nvarchar(max) NOT NULL,
    [LoggedBy] nvarchar(max) NOT NULL,
    [ReportedDate] datetime2 NOT NULL,
    [Reporter] nvarchar(max) NOT NULL,
    [Email] nvarchar(max) NOT NULL,
    [PhoneNo] nvarchar(max) NOT NULL,
    [TaskType] nvarchar(max) NOT NULL,
    [Description] nvarchar(max) NOT NULL,
    [Status] nvarchar(max) NOT NULL,
    [HistoryStatus] nvarchar(max) NOT NULL,
    [Category] nvarchar(max) NOT NULL,
    [Problem] nvarchar(max) NOT NULL,
    [Priority] nvarchar(max) NOT NULL,
    [LevelOfCompletion] nvarchar(max) NOT NULL,
    [DueDate] datetime2 NULL,
    [BuildingId] int NULL,
    [LocationId] int NULL,
    [ContractId] int NULL,
    [Discipline] nvarchar(max) NOT NULL,
    [FromDepartment] nvarchar(max) NOT NULL,
    [ToDepartment] nvarchar(max) NOT NULL,
    [AssetCode] nvarchar(max) NOT NULL,
    [AssetName] nvarchar(max) NOT NULL,
    [FaultCode] nvarchar(max) NOT NULL,
    [CostCentre] nvarchar(max) NOT NULL,
    [Compliance] nvarchar(max) NOT NULL,
    [ServType] nvarchar(max) NOT NULL,
    [CostCode] nvarchar(max) NOT NULL,
    [Source] nvarchar(max) NOT NULL,
    [UserDefined] nvarchar(max) NOT NULL,
    [Item] nvarchar(max) NOT NULL,
    [ReqId] nvarchar(max) NOT NULL,
    [TimeTaken] time NULL,
    [InvoiceStatus] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_WorkOrders] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_WorkOrders_Buildings_BuildingId] FOREIGN KEY ([BuildingId]) REFERENCES [Buildings] ([Id]),
    CONSTRAINT [FK_WorkOrders_Contracts_ContractId] FOREIGN KEY ([ContractId]) REFERENCES [Contracts] ([Id]),
    CONSTRAINT [FK_WorkOrders_Locations_LocationId] FOREIGN KEY ([LocationId]) REFERENCES [Locations] ([Id])
);

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[Buildings]'))
    SET IDENTITY_INSERT [Buildings] ON;
INSERT INTO [Buildings] ([Id], [Name])
VALUES (1, N'Building 1'),
(2, N'Building 2'),
(3, N'Building 3'),
(4, N'Building 4'),
(5, N'Building 5'),
(6, N'Building 6'),
(7, N'Building 7'),
(8, N'Building 8'),
(9, N'Building 9'),
(10, N'Building 10'),
(11, N'Building 11'),
(12, N'Building 12'),
(13, N'Building 13'),
(14, N'Building 14'),
(15, N'Building 15'),
(16, N'Building 16'),
(17, N'Building 17');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[Buildings]'))
    SET IDENTITY_INSERT [Buildings] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[Contracts]'))
    SET IDENTITY_INSERT [Contracts] ON;
INSERT INTO [Contracts] ([Id], [Name])
VALUES (1, N'Contract 1'),
(2, N'Contract 2'),
(3, N'Contract 3'),
(4, N'Contract 4'),
(5, N'Contract 5'),
(6, N'Contract 6'),
(7, N'Contract 7'),
(8, N'Contract 8'),
(9, N'Contract 9'),
(10, N'Contract 10'),
(11, N'Contract 11'),
(12, N'Contract 12'),
(13, N'Contract 13'),
(14, N'Contract 14'),
(15, N'Contract 15'),
(16, N'Contract 16'),
(17, N'Contract 17');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[Contracts]'))
    SET IDENTITY_INSERT [Contracts] OFF;

CREATE INDEX [IX_Locations_BuildingId] ON [Locations] ([BuildingId]);

CREATE INDEX [IX_WorkOrders_BuildingId] ON [WorkOrders] ([BuildingId]);

CREATE INDEX [IX_WorkOrders_ContractId] ON [WorkOrders] ([ContractId]);

CREATE INDEX [IX_WorkOrders_LocationId] ON [WorkOrders] ([LocationId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260127075351_InitialCreate', N'10.0.2');

COMMIT;
GO

BEGIN TRANSACTION;
ALTER TABLE [WorkOrders] DROP CONSTRAINT [FK_WorkOrders_Buildings_BuildingId];

ALTER TABLE [WorkOrders] DROP CONSTRAINT [FK_WorkOrders_Locations_LocationId];

DELETE FROM [Buildings]
WHERE [Id] = 11;
SELECT @@ROWCOUNT;


DELETE FROM [Buildings]
WHERE [Id] = 12;
SELECT @@ROWCOUNT;


DELETE FROM [Buildings]
WHERE [Id] = 13;
SELECT @@ROWCOUNT;


DELETE FROM [Buildings]
WHERE [Id] = 14;
SELECT @@ROWCOUNT;


DELETE FROM [Buildings]
WHERE [Id] = 15;
SELECT @@ROWCOUNT;


DELETE FROM [Buildings]
WHERE [Id] = 16;
SELECT @@ROWCOUNT;


DELETE FROM [Buildings]
WHERE [Id] = 17;
SELECT @@ROWCOUNT;


DELETE FROM [Contracts]
WHERE [Id] = 11;
SELECT @@ROWCOUNT;


DELETE FROM [Contracts]
WHERE [Id] = 12;
SELECT @@ROWCOUNT;


DELETE FROM [Contracts]
WHERE [Id] = 13;
SELECT @@ROWCOUNT;


DELETE FROM [Contracts]
WHERE [Id] = 14;
SELECT @@ROWCOUNT;


DELETE FROM [Contracts]
WHERE [Id] = 15;
SELECT @@ROWCOUNT;


DELETE FROM [Contracts]
WHERE [Id] = 16;
SELECT @@ROWCOUNT;


DELETE FROM [Contracts]
WHERE [Id] = 17;
SELECT @@ROWCOUNT;


DECLARE @var nvarchar(max);
SELECT @var = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[WorkOrders]') AND [c].[name] = N'TimeTaken');
IF @var IS NOT NULL EXEC(N'ALTER TABLE [WorkOrders] DROP CONSTRAINT ' + @var + ';');
ALTER TABLE [WorkOrders] DROP COLUMN [TimeTaken];

EXEC sp_rename N'[WorkOrders].[LocationId]', N'ToLocationId', 'COLUMN';

EXEC sp_rename N'[WorkOrders].[InvoiceStatus]', N'Supplier', 'COLUMN';

EXEC sp_rename N'[WorkOrders].[BuildingId]', N'ToBuildingId', 'COLUMN';

EXEC sp_rename N'[WorkOrders].[IX_WorkOrders_LocationId]', N'IX_WorkOrders_ToLocationId', 'INDEX';

EXEC sp_rename N'[WorkOrders].[IX_WorkOrders_BuildingId]', N'IX_WorkOrders_ToBuildingId', 'INDEX';

ALTER TABLE [WorkOrders] ADD [Appointment] nvarchar(max) NOT NULL DEFAULT N'';

ALTER TABLE [WorkOrders] ADD [AttendDate] datetime2 NULL;

ALTER TABLE [WorkOrders] ADD [ClaimStatus] nvarchar(max) NOT NULL DEFAULT N'';

ALTER TABLE [WorkOrders] ADD [ContStatus] nvarchar(max) NOT NULL DEFAULT N'';

ALTER TABLE [WorkOrders] ADD [ContainDate] datetime2 NULL;

ALTER TABLE [WorkOrders] ADD [EstTime] nvarchar(max) NOT NULL DEFAULT N'';

ALTER TABLE [WorkOrders] ADD [FinishedDate] datetime2 NULL;

ALTER TABLE [WorkOrders] ADD [FromBuildingId] int NULL;

ALTER TABLE [WorkOrders] ADD [FromLocationId] int NULL;

ALTER TABLE [WorkOrders] ADD [LockStatus] nvarchar(max) NOT NULL DEFAULT N'';

ALTER TABLE [WorkOrders] ADD [NoStaff] int NOT NULL DEFAULT 0;

ALTER TABLE [WorkOrders] ADD [RespondDate] datetime2 NULL;

ALTER TABLE [WorkOrders] ADD [SchedStatus] nvarchar(max) NOT NULL DEFAULT N'';

ALTER TABLE [WorkOrders] ADD [ScheduledDate] datetime2 NULL;

CREATE INDEX [IX_WorkOrders_FromBuildingId] ON [WorkOrders] ([FromBuildingId]);

CREATE INDEX [IX_WorkOrders_FromLocationId] ON [WorkOrders] ([FromLocationId]);

ALTER TABLE [WorkOrders] ADD CONSTRAINT [FK_WorkOrders_Buildings_FromBuildingId] FOREIGN KEY ([FromBuildingId]) REFERENCES [Buildings] ([Id]);

ALTER TABLE [WorkOrders] ADD CONSTRAINT [FK_WorkOrders_Buildings_ToBuildingId] FOREIGN KEY ([ToBuildingId]) REFERENCES [Buildings] ([Id]);

ALTER TABLE [WorkOrders] ADD CONSTRAINT [FK_WorkOrders_Locations_FromLocationId] FOREIGN KEY ([FromLocationId]) REFERENCES [Locations] ([Id]);

ALTER TABLE [WorkOrders] ADD CONSTRAINT [FK_WorkOrders_Locations_ToLocationId] FOREIGN KEY ([ToLocationId]) REFERENCES [Locations] ([Id]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260127092129_ExpandWorkOrder', N'10.0.2');

COMMIT;
GO

BEGIN TRANSACTION;
ALTER TABLE [Buildings] ADD [Address] nvarchar(max) NULL;

ALTER TABLE [Buildings] ADD [Code] nvarchar(max) NULL;

ALTER TABLE [Buildings] ADD [Country] nvarchar(max) NULL;

ALTER TABLE [Buildings] ADD [PostCode] nvarchar(max) NULL;

UPDATE [Buildings] SET [Address] = N'123 University Ave', [Code] = N'MC01', [Country] = N'USA', [Name] = N'Main Campus', [PostCode] = N'12345'
WHERE [Id] = 1;
SELECT @@ROWCOUNT;


UPDATE [Buildings] SET [Address] = N'456 Science Park', [Code] = N'RL02', [Country] = N'USA', [Name] = N'Research Lab', [PostCode] = N'67890'
WHERE [Id] = 2;
SELECT @@ROWCOUNT;


UPDATE [Buildings] SET [Address] = N'789 Business Rd', [Code] = N'AO03', [Country] = N'USA', [Name] = N'Admin Office', [PostCode] = N'13579'
WHERE [Id] = 3;
SELECT @@ROWCOUNT;


UPDATE [Buildings] SET [Address] = NULL, [Code] = NULL, [Country] = NULL, [PostCode] = NULL
WHERE [Id] = 4;
SELECT @@ROWCOUNT;


UPDATE [Buildings] SET [Address] = NULL, [Code] = NULL, [Country] = NULL, [PostCode] = NULL
WHERE [Id] = 5;
SELECT @@ROWCOUNT;


UPDATE [Buildings] SET [Address] = NULL, [Code] = NULL, [Country] = NULL, [PostCode] = NULL
WHERE [Id] = 6;
SELECT @@ROWCOUNT;


UPDATE [Buildings] SET [Address] = NULL, [Code] = NULL, [Country] = NULL, [PostCode] = NULL
WHERE [Id] = 7;
SELECT @@ROWCOUNT;


UPDATE [Buildings] SET [Address] = NULL, [Code] = NULL, [Country] = NULL, [PostCode] = NULL
WHERE [Id] = 8;
SELECT @@ROWCOUNT;


UPDATE [Buildings] SET [Address] = NULL, [Code] = NULL, [Country] = NULL, [PostCode] = NULL
WHERE [Id] = 9;
SELECT @@ROWCOUNT;


UPDATE [Buildings] SET [Address] = NULL, [Code] = NULL, [Country] = NULL, [PostCode] = NULL
WHERE [Id] = 10;
SELECT @@ROWCOUNT;


INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260128061337_UpdateBuildingFields', N'10.0.2');

COMMIT;
GO

BEGIN TRANSACTION;
ALTER TABLE [WorkOrders] ADD [ReporterId] int NULL;

CREATE TABLE [Reporters] (
    [Id] int NOT NULL IDENTITY,
    [FirstName] nvarchar(max) NOT NULL,
    [LastName] nvarchar(max) NOT NULL,
    [Telephone] nvarchar(max) NOT NULL,
    [Email] nvarchar(max) NOT NULL,
    [BuildingId] int NULL,
    [LocationId] int NULL,
    [StaffId] nvarchar(max) NOT NULL,
    [Address] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_Reporters] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Reporters_Buildings_BuildingId] FOREIGN KEY ([BuildingId]) REFERENCES [Buildings] ([Id]),
    CONSTRAINT [FK_Reporters_Locations_LocationId] FOREIGN KEY ([LocationId]) REFERENCES [Locations] ([Id])
);

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Address', N'BuildingId', N'Email', N'FirstName', N'LastName', N'LocationId', N'StaffId', N'Telephone') AND [object_id] = OBJECT_ID(N'[Reporters]'))
    SET IDENTITY_INSERT [Reporters] ON;
INSERT INTO [Reporters] ([Id], [Address], [BuildingId], [Email], [FirstName], [LastName], [LocationId], [StaffId], [Telephone])
VALUES (1, N'', 1, N'mohammed@example.com', N'Mohammed', N'Ali', NULL, N'S001', N'1234567'),
(2, N'', 2, N'ahmed@example.com', N'Ahmed', N'Khan', NULL, N'S002', N'7654321');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Address', N'BuildingId', N'Email', N'FirstName', N'LastName', N'LocationId', N'StaffId', N'Telephone') AND [object_id] = OBJECT_ID(N'[Reporters]'))
    SET IDENTITY_INSERT [Reporters] OFF;

CREATE INDEX [IX_WorkOrders_ReporterId] ON [WorkOrders] ([ReporterId]);

CREATE INDEX [IX_Reporters_BuildingId] ON [Reporters] ([BuildingId]);

CREATE INDEX [IX_Reporters_LocationId] ON [Reporters] ([LocationId]);

ALTER TABLE [WorkOrders] ADD CONSTRAINT [FK_WorkOrders_Reporters_ReporterId] FOREIGN KEY ([ReporterId]) REFERENCES [Reporters] ([Id]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260128075935_AddReporterTableV2', N'10.0.2');

COMMIT;
GO

BEGIN TRANSACTION;
ALTER TABLE [Locations] ADD [Description] nvarchar(max) NULL;

ALTER TABLE [Locations] ADD [Floor] nvarchar(max) NULL;

ALTER TABLE [Locations] ADD [LocationNo] nvarchar(max) NULL;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260128084415_UpdateLocationTable', N'10.0.2');

COMMIT;
GO

BEGIN TRANSACTION;
CREATE TABLE [Priorities] (
    [Id] int NOT NULL IDENTITY,
    [Code] nvarchar(50) NOT NULL,
    [Description] nvarchar(100) NOT NULL,
    CONSTRAINT [PK_Priorities] PRIMARY KEY ([Id])
);

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Code', N'Description') AND [object_id] = OBJECT_ID(N'[Priorities]'))
    SET IDENTITY_INSERT [Priorities] ON;
INSERT INTO [Priorities] ([Id], [Code], [Description])
VALUES (1, N'P2', N'Critical'),
(2, N'P3', N'High'),
(3, N'P4', N'Medium'),
(4, N'P5', N'Low'),
(5, N'P6', N'Quoted'),
(6, N'P7', N'On Hold'),
(7, N'P8', N'Project Works'),
(8, N'PPM', N'PPM'),
(9, N'PPM', N'Weekly'),
(10, N'PPM', N'Monthly'),
(11, N'PPM', N'Quarterly'),
(12, N'PPM', N'Biannual'),
(13, N'PPM', N'Yearly'),
(14, N'PPM', N'Biennial'),
(15, N'PPM', N'Quinquennial'),
(16, N'SCHED', N'Scheduled Task'),
(17, N'SCHED', N'Hourly (ST)'),
(18, N'SCHED', N'Daily (ST)'),
(19, N'SCHED', N'Weekly (ST)'),
(20, N'SCHED', N'Monthly (ST)'),
(21, N'SCHED', N'Quarterly (ST)'),
(22, N'SFG20', N'Red'),
(23, N'SFG20', N'Pink'),
(24, N'SFG20', N'Amber');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Code', N'Description') AND [object_id] = OBJECT_ID(N'[Priorities]'))
    SET IDENTITY_INSERT [Priorities] OFF;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260128101646_AddPriorityTable', N'10.0.2');

COMMIT;
GO

BEGIN TRANSACTION;
EXEC sp_rename N'[Contracts].[Name]', N'Title', 'COLUMN';

ALTER TABLE [Contracts] ADD [Reference] nvarchar(max) NOT NULL DEFAULT N'';

UPDATE [Contracts] SET [Reference] = N'REF-001'
WHERE [Id] = 1;
SELECT @@ROWCOUNT;


UPDATE [Contracts] SET [Reference] = N'REF-002'
WHERE [Id] = 2;
SELECT @@ROWCOUNT;


UPDATE [Contracts] SET [Reference] = N'REF-003'
WHERE [Id] = 3;
SELECT @@ROWCOUNT;


UPDATE [Contracts] SET [Reference] = N'REF-004'
WHERE [Id] = 4;
SELECT @@ROWCOUNT;


UPDATE [Contracts] SET [Reference] = N'REF-005'
WHERE [Id] = 5;
SELECT @@ROWCOUNT;


UPDATE [Contracts] SET [Reference] = N'REF-006'
WHERE [Id] = 6;
SELECT @@ROWCOUNT;


UPDATE [Contracts] SET [Reference] = N'REF-007'
WHERE [Id] = 7;
SELECT @@ROWCOUNT;


UPDATE [Contracts] SET [Reference] = N'REF-008'
WHERE [Id] = 8;
SELECT @@ROWCOUNT;


UPDATE [Contracts] SET [Reference] = N'REF-009'
WHERE [Id] = 9;
SELECT @@ROWCOUNT;


UPDATE [Contracts] SET [Reference] = N'REF-010'
WHERE [Id] = 10;
SELECT @@ROWCOUNT;


INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260129061704_UpdateContractTable', N'10.0.2');

COMMIT;
GO

BEGIN TRANSACTION;
CREATE TABLE [Disciplines] (
    [Id] int NOT NULL IDENTITY,
    [Code] nvarchar(max) NOT NULL,
    [Name] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_Disciplines] PRIMARY KEY ([Id])
);

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Code', N'Name') AND [object_id] = OBJECT_ID(N'[Disciplines]'))
    SET IDENTITY_INSERT [Disciplines] ON;
INSERT INTO [Disciplines] ([Id], [Code], [Name])
VALUES (1, N'Audit & Compliance', N'HSE officer'),
(2, N'Audit & Compliance', N'QHSE Manager'),
(3, N'Civil', N'Building Trade'),
(4, N'Civil', N'Tile Installer'),
(5, N'Civil', N'Painter'),
(6, N'Civil', N'Masonry / Plasterer'),
(7, N'Civil', N'Glazier'),
(8, N'Civil', N'Civil Technician'),
(9, N'Civil', N'Civil Supervisor'),
(10, N'Civil', N'Carpenter'),
(11, N'Contractor', N'Lift Contractor'),
(12, N'Contractor', N'Pest Control'),
(13, N'Contractor', N'Security Services'),
(14, N'Contractor', N'Landscaping Contractor'),
(15, N'Contractor', N'Energy Management'),
(16, N'Contractor', N'Waste Management'),
(17, N'Engineer', N'Controls Engineer'),
(18, N'External', N'Courier'),
(19, N'Fire Life Safety', N'Fire Marshall'),
(20, N'Fire Life Safety', N'Fire Fighting Technician'),
(21, N'Food and Beverage', N'Catering General'),
(22, N'Gas Service', N'Gas Engineer'),
(23, N'Gas Service', N'Gas Safe');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Code', N'Name') AND [object_id] = OBJECT_ID(N'[Disciplines]'))
    SET IDENTITY_INSERT [Disciplines] OFF;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260129133420_AddDisciplines', N'10.0.2');

COMMIT;
GO

BEGIN TRANSACTION;
INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260130062206_AddFaultCodes', N'10.0.2');

COMMIT;
GO

BEGIN TRANSACTION;
ALTER TABLE [WorkOrders] DROP CONSTRAINT [FK_WorkOrders_Reporters_ReporterId];

EXEC sp_rename N'[WorkOrders].[ReporterId]', N'ReporterProfileId', 'COLUMN';

EXEC sp_rename N'[WorkOrders].[IX_WorkOrders_ReporterId]', N'IX_WorkOrders_ReporterProfileId', 'INDEX';

CREATE TABLE [CostCentres] (
    [Id] int NOT NULL IDENTITY,
    [Key] nvarchar(max) NOT NULL,
    [Name] nvarchar(max) NOT NULL,
    [Area] nvarchar(max) NOT NULL,
    [ShortDescription] nvarchar(max) NOT NULL,
    [Status] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_CostCentres] PRIMARY KEY ([Id])
);

CREATE TABLE [CostCodes] (
    [Id] int NOT NULL IDENTITY,
    [Key] nvarchar(max) NOT NULL,
    [Code] nvarchar(max) NOT NULL,
    [Mandatory] nvarchar(max) NOT NULL,
    [ShortDescription] nvarchar(max) NOT NULL,
    [GroupingCode] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_CostCodes] PRIMARY KEY ([Id])
);

CREATE TABLE [departments] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    [Code] nvarchar(max) NULL,
    CONSTRAINT [PK_departments] PRIMARY KEY ([Id])
);

CREATE TABLE [dept_groups] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    [Code] nvarchar(max) NULL,
    CONSTRAINT [PK_dept_groups] PRIMARY KEY ([Id])
);

CREATE TABLE [elements] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    [Code] nvarchar(max) NULL,
    CONSTRAINT [PK_elements] PRIMARY KEY ([Id])
);

CREATE TABLE [reporter_profiles] (
    [Id] int NOT NULL IDENTITY,
    [FirstName] nvarchar(max) NOT NULL,
    [Surname] nvarchar(max) NOT NULL,
    [Title] nvarchar(max) NULL,
    [JobTitle] nvarchar(max) NULL,
    [StaffId] nvarchar(max) NULL,
    [ContactClass] nvarchar(max) NULL,
    [Company] nvarchar(max) NULL,
    [UserAccount] nvarchar(max) NULL,
    [DreamscapeUser] nvarchar(max) NULL,
    [Client] nvarchar(max) NULL,
    [Office] nvarchar(max) NULL,
    [Mobile] nvarchar(max) NULL,
    [Home] nvarchar(max) NULL,
    [Fax] nvarchar(max) NULL,
    [Other] nvarchar(max) NULL,
    [Bleeper] nvarchar(max) NULL,
    [Email1] nvarchar(max) NULL,
    [Email2] nvarchar(max) NULL,
    [LdapId] nvarchar(max) NULL,
    [PictureUrl] nvarchar(max) NULL,
    [Address] nvarchar(255) NULL,
    [Postcode] nvarchar(max) NULL,
    [Country] nvarchar(max) NULL,
    [IsProfileComplete] bit NOT NULL,
    [BuildingId] int NULL,
    [LocationId] int NULL,
    CONSTRAINT [PK_reporter_profiles] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_reporter_profiles_Buildings_BuildingId] FOREIGN KEY ([BuildingId]) REFERENCES [Buildings] ([Id]),
    CONSTRAINT [FK_reporter_profiles_Locations_LocationId] FOREIGN KEY ([LocationId]) REFERENCES [Locations] ([Id])
);

CREATE TABLE [UserDefinedLookups] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(100) NOT NULL,
    [Description] nvarchar(200) NOT NULL,
    CONSTRAINT [PK_UserDefinedLookups] PRIMARY KEY ([Id])
);

CREATE TABLE [reporter_profile_employment] (
    [ReporterProfileId] int NOT NULL,
    [DepartmentId] int NULL,
    [ElementId] int NULL,
    [BuildingId] int NULL,
    [DeptGroupId] int NULL,
    [ManagerId] int NULL,
    [LocationId] int NULL,
    [CostCentreId] int NULL,
    [CostCodeId] int NULL,
    CONSTRAINT [PK_reporter_profile_employment] PRIMARY KEY ([ReporterProfileId]),
    CONSTRAINT [FK_reporter_profile_employment_Buildings_BuildingId] FOREIGN KEY ([BuildingId]) REFERENCES [Buildings] ([Id]),
    CONSTRAINT [FK_reporter_profile_employment_CostCentres_CostCentreId] FOREIGN KEY ([CostCentreId]) REFERENCES [CostCentres] ([Id]),
    CONSTRAINT [FK_reporter_profile_employment_CostCodes_CostCodeId] FOREIGN KEY ([CostCodeId]) REFERENCES [CostCodes] ([Id]),
    CONSTRAINT [FK_reporter_profile_employment_Locations_LocationId] FOREIGN KEY ([LocationId]) REFERENCES [Locations] ([Id]),
    CONSTRAINT [FK_reporter_profile_employment_departments_DepartmentId] FOREIGN KEY ([DepartmentId]) REFERENCES [departments] ([Id]),
    CONSTRAINT [FK_reporter_profile_employment_dept_groups_DeptGroupId] FOREIGN KEY ([DeptGroupId]) REFERENCES [dept_groups] ([Id]),
    CONSTRAINT [FK_reporter_profile_employment_elements_ElementId] FOREIGN KEY ([ElementId]) REFERENCES [elements] ([Id]),
    CONSTRAINT [FK_reporter_profile_employment_reporter_profiles_ManagerId] FOREIGN KEY ([ManagerId]) REFERENCES [reporter_profiles] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_reporter_profile_employment_reporter_profiles_ReporterProfileId] FOREIGN KEY ([ReporterProfileId]) REFERENCES [reporter_profiles] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [reporter_profiles_general] (
    [ReporterProfileId] int NOT NULL,
    [EmployeeType] nvarchar(max) NULL,
    [DeskStatus] nvarchar(max) NULL,
    [Team] nvarchar(max) NULL,
    [DirectoryQty] int NOT NULL,
    [JoiningDate] datetime2 NULL,
    [IsFirstAider] bit NOT NULL,
    [IsFireWarden] bit NOT NULL,
    [SecurityNo] nvarchar(max) NULL,
    [PhotoIdNo] nvarchar(max) NULL,
    [CarRegistration1] nvarchar(max) NULL,
    [CarRegistration2] nvarchar(max) NULL,
    [CarPark] nvarchar(max) NULL,
    [Position] nvarchar(max) NULL,
    [Grade] nvarchar(max) NULL,
    [GridReference] nvarchar(max) NULL,
    [DeskNo] nvarchar(max) NULL,
    [LeavingDate] datetime2 NULL,
    [FirstAidExpiry] datetime2 NULL,
    [SecNoExpiry] datetime2 NULL,
    [Photograph] nvarchar(max) NULL,
    CONSTRAINT [PK_reporter_profiles_general] PRIMARY KEY ([ReporterProfileId]),
    CONSTRAINT [FK_reporter_profiles_general_reporter_profiles_ReporterProfileId] FOREIGN KEY ([ReporterProfileId]) REFERENCES [reporter_profiles] ([Id]) ON DELETE CASCADE
);

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Area', N'Key', N'Name', N'ShortDescription', N'Status') AND [object_id] = OBJECT_ID(N'[CostCentres]'))
    SET IDENTITY_INSERT [CostCentres] ON;
INSERT INTO [CostCentres] ([Id], [Area], [Key], [Name], [ShortDescription], [Status])
VALUES (1, N'0', N'General', N'General', N'', N'Active'),
(2, N'0', N'Repairs', N'Repairs', N'', N'Active');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Area', N'Key', N'Name', N'ShortDescription', N'Status') AND [object_id] = OBJECT_ID(N'[CostCentres]'))
    SET IDENTITY_INSERT [CostCentres] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Code', N'GroupingCode', N'Key', N'Mandatory', N'ShortDescription') AND [object_id] = OBJECT_ID(N'[CostCodes]'))
    SET IDENTITY_INSERT [CostCodes] ON;
INSERT INTO [CostCodes] ([Id], [Code], [GroupingCode], [Key], [Mandatory], [ShortDescription])
VALUES (1, N'MAINT-01', N'MAINT', N'CC-001', N'No', N'General Maintenance'),
(2, N'ELEC-01', N'ELEC', N'CC-002', N'Yes', N'Electrical Repairs'),
(3, N'PLUM-01', N'PLUM', N'CC-003', N'No', N'Plumbing Services');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Code', N'GroupingCode', N'Key', N'Mandatory', N'ShortDescription') AND [object_id] = OBJECT_ID(N'[CostCodes]'))
    SET IDENTITY_INSERT [CostCodes] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'Name') AND [object_id] = OBJECT_ID(N'[UserDefinedLookups]'))
    SET IDENTITY_INSERT [UserDefinedLookups] ON;
INSERT INTO [UserDefinedLookups] ([Id], [Description], [Name])
VALUES (1, N'L1 Description', N'L1'),
(2, N'L2 Description', N'L2'),
(3, N'L3 Description', N'L3'),
(4, N'L4 Description', N'L4'),
(5, N'L5 Description', N'L5'),
(6, N'L6 Description', N'L6'),
(7, N'L7 Description', N'L7'),
(8, N'L8 Description', N'L8'),
(9, N'L9 Description', N'L9'),
(10, N'L10 Description', N'L10');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'Name') AND [object_id] = OBJECT_ID(N'[UserDefinedLookups]'))
    SET IDENTITY_INSERT [UserDefinedLookups] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Code', N'Name') AND [object_id] = OBJECT_ID(N'[departments]'))
    SET IDENTITY_INSERT [departments] ON;
INSERT INTO [departments] ([Id], [Code], [Name])
VALUES (1, N'IT', N'Information Technology'),
(2, N'HR', N'Human Resources'),
(3, N'FIN', N'Finance'),
(4, N'OPS', N'Operations');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Code', N'Name') AND [object_id] = OBJECT_ID(N'[departments]'))
    SET IDENTITY_INSERT [departments] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Code', N'Name') AND [object_id] = OBJECT_ID(N'[dept_groups]'))
    SET IDENTITY_INSERT [dept_groups] ON;
INSERT INTO [dept_groups] ([Id], [Code], [Name])
VALUES (1, N'GRP-A', N'Group A'),
(2, N'GRP-B', N'Group B');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Code', N'Name') AND [object_id] = OBJECT_ID(N'[dept_groups]'))
    SET IDENTITY_INSERT [dept_groups] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Code', N'Name') AND [object_id] = OBJECT_ID(N'[elements]'))
    SET IDENTITY_INSERT [elements] ON;
INSERT INTO [elements] ([Id], [Code], [Name])
VALUES (1, N'EL01', N'Electrical'),
(2, N'PL01', N'Plumbing'),
(3, N'HVAC', N'HVAC');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Code', N'Name') AND [object_id] = OBJECT_ID(N'[elements]'))
    SET IDENTITY_INSERT [elements] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Address', N'Bleeper', N'BuildingId', N'Client', N'Company', N'ContactClass', N'Country', N'DreamscapeUser', N'Email1', N'Email2', N'Fax', N'FirstName', N'Home', N'IsProfileComplete', N'JobTitle', N'LdapId', N'LocationId', N'Mobile', N'Office', N'Other', N'PictureUrl', N'Postcode', N'StaffId', N'Surname', N'Title', N'UserAccount') AND [object_id] = OBJECT_ID(N'[reporter_profiles]'))
    SET IDENTITY_INSERT [reporter_profiles] ON;
INSERT INTO [reporter_profiles] ([Id], [Address], [Bleeper], [BuildingId], [Client], [Company], [ContactClass], [Country], [DreamscapeUser], [Email1], [Email2], [Fax], [FirstName], [Home], [IsProfileComplete], [JobTitle], [LdapId], [LocationId], [Mobile], [Office], [Other], [PictureUrl], [Postcode], [StaffId], [Surname], [Title], [UserAccount])
VALUES (1, NULL, NULL, NULL, NULL, N'ABC Services', NULL, NULL, NULL, N'john.doe@example.com', NULL, NULL, N'John', NULL, CAST(1 AS bit), N'Facilities Manager', NULL, NULL, N'0501234567', NULL, NULL, NULL, NULL, NULL, N'Doe', NULL, NULL),
(2, NULL, NULL, NULL, NULL, N'XYZ Corp', NULL, NULL, NULL, N'jane.smith@example.com', NULL, NULL, N'Jane', NULL, CAST(1 AS bit), N'Safety Officer', NULL, NULL, N'0507654321', NULL, NULL, NULL, NULL, NULL, N'Smith', NULL, NULL);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Address', N'Bleeper', N'BuildingId', N'Client', N'Company', N'ContactClass', N'Country', N'DreamscapeUser', N'Email1', N'Email2', N'Fax', N'FirstName', N'Home', N'IsProfileComplete', N'JobTitle', N'LdapId', N'LocationId', N'Mobile', N'Office', N'Other', N'PictureUrl', N'Postcode', N'StaffId', N'Surname', N'Title', N'UserAccount') AND [object_id] = OBJECT_ID(N'[reporter_profiles]'))
    SET IDENTITY_INSERT [reporter_profiles] OFF;

CREATE INDEX [IX_reporter_profile_employment_BuildingId] ON [reporter_profile_employment] ([BuildingId]);

CREATE INDEX [IX_reporter_profile_employment_CostCentreId] ON [reporter_profile_employment] ([CostCentreId]);

CREATE INDEX [IX_reporter_profile_employment_CostCodeId] ON [reporter_profile_employment] ([CostCodeId]);

CREATE INDEX [IX_reporter_profile_employment_DepartmentId] ON [reporter_profile_employment] ([DepartmentId]);

CREATE INDEX [IX_reporter_profile_employment_DeptGroupId] ON [reporter_profile_employment] ([DeptGroupId]);

CREATE INDEX [IX_reporter_profile_employment_ElementId] ON [reporter_profile_employment] ([ElementId]);

CREATE INDEX [IX_reporter_profile_employment_LocationId] ON [reporter_profile_employment] ([LocationId]);

CREATE INDEX [IX_reporter_profile_employment_ManagerId] ON [reporter_profile_employment] ([ManagerId]);

CREATE INDEX [IX_reporter_profiles_BuildingId] ON [reporter_profiles] ([BuildingId]);

CREATE INDEX [IX_reporter_profiles_LocationId] ON [reporter_profiles] ([LocationId]);

ALTER TABLE [WorkOrders] ADD CONSTRAINT [FK_WorkOrders_reporter_profiles_ReporterProfileId] FOREIGN KEY ([ReporterProfileId]) REFERENCES [reporter_profiles] ([Id]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260202121257_AddReporterEmployment', N'10.0.2');

COMMIT;
GO

BEGIN TRANSACTION;
CREATE TABLE [communication_preferences] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_communication_preferences] PRIMARY KEY ([Id])
);

CREATE TABLE [Companies] (
    [CompanyID] int NOT NULL IDENTITY,
    [CompanyName] nvarchar(255) NOT NULL,
    [CompanyCode] nvarchar(50) NOT NULL,
    [WebAddress] nvarchar(255) NULL,
    [Comments] nvarchar(max) NULL,
    [IsInternalSupplier] bit NOT NULL,
    [IsOnHold] bit NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NOT NULL,
    CONSTRAINT [PK_Companies] PRIMARY KEY ([CompanyID])
);

CREATE TABLE [contact_preferences] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_contact_preferences] PRIMARY KEY ([Id])
);

CREATE TABLE [Countries] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(100) NOT NULL,
    [Code] nvarchar(10) NULL,
    CONSTRAINT [PK_Countries] PRIMARY KEY ([Id])
);

CREATE TABLE [reporter_profile_notes] (
    [ReporterProfileId] int NOT NULL,
    [AdditionalNeeds] nvarchar(max) NULL,
    [Notes] nvarchar(max) NULL,
    [ImportantFlag] bit NOT NULL,
    CONSTRAINT [PK_reporter_profile_notes] PRIMARY KEY ([ReporterProfileId]),
    CONSTRAINT [FK_reporter_profile_notes_reporter_profiles_ReporterProfileId] FOREIGN KEY ([ReporterProfileId]) REFERENCES [reporter_profiles] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [CompanyAddresses] (
    [AddressID] int NOT NULL IDENTITY,
    [CompanyID] int NOT NULL,
    [AddressType] nvarchar(50) NOT NULL,
    [ContactName] nvarchar(255) NULL,
    [AddressText] nvarchar(max) NULL,
    [Postcode] nvarchar(20) NULL,
    [Country] nvarchar(100) NULL,
    [Telephone] nvarchar(50) NULL,
    [Fax] nvarchar(50) NULL,
    [Email] nvarchar(255) NULL,
    CONSTRAINT [PK_CompanyAddresses] PRIMARY KEY ([AddressID]),
    CONSTRAINT [FK_CompanyAddresses_Companies_CompanyID] FOREIGN KEY ([CompanyID]) REFERENCES [Companies] ([CompanyID]) ON DELETE CASCADE
);

CREATE TABLE [CompanyFinancials] (
    [CompanyID] int NOT NULL,
    [Category] nvarchar(100) NULL,
    [TaxNumber] nvarchar(100) NULL,
    [CreditRisk] decimal(18,2) NOT NULL,
    [InvoicePrefix] nvarchar(50) NULL,
    [NextInvoiceNumber] int NOT NULL,
    [NextPONumber] int NOT NULL,
    [NextPORequestNumber] int NOT NULL,
    CONSTRAINT [PK_CompanyFinancials] PRIMARY KEY ([CompanyID]),
    CONSTRAINT [FK_CompanyFinancials_Companies_CompanyID] FOREIGN KEY ([CompanyID]) REFERENCES [Companies] ([CompanyID]) ON DELETE CASCADE
);

CREATE TABLE [reporter_profile_communications] (
    [ReporterProfileId] int NOT NULL,
    [CommunicationPreferenceId] int NULL,
    [ContactPreferenceId] int NULL,
    [PreferredContactDate] datetime2 NULL,
    CONSTRAINT [PK_reporter_profile_communications] PRIMARY KEY ([ReporterProfileId]),
    CONSTRAINT [FK_reporter_profile_communications_communication_preferences_CommunicationPreferenceId] FOREIGN KEY ([CommunicationPreferenceId]) REFERENCES [communication_preferences] ([Id]),
    CONSTRAINT [FK_reporter_profile_communications_contact_preferences_ContactPreferenceId] FOREIGN KEY ([ContactPreferenceId]) REFERENCES [contact_preferences] ([Id]),
    CONSTRAINT [FK_reporter_profile_communications_reporter_profiles_ReporterProfileId] FOREIGN KEY ([ReporterProfileId]) REFERENCES [reporter_profiles] ([Id]) ON DELETE CASCADE
);

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[communication_preferences]'))
    SET IDENTITY_INSERT [communication_preferences] ON;
INSERT INTO [communication_preferences] ([Id], [Name])
VALUES (1, N'Email'),
(2, N'Phone'),
(3, N'SMS'),
(4, N'In Person'),
(5, N'Portal Notification');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[communication_preferences]'))
    SET IDENTITY_INSERT [communication_preferences] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[contact_preferences]'))
    SET IDENTITY_INSERT [contact_preferences] ON;
INSERT INTO [contact_preferences] ([Id], [Name])
VALUES (1, N'Office Hours Only'),
(2, N'Anytime'),
(3, N'Emergency Only'),
(4, N'No Phone Calls'),
(5, N'Email Only');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[contact_preferences]'))
    SET IDENTITY_INSERT [contact_preferences] OFF;

CREATE INDEX [IX_CompanyAddresses_CompanyID] ON [CompanyAddresses] ([CompanyID]);

CREATE INDEX [IX_reporter_profile_communications_CommunicationPreferenceId] ON [reporter_profile_communications] ([CommunicationPreferenceId]);

CREATE INDEX [IX_reporter_profile_communications_ContactPreferenceId] ON [reporter_profile_communications] ([ContactPreferenceId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260204121603_AddCompanyTables', N'10.0.2');

COMMIT;
GO

BEGIN TRANSACTION;
ALTER TABLE [CompanyAddresses] DROP CONSTRAINT [FK_CompanyAddresses_Companies_CompanyID];

ALTER TABLE [CompanyFinancials] DROP CONSTRAINT [FK_CompanyFinancials_Companies_CompanyID];

ALTER TABLE [WorkOrders] DROP CONSTRAINT [FK_WorkOrders_Contracts_ContractId];

ALTER TABLE [Countries] DROP CONSTRAINT [PK_Countries];

ALTER TABLE [Companies] DROP CONSTRAINT [PK_Companies];

ALTER TABLE [Contracts] DROP CONSTRAINT [PK_Contracts];

ALTER TABLE [CompanyFinancials] DROP CONSTRAINT [PK_CompanyFinancials];

ALTER TABLE [CompanyAddresses] DROP CONSTRAINT [PK_CompanyAddresses];

DECLARE @var1 nvarchar(max);
SELECT @var1 = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Buildings]') AND [c].[name] = N'Address');
IF @var1 IS NOT NULL EXEC(N'ALTER TABLE [Buildings] DROP CONSTRAINT ' + @var1 + ';');
ALTER TABLE [Buildings] DROP COLUMN [Address];

DECLARE @var2 nvarchar(max);
SELECT @var2 = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Buildings]') AND [c].[name] = N'Country');
IF @var2 IS NOT NULL EXEC(N'ALTER TABLE [Buildings] DROP CONSTRAINT ' + @var2 + ';');
ALTER TABLE [Buildings] DROP COLUMN [Country];

DECLARE @var3 nvarchar(max);
SELECT @var3 = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Buildings]') AND [c].[name] = N'PostCode');
IF @var3 IS NOT NULL EXEC(N'ALTER TABLE [Buildings] DROP CONSTRAINT ' + @var3 + ';');
ALTER TABLE [Buildings] DROP COLUMN [PostCode];

EXEC sp_rename N'[Countries]', N'countries', 'OBJECT';

EXEC sp_rename N'[Companies]', N'companies', 'OBJECT';

EXEC sp_rename N'[Contracts]', N'contracts', 'OBJECT';
ALTER SCHEMA [dbo] TRANSFER [contracts];

EXEC sp_rename N'[CompanyFinancials]', N'company_financials', 'OBJECT';

EXEC sp_rename N'[CompanyAddresses]', N'company_addresses', 'OBJECT';

EXEC sp_rename N'[Priorities].[Description]', N'Name', 'COLUMN';

EXEC sp_rename N'[dbo].[contracts].[Id]', N'ContractId', 'COLUMN';

EXEC sp_rename N'[company_addresses].[IX_CompanyAddresses_CompanyID]', N'IX_company_addresses_CompanyID', 'INDEX';

ALTER TABLE [Priorities] ADD [CreatedBy] nvarchar(max) NOT NULL DEFAULT N'';

ALTER TABLE [Priorities] ADD [CreatedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';

ALTER TABLE [Priorities] ADD [IsActive] bit NOT NULL DEFAULT CAST(0 AS bit);

ALTER TABLE [Priorities] ADD [ModifiedBy] nvarchar(max) NULL;

ALTER TABLE [Priorities] ADD [ModifiedDate] datetime2 NULL;

ALTER TABLE [Priorities] ADD [PostSchedulingSlaTypeId] int NULL;

ALTER TABLE [Priorities] ADD [PreSchedulingSlaTypeId] int NULL;

ALTER TABLE [Priorities] ADD [SchedulingWeight] int NOT NULL DEFAULT 0;

ALTER TABLE [Buildings] ADD [CreatedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';

ALTER TABLE [Buildings] ADD [IsActive] bit NOT NULL DEFAULT CAST(0 AS bit);

ALTER TABLE [Buildings] ADD [ModifiedDate] datetime2 NULL;

DECLARE @var4 nvarchar(max);
SELECT @var4 = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[contracts]') AND [c].[name] = N'Title');
IF @var4 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[contracts] DROP CONSTRAINT ' + @var4 + ';');
ALTER TABLE [dbo].[contracts] ALTER COLUMN [Title] nvarchar(255) NOT NULL;

DECLARE @var5 nvarchar(max);
SELECT @var5 = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dbo].[contracts]') AND [c].[name] = N'Reference');
IF @var5 IS NOT NULL EXEC(N'ALTER TABLE [dbo].[contracts] DROP CONSTRAINT ' + @var5 + ';');
ALTER TABLE [dbo].[contracts] ALTER COLUMN [Reference] nvarchar(100) NOT NULL;

ALTER TABLE [dbo].[contracts] ADD [ContractStatus] nvarchar(50) NULL;

ALTER TABLE [dbo].[contracts] ADD [CreatedBy] nvarchar(100) NULL;

ALTER TABLE [dbo].[contracts] ADD [CreatedDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';

ALTER TABLE [dbo].[contracts] ADD [Currency] nvarchar(10) NULL;

ALTER TABLE [dbo].[contracts] ADD [ExcludesPpmsFromSla] bit NOT NULL DEFAULT CAST(0 AS bit);

ALTER TABLE [dbo].[contracts] ADD [FamilyTaskOverride] bit NOT NULL DEFAULT CAST(0 AS bit);

ALTER TABLE [dbo].[contracts] ADD [Fax] nvarchar(50) NULL;

ALTER TABLE [dbo].[contracts] ADD [FinishDate] datetime2 NULL;

ALTER TABLE [dbo].[contracts] ADD [FullPpmId] bit NOT NULL DEFAULT CAST(0 AS bit);

ALTER TABLE [dbo].[contracts] ADD [Hours] int NOT NULL DEFAULT 0;

ALTER TABLE [dbo].[contracts] ADD [IgnoreDatesForContractStatus] bit NOT NULL DEFAULT CAST(0 AS bit);

ALTER TABLE [dbo].[contracts] ADD [IsActive] bit NOT NULL DEFAULT CAST(0 AS bit);

ALTER TABLE [dbo].[contracts] ADD [ModifiedBy] nvarchar(100) NULL;

ALTER TABLE [dbo].[contracts] ADD [ModifiedDate] datetime2 NULL;

ALTER TABLE [dbo].[contracts] ADD [PrefixTaskIds] bit NOT NULL DEFAULT CAST(0 AS bit);

ALTER TABLE [dbo].[contracts] ADD [ReviewDate] datetime2 NULL;

ALTER TABLE [dbo].[contracts] ADD [SchedulableByDefault] bit NOT NULL DEFAULT CAST(0 AS bit);

ALTER TABLE [dbo].[contracts] ADD [Skill360Id] int NULL;

ALTER TABLE [dbo].[contracts] ADD [StartDate] datetime2 NULL;

ALTER TABLE [dbo].[contracts] ADD [Sum] decimal(18,2) NOT NULL DEFAULT 0.0;

ALTER TABLE [dbo].[contracts] ADD [Supervisors] nvarchar(1000) NULL;

ALTER TABLE [dbo].[contracts] ADD [SupplierId] int NULL;

ALTER TABLE [dbo].[contracts] ADD [TaskPrefix] nvarchar(50) NULL;

ALTER TABLE [dbo].[contracts] ADD [TaxCode] nvarchar(50) NULL;

ALTER TABLE [dbo].[contracts] ADD [TaxRate] decimal(18,2) NOT NULL DEFAULT 0.0;

ALTER TABLE [dbo].[contracts] ADD [Telephone] nvarchar(50) NULL;

ALTER TABLE [dbo].[contracts] ADD [Type] nvarchar(50) NULL;

ALTER TABLE [dbo].[contracts] ADD [Web] nvarchar(255) NULL;

ALTER TABLE [countries] ADD CONSTRAINT [PK_countries] PRIMARY KEY ([Id]);

ALTER TABLE [companies] ADD CONSTRAINT [PK_companies] PRIMARY KEY ([CompanyID]);

ALTER TABLE [dbo].[contracts] ADD CONSTRAINT [PK_contracts] PRIMARY KEY ([ContractId]);

ALTER TABLE [company_financials] ADD CONSTRAINT [PK_company_financials] PRIMARY KEY ([CompanyID]);

ALTER TABLE [company_addresses] ADD CONSTRAINT [PK_company_addresses] PRIMARY KEY ([AddressID]);

CREATE TABLE [areas] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_areas] PRIMARY KEY ([Id])
);

CREATE TABLE [auto_create_task_po_options] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(100) NOT NULL,
    CONSTRAINT [PK_auto_create_task_po_options] PRIMARY KEY ([Id])
);

CREATE TABLE [building_branches] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_building_branches] PRIMARY KEY ([Id])
);

CREATE TABLE [building_clients] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_building_clients] PRIMARY KEY ([Id])
);

CREATE TABLE [building_complexes] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_building_complexes] PRIMARY KEY ([Id])
);

CREATE TABLE [building_details] (
    [Id] int NOT NULL IDENTITY,
    [BuildingId] int NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NULL,
    CONSTRAINT [PK_building_details] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_building_details_Buildings_BuildingId] FOREIGN KEY ([BuildingId]) REFERENCES [Buildings] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [building_general] (
    [Id] int NOT NULL IDENTITY,
    [BuildingId] int NOT NULL,
    [ComplexId] int NULL,
    [TimeZoneId] int NULL,
    [Address] nvarchar(max) NULL,
    [Freeholder] nvarchar(max) NULL,
    [IsDeliveryAddress] bit NOT NULL,
    [BuildingTypeId] int NULL,
    [ClientId] int NULL,
    [BranchId] int NULL,
    [Postcode] nvarchar(max) NULL,
    [HasDisabledAccess] bit NOT NULL,
    [Country] nvarchar(max) NULL,
    [SchedulingAddTime] time NULL,
    [CalendarId] int NULL,
    [LackOfNetworkCoverage] bit NOT NULL,
    [PurchasePrice] decimal(18,2) NULL,
    [PurchaseDate] datetime2 NULL,
    [PropertyValue] decimal(18,2) NULL,
    [InsuranceValue] decimal(18,2) NULL,
    [BuildingInsurer] nvarchar(max) NULL,
    [OccupancyType] nvarchar(max) NULL,
    [NoOfFloors] int NULL,
    [NoOfOccupiedFloors] int NULL,
    [IsListedBuilding] bit NOT NULL,
    [CostCentreId] int NULL,
    [OpenFrom] time NULL,
    [OpenTo] time NULL,
    [Monday] bit NOT NULL,
    [Tuesday] bit NOT NULL,
    [Wednesday] bit NOT NULL,
    [Thursday] bit NOT NULL,
    [Friday] bit NOT NULL,
    [Saturday] bit NOT NULL,
    [Sunday] bit NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NULL,
    CONSTRAINT [PK_building_general] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_building_general_Buildings_BuildingId] FOREIGN KEY ([BuildingId]) REFERENCES [Buildings] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [building_geographic] (
    [Id] int NOT NULL IDENTITY,
    [BuildingId] int NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NULL,
    CONSTRAINT [PK_building_geographic] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_building_geographic_Buildings_BuildingId] FOREIGN KEY ([BuildingId]) REFERENCES [Buildings] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [building_notes] (
    [Id] int NOT NULL IDENTITY,
    [BuildingId] int NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NULL,
    CONSTRAINT [PK_building_notes] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_building_notes_Buildings_BuildingId] FOREIGN KEY ([BuildingId]) REFERENCES [Buildings] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [building_other] (
    [Id] int NOT NULL IDENTITY,
    [BuildingId] int NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NULL,
    CONSTRAINT [PK_building_other] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_building_other_Buildings_BuildingId] FOREIGN KEY ([BuildingId]) REFERENCES [Buildings] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [building_types] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_building_types] PRIMARY KEY ([Id])
);

CREATE TABLE [calendars] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_calendars] PRIMARY KEY ([Id])
);

CREATE TABLE [charge_period_types] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(100) NOT NULL,
    [IsActive] bit NOT NULL,
    CONSTRAINT [PK_charge_period_types] PRIMARY KEY ([Id])
);

CREATE TABLE [company_insurances] (
    [CompanyID] int NOT NULL,
    [FromDate] datetime2 NULL,
    [ExpiryDate] datetime2 NULL,
    [RenewalDate] datetime2 NULL,
    [PolicyDetails] nvarchar(2500) NULL,
    CONSTRAINT [PK_company_insurances] PRIMARY KEY ([CompanyID]),
    CONSTRAINT [FK_company_insurances_companies_CompanyID] FOREIGN KEY ([CompanyID]) REFERENCES [companies] ([CompanyID]) ON DELETE CASCADE
);

CREATE TABLE [contract_auto_despatch_options] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(100) NOT NULL,
    CONSTRAINT [PK_contract_auto_despatch_options] PRIMARY KEY ([Id])
);

CREATE TABLE [contract_contract_hours] (
    [ContractContractHoursId] int NOT NULL IDENTITY,
    [ContractId] int NOT NULL,
    [UseAvailabilityTimes] bit NOT NULL,
    [MondayFrom] time NULL,
    [MondayTo] time NULL,
    [TuesdayFrom] time NULL,
    [TuesdayTo] time NULL,
    [WednesdayFrom] time NULL,
    [WednesdayTo] time NULL,
    [ThursdayFrom] time NULL,
    [ThursdayTo] time NULL,
    [FridayFrom] time NULL,
    [FridayTo] time NULL,
    [SaturdayFrom] time NULL,
    [SaturdayTo] time NULL,
    [SundayFrom] time NULL,
    [SundayTo] time NULL,
    [Comments] nvarchar(4000) NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NULL,
    CONSTRAINT [PK_contract_contract_hours] PRIMARY KEY ([ContractContractHoursId]),
    CONSTRAINT [FK_contract_contract_hours_contracts_ContractId] FOREIGN KEY ([ContractId]) REFERENCES [dbo].[contracts] ([ContractId]) ON DELETE CASCADE
);

CREATE TABLE [contract_cost_calc_types] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(100) NOT NULL,
    CONSTRAINT [PK_contract_cost_calc_types] PRIMARY KEY ([Id])
);

CREATE TABLE [contract_gateway_options] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(100) NOT NULL,
    CONSTRAINT [PK_contract_gateway_options] PRIMARY KEY ([Id])
);

CREATE TABLE [floors] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_floors] PRIMARY KEY ([Id])
);

CREATE TABLE [location_conditions] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_location_conditions] PRIMARY KEY ([Id])
);

CREATE TABLE [location_notes] (
    [Id] int NOT NULL IDENTITY,
    [LocationId] int NOT NULL,
    [Notes] nvarchar(1500) NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NULL,
    CONSTRAINT [PK_location_notes] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_location_notes_Locations_LocationId] FOREIGN KEY ([LocationId]) REFERENCES [Locations] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [location_types] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_location_types] PRIMARY KEY ([Id])
);

CREATE TABLE [locational_status] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_locational_status] PRIMARY KEY ([Id])
);

CREATE TABLE [months_of_year] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(20) NOT NULL,
    CONSTRAINT [PK_months_of_year] PRIMARY KEY ([Id])
);

CREATE TABLE [ppm_issue_templates] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(100) NOT NULL,
    CONSTRAINT [PK_ppm_issue_templates] PRIMARY KEY ([Id])
);

CREATE TABLE [service_payment_types] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(150) NOT NULL,
    [Description] nvarchar(500) NULL,
    [IsActive] bit NOT NULL,
    CONSTRAINT [PK_service_payment_types] PRIMARY KEY ([Id])
);

CREATE TABLE [Skills] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(100) NOT NULL,
    CONSTRAINT [PK_Skills] PRIMARY KEY ([Id])
);

CREATE TABLE [sla_types] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(100) NOT NULL,
    CONSTRAINT [PK_sla_types] PRIMARY KEY ([Id])
);

CREATE TABLE [sor_approval_sources] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(100) NOT NULL,
    CONSTRAINT [PK_sor_approval_sources] PRIMARY KEY ([Id])
);

CREATE TABLE [space_functions] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_space_functions] PRIMARY KEY ([Id])
);

CREATE TABLE [task_event_matrices] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(100) NOT NULL,
    CONSTRAINT [PK_task_event_matrices] PRIMARY KEY ([Id])
);

CREATE TABLE [time_zone_lookups] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    [Offset] nvarchar(max) NULL,
    CONSTRAINT [PK_time_zone_lookups] PRIMARY KEY ([Id])
);

CREATE TABLE [user_accounts] (
    [UserID] int NOT NULL IDENTITY,
    [LoginName] nvarchar(100) NOT NULL,
    [FullName] nvarchar(200) NOT NULL,
    [Email] nvarchar(255) NOT NULL,
    [LDAPAccount] nvarchar(100) NOT NULL,
    [Password] nvarchar(100) NOT NULL,
    [Description] nvarchar(255) NOT NULL,
    [UseWindowsAuth] bit NOT NULL,
    [AccountDisabled] bit NOT NULL,
    [LockedOut] bit NOT NULL,
    [GuestAccount] bit NOT NULL,
    [IntuitiveUser] bit NOT NULL,
    [IntuitiveContractFiltersEnabled] bit NOT NULL,
    [ForceChangePassword] bit NOT NULL,
    [PasswordNeverExpires] bit NOT NULL,
    [TranslationSet] nvarchar(100) NOT NULL,
    [AccountProfile] nvarchar(100) NOT NULL,
    [TimeZone] nvarchar(100) NOT NULL,
    [IntuitiveUserRole] nvarchar(100) NOT NULL,
    [ExpiryDate] datetime2 NULL,
    [Notes] nvarchar(max) NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NOT NULL,
    CONSTRAINT [PK_user_accounts] PRIMARY KEY ([UserID])
);

CREATE TABLE [week_days] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(20) NOT NULL,
    CONSTRAINT [PK_week_days] PRIMARY KEY ([Id])
);

CREATE TABLE [location_other] (
    [Id] int NOT NULL IDENTITY,
    [LocationId] int NOT NULL,
    [IsAV] bit NOT NULL,
    [IsVideoConf] bit NOT NULL,
    [IsTeleConf] bit NOT NULL,
    [IsCatering] bit NOT NULL,
    [HasWindow] bit NOT NULL,
    [HasITFacilities] bit NOT NULL,
    [HasDisabledAccess] bit NOT NULL,
    [NetUsableSpace] decimal(18,2) NULL,
    [ServiceCharge] decimal(18,2) NULL,
    [Rate] decimal(18,2) NULL,
    [PerId] int NULL,
    [CostCentreId] int NULL,
    [Latitude] decimal(10,6) NULL,
    [Longitude] decimal(10,6) NULL,
    [Elevation] decimal(10,2) NULL,
    [CeilingHeight] decimal(10,2) NULL,
    [ExternalSystem] nvarchar(200) NULL,
    [ExternalObject] nvarchar(200) NULL,
    [ExternalIdentifier] nvarchar(200) NULL,
    [GISReference] nvarchar(200) NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NULL,
    CONSTRAINT [PK_location_other] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_location_other_CostCentres_CostCentreId] FOREIGN KEY ([CostCentreId]) REFERENCES [CostCentres] ([Id]),
    CONSTRAINT [FK_location_other_Locations_LocationId] FOREIGN KEY ([LocationId]) REFERENCES [Locations] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_location_other_charge_period_types_PerId] FOREIGN KEY ([PerId]) REFERENCES [charge_period_types] ([Id])
);

CREATE TABLE [contract_payment_mechanism] (
    [Id] int NOT NULL IDENTITY,
    [ContractId] int NOT NULL,
    [ServicePaymentId] int NULL,
    [Percentage] decimal(18,2) NOT NULL,
    [GeneratePerCalendarSession] bit NOT NULL,
    [GenerateFailedPeriods] bit NOT NULL,
    [Response] bit NOT NULL,
    [Attend] bit NOT NULL,
    [Contain] bit NOT NULL,
    [Fix] bit NOT NULL,
    [UserDefined] bit NOT NULL,
    [CalendarSessionResponseTime] nvarchar(200) NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NULL,
    CONSTRAINT [PK_contract_payment_mechanism] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_contract_payment_mechanism_contracts_ContractId] FOREIGN KEY ([ContractId]) REFERENCES [dbo].[contracts] ([ContractId]) ON DELETE CASCADE,
    CONSTRAINT [FK_contract_payment_mechanism_service_payment_types_ServicePaymentId] FOREIGN KEY ([ServicePaymentId]) REFERENCES [service_payment_types] ([Id])
);

CREATE TABLE [contract_purchasing] (
    [ContractPurchasingId] int NOT NULL IDENTITY,
    [ContractId] int NOT NULL,
    [EnableStandardPurchaseOrdersForTasks] bit NOT NULL,
    [AllowMultiTaskPurchaseOrders] bit NOT NULL,
    [AllowAdvancedHelpdeskPOCreation] bit NOT NULL,
    [EnableTaskWorkOrderPOFromEstimates] bit NOT NULL,
    [CreatePOLinesFromTaskActions] bit NOT NULL,
    [AutoReceiptCompletedTaskPOs] bit NOT NULL,
    [AutoCreateTaskWorkOrderPOsId] int NULL,
    [RequireApprovalForNewSORs] bit NOT NULL,
    [SORApprovalSourceId] int NULL,
    [SORApprovalThreshold] decimal(18,2) NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NULL,
    CONSTRAINT [PK_contract_purchasing] PRIMARY KEY ([ContractPurchasingId]),
    CONSTRAINT [FK_contract_purchasing_auto_create_task_po_options_AutoCreateTaskWorkOrderPOsId] FOREIGN KEY ([AutoCreateTaskWorkOrderPOsId]) REFERENCES [auto_create_task_po_options] ([Id]),
    CONSTRAINT [FK_contract_purchasing_contracts_ContractId] FOREIGN KEY ([ContractId]) REFERENCES [dbo].[contracts] ([ContractId]) ON DELETE CASCADE,
    CONSTRAINT [FK_contract_purchasing_sor_approval_sources_SORApprovalSourceId] FOREIGN KEY ([SORApprovalSourceId]) REFERENCES [sor_approval_sources] ([Id])
);

CREATE TABLE [location_general] (
    [Id] int NOT NULL IDENTITY,
    [LocationId] int NOT NULL,
    [BuildingId] int NULL,
    [FloorId] int NULL,
    [Description] nvarchar(500) NULL,
    [AreaId] int NULL,
    [Telephone] nvarchar(50) NULL,
    [LocationNumber] nvarchar(100) NULL,
    [Barcode] nvarchar(100) NULL,
    [PowerPoints] int NULL,
    [NetworkPoints] int NULL,
    [CalendarId] int NULL,
    [SchedulingWeight] int NULL,
    [Is24Hours] bit NOT NULL,
    [IsExamCapable] bit NOT NULL,
    [StartTime] time NULL,
    [FinishTime] time NULL,
    [SetupTimeMinutes] int NULL,
    [ClosureTimeMinutes] int NULL,
    [StandardSeats] int NULL,
    [MaxSeats] int NULL,
    [ExamSeats] int NULL,
    [LocationUrl] nvarchar(500) NULL,
    [LocationalStatusId] int NULL,
    [LocationTypeId] int NULL,
    [SpaceFunctionId] int NULL,
    [ConditionId] int NULL,
    [IsStockLocation] bit NOT NULL,
    [IsMobileLocation] bit NOT NULL,
    [IsStockIssueApprovalRequired] bit NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [ModifiedDate] datetime2 NULL,
    CONSTRAINT [PK_location_general] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_location_general_Buildings_BuildingId] FOREIGN KEY ([BuildingId]) REFERENCES [Buildings] ([Id]),
    CONSTRAINT [FK_location_general_Locations_LocationId] FOREIGN KEY ([LocationId]) REFERENCES [Locations] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_location_general_areas_AreaId] FOREIGN KEY ([AreaId]) REFERENCES [areas] ([Id]),
    CONSTRAINT [FK_location_general_calendars_CalendarId] FOREIGN KEY ([CalendarId]) REFERENCES [calendars] ([Id]),
    CONSTRAINT [FK_location_general_floors_FloorId] FOREIGN KEY ([FloorId]) REFERENCES [floors] ([Id]),
    CONSTRAINT [FK_location_general_location_conditions_ConditionId] FOREIGN KEY ([ConditionId]) REFERENCES [location_conditions] ([Id]),
    CONSTRAINT [FK_location_general_location_types_LocationTypeId] FOREIGN KEY ([LocationTypeId]) REFERENCES [location_types] ([Id]),
    CONSTRAINT [FK_location_general_locational_status_LocationalStatusId] FOREIGN KEY ([LocationalStatusId]) REFERENCES [locational_status] ([Id]),
    CONSTRAINT [FK_location_general_space_functions_SpaceFunctionId] FOREIGN KEY ([SpaceFunctionId]) REFERENCES [space_functions] ([Id])
);

CREATE TABLE [contract_options] (
    [ContractOptionId] int NOT NULL IDENTITY,
    [ContractId] int NOT NULL,
    [UseTimeRecordsForMarkedAsCompleteDate] bit NOT NULL,
    [MakeTimesheetReferenceCompulsory] bit NOT NULL,
    [TaskEventMatrixId] int NULL,
    [EnableRequestedStatusForNewBreakdownTasks] bit NOT NULL,
    [DefaultLevelOfCompletionId] int NULL,
    [AutoSendTasksToGatewayId] int NULL,
    [DefaultCostCalculationTypeId] int NULL,
    [EnableAppointments] bit NOT NULL,
    [AutoDespatchAppointmentsId] int NULL,
    [FirstDayOfWeekId] int NULL,
    [FirstMonthOfYearId] int NULL,
    [BuildDormantPpmsYearsInAdvance] int NOT NULL,
    [PromptBeforeReschedulingShiftablePpms] bit NOT NULL,
    [PpmIssueTemplateId] int NULL,
    CONSTRAINT [PK_contract_options] PRIMARY KEY ([ContractOptionId]),
    CONSTRAINT [FK_contract_options_LevelOfCompletions_DefaultLevelOfCompletionId] FOREIGN KEY ([DefaultLevelOfCompletionId]) REFERENCES [LevelOfCompletions] ([Id]),
    CONSTRAINT [FK_contract_options_contract_auto_despatch_options_AutoDespatchAppointmentsId] FOREIGN KEY ([AutoDespatchAppointmentsId]) REFERENCES [contract_auto_despatch_options] ([Id]),
    CONSTRAINT [FK_contract_options_contract_cost_calc_types_DefaultCostCalculationTypeId] FOREIGN KEY ([DefaultCostCalculationTypeId]) REFERENCES [contract_cost_calc_types] ([Id]),
    CONSTRAINT [FK_contract_options_contract_gateway_options_AutoSendTasksToGatewayId] FOREIGN KEY ([AutoSendTasksToGatewayId]) REFERENCES [contract_gateway_options] ([Id]),
    CONSTRAINT [FK_contract_options_contracts_ContractId] FOREIGN KEY ([ContractId]) REFERENCES [dbo].[contracts] ([ContractId]) ON DELETE CASCADE,
    CONSTRAINT [FK_contract_options_months_of_year_FirstMonthOfYearId] FOREIGN KEY ([FirstMonthOfYearId]) REFERENCES [months_of_year] ([Id]),
    CONSTRAINT [FK_contract_options_ppm_issue_templates_PpmIssueTemplateId] FOREIGN KEY ([PpmIssueTemplateId]) REFERENCES [ppm_issue_templates] ([Id]),
    CONSTRAINT [FK_contract_options_task_event_matrices_TaskEventMatrixId] FOREIGN KEY ([TaskEventMatrixId]) REFERENCES [task_event_matrices] ([Id]),
    CONSTRAINT [FK_contract_options_week_days_FirstDayOfWeekId] FOREIGN KEY ([FirstDayOfWeekId]) REFERENCES [week_days] ([Id])
);

UPDATE [Buildings] SET [CreatedDate] = '2026-02-18T14:23:45.7479125+04:00', [IsActive] = CAST(1 AS bit), [ModifiedDate] = NULL
WHERE [Id] = 1;
SELECT @@ROWCOUNT;


UPDATE [Buildings] SET [CreatedDate] = '2026-02-18T14:23:45.7480853+04:00', [IsActive] = CAST(1 AS bit), [ModifiedDate] = NULL
WHERE [Id] = 2;
SELECT @@ROWCOUNT;


UPDATE [Buildings] SET [CreatedDate] = '2026-02-18T14:23:45.7480927+04:00', [IsActive] = CAST(1 AS bit), [ModifiedDate] = NULL
WHERE [Id] = 3;
SELECT @@ROWCOUNT;


UPDATE [Buildings] SET [CreatedDate] = '2026-02-18T14:23:45.7480930+04:00', [IsActive] = CAST(1 AS bit), [ModifiedDate] = NULL
WHERE [Id] = 4;
SELECT @@ROWCOUNT;


UPDATE [Buildings] SET [CreatedDate] = '2026-02-18T14:23:45.7480932+04:00', [IsActive] = CAST(1 AS bit), [ModifiedDate] = NULL
WHERE [Id] = 5;
SELECT @@ROWCOUNT;


UPDATE [Buildings] SET [CreatedDate] = '2026-02-18T14:23:45.7480934+04:00', [IsActive] = CAST(1 AS bit), [ModifiedDate] = NULL
WHERE [Id] = 6;
SELECT @@ROWCOUNT;


UPDATE [Buildings] SET [CreatedDate] = '2026-02-18T14:23:45.7480937+04:00', [IsActive] = CAST(1 AS bit), [ModifiedDate] = NULL
WHERE [Id] = 7;
SELECT @@ROWCOUNT;


UPDATE [Buildings] SET [CreatedDate] = '2026-02-18T14:23:45.7480939+04:00', [IsActive] = CAST(1 AS bit), [ModifiedDate] = NULL
WHERE [Id] = 8;
SELECT @@ROWCOUNT;


UPDATE [Buildings] SET [CreatedDate] = '2026-02-18T14:23:45.7480942+04:00', [IsActive] = CAST(1 AS bit), [ModifiedDate] = NULL
WHERE [Id] = 9;
SELECT @@ROWCOUNT;


UPDATE [Buildings] SET [CreatedDate] = '2026-02-18T14:23:45.7480944+04:00', [IsActive] = CAST(1 AS bit), [ModifiedDate] = NULL
WHERE [Id] = 10;
SELECT @@ROWCOUNT;


UPDATE [Priorities] SET [CreatedBy] = N'System', [CreatedDate] = '2026-02-18T14:23:45.7433078+04:00', [IsActive] = CAST(1 AS bit), [ModifiedBy] = NULL, [ModifiedDate] = NULL, [PostSchedulingSlaTypeId] = NULL, [PreSchedulingSlaTypeId] = NULL, [SchedulingWeight] = 100
WHERE [Id] = 1;
SELECT @@ROWCOUNT;


UPDATE [Priorities] SET [CreatedBy] = N'System', [CreatedDate] = '2026-02-18T14:23:45.7458439+04:00', [IsActive] = CAST(1 AS bit), [ModifiedBy] = NULL, [ModifiedDate] = NULL, [PostSchedulingSlaTypeId] = NULL, [PreSchedulingSlaTypeId] = NULL, [SchedulingWeight] = 80
WHERE [Id] = 2;
SELECT @@ROWCOUNT;


UPDATE [Priorities] SET [CreatedBy] = N'System', [CreatedDate] = '2026-02-18T14:23:45.7458485+04:00', [IsActive] = CAST(1 AS bit), [ModifiedBy] = NULL, [ModifiedDate] = NULL, [PostSchedulingSlaTypeId] = NULL, [PreSchedulingSlaTypeId] = NULL, [SchedulingWeight] = 50
WHERE [Id] = 3;
SELECT @@ROWCOUNT;


UPDATE [Priorities] SET [CreatedBy] = N'System', [CreatedDate] = '2026-02-18T14:23:45.7458488+04:00', [IsActive] = CAST(1 AS bit), [ModifiedBy] = NULL, [ModifiedDate] = NULL, [PostSchedulingSlaTypeId] = NULL, [PreSchedulingSlaTypeId] = NULL, [SchedulingWeight] = 20
WHERE [Id] = 4;
SELECT @@ROWCOUNT;


UPDATE [Priorities] SET [CreatedBy] = N'System', [CreatedDate] = '2026-02-18T14:23:45.7458490+04:00', [IsActive] = CAST(1 AS bit), [ModifiedBy] = NULL, [ModifiedDate] = NULL, [PostSchedulingSlaTypeId] = NULL, [PreSchedulingSlaTypeId] = NULL, [SchedulingWeight] = 10
WHERE [Id] = 5;
SELECT @@ROWCOUNT;


UPDATE [Priorities] SET [CreatedBy] = N'System', [CreatedDate] = '2026-02-18T14:23:45.7458493+04:00', [IsActive] = CAST(1 AS bit), [ModifiedBy] = NULL, [ModifiedDate] = NULL, [PostSchedulingSlaTypeId] = NULL, [PreSchedulingSlaTypeId] = NULL, [SchedulingWeight] = 0
WHERE [Id] = 6;
SELECT @@ROWCOUNT;


UPDATE [Priorities] SET [CreatedBy] = N'System', [CreatedDate] = '2026-02-18T14:23:45.7458572+04:00', [IsActive] = CAST(1 AS bit), [ModifiedBy] = NULL, [ModifiedDate] = NULL, [PostSchedulingSlaTypeId] = NULL, [PreSchedulingSlaTypeId] = NULL, [SchedulingWeight] = 0
WHERE [Id] = 7;
SELECT @@ROWCOUNT;


UPDATE [Priorities] SET [CreatedBy] = N'System', [CreatedDate] = '2026-02-18T14:23:45.7458575+04:00', [IsActive] = CAST(1 AS bit), [ModifiedBy] = NULL, [ModifiedDate] = NULL, [PostSchedulingSlaTypeId] = NULL, [PreSchedulingSlaTypeId] = NULL, [SchedulingWeight] = 0
WHERE [Id] = 8;
SELECT @@ROWCOUNT;


UPDATE [Priorities] SET [CreatedBy] = N'System', [CreatedDate] = '2026-02-18T14:23:45.7458578+04:00', [IsActive] = CAST(1 AS bit), [ModifiedBy] = NULL, [ModifiedDate] = NULL, [PostSchedulingSlaTypeId] = NULL, [PreSchedulingSlaTypeId] = NULL, [SchedulingWeight] = 0
WHERE [Id] = 9;
SELECT @@ROWCOUNT;


UPDATE [Priorities] SET [CreatedBy] = N'System', [CreatedDate] = '2026-02-18T14:23:45.7458581+04:00', [IsActive] = CAST(1 AS bit), [ModifiedBy] = NULL, [ModifiedDate] = NULL, [PostSchedulingSlaTypeId] = NULL, [PreSchedulingSlaTypeId] = NULL, [SchedulingWeight] = 0
WHERE [Id] = 10;
SELECT @@ROWCOUNT;


UPDATE [Priorities] SET [CreatedBy] = N'System', [CreatedDate] = '2026-02-18T14:23:45.7458583+04:00', [IsActive] = CAST(1 AS bit), [ModifiedBy] = NULL, [ModifiedDate] = NULL, [PostSchedulingSlaTypeId] = NULL, [PreSchedulingSlaTypeId] = NULL, [SchedulingWeight] = 0
WHERE [Id] = 11;
SELECT @@ROWCOUNT;


UPDATE [Priorities] SET [CreatedBy] = N'System', [CreatedDate] = '2026-02-18T14:23:45.7458586+04:00', [IsActive] = CAST(1 AS bit), [ModifiedBy] = NULL, [ModifiedDate] = NULL, [PostSchedulingSlaTypeId] = NULL, [PreSchedulingSlaTypeId] = NULL, [SchedulingWeight] = 0
WHERE [Id] = 12;
SELECT @@ROWCOUNT;


UPDATE [Priorities] SET [CreatedBy] = N'System', [CreatedDate] = '2026-02-18T14:23:45.7458589+04:00', [IsActive] = CAST(1 AS bit), [ModifiedBy] = NULL, [ModifiedDate] = NULL, [PostSchedulingSlaTypeId] = NULL, [PreSchedulingSlaTypeId] = NULL, [SchedulingWeight] = 0
WHERE [Id] = 13;
SELECT @@ROWCOUNT;


UPDATE [Priorities] SET [CreatedBy] = N'System', [CreatedDate] = '2026-02-18T14:23:45.7458591+04:00', [IsActive] = CAST(1 AS bit), [ModifiedBy] = NULL, [ModifiedDate] = NULL, [PostSchedulingSlaTypeId] = NULL, [PreSchedulingSlaTypeId] = NULL, [SchedulingWeight] = 0
WHERE [Id] = 14;
SELECT @@ROWCOUNT;


UPDATE [Priorities] SET [CreatedBy] = N'System', [CreatedDate] = '2026-02-18T14:23:45.7458593+04:00', [IsActive] = CAST(1 AS bit), [ModifiedBy] = NULL, [ModifiedDate] = NULL, [PostSchedulingSlaTypeId] = NULL, [PreSchedulingSlaTypeId] = NULL, [SchedulingWeight] = 0
WHERE [Id] = 15;
SELECT @@ROWCOUNT;


UPDATE [Priorities] SET [CreatedBy] = N'System', [CreatedDate] = '2026-02-18T14:23:45.7458596+04:00', [IsActive] = CAST(1 AS bit), [ModifiedBy] = NULL, [ModifiedDate] = NULL, [PostSchedulingSlaTypeId] = NULL, [PreSchedulingSlaTypeId] = NULL, [SchedulingWeight] = 0
WHERE [Id] = 16;
SELECT @@ROWCOUNT;


UPDATE [Priorities] SET [CreatedBy] = N'System', [CreatedDate] = '2026-02-18T14:23:45.7458599+04:00', [IsActive] = CAST(1 AS bit), [ModifiedBy] = NULL, [ModifiedDate] = NULL, [PostSchedulingSlaTypeId] = NULL, [PreSchedulingSlaTypeId] = NULL, [SchedulingWeight] = 0
WHERE [Id] = 17;
SELECT @@ROWCOUNT;


UPDATE [Priorities] SET [CreatedBy] = N'System', [CreatedDate] = '2026-02-18T14:23:45.7458601+04:00', [IsActive] = CAST(1 AS bit), [ModifiedBy] = NULL, [ModifiedDate] = NULL, [PostSchedulingSlaTypeId] = NULL, [PreSchedulingSlaTypeId] = NULL, [SchedulingWeight] = 0
WHERE [Id] = 18;
SELECT @@ROWCOUNT;


UPDATE [Priorities] SET [CreatedBy] = N'System', [CreatedDate] = '2026-02-18T14:23:45.7458603+04:00', [IsActive] = CAST(1 AS bit), [ModifiedBy] = NULL, [ModifiedDate] = NULL, [PostSchedulingSlaTypeId] = NULL, [PreSchedulingSlaTypeId] = NULL, [SchedulingWeight] = 0
WHERE [Id] = 19;
SELECT @@ROWCOUNT;


UPDATE [Priorities] SET [CreatedBy] = N'System', [CreatedDate] = '2026-02-18T14:23:45.7458605+04:00', [IsActive] = CAST(1 AS bit), [ModifiedBy] = NULL, [ModifiedDate] = NULL, [PostSchedulingSlaTypeId] = NULL, [PreSchedulingSlaTypeId] = NULL, [SchedulingWeight] = 0
WHERE [Id] = 20;
SELECT @@ROWCOUNT;


UPDATE [Priorities] SET [CreatedBy] = N'System', [CreatedDate] = '2026-02-18T14:23:45.7458608+04:00', [IsActive] = CAST(1 AS bit), [ModifiedBy] = NULL, [ModifiedDate] = NULL, [PostSchedulingSlaTypeId] = NULL, [PreSchedulingSlaTypeId] = NULL, [SchedulingWeight] = 0
WHERE [Id] = 21;
SELECT @@ROWCOUNT;


UPDATE [Priorities] SET [CreatedBy] = N'System', [CreatedDate] = '2026-02-18T14:23:45.7458610+04:00', [IsActive] = CAST(1 AS bit), [ModifiedBy] = NULL, [ModifiedDate] = NULL, [PostSchedulingSlaTypeId] = NULL, [PreSchedulingSlaTypeId] = NULL, [SchedulingWeight] = 0
WHERE [Id] = 22;
SELECT @@ROWCOUNT;


UPDATE [Priorities] SET [CreatedBy] = N'System', [CreatedDate] = '2026-02-18T14:23:45.7458613+04:00', [IsActive] = CAST(1 AS bit), [ModifiedBy] = NULL, [ModifiedDate] = NULL, [PostSchedulingSlaTypeId] = NULL, [PreSchedulingSlaTypeId] = NULL, [SchedulingWeight] = 0
WHERE [Id] = 23;
SELECT @@ROWCOUNT;


UPDATE [Priorities] SET [CreatedBy] = N'System', [CreatedDate] = '2026-02-18T14:23:45.7458615+04:00', [IsActive] = CAST(1 AS bit), [ModifiedBy] = NULL, [ModifiedDate] = NULL, [PostSchedulingSlaTypeId] = NULL, [PreSchedulingSlaTypeId] = NULL, [SchedulingWeight] = 0
WHERE [Id] = 24;
SELECT @@ROWCOUNT;


IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[Skills]'))
    SET IDENTITY_INSERT [Skills] ON;
INSERT INTO [Skills] ([Id], [Name])
VALUES (1, N'All Skills'),
(2, N'Electrical'),
(3, N'Mechanical'),
(4, N'Plumbing'),
(5, N'Carpentry');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[Skills]'))
    SET IDENTITY_INSERT [Skills] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[areas]'))
    SET IDENTITY_INSERT [areas] ON;
INSERT INTO [areas] ([Id], [Name])
VALUES (1, N'Common Area'),
(2, N'Restricted Area'),
(3, N'Public Space');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[areas]'))
    SET IDENTITY_INSERT [areas] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[auto_create_task_po_options]'))
    SET IDENTITY_INSERT [auto_create_task_po_options] ON;
INSERT INTO [auto_create_task_po_options] ([Id], [Name])
VALUES (1, N'Not Enabled'),
(2, N'Enabled (Manual)'),
(3, N'Enabled (Automatic)');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[auto_create_task_po_options]'))
    SET IDENTITY_INSERT [auto_create_task_po_options] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[building_branches]'))
    SET IDENTITY_INSERT [building_branches] ON;
INSERT INTO [building_branches] ([Id], [Name])
VALUES (1, N'Dubai Main'),
(2, N'London North'),
(3, N'New York East');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[building_branches]'))
    SET IDENTITY_INSERT [building_branches] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[building_clients]'))
    SET IDENTITY_INSERT [building_clients] ON;
INSERT INTO [building_clients] ([Id], [Name])
VALUES (1, N'Global Corp'),
(2, N'Local Govt'),
(3, N'Private Owner');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[building_clients]'))
    SET IDENTITY_INSERT [building_clients] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[building_complexes]'))
    SET IDENTITY_INSERT [building_complexes] ON;
INSERT INTO [building_complexes] ([Id], [Name])
VALUES (1, N'North Campus'),
(2, N'South Industrial Park'),
(3, N'City Center Plaza');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[building_complexes]'))
    SET IDENTITY_INSERT [building_complexes] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[building_types]'))
    SET IDENTITY_INSERT [building_types] ON;
INSERT INTO [building_types] ([Id], [Name])
VALUES (1, N'Office'),
(2, N'Warehouse'),
(3, N'Retail'),
(4, N'Laboratory');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[building_types]'))
    SET IDENTITY_INSERT [building_types] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[calendars]'))
    SET IDENTITY_INSERT [calendars] ON;
INSERT INTO [calendars] ([Id], [Name])
VALUES (1, N'Academic Calendar'),
(2, N'Standard Working Days'),
(3, N'24/7 Support');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[calendars]'))
    SET IDENTITY_INSERT [calendars] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsActive', N'Name') AND [object_id] = OBJECT_ID(N'[charge_period_types]'))
    SET IDENTITY_INSERT [charge_period_types] ON;
INSERT INTO [charge_period_types] ([Id], [IsActive], [Name])
VALUES (1, CAST(1 AS bit), N'Per Hour'),
(2, CAST(1 AS bit), N'Per Day'),
(3, CAST(1 AS bit), N'Per Month'),
(4, CAST(1 AS bit), N'Per Year');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsActive', N'Name') AND [object_id] = OBJECT_ID(N'[charge_period_types]'))
    SET IDENTITY_INSERT [charge_period_types] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[contract_auto_despatch_options]'))
    SET IDENTITY_INSERT [contract_auto_despatch_options] ON;
INSERT INTO [contract_auto_despatch_options] ([Id], [Name])
VALUES (1, N'Despatch Manually Only'),
(2, N'Auto Despatch');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[contract_auto_despatch_options]'))
    SET IDENTITY_INSERT [contract_auto_despatch_options] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[contract_cost_calc_types]'))
    SET IDENTITY_INSERT [contract_cost_calc_types] ON;
INSERT INTO [contract_cost_calc_types] ([Id], [Name])
VALUES (1, N'Distribute from Task Estimates'),
(2, N'Fixed Cost'),
(3, N'Time and Materials');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[contract_cost_calc_types]'))
    SET IDENTITY_INSERT [contract_cost_calc_types] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[contract_gateway_options]'))
    SET IDENTITY_INSERT [contract_gateway_options] ON;
INSERT INTO [contract_gateway_options] ([Id], [Name])
VALUES (1, N'Yes'),
(2, N'No');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[contract_gateway_options]'))
    SET IDENTITY_INSERT [contract_gateway_options] OFF;

UPDATE [dbo].[contracts] SET [ContractStatus] = NULL, [CreatedBy] = NULL, [CreatedDate] = '2026-02-18T14:23:45.7528202+04:00', [Currency] = NULL, [ExcludesPpmsFromSla] = CAST(0 AS bit), [FamilyTaskOverride] = CAST(1 AS bit), [Fax] = NULL, [FinishDate] = NULL, [FullPpmId] = CAST(0 AS bit), [Hours] = 0, [IgnoreDatesForContractStatus] = CAST(0 AS bit), [IsActive] = CAST(1 AS bit), [ModifiedBy] = NULL, [ModifiedDate] = NULL, [PrefixTaskIds] = CAST(0 AS bit), [ReviewDate] = NULL, [SchedulableByDefault] = CAST(0 AS bit), [Skill360Id] = NULL, [StartDate] = NULL, [Sum] = 0.0, [Supervisors] = NULL, [SupplierId] = NULL, [TaskPrefix] = NULL, [TaxCode] = NULL, [TaxRate] = 0.0, [Telephone] = NULL, [Type] = NULL, [Web] = NULL
WHERE [ContractId] = 1;
SELECT @@ROWCOUNT;


UPDATE [dbo].[contracts] SET [ContractStatus] = NULL, [CreatedBy] = NULL, [CreatedDate] = '2026-02-18T14:23:45.7529391+04:00', [Currency] = NULL, [ExcludesPpmsFromSla] = CAST(0 AS bit), [FamilyTaskOverride] = CAST(1 AS bit), [Fax] = NULL, [FinishDate] = NULL, [FullPpmId] = CAST(0 AS bit), [Hours] = 0, [IgnoreDatesForContractStatus] = CAST(0 AS bit), [IsActive] = CAST(1 AS bit), [ModifiedBy] = NULL, [ModifiedDate] = NULL, [PrefixTaskIds] = CAST(0 AS bit), [ReviewDate] = NULL, [SchedulableByDefault] = CAST(0 AS bit), [Skill360Id] = NULL, [StartDate] = NULL, [Sum] = 0.0, [Supervisors] = NULL, [SupplierId] = NULL, [TaskPrefix] = NULL, [TaxCode] = NULL, [TaxRate] = 0.0, [Telephone] = NULL, [Type] = NULL, [Web] = NULL
WHERE [ContractId] = 2;
SELECT @@ROWCOUNT;


UPDATE [dbo].[contracts] SET [ContractStatus] = NULL, [CreatedBy] = NULL, [CreatedDate] = '2026-02-18T14:23:45.7529407+04:00', [Currency] = NULL, [ExcludesPpmsFromSla] = CAST(0 AS bit), [FamilyTaskOverride] = CAST(1 AS bit), [Fax] = NULL, [FinishDate] = NULL, [FullPpmId] = CAST(0 AS bit), [Hours] = 0, [IgnoreDatesForContractStatus] = CAST(0 AS bit), [IsActive] = CAST(1 AS bit), [ModifiedBy] = NULL, [ModifiedDate] = NULL, [PrefixTaskIds] = CAST(0 AS bit), [ReviewDate] = NULL, [SchedulableByDefault] = CAST(0 AS bit), [Skill360Id] = NULL, [StartDate] = NULL, [Sum] = 0.0, [Supervisors] = NULL, [SupplierId] = NULL, [TaskPrefix] = NULL, [TaxCode] = NULL, [TaxRate] = 0.0, [Telephone] = NULL, [Type] = NULL, [Web] = NULL
WHERE [ContractId] = 3;
SELECT @@ROWCOUNT;


UPDATE [dbo].[contracts] SET [ContractStatus] = NULL, [CreatedBy] = NULL, [CreatedDate] = '2026-02-18T14:23:45.7529415+04:00', [Currency] = NULL, [ExcludesPpmsFromSla] = CAST(0 AS bit), [FamilyTaskOverride] = CAST(1 AS bit), [Fax] = NULL, [FinishDate] = NULL, [FullPpmId] = CAST(0 AS bit), [Hours] = 0, [IgnoreDatesForContractStatus] = CAST(0 AS bit), [IsActive] = CAST(1 AS bit), [ModifiedBy] = NULL, [ModifiedDate] = NULL, [PrefixTaskIds] = CAST(0 AS bit), [ReviewDate] = NULL, [SchedulableByDefault] = CAST(0 AS bit), [Skill360Id] = NULL, [StartDate] = NULL, [Sum] = 0.0, [Supervisors] = NULL, [SupplierId] = NULL, [TaskPrefix] = NULL, [TaxCode] = NULL, [TaxRate] = 0.0, [Telephone] = NULL, [Type] = NULL, [Web] = NULL
WHERE [ContractId] = 4;
SELECT @@ROWCOUNT;


UPDATE [dbo].[contracts] SET [ContractStatus] = NULL, [CreatedBy] = NULL, [CreatedDate] = '2026-02-18T14:23:45.7529421+04:00', [Currency] = NULL, [ExcludesPpmsFromSla] = CAST(0 AS bit), [FamilyTaskOverride] = CAST(1 AS bit), [Fax] = NULL, [FinishDate] = NULL, [FullPpmId] = CAST(0 AS bit), [Hours] = 0, [IgnoreDatesForContractStatus] = CAST(0 AS bit), [IsActive] = CAST(1 AS bit), [ModifiedBy] = NULL, [ModifiedDate] = NULL, [PrefixTaskIds] = CAST(0 AS bit), [ReviewDate] = NULL, [SchedulableByDefault] = CAST(0 AS bit), [Skill360Id] = NULL, [StartDate] = NULL, [Sum] = 0.0, [Supervisors] = NULL, [SupplierId] = NULL, [TaskPrefix] = NULL, [TaxCode] = NULL, [TaxRate] = 0.0, [Telephone] = NULL, [Type] = NULL, [Web] = NULL
WHERE [ContractId] = 5;
SELECT @@ROWCOUNT;


UPDATE [dbo].[contracts] SET [ContractStatus] = NULL, [CreatedBy] = NULL, [CreatedDate] = '2026-02-18T14:23:45.7529429+04:00', [Currency] = NULL, [ExcludesPpmsFromSla] = CAST(0 AS bit), [FamilyTaskOverride] = CAST(1 AS bit), [Fax] = NULL, [FinishDate] = NULL, [FullPpmId] = CAST(0 AS bit), [Hours] = 0, [IgnoreDatesForContractStatus] = CAST(0 AS bit), [IsActive] = CAST(1 AS bit), [ModifiedBy] = NULL, [ModifiedDate] = NULL, [PrefixTaskIds] = CAST(0 AS bit), [ReviewDate] = NULL, [SchedulableByDefault] = CAST(0 AS bit), [Skill360Id] = NULL, [StartDate] = NULL, [Sum] = 0.0, [Supervisors] = NULL, [SupplierId] = NULL, [TaskPrefix] = NULL, [TaxCode] = NULL, [TaxRate] = 0.0, [Telephone] = NULL, [Type] = NULL, [Web] = NULL
WHERE [ContractId] = 6;
SELECT @@ROWCOUNT;


UPDATE [dbo].[contracts] SET [ContractStatus] = NULL, [CreatedBy] = NULL, [CreatedDate] = '2026-02-18T14:23:45.7529435+04:00', [Currency] = NULL, [ExcludesPpmsFromSla] = CAST(0 AS bit), [FamilyTaskOverride] = CAST(1 AS bit), [Fax] = NULL, [FinishDate] = NULL, [FullPpmId] = CAST(0 AS bit), [Hours] = 0, [IgnoreDatesForContractStatus] = CAST(0 AS bit), [IsActive] = CAST(1 AS bit), [ModifiedBy] = NULL, [ModifiedDate] = NULL, [PrefixTaskIds] = CAST(0 AS bit), [ReviewDate] = NULL, [SchedulableByDefault] = CAST(0 AS bit), [Skill360Id] = NULL, [StartDate] = NULL, [Sum] = 0.0, [Supervisors] = NULL, [SupplierId] = NULL, [TaskPrefix] = NULL, [TaxCode] = NULL, [TaxRate] = 0.0, [Telephone] = NULL, [Type] = NULL, [Web] = NULL
WHERE [ContractId] = 7;
SELECT @@ROWCOUNT;


UPDATE [dbo].[contracts] SET [ContractStatus] = NULL, [CreatedBy] = NULL, [CreatedDate] = '2026-02-18T14:23:45.7529442+04:00', [Currency] = NULL, [ExcludesPpmsFromSla] = CAST(0 AS bit), [FamilyTaskOverride] = CAST(1 AS bit), [Fax] = NULL, [FinishDate] = NULL, [FullPpmId] = CAST(0 AS bit), [Hours] = 0, [IgnoreDatesForContractStatus] = CAST(0 AS bit), [IsActive] = CAST(1 AS bit), [ModifiedBy] = NULL, [ModifiedDate] = NULL, [PrefixTaskIds] = CAST(0 AS bit), [ReviewDate] = NULL, [SchedulableByDefault] = CAST(0 AS bit), [Skill360Id] = NULL, [StartDate] = NULL, [Sum] = 0.0, [Supervisors] = NULL, [SupplierId] = NULL, [TaskPrefix] = NULL, [TaxCode] = NULL, [TaxRate] = 0.0, [Telephone] = NULL, [Type] = NULL, [Web] = NULL
WHERE [ContractId] = 8;
SELECT @@ROWCOUNT;


UPDATE [dbo].[contracts] SET [ContractStatus] = NULL, [CreatedBy] = NULL, [CreatedDate] = '2026-02-18T14:23:45.7529449+04:00', [Currency] = NULL, [ExcludesPpmsFromSla] = CAST(0 AS bit), [FamilyTaskOverride] = CAST(1 AS bit), [Fax] = NULL, [FinishDate] = NULL, [FullPpmId] = CAST(0 AS bit), [Hours] = 0, [IgnoreDatesForContractStatus] = CAST(0 AS bit), [IsActive] = CAST(1 AS bit), [ModifiedBy] = NULL, [ModifiedDate] = NULL, [PrefixTaskIds] = CAST(0 AS bit), [ReviewDate] = NULL, [SchedulableByDefault] = CAST(0 AS bit), [Skill360Id] = NULL, [StartDate] = NULL, [Sum] = 0.0, [Supervisors] = NULL, [SupplierId] = NULL, [TaskPrefix] = NULL, [TaxCode] = NULL, [TaxRate] = 0.0, [Telephone] = NULL, [Type] = NULL, [Web] = NULL
WHERE [ContractId] = 9;
SELECT @@ROWCOUNT;


UPDATE [dbo].[contracts] SET [ContractStatus] = NULL, [CreatedBy] = NULL, [CreatedDate] = '2026-02-18T14:23:45.7529467+04:00', [Currency] = NULL, [ExcludesPpmsFromSla] = CAST(0 AS bit), [FamilyTaskOverride] = CAST(1 AS bit), [Fax] = NULL, [FinishDate] = NULL, [FullPpmId] = CAST(0 AS bit), [Hours] = 0, [IgnoreDatesForContractStatus] = CAST(0 AS bit), [IsActive] = CAST(1 AS bit), [ModifiedBy] = NULL, [ModifiedDate] = NULL, [PrefixTaskIds] = CAST(0 AS bit), [ReviewDate] = NULL, [SchedulableByDefault] = CAST(0 AS bit), [Skill360Id] = NULL, [StartDate] = NULL, [Sum] = 0.0, [Supervisors] = NULL, [SupplierId] = NULL, [TaskPrefix] = NULL, [TaxCode] = NULL, [TaxRate] = 0.0, [Telephone] = NULL, [Type] = NULL, [Web] = NULL
WHERE [ContractId] = 10;
SELECT @@ROWCOUNT;


IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[floors]'))
    SET IDENTITY_INSERT [floors] ON;
INSERT INTO [floors] ([Id], [Name])
VALUES (1, N'Basement'),
(2, N'Ground Floor'),
(3, N'First Floor'),
(4, N'Second Floor');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[floors]'))
    SET IDENTITY_INSERT [floors] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[location_conditions]'))
    SET IDENTITY_INSERT [location_conditions] ON;
INSERT INTO [location_conditions] ([Id], [Name])
VALUES (1, N'Excelent'),
(2, N'Good'),
(3, N'Fair'),
(4, N'Poor');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[location_conditions]'))
    SET IDENTITY_INSERT [location_conditions] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[location_types]'))
    SET IDENTITY_INSERT [location_types] ON;
INSERT INTO [location_types] ([Id], [Name])
VALUES (1, N'Office'),
(2, N'Laboratory'),
(3, N'Classroom'),
(4, N'Warehouse');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[location_types]'))
    SET IDENTITY_INSERT [location_types] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[locational_status]'))
    SET IDENTITY_INSERT [locational_status] ON;
INSERT INTO [locational_status] ([Id], [Name])
VALUES (1, N'In Use'),
(2, N'Out of Service'),
(3, N'Under Maintenance');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[locational_status]'))
    SET IDENTITY_INSERT [locational_status] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[months_of_year]'))
    SET IDENTITY_INSERT [months_of_year] ON;
INSERT INTO [months_of_year] ([Id], [Name])
VALUES (1, N'January'),
(2, N'February'),
(3, N'March'),
(4, N'April'),
(5, N'May'),
(6, N'June'),
(7, N'July'),
(8, N'August'),
(9, N'September'),
(10, N'October'),
(11, N'November'),
(12, N'December');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[months_of_year]'))
    SET IDENTITY_INSERT [months_of_year] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[ppm_issue_templates]'))
    SET IDENTITY_INSERT [ppm_issue_templates] ON;
INSERT INTO [ppm_issue_templates] ([Id], [Name])
VALUES (1, N'Standard Template'),
(2, N'Safety Check Template');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[ppm_issue_templates]'))
    SET IDENTITY_INSERT [ppm_issue_templates] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[sla_types]'))
    SET IDENTITY_INSERT [sla_types] ON;
INSERT INTO [sla_types] ([Id], [Name])
VALUES (1, N'Standard SLA'),
(2, N'Emergency SLA'),
(3, N'Planned SLA'),
(4, N'Contract SLA');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[sla_types]'))
    SET IDENTITY_INSERT [sla_types] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[sor_approval_sources]'))
    SET IDENTITY_INSERT [sor_approval_sources] ON;
INSERT INTO [sor_approval_sources] ([Id], [Name])
VALUES (1, N'All Sources'),
(2, N'Internal Only'),
(3, N'External Only'),
(4, N'Selected Source Only');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[sor_approval_sources]'))
    SET IDENTITY_INSERT [sor_approval_sources] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[space_functions]'))
    SET IDENTITY_INSERT [space_functions] ON;
INSERT INTO [space_functions] ([Id], [Name])
VALUES (1, N'Educational'),
(2, N'Administrative'),
(3, N'Storage');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[space_functions]'))
    SET IDENTITY_INSERT [space_functions] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[task_event_matrices]'))
    SET IDENTITY_INSERT [task_event_matrices] ON;
INSERT INTO [task_event_matrices] ([Id], [Name])
VALUES (1, N'Standard Matrix'),
(2, N'Strict Matrix');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[task_event_matrices]'))
    SET IDENTITY_INSERT [task_event_matrices] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'Offset') AND [object_id] = OBJECT_ID(N'[time_zone_lookups]'))
    SET IDENTITY_INSERT [time_zone_lookups] ON;
INSERT INTO [time_zone_lookups] ([Id], [Name], [Offset])
VALUES (1, N'GST - (GMT+4) Gulf Standard Time', N'+04:00'),
(2, N'GMT - Greenwich Mean Time', N'+00:00'),
(3, N'EST - Eastern Standard Time', N'-05:00');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name', N'Offset') AND [object_id] = OBJECT_ID(N'[time_zone_lookups]'))
    SET IDENTITY_INSERT [time_zone_lookups] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[week_days]'))
    SET IDENTITY_INSERT [week_days] ON;
INSERT INTO [week_days] ([Id], [Name])
VALUES (1, N'Monday'),
(2, N'Tuesday'),
(3, N'Wednesday'),
(4, N'Thursday'),
(5, N'Friday'),
(6, N'Saturday'),
(7, N'Sunday');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[week_days]'))
    SET IDENTITY_INSERT [week_days] OFF;

CREATE INDEX [IX_Priorities_PostSchedulingSlaTypeId] ON [Priorities] ([PostSchedulingSlaTypeId]);

CREATE INDEX [IX_Priorities_PreSchedulingSlaTypeId] ON [Priorities] ([PreSchedulingSlaTypeId]);

CREATE INDEX [IX_contracts_SupplierId] ON [dbo].[contracts] ([SupplierId]);

CREATE UNIQUE INDEX [IX_building_details_BuildingId] ON [building_details] ([BuildingId]);

CREATE UNIQUE INDEX [IX_building_general_BuildingId] ON [building_general] ([BuildingId]);

CREATE UNIQUE INDEX [IX_building_geographic_BuildingId] ON [building_geographic] ([BuildingId]);

CREATE UNIQUE INDEX [IX_building_notes_BuildingId] ON [building_notes] ([BuildingId]);

CREATE UNIQUE INDEX [IX_building_other_BuildingId] ON [building_other] ([BuildingId]);

CREATE UNIQUE INDEX [IX_contract_contract_hours_ContractId] ON [contract_contract_hours] ([ContractId]);

CREATE INDEX [IX_contract_options_AutoDespatchAppointmentsId] ON [contract_options] ([AutoDespatchAppointmentsId]);

CREATE INDEX [IX_contract_options_AutoSendTasksToGatewayId] ON [contract_options] ([AutoSendTasksToGatewayId]);

CREATE UNIQUE INDEX [IX_contract_options_ContractId] ON [contract_options] ([ContractId]);

CREATE INDEX [IX_contract_options_DefaultCostCalculationTypeId] ON [contract_options] ([DefaultCostCalculationTypeId]);

CREATE INDEX [IX_contract_options_DefaultLevelOfCompletionId] ON [contract_options] ([DefaultLevelOfCompletionId]);

CREATE INDEX [IX_contract_options_FirstDayOfWeekId] ON [contract_options] ([FirstDayOfWeekId]);

CREATE INDEX [IX_contract_options_FirstMonthOfYearId] ON [contract_options] ([FirstMonthOfYearId]);

CREATE INDEX [IX_contract_options_PpmIssueTemplateId] ON [contract_options] ([PpmIssueTemplateId]);

CREATE INDEX [IX_contract_options_TaskEventMatrixId] ON [contract_options] ([TaskEventMatrixId]);

CREATE UNIQUE INDEX [IX_contract_payment_mechanism_ContractId] ON [contract_payment_mechanism] ([ContractId]);

CREATE INDEX [IX_contract_payment_mechanism_ServicePaymentId] ON [contract_payment_mechanism] ([ServicePaymentId]);

CREATE INDEX [IX_contract_purchasing_AutoCreateTaskWorkOrderPOsId] ON [contract_purchasing] ([AutoCreateTaskWorkOrderPOsId]);

CREATE UNIQUE INDEX [IX_contract_purchasing_ContractId] ON [contract_purchasing] ([ContractId]);

CREATE INDEX [IX_contract_purchasing_SORApprovalSourceId] ON [contract_purchasing] ([SORApprovalSourceId]);

CREATE INDEX [IX_location_general_AreaId] ON [location_general] ([AreaId]);

CREATE INDEX [IX_location_general_BuildingId] ON [location_general] ([BuildingId]);

CREATE INDEX [IX_location_general_CalendarId] ON [location_general] ([CalendarId]);

CREATE INDEX [IX_location_general_ConditionId] ON [location_general] ([ConditionId]);

CREATE INDEX [IX_location_general_FloorId] ON [location_general] ([FloorId]);

CREATE INDEX [IX_location_general_LocationalStatusId] ON [location_general] ([LocationalStatusId]);

CREATE UNIQUE INDEX [IX_location_general_LocationId] ON [location_general] ([LocationId]);

CREATE INDEX [IX_location_general_LocationTypeId] ON [location_general] ([LocationTypeId]);

CREATE INDEX [IX_location_general_SpaceFunctionId] ON [location_general] ([SpaceFunctionId]);

CREATE UNIQUE INDEX [IX_location_notes_LocationId] ON [location_notes] ([LocationId]);

CREATE INDEX [IX_location_other_CostCentreId] ON [location_other] ([CostCentreId]);

CREATE UNIQUE INDEX [IX_location_other_LocationId] ON [location_other] ([LocationId]);

CREATE INDEX [IX_location_other_PerId] ON [location_other] ([PerId]);

ALTER TABLE [company_addresses] ADD CONSTRAINT [FK_company_addresses_companies_CompanyID] FOREIGN KEY ([CompanyID]) REFERENCES [companies] ([CompanyID]) ON DELETE CASCADE;

ALTER TABLE [company_financials] ADD CONSTRAINT [FK_company_financials_companies_CompanyID] FOREIGN KEY ([CompanyID]) REFERENCES [companies] ([CompanyID]) ON DELETE CASCADE;

ALTER TABLE [dbo].[contracts] ADD CONSTRAINT [FK_contracts_companies_SupplierId] FOREIGN KEY ([SupplierId]) REFERENCES [companies] ([CompanyID]);

ALTER TABLE [Priorities] ADD CONSTRAINT [FK_Priorities_sla_types_PostSchedulingSlaTypeId] FOREIGN KEY ([PostSchedulingSlaTypeId]) REFERENCES [sla_types] ([Id]);

ALTER TABLE [Priorities] ADD CONSTRAINT [FK_Priorities_sla_types_PreSchedulingSlaTypeId] FOREIGN KEY ([PreSchedulingSlaTypeId]) REFERENCES [sla_types] ([Id]);

ALTER TABLE [WorkOrders] ADD CONSTRAINT [FK_WorkOrders_contracts_ContractId] FOREIGN KEY ([ContractId]) REFERENCES [dbo].[contracts] ([ContractId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260218102350_Enforce_Building_1to1_UniqueIndexes', N'10.0.2');

COMMIT;
GO

BEGIN TRANSACTION;
EXEC sp_rename N'[building_other].[IX_building_other_BuildingId]', N'UX_building_other_BuildingId', 'INDEX';

EXEC sp_rename N'[building_notes].[IX_building_notes_BuildingId]', N'UX_building_notes_BuildingId', 'INDEX';

EXEC sp_rename N'[building_geographic].[IX_building_geographic_BuildingId]', N'UX_building_geographic_BuildingId', 'INDEX';

EXEC sp_rename N'[building_general].[IX_building_general_BuildingId]', N'UX_building_general_BuildingId', 'INDEX';

EXEC sp_rename N'[building_details].[IX_building_details_BuildingId]', N'UX_building_details_BuildingId', 'INDEX';

ALTER TABLE [building_details] ADD [BuildingFunction] nvarchar(200) NULL;

ALTER TABLE [building_details] ADD [BuildingShape] nvarchar(200) NULL;

ALTER TABLE [building_details] ADD [BuildingType] nvarchar(200) NULL;

ALTER TABLE [building_details] ADD [ConstructionType] nvarchar(200) NULL;

ALTER TABLE [building_details] ADD [CoreArea] decimal(18,2) NULL;

ALTER TABLE [building_details] ADD [FireAuthority] nvarchar(200) NULL;

ALTER TABLE [building_details] ADD [GrossExternalArea] decimal(18,2) NULL;

ALTER TABLE [building_details] ADD [GrossInternalArea] decimal(18,2) NULL;

ALTER TABLE [building_details] ADD [HeatingType] nvarchar(200) NULL;

ALTER TABLE [building_details] ADD [LocalAuthority] nvarchar(200) NULL;

ALTER TABLE [building_details] ADD [NetInternalArea] decimal(18,2) NULL;

ALTER TABLE [building_details] ADD [NoOfContractStaff] int NULL;

ALTER TABLE [building_details] ADD [NoOfDisabledBays] int NULL;

ALTER TABLE [building_details] ADD [NoOfEntrances] int NULL;

ALTER TABLE [building_details] ADD [NoOfEscalators] int NULL;

ALTER TABLE [building_details] ADD [NoOfFullTimeStaff] int NULL;

ALTER TABLE [building_details] ADD [NoOfGoodsLifts] int NULL;

ALTER TABLE [building_details] ADD [NoOfPassengerLifts] int NULL;

ALTER TABLE [building_details] ADD [NoOfStaffBays] int NULL;

ALTER TABLE [building_details] ADD [NoOfVisitorBays] int NULL;

ALTER TABLE [building_details] ADD [OnSiteCoolingHeatingPlants] bit NOT NULL DEFAULT CAST(0 AS bit);

ALTER TABLE [building_details] ADD [PoliceAuthority] nvarchar(200) NULL;

ALTER TABLE [building_details] ADD [ServiceTopology] nvarchar(200) NULL;

ALTER TABLE [building_details] ADD [TotalLettableArea] decimal(18,2) NULL;

ALTER TABLE [building_details] ADD [TotalParkingBays] int NULL;

ALTER TABLE [building_details] ADD [WaterAuthority] nvarchar(200) NULL;

UPDATE [Buildings] SET [CreatedDate] = '2026-02-19T10:37:34.3742163+04:00'
WHERE [Id] = 1;
SELECT @@ROWCOUNT;


UPDATE [Buildings] SET [CreatedDate] = '2026-02-19T10:37:34.3742565+04:00'
WHERE [Id] = 2;
SELECT @@ROWCOUNT;


UPDATE [Buildings] SET [CreatedDate] = '2026-02-19T10:37:34.3742567+04:00'
WHERE [Id] = 3;
SELECT @@ROWCOUNT;


UPDATE [Buildings] SET [CreatedDate] = '2026-02-19T10:37:34.3742568+04:00'
WHERE [Id] = 4;
SELECT @@ROWCOUNT;


UPDATE [Buildings] SET [CreatedDate] = '2026-02-19T10:37:34.3742569+04:00'
WHERE [Id] = 5;
SELECT @@ROWCOUNT;


UPDATE [Buildings] SET [CreatedDate] = '2026-02-19T10:37:34.3742570+04:00'
WHERE [Id] = 6;
SELECT @@ROWCOUNT;


UPDATE [Buildings] SET [CreatedDate] = '2026-02-19T10:37:34.3742570+04:00'
WHERE [Id] = 7;
SELECT @@ROWCOUNT;


UPDATE [Buildings] SET [CreatedDate] = '2026-02-19T10:37:34.3742571+04:00'
WHERE [Id] = 8;
SELECT @@ROWCOUNT;


UPDATE [Buildings] SET [CreatedDate] = '2026-02-19T10:37:34.3742572+04:00'
WHERE [Id] = 9;
SELECT @@ROWCOUNT;


UPDATE [Buildings] SET [CreatedDate] = '2026-02-19T10:37:34.3742573+04:00'
WHERE [Id] = 10;
SELECT @@ROWCOUNT;


UPDATE [Priorities] SET [CreatedDate] = '2026-02-19T10:37:34.3729380+04:00'
WHERE [Id] = 1;
SELECT @@ROWCOUNT;


UPDATE [Priorities] SET [CreatedDate] = '2026-02-19T10:37:34.3736962+04:00'
WHERE [Id] = 2;
SELECT @@ROWCOUNT;


UPDATE [Priorities] SET [CreatedDate] = '2026-02-19T10:37:34.3736970+04:00'
WHERE [Id] = 3;
SELECT @@ROWCOUNT;


UPDATE [Priorities] SET [CreatedDate] = '2026-02-19T10:37:34.3736971+04:00'
WHERE [Id] = 4;
SELECT @@ROWCOUNT;


UPDATE [Priorities] SET [CreatedDate] = '2026-02-19T10:37:34.3736972+04:00'
WHERE [Id] = 5;
SELECT @@ROWCOUNT;


UPDATE [Priorities] SET [CreatedDate] = '2026-02-19T10:37:34.3736973+04:00'
WHERE [Id] = 6;
SELECT @@ROWCOUNT;


UPDATE [Priorities] SET [CreatedDate] = '2026-02-19T10:37:34.3736974+04:00'
WHERE [Id] = 7;
SELECT @@ROWCOUNT;


UPDATE [Priorities] SET [CreatedDate] = '2026-02-19T10:37:34.3736975+04:00'
WHERE [Id] = 8;
SELECT @@ROWCOUNT;


UPDATE [Priorities] SET [CreatedDate] = '2026-02-19T10:37:34.3736976+04:00'
WHERE [Id] = 9;
SELECT @@ROWCOUNT;


UPDATE [Priorities] SET [CreatedDate] = '2026-02-19T10:37:34.3736977+04:00'
WHERE [Id] = 10;
SELECT @@ROWCOUNT;


UPDATE [Priorities] SET [CreatedDate] = '2026-02-19T10:37:34.3736977+04:00'
WHERE [Id] = 11;
SELECT @@ROWCOUNT;


UPDATE [Priorities] SET [CreatedDate] = '2026-02-19T10:37:34.3736978+04:00'
WHERE [Id] = 12;
SELECT @@ROWCOUNT;


UPDATE [Priorities] SET [CreatedDate] = '2026-02-19T10:37:34.3736979+04:00'
WHERE [Id] = 13;
SELECT @@ROWCOUNT;


UPDATE [Priorities] SET [CreatedDate] = '2026-02-19T10:37:34.3736980+04:00'
WHERE [Id] = 14;
SELECT @@ROWCOUNT;


UPDATE [Priorities] SET [CreatedDate] = '2026-02-19T10:37:34.3736981+04:00'
WHERE [Id] = 15;
SELECT @@ROWCOUNT;


UPDATE [Priorities] SET [CreatedDate] = '2026-02-19T10:37:34.3736994+04:00'
WHERE [Id] = 16;
SELECT @@ROWCOUNT;


UPDATE [Priorities] SET [CreatedDate] = '2026-02-19T10:37:34.3736995+04:00'
WHERE [Id] = 17;
SELECT @@ROWCOUNT;


UPDATE [Priorities] SET [CreatedDate] = '2026-02-19T10:37:34.3736996+04:00'
WHERE [Id] = 18;
SELECT @@ROWCOUNT;


UPDATE [Priorities] SET [CreatedDate] = '2026-02-19T10:37:34.3736997+04:00'
WHERE [Id] = 19;
SELECT @@ROWCOUNT;


UPDATE [Priorities] SET [CreatedDate] = '2026-02-19T10:37:34.3736998+04:00'
WHERE [Id] = 20;
SELECT @@ROWCOUNT;


UPDATE [Priorities] SET [CreatedDate] = '2026-02-19T10:37:34.3736999+04:00'
WHERE [Id] = 21;
SELECT @@ROWCOUNT;


UPDATE [Priorities] SET [CreatedDate] = '2026-02-19T10:37:34.3737011+04:00'
WHERE [Id] = 22;
SELECT @@ROWCOUNT;


UPDATE [Priorities] SET [CreatedDate] = '2026-02-19T10:37:34.3737012+04:00'
WHERE [Id] = 23;
SELECT @@ROWCOUNT;


UPDATE [Priorities] SET [CreatedDate] = '2026-02-19T10:37:34.3737012+04:00'
WHERE [Id] = 24;
SELECT @@ROWCOUNT;


UPDATE [dbo].[contracts] SET [CreatedDate] = '2026-02-19T10:37:34.3754576+04:00'
WHERE [ContractId] = 1;
SELECT @@ROWCOUNT;


UPDATE [dbo].[contracts] SET [CreatedDate] = '2026-02-19T10:37:34.3754770+04:00'
WHERE [ContractId] = 2;
SELECT @@ROWCOUNT;


UPDATE [dbo].[contracts] SET [CreatedDate] = '2026-02-19T10:37:34.3754774+04:00'
WHERE [ContractId] = 3;
SELECT @@ROWCOUNT;


UPDATE [dbo].[contracts] SET [CreatedDate] = '2026-02-19T10:37:34.3754777+04:00'
WHERE [ContractId] = 4;
SELECT @@ROWCOUNT;


UPDATE [dbo].[contracts] SET [CreatedDate] = '2026-02-19T10:37:34.3754779+04:00'
WHERE [ContractId] = 5;
SELECT @@ROWCOUNT;


UPDATE [dbo].[contracts] SET [CreatedDate] = '2026-02-19T10:37:34.3754791+04:00'
WHERE [ContractId] = 6;
SELECT @@ROWCOUNT;


UPDATE [dbo].[contracts] SET [CreatedDate] = '2026-02-19T10:37:34.3754794+04:00'
WHERE [ContractId] = 7;
SELECT @@ROWCOUNT;


UPDATE [dbo].[contracts] SET [CreatedDate] = '2026-02-19T10:37:34.3754802+04:00'
WHERE [ContractId] = 8;
SELECT @@ROWCOUNT;


UPDATE [dbo].[contracts] SET [CreatedDate] = '2026-02-19T10:37:34.3754804+04:00'
WHERE [ContractId] = 9;
SELECT @@ROWCOUNT;


UPDATE [dbo].[contracts] SET [CreatedDate] = '2026-02-19T10:37:34.3754810+04:00'
WHERE [ContractId] = 10;
SELECT @@ROWCOUNT;


INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260219063735_UpdateBuildingDetailsSchema', N'10.0.2');

COMMIT;
GO

BEGIN TRANSACTION;
ALTER TABLE [building_geographic] ADD [Eastings] nvarchar(max) NULL;

ALTER TABLE [building_geographic] ADD [Elevation] decimal(18,2) NULL;

ALTER TABLE [building_geographic] ADD [ExternalIdentifier] nvarchar(max) NULL;

ALTER TABLE [building_geographic] ADD [ExternalObject] nvarchar(max) NULL;

ALTER TABLE [building_geographic] ADD [ExternalSystem] nvarchar(max) NULL;

ALTER TABLE [building_geographic] ADD [GISReference] nvarchar(max) NULL;

ALTER TABLE [building_geographic] ADD [Latitude] decimal(18,2) NULL;

ALTER TABLE [building_geographic] ADD [Longitude] decimal(18,2) NULL;

ALTER TABLE [building_geographic] ADD [Northings] nvarchar(max) NULL;

ALTER TABLE [building_geographic] ADD [OSReference] nvarchar(max) NULL;

CREATE TABLE [universal_lookups] (
    [Id] int NOT NULL IDENTITY,
    [Category] nvarchar(100) NOT NULL,
    [Value] nvarchar(255) NOT NULL,
    [ModuleScope] nvarchar(100) NOT NULL,
    [IsActive] bit NOT NULL,
    [SortOrder] int NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    CONSTRAINT [PK_universal_lookups] PRIMARY KEY ([Id])
);

UPDATE [Buildings] SET [CreatedDate] = '2026-02-20T10:17:59.0580097+04:00'
WHERE [Id] = 1;
SELECT @@ROWCOUNT;


UPDATE [Buildings] SET [CreatedDate] = '2026-02-20T10:17:59.0580502+04:00'
WHERE [Id] = 2;
SELECT @@ROWCOUNT;


UPDATE [Buildings] SET [CreatedDate] = '2026-02-20T10:17:59.0580503+04:00'
WHERE [Id] = 3;
SELECT @@ROWCOUNT;


UPDATE [Buildings] SET [CreatedDate] = '2026-02-20T10:17:59.0580504+04:00'
WHERE [Id] = 4;
SELECT @@ROWCOUNT;


UPDATE [Buildings] SET [CreatedDate] = '2026-02-20T10:17:59.0580505+04:00'
WHERE [Id] = 5;
SELECT @@ROWCOUNT;


UPDATE [Buildings] SET [CreatedDate] = '2026-02-20T10:17:59.0580506+04:00'
WHERE [Id] = 6;
SELECT @@ROWCOUNT;


UPDATE [Buildings] SET [CreatedDate] = '2026-02-20T10:17:59.0580507+04:00'
WHERE [Id] = 7;
SELECT @@ROWCOUNT;


UPDATE [Buildings] SET [CreatedDate] = '2026-02-20T10:17:59.0580508+04:00'
WHERE [Id] = 8;
SELECT @@ROWCOUNT;


UPDATE [Buildings] SET [CreatedDate] = '2026-02-20T10:17:59.0580508+04:00'
WHERE [Id] = 9;
SELECT @@ROWCOUNT;


UPDATE [Buildings] SET [CreatedDate] = '2026-02-20T10:17:59.0580509+04:00'
WHERE [Id] = 10;
SELECT @@ROWCOUNT;


UPDATE [Priorities] SET [CreatedDate] = '2026-02-20T10:17:59.0565181+04:00'
WHERE [Id] = 1;
SELECT @@ROWCOUNT;


UPDATE [Priorities] SET [CreatedDate] = '2026-02-20T10:17:59.0573024+04:00'
WHERE [Id] = 2;
SELECT @@ROWCOUNT;


UPDATE [Priorities] SET [CreatedDate] = '2026-02-20T10:17:59.0573036+04:00'
WHERE [Id] = 3;
SELECT @@ROWCOUNT;


UPDATE [Priorities] SET [CreatedDate] = '2026-02-20T10:17:59.0573056+04:00'
WHERE [Id] = 4;
SELECT @@ROWCOUNT;


UPDATE [Priorities] SET [CreatedDate] = '2026-02-20T10:17:59.0573057+04:00'
WHERE [Id] = 5;
SELECT @@ROWCOUNT;


UPDATE [Priorities] SET [CreatedDate] = '2026-02-20T10:17:59.0573058+04:00'
WHERE [Id] = 6;
SELECT @@ROWCOUNT;


UPDATE [Priorities] SET [CreatedDate] = '2026-02-20T10:17:59.0573059+04:00'
WHERE [Id] = 7;
SELECT @@ROWCOUNT;


UPDATE [Priorities] SET [CreatedDate] = '2026-02-20T10:17:59.0573060+04:00'
WHERE [Id] = 8;
SELECT @@ROWCOUNT;


UPDATE [Priorities] SET [CreatedDate] = '2026-02-20T10:17:59.0573061+04:00'
WHERE [Id] = 9;
SELECT @@ROWCOUNT;


UPDATE [Priorities] SET [CreatedDate] = '2026-02-20T10:17:59.0573061+04:00'
WHERE [Id] = 10;
SELECT @@ROWCOUNT;


UPDATE [Priorities] SET [CreatedDate] = '2026-02-20T10:17:59.0573062+04:00'
WHERE [Id] = 11;
SELECT @@ROWCOUNT;


UPDATE [Priorities] SET [CreatedDate] = '2026-02-20T10:17:59.0573063+04:00'
WHERE [Id] = 12;
SELECT @@ROWCOUNT;


UPDATE [Priorities] SET [CreatedDate] = '2026-02-20T10:17:59.0573064+04:00'
WHERE [Id] = 13;
SELECT @@ROWCOUNT;


UPDATE [Priorities] SET [CreatedDate] = '2026-02-20T10:17:59.0573065+04:00'
WHERE [Id] = 14;
SELECT @@ROWCOUNT;


UPDATE [Priorities] SET [CreatedDate] = '2026-02-20T10:17:59.0573066+04:00'
WHERE [Id] = 15;
SELECT @@ROWCOUNT;


UPDATE [Priorities] SET [CreatedDate] = '2026-02-20T10:17:59.0573081+04:00'
WHERE [Id] = 16;
SELECT @@ROWCOUNT;


UPDATE [Priorities] SET [CreatedDate] = '2026-02-20T10:17:59.0573082+04:00'
WHERE [Id] = 17;
SELECT @@ROWCOUNT;


UPDATE [Priorities] SET [CreatedDate] = '2026-02-20T10:17:59.0573083+04:00'
WHERE [Id] = 18;
SELECT @@ROWCOUNT;


UPDATE [Priorities] SET [CreatedDate] = '2026-02-20T10:17:59.0573084+04:00'
WHERE [Id] = 19;
SELECT @@ROWCOUNT;


UPDATE [Priorities] SET [CreatedDate] = '2026-02-20T10:17:59.0573085+04:00'
WHERE [Id] = 20;
SELECT @@ROWCOUNT;


UPDATE [Priorities] SET [CreatedDate] = '2026-02-20T10:17:59.0573086+04:00'
WHERE [Id] = 21;
SELECT @@ROWCOUNT;


UPDATE [Priorities] SET [CreatedDate] = '2026-02-20T10:17:59.0573087+04:00'
WHERE [Id] = 22;
SELECT @@ROWCOUNT;


UPDATE [Priorities] SET [CreatedDate] = '2026-02-20T10:17:59.0573087+04:00'
WHERE [Id] = 23;
SELECT @@ROWCOUNT;


UPDATE [Priorities] SET [CreatedDate] = '2026-02-20T10:17:59.0573088+04:00'
WHERE [Id] = 24;
SELECT @@ROWCOUNT;


UPDATE [dbo].[contracts] SET [CreatedDate] = '2026-02-20T10:17:59.0593064+04:00'
WHERE [ContractId] = 1;
SELECT @@ROWCOUNT;


UPDATE [dbo].[contracts] SET [CreatedDate] = '2026-02-20T10:17:59.0593299+04:00'
WHERE [ContractId] = 2;
SELECT @@ROWCOUNT;


UPDATE [dbo].[contracts] SET [CreatedDate] = '2026-02-20T10:17:59.0593303+04:00'
WHERE [ContractId] = 3;
SELECT @@ROWCOUNT;


UPDATE [dbo].[contracts] SET [CreatedDate] = '2026-02-20T10:17:59.0593305+04:00'
WHERE [ContractId] = 4;
SELECT @@ROWCOUNT;


UPDATE [dbo].[contracts] SET [CreatedDate] = '2026-02-20T10:17:59.0593307+04:00'
WHERE [ContractId] = 5;
SELECT @@ROWCOUNT;


UPDATE [dbo].[contracts] SET [CreatedDate] = '2026-02-20T10:17:59.0593309+04:00'
WHERE [ContractId] = 6;
SELECT @@ROWCOUNT;


UPDATE [dbo].[contracts] SET [CreatedDate] = '2026-02-20T10:17:59.0593311+04:00'
WHERE [ContractId] = 7;
SELECT @@ROWCOUNT;


UPDATE [dbo].[contracts] SET [CreatedDate] = '2026-02-20T10:17:59.0593313+04:00'
WHERE [ContractId] = 8;
SELECT @@ROWCOUNT;


UPDATE [dbo].[contracts] SET [CreatedDate] = '2026-02-20T10:17:59.0593315+04:00'
WHERE [ContractId] = 9;
SELECT @@ROWCOUNT;


UPDATE [dbo].[contracts] SET [CreatedDate] = '2026-02-20T10:17:59.0593320+04:00'
WHERE [ContractId] = 10;
SELECT @@ROWCOUNT;


IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Category', N'CreatedDate', N'IsActive', N'ModuleScope', N'SortOrder', N'Value') AND [object_id] = OBJECT_ID(N'[universal_lookups]'))
    SET IDENTITY_INSERT [universal_lookups] ON;
INSERT INTO [universal_lookups] ([Id], [Category], [CreatedDate], [IsActive], [ModuleScope], [SortOrder], [Value])
VALUES (1, N'Condition', '2026-02-20T00:00:00.0000000', CAST(1 AS bit), N'Location', 1, N'Excellent'),
(2, N'Condition', '2026-02-20T00:00:00.0000000', CAST(1 AS bit), N'Location', 2, N'Good'),
(3, N'Condition', '2026-02-20T00:00:00.0000000', CAST(1 AS bit), N'Location', 3, N'Fair'),
(4, N'Condition', '2026-02-20T00:00:00.0000000', CAST(1 AS bit), N'Location', 4, N'Poor');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Category', N'CreatedDate', N'IsActive', N'ModuleScope', N'SortOrder', N'Value') AND [object_id] = OBJECT_ID(N'[universal_lookups]'))
    SET IDENTITY_INSERT [universal_lookups] OFF;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260220061800_AddUniversalLookup', N'10.0.2');

COMMIT;
GO


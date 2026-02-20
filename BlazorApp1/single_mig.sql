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

UPDATE [Buildings] SET [CreatedDate] = '2026-02-20T10:21:34.9988663+04:00'
WHERE [Id] = 1;
SELECT @@ROWCOUNT;


UPDATE [Buildings] SET [CreatedDate] = '2026-02-20T10:21:34.9989051+04:00'
WHERE [Id] = 2;
SELECT @@ROWCOUNT;


UPDATE [Buildings] SET [CreatedDate] = '2026-02-20T10:21:34.9989052+04:00'
WHERE [Id] = 3;
SELECT @@ROWCOUNT;


UPDATE [Buildings] SET [CreatedDate] = '2026-02-20T10:21:34.9989053+04:00'
WHERE [Id] = 4;
SELECT @@ROWCOUNT;


UPDATE [Buildings] SET [CreatedDate] = '2026-02-20T10:21:34.9989054+04:00'
WHERE [Id] = 5;
SELECT @@ROWCOUNT;


UPDATE [Buildings] SET [CreatedDate] = '2026-02-20T10:21:34.9989055+04:00'
WHERE [Id] = 6;
SELECT @@ROWCOUNT;


UPDATE [Buildings] SET [CreatedDate] = '2026-02-20T10:21:34.9989056+04:00'
WHERE [Id] = 7;
SELECT @@ROWCOUNT;


UPDATE [Buildings] SET [CreatedDate] = '2026-02-20T10:21:34.9989057+04:00'
WHERE [Id] = 8;
SELECT @@ROWCOUNT;


UPDATE [Buildings] SET [CreatedDate] = '2026-02-20T10:21:34.9989057+04:00'
WHERE [Id] = 9;
SELECT @@ROWCOUNT;


UPDATE [Buildings] SET [CreatedDate] = '2026-02-20T10:21:34.9989058+04:00'
WHERE [Id] = 10;
SELECT @@ROWCOUNT;


UPDATE [Priorities] SET [CreatedDate] = '2026-02-20T10:21:34.9975115+04:00'
WHERE [Id] = 1;
SELECT @@ROWCOUNT;


UPDATE [Priorities] SET [CreatedDate] = '2026-02-20T10:21:34.9982951+04:00'
WHERE [Id] = 2;
SELECT @@ROWCOUNT;


UPDATE [Priorities] SET [CreatedDate] = '2026-02-20T10:21:34.9982962+04:00'
WHERE [Id] = 3;
SELECT @@ROWCOUNT;


UPDATE [Priorities] SET [CreatedDate] = '2026-02-20T10:21:34.9982963+04:00'
WHERE [Id] = 4;
SELECT @@ROWCOUNT;


UPDATE [Priorities] SET [CreatedDate] = '2026-02-20T10:21:34.9982964+04:00'
WHERE [Id] = 5;
SELECT @@ROWCOUNT;


UPDATE [Priorities] SET [CreatedDate] = '2026-02-20T10:21:34.9982965+04:00'
WHERE [Id] = 6;
SELECT @@ROWCOUNT;


UPDATE [Priorities] SET [CreatedDate] = '2026-02-20T10:21:34.9982966+04:00'
WHERE [Id] = 7;
SELECT @@ROWCOUNT;


UPDATE [Priorities] SET [CreatedDate] = '2026-02-20T10:21:34.9982967+04:00'
WHERE [Id] = 8;
SELECT @@ROWCOUNT;


UPDATE [Priorities] SET [CreatedDate] = '2026-02-20T10:21:34.9982968+04:00'
WHERE [Id] = 9;
SELECT @@ROWCOUNT;


UPDATE [Priorities] SET [CreatedDate] = '2026-02-20T10:21:34.9982969+04:00'
WHERE [Id] = 10;
SELECT @@ROWCOUNT;


UPDATE [Priorities] SET [CreatedDate] = '2026-02-20T10:21:34.9982970+04:00'
WHERE [Id] = 11;
SELECT @@ROWCOUNT;


UPDATE [Priorities] SET [CreatedDate] = '2026-02-20T10:21:34.9982970+04:00'
WHERE [Id] = 12;
SELECT @@ROWCOUNT;


UPDATE [Priorities] SET [CreatedDate] = '2026-02-20T10:21:34.9982971+04:00'
WHERE [Id] = 13;
SELECT @@ROWCOUNT;


UPDATE [Priorities] SET [CreatedDate] = '2026-02-20T10:21:34.9982972+04:00'
WHERE [Id] = 14;
SELECT @@ROWCOUNT;


UPDATE [Priorities] SET [CreatedDate] = '2026-02-20T10:21:34.9982973+04:00'
WHERE [Id] = 15;
SELECT @@ROWCOUNT;


UPDATE [Priorities] SET [CreatedDate] = '2026-02-20T10:21:34.9982989+04:00'
WHERE [Id] = 16;
SELECT @@ROWCOUNT;


UPDATE [Priorities] SET [CreatedDate] = '2026-02-20T10:21:34.9982990+04:00'
WHERE [Id] = 17;
SELECT @@ROWCOUNT;


UPDATE [Priorities] SET [CreatedDate] = '2026-02-20T10:21:34.9982991+04:00'
WHERE [Id] = 18;
SELECT @@ROWCOUNT;


UPDATE [Priorities] SET [CreatedDate] = '2026-02-20T10:21:34.9982992+04:00'
WHERE [Id] = 19;
SELECT @@ROWCOUNT;


UPDATE [Priorities] SET [CreatedDate] = '2026-02-20T10:21:34.9982993+04:00'
WHERE [Id] = 20;
SELECT @@ROWCOUNT;


UPDATE [Priorities] SET [CreatedDate] = '2026-02-20T10:21:34.9982994+04:00'
WHERE [Id] = 21;
SELECT @@ROWCOUNT;


UPDATE [Priorities] SET [CreatedDate] = '2026-02-20T10:21:34.9982995+04:00'
WHERE [Id] = 22;
SELECT @@ROWCOUNT;


UPDATE [Priorities] SET [CreatedDate] = '2026-02-20T10:21:34.9982996+04:00'
WHERE [Id] = 23;
SELECT @@ROWCOUNT;


UPDATE [Priorities] SET [CreatedDate] = '2026-02-20T10:21:34.9982997+04:00'
WHERE [Id] = 24;
SELECT @@ROWCOUNT;


UPDATE [dbo].[contracts] SET [CreatedDate] = '2026-02-20T10:21:35.0000831+04:00'
WHERE [ContractId] = 1;
SELECT @@ROWCOUNT;


UPDATE [dbo].[contracts] SET [CreatedDate] = '2026-02-20T10:21:35.0001029+04:00'
WHERE [ContractId] = 2;
SELECT @@ROWCOUNT;


UPDATE [dbo].[contracts] SET [CreatedDate] = '2026-02-20T10:21:35.0001033+04:00'
WHERE [ContractId] = 3;
SELECT @@ROWCOUNT;


UPDATE [dbo].[contracts] SET [CreatedDate] = '2026-02-20T10:21:35.0001035+04:00'
WHERE [ContractId] = 4;
SELECT @@ROWCOUNT;


UPDATE [dbo].[contracts] SET [CreatedDate] = '2026-02-20T10:21:35.0001038+04:00'
WHERE [ContractId] = 5;
SELECT @@ROWCOUNT;


UPDATE [dbo].[contracts] SET [CreatedDate] = '2026-02-20T10:21:35.0001040+04:00'
WHERE [ContractId] = 6;
SELECT @@ROWCOUNT;


UPDATE [dbo].[contracts] SET [CreatedDate] = '2026-02-20T10:21:35.0001042+04:00'
WHERE [ContractId] = 7;
SELECT @@ROWCOUNT;


UPDATE [dbo].[contracts] SET [CreatedDate] = '2026-02-20T10:21:35.0001044+04:00'
WHERE [ContractId] = 8;
SELECT @@ROWCOUNT;


UPDATE [dbo].[contracts] SET [CreatedDate] = '2026-02-20T10:21:35.0001046+04:00'
WHERE [ContractId] = 9;
SELECT @@ROWCOUNT;


UPDATE [dbo].[contracts] SET [CreatedDate] = '2026-02-20T10:21:35.0001053+04:00'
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
VALUES (N'20260220062135_AddUniversalLookupV2', N'10.0.2');

COMMIT;
GO


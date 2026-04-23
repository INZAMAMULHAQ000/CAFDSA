CREATE TABLE [CostCodes] (
    [Id] int NOT NULL IDENTITY,
    [Key] nvarchar(max) NOT NULL,
    [Code] nvarchar(max) NOT NULL,
    [Mandatory] nvarchar(max) NOT NULL,
    [ShortDescription] nvarchar(max) NOT NULL,
    [GroupingCode] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_CostCodes] PRIMARY KEY ([Id])
);

INSERT INTO [CostCodes] ([Key], [Code], [Mandatory], [ShortDescription], [GroupingCode])
VALUES 
(N'CC-001', N'MAINT-01', N'No', N'General Maintenance', N'MAINT'),
(N'CC-002', N'ELEC-01', N'Yes', N'Electrical Repairs', N'ELEC'),
(N'CC-003', N'PLUM-01', N'No', N'Plumbing Services', N'PLUM');
GO

CREATE TABLE [CostCentres] (
    [Id] int NOT NULL IDENTITY,
    [Key] nvarchar(max) NOT NULL,
    [Name] nvarchar(max) NOT NULL,
    [Area] nvarchar(max) NOT NULL,
    [ShortDescription] nvarchar(max) NOT NULL,
    [Status] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_CostCentres] PRIMARY KEY ([Id])
);

INSERT INTO [CostCentres] ([Key], [Name], [Area], [ShortDescription], [Status])
VALUES (N'General', N'General', N'0', N'', N'Active'),
       (N'Repairs', N'Repairs', N'0', N'', N'Active');
GO

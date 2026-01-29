SET IDENTITY_INSERT [dbo].[Disciplines] OFF;
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Disciplines]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Disciplines](
        [Id] [int] IDENTITY(1,1) NOT NULL,
        [Code] [nvarchar](max) NOT NULL,
        [Name] [nvarchar](max) NOT NULL,
        CONSTRAINT [PK_Disciplines] PRIMARY KEY CLUSTERED 
        (
            [Id] ASC
        )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
    ) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
END
GO

SET IDENTITY_INSERT [dbo].[Disciplines] ON;
GO

INSERT INTO [dbo].[Disciplines] ([Id], [Code], [Name]) VALUES 
(1, N'Audit & Compliance', N'HSE officer'),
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
GO

SET IDENTITY_INSERT [dbo].[Disciplines] OFF;
GO

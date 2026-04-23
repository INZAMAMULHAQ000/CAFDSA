-- Create ServiceTypes table if it doesn't exist
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[ServiceTypes]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[ServiceTypes] (
        [Id] INT IDENTITY(1,1) NOT NULL,
        [Key] NVARCHAR(MAX) NOT NULL,
        [Description] NVARCHAR(MAX) NOT NULL,
        CONSTRAINT [PK_ServiceTypes] PRIMARY KEY CLUSTERED ([Id] ASC)
    );
END

-- Seed initial data
IF NOT EXISTS (SELECT 1 FROM [dbo].[ServiceTypes] WHERE [Key] = 'RM')
    INSERT INTO [dbo].[ServiceTypes] ([Key], [Description]) VALUES ('RM', 'Reactive maintenance');

IF NOT EXISTS (SELECT 1 FROM [dbo].[ServiceTypes] WHERE [Key] = 'CM')
    INSERT INTO [dbo].[ServiceTypes] ([Key], [Description]) VALUES ('CM', 'Corrective maintenance');

IF NOT EXISTS (SELECT 1 FROM [dbo].[ServiceTypes] WHERE [Key] = 'PPM')
    INSERT INTO [dbo].[ServiceTypes] ([Key], [Description]) VALUES ('PPM', 'Planned preventive maintenance');

IF NOT EXISTS (SELECT 1 FROM [dbo].[ServiceTypes] WHERE [Key] = 'P(A)M')
    INSERT INTO [dbo].[ServiceTypes] ([Key], [Description]) VALUES ('P(A)M', 'Proactive maintenance');

GO

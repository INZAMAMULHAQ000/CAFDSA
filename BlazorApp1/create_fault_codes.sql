IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'FaultCodes')
BEGIN
    CREATE TABLE [FaultCodes] (
        [Id] int NOT NULL IDENTITY,
        [Code] nvarchar(max) NOT NULL,
        [Description] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_FaultCodes] PRIMARY KEY ([Id])
    );

    INSERT INTO [FaultCodes] ([Code], [Description]) VALUES 
    ('Misuse', 'Asset not used as intended'),
    ('No Fault Found', 'Unable to replicate issue'),
    ('Old or Aged Equipmen', 'Equipme has passed life expenses and shoudl be considered for replacement'),
    ('PPM', 'Planned Preventative Maintenance'),
    ('Training', 'Operator training required/delivered'),
    ('Vandalism', 'Euipemnt has been damaged by unknown agressor');
END

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'LevelOfCompletions')
BEGIN
    CREATE TABLE [LevelOfCompletions] (
        [Id] int NOT NULL IDENTITY,
        [Code] nvarchar(max) NOT NULL,
        [Name] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_LevelOfCompletions] PRIMARY KEY ([Id])
    );

    INSERT INTO [LevelOfCompletions] ([Code], [Name]) VALUES 
    ('ACCESS', 'Denied Access'),
    ('BUSINESS PROCESS WORKFLOW', 'ACCESS DENIED'),
    ('CANCELLED', 'Cancelled by FM'),
    ('CANCELLED', 'Cancelled by Requestor'),
    ('CANCELLED', 'Cancelled by Engineer/Technician'),
    ('CANCELLED', 'Cancelled as Duplicate'),
    ('CON1', 'Invoice Submitted'),
    ('EOT', 'Extension of Time Requested'),
    ('EVOGO', 'Accepted'),
    ('EVOGO', 'Arrived'),
    ('EVOGO', 'Asset Linked'),
    ('EVOGO', 'Asset Unlinked'),
    ('EVOGO', 'Attendance Confirmed'),
    ('EVOGO', 'Attendance Not Confirmed'),
    ('EVOGO', 'Completed'),
    ('EVOGO', 'Contained'),
    ('EVOGO', 'Hazard Identification'),
    ('EVOGO', 'Paused'),
    ('EVOGO', 'Reassigned'),
    ('EVOGO', 'Rejected'),
    ('EVOGO', 'Resumed'),
    ('EVOGO', 'Returned'),
    ('EVOGO', 'Risk Assessment'),
    ('EVOGO', 'Started');
END

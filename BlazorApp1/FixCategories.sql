IF OBJECT_ID(N'[Categories]', N'U') IS NULL
BEGIN
    CREATE TABLE [Categories] (
        [Id] int NOT NULL IDENTITY,
        [Code] nvarchar(100) NOT NULL,
        [Description] nvarchar(200) NOT NULL,
        CONSTRAINT [PK_Categories] PRIMARY KEY ([Id])
    );
END
GO

SET IDENTITY_INSERT [Categories] ON;
GO

INSERT INTO [Categories] (Id, Code, Description) VALUES
(1, 'Portering', '5.4.5 Steam and Condensate Distribution'),
(2, 'Access Control', 'Auto Doors'),
(3, 'Accidents & Incidents', 'Incident - MAJOR'),
(4, 'Accidents & Incidents', 'Incident - Minor'),
(5, 'Accidents & Incidents', 'Injury/Accident'),
(6, 'Actuators', 'Actuators'),
(7, 'Actuators', 'Actuators'),
(8, 'Air Conditioning', 'Air Conditioning'),
(9, 'Air Handling Units', 'Air Handling Units'),
(10, 'Audit & Inspection', 'Bio Hazards Storage'),
(11, 'Audit & Inspection', 'Building Inspection'),
(12, 'Audit & Inspection', 'Chemical Storage'),
(13, 'Audit & Inspection', 'Drugs & Medication Storage'),
(14, 'Audit & Inspection', 'Location Inspection'),
(15, 'Audit & Inspection', 'QA/QC'),
(16, 'Audit & Inspection', 'Site Inspection'),
(17, 'Audit & Inspection', 'Storage'),
(18, 'Audit & Inspection', 'Waste Management'),
(19, 'Belts', 'Belts'),
(20, 'Boiler - Oil', 'Boiler - Oil'),
(21, 'Boilers/Heat Generators', 'Boilers/Heat Generators'),
(22, 'Building Management Systems', 'Building Management Systems'),
(23, 'Burners', 'Burners');
GO

SET IDENTITY_INSERT [Categories] OFF;
GO

-- Migration script to create IssueDescriptions table and seed initial data
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[IssueDescriptions]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[IssueDescriptions] (
        [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [Description] NVARCHAR(255) NOT NULL,
        [IsActive] BIT NOT NULL DEFAULT 1
    );
END

-- Seed 50 relevant issue descriptions
SET IDENTITY_INSERT [dbo].[IssueDescriptions] ON;

INSERT INTO [dbo].[IssueDescriptions] ([Id], [Description], [IsActive]) VALUES (1, N'AC Not Cooling', 1);
INSERT INTO [dbo].[IssueDescriptions] ([Id], [Description], [IsActive]) VALUES (2, N'Broken Window', 1);
INSERT INTO [dbo].[IssueDescriptions] ([Id], [Description], [IsActive]) VALUES (3, N'Leaking Pipe', 1);
INSERT INTO [dbo].[IssueDescriptions] ([Id], [Description], [IsActive]) VALUES (4, N'Flickering Lights', 1);
INSERT INTO [dbo].[IssueDescriptions] ([Id], [Description], [IsActive]) VALUES (5, N'Door Handle Loose', 1);
INSERT INTO [dbo].[IssueDescriptions] ([Id], [Description], [IsActive]) VALUES (6, N'Elevator Stuck', 1);
INSERT INTO [dbo].[IssueDescriptions] ([Id], [Description], [IsActive]) VALUES (7, N'Smell of Burning', 1);
INSERT INTO [dbo].[IssueDescriptions] ([Id], [Description], [IsActive]) VALUES (8, N'Water Leakage from Ceiling', 1);
INSERT INTO [dbo].[IssueDescriptions] ([Id], [Description], [IsActive]) VALUES (9, N'Toilet Clogged', 1);
INSERT INTO [dbo].[IssueDescriptions] ([Id], [Description], [IsActive]) VALUES (10, N'Power Outage in Office', 1);
INSERT INTO [dbo].[IssueDescriptions] ([Id], [Description], [IsActive]) VALUES (11, N'Pest Control Required', 1);
INSERT INTO [dbo].[IssueDescriptions] ([Id], [Description], [IsActive]) VALUES (12, N'Furniture Repair', 1);
INSERT INTO [dbo].[IssueDescriptions] ([Id], [Description], [IsActive]) VALUES (13, N'Painting Required', 1);
INSERT INTO [dbo].[IssueDescriptions] ([Id], [Description], [IsActive]) VALUES (14, N'Carpeting Torn', 1);
INSERT INTO [dbo].[IssueDescriptions] ([Id], [Description], [IsActive]) VALUES (15, N'Fire Alarm Beeping', 1);
INSERT INTO [dbo].[IssueDescriptions] ([Id], [Description], [IsActive]) VALUES (16, N'Emergency Exit Blocked', 1);
INSERT INTO [dbo].[IssueDescriptions] ([Id], [Description], [IsActive]) VALUES (17, N'Internet Connectivity Issue', 1);
INSERT INTO [dbo].[IssueDescriptions] ([Id], [Description], [IsActive]) VALUES (18, N'Printer Not Responding', 1);
INSERT INTO [dbo].[IssueDescriptions] ([Id], [Description], [IsActive]) VALUES (19, N'Broken Lock on Storage Room', 1);
INSERT INTO [dbo].[IssueDescriptions] ([Id], [Description], [IsActive]) VALUES (20, N'Spilled Liquid in Hallway', 1);
INSERT INTO [dbo].[IssueDescriptions] ([Id], [Description], [IsActive]) VALUES (21, N'Waste Bin Overflowing', 1);
INSERT INTO [dbo].[IssueDescriptions] ([Id], [Description], [IsActive]) VALUES (22, N'Vandalism/Graffiti', 1);
INSERT INTO [dbo].[IssueDescriptions] ([Id], [Description], [IsActive]) VALUES (23, N'Excessive Noise from HVAC', 1);
INSERT INTO [dbo].[IssueDescriptions] ([Id], [Description], [IsActive]) VALUES (24, N'Slippery Floor Warning Needed', 1);
INSERT INTO [dbo].[IssueDescriptions] ([Id], [Description], [IsActive]) VALUES (25, N'Light Bulb Needs Replacement', 1);
INSERT INTO [dbo].[IssueDescriptions] ([Id], [Description], [IsActive]) VALUES (26, N'Faulty Power Socket', 1);
INSERT INTO [dbo].[IssueDescriptions] ([Id], [Description], [IsActive]) VALUES (27, N'Broken Desk Chair', 1);
INSERT INTO [dbo].[IssueDescriptions] ([Id], [Description], [IsActive]) VALUES (28, N'Air Purifier Filter Replacement', 1);
INSERT INTO [dbo].[IssueDescriptions] ([Id], [Description], [IsActive]) VALUES (29, N'Clogged Drain in Cafeteria', 1);
INSERT INTO [dbo].[IssueDescriptions] ([Id], [Description], [IsActive]) VALUES (30, N'Thermostat Malfunction', 1);
INSERT INTO [dbo].[IssueDescriptions] ([Id], [Description], [IsActive]) VALUES (31, N'Wall Crack Inspection', 1);
INSERT INTO [dbo].[IssueDescriptions] ([Id], [Description], [IsActive]) VALUES (32, N'Roof Leakage After Rain', 1);
INSERT INTO [dbo].[IssueDescriptions] ([Id], [Description], [IsActive]) VALUES (33, N'Infestation of Ants', 1);
INSERT INTO [dbo].[IssueDescriptions] ([Id], [Description], [IsActive]) VALUES (34, N'Faulty Projector in Meeting Room', 1);
INSERT INTO [dbo].[IssueDescriptions] ([Id], [Description], [IsActive]) VALUES (35, N'Loose Electrical Wiring', 1);
INSERT INTO [dbo].[IssueDescriptions] ([Id], [Description], [IsActive]) VALUES (36, N'Security Camera Blind Spot', 1);
INSERT INTO [dbo].[IssueDescriptions] ([Id], [Description], [IsActive]) VALUES (37, N'Intercom System Not Working', 1);
INSERT INTO [dbo].[IssueDescriptions] ([Id], [Description], [IsActive]) VALUES (38, N'Broken Mirror in Restroom', 1);
INSERT INTO [dbo].[IssueDescriptions] ([Id], [Description], [IsActive]) VALUES (39, N'Hand Sanitizer Dispenser Empty', 1);
INSERT INTO [dbo].[IssueDescriptions] ([Id], [Description], [IsActive]) VALUES (40, N'Stair Tread Worn Out', 1);
INSERT INTO [dbo].[IssueDescriptions] ([Id], [Description], [IsActive]) VALUES (41, N'Automatic Door Sensor Fail', 1);
INSERT INTO [dbo].[IssueDescriptions] ([Id], [Description], [IsActive]) VALUES (42, N'Pantry Sink Faucet Leaking', 1);
INSERT INTO [dbo].[IssueDescriptions] ([Id], [Description], [IsActive]) VALUES (43, N'Damaged Partition Wall', 1);
INSERT INTO [dbo].[IssueDescriptions] ([Id], [Description], [IsActive]) VALUES (44, N'Broken Blind/Shade', 1);
INSERT INTO [dbo].[IssueDescriptions] ([Id], [Description], [IsActive]) VALUES (45, N'Cooler Water Supply Issue', 1);
INSERT INTO [dbo].[IssueDescriptions] ([Id], [Description], [IsActive]) VALUES (46, N'Gym Equipment Malfunction', 1);
INSERT INTO [dbo].[IssueDescriptions] ([Id], [Description], [IsActive]) VALUES (47, N'Parking Lot Light Out', 1);
INSERT INTO [dbo].[IssueDescriptions] ([Id], [Description], [IsActive]) VALUES (48, N'Landscape Sprinkler Broken', 1);
INSERT INTO [dbo].[IssueDescriptions] ([Id], [Description], [IsActive]) VALUES (49, N'Main Entry Gate Jammed', 1);
INSERT INTO [dbo].[IssueDescriptions] ([Id], [Description], [IsActive]) VALUES (50, N'External Wall Paint Peeling', 1);

SET IDENTITY_INSERT [dbo].[IssueDescriptions] OFF;

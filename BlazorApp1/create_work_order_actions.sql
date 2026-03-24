IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'work_order_actions')
BEGIN
    CREATE TABLE work_order_actions (
        Id INT PRIMARY KEY IDENTITY(1,1),
        WorkOrderId INT NOT NULL,
        SortOrder INT NOT NULL DEFAULT 0,
        Name NVARCHAR(255) NOT NULL,
        Actioned DATETIME2 NOT NULL DEFAULT GETDATE(),
        Asset NVARCHAR(255) NULL,
        BuildingId INT NULL,
        LocationId INT NULL,
        Comments NVARCHAR(MAX) NULL,
        Duration DECIMAL(18,2) NOT NULL DEFAULT 0,
        CreatedDate DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        CONSTRAINT FK_work_order_actions_WorkOrders_WorkOrderId FOREIGN KEY (WorkOrderId) REFERENCES WorkOrders(Id) ON DELETE CASCADE,
        CONSTRAINT FK_work_order_actions_Buildings_BuildingId FOREIGN KEY (BuildingId) REFERENCES Buildings(Id),
        CONSTRAINT FK_work_order_actions_Locations_LocationId FOREIGN KEY (LocationId) REFERENCES Locations(Id)
    );

    CREATE INDEX IX_work_order_actions_WorkOrderId ON work_order_actions (WorkOrderId);
END
GO

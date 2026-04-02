IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'work_order_requirements')
BEGIN
    CREATE TABLE work_order_requirements (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        WorkOrderId INT NOT NULL,
        Description NVARCHAR(MAX) NOT NULL,
        RequiredQuantity DECIMAL(18, 2) NULL,
        Status NVARCHAR(50) NOT NULL DEFAULT 'Pending',
        CreatedDate DATETIME NOT NULL DEFAULT GETDATE(),
        CONSTRAINT FK_WorkOrderRequirements_WorkOrders FOREIGN KEY (WorkOrderId) 
            REFERENCES WorkOrders(Id) ON DELETE CASCADE
    );

    CREATE INDEX IX_WorkOrderRequirements_WorkOrderId ON work_order_requirements(WorkOrderId);
END
GO

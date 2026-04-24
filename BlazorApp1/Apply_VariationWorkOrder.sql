USE [CafmDb];
GO
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO

-- Add Variation Work Order columns
IF NOT EXISTS (
    SELECT * FROM sys.columns 
    WHERE object_id = OBJECT_ID(N'[dbo].[WorkOrders]') 
    AND name = 'ParentWorkOrderId'
)
BEGIN
    ALTER TABLE dbo.WorkOrders
    ADD ParentWorkOrderId INT NULL,
        IsVariation BIT NOT NULL DEFAULT 0;
END
GO

IF NOT EXISTS (
    SELECT * FROM sys.columns 
    WHERE object_id = OBJECT_ID(N'[dbo].[WorkOrders]') 
    AND name = 'WorkOrderType'
)
BEGIN
    ALTER TABLE dbo.WorkOrders
    ADD WorkOrderType NVARCHAR(50) NULL;
END
GO

-- Add Self-Reference FK
IF NOT EXISTS (
    SELECT * FROM sys.foreign_keys 
    WHERE object_id = OBJECT_ID(N'[dbo].[FK_WorkOrders_Parent]')
    AND parent_object_id = OBJECT_ID(N'[dbo].[WorkOrders]')
)
BEGIN
    ALTER TABLE dbo.WorkOrders
    ADD CONSTRAINT FK_WorkOrders_Parent
    FOREIGN KEY (ParentWorkOrderId)
    REFERENCES dbo.WorkOrders(Id)
    ON DELETE NO ACTION;
END
GO

-- Add Index
IF NOT EXISTS (
    SELECT * FROM sys.indexes 
    WHERE name = 'IX_WorkOrders_ParentWorkOrderId' 
    AND object_id = OBJECT_ID('dbo.WorkOrders')
)
BEGIN
    CREATE INDEX IX_WorkOrders_ParentWorkOrderId
    ON dbo.WorkOrders(ParentWorkOrderId);
END
GO

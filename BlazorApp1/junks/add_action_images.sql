-- Work Order Action Images Migration
-- Run this script on your CafmDb database

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'work_order_action_images')
BEGIN
    CREATE TABLE work_order_action_images (
        Id INT PRIMARY KEY IDENTITY(1,1),
        WorkOrderId INT NOT NULL,
        ActionId INT NULL,  -- NULL = general WO image (not tied to a specific action)
        ImageType NVARCHAR(10) NOT NULL DEFAULT 'Before', -- 'Before' or 'After'
        FileName NVARCHAR(500) NOT NULL,
        FilePath NVARCHAR(1000) NOT NULL,
        UploadedByUserId INT NOT NULL,
        UploadedDate DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        CONSTRAINT FK_action_images_WorkOrders FOREIGN KEY (WorkOrderId) REFERENCES WorkOrders(Id) ON DELETE CASCADE,
        CONSTRAINT FK_action_images_Actions FOREIGN KEY (ActionId) REFERENCES work_order_actions(Id) ON DELETE NO ACTION,
        CONSTRAINT FK_action_images_Users FOREIGN KEY (UploadedByUserId) REFERENCES user_accounts(UserID)
    );

    CREATE INDEX IX_action_images_WorkOrderId ON work_order_action_images (WorkOrderId);
    CREATE INDEX IX_action_images_ActionId ON work_order_action_images (ActionId);
END
GO

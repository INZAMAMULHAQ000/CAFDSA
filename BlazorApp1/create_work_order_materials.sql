CREATE TABLE [dbo].[work_order_materials] (
    [Id] INT IDENTITY(1,1) NOT NULL,
    [WorkOrderId] INT NOT NULL,
    [ItemName] NVARCHAR(200) NOT NULL,
    [QuantityUsed] DECIMAL(18,2) NOT NULL,
    [Unit] NVARCHAR(50) NULL,
    [UsedByUserId] INT NOT NULL,
    [UsedDate] DATETIME NOT NULL,
    CONSTRAINT [PK_work_order_materials] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_work_order_materials_WorkOrders_WorkOrderId] FOREIGN KEY ([WorkOrderId]) REFERENCES [dbo].[WorkOrders] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_work_order_materials_user_accounts_UsedByUserId] FOREIGN KEY ([UsedByUserId]) REFERENCES [dbo].[user_accounts] ([UserID]) ON DELETE NO ACTION
);
GO
CREATE INDEX [IX_work_order_materials_WorkOrderId] ON [dbo].[work_order_materials] ([WorkOrderId]);
GO

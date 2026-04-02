CREATE TABLE [dbo].[work_order_documents] (
    [Id]               INT            IDENTITY (1, 1) NOT NULL,
    [WorkOrderId]      INT            NOT NULL,
    [FileName]         NVARCHAR (255) NOT NULL,
    [FilePath]         NVARCHAR (500) NOT NULL,
    [FileType]         NVARCHAR (50)  NOT NULL,
    [UploadedByUserId] INT            NOT NULL,
    [UploadedDate]     DATETIME       NOT NULL DEFAULT (GETDATE()),
    CONSTRAINT [PK_work_order_documents] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_work_order_documents_WorkOrders_WorkOrderId] FOREIGN KEY ([WorkOrderId]) REFERENCES [dbo].[WorkOrders] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_work_order_documents_user_accounts_UploadedByUserId] FOREIGN KEY ([UploadedByUserId]) REFERENCES [dbo].[user_accounts] ([UserID]) ON DELETE NO ACTION
);

CREATE INDEX [IX_work_order_documents_WorkOrderId] ON [dbo].[work_order_documents]([WorkOrderId] ASC);
CREATE INDEX [IX_work_order_documents_UploadedByUserId] ON [dbo].[work_order_documents]([UploadedByUserId] ASC);

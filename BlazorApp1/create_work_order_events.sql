-- Migration: AddWorkOrderEvents
IF OBJECT_ID(N'[work_order_events]') IS NULL
BEGIN
    CREATE TABLE [work_order_events] (
        [Id] int NOT NULL IDENTITY,
        [WorkOrderId] int NOT NULL,
        [EventType] nvarchar(max) NOT NULL,
        [Description] nvarchar(max) NOT NULL,
        [CreatedDate] datetime2 NOT NULL DEFAULT (GETUTCDATE()),
        CONSTRAINT [PK_work_order_events] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_work_order_events_WorkOrders_WorkOrderId] FOREIGN KEY ([WorkOrderId]) REFERENCES [WorkOrders] ([Id]) ON DELETE CASCADE
    );

    CREATE INDEX [IX_work_order_events_WorkOrderId] ON [work_order_events] ([WorkOrderId]);
END
GO

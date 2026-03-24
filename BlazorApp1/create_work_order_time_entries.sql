-- Create WorkOrderTimeEntries table if it does not exist
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='work_order_time_entries' AND xtype='U')
BEGIN
    CREATE TABLE [dbo].[work_order_time_entries] (
        [Id]            INT             IDENTITY (1, 1) NOT NULL,
        [WorkOrderId]   INT             NOT NULL,
        [ResourceName]  NVARCHAR (200)  NOT NULL,
        [DateStarted]   DATETIME2 (7)   NOT NULL,
        [DateFinished]  DATETIME2 (7)   NOT NULL,
        [TotalHours]    DECIMAL (18, 2) NOT NULL,
        CONSTRAINT [PK_work_order_time_entries] PRIMARY KEY CLUSTERED ([Id] ASC),
        CONSTRAINT [FK_work_order_time_entries_WorkOrders_WorkOrderId] FOREIGN KEY ([WorkOrderId]) REFERENCES [dbo].[WorkOrders] ([Id]) ON DELETE CASCADE
    );

    CREATE NONCLUSTERED INDEX [IX_work_order_time_entries_WorkOrderId]
        ON [dbo].[work_order_time_entries]([WorkOrderId] ASC);

    -- Sample data
    INSERT INTO [dbo].[work_order_time_entries] (WorkOrderId, ResourceName, DateStarted, DateFinished, TotalHours)
    SELECT TOP 1 Id, 'John Doe', DATEADD(HOUR, -2, GETDATE()), GETDATE(), 2.0
    FROM [dbo].[WorkOrders]
    WHERE Id IS NOT NULL;

    INSERT INTO [dbo].[work_order_time_entries] (WorkOrderId, ResourceName, DateStarted, DateFinished, TotalHours)
    SELECT TOP 1 Id, 'Jane Smith', DATEADD(HOUR, -4, GETDATE()), DATEADD(HOUR, -1, GETDATE()), 3.0
    FROM [dbo].[WorkOrders]
    WHERE Id IS NOT NULL;
END
GO

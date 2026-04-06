-- Checklist Enforcement Migration
-- Run this script manually on your database

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[work_order_actions]') AND name = N'IsMandatory')
BEGIN
    ALTER TABLE [dbo].[work_order_actions] ADD [IsMandatory] BIT NOT NULL DEFAULT 1;
END

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[work_order_actions]') AND name = N'Status')
BEGIN
    ALTER TABLE [dbo].[work_order_actions] ADD [Status] NVARCHAR(50) NOT NULL DEFAULT 'Pending';
END

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[work_order_actions]') AND name = N'Remarks')
BEGIN
    ALTER TABLE [dbo].[work_order_actions] ADD [Remarks] NVARCHAR(MAX) NULL;
END

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[work_order_actions]') AND name = N'CompletedByUserId')
BEGIN
    ALTER TABLE [dbo].[work_order_actions] ADD [CompletedByUserId] INT NULL;
    
    -- Add Foreign Key to user_accounts if it exists
    IF EXISTS (SELECT * FROM sys.tables WHERE name = 'user_accounts')
    BEGIN
        ALTER TABLE [dbo].[work_order_actions] 
        ADD CONSTRAINT [FK_work_order_actions_user_accounts] FOREIGN KEY ([CompletedByUserId]) 
        REFERENCES [dbo].[user_accounts] ([UserID]);
    END
END

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[work_order_actions]') AND name = N'CompletedDate')
BEGIN
    ALTER TABLE [dbo].[work_order_actions] ADD [CompletedDate] DATETIME NULL;
END
GO

-- Update existing actions to 'Completed' if they were already actioned before this upgrade
UPDATE [dbo].[work_order_actions] 
SET [Status] = 'Completed' 
WHERE [Status] = 'Pending' AND [Actioned] < GETDATE();
GO

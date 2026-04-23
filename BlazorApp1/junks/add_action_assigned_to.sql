-- Add AssignedToUserId to work_order_actions
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[work_order_actions]') AND name = N'AssignedToUserId')
BEGIN
    ALTER TABLE [dbo].[work_order_actions]
    ADD [AssignedToUserId] INT NULL
    CONSTRAINT FK_work_order_actions_AssignedToUser FOREIGN KEY ([AssignedToUserId])
    REFERENCES [dbo].[user_accounts] ([UserID]) ON DELETE SET NULL;
END
GO

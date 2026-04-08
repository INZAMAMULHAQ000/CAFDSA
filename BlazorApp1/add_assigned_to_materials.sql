-- Add AssignedToUserId column to work_order_materials table (only if it doesn't exist)
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[work_order_materials]') AND name = 'assigned_to_user_id')
BEGIN
    ALTER TABLE work_order_materials
    ADD assigned_to_user_id INT NULL;
END
GO

-- Add foreign key constraint (only if it doesn't exist)
IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_work_order_materials_assigned_to_user')
BEGIN
    ALTER TABLE work_order_materials
    ADD CONSTRAINT FK_work_order_materials_assigned_to_user
    FOREIGN KEY (assigned_to_user_id) REFERENCES user_accounts(UserID)
    ON DELETE SET NULL;
END
GO

-- Create index for better query performance (only if it doesn't exist)
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_work_order_materials_assigned_to_user_id' AND object_id = OBJECT_ID(N'[dbo].[work_order_materials]'))
BEGIN
    CREATE INDEX IX_work_order_materials_assigned_to_user_id 
    ON work_order_materials(assigned_to_user_id);
END
GO

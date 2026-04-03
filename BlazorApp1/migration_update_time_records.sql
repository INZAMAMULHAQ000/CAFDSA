/* MIGRATION: Update work_order_time_records for real-time tracking */

IF NOT EXISTS (
    SELECT 1 FROM sys.columns 
    WHERE object_id = OBJECT_ID('dbo.work_order_time_records') 
    AND name = 'IsActive'
)
BEGIN
    ALTER TABLE dbo.work_order_time_records 
    ADD IsActive BIT NOT NULL DEFAULT 0;
END
GO

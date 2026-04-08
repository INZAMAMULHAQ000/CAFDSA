-- Migration script to update WorkOrderRequirements status values
-- From: Pending, Ready, Completed
-- To: Requested, Waiting Delivery, Awaiting Quotation Approval, Awaiting Supplier quotation, Delivered

-- Update existing status values to new ones
UPDATE work_order_requirements
SET Status = 'Requested'
WHERE Status = 'Pending';

UPDATE work_order_requirements
SET Status = 'Delivered'
WHERE Status = 'Completed';

UPDATE work_order_requirements
SET Status = 'Waiting Delivery'
WHERE Status = 'Ready';

-- Update default constraint if needed
-- Find and drop the existing default constraint
DECLARE @ConstraintName NVARCHAR(200);
SELECT @ConstraintName = dc.name
FROM sys.default_constraints dc
INNER JOIN sys.columns c ON dc.parent_column_id = c.column_id
INNER JOIN sys.tables t ON dc.parent_object_id = t.object_id
WHERE t.name = 'work_order_requirements' AND c.name = 'Status';

IF @ConstraintName IS NOT NULL
BEGIN
    DECLARE @SQL NVARCHAR(500) = 'ALTER TABLE work_order_requirements DROP CONSTRAINT ' + @ConstraintName;
    EXEC sp_executesql @SQL;
    PRINT 'Dropped existing default constraint: ' + @ConstraintName;
END

-- Add new default constraint
ALTER TABLE work_order_requirements
ADD CONSTRAINT DF_WorkOrderRequirements_Status DEFAULT 'Requested' FOR Status;

PRINT 'Successfully updated WorkOrderRequirements status values and default constraint';
GO

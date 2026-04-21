
-- Delete all records from all related tables first (in correct order)
DELETE FROM dbo.work_order_resources;
DELETE FROM dbo.work_order_documents;

-- Now delete all records from workorders
DELETE FROM dbo.workorders;

-- Verify the tables are empty
SELECT (SELECT COUNT(*) FROM dbo.workorders) AS WorkOrdersCount,
       (SELECT COUNT(*) FROM dbo.work_order_resources) AS WorkOrderResourcesCount,
       (SELECT COUNT(*) FROM dbo.work_order_documents) AS WorkOrderDocumentsCount;

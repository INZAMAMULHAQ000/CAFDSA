
-- Delete all records from all related tables first (in correct order)
DELETE FROM dbo.work_order_resources;
DELETE FROM dbo.work_order_documents;

-- Now delete all records from workorders
DELETE FROM dbo.workorders;

-- Verify the tables are empty
SELECT (SELECT COUNT(*) FROM dbo.workorders) AS WorkOrdersCount,
       (SELECT COUNT(*) FROM dbo.work_order_resources) AS WorkOrderResourcesCount,
       (SELECT COUNT(*) FROM dbo.work_order_documents) AS WorkOrderDocumentsCount;


--since this PPM is only for the dedicated 1 year... No work orders should be generated or plotted after the 12 months from the start date...

--12M occurrence must be 1 time ... 

--the excel sheet has the start date's Month.. any random month.. either it is may or nov or oct any!!

--but from that date to next 12 months i should not see any plotts on there at the year chart... ok?? 

--is the way correct??? or you suggesting me any ideas?
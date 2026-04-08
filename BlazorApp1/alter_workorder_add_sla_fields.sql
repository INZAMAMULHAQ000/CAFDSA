-- ====================================================
-- ALTER WORKORDERS TABLE: ADD SLA TRACKING FIELDS
-- ====================================================

-- Time Tracking Fields
ALTER TABLE dbo.WorkOrders ADD ReportedTime DATETIME2 NULL;
ALTER TABLE dbo.WorkOrders ADD CreatedTime DATETIME2 NULL;
ALTER TABLE dbo.WorkOrders ADD AssignedTime DATETIME2 NULL;

-- SLA Due Times
ALTER TABLE dbo.WorkOrders ADD RespondDueTime DATETIME2 NULL;
ALTER TABLE dbo.WorkOrders ADD AttendDueTime DATETIME2 NULL;
ALTER TABLE dbo.WorkOrders ADD ResolveDueTime DATETIME2 NULL;

-- SLA Actual Times
ALTER TABLE dbo.WorkOrders ADD RespondActualTime DATETIME2 NULL;
-- AttendActualTime already exists
ALTER TABLE dbo.WorkOrders ADD ResolveActualTime DATETIME2 NULL;

-- SLA Status Fields
ALTER TABLE dbo.WorkOrders ADD RespondStatus NVARCHAR(20) NULL; -- OK, BREACHED, PENDING
ALTER TABLE dbo.WorkOrders ADD AttendStatus NVARCHAR(20) NULL;  -- OK, BREACHED, PENDING
ALTER TABLE dbo.WorkOrders ADD ResolveStatus NVARCHAR(20) NULL; -- OK, BREACHED, PENDING

-- ====================================================
-- INDEXES FOR SLA QUERIES
-- ====================================================

CREATE INDEX IX_WorkOrders_AssignedTime ON dbo.WorkOrders(AssignedTime) WHERE AssignedTime IS NOT NULL;
CREATE INDEX IX_WorkOrders_RespondStatus ON dbo.WorkOrders(RespondStatus) WHERE RespondStatus IS NOT NULL;
CREATE INDEX IX_WorkOrders_AttendStatus ON dbo.WorkOrders(AttendStatus) WHERE AttendStatus IS NOT NULL;
CREATE INDEX IX_WorkOrders_ResolveStatus ON dbo.WorkOrders(ResolveStatus) WHERE ResolveStatus IS NOT NULL;

IF OBJECT_ID('dbo.work_order_time_entries', 'U') IS NOT NULL
    DROP TABLE dbo.work_order_time_entries;

IF OBJECT_ID('dbo.work_order_time_records', 'U') IS NOT NULL
    DROP TABLE dbo.work_order_time_records;

CREATE TABLE dbo.work_order_time_records (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    WorkOrderId INT NOT NULL,
    UserId INT NOT NULL,
    DateStarted DATETIME NOT NULL,
    DateFinished DATETIME NOT NULL,
    TotalHours DECIMAL(18,2) NOT NULL,
    IsActive BIT NOT NULL DEFAULT 0,
    CONSTRAINT FK_WorkOrderTimeRecords_WorkOrders FOREIGN KEY (WorkOrderId) REFERENCES dbo.WorkOrders(Id) ON DELETE CASCADE,
    CONSTRAINT FK_WorkOrderTimeRecords_UserAccounts FOREIGN KEY (UserId) REFERENCES dbo.user_accounts(UserID)
);

CREATE INDEX IX_WorkOrderTimeRecords_WorkOrderId ON dbo.work_order_time_records(WorkOrderId);
CREATE INDEX IX_WorkOrderTimeRecords_UserId ON dbo.work_order_time_records(UserId);

-- ====================================================
-- COMPLETE SLA ENGINE MIGRATION SCRIPT
-- Run this script to set up the entire SLA engine
-- ====================================================

-- ====================================================
-- STEP 1: CREATE SLA PRIORITY CONFIGURATION TABLE
-- ====================================================

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'SLAPriorityConfig')
BEGIN
    CREATE TABLE SLAPriorityConfig (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Priority NVARCHAR(10) NOT NULL UNIQUE,
        RespondMinutes INT NOT NULL,
        AttendMinutes INT NOT NULL,
        ResolveMinutes INT NULL,
        IsActive BIT NOT NULL DEFAULT 1,
        CreatedDate DATETIME2 NOT NULL DEFAULT GETDATE(),
        ModifiedDate DATETIME2 NULL
    );

    PRINT 'SLAPriorityConfig table created successfully.';
END
ELSE
BEGIN
    PRINT 'SLAPriorityConfig table already exists.';
END
GO

-- ====================================================
-- STEP 2: SEED SLA CONFIGURATIONS
-- ====================================================

-- P1: Critical
IF NOT EXISTS (SELECT * FROM SLAPriorityConfig WHERE Priority = 'P1')
BEGIN
    INSERT INTO SLAPriorityConfig (Priority, RespondMinutes, AttendMinutes, ResolveMinutes, IsActive)
    VALUES ('P1', 5, 10, 60, 1);
    PRINT 'P1 SLA configuration seeded.';
END
ELSE
BEGIN
    UPDATE SLAPriorityConfig 
    SET RespondMinutes = 5, AttendMinutes = 10, ResolveMinutes = 60, IsActive = 1, ModifiedDate = GETDATE()
    WHERE Priority = 'P1';
    PRINT 'P1 SLA configuration updated.';
END

-- P2: High
IF NOT EXISTS (SELECT * FROM SLAPriorityConfig WHERE Priority = 'P2')
BEGIN
    INSERT INTO SLAPriorityConfig (Priority, RespondMinutes, AttendMinutes, ResolveMinutes, IsActive)
    VALUES ('P2', 30, 60, 180, 1);
    PRINT 'P2 SLA configuration seeded.';
END
ELSE
BEGIN
    UPDATE SLAPriorityConfig 
    SET RespondMinutes = 30, AttendMinutes = 60, ResolveMinutes = 180, IsActive = 1, ModifiedDate = GETDATE()
    WHERE Priority = 'P2';
    PRINT 'P2 SLA configuration updated.';
END

-- P3: Medium
IF NOT EXISTS (SELECT * FROM SLAPriorityConfig WHERE Priority = 'P3')
BEGIN
    INSERT INTO SLAPriorityConfig (Priority, RespondMinutes, AttendMinutes, ResolveMinutes, IsActive)
    VALUES ('P3', 180, 360, 1440, 1);
    PRINT 'P3 SLA configuration seeded.';
END
ELSE
BEGIN
    UPDATE SLAPriorityConfig 
    SET RespondMinutes = 180, AttendMinutes = 360, ResolveMinutes = 1440, IsActive = 1, ModifiedDate = GETDATE()
    WHERE Priority = 'P3';
    PRINT 'P3 SLA configuration updated.';
END

-- P4: Low
IF NOT EXISTS (SELECT * FROM SLAPriorityConfig WHERE Priority = 'P4')
BEGIN
    INSERT INTO SLAPriorityConfig (Priority, RespondMinutes, AttendMinutes, ResolveMinutes, IsActive)
    VALUES ('P4', 1440, 2880, NULL, 1);
    PRINT 'P4 SLA configuration seeded.';
END
ELSE
BEGIN
    UPDATE SLAPriorityConfig 
    SET RespondMinutes = 1440, AttendMinutes = 2880, ResolveMinutes = NULL, IsActive = 1, ModifiedDate = GETDATE()
    WHERE Priority = 'P4';
    PRINT 'P4 SLA configuration updated.';
END
GO

-- ====================================================
-- STEP 3: CREATE INDEX FOR SLA CONFIG
-- ====================================================

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_SLAPriorityConfig_Priority')
BEGIN
    CREATE INDEX IX_SLAPriorityConfig_Priority ON SLAPriorityConfig(Priority) WHERE IsActive = 1;
    PRINT 'Index IX_SLAPriorityConfig_Priority created.';
END
GO

-- ====================================================
-- STEP 4: ALTER WORKORDERS TABLE - ADD SLA FIELDS
-- ====================================================

-- Time Tracking Fields
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('dbo.WorkOrders') AND name = 'ReportedTime')
BEGIN
    ALTER TABLE dbo.WorkOrders ADD ReportedTime DATETIME2 NULL;
    PRINT 'Added ReportedTime column.';
END

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('dbo.WorkOrders') AND name = 'CreatedTime')
BEGIN
    ALTER TABLE dbo.WorkOrders ADD CreatedTime DATETIME2 NULL;
    PRINT 'Added CreatedTime column.';
END

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('dbo.WorkOrders') AND name = 'AssignedTime')
BEGIN
    ALTER TABLE dbo.WorkOrders ADD AssignedTime DATETIME2 NULL;
    PRINT 'Added AssignedTime column.';
END

-- SLA Due Times
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('dbo.WorkOrders') AND name = 'RespondDueTime')
BEGIN
    ALTER TABLE dbo.WorkOrders ADD RespondDueTime DATETIME2 NULL;
    PRINT 'Added RespondDueTime column.';
END

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('dbo.WorkOrders') AND name = 'AttendDueTime')
BEGIN
    ALTER TABLE dbo.WorkOrders ADD AttendDueTime DATETIME2 NULL;
    PRINT 'Added AttendDueTime column.';
END

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('dbo.WorkOrders') AND name = 'ResolveDueTime')
BEGIN
    ALTER TABLE dbo.WorkOrders ADD ResolveDueTime DATETIME2 NULL;
    PRINT 'Added ResolveDueTime column.';
END

-- SLA Actual Times
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('dbo.WorkOrders') AND name = 'RespondActualTime')
BEGIN
    ALTER TABLE dbo.WorkOrders ADD RespondActualTime DATETIME2 NULL;
    PRINT 'Added RespondActualTime column.';
END

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('dbo.WorkOrders') AND name = 'ResolveActualTime')
BEGIN
    ALTER TABLE dbo.WorkOrders ADD ResolveActualTime DATETIME2 NULL;
    PRINT 'Added ResolveActualTime column.';
END

-- SLA Status Fields
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('dbo.WorkOrders') AND name = 'RespondStatus')
BEGIN
    ALTER TABLE dbo.WorkOrders ADD RespondStatus NVARCHAR(20) NULL;
    PRINT 'Added RespondStatus column.';
END

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('dbo.WorkOrders') AND name = 'AttendStatus')
BEGIN
    ALTER TABLE dbo.WorkOrders ADD AttendStatus NVARCHAR(20) NULL;
    PRINT 'Added AttendStatus column.';
END

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('dbo.WorkOrders') AND name = 'ResolveStatus')
BEGIN
    ALTER TABLE dbo.WorkOrders ADD ResolveStatus NVARCHAR(20) NULL;
    PRINT 'Added ResolveStatus column.';
END
GO

-- ====================================================
-- STEP 5: CREATE INDEXES FOR SLA QUERIES
-- ====================================================

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_WorkOrders_AssignedTime' AND object_id = OBJECT_ID('dbo.WorkOrders'))
BEGIN
    CREATE INDEX IX_WorkOrders_AssignedTime ON dbo.WorkOrders(AssignedTime) WHERE AssignedTime IS NOT NULL;
    PRINT 'Index IX_WorkOrders_AssignedTime created.';
END

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_WorkOrders_RespondStatus' AND object_id = OBJECT_ID('dbo.WorkOrders'))
BEGIN
    CREATE INDEX IX_WorkOrders_RespondStatus ON dbo.WorkOrders(RespondStatus) WHERE RespondStatus IS NOT NULL;
    PRINT 'Index IX_WorkOrders_RespondStatus created.';
END

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_WorkOrders_AttendStatus' AND object_id = OBJECT_ID('dbo.WorkOrders'))
BEGIN
    CREATE INDEX IX_WorkOrders_AttendStatus ON dbo.WorkOrders(AttendStatus) WHERE AttendStatus IS NOT NULL;
    PRINT 'Index IX_WorkOrders_AttendStatus created.';
END

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_WorkOrders_ResolveStatus' AND object_id = OBJECT_ID('dbo.WorkOrders'))
BEGIN
    CREATE INDEX IX_WorkOrders_ResolveStatus ON dbo.WorkOrders(ResolveStatus) WHERE ResolveStatus IS NOT NULL;
    PRINT 'Index IX_WorkOrders_ResolveStatus created.';
END
GO

-- ====================================================
-- STEP 6: VERIFICATION QUERIES
-- ====================================================

PRINT '';
PRINT '====================================================';
PRINT 'MIGRATION COMPLETE - VERIFICATION';
PRINT '====================================================';
PRINT '';

-- Verify SLA Configurations
PRINT 'SLA Priority Configurations:';
SELECT Priority, RespondMinutes, AttendMinutes, ResolveMinutes, IsActive 
FROM SLAPriorityConfig 
ORDER BY Priority;

PRINT '';
PRINT 'WorkOrders SLA Columns:';
SELECT 
    COLUMN_NAME, 
    DATA_TYPE, 
    IS_NULLABLE
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_SCHEMA = 'dbo'
    AND TABLE_NAME = 'WorkOrders' 
    AND COLUMN_NAME IN (
        'ReportedTime', 'CreatedTime', 'AssignedTime',
        'RespondDueTime', 'AttendDueTime', 'ResolveDueTime',
        'RespondActualTime', 'AttendActualTime', 'ResolveActualTime',
        'RespondStatus', 'AttendStatus', 'ResolveStatus'
    )
ORDER BY COLUMN_NAME;

PRINT '';
PRINT '====================================================';
PRINT 'SLA ENGINE MIGRATION COMPLETED SUCCESSFULLY!';
PRINT '====================================================';
PRINT '';
PRINT 'Next Steps:';
PRINT '1. Restart your application';
PRINT '2. Review SLA_TESTING_QUICK_GUIDE.md';
PRINT '3. Test with P1 priority work order';
PRINT '====================================================';
GO

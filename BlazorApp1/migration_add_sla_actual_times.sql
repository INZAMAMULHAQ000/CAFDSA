-- Migration: Add SLA Actual Timestamp Fields to WorkOrders
-- Purpose: Track actual event times for SLA monitoring (Attend, Respond, Resolve)
-- Date: 2026-04-08
-- Reference: Error-prior.md - LoC SLA Fix

-- STEP 2: Add nullable DateTime fields for SLA actual timestamps
-- These fields are event-driven and should only be set ONCE per event

-- Check if columns exist before adding them
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.WorkOrders') AND name = 'AttendActualTime')
BEGIN
    ALTER TABLE dbo.WorkOrders
    ADD AttendActualTime DATETIME2 NULL;
    PRINT 'Added AttendActualTime column';
END
ELSE
BEGIN
    PRINT 'AttendActualTime column already exists';
END

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.WorkOrders') AND name = 'RespondActualTime')
BEGIN
    ALTER TABLE dbo.WorkOrders
    ADD RespondActualTime DATETIME2 NULL;
    PRINT 'Added RespondActualTime column';
END
ELSE
BEGIN
    PRINT 'RespondActualTime column already exists';
END

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.WorkOrders') AND name = 'ResolveActualTime')
BEGIN
    ALTER TABLE dbo.WorkOrders
    ADD ResolveActualTime DATETIME2 NULL;
    PRINT 'Added ResolveActualTime column';
END
ELSE
BEGIN
    PRINT 'ResolveActualTime column already exists';
END

-- Add indexes for performance on SLA queries
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_WorkOrders_AttendActualTime' AND object_id = OBJECT_ID('dbo.WorkOrders'))
BEGIN
    CREATE INDEX IX_WorkOrders_AttendActualTime ON dbo.WorkOrders(AttendActualTime);
    PRINT 'Created index on AttendActualTime';
END

PRINT 'Migration completed successfully';
GO

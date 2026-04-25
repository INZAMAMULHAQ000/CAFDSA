-- ============================================================
-- V7 — Variation WO: Security, Audit Log, Soft Delete
-- Run this against CafmDb if using direct SQL instead of EF migrations
-- ============================================================
USE [CafmDb];
GO
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO

-- ── STEP 1: Soft Delete columns on WorkOrders ──────────────
IF NOT EXISTS (
    SELECT * FROM sys.columns 
    WHERE object_id = OBJECT_ID(N'[dbo].[WorkOrders]') AND name = 'IsDeleted'
)
BEGIN
    ALTER TABLE dbo.WorkOrders
    ADD IsDeleted BIT NOT NULL DEFAULT 0;
END
GO

IF NOT EXISTS (
    SELECT * FROM sys.columns 
    WHERE object_id = OBJECT_ID(N'[dbo].[WorkOrders]') AND name = 'DeletedAt'
)
BEGIN
    ALTER TABLE dbo.WorkOrders
    ADD DeletedAt DATETIME2 NULL;
END
GO

IF NOT EXISTS (
    SELECT * FROM sys.columns 
    WHERE object_id = OBJECT_ID(N'[dbo].[WorkOrders]') AND name = 'DeletedByUserId'
)
BEGIN
    ALTER TABLE dbo.WorkOrders
    ADD DeletedByUserId INT NULL;
END
GO

-- FK: DeletedByUserId → user_accounts
IF NOT EXISTS (
    SELECT * FROM sys.foreign_keys 
    WHERE object_id = OBJECT_ID(N'[dbo].[FK_WorkOrders_user_accounts_DeletedByUserId]')
)
BEGIN
    ALTER TABLE dbo.WorkOrders
    ADD CONSTRAINT FK_WorkOrders_user_accounts_DeletedByUserId
    FOREIGN KEY (DeletedByUserId)
    REFERENCES dbo.user_accounts(UserID)
    ON DELETE NO ACTION;
END
GO

-- Index on DeletedByUserId
IF NOT EXISTS (
    SELECT * FROM sys.indexes 
    WHERE name = 'IX_WorkOrders_DeletedByUserId' 
    AND object_id = OBJECT_ID('dbo.WorkOrders')
)
BEGIN
    CREATE INDEX IX_WorkOrders_DeletedByUserId
    ON dbo.WorkOrders(DeletedByUserId);
END
GO

-- ── STEP 2: Variation Audit Log table ──────────────────────
IF NOT EXISTS (
    SELECT * FROM sys.tables WHERE name = 'variation_audit_logs'
)
BEGIN
    CREATE TABLE dbo.variation_audit_logs (
        Id                    INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        VariationWorkOrderId  INT NOT NULL,
        Action                NVARCHAR(100) NOT NULL,
        UserId                INT NULL,
        UserName              NVARCHAR(200) NOT NULL DEFAULT '',
        Timestamp             DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        FieldName             NVARCHAR(100) NULL,
        OldValue              NVARCHAR(MAX) NULL,
        NewValue              NVARCHAR(MAX) NULL,
        Notes                 NVARCHAR(MAX) NULL,

        CONSTRAINT FK_variation_audit_logs_WorkOrders
            FOREIGN KEY (VariationWorkOrderId)
            REFERENCES dbo.WorkOrders(Id)
            ON DELETE CASCADE,

        CONSTRAINT FK_variation_audit_logs_user_accounts
            FOREIGN KEY (UserId)
            REFERENCES dbo.user_accounts(UserID)
            ON DELETE SET NULL
    );

    CREATE INDEX IX_variation_audit_logs_VariationWorkOrderId
        ON dbo.variation_audit_logs(VariationWorkOrderId);

    CREATE INDEX IX_variation_audit_logs_Timestamp
        ON dbo.variation_audit_logs(Timestamp);

    CREATE INDEX IX_variation_audit_logs_UserId
        ON dbo.variation_audit_logs(UserId);

    PRINT 'variation_audit_logs table created.';
END
ELSE
BEGIN
    PRINT 'variation_audit_logs table already exists — skipped.';
END
GO

PRINT 'V7 schema applied successfully.';
GO

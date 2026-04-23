-- ====================================================
-- SLA PRIORITY CONFIGURATION TABLE
-- ====================================================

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

-- ====================================================
-- SEED DATA: P1-P4 SLA CONFIGURATIONS
-- ====================================================

INSERT INTO SLAPriorityConfig (Priority, RespondMinutes, AttendMinutes, ResolveMinutes, IsActive)
VALUES 
    ('P1', 5, 10, 60, 1),      -- P1: 5min respond, 10min attend, 60min resolve
    ('P2', 30, 60, 180, 1),    -- P2: 30min respond, 1hr attend, 3hr resolve
    ('P3', 180, 360, 1440, 1), -- P3: 3hr respond, 6hr attend, 24hr resolve
    ('P4', 1440, 2880, NULL, 1); -- P4: 24hr respond, 48hr attend, no resolve SLA

-- ====================================================
-- INDEX FOR PERFORMANCE
-- ====================================================

CREATE INDEX IX_SLAPriorityConfig_Priority ON SLAPriorityConfig(Priority) WHERE IsActive = 1;

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'task_event_matrices')
BEGIN
    CREATE TABLE dbo.task_event_matrices (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Name NVARCHAR(100) NOT NULL
    );
    INSERT INTO dbo.task_event_matrices (Name) VALUES ('Standard Matrix'), ('Strict Matrix');
END

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'contract_gateway_options')
BEGIN
    CREATE TABLE dbo.contract_gateway_options (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Name NVARCHAR(100) NOT NULL
    );
    INSERT INTO dbo.contract_gateway_options (Name) VALUES ('Yes'), ('No');
END

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'contract_cost_calc_types')
BEGIN
    CREATE TABLE dbo.contract_cost_calc_types (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Name NVARCHAR(100) NOT NULL
    );
    INSERT INTO dbo.contract_cost_calc_types (Name) VALUES ('Distribute from Task Estimates'), ('Fixed Cost'), ('Time and Materials');
END

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'contract_auto_despatch_options')
BEGIN
    CREATE TABLE dbo.contract_auto_despatch_options (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Name NVARCHAR(100) NOT NULL
    );
    INSERT INTO dbo.contract_auto_despatch_options (Name) VALUES ('Despatch Manually Only'), ('Auto Despatch');
END

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'week_days')
BEGIN
    CREATE TABLE dbo.week_days (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Name NVARCHAR(20) NOT NULL
    );
    INSERT INTO dbo.week_days (Name) VALUES ('Monday'), ('Tuesday'), ('Wednesday'), ('Thursday'), ('Friday'), ('Saturday'), ('Sunday');
END

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'months_of_year')
BEGIN
    CREATE TABLE dbo.months_of_year (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Name NVARCHAR(20) NOT NULL
    );
    INSERT INTO dbo.months_of_year (Name) VALUES ('January'), ('February'), ('March'), ('April'), ('May'), ('June'), ('July'), ('August'), ('September'), ('October'), ('November'), ('December');
END

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'ppm_issue_templates')
BEGIN
    CREATE TABLE dbo.ppm_issue_templates (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Name NVARCHAR(100) NOT NULL
    );
    INSERT INTO dbo.ppm_issue_templates (Name) VALUES ('Standard Template'), ('Safety Check Template');
END

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'contract_options')
BEGIN
    CREATE TABLE dbo.contract_options (
        ContractOptionId INT IDENTITY(1,1) PRIMARY KEY,
        ContractId INT NOT NULL,
        UseTimeRecordsForMarkedAsCompleteDate BIT NOT NULL DEFAULT 0,
        MakeTimesheetReferenceCompulsory BIT NOT NULL DEFAULT 0,
        TaskEventMatrixId INT,
        EnableRequestedStatusForNewBreakdownTasks BIT NOT NULL DEFAULT 0,
        DefaultLevelOfCompletionId INT,
        AutoSendTasksToGatewayId INT,
        DefaultCostCalculationTypeId INT,
        EnableAppointments BIT NOT NULL DEFAULT 0,
        AutoDespatchAppointmentsId INT,
        FirstDayOfWeekId INT,
        FirstMonthOfYearId INT,
        BuildDormantPpmsYearsInAdvance INT NOT NULL DEFAULT 0,
        PromptBeforeReschedulingShiftablePpms BIT NOT NULL DEFAULT 0,
        PpmIssueTemplateId INT,
        CONSTRAINT FK_ContractOptions_Contracts FOREIGN KEY (ContractId) REFERENCES dbo.contracts(ContractId) ON DELETE CASCADE,
        CONSTRAINT FK_ContractOptions_TaskEventMatrix FOREIGN KEY (TaskEventMatrixId) REFERENCES dbo.task_event_matrices(Id),
        CONSTRAINT FK_ContractOptions_DefaultLoC FOREIGN KEY (DefaultLevelOfCompletionId) REFERENCES dbo.LevelOfCompletions(Id),
        CONSTRAINT FK_ContractOptions_GatewayOptions FOREIGN KEY (AutoSendTasksToGatewayId) REFERENCES dbo.contract_gateway_options(Id),
        CONSTRAINT FK_ContractOptions_CostCalcTypes FOREIGN KEY (DefaultCostCalculationTypeId) REFERENCES dbo.contract_cost_calc_types(Id),
        CONSTRAINT FK_ContractOptions_AutoDespatch FOREIGN KEY (AutoDespatchAppointmentsId) REFERENCES dbo.contract_auto_despatch_options(Id),
        CONSTRAINT FK_ContractOptions_WeekDays FOREIGN KEY (FirstDayOfWeekId) REFERENCES dbo.week_days(Id),
        CONSTRAINT FK_ContractOptions_Months FOREIGN KEY (FirstMonthOfYearId) REFERENCES dbo.months_of_year(Id),
        CONSTRAINT FK_ContractOptions_PpmTemplates FOREIGN KEY (PpmIssueTemplateId) REFERENCES dbo.ppm_issue_templates(Id)
    );
END

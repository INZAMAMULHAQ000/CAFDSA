IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'auto_create_task_po_options')
BEGIN
    CREATE TABLE dbo.auto_create_task_po_options (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Name NVARCHAR(100) NOT NULL
    );
    INSERT INTO dbo.auto_create_task_po_options (Name) VALUES ('Not Enabled'), ('Enabled (Manual)'), ('Enabled (Automatic)');
END

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'sor_approval_sources')
BEGIN
    CREATE TABLE dbo.sor_approval_sources (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Name NVARCHAR(100) NOT NULL
    );
    INSERT INTO dbo.sor_approval_sources (Name) VALUES ('All Sources'), ('Internal Only'), ('External Only'), ('Selected Source Only');
END

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'contract_purchasing')
BEGIN
    CREATE TABLE dbo.contract_purchasing (
        ContractPurchasingId INT IDENTITY(1,1) PRIMARY KEY,
        ContractId INT NOT NULL,
        EnableStandardPurchaseOrdersForTasks BIT NOT NULL DEFAULT 0,
        AllowMultiTaskPurchaseOrders BIT NOT NULL DEFAULT 0,
        AllowAdvancedHelpdeskPOCreation BIT NOT NULL DEFAULT 0,
        EnableTaskWorkOrderPOFromEstimates BIT NOT NULL DEFAULT 0,
        CreatePOLinesFromTaskActions BIT NOT NULL DEFAULT 0,
        AutoReceiptCompletedTaskPOs BIT NOT NULL DEFAULT 0,
        AutoCreateTaskWorkOrderPOsId INT,
        RequireApprovalForNewSORs BIT NOT NULL DEFAULT 0,
        SORApprovalSourceId INT,
        SORApprovalThreshold DECIMAL(18,2) NOT NULL DEFAULT 0.00,
        CreatedDate DATETIME2 NOT NULL DEFAULT GETDATE(),
        ModifiedDate DATETIME2,
        CONSTRAINT FK_ContractPurchasing_Contracts FOREIGN KEY (ContractId) REFERENCES dbo.contracts(ContractId) ON DELETE CASCADE,
        CONSTRAINT FK_ContractPurchasing_AutoCreateCPO FOREIGN KEY (AutoCreateTaskWorkOrderPOsId) REFERENCES dbo.auto_create_task_po_options(Id),
        CONSTRAINT FK_ContractPurchasing_SORSource FOREIGN KEY (SORApprovalSourceId) REFERENCES dbo.sor_approval_sources(Id),
        CONSTRAINT UQ_ContractPurchasing_ContractId UNIQUE (ContractId)
    );
END

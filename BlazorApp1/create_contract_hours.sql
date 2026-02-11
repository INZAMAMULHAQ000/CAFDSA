
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'contract_contract_hours' AND schema_id = SCHEMA_ID('dbo'))
BEGIN
    CREATE TABLE dbo.contract_contract_hours (
        ContractContractHoursId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        ContractId INT NOT NULL,
        UseAvailabilityTimes BIT NOT NULL DEFAULT 0,
        
        MondayFrom TIME NULL,
        MondayTo TIME NULL,
        
        TuesdayFrom TIME NULL,
        TuesdayTo TIME NULL,
        
        WednesdayFrom TIME NULL,
        WednesdayTo TIME NULL,
        
        ThursdayFrom TIME NULL,
        ThursdayTo TIME NULL,
        
        FridayFrom TIME NULL,
        FridayTo TIME NULL,
        
        SaturdayFrom TIME NULL,
        SaturdayTo TIME NULL,
        
        SundayFrom TIME NULL,
        SundayTo TIME NULL,
        
        Comments NVARCHAR(4000) NULL,
        
        CreatedDate DATETIME2 NOT NULL DEFAULT GETDATE(),
        ModifiedDate DATETIME2 NULL,
        
        CONSTRAINT FK_contract_contract_hours_contracts FOREIGN KEY (ContractId) REFERENCES dbo.contracts(ContractId),
        CONSTRAINT UQ_contract_contract_hours_ContractId UNIQUE (ContractId)
    );
END
GO

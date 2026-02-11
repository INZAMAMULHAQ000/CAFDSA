USE [Cafm_Db_Dev]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'service_payment_types' AND schema_id = SCHEMA_ID('dbo'))
BEGIN
    CREATE TABLE [dbo].[service_payment_types](
        [Id] [int] IDENTITY(1,1) NOT NULL,
        [Name] [nvarchar](150) NOT NULL,
        [Description] [nvarchar](500) NULL,
        [IsActive] [bit] NOT NULL DEFAULT 1,
        CONSTRAINT [PK_service_payment_types] PRIMARY KEY CLUSTERED ([Id] ASC)
    );
    
    INSERT INTO [dbo].[service_payment_types] ([Name], [Description]) VALUES 
    ('Fixed Fee', 'Fixed Fee Payment'),
    ('Performance Based', 'Performance Based Payment'),
    ('Cost Plus', 'Cost Plus Payment'),
    ('Milestone Based', 'Milestone Based Payment');
    
    PRINT 'Created and populated table service_payment_types';
END
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'contract_payment_mechanism' AND schema_id = SCHEMA_ID('dbo'))
BEGIN
    CREATE TABLE [dbo].[contract_payment_mechanism](
        [Id] [int] IDENTITY(1,1) NOT NULL,
        [ContractId] [int] NOT NULL,
        [ServicePaymentId] [int] NULL,
        [Percentage] [decimal](18, 2) NOT NULL DEFAULT 0.00,
        [GeneratePerCalendarSession] [bit] NOT NULL DEFAULT 0,
        [GenerateFailedPeriods] [bit] NOT NULL DEFAULT 0,
        [Response] [bit] NOT NULL DEFAULT 0,
        [Attend] [bit] NOT NULL DEFAULT 0,
        [Contain] [bit] NOT NULL DEFAULT 0,
        [Fix] [bit] NOT NULL DEFAULT 0,
        [UserDefined] [bit] NOT NULL DEFAULT 0,
        [CalendarSessionResponseTime] [nvarchar](200) NULL,
        [CreatedDate] [datetime2](7) NOT NULL DEFAULT GETUTCDATE(),
        [ModifiedDate] [datetime2](7) NULL,
        CONSTRAINT [PK_contract_payment_mechanism] PRIMARY KEY CLUSTERED ([Id] ASC),
        CONSTRAINT [FK_contract_payment_mechanism_contracts] FOREIGN KEY ([ContractId]) REFERENCES [dbo].[contracts] ([ContractId]) ON DELETE CASCADE,
        CONSTRAINT [FK_contract_payment_mechanism_service_payment_types] FOREIGN KEY ([ServicePaymentId]) REFERENCES [dbo].[service_payment_types] ([Id]),
        CONSTRAINT [UQ_contract_payment_mechanism_ContractId] UNIQUE NONCLUSTERED ([ContractId] ASC)
    );
    
    PRINT 'Created table contract_payment_mechanism';
END
GO

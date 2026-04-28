-- ====================================================
-- STEP 5: CREATE TABLE EmployeeDetails
-- ====================================================

CREATE TABLE EmployeeDetails (
    EmployeeId INT PRIMARY KEY IDENTITY(1,1),
    PersonId INT NOT NULL UNIQUE,
    EmployeeCode VARCHAR(20) UNIQUE NOT NULL,
    EmployeeRoleId INT NOT NULL,
    TradeId INT NULL,
    JoinDate DATE,
    
    CONSTRAINT FK_EmployeeDetails_People FOREIGN KEY (PersonId) 
        REFERENCES People(PersonId) ON DELETE CASCADE,
    
    CONSTRAINT FK_EmployeeDetails_EmployeeRoles FOREIGN KEY (EmployeeRoleId) 
        REFERENCES EmployeeRoles(EmployeeRoleId),
    
    CONSTRAINT FK_EmployeeDetails_Trades FOREIGN KEY (TradeId) 
        REFERENCES Trades(TradeId)
);

CREATE INDEX IX_EmployeeDetails_PersonId ON EmployeeDetails(PersonId);
CREATE INDEX IX_EmployeeDetails_EmployeeCode ON EmployeeDetails(EmployeeCode);
CREATE INDEX IX_EmployeeDetails_EmployeeRoleId ON EmployeeDetails(EmployeeRoleId);
CREATE INDEX IX_EmployeeDetails_TradeId ON EmployeeDetails(TradeId);

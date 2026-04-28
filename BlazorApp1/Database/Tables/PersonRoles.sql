-- ====================================================
-- STEP 2: CREATE TABLE PersonRoles
-- ====================================================

CREATE TABLE PersonRoles (
    PersonRoleId INT PRIMARY KEY IDENTITY(1,1),
    PersonId INT NOT NULL,
    RoleType VARCHAR(20) NOT NULL,
    
    CONSTRAINT FK_PersonRoles_People FOREIGN KEY (PersonId) 
        REFERENCES People(PersonId) ON DELETE CASCADE,
    
    CONSTRAINT UQ_PersonRoles_PersonId_RoleType UNIQUE(PersonId, RoleType),
    
    CONSTRAINT CK_PersonRoles_RoleType 
        CHECK (RoleType IN ('Customer', 'Employee', 'Vendor'))
);

CREATE INDEX IX_PersonRoles_PersonId ON PersonRoles(PersonId);
CREATE INDEX IX_PersonRoles_RoleType ON PersonRoles(RoleType);

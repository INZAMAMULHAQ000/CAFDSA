-- ====================================================
-- STEP 3: CREATE TABLE EmployeeRoles (MASTER)
-- ====================================================

CREATE TABLE EmployeeRoles (
    EmployeeRoleId INT PRIMARY KEY IDENTITY(1,1),
    Name VARCHAR(50) NOT NULL UNIQUE
);

CREATE INDEX IX_EmployeeRoles_Name ON EmployeeRoles(Name);

-- ====================================================
-- STEP 8: CREATE TABLE UserAccounts
-- ====================================================

CREATE TABLE UserAccounts (
    UserId INT PRIMARY KEY IDENTITY(1,1),
    PersonId INT NOT NULL UNIQUE,
    Username VARCHAR(100) UNIQUE NOT NULL,
    PasswordHash VARCHAR(500) NOT NULL,
    IsActive BIT DEFAULT 1,
    MustChangePassword BIT DEFAULT 1,
    LastLoginAt DATETIME NULL,
    
    CONSTRAINT FK_UserAccounts_People FOREIGN KEY (PersonId) 
        REFERENCES People(PersonId) ON DELETE CASCADE
);

CREATE INDEX IX_UserAccounts_PersonId ON UserAccounts(PersonId);
CREATE INDEX IX_UserAccounts_Username ON UserAccounts(Username);
CREATE INDEX IX_UserAccounts_IsActive ON UserAccounts(IsActive);

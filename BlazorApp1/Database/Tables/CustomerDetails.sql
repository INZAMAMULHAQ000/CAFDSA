-- ====================================================
-- STEP 6: CREATE TABLE CustomerDetails
-- ====================================================

CREATE TABLE CustomerDetails (
    CustomerId INT PRIMARY KEY IDENTITY(1,1),
    PersonId INT NOT NULL UNIQUE,
    CustomerCode VARCHAR(20) UNIQUE NOT NULL,
    CompanyName VARCHAR(150),
    BillingAddress VARCHAR(250),
    
    CONSTRAINT FK_CustomerDetails_People FOREIGN KEY (PersonId) 
        REFERENCES People(PersonId) ON DELETE CASCADE
);

CREATE INDEX IX_CustomerDetails_PersonId ON CustomerDetails(PersonId);
CREATE INDEX IX_CustomerDetails_CustomerCode ON CustomerDetails(CustomerCode);

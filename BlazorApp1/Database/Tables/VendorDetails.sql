-- ====================================================
-- STEP 7: CREATE TABLE VendorDetails
-- ====================================================

CREATE TABLE VendorDetails (
    VendorId INT PRIMARY KEY IDENTITY(1,1),
    PersonId INT NOT NULL UNIQUE,
    VendorCode VARCHAR(20) UNIQUE NOT NULL,
    CompanyName VARCHAR(150),
    TradeLicenseNo VARCHAR(100),
    ServiceCategory VARCHAR(100),
    
    CONSTRAINT FK_VendorDetails_People FOREIGN KEY (PersonId) 
        REFERENCES People(PersonId) ON DELETE CASCADE
);

CREATE INDEX IX_VendorDetails_PersonId ON VendorDetails(PersonId);
CREATE INDEX IX_VendorDetails_VendorCode ON VendorDetails(VendorCode);

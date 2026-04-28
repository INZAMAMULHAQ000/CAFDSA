OBJECTIVE:
Design and implement a scalable People Master system with role separation and login capability.

====================================================
STEP 1 — CREATE TABLE: People
====================================================

Columns:

- PersonId (INT, PK, Identity)
- PersonCode (VARCHAR(20), UNIQUE)  -- e.g., PPL0001
- Name (VARCHAR(150), NOT NULL)
- Email (VARCHAR(150))
- Phone (VARCHAR(20))
- Emirate (VARCHAR(50))
- Address (VARCHAR(250))
- Status (BIT, DEFAULT 1)
- CreatedAt (DATETIME, DEFAULT GETDATE())

====================================================
STEP 2 — CREATE TABLE: PersonRoles
====================================================

Columns:

- PersonRoleId (INT, PK, Identity)
- PersonId (FK → People.PersonId, ON DELETE CASCADE)
- RoleType (VARCHAR(20))  
    -- Allowed values: 'Customer', 'Employee', 'Vendor'

CONSTRAINT:

- UNIQUE(PersonId, RoleType)

====================================================
STEP 3 — CREATE TABLE: EmployeeRoles (MASTER)
====================================================

- EmployeeRoleId (INT, PK)
- Name (VARCHAR(50))  
  -- Admin, Technician, Manager

====================================================
STEP 4 — CREATE TABLE: Trades (MASTER)
====================================================

- TradeId (INT, PK)
- Name (VARCHAR(50))  
  -- Plumber, Electrician, HVAC

====================================================
STEP 5 — CREATE TABLE: EmployeeDetails
====================================================

- EmployeeId (INT, PK, Identity)
- PersonId (FK → People, UNIQUE)
- EmployeeCode (VARCHAR(20), UNIQUE)
- EmployeeRoleId (FK → EmployeeRoles)
- TradeId (FK → Trades)
- JoinDate (DATE)

====================================================
STEP 6 — CREATE TABLE: CustomerDetails
====================================================

- CustomerId (INT, PK, Identity)
- PersonId (FK → People, UNIQUE)
- CustomerCode (VARCHAR(20), UNIQUE)
- CompanyName (VARCHAR(150))
- BillingAddress (VARCHAR(250))

====================================================
STEP 7 — CREATE TABLE: VendorDetails
====================================================

- VendorId (INT, PK, Identity)
- PersonId (FK → People, UNIQUE)
- VendorCode (VARCHAR(20), UNIQUE)
- CompanyName (VARCHAR(150))
- TradeLicenseNo (VARCHAR(100))
- ServiceCategory (VARCHAR(100))

====================================================
STEP 8 — CREATE TABLE: UserAccounts
====================================================

- UserId (INT, PK, Identity)
- PersonId (FK → People, UNIQUE)
- Username (VARCHAR(100), UNIQUE)
- PasswordHash (VARCHAR(500))
- IsActive (BIT, DEFAULT 1)
- MustChangePassword (BIT, DEFAULT 1)
- LastLoginAt (DATETIME NULL)

====================================================
STEP 9 — SEED MASTER DATA
====================================================

Insert into EmployeeRoles:

- Admin
- Technician
- Manager

Insert into Trades:

- Plumber
- Electrician
- HVAC

====================================================
STEP 10 — ENTITY MODELS (C#)
====================================================

Create models:

- Person.cs
- PersonRole.cs
- EmployeeDetails.cs
- CustomerDetails.cs
- VendorDetails.cs
- UserAccount.cs
- EmployeeRole.cs
- Trade.cs

Use proper navigation properties:

Person:
- ICollection<PersonRole>
- EmployeeDetails
- CustomerDetails
- VendorDetails
- UserAccount

====================================================
RULES
====================================================

✔ One Person → Multiple Roles allowed  
✔ One Person → One EmployeeDetails (if Employee)  
✔ One Person → One Login (UserAccount)  
✔ Cascade delete from People  

====================================================
EXPECTED RESULT
====================================================

- Central People table created
- Role-based extension tables ready
- Login system structure ready
- Fully normalized & scalable design
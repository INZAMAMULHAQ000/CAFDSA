OBJECTIVE:
Build API to create a Person with:
- Multiple Roles
- Role-specific details (Employee/Customer/Vendor)
- Optional Login (UserAccount)

ALL in ONE transaction-safe flow.

====================================================
STEP 1 — CREATE REQUEST DTO
====================================================

Create:

CreatePersonDto

Fields:

// Common
- Name
- Email
- Phone
- Emirate
- Address

// Roles
- Roles (List<string>)
  Allowed:
  "Customer", "Employee", "Vendor"

// Employee (optional)
- EmployeeRoleId
- TradeId
- JoinDate

// Customer (optional)
- CompanyName
- BillingAddress

// Vendor (optional)
- VendorCompanyName
- TradeLicenseNo
- ServiceCategory

// Login (optional)
- EnableLogin (bool)
- Username
- Password

====================================================
STEP 2 — CREATE RESPONSE DTO
====================================================

PersonResponseDto:

- PersonId
- PersonCode
- Name
- Roles (List<string>)
- HasLogin (bool)

====================================================
STEP 3 — CREATE SERVICE
====================================================

Service Name:

PeopleService

Method:

Task<PersonResponseDto> CreatePersonAsync(CreatePersonDto dto)

====================================================
STEP 4 — IMPLEMENT TRANSACTION
====================================================

Wrap entire logic in:

BEGIN TRANSACTION

If ANY failure:
→ ROLLBACK

====================================================
STEP 5 — CREATE PERSON
====================================================

- Generate PersonCode (PPL0001 format)
- Insert into People table

====================================================
STEP 6 — INSERT ROLES
====================================================

For each dto.Roles:

Insert into PersonRoles:

- PersonId
- RoleType

====================================================
STEP 7 — INSERT ROLE-SPECIFIC DATA
====================================================

IF Roles contains "Employee":

- Insert into EmployeeDetails:
  - PersonId
  - EmployeeCode (EMP001 format)
  - EmployeeRoleId
  - TradeId
  - JoinDate

----------------------------------------

IF Roles contains "Customer":

- Insert into CustomerDetails:
  - PersonId
  - CustomerCode (CUST001 format)
  - CompanyName
  - BillingAddress

----------------------------------------

IF Roles contains "Vendor":

- Insert into VendorDetails:
  - PersonId
  - VendorCode (VEND001 format)
  - CompanyName (from VendorCompanyName)
  - TradeLicenseNo
  - ServiceCategory

====================================================
STEP 8 — CREATE LOGIN (OPTIONAL)
====================================================

IF dto.EnableLogin == true:

VALIDATE:
- Username NOT null
- Password NOT null

HASH PASSWORD:
- Use BCrypt or similar

Insert into UserAccounts:

- PersonId
- Username
- PasswordHash
- IsActive = true

====================================================
STEP 9 — COMMIT TRANSACTION
====================================================

If all success:
→ COMMIT

====================================================
STEP 10 — RETURN RESPONSE
====================================================

Return:

- PersonId
- PersonCode
- Name
- Roles
- HasLogin = dto.EnableLogin

====================================================
STEP 11 — CREATE CONTROLLER
====================================================

Endpoint:

POST /api/people

Call:

PeopleService.CreatePersonAsync(dto)

====================================================
STEP 12 — VALIDATIONS
====================================================

- At least ONE role required
- If Employee role:
    EmployeeRoleId required
- If EnableLogin:
    Username + Password required
- Prevent duplicate Username
- Prevent duplicate Email (optional but recommended)

====================================================
STEP 13 — ERROR HANDLING
====================================================

Return proper messages:

- "Username already exists"
- "Invalid role selection"
- "Employee role data missing"

====================================================
EXPECTED RESULT
====================================================

✔ Single API creates full person  
✔ Supports multi-role  
✔ Supports login creation  
✔ Fully transactional  
✔ Clean separation of logic  

====================================================
DO NOT
====================================================

❌ Do NOT create partial records  
❌ Do NOT skip transaction  
❌ Do NOT store plain passwords  
❌ Do NOT allow empty roles  
❌ Do NOT generate unnecessary md files and waste credits
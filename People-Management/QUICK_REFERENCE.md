# People Management System - Quick Reference

## 🚀 Apply to Database

```bash
# Windows Batch
cd BlazorApp1
APPLY_PEOPLE_MANAGEMENT.bat

# PowerShell
cd BlazorApp1
.\Apply-PeopleManagement.ps1
```

## 📊 Table Structure

```
People (Central)
  ├─→ PersonRoles (Many) → RoleType: Customer/Employee/Vendor
  ├─→ EmployeeDetails (1:1) → EmployeeRole, Trade
  ├─→ CustomerDetails (1:1)
  ├─→ VendorDetails (1:1)
  └─→ UserAccounts (1:1) → Login credentials
```

## 🔑 Master Data

**EmployeeRoles:**
- Admin
- Technician
- Manager

**Trades:**
- Plumber
- Electrician
- HVAC

## 💻 Code Examples

### Create Person with Employee Role
```csharp
var person = new Person
{
    PersonCode = "PPL0001",
    Name = "Ahmed Hassan",
    Email = "ahmed@example.com",
    Status = true
};
context.People.Add(person);
await context.SaveChangesAsync();

// Add Employee role
context.PersonRoles.Add(new PersonRole 
{ 
    PersonId = person.PersonId, 
    RoleType = "Employee" 
});

// Add Employee details
context.EmployeeDetails.Add(new EmployeeDetails
{
    PersonId = person.PersonId,
    EmployeeCode = "EMP0001",
    EmployeeRoleId = 2, // Technician
    TradeId = 1 // Plumber
});

await context.SaveChangesAsync();
```

### Create User Account
```csharp
var userAccount = new UserAccount
{
    PersonId = person.PersonId,
    Username = "ahmed.hassan",
    PasswordHash = BCrypt.Net.BCrypt.HashPassword("password"),
    IsActive = true,
    MustChangePassword = true
};
context.UserAccounts.Add(userAccount);
await context.SaveChangesAsync();
```

### Query Person with All Details
```csharp
var person = await context.People
    .Include(p => p.PersonRoles)
    .Include(p => p.EmployeeDetails)
        .ThenInclude(ed => ed.EmployeeRole)
    .Include(p => p.EmployeeDetails)
        .ThenInclude(ed => ed.Trade)
    .Include(p => p.CustomerDetails)
    .Include(p => p.VendorDetails)
    .Include(p => p.UserAccount)
    .FirstOrDefaultAsync(p => p.PersonCode == "PPL0001");
```

### Check Person Roles
```csharp
bool isEmployee = person.PersonRoles.Any(r => r.RoleType == "Employee");
bool isCustomer = person.PersonRoles.Any(r => r.RoleType == "Customer");
bool isVendor = person.PersonRoles.Any(r => r.RoleType == "Vendor");
bool hasLogin = person.UserAccount != null;
```

## 📁 File Locations

**Database Scripts:**
- `BlazorApp1/Database/Apply_PeopleManagement_Complete.sql`
- `BlazorApp1/Database/Tables/*.sql`

**Entity Models:**
- `BlazorApp1/Models/Person.cs`
- `BlazorApp1/Models/PersonRole.cs`
- `BlazorApp1/Models/EmployeeDetails.cs`
- `BlazorApp1/Models/CustomerDetails.cs`
- `BlazorApp1/Models/VendorDetails.cs`
- `BlazorApp1/Models/UserAccount.cs`
- `BlazorApp1/Models/EmployeeRole.cs`
- `BlazorApp1/Models/Trade.cs`

**DbContext:**
- `BlazorApp1/Data/CafmDbContext.cs`

## ✅ Verification

After applying the database script, verify:

```sql
-- Check table counts
SELECT 'People' AS TableName, COUNT(*) AS RecordCount FROM People
UNION ALL SELECT 'PersonRoles', COUNT(*) FROM PersonRoles
UNION ALL SELECT 'EmployeeRoles', COUNT(*) FROM EmployeeRoles
UNION ALL SELECT 'Trades', COUNT(*) FROM Trades
UNION ALL SELECT 'EmployeeDetails', COUNT(*) FROM EmployeeDetails
UNION ALL SELECT 'CustomerDetails', COUNT(*) FROM CustomerDetails
UNION ALL SELECT 'VendorDetails', COUNT(*) FROM VendorDetails
UNION ALL SELECT 'UserAccounts', COUNT(*) FROM UserAccounts;

-- Check master data
SELECT * FROM EmployeeRoles;
SELECT * FROM Trades;
```

## 🎯 Next Steps

1. Apply database changes
2. Create service layer classes
3. Implement UI pages
4. Add authentication logic
5. Test with sample data

## 📚 Full Documentation

See [IMPLEMENTATION_COMPLETE.md](./IMPLEMENTATION_COMPLETE.md) for complete details.

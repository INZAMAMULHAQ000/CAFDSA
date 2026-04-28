# People Management System

A scalable People Master system with role separation and login capability for the CAFSD application.

## 📋 Quick Start

### 1. Apply Database Changes

**Option A: Using Batch File (Windows)**
```bash
cd BlazorApp1
APPLY_PEOPLE_MANAGEMENT.bat
```

**Option B: Using PowerShell**
```powershell
cd BlazorApp1
.\Apply-PeopleManagement.ps1
```

**Option C: Manual SQL Execution**
```sql
-- Open in SQL Server Management Studio or Azure Data Studio
-- File: BlazorApp1/Database/Apply_PeopleManagement_Complete.sql
-- Execute against your CAFSD database
```

### 2. Review Implementation

See [IMPLEMENTATION_COMPLETE.md](./IMPLEMENTATION_COMPLETE.md) for:
- Complete database schema
- Entity model details
- Usage examples
- Next steps

## 📁 Project Structure

```
People-Management/
├── Prompt-1.md                    # Original requirements
├── README.md                      # This file
└── IMPLEMENTATION_COMPLETE.md     # Complete documentation

BlazorApp1/
├── Database/
│   ├── Tables/
│   │   ├── People.sql
│   │   ├── PersonRoles.sql
│   │   ├── EmployeeRoles.sql
│   │   ├── Trades.sql
│   │   ├── EmployeeDetails.sql
│   │   ├── CustomerDetails.sql
│   │   ├── VendorDetails.sql
│   │   └── UserAccounts.sql
│   ├── SeedData/
│   │   └── SeedPeopleMasterData.sql
│   └── Apply_PeopleManagement_Complete.sql
├── Models/
│   ├── Person.cs
│   ├── PersonRole.cs
│   ├── EmployeeRole.cs
│   ├── Trade.cs
│   ├── EmployeeDetails.cs
│   ├── CustomerDetails.cs
│   ├── VendorDetails.cs
│   └── UserAccount.cs
├── Data/
│   └── CafmDbContext.cs (updated)
├── APPLY_PEOPLE_MANAGEMENT.bat
└── Apply-PeopleManagement.ps1
```

## 🎯 Key Features

✅ **Central People Table** - Single source of truth for all persons  
✅ **Multi-Role Support** - One person can be Customer, Employee, and/or Vendor  
✅ **Employee Management** - Extended details with roles and trades  
✅ **Customer Management** - Company and billing information  
✅ **Vendor Management** - Trade license and service categories  
✅ **Login System** - UserAccounts with password hashing support  
✅ **Cascade Delete** - Automatic cleanup of related records  
✅ **Fully Normalized** - Proper relationships and constraints  

## 📊 Database Tables

### Core Tables
- **People** - Central person information
- **PersonRoles** - Role assignments (Customer/Employee/Vendor)
- **EmployeeRoles** - Master table (Admin/Technician/Manager)
- **Trades** - Master table (Plumber/Electrician/HVAC)

### Extension Tables
- **EmployeeDetails** - Employee-specific information
- **CustomerDetails** - Customer-specific information
- **VendorDetails** - Vendor-specific information
- **UserAccounts** - Login credentials

## 🔐 Design Rules

1. **One Person → Multiple Roles** - Flexible role assignment
2. **One Person → One EmployeeDetails** - If they are an employee
3. **One Person → One CustomerDetails** - If they are a customer
4. **One Person → One VendorDetails** - If they are a vendor
5. **One Person → One UserAccount** - For login capability
6. **Cascade Delete** - All child records deleted with parent

## 💻 Usage Example

```csharp
// Create a person who is both an employee and has login access
var person = new Person
{
    PersonCode = "PPL0001",
    Name = "Ahmed Hassan",
    Email = "ahmed@example.com",
    Phone = "+971501234567",
    Emirate = "Dubai"
};
context.People.Add(person);
await context.SaveChangesAsync();

// Assign Employee role
context.PersonRoles.Add(new PersonRole 
{ 
    PersonId = person.PersonId, 
    RoleType = "Employee" 
});

// Add employee details
context.EmployeeDetails.Add(new EmployeeDetails
{
    PersonId = person.PersonId,
    EmployeeCode = "EMP0001",
    EmployeeRoleId = 2, // Technician
    TradeId = 1, // Plumber
    JoinDate = DateTime.Now
});

// Create user account
context.UserAccounts.Add(new UserAccount
{
    PersonId = person.PersonId,
    Username = "ahmed.hassan",
    PasswordHash = BCrypt.Net.BCrypt.HashPassword("password"),
    IsActive = true
});

await context.SaveChangesAsync();
```

## 🚀 Next Steps

1. ✅ Database tables created
2. ✅ Entity models created
3. ✅ DbContext updated
4. ⏳ Create service layer (PersonService, EmployeeService, etc.)
5. ⏳ Implement UI pages (People Lookup, Person Detail, etc.)
6. ⏳ Implement authentication (Login page, session management)
7. ⏳ Add role-based authorization

## 📚 Documentation

- [Prompt-1.md](./Prompt-1.md) - Original requirements
- [IMPLEMENTATION_COMPLETE.md](./IMPLEMENTATION_COMPLETE.md) - Full implementation guide

## ✅ Status

**IMPLEMENTATION COMPLETE** - Ready for use!

All database tables, entity models, and configurations have been created and are ready for deployment.

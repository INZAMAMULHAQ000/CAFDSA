# 🚀 People Management API - Quick Start

## 1️⃣ Deploy Database (ONE TIME)

```bash
# Run this batch file
APPLY_PEOPLE_INTEGRATION.bat
```

**What it does:**
- Creates People, PersonRoles, EmployeeDetails, CustomerDetails, VendorDetails tables
- Adds PersonId column to existing user_accounts table
- Seeds EmployeeRoles and Trades master data

---

## 2️⃣ API Endpoint

```
POST /api/people
Content-Type: application/json
```

---

## 3️⃣ Request Examples

### Employee with Login
```json
{
  "name": "John Doe",
  "email": "john@company.com",
  "phone": "+971501234567",
  "roles": ["Employee"],
  "employeeRoleId": 2,
  "tradeId": 1,
  "joinDate": "2024-01-01",
  "enableLogin": true,
  "username": "john.doe",
  "password": "TempPass123!"
}
```

### Customer without Login
```json
{
  "name": "ABC Company",
  "email": "contact@abc.com",
  "roles": ["Customer"],
  "companyName": "ABC Trading LLC",
  "billingAddress": "Dubai, UAE"
}
```

### Vendor with Login
```json
{
  "name": "XYZ Services",
  "email": "info@xyz.com",
  "roles": ["Vendor"],
  "vendorCompanyName": "XYZ Services LLC",
  "tradeLicenseNo": "TL123456",
  "serviceCategory": "HVAC",
  "enableLogin": true,
  "username": "xyz.vendor",
  "password": "VendorPass123!"
}
```

### Multi-Role Person
```json
{
  "name": "Sarah Ali",
  "email": "sarah@company.com",
  "roles": ["Employee", "Customer"],
  "employeeRoleId": 3,
  "tradeId": 2,
  "companyName": "Sarah Consulting",
  "enableLogin": true,
  "username": "sarah.ali",
  "password": "SecurePass456!"
}
```

---

## 4️⃣ Response

```json
{
  "personId": 1,
  "personCode": "PPL0001",
  "name": "John Doe",
  "roles": ["Employee"],
  "hasLogin": true
}
```

---

## 5️⃣ Validation Rules

| Rule | Description |
|------|-------------|
| **Roles** | At least one required: Customer, Employee, Vendor |
| **Employee** | If Employee role → EmployeeRoleId required |
| **Login** | If EnableLogin → Username + Password required |
| **Username** | Must be unique across all user accounts |
| **Email** | Should be unique (recommended) |
| **Password** | Min 6 characters, BCrypt hashed |

---

## 6️⃣ Master Data IDs

### EmployeeRoles
- 1 = Admin
- 2 = Technician
- 3 = Manager

### Trades
- 1 = Plumber
- 2 = Electrician
- 3 = HVAC

---

## 7️⃣ Error Responses

```json
// Missing role
{
  "message": "At least one role is required"
}

// Duplicate username
{
  "message": "Username already exists"
}

// Missing employee data
{
  "message": "Employee role data missing: EmployeeRoleId is required"
}

// Missing login credentials
{
  "message": "Username is required when EnableLogin is true"
}
```

---

## 8️⃣ Integration Notes

✅ **Existing users preserved** - PersonId = NULL for existing user_accounts  
✅ **New users linked** - PersonId set for users created via People Management  
✅ **Backward compatible** - Existing login system works normally  
✅ **Transaction safe** - All or nothing (no partial records)  
✅ **Secure** - BCrypt password hashing  

---

## 9️⃣ Testing Checklist

- [ ] Deploy database changes
- [ ] Create employee with login
- [ ] Create customer without login
- [ ] Create vendor with login
- [ ] Create multi-role person
- [ ] Test duplicate username validation
- [ ] Test missing role validation
- [ ] Verify existing login still works
- [ ] Check PersonId in user_accounts table

---

## 🔟 Troubleshooting

**Build fails?**
- Close running application
- Run: `dotnet clean && dotnet build`

**Database error?**
- Check connection string in appsettings.json
- Verify SQL Server is running
- Ensure CAFSD database exists

**API not found?**
- Check Program.cs has PersonService registered
- Verify endpoint: `POST /api/people`
- Check application is running

---

## 📞 Support

See detailed documentation:
- `INTEGRATION_COMPLETE.md` - Full integration details
- `IMPLEMENTATION_STATUS.md` - Implementation history
- `Prompt-2.md` - Original requirements

---

**Status:** ✅ READY FOR USE

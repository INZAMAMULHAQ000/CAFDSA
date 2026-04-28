# 📘 People Management API Reference

## Endpoint

```
POST /api/people
Content-Type: application/json
```

**Development URL:** `http://localhost:5202/api/people`  
**Note:** Port may vary. Check `launchSettings.json` or use `netstat` to find the actual port.

---

## Request Schema

```typescript
{
  // Common Fields (Required)
  name: string,              // Person's full name
  email: string,             // Email address
  phone?: string,            // Phone number (optional)
  emirate?: string,          // Emirate (optional)
  address?: string,          // Physical address (optional)
  
  // Roles (Required - at least one)
  roles: string[],           // ["Customer", "Employee", "Vendor"]
  
  // Employee Fields (Required if "Employee" role)
  employeeRoleId?: number,   // 1=Admin, 2=Technician, 3=Manager
  tradeId?: number,          // 1=Plumber, 2=Electrician, 3=HVAC
  joinDate?: string,         // ISO date format "YYYY-MM-DD"
  
  // Customer Fields (Required if "Customer" role)
  companyName?: string,      // Company name
  billingAddress?: string,   // Billing address
  
  // Vendor Fields (Required if "Vendor" role)
  vendorCompanyName?: string,  // Vendor company name
  tradeLicenseNo?: string,     // Trade license number
  serviceCategory?: string,    // Service category
  
  // Login Fields (Required if enableLogin = true)
  enableLogin: boolean,      // Create user account?
  username?: string,         // Login username (unique)
  password?: string          // Password (will be BCrypt hashed)
}
```

---

## Response Schema

```typescript
{
  personId: number,          // Generated Person ID
  personCode: string,        // Generated code (PPL0001)
  name: string,              // Person's name
  roles: string[],           // Assigned roles
  hasLogin: boolean          // User account created?
}
```

---

## Examples

### 1. Employee with Login

**Request:**
```json
{
  "name": "Ahmed Ali",
  "email": "ahmed.ali@company.com",
  "phone": "+971501234567",
  "emirate": "Dubai",
  "address": "123 Business Bay, Dubai",
  "roles": ["Employee"],
  "employeeRoleId": 2,
  "tradeId": 1,
  "joinDate": "2024-01-15",
  "enableLogin": true,
  "username": "ahmed.ali",
  "password": "TempPass123!"
}
```

**Response:**
```json
{
  "personId": 1,
  "personCode": "PPL0001",
  "name": "Ahmed Ali",
  "roles": ["Employee"],
  "hasLogin": true
}
```

**Database Impact:**
- ✅ People record created
- ✅ PersonRole (Employee) created
- ✅ EmployeeDetails created (EmployeeCode: EMP0001)
- ✅ UserAccount created with PersonId link
- ✅ Password BCrypt hashed

---

### 2. Customer without Login

**Request:**
```json
{
  "name": "ABC Trading LLC",
  "email": "contact@abctrading.com",
  "phone": "+971502345678",
  "emirate": "Abu Dhabi",
  "address": "456 Corniche Road, Abu Dhabi",
  "roles": ["Customer"],
  "companyName": "ABC Trading LLC",
  "billingAddress": "PO Box 12345, Abu Dhabi, UAE",
  "enableLogin": false
}
```

**Response:**
```json
{
  "personId": 2,
  "personCode": "PPL0002",
  "name": "ABC Trading LLC",
  "roles": ["Customer"],
  "hasLogin": false
}
```

**Database Impact:**
- ✅ People record created
- ✅ PersonRole (Customer) created
- ✅ CustomerDetails created (CustomerCode: CUST0001)
- ❌ No UserAccount created

---

### 3. Vendor with Login

**Request:**
```json
{
  "name": "XYZ Services",
  "email": "info@xyzservices.com",
  "phone": "+971503456789",
  "emirate": "Sharjah",
  "address": "789 Industrial Area, Sharjah",
  "roles": ["Vendor"],
  "vendorCompanyName": "XYZ Services LLC",
  "tradeLicenseNo": "TL-2024-001",
  "serviceCategory": "HVAC Maintenance",
  "enableLogin": true,
  "username": "xyz.vendor",
  "password": "VendorPass123!"
}
```

**Response:**
```json
{
  "personId": 3,
  "personCode": "PPL0003",
  "name": "XYZ Services",
  "roles": ["Vendor"],
  "hasLogin": true
}
```

**Database Impact:**
- ✅ People record created
- ✅ PersonRole (Vendor) created
- ✅ VendorDetails created (VendorCode: VEND0001)
- ✅ UserAccount created with PersonId link

---

### 4. Multi-Role Person

**Request:**
```json
{
  "name": "Sarah Mohammed",
  "email": "sarah.m@consulting.com",
  "phone": "+971504567890",
  "emirate": "Dubai",
  "address": "321 DIFC, Dubai",
  "roles": ["Employee", "Customer"],
  "employeeRoleId": 3,
  "tradeId": 2,
  "joinDate": "2023-06-01",
  "companyName": "Sarah Consulting Services",
  "billingAddress": "DIFC, Dubai, UAE",
  "enableLogin": true,
  "username": "sarah.mohammed",
  "password": "SecurePass456!"
}
```

**Response:**
```json
{
  "personId": 4,
  "personCode": "PPL0004",
  "name": "Sarah Mohammed",
  "roles": ["Employee", "Customer"],
  "hasLogin": true
}
```

**Database Impact:**
- ✅ People record created
- ✅ PersonRole (Employee) created
- ✅ PersonRole (Customer) created
- ✅ EmployeeDetails created
- ✅ CustomerDetails created
- ✅ UserAccount created with PersonId link

---

## Validation Rules

| Rule | Error Message |
|------|---------------|
| No roles provided | "At least one role is required" |
| Invalid role type | "Invalid role selection: {role}" |
| Employee role without EmployeeRoleId | "Employee role data missing: EmployeeRoleId is required" |
| EnableLogin without username | "Username is required when EnableLogin is true" |
| EnableLogin without password | "Password is required when EnableLogin is true" |
| Duplicate username | "Username already exists" |
| Duplicate email | "Email already exists" |

---

## Master Data Reference

### EmployeeRoles
| ID | Name |
|----|------|
| 1 | Admin |
| 2 | Technician |
| 3 | Manager |

### Trades
| ID | Name |
|----|------|
| 1 | Plumber |
| 2 | Electrician |
| 3 | HVAC |

### Valid Roles
- `"Customer"`
- `"Employee"`
- `"Vendor"`

---

## Error Responses

### 400 Bad Request
```json
{
  "message": "At least one role is required"
}
```

### 400 Bad Request (Duplicate)
```json
{
  "message": "Username already exists"
}
```

### 500 Internal Server Error
```json
{
  "message": "An error occurred while creating the person: {details}"
}
```

---

## Testing with cURL

### Employee with Login
```bash
curl -X POST http://localhost:5000/api/people \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Ahmed Ali",
    "email": "ahmed.ali@company.com",
    "roles": ["Employee"],
    "employeeRoleId": 2,
    "tradeId": 1,
    "enableLogin": true,
    "username": "ahmed.ali",
    "password": "TempPass123!"
  }'
```

### Customer without Login
```bash
curl -X POST http://localhost:5000/api/people \
  -H "Content-Type: application/json" \
  -d '{
    "name": "ABC Trading LLC",
    "email": "contact@abctrading.com",
    "roles": ["Customer"],
    "companyName": "ABC Trading LLC",
    "billingAddress": "PO Box 12345, Abu Dhabi, UAE",
    "enableLogin": false
  }'
```

---

## Testing with PowerShell

```powershell
$body = @{
    name = "Ahmed Ali"
    email = "ahmed.ali@company.com"
    roles = @("Employee")
    employeeRoleId = 2
    tradeId = 1
    enableLogin = $true
    username = "ahmed.ali"
    password = "TempPass123!"
} | ConvertTo-Json

Invoke-RestMethod -Uri "http://localhost:5000/api/people" `
    -Method Post `
    -Body $body `
    -ContentType "application/json"
```

---

## Database Queries

### Check Created Person
```sql
SELECT * FROM People WHERE PersonCode = 'PPL0001';
```

### Check Person with Roles
```sql
SELECT 
    p.PersonCode,
    p.Name,
    STRING_AGG(pr.RoleType, ', ') AS Roles
FROM People p
LEFT JOIN PersonRoles pr ON p.PersonId = pr.PersonId
WHERE p.PersonCode = 'PPL0001'
GROUP BY p.PersonCode, p.Name;
```

### Check User Account Link
```sql
SELECT 
    p.PersonCode,
    p.Name,
    ua.LoginName,
    ua.PersonId
FROM People p
INNER JOIN user_accounts ua ON p.PersonId = ua.PersonId
WHERE p.PersonCode = 'PPL0001';
```

### Check Employee Details
```sql
SELECT 
    e.EmployeeCode,
    p.Name,
    er.Name AS Role,
    t.Name AS Trade
FROM EmployeeDetails e
INNER JOIN People p ON e.PersonId = p.PersonId
LEFT JOIN EmployeeRoles er ON e.EmployeeRoleId = er.EmployeeRoleId
LEFT JOIN Trades t ON e.TradeId = t.TradeId
WHERE e.EmployeeCode = 'EMP0001';
```

---

## Transaction Safety

✅ **All operations in ONE transaction**  
✅ **Rollback on ANY failure**  
✅ **No partial records**  
✅ **Consistent state guaranteed**

---

## Security Features

✅ **BCrypt password hashing**  
✅ **No plain text passwords**  
✅ **Unique username enforcement**  
✅ **Email validation**  
✅ **ForceChangePassword = true for new users**

---

## Integration Notes

- **Existing users preserved**: PersonId = NULL for existing user_accounts
- **New users linked**: PersonId set for users created via People Management
- **Backward compatible**: Existing login system works normally
- **No breaking changes**: All existing functionality intact

---

## Quick Test

```bash
# 1. Start application
cd BlazorApp1
dotnet run

# 2. Test endpoint (in another terminal)
curl -X POST http://localhost:5000/api/people \
  -H "Content-Type: application/json" \
  -d '{"name":"Test User","email":"test@example.com","roles":["Customer"],"companyName":"Test Co","enableLogin":false}'

# 3. Check response
# Expected: {"personId":1,"personCode":"PPL0001","name":"Test User","roles":["Customer"],"hasLogin":false}
```

---

**Status:** ✅ READY FOR USE  
**Version:** 1.0  
**Last Updated:** April 28, 2026

# 📋 Manual Deployment Guide

If the automated script fails, follow these manual steps:

---

## Option 1: Using SQL Server Management Studio (SSMS)

### Step 1: Open SSMS
1. Connect to your SQL Server instance
2. Select the **CAFSD** database

### Step 2: Run First Script
1. Open: `BlazorApp1/Database/Apply_PeopleManagement_Complete.sql`
2. Click **Execute** (or press F5)
3. Verify output shows "People Management System Setup Complete!"

### Step 3: Run Second Script
1. Open: `BlazorApp1/Database/Add_PersonId_To_UserAccounts.sql`
2. Click **Execute** (or press F5)
3. Verify output shows "People Management Integration Complete!"

### Step 4: Verify Tables Created
```sql
-- Check if tables exist
SELECT TABLE_NAME 
FROM INFORMATION_SCHEMA.TABLES 
WHERE TABLE_NAME IN (
    'People', 
    'PersonRoles', 
    'EmployeeDetails', 
    'CustomerDetails', 
    'VendorDetails',
    'EmployeeRoles',
    'Trades'
)
ORDER BY TABLE_NAME;

-- Check if PersonId column added to user_accounts
SELECT COLUMN_NAME, DATA_TYPE, IS_NULLABLE
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'user_accounts'
AND COLUMN_NAME = 'PersonId';
```

---

## Option 2: Using sqlcmd Command Line

### Step 1: Open Command Prompt
```cmd
cd C:\skills2\ccccvvv\CAFSD\BlazorApp1
```

### Step 2: Run First Script
```cmd
sqlcmd -S localhost -d CAFSD -E -i "Database\Apply_PeopleManagement_Complete.sql"
```

### Step 3: Run Second Script
```cmd
sqlcmd -S localhost -d CAFSD -E -i "Database\Add_PersonId_To_UserAccounts.sql"
```

**Note:** `-E` uses Windows Authentication. If you need SQL Authentication:
```cmd
sqlcmd -S localhost -d CAFSD -U your_username -P your_password -i "script.sql"
```

---

## Option 3: Using Entity Framework Migrations

If you prefer EF migrations:

### Step 1: Create Migration
```bash
cd BlazorApp1
dotnet ef migrations add AddPeopleManagementIntegration
```

### Step 2: Update Database
```bash
dotnet ef database update
```

**Note:** This will create tables based on the models, but you'll need to manually seed EmployeeRoles and Trades data.

---

## Verification Checklist

After deployment, verify:

### 1. Tables Created
- [ ] People
- [ ] PersonRoles
- [ ] EmployeeDetails
- [ ] CustomerDetails
- [ ] VendorDetails
- [ ] EmployeeRoles (with 3 rows: Admin, Technician, Manager)
- [ ] Trades (with 3 rows: Plumber, Electrician, HVAC)

### 2. user_accounts Modified
- [ ] PersonId column exists (INT NULL)
- [ ] FK_user_accounts_People foreign key exists
- [ ] UX_user_accounts_PersonId unique index exists

### 3. Verification Query
```sql
-- Should return 7 tables
SELECT COUNT(*) AS TableCount
FROM INFORMATION_SCHEMA.TABLES 
WHERE TABLE_NAME IN (
    'People', 'PersonRoles', 'EmployeeDetails', 
    'CustomerDetails', 'VendorDetails',
    'EmployeeRoles', 'Trades'
);

-- Should return 3 employee roles
SELECT * FROM EmployeeRoles;

-- Should return 3 trades
SELECT * FROM Trades;

-- Should show PersonId column
EXEC sp_columns 'user_accounts';
```

---

## Common Issues & Solutions

### Issue 1: "Database CAFSD does not exist"
**Solution:** Create the database first:
```sql
CREATE DATABASE CAFSD;
GO
USE CAFSD;
GO
```

### Issue 2: "Login failed"
**Solution:** 
- Use Windows Authentication: Add `-E` flag
- Or provide credentials: `-U username -P password`
- Check SQL Server allows your authentication method

### Issue 3: "user_accounts table does not exist"
**Solution:** 
- This is OK if it's a fresh install
- The table will be created when you run the application
- Skip the second script for now
- Run it after the application creates user_accounts

### Issue 4: "PersonId column already exists"
**Solution:** 
- This is OK - the script checks for existing columns
- You'll see: "PersonId column already exists in user_accounts"
- No action needed

### Issue 5: "Foreign key conflict"
**Solution:**
- Ensure People table exists before adding FK
- Run scripts in order (Apply_PeopleManagement_Complete.sql first)

---

## Rollback (If Needed)

If you need to undo the changes:

```sql
-- Remove PersonId from user_accounts
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_user_accounts_People')
    ALTER TABLE user_accounts DROP CONSTRAINT FK_user_accounts_People;

IF EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_user_accounts_PersonId')
    DROP INDEX UX_user_accounts_PersonId ON user_accounts;

IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('user_accounts') AND name = 'PersonId')
    ALTER TABLE user_accounts DROP COLUMN PersonId;

-- Drop People Management tables
DROP TABLE IF EXISTS VendorDetails;
DROP TABLE IF EXISTS CustomerDetails;
DROP TABLE IF EXISTS EmployeeDetails;
DROP TABLE IF EXISTS PersonRoles;
DROP TABLE IF EXISTS People;
DROP TABLE IF EXISTS Trades;
DROP TABLE IF EXISTS EmployeeRoles;
```

---

## Next Steps After Successful Deployment

1. **Build the application:**
   ```bash
   cd BlazorApp1
   dotnet build
   ```

2. **Run the application:**
   ```bash
   dotnet run
   ```

3. **Test the API:**
   - Use Postman, curl, or any HTTP client
   - Endpoint: `POST http://localhost:5000/api/people`
   - See QUICK_START.md for sample requests

4. **Verify integration:**
   ```sql
   -- Create a test person via API, then check:
   SELECT p.*, ua.LoginName, ua.PersonId
   FROM People p
   LEFT JOIN user_accounts ua ON p.PersonId = ua.PersonId;
   ```

---

## Support

If you encounter issues not covered here:

1. Check connection string in `appsettings.json`
2. Verify SQL Server service is running
3. Check Windows Firewall settings
4. Review SQL Server error logs
5. Ensure you have CREATE TABLE permissions

---

**Status:** Ready for manual deployment if automated script fails

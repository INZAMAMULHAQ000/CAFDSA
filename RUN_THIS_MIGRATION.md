# ⚠️ IMPORTANT: Run This Migration Script

## Issue Found
The original migration script had conflicts with the existing `floors` table in your database. The existing table was a simple lookup table without the `BuildingId` foreign key.

## ✅ Fixed Migration Script

**Use this file**: `BlazorApp1/create_hierarchical_location_structure_FIXED.sql`

This script:
- ✅ Updates the existing `floors` table (adds BuildingId, CreatedDate, ModifiedDate)
- ✅ Creates the `Rooms` table
- ✅ Creates the `Assets` table
- ✅ Adds FK columns to `WorkOrders`
- ✅ Uses high IDs (100+) for sample floors to avoid conflicts
- ✅ Includes verification queries at the end

## 🚀 How to Run

### Option 1: SQL Server Management Studio (SSMS)
1. Open SSMS
2. Connect to your database server
3. Open file: `BlazorApp1/create_hierarchical_location_structure_FIXED.sql`
4. Make sure you're connected to the correct database (CafmDb)
5. Press F5 to execute

### Option 2: Command Line (sqlcmd)
```bash
sqlcmd -S your_server_name -d CafmDb -i BlazorApp1/create_hierarchical_location_structure_FIXED.sql
```

## ✅ Expected Output

You should see messages like:
```
Updating Floors table...
Added BuildingId column to Floors
Added CreatedDate column to Floors
Added ModifiedDate column to Floors
Added FK constraint FK_Floors_Buildings_BuildingId
Created index IX_Floors_BuildingId
Rooms table already exists
Assets table already exists
FloorId column already exists in WorkOrders
RoomId column already exists in WorkOrders
AssetId column already exists in WorkOrders
FK constraint FK_WorkOrders_Floors_FloorId already exists
FK constraint FK_WorkOrders_Rooms_RoomId already exists
FK constraint FK_WorkOrders_Assets_AssetId already exists
Seeding sample data...
Seeded sample Floors data
Seeded sample Rooms data
Seeded sample Assets data
Hierarchical Location Structure Migration Completed Successfully

=== VERIFICATION ===
Floors count: 
(Shows total floor count)

Rooms count: 
(Shows 10 rooms)

Assets count: 
(Shows 10 assets)

Sample hierarchy:
(Shows the complete hierarchy with Buildings → Floors → Rooms → Assets)
```

## 🔍 Verify the Migration

After running the script, verify the data:

```sql
-- Check Floors table structure
SELECT COLUMN_NAME, DATA_TYPE, IS_NULLABLE
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'floors'
ORDER BY ORDINAL_POSITION;

-- Check sample data
SELECT 
    b.Name AS Building,
    f.Name AS Floor,
    r.Name AS Room,
    a.AssetCode,
    a.AssetName
FROM Buildings b
INNER JOIN floors f ON b.Id = f.BuildingId
INNER JOIN Rooms r ON f.Id = r.FloorId
INNER JOIN Assets a ON r.Id = a.RoomId
WHERE f.Id >= 100
ORDER BY b.Name, f.Name, r.Name;
```

Expected: You should see a complete hierarchy with 7 floors, 10 rooms, and 10 assets.

## 🎯 What Changed from Original Script

### Original Script Issues:
- ❌ Tried to create new `Floors` table (already existed as `floors`)
- ❌ Used low IDs (1-7) for sample floors (conflicted with existing data)
- ❌ Didn't handle existing `floors` table schema

### Fixed Script:
- ✅ Updates existing `floors` table with new columns
- ✅ Uses high IDs (101-107) for sample floors
- ✅ Properly handles existing data
- ✅ Adds verification queries

## 🔧 Code Changes Made

I also updated `CafmDbContext.cs` to remove the duplicate table mapping:
- Removed: `.ToTable("Floors")` (was conflicting with existing `.ToTable("floors")`)
- The Floor entity now correctly maps to the lowercase `floors` table

## ✅ Next Steps

After running the fixed migration:

1. **Build the application**:
   ```bash
   cd BlazorApp1
   dotnet build
   ```

2. **Test the cascading dropdowns**:
   - Open a Work Order form
   - Select Location → Building → Floor → Room → Asset
   - Verify the cascading behavior works

3. **Test the add functionality**:
   - Click the "+" button next to Floor
   - Add a new floor
   - Verify it appears in the dropdown

## 📞 If You Still Have Issues

If you encounter any errors:

1. Check the error message carefully
2. Verify your Buildings table has data (IDs 1, 2, 3 should exist)
3. Make sure you're running the FIXED script, not the original
4. Check that the database name is correct (CafmDb)

## 🎉 Success Criteria

Migration is successful when:
- ✅ No error messages in SSMS
- ✅ Verification queries show data
- ✅ Application builds without errors
- ✅ Cascading dropdowns work in the UI

---

**File to Run**: `BlazorApp1/create_hierarchical_location_structure_FIXED.sql`

**Status**: Ready to execute ✅

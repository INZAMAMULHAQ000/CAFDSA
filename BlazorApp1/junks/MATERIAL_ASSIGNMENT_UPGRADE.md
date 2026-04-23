# Material Assignment Upgrade

## Overview
Enhanced the Materials Consumption Log to allow admins to assign materials to specific resources involved in the work order.

## Changes Made

### 1. Database Changes
- **File**: `BlazorApp1/add_assigned_to_materials.sql`
- Added `assigned_to_user_id` column to `work_order_materials` table
- Added foreign key constraint to `user_accounts` table
- Created index for better query performance

### 2. Model Updates
- **File**: `BlazorApp1/Models/WorkOrderMaterial.cs`
- Added `AssignedToUserId` (nullable int) property
- Added `AssignedToUser` navigation property

### 3. Database Context Updates
- **File**: `BlazorApp1/Data/CafmDbContext.cs`
- Configured `AssignedToUser` relationship with cascade delete behavior

### 4. UI Changes
- **File**: `BlazorApp1/Components/Pages/TaskDetail.razor`

#### Table Header Changes:
- Changed "Used By" to "Raised By"
- Removed "Used Date" column
- Added "Assigned To" column

#### Material Logging Form:
- Added "Assign To" dropdown showing only resources involved in the work order
- Dropdown shows resource name and role (Lead/Support)

#### Material Table Display:
- For admins: Shows dropdown to assign/reassign materials to resources
- For non-admins: Shows assigned resource name (read-only)
- Only displays resources that are assigned to the work order (Lead or Support)

### 5. New Methods Added
- `LoadWorkOrderResources()`: Loads all resources assigned to the work order
- `UpdateMaterialAssignment()`: Updates the assigned resource for a material

## How It Works

1. When admin logs a material, they can select which resource to assign it to from a dropdown
2. The dropdown only shows resources that are involved in the work order (Lead and Support roles)
3. After logging, the material appears in the table with:
   - Item Name
   - Quantity
   - Unit
   - Raised By (who logged it)
   - Assigned To (which resource it's assigned to - editable by admin)
4. Admins can change the assignment at any time using the dropdown in the table

## Database Migration Required

Run the SQL script to add the new column:
```bash
# Apply the migration
mysql -u your_user -p your_database < BlazorApp1/add_assigned_to_materials.sql
```

## Testing Checklist

- [ ] Run database migration script
- [ ] Verify new column exists in `work_order_materials` table
- [ ] Test logging material with assignment
- [ ] Test logging material without assignment
- [ ] Test changing assignment after logging
- [ ] Verify only work order resources appear in dropdown
- [ ] Test as admin user
- [ ] Test as resource user (should see read-only assigned name)

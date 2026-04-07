# Hierarchical Location System - Quick Start Guide

## What Was Implemented

A complete hierarchical master data structure for WorkOrder location mapping with real-time cascading dropdown behavior.

### Hierarchy Structure
```
Location → Building → Floor → Room → Asset
```

## Installation Steps

### 1. Run Database Migration

Execute the SQL migration script to create the new tables and relationships:

```bash
# Using sqlcmd
sqlcmd -S your_server_name -d your_database_name -i BlazorApp1/create_hierarchical_location_structure.sql

# Or open in SQL Server Management Studio and execute:
# BlazorApp1/create_hierarchical_location_structure.sql
```

This will:
- Create Floors, Rooms, and Assets tables
- Add FloorId, RoomId, AssetId columns to WorkOrders
- Set up all foreign key constraints
- Create performance indexes
- Seed sample data for testing

### 2. Build the Application

```bash
cd BlazorApp1
dotnet build
```

### 3. Run the Application

```bash
dotnet run
```

## Using the Cascading Location Selector

### In TaskDetail (Work Order Form)

1. **Select Location** - Choose from available locations
2. **Select Building** - Dropdown becomes enabled, showing buildings
3. **Select Floor** - Dropdown becomes enabled, showing floors for selected building
4. **Select Room** - Dropdown becomes enabled, showing rooms for selected floor
5. **Select Asset** - Dropdown becomes enabled, showing assets for selected room

### Adding New Items

Each dropdown has a **"+"** button that opens a modal to add new items:

- **Add Floor**: Opens modal, auto-associates with selected building
- **Add Room**: Opens modal, auto-associates with selected floor
- **Add Asset**: Opens modal, auto-associates with selected room

After adding, the dropdown automatically refreshes with the new item.

### Cascade Reset Behavior

When you change a parent selection, all child selections are automatically reset:

- Change Location → Resets Building, Floor, Room, Asset
- Change Building → Resets Floor, Room, Asset
- Change Floor → Resets Room, Asset
- Change Room → Resets Asset

This prevents invalid parent-child relationships.

## Key Features

### ✅ Real-Time Cascading
Child dropdowns load instantly based on parent selection

### ✅ Searchable Dropdowns
All dropdowns support typeahead search/filter

### ✅ Add Functionality
Quick-add buttons maintain parent-child relationships

### ✅ Validation
- Required field validation
- Parent-child relationship enforcement
- Prevents saving incomplete hierarchy

### ✅ Performance Optimized
- Lightweight queries (no full table loading)
- Indexed foreign keys
- Async data loading

### ✅ Enterprise-Grade UX
- Disabled state for child dropdowns
- Loading indicators
- Smooth, responsive behavior

## Sample Data

The migration includes sample data:

### Buildings (Pre-existing)
- Main Campus (MC01)
- Research Lab (RL02)
- Admin Office (AO03)

### Floors (New)
- Ground Floor, First Floor, Second Floor (Main Campus)
- Ground Floor, First Floor (Research Lab)
- Basement, Ground Floor (Admin Office)

### Rooms (New)
- Room 101, 102, 103 (Ground Floor - Main Campus)
- Room 201, 202 (First Floor - Main Campus)
- Lab A, Lab B (Ground Floor - Research Lab)
- Conference Room (First Floor - Research Lab)
- Storage (Basement - Admin Office)

### Assets (New)
- AC Units, Computers, Printers, Lab Equipment, Projectors

## Testing the Implementation

### Test Scenario 1: Create Work Order with Full Hierarchy

1. Navigate to TaskDetail (Work Order form)
2. Select Location: "Main Campus"
3. Select Building: "Main Campus"
4. Select Floor: "Ground Floor"
5. Select Room: "Room 101"
6. Select Asset: "AC-101-001 - Air Conditioner Unit"
7. Save the work order
8. Verify all IDs are saved correctly

### Test Scenario 2: Add New Floor

1. In TaskDetail, select Building: "Main Campus"
2. Click the "+" button next to Floor dropdown
3. Enter Floor Name: "Third Floor"
4. Save
5. Verify "Third Floor" appears in the Floor dropdown

### Test Scenario 3: Cascade Reset

1. Select full hierarchy: Location → Building → Floor → Room → Asset
2. Change Building selection
3. Verify Floor, Room, and Asset are reset to "No selection"
4. Verify Floor dropdown is enabled with new building's floors

### Test Scenario 4: Validation

1. Try to select Floor without selecting Building
2. Verify Floor dropdown is disabled
3. Select Building
4. Verify Floor dropdown becomes enabled

## Lookup Pages

New lookup pages for browsing and searching:

- `/floor-lookup` - Browse all floors with building info
- `/room-lookup` - Browse all rooms with floor and building info
- `/asset-lookup` - Browse all assets with full hierarchy

## File Structure

```
BlazorApp1/
├── Models/
│   ├── Floor.cs                    (New)
│   ├── Room.cs                     (New)
│   ├── Asset.cs                    (New)
│   ├── WorkOrder.cs                (Updated)
│   └── Building.cs                 (Updated)
├── Data/
│   └── CafmDbContext.cs            (Updated)
├── Components/
│   ├── Controls/
│   │   └── CascadingLocationSelector.razor  (New)
│   ├── Modals/
│   │   ├── FloorModal.razor        (New)
│   │   ├── RoomModal.razor         (New)
│   │   └── AssetModal.razor        (New)
│   └── Pages/
│       ├── TaskDetail.razor        (Updated)
│       ├── FloorLookup.razor       (New)
│       ├── RoomLookup.razor        (New)
│       └── AssetLookup.razor       (New)
└── create_hierarchical_location_structure.sql  (New)
```

## Troubleshooting

### Dropdowns Not Loading
**Problem**: Dropdowns show "No selection" but don't load items

**Solution**:
1. Check database connection string
2. Verify migration ran successfully
3. Check browser console for errors
4. Verify DbContext includes new DbSets (Floors, Rooms, Assets)

### Add Buttons Not Working
**Problem**: Clicking "+" button does nothing

**Solution**:
1. Verify modal components are added to TaskDetail.razor
2. Check modal visibility bindings
3. Verify event handler methods exist

### Cascade Not Resetting
**Problem**: Child selections don't reset when parent changes

**Solution**:
1. Check component binding syntax uses `@bind-`
2. Verify EventCallback methods are async
3. Check StateHasChanged() is called

### Foreign Key Errors
**Problem**: Cannot save work order - FK constraint violation

**Solution**:
1. Verify all parent entities exist in database
2. Check FK relationships in migration script
3. Ensure cascade delete is set to NO ACTION

## Next Steps

1. **Customize Sample Data**: Update seed data in migration script
2. **Add More Assets**: Use Asset modal to populate your asset inventory
3. **Configure Validation**: Adjust required fields based on your needs
4. **Extend Hierarchy**: Add more levels if needed (e.g., Sub-rooms, Asset Components)
5. **Reports**: Create reports showing asset distribution across locations

## Support & Documentation

- Full documentation: `BlazorApp1/HIERARCHICAL_LOCATION_IMPLEMENTATION.md`
- Database schema: `BlazorApp1/create_hierarchical_location_structure.sql`
- Component reference: `BlazorApp1/Components/Controls/CascadingLocationSelector.razor`

## Success Criteria

✅ Database tables created with proper relationships
✅ Cascading dropdowns work smoothly
✅ Add functionality maintains parent-child relationships
✅ Validation prevents invalid selections
✅ Work orders save with complete hierarchy
✅ Performance is responsive with sample data

---

**Implementation Complete!** 🎉

You now have a fully functional hierarchical location system with enterprise-grade cascading dropdown behavior.

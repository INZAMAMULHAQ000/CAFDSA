# Hierarchical Location Structure Implementation

## Overview
This document describes the implementation of a full hierarchical master data structure for WorkOrder location mapping with cascading dropdown behavior.

## Database Structure

### New Tables Created

1. **Floors**
   - `Id` (PK, Identity)
   - `Name` (NVARCHAR(200), Required)
   - `BuildingId` (FK to Buildings, Required)
   - `CreatedDate` (DATETIME2)
   - `ModifiedDate` (DATETIME2, Nullable)

2. **Rooms**
   - `Id` (PK, Identity)
   - `Name` (NVARCHAR(200), Required)
   - `FloorId` (FK to Floors, Required)
   - `CreatedDate` (DATETIME2)
   - `ModifiedDate` (DATETIME2, Nullable)

3. **Assets**
   - `Id` (PK, Identity)
   - `AssetCode` (NVARCHAR(100), Required)
   - `AssetName` (NVARCHAR(200), Required)
   - `RoomId` (FK to Rooms, Required)
   - `CreatedDate` (DATETIME2)
   - `ModifiedDate` (DATETIME2, Nullable)

### WorkOrders Table Updates

Added new foreign key columns:
- `FloorId` (INT, Nullable, FK to Floors)
- `RoomId` (INT, Nullable, FK to Rooms)
- `AssetId` (INT, Nullable, FK to Assets)

### Hierarchy Flow
```
Location → Building → Floor → Room → Asset
```

### Foreign Key Constraints
- All FK constraints use `ON DELETE NO ACTION` (Restrict) to prevent accidental data loss
- Proper indexing on all FK columns for performance

## Entity Models

### New Models Created

1. **Floor.cs**
   - Properties: Id, Name, BuildingId, CreatedDate, ModifiedDate
   - Navigation: Building (parent), Rooms (children)

2. **Room.cs**
   - Properties: Id, Name, FloorId, CreatedDate, ModifiedDate
   - Navigation: Floor (parent), Assets (children)

3. **Asset.cs**
   - Properties: Id, AssetCode, AssetName, RoomId, CreatedDate, ModifiedDate
   - Navigation: Room (parent)

### Updated Models

**WorkOrder.cs**
- Added: FloorId, RoomId, AssetId properties
- Added: Floor, Room, Asset navigation properties
- Removed: Floor (string), RoomNumber (string) - replaced with FK relationships

**Building.cs**
- Added: Floors collection navigation property

## UI Components

### CascadingLocationSelector.razor
Reusable component that provides cascading dropdown behavior:

**Features:**
- Real-time cascading: Child dropdowns load based on parent selection
- Automatic reset: Changing parent resets all children
- Disabled state: Child dropdowns disabled until parent selected
- Add buttons: Optional "+" buttons for quick entity creation
- Searchable: All dropdowns support typeahead search
- Async loading: Efficient data loading per selection

**Parameters:**
- `SelectedLocationId`, `SelectedBuildingId`, `SelectedFloorId`, `SelectedRoomId`, `SelectedAssetId`
- `ShowAddButtons` - Toggle add button visibility
- `OnAddLocation`, `OnAddBuilding`, `OnAddFloor`, `OnAddRoom`, `OnAddAsset` - Event callbacks

**Usage:**
```razor
<CascadingLocationSelector 
    @bind-SelectedLocationId="task.LocationId"
    @bind-SelectedBuildingId="task.BuildingId"
    @bind-SelectedFloorId="task.FloorId"
    @bind-SelectedRoomId="task.RoomId"
    @bind-SelectedAssetId="task.AssetId"
    ShowAddButtons="true"
    OnAddFloor="() => showFloorModal = true"
    OnAddRoom="() => showRoomModal = true"
    OnAddAsset="() => showAssetModal = true"
    @ref="cascadingLocationSelector" />
```

### Modal Components

1. **FloorModal.razor**
   - Add/Edit floors
   - Auto-associates with selected building
   - Validation for required fields

2. **RoomModal.razor**
   - Add/Edit rooms
   - Auto-associates with selected floor
   - Validation for required fields

3. **AssetModal.razor**
   - Add/Edit assets
   - Auto-associates with selected room
   - Asset code and name fields
   - Validation for required fields

### Lookup Pages

1. **FloorLookup.razor** - `/floor-lookup`
2. **RoomLookup.razor** - `/room-lookup`
3. **AssetLookup.razor** - `/asset-lookup`

All lookup pages feature:
- Search/filter functionality
- Hierarchical display (showing parent entities)
- Click-to-select behavior
- Popup window integration

## Integration with TaskDetail.razor

### Changes Made

1. **Replaced old fields** with CascadingLocationSelector component
2. **Added modal references** for Floor, Room, Asset
3. **Added handler methods**:
   - `HandleFloorAdded()`
   - `HandleRoomAdded()`
   - `HandleAssetAdded()`
4. **Component reference** for programmatic refresh

### Location Section (Before)
```razor
<InputSelect @bind-Value="task.BuildingId" />
<InputText @bind-Value="task.Floor" />
<InputText @bind-Value="task.RoomNumber" />
<InputText @bind-Value="task.AssetCode" />
```

### Location Section (After)
```razor
<CascadingLocationSelector 
    @bind-SelectedLocationId="task.LocationId"
    @bind-SelectedBuildingId="task.BuildingId"
    @bind-SelectedFloorId="task.FloorId"
    @bind-SelectedRoomId="task.RoomId"
    @bind-SelectedAssetId="task.AssetId"
    ShowAddButtons="true"
    ... />
```

## Database Migration

### Running the Migration

Execute the SQL script:
```bash
sqlcmd -S your_server -d your_database -i create_hierarchical_location_structure.sql
```

Or use SQL Server Management Studio to run:
`BlazorApp1/create_hierarchical_location_structure.sql`

### What the Migration Does

1. Creates Floors, Rooms, Assets tables
2. Adds FloorId, RoomId, AssetId columns to WorkOrders
3. Creates all foreign key constraints
4. Creates indexes for performance
5. Seeds sample data for testing

### Sample Data Included

- 7 Floors across 3 buildings
- 10 Rooms across various floors
- 10 Assets across various rooms

## Validation Rules

### Required Fields
- Floor: Name, BuildingId
- Room: Name, FloorId
- Asset: AssetCode, AssetName, RoomId

### Cascade Rules
- Location must be selected before Building
- Building must be selected before Floor
- Floor must be selected before Room
- Room must be selected before Asset

### Data Integrity
- Cannot delete Building if Floors exist
- Cannot delete Floor if Rooms exist
- Cannot delete Room if Assets exist
- Cannot delete entities if referenced by WorkOrders

## Performance Optimizations

1. **Lightweight Queries**
   - Only fetch filtered children per selection
   - No full table loading
   - Async data loading

2. **Indexing**
   - All FK columns indexed
   - AssetCode indexed for quick lookup

3. **Eager Loading**
   - Include() used in lookup pages for hierarchical display
   - Prevents N+1 query problems

## UX Features

### Cascading Behavior
- Selecting Location loads Buildings
- Selecting Building loads Floors
- Selecting Floor loads Rooms
- Selecting Room loads Assets

### Reset Behavior
- Changing parent automatically resets all children
- Prevents invalid selections

### Disabled State
- Child dropdowns disabled until parent selected
- Visual feedback for required selections

### Add Functionality
- "+" buttons next to each dropdown
- Opens modal pre-populated with parent relationship
- Automatically refreshes dropdown after save

## Testing Checklist

- [ ] Run database migration script
- [ ] Verify tables created with proper constraints
- [ ] Test cascading dropdown behavior
- [ ] Test add functionality for Floor, Room, Asset
- [ ] Test WorkOrder save with hierarchical location
- [ ] Test validation (required fields, parent-child relationships)
- [ ] Test search/filter in lookup pages
- [ ] Test reset behavior when changing parent selections
- [ ] Verify performance with large datasets
- [ ] Test disabled state behavior

## Future Enhancements

1. **Bulk Import** - Import floors, rooms, assets from Excel/CSV
2. **Location Tree View** - Visual hierarchy browser
3. **Asset Management** - Full asset lifecycle tracking
4. **QR Code Integration** - Scan assets to auto-populate
5. **Location Analytics** - Reports on asset distribution
6. **Mobile Support** - Responsive design for mobile devices
7. **Audit Trail** - Track changes to location hierarchy

## Troubleshooting

### Issue: Dropdowns not loading
- Check database connection
- Verify migration ran successfully
- Check browser console for errors

### Issue: Add buttons not working
- Verify modal components are referenced
- Check event handler methods exist
- Verify ShowAddButtons parameter is true

### Issue: Cascading not working
- Check parent selection is not null
- Verify FK relationships in database
- Check component binding syntax

## Support

For issues or questions, refer to:
- Database schema: `create_hierarchical_location_structure.sql`
- Component code: `Components/Controls/CascadingLocationSelector.razor`
- Integration example: `Components/Pages/TaskDetail.razor`

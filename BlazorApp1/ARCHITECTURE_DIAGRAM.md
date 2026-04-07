# Hierarchical Location System - Architecture Diagram

## Database Schema

```
┌─────────────────────────────────────────────────────────────────────────┐
│                         DATABASE STRUCTURE                               │
└─────────────────────────────────────────────────────────────────────────┘

┌──────────────┐
│  Locations   │
│──────────────│
│ Id (PK)      │
│ Name         │
│ BuildingId   │◄─────┐
└──────────────┘      │
                      │
                      │
┌──────────────┐      │
│  Buildings   │      │
│──────────────│      │
│ Id (PK)      │──────┘
│ Name         │
│ Code         │
│ IsActive     │
└──────┬───────┘
       │
       │ 1:N
       │
┌──────▼───────┐
│   Floors     │
│──────────────│
│ Id (PK)      │
│ Name         │
│ BuildingId   │ (FK)
└──────┬───────┘
       │
       │ 1:N
       │
┌──────▼───────┐
│    Rooms     │
│──────────────│
│ Id (PK)      │
│ Name         │
│ FloorId      │ (FK)
└──────┬───────┘
       │
       │ 1:N
       │
┌──────▼───────┐
│   Assets     │
│──────────────│
│ Id (PK)      │
│ AssetCode    │
│ AssetName    │
│ RoomId       │ (FK)
└──────────────┘


┌──────────────────────┐
│     WorkOrders       │
│──────────────────────│
│ Id (PK)              │
│ TaskNumber           │
│ Description          │
│ LocationId (FK) ─────┼──► Locations
│ BuildingId (FK) ─────┼──► Buildings
│ FloorId (FK) ────────┼──► Floors
│ RoomId (FK) ─────────┼──► Rooms
│ AssetId (FK) ────────┼──► Assets
│ ...                  │
└──────────────────────┘
```

## Component Architecture

```
┌─────────────────────────────────────────────────────────────────────────┐
│                         COMPONENT HIERARCHY                              │
└─────────────────────────────────────────────────────────────────────────┘

TaskDetail.razor (Work Order Form)
│
├─► CascadingLocationSelector.razor
│   │
│   ├─► SearchableDropdown (Location)
│   │   └─► Loads: All Locations
│   │
│   ├─► SearchableDropdown (Building)
│   │   └─► Loads: Buildings (filtered by Location)
│   │
│   ├─► SearchableDropdown (Floor)
│   │   └─► Loads: Floors (filtered by Building)
│   │
│   ├─► SearchableDropdown (Room)
│   │   └─► Loads: Rooms (filtered by Floor)
│   │
│   └─► SearchableDropdown (Asset)
│       └─► Loads: Assets (filtered by Room)
│
├─► FloorModal.razor
│   └─► Add/Edit Floor (auto-associates with Building)
│
├─► RoomModal.razor
│   └─► Add/Edit Room (auto-associates with Floor)
│
└─► AssetModal.razor
    └─► Add/Edit Asset (auto-associates with Room)
```

## Data Flow - Cascading Behavior

```
┌─────────────────────────────────────────────────────────────────────────┐
│                         CASCADING DATA FLOW                              │
└─────────────────────────────────────────────────────────────────────────┘

USER ACTION                    COMPONENT RESPONSE                  DATABASE QUERY
───────────────────────────────────────────────────────────────────────────────

1. Select Location
   └─► OnLocationChanged()
       ├─► Reset: Building, Floor, Room, Asset = null
       ├─► Clear: buildings[], floors[], rooms[], assets[]
       └─► LoadBuildings(locationId)
           └─► SELECT * FROM Buildings WHERE IsActive = 1


2. Select Building
   └─► OnBuildingChanged()
       ├─► Reset: Floor, Room, Asset = null
       ├─► Clear: floors[], rooms[], assets[]
       └─► LoadFloors(buildingId)
           └─► SELECT * FROM Floors WHERE BuildingId = @buildingId


3. Select Floor
   └─► OnFloorChanged()
       ├─► Reset: Room, Asset = null
       ├─► Clear: rooms[], assets[]
       └─► LoadRooms(floorId)
           └─► SELECT * FROM Rooms WHERE FloorId = @floorId


4. Select Room
   └─► OnRoomChanged()
       ├─► Reset: Asset = null
       ├─► Clear: assets[]
       └─► LoadAssets(roomId)
           └─► SELECT * FROM Assets WHERE RoomId = @roomId


5. Select Asset
   └─► OnAssetChanged()
       └─► Update: WorkOrder.AssetId = assetId
```

## Add Functionality Flow

```
┌─────────────────────────────────────────────────────────────────────────┐
│                         ADD NEW ITEM FLOW                                │
└─────────────────────────────────────────────────────────────────────────┘

Example: Adding a New Floor

USER ACTION                    COMPONENT RESPONSE                  DATABASE ACTION
───────────────────────────────────────────────────────────────────────────────

1. User selects Building
   └─► BuildingId = 1 (Main Campus)


2. User clicks "+" next to Floor dropdown
   └─► showFloorModal = true
       └─► FloorModal opens with BuildingId = 1 pre-populated


3. User enters Floor Name: "Third Floor"
   └─► Floor.Name = "Third Floor"
       Floor.BuildingId = 1 (auto-set)


4. User clicks Save
   └─► HandleSave()
       ├─► INSERT INTO Floors (Name, BuildingId, CreatedDate)
       │   VALUES ('Third Floor', 1, GETUTCDATE())
       │
       └─► OnSaved.InvokeAsync()
           └─► HandleFloorAdded()
               ├─► cascadingLocationSelector.RefreshData()
               │   └─► LoadFloors(buildingId)
               │       └─► SELECT * FROM Floors WHERE BuildingId = 1
               │
               └─► Floor dropdown now shows "Third Floor"
```

## UI State Management

```
┌─────────────────────────────────────────────────────────────────────────┐
│                         DROPDOWN STATE LOGIC                             │
└─────────────────────────────────────────────────────────────────────────┘

Dropdown         Enabled When              Items Loaded From
─────────────────────────────────────────────────────────────────────────
Location         Always                    All Locations

Building         LocationId != null        Buildings (all active)

Floor            BuildingId != null        Floors WHERE BuildingId = @buildingId

Room             FloorId != null           Rooms WHERE FloorId = @floorId

Asset            RoomId != null            Assets WHERE RoomId = @roomId
```

## Validation Rules

```
┌─────────────────────────────────────────────────────────────────────────┐
│                         VALIDATION MATRIX                                │
└─────────────────────────────────────────────────────────────────────────┘

Entity      Required Fields              Parent Dependency
─────────────────────────────────────────────────────────────────────────
Floor       Name, BuildingId             Building must exist

Room        Name, FloorId                Floor must exist

Asset       AssetCode, AssetName,        Room must exist
            RoomId

WorkOrder   (Optional hierarchy)         If FloorId set, BuildingId required
                                        If RoomId set, FloorId required
                                        If AssetId set, RoomId required
```

## Performance Optimization Strategy

```
┌─────────────────────────────────────────────────────────────────────────┐
│                         PERFORMANCE FEATURES                             │
└─────────────────────────────────────────────────────────────────────────┘

1. LAZY LOADING
   ├─► Only load child items when parent is selected
   └─► Prevents loading entire database on page load

2. INDEXED QUERIES
   ├─► IX_Floors_BuildingId
   ├─► IX_Rooms_FloorId
   ├─► IX_Assets_RoomId
   └─► IX_Assets_AssetCode

3. ASYNC OPERATIONS
   ├─► All database queries use async/await
   └─► Non-blocking UI updates

4. FILTERED QUERIES
   ├─► WHERE BuildingId = @buildingId
   ├─► WHERE FloorId = @floorId
   └─► WHERE RoomId = @roomId

5. MINIMAL DATA TRANSFER
   └─► Only fetch required columns for dropdowns
```

## User Experience Flow

```
┌─────────────────────────────────────────────────────────────────────────┐
│                         UX INTERACTION FLOW                              │
└─────────────────────────────────────────────────────────────────────────┘

Initial State:
┌────────────────────────────────────────────────────────────────┐
│ Location:  [Select Location ▼]                          [+]   │
│ Building:  [No selection ▼] (disabled)                  [+]   │
│ Floor:     [No selection ▼] (disabled)                  [+]   │
│ Room:      [No selection ▼] (disabled)                  [+]   │
│ Asset:     [No selection ▼] (disabled)                  [+]   │
└────────────────────────────────────────────────────────────────┘

After Selecting Location:
┌────────────────────────────────────────────────────────────────┐
│ Location:  [Main Campus ▼]                              [+]   │
│ Building:  [Select Building ▼] (enabled)                [+]   │
│ Floor:     [No selection ▼] (disabled)                  [+]   │
│ Room:      [No selection ▼] (disabled)                  [+]   │
│ Asset:     [No selection ▼] (disabled)                  [+]   │
└────────────────────────────────────────────────────────────────┘

After Selecting Building:
┌────────────────────────────────────────────────────────────────┐
│ Location:  [Main Campus ▼]                              [+]   │
│ Building:  [Main Campus ▼]                              [+]   │
│ Floor:     [Select Floor ▼] (enabled)                   [+]   │
│ Room:      [No selection ▼] (disabled)                  [+]   │
│ Asset:     [No selection ▼] (disabled)                  [+]   │
└────────────────────────────────────────────────────────────────┘

Fully Selected:
┌────────────────────────────────────────────────────────────────┐
│ Location:  [Main Campus ▼]                              [+]   │
│ Building:  [Main Campus ▼]                              [+]   │
│ Floor:     [Ground Floor ▼]                             [+]   │
│ Room:      [Room 101 ▼]                                 [+]   │
│ Asset:     [AC-101-001 - Air Conditioner Unit ▼]        [+]   │
└────────────────────────────────────────────────────────────────┘
```

## Error Handling

```
┌─────────────────────────────────────────────────────────────────────────┐
│                         ERROR SCENARIOS                                  │
└─────────────────────────────────────────────────────────────────────────┘

Scenario                          Handling Strategy
─────────────────────────────────────────────────────────────────────────
Database connection fails         Show error message, disable dropdowns

Parent entity deleted             Cascade to null, show warning

Invalid FK relationship           Validation prevents save

Concurrent modification           Last-write-wins, show notification

Empty dropdown (no children)      Show "No items available" message

Network timeout                   Retry logic, show loading indicator
```

This architecture provides a robust, scalable, and user-friendly hierarchical location system.

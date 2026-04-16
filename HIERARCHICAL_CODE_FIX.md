# Hierarchical Code Prefix Fix

## Problem Statement

The database has inconsistent hierarchical codes. The expected pattern is:
- **Building**: `LocationCode-BuildingCode` (e.g., `LOC001-B01`)
- **Floor**: `LocationCode-BuildingCode-FloorCode` (e.g., `LOC001-B01-F01`)
- **Room**: `LocationCode-BuildingCode-FloorCode-RoomCode` (e.g., `LOC001-B01-F01-R01`)
- **Asset**: `LocationCode-BuildingCode-FloorCode-RoomCode-AssetCode` (e.g., `LOC001-B01-F01-R01-AST001`)

However, some data was created with incomplete prefixes:
- Buildings: `B01` instead of `LOC001-B01`
- Floors: `B01-G` instead of `LOC001-B01-G`
- Rooms: `B01-G-R01` instead of `LOC001-B01-G-R01`
- Assets: `B01-G-R01-AST1` instead of `LOC001-B01-G-R01-AST1`

## Root Cause

Two different code generation patterns existed in the codebase:

### Pattern 1 (INCORRECT) - DevDataSeeder.cs
```csharp
BuildingCode = $"B{i:D2}"           // Missing Location prefix
FloorCode    = $"{building.BuildingCode}-G"  // Only Building prefix
RoomCode     = $"{floor.FloorCode}-R01"      // Only Floor prefix
AssetCode    = $"{room.RoomCode}-AST1"       // Only Room prefix
```

### Pattern 2 (CORRECT) - HierarchyMaintenanceService.cs
```csharp
BuildingCode = "LOC001-BD-01"              // Full prefix chain
FloorCode    = "LOC001-BD-01-F03"          // Full prefix chain
RoomCode     = "LOC001-BD-01-F03-R01"      // Full prefix chain
AssetCode    = "LOC001-BD-01-F03-R01-HVAC-79" // Full prefix chain
```

## Solution: Safe Migration Approach

### Files Created/Modified

1. **Migration**: `BlazorApp1\Migrations\20260416000000_FixHierarchicalCodePrefixes.cs`
   - Updates all Building, Floor, Room, and Asset codes to include full parent prefixes
   - Expands column lengths to accommodate longer codes

2. **Model Updates**:
   - `Building.cs`: BuildingCode max length 50 → 200
   - `Floor.cs`: FloorCode max length 50 → 300
   - `Room.cs`: RoomCode max length 50 → 400
   - `Asset.cs`: AssetCode max length 100 → 500

3. **Verification Service**: `HierarchyCodeVerificationService.cs`
   - Audits all hierarchical codes before and after migration
   - Reports prefix violations, NULL codes, and orphaned records

### Migration Logic

The migration uses SQL to intelligently update codes:

1. **Buildings**: Prepends LocationCode if not already present
   ```sql
   New BuildingCode = LocationCode + '-' + BuildingCode
   -- Example: 'LOC001' + '-' + 'B01' = 'LOC001-B01'
   ```

2. **Floors**: Replaces old BuildingCode prefix with new full BuildingCode
   ```sql
   New FloorCode = New BuildingCode + '-' + (Old FloorCode - Old BuildingCode)
   -- Example: 'LOC001-B01' + '-' + 'G' = 'LOC001-B01-G'
   ```

3. **Rooms**: Replaces old FloorCode prefix with new full FloorCode
   ```sql
   New RoomCode = New FloorCode + '-' + (Old RoomCode - Old FloorCode)
   -- Example: 'LOC001-B01-G' + '-' + 'R01' = 'LOC001-B01-G-R01'
   ```

4. **Assets**: Replaces old RoomCode prefix with new full RoomCode
   ```sql
   New AssetCode = New RoomCode + '-' + (Old AssetCode - Old RoomCode)
   -- Example: 'LOC001-B01-G-R01' + '-' + 'AST1' = 'LOC001-B01-G-R01-AST1'
   ```

## How to Apply the Fix

### Step 1: Run Verification (Before Migration)

Run this in your application to generate a baseline report:

```csharp
// In a Razor page or service
var verifier = new HierarchyCodeVerificationService(dbContextFactory);
var report = await verifier.VerifyAsync();
var summary = verifier.GenerateSummary(report);
Console.WriteLine(summary);
```

This will show all current violations.

### Step 2: Apply the Migration

```bash
cd BlazorApp1
dotnet ef database update
```

Or in Package Manager Console:
```
Update-Database
```

### Step 3: Verify Results (After Migration)

Run the verification again to confirm all issues are resolved:

```csharp
var verifier = new HierarchyCodeVerificationService(dbContextFactory);
var report = await verifier.VerifyAsync();
var summary = verifier.GenerateSummary(report);
Console.WriteLine(summary);
```

Expected result: "STATUS: ALL CLEAR - No hierarchy issues found!"

## Benefits of This Approach

1. **Zero Data Loss**: All existing data is preserved, only codes are updated
2. **Referential Integrity**: Foreign keys remain intact (only primary key values change)
3. **Automatic Propagation**: Child codes automatically inherit correct parent prefixes
4. **Reversible Schema**: Column changes can be reverted (though code values cannot)
5. **Auditable**: Verification service provides before/after reports

## Post-Fix Code Generation

After applying this fix, all new code generation should follow the pattern in `HierarchyMaintenanceService.cs`:

```csharp
// Correct pattern for new entities
var location = new Location { LocationCode = "LOC001" };

var building = new Building 
{ 
    BuildingCode = $"{location.LocationCode}-BD-01",
    LocationId = location.Id
};

var floor = new Floor 
{ 
    FloorCode = $"{building.BuildingCode}-F01",
    BuildingId = building.Id
};

var room = new Room 
{ 
    RoomCode = $"{floor.FloorCode}-R01",
    FloorId = floor.Id
};

var asset = new Asset 
{ 
    AssetCode = $"{room.RoomCode}-AST-001",
    RoomId = room.Id
};
```

## Troubleshooting

### If Migration Fails

1. Check for unique constraint violations:
   - The migration may fail if two buildings would end up with the same code
   - Run verification first to identify duplicates

2. Check for NULL foreign keys:
   - Orphaned records will cause issues
   - The verification report lists all orphans

### Manual Fix Option

If automatic migration fails, you can:
1. Export affected data
2. Manually correct codes
3. Re-import data
4. Then run the migration

## Verification Checklist

- [ ] Run verification before migration
- [ ] Backup database
- [ ] Apply migration
- [ ] Run verification after migration
- [ ] Test PPM Bulk Entry with hierarchical codes
- [ ] Test asset lookup by code
- [ ] Test work order creation with assets

---
**Migration Date**: 2026-04-16  
**Migration Type**: Safe (preserves data)  
**Affected Tables**: Locations, Buildings, Floors, Rooms, Assets

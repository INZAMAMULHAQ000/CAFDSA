# Location Hierarchy Reseed Instructions

## Overview
This script safely cleanses and reseeds the location hierarchy tables with uniform data following the new naming convention requested by the client.

## New Naming Convention

### Code Format
- **Location Code**: `XXX##` (e.g., DXB01, AUH02)
- **Building Code**: `LocationCode-B##` (e.g., DXB01-B01, DXB01-B02)
- **Floor Code**: `LocationCode-BuildingCode-F##` (e.g., DXB01-B01-F01)
- **Room Code**: `LocationCode-BuildingCode-FloorCode-R##` (e.g., DXB01-B01-F01-R01)
- **Asset Code**: `LocationCode-BuildingCode-FloorCode-RoomCode-TYPE##` (e.g., DXB01-B01-F01-R01-HVAC01)

### Asset Types
- **HVAC**: Heating, Ventilation, Air Conditioning
- **ELEC**: Electrical Systems
- **PLMB**: Plumbing Systems
- **CIV**: Civil Assets
- **MEP**: MEP Equipment
- **ICT**: Information & Communication Technology
- **SEC**: Security Systems
- **FLS**: Fire & Life Safety
- **MECH**: Mechanical Equipment

## Data Volume
- **10 Locations** (Dubai, Abu Dhabi, Sharjah, etc.)
- **100 Buildings** (10 per Location)
- **1,000 Floors** (10 per Building)
- **10,000 Rooms** (10 per Floor)
- **100,000 Assets** (10 per Room)

## Execution Steps

### 1. Backup Your Database (IMPORTANT!)
```sql
-- Create a backup before running the script
BACKUP DATABASE [YourDatabaseName] 
TO DISK = 'C:\Backups\YourDatabase_BeforeReseed.bak'
WITH FORMAT, INIT, NAME = 'Before Location Hierarchy Reseed';
```

### 2. Run the Reseed Script
```bash
# From SQL Server Management Studio
# Open: BlazorApp1/Reseed_Location_Hierarchy.sql
# Execute the script (F5)
```

### 3. Verify Results
The script includes automatic verification that will display:
- Record counts for each table
- Sample data from the first location
- Code format verification

## Expected Results

### Record Counts
```
Locations: 10
Buildings: 100
Floors: 1,000
Rooms: 10,000
Assets: 100,000
```

### Sample Codes
```
Location: DXB01
Building: DXB01-B01
Floor: DXB01-B01-F01
Room: DXB01-B01-F01-R01
Asset: DXB01-B01-F01-R01-HVAC01
```

## Safety Features

1. **Transaction Wrapped**: Entire operation in a single transaction
2. **Bottom-Up Deletion**: Deletes in correct order (Assets → Rooms → Floors → Buildings → Locations)
3. **Identity Reseed**: Resets all identity columns to start from 1
4. **No Logic Changes**: Only data changes, all relationships and constraints remain intact
5. **Verification Queries**: Built-in checks to confirm success

## Rollback (If Needed)

If something goes wrong, the transaction will automatically rollback. If you need to manually rollback:

```sql
-- If the script is still running and you see an error
ROLLBACK TRANSACTION;

-- Then restore from backup
RESTORE DATABASE [YourDatabaseName]
FROM DISK = 'C:\Backups\YourDatabase_BeforeReseed.bak'
WITH REPLACE;
```

## Post-Execution Checklist

- [ ] Verify record counts match expected values
- [ ] Check sample data shows correct code format
- [ ] Verify Building codes have 'B' prefix
- [ ] Verify Floor codes have 'F' prefix
- [ ] Verify Room codes have 'R' prefix
- [ ] Verify Asset codes have type prefixes (HVAC, ELEC, etc.)
- [ ] Test the location hierarchy UI to ensure dropdowns work correctly
- [ ] Test work order creation with new location data

## Notes

- **Execution Time**: May take 2-5 minutes depending on server performance
- **No Application Changes Needed**: The existing logic and UI will work with the new data
- **Unique Constraints**: All codes are unique and follow the hierarchical pattern
- **Foreign Keys**: All relationships are properly maintained

## Troubleshooting

### If you get foreign key errors:
- Ensure no work orders or other records reference the old location data
- You may need to clean related tables first (WorkOrders, etc.)

### If the script times out:
- Increase the query timeout in SSMS (Tools → Options → Query Execution → SQL Server → General)
- Or run the script in smaller batches

### If you need to preserve existing work orders:
- Contact the development team for a migration script that preserves work order relationships

## Contact
For issues or questions, contact the development team.

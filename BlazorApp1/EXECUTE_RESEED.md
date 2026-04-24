# Quick Execution Guide - Location Hierarchy Reseed

## 🚀 Quick Start (3 Steps)

### Step 1: Pre-Cleanup (Optional but Recommended)
If you have existing work orders or job plans that reference the old location data:

```sql
-- Run this first
-- File: Pre_Reseed_Cleanup.sql
-- This will backup and clean related tables
```

### Step 2: Run the Main Reseed Script
```sql
-- Run this to cleanse and reseed all location hierarchy tables
-- File: Reseed_Location_Hierarchy.sql
-- Expected time: 2-5 minutes
```

### Step 3: Verify Results
```sql
-- Run this to verify everything worked correctly
-- File: Verify_Reseed_Results.sql
-- All checks should show "✓ PASS"
```

## 📋 Files Overview

| File | Purpose | When to Use |
|------|---------|-------------|
| `Pre_Reseed_Cleanup.sql` | Cleans related tables | Before reseed if you have existing data |
| `Reseed_Location_Hierarchy.sql` | Main reseed script | Always (this is the main script) |
| `Verify_Reseed_Results.sql` | Verification checks | After reseed to confirm success |
| `RESEED_INSTRUCTIONS.md` | Detailed documentation | For reference and troubleshooting |

## ✅ What Gets Created

### Data Volume
- 10 Locations (Dubai, Abu Dhabi, Sharjah, etc.)
- 100 Buildings (10 per location)
- 1,000 Floors (10 per building)
- 10,000 Rooms (10 per floor)
- 100,000 Assets (10 per room)

### Code Examples
```
Location:  DXB01
Building:  DXB01-B01
Floor:     DXB01-B01-F01
Room:      DXB01-B01-F01-R01
Asset:     DXB01-B01-F01-R01-HVAC01
```

## 🎯 Asset Types Included
- HVAC - Air Conditioning Units
- ELEC - Electrical Panels
- PLMB - Plumbing Fixtures
- CIV - Civil Structures
- MEP - MEP Equipment
- ICT - Network Equipment
- SEC - Security Cameras
- FLS - Fire Alarms
- MECH - Mechanical Equipment

## ⚠️ Important Notes

1. **Backup First**: Always backup your database before running
2. **Transaction Safety**: All scripts use transactions (auto-rollback on error)
3. **No Logic Changes**: Only data changes, all relationships remain intact
4. **Execution Order**: Pre-cleanup → Reseed → Verify

## 🔧 Execution in SSMS

```sql
-- 1. Open SQL Server Management Studio
-- 2. Connect to your database
-- 3. Open each script file
-- 4. Execute (F5 or click Execute button)
-- 5. Review the output messages
```

## 📊 Expected Output

### Reseed Script Output
```
========================================
Starting Location Hierarchy Cleanse & Reseed
========================================

STEP 1: Cleaning existing data...
Deleted all Assets
Deleted all Rooms
Deleted all Floors
Deleted all Buildings
Deleted all Locations

STEP 2: Reseeding identity columns...
Identity columns reseeded

STEP 3: Inserting 10 Locations...
Inserted 10 Locations

STEP 4: Inserting 100 Buildings...
Inserted 100 Buildings

STEP 5: Inserting 1000 Floors...
Inserted 1000 Floors

STEP 6: Inserting 10,000 Rooms...
Inserted 10,000 Rooms

STEP 7: Inserting 100,000 Assets...
Progress: 1000 rooms processed...
Progress: 2000 rooms processed...
...
Inserted 100,000 Assets

========================================
VERIFICATION RESULTS
========================================
Locations: 10 (Expected: 10)
Buildings: 100 (Expected: 100)
Floors: 1,000 (Expected: 1,000)
Rooms: 10,000 (Expected: 10,000)
Assets: 100,000 (Expected: 100,000)

========================================
RESEED COMPLETED SUCCESSFULLY!
========================================
```

### Verify Script Output
All checks should show:
```
✓ PASS
```

## 🆘 Troubleshooting

### Foreign Key Errors
- Run `Pre_Reseed_Cleanup.sql` first
- Check for other tables referencing location hierarchy

### Timeout Errors
- Increase query timeout in SSMS
- Tools → Options → Query Execution → SQL Server → General
- Set timeout to 600 seconds (10 minutes)

### Rollback Needed
```sql
-- If something goes wrong
ROLLBACK TRANSACTION;

-- Then restore from backup
RESTORE DATABASE [YourDatabaseName]
FROM DISK = 'C:\Backups\YourDatabase_BeforeReseed.bak'
WITH REPLACE;
```

## 🎉 Success Checklist

After running all scripts, verify:

- [ ] All record counts match expected values
- [ ] Building codes have 'B' prefix (e.g., DXB01-B01)
- [ ] Floor codes have 'F' prefix (e.g., DXB01-B01-F01)
- [ ] Room codes have 'R' prefix (e.g., DXB01-B01-F01-R01)
- [ ] Asset codes have type prefixes (e.g., DXB01-B01-F01-R01-HVAC01)
- [ ] All verification checks show "✓ PASS"
- [ ] Location hierarchy UI works correctly
- [ ] Dropdowns populate with new data

## 📞 Support

If you encounter any issues:
1. Check the output messages for specific errors
2. Review the RESEED_INSTRUCTIONS.md for detailed troubleshooting
3. Contact the development team with error messages

---

**Ready to execute?** Start with Step 1 above! 🚀

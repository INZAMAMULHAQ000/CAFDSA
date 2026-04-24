# Presentation Data Setup Guide

## Quick Start (One Command)

**Just double-click this file:**
```
PREPARE_PRESENTATION_DATA.bat
```

This will automatically:
1. Seed 10 assets with PPM and Job Plans (all 4 frequencies)
2. Generate 5 PPM Excel files
3. Generate 5 Job Plans Excel files

**Result:** Two folders ready for your presentation!

---

## What Gets Created

### Database Data
- **10 Assets** selected from your database
- **40 PPM Plans** (4 frequencies × 10 assets)
  - 1M (Monthly)
  - 3M (Quarterly)
  - 6M (Semi-annual)
  - 12M (Annual)
- **40 Job Plans** (4 frequencies × 10 assets)
  - Each with detailed steps (4-7 steps depending on frequency)
- **All plans linked** (PPM Plans → Job Plans)

### Excel Files

#### Folder: `Excel_PPM_For_Presentation`
1. `PPM_Bulk_1M_Frequency.xlsx` - Monthly PPMs only
2. `PPM_Bulk_3M_Frequency.xlsx` - Quarterly PPMs only
3. `PPM_Bulk_6M_Frequency.xlsx` - Semi-annual PPMs only
4. `PPM_Bulk_12M_Frequency.xlsx` - Annual PPMs only
5. `PPM_Bulk_ALL_Frequencies.xlsx` - All frequencies combined

**Format:** AssetName, AssetCode, LocationCode, BuildingCode, FloorCode, RoomCode, Frequency, Start date

**12-Month Rule:** All dates stay within 12 months from start date!

#### Folder: `Excel_JobPlans_For_Presentation`
1. `JobPlans_1M_Frequency.xlsx` - Monthly Job Plans
2. `JobPlans_3M_Frequency.xlsx` - Quarterly Job Plans
3. `JobPlans_6M_Frequency.xlsx` - Semi-annual Job Plans
4. `JobPlans_12M_Frequency.xlsx` - Annual Job Plans
5. `JobPlans_ALL_Frequencies.xlsx` - All frequencies combined

**Format:** Asset Code, Frequency, Step Number, Step Description

---

## Manual Step-by-Step (Optional)

If you prefer to run each step manually:

### Step 1: Seed Database
```
SEED_10_ASSETS.bat
```
Creates PPM Plans and Job Plans for 10 assets in the database.

### Step 2: Generate PPM Excel Files
```
GENERATE_PPM_EXCEL.bat
```
Creates 5 Excel files in `Excel_PPM_For_Presentation` folder.

### Step 3: Generate Job Plans Excel Files
```
GENERATE_JOBPLANS_EXCEL.bat
```
Creates 5 Excel files in `Excel_JobPlans_For_Presentation` folder.

---

## Presentation Demo Flow

### Demo 1: Bulk PPM Upload
1. Open `Excel_PPM_For_Presentation/PPM_Bulk_1M_Frequency.xlsx`
2. Show the clean, formatted data
3. Navigate to PPM Bulk Entry page in application
4. Upload the Excel file
5. Show validation and import process

### Demo 2: Bulk Job Plans Upload
1. Open `Excel_JobPlans_For_Presentation/JobPlans_1M_Frequency.xlsx`
2. Show the detailed step descriptions
3. Navigate to Job Plans Bulk Entry page
4. Upload the Excel file
5. Show how steps are imported

### Demo 3: View PPM Schedules
1. Navigate to PPM Year Matrix
2. Show all 10 assets with their schedules
3. Click on an asset to see the modal
4. Export individual asset schedule to Excel
5. Show the 12-month schedule with occurrences

### Demo 4: Multi-Frequency Management
1. Open an asset detail
2. Show all 4 frequencies (1M, 3M, 6M, 12M)
3. Show linked Job Plans
4. Demonstrate editing capabilities

---

## Important Notes

### 12-Month Rule
All PPM schedules follow the standard 12-month cycle:
- **1M:** 12 occurrences per year
- **3M:** 4 occurrences per year
- **6M:** 2 occurrences per year
- **12M:** 1 occurrence per year

### Data Cleanup
If you need to start fresh, run:
```
QUICK_CLEAN.bat
```
This removes all PPM and Job Plans but keeps assets intact.

### Regenerate Excel Files
If you modify the database and need new Excel files:
1. Run `GENERATE_PPM_EXCEL.bat`
2. Run `GENERATE_JOBPLANS_EXCEL.bat`

---

## Troubleshooting

### "No assets found"
- Make sure you have assets in the database
- Check that assets have AssetCode values

### "SQL Server connection failed"
- Verify SQL Server is running
- Check connection string (localhost, CafmDb)

### "PowerShell execution policy error"
- The batch files use `-ExecutionPolicy Bypass`
- Should work without manual policy changes

### Excel files are too large
- The script uses only 10 assets by default
- Modify `Seed_10_Assets_PPM_JobPlans.sql` if needed
- Change `TOP 10` to a smaller number

---

## File Structure

```
BlazorApp1/
├── PREPARE_PRESENTATION_DATA.bat    ← ONE-CLICK SETUP
├── SEED_10_ASSETS.bat               ← Step 1 only
├── GENERATE_PPM_EXCEL.bat           ← Step 2 only
├── GENERATE_JOBPLANS_EXCEL.bat      ← Step 3 only
├── Seed_10_Assets_PPM_JobPlans.sql  ← SQL script
├── Generate-PPM-Excel.ps1           ← PowerShell script
├── Generate-JobPlans-Excel.ps1      ← PowerShell script
├── Excel_PPM_For_Presentation/      ← Output folder
└── Excel_JobPlans_For_Presentation/ ← Output folder
```

---

## Ready to Present!

After running `PREPARE_PRESENTATION_DATA.bat`, you'll have:
- ✓ Clean, professional Excel files
- ✓ Realistic test data in database
- ✓ All frequencies covered
- ✓ 12-month schedules enforced
- ✓ Job Plans with detailed steps
- ✓ Everything linked and ready to demo

**Good luck with your presentation!** 🚀

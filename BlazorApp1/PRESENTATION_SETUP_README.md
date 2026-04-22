# Presentation Setup Guide

## Overview
This guide will help you prepare a fully-seeded database for tomorrow's presentation with:
- ✅ All assets with complete PPM coverage (1M, 3M, 6M, 12M frequencies)
- ✅ Each PPM plan has a comprehensive job plan
- ✅ Each job plan has 5-10 detailed steps
- ✅ Ready for Excel upload demonstration

---

## Quick Start (3 Simple Steps)

### Step 1: Prepare Data
Double-click: `PREPARE_FOR_PRESENTATION.bat`

This will:
1. Clean all existing job plans and PPM plans
2. Seed PPM plans for all assets (all 4 frequencies)
3. Create job plans with 5-10 steps for each PPM

**Time:** ~2-5 minutes depending on asset count

---

### Step 2: Verify Data
Double-click: `VERIFY_DATA.bat`

This will show you:
- Total counts of assets, PPM plans, job plans, and steps
- Coverage analysis (which assets have all 4 frequencies)
- Sample data preview
- Readiness score (should be 5/5)

---

### Step 3: Run Application
```bash
cd BlazorApp1
dotnet run
```

Navigate to the PPM section and verify all data is visible.

---

## What Gets Created

### For Each Asset:
1. **4 PPM Plans** (one per frequency):
   - 1M (Monthly) - Next run in 1 month
   - 3M (Quarterly) - Next run in 3 months
   - 6M (Semi-annual) - Next run in 6 months
   - 12M (Annual) - Next run in 12 months

2. **4 Job Plans** (one per PPM):
   - Linked to each PPM plan
   - Named: "Job Plan: [AssetCode] - [Frequency]"

3. **Job Plan Steps** (5-10 per plan):
   - 1M plans: 5 steps
   - 3M plans: 7 steps
   - 6M plans: 8 steps
   - 12M plans: 10 steps

### Step Content Examples:
- Safety checks and lockout/tagout procedures
- Visual inspections for damage and wear
- Operational testing and functionality verification
- Cleaning and lubrication procedures
- Measurements and readings documentation
- Component inspections (bearings, seals, gaskets)
- Calibration verification
- Filter and consumables replacement
- Performance verification tests
- Documentation and sign-off procedures

---

## Batch Files Reference

### `PREPARE_FOR_PRESENTATION.bat`
**Purpose:** Complete data preparation for presentation  
**What it does:**
- Cleans existing job plans and PPM plans
- Seeds all PPM plans (4 per asset)
- Creates all job plans with steps
- Shows summary report

**When to use:** Before presentation or when you need fresh data

---

### `QUICK_CLEAN.bat`
**Purpose:** Quick cleanup without re-seeding  
**What it does:**
- Removes all job plans and PPM plans
- Keeps assets and other data intact

**When to use:** When you want to start fresh or test Excel upload

---

### `VERIFY_DATA.bat`
**Purpose:** Comprehensive data verification  
**What it does:**
- Shows all data counts
- Analyzes coverage (assets with all 4 frequencies)
- Identifies any gaps or missing data
- Provides readiness score

**When to use:** After seeding or before presentation to confirm readiness

---

## SQL Scripts Reference

### `prepare_presentation_clean.sql`
Cleans all job plans, job plan steps, work order steps, and PPM plans while preserving assets.

### `prepare_presentation_seed_ppm.sql`
Creates 4 PPM plans (1M, 3M, 6M, 12M) for every asset with proper scheduling.

### `prepare_presentation_seed_jobplans.sql`
Creates job plans for all PPM plans with 5-10 contextual steps each.

### `verify_presentation_data.sql`
Comprehensive verification with 7 different reports and readiness scoring.

---

## Presentation Flow

### Demo Scenario 1: View Existing PPM Plans
1. Navigate to PPM Plans page
2. Show filter by frequency (1M, 3M, 6M, 12M)
3. Demonstrate that every asset has all 4 frequencies
4. Show job plan details with steps

### Demo Scenario 2: Excel Upload
1. Run `QUICK_CLEAN.bat` to clear data
2. Upload job plans via Excel
3. Show how system processes and validates
4. Verify uploaded data appears correctly

### Demo Scenario 3: Multi-Frequency Coverage
1. Select an asset
2. Show all 4 PPM plans for that asset
3. Open each job plan to show different step counts
4. Demonstrate scheduling (next run dates)

---

## Troubleshooting

### Issue: "Cannot connect to database"
**Solution:** Verify SQL Server is running and connection string in `appsettings.json` is correct.

### Issue: "Foreign key constraint error"
**Solution:** Run `QUICK_CLEAN.bat` first to clean in correct order, then re-run preparation.

### Issue: "Some assets missing PPM plans"
**Solution:** 
1. Check `verify_presentation_data.sql` output for specific assets
2. Ensure assets have valid AssetCode (not NULL or empty)
3. Re-run `PREPARE_FOR_PRESENTATION.bat`

### Issue: "Job plans have no steps"
**Solution:** This shouldn't happen, but if it does:
1. Run `QUICK_CLEAN.bat`
2. Run `PREPARE_FOR_PRESENTATION.bat` again
3. Check for SQL errors in the output

---

## Database Schema

### Key Tables:
- **Assets**: Base asset information
- **PpmPlans**: PPM schedules (4 per asset)
- **JobPlans**: Job plan definitions (1 per PPM)
- **JobPlanSteps**: Individual steps (5-10 per job plan)
- **WorkOrderSteps**: Steps copied to work orders when generated

### Key Relationships:
```
Assets (1) ──→ (Many) PpmPlans
PpmPlans (1) ──→ (1) JobPlans
JobPlans (1) ──→ (Many) JobPlanSteps
```

### Constraints:
- One job plan per PPM plan (UQ_JobPlans_PpmPlan)
- One PPM plan per asset+frequency combination (UQ_PpmPlans_Asset_Frequency)
- Unique step numbers per job plan (UQ_JobPlanSteps)

---

## Expected Results

After running `PREPARE_FOR_PRESENTATION.bat`, you should see:

### If you have 50 assets:
- **200 PPM Plans** (50 assets × 4 frequencies)
- **200 Job Plans** (1 per PPM)
- **~1,500 Job Plan Steps** (average 7.5 steps per plan)

### Coverage:
- **100%** of assets have all 4 frequency types
- **100%** of PPM plans have job plans
- **100%** of job plans have 5-10 steps

### Readiness Score:
- **5/5** - System ready for presentation

---

## Pre-Presentation Checklist

- [ ] Run `PREPARE_FOR_PRESENTATION.bat`
- [ ] Run `VERIFY_DATA.bat` and confirm 5/5 readiness score
- [ ] Start application and verify PPM plans are visible
- [ ] Test filtering by frequency (1M, 3M, 6M, 12M)
- [ ] Open a few job plans to verify steps are present
- [ ] Prepare Excel file for upload demo (if needed)
- [ ] Test Excel upload flow once
- [ ] Bookmark key pages in the application

---

## Tips for Presentation

1. **Start with verification**: Show the `VERIFY_DATA.bat` output to demonstrate data completeness
2. **Use filters**: Demonstrate frequency filtering to show organization
3. **Show progression**: Start with 1M (most frequent) and progress to 12M (annual)
4. **Highlight steps**: Open job plans to show detailed, contextual maintenance steps
5. **Emphasize coverage**: Point out that every asset has all 4 frequencies
6. **Demo flexibility**: Show how easy it is to clean and re-seed for different scenarios

---

## Support

If you encounter any issues:
1. Check the SQL output for error messages
2. Verify database connection in `appsettings.json`
3. Ensure SQL Server is running
4. Check that all .sql files are in the BlazorApp1 directory
5. Try running scripts individually to isolate issues

---

## File Locations

All files are in the `BlazorApp1` directory:
- Batch files: `*.bat`
- SQL scripts: `*.sql`
- Configuration: `appsettings.json`
- This guide: `PRESENTATION_SETUP_README.md`

---

**Good luck with your presentation! 🚀**

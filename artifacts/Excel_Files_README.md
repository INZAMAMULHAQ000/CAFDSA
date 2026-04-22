# Job Plans Excel Export Files

## Files Available for Presentation

### 1. JobPlans_Complete_Export.xlsx
**Location**: `artifacts/JobPlans_Complete_Export.xlsx`
**Size**: ~38 KB
**Rows**: 1,394 data rows (plus 1 header row)

**Format**:
| Column | Header | Description |
|--------|--------|-------------|
| A | Asset Code | The unique code for each asset (e.g., SITE01-B07-01-R02-AST1) |
| B | Frequency | Maintenance frequency (1M, 3M, 6M, 12M) |
| C | Step Number | Sequential step number (1, 2, 3...) |
| D | Step Description | Detailed description of the maintenance task |

**Content Summary**:
- 82 unique assets
- 328 job plans (82 assets × 4 frequencies)
- 1,394 maintenance steps total
- Properly formatted with headers and borders
- Ready to import into your live system

**Frequency Distribution**:
- 1M (Monthly): 82 job plans, 246 steps (3 steps per plan)
- 3M (Quarterly): 82 job plans, 328 steps (4 steps per plan)
- 6M (Semi-Annual): 82 job plans, 410 steps (5 steps per plan)
- 12M (Annual): 82 job plans, 410 steps (5 steps per plan)

### 2. JobPlans_Export.csv
**Location**: `artifacts/JobPlans_Export.csv`
**Format**: CSV (Comma-Separated Values)
**Purpose**: Backup format, can be opened in Excel or any text editor

## How to Use for Live Presentation

### Option 1: Direct Import (Recommended)
1. Open your live application
2. Navigate to PPMs page
3. Click "Upload Job Plan" button
4. Select `JobPlans_Complete_Export.xlsx`
5. System will validate and import all 328 job plans with 1,394 steps

### Option 2: Demonstrate with Sample
If you want to show the upload process step-by-step:
1. Open `JobPlans_Complete_Export.xlsx`
2. Copy first 20-30 rows (one complete asset with all frequencies)
3. Paste into a new Excel file
4. Save as `JobPlans_Demo.xlsx`
5. Upload this smaller file during presentation
6. Then upload the complete file

### Option 3: Show Data First
1. Open `JobPlans_Complete_Export.xlsx` in Excel
2. Show the team the format and structure
3. Explain each column
4. Filter by specific asset to show all 4 frequencies
5. Then proceed with upload

## Sample Data for Demo

### Asset: SITE01-B07-01-R02-AST1
This asset has complete job plans for all frequencies:

**1M Frequency (3 steps)**:
1. Visual inspection of Asset B07-01-R02-A1 for any visible damage or wear
2. Check and clean all accessible components and surfaces
3. Test operational functionality and record readings

**3M Frequency (4 steps)**:
1. Visual inspection of Asset B07-01-R02-A1 for any visible damage or wear
2. Check and clean all accessible components and surfaces
3. Test operational functionality and record readings
4. Lubricate moving parts and check fluid levels

**6M Frequency (5 steps)**:
1. Visual inspection of Asset B07-01-R02-A1 for any visible damage or wear
2. Check and clean all accessible components and surfaces
3. Test operational functionality and record readings
4. Lubricate moving parts and check fluid levels
5. Document findings and recommend any corrective actions

**12M Frequency (5 steps)**:
1. Visual inspection of Asset B07-01-R02-A1 for any visible damage or wear
2. Check and clean all accessible components and surfaces
3. Test operational functionality and record readings
4. Lubricate moving parts and check fluid levels
5. Document findings and recommend any corrective actions

## Presentation Flow Suggestion

### Step 1: Show the Problem (2 minutes)
1. Open an existing PPM work order (e.g., WO-000165)
2. Navigate to "Maintenance Steps" tab
3. Show "No steps found" message
4. Explain: "Work orders created before job plans have no maintenance steps"

### Step 2: Show the Excel File (3 minutes)
1. Open `JobPlans_Complete_Export.xlsx`
2. Explain the format:
   - Asset Code: Links to existing assets
   - Frequency: Matches PPM frequency (1M, 3M, 6M, 12M)
   - Step Number: Sequential steps
   - Step Description: Detailed maintenance tasks
3. Show statistics:
   - 82 assets covered
   - 328 job plans (4 per asset)
   - 1,394 maintenance steps
4. Filter by one asset to show all 4 frequencies

### Step 3: Upload Job Plans (2 minutes)
1. Navigate to PPMs page
2. Click "Upload Job Plan" button
3. Select the Excel file
4. Show validation and import process
5. Display success message

### Step 4: Verify in Database (1 minute)
1. Run query: `SELECT COUNT(*) FROM JobPlans` → 328
2. Run query: `SELECT COUNT(*) FROM JobPlanSteps` → 1,394
3. Show job plans for specific asset

### Step 5: Test on Work Order (3 minutes)
1. Open the same work order from Step 1 (WO-000165)
2. Navigate to "Maintenance Steps" tab
3. Click "Load Job Plan Steps" button
4. Show steps appearing automatically
5. Demonstrate checking off steps (Pending → Done)
6. Refresh page to show persistence

### Step 6: Generate New Work Order (3 minutes)
1. Navigate to PPMs page
2. Select PPM plans
3. Generate new work orders
4. Open newly created work order
5. Navigate to "Maintenance Steps" tab
6. Show steps automatically attached
7. Explain: "New work orders get steps automatically"

### Step 7: Summary (1 minute)
- Job plans are now stored in the system
- Existing work orders can load steps on-demand
- New work orders get steps automatically
- Steps can be tracked (Pending/Done)
- System is ready for production use

## Technical Details for Team

### Database Tables
- **JobPlans**: Stores job plans (AssetId, Frequency, Name)
- **JobPlanSteps**: Stores individual steps (JobPlanId, StepNumber, Description)
- **WorkOrderSteps**: Stores steps copied to work orders (WorkOrderId, StepNumber, Description, Status)

### Key Features
- Automatic attachment during work order generation
- Manual loading for existing work orders
- Step status tracking (Pending/Done)
- Validation during upload (prevents duplicates)
- Supports all 4 frequency types

### Validation Rules
- Asset must exist in database
- Frequency must be 1M, 3M, 6M, or 12M
- Step numbers must be sequential (1, 2, 3...)
- No duplicate asset+frequency combinations
- Step descriptions cannot be empty

## Troubleshooting

### If Upload Fails
- Check asset codes match database
- Verify frequency values (1M, 3M, 6M, 12M)
- Ensure step numbers are sequential
- Check for duplicate asset+frequency

### If Steps Don't Show
- Verify job plan exists for asset+frequency
- Check work order has asset assigned
- Try clicking "Load Job Plan" button
- Check browser console for errors

## Contact
For questions or issues, refer to:
- Implementation Summary: `PPM-Implementation/JOB-PLANNING/Implementation-Summary.md`
- Testing Guide: `PPM-Implementation/JOB-PLANNING/Testing-Guide.md`

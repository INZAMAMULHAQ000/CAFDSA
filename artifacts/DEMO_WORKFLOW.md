# 🎬 Live Demo Workflow - Step by Step

## 🎯 Purpose
This guide shows you exactly how to clean and upload job plans multiple times during your presentation.

---

## 🧹 Cleaning Job Plans (Before Each Upload)

You have **3 easy ways** to clean the database:

### Method 1: Batch File (EASIEST) ⭐
1. Navigate to `BlazorApp1` folder
2. Double-click `CLEAN_FOR_DEMO.bat`
3. Press any key to confirm
4. Wait for "CLEANUP COMPLETE!"
5. Press any key to close

**Time**: 5 seconds

---

### Method 2: PowerShell Script
1. Open PowerShell in project root
2. Run: `powershell -ExecutionPolicy Bypass -File "BlazorApp1/Clean-JobPlans.ps1"`
3. Type `yes` and press Enter
4. Wait for completion

**Time**: 10 seconds

---

### Method 3: SQL Script
1. Open SQL Server Management Studio or Azure Data Studio
2. Open file: `BlazorApp1/clean_job_plans_for_demo.sql`
3. Execute the script
4. Check results

**Time**: 15 seconds

---

## 📋 Complete Demo Workflow

### Before Presentation (One Time Setup)
```
1. Clean database (use any method above)
2. Verify tables are empty
3. Have Excel files ready on desktop
4. Open application in browser
5. Navigate to PPMs page
```

---

### Demo Flow 1: Quick Demo (5 minutes)

**Step 1: Show Empty State**
- Open any PPM work order
- Go to "Maintenance Steps" tab
- Show "No steps found"

**Step 2: Upload Demo File**
- Go to PPMs page
- Click "Upload Job Plan"
- Select `JobPlans_Demo.xlsx`
- Show success: "12 job plans imported"

**Step 3: Show Steps Loaded**
- Go back to work order
- Click "Load Job Plan Steps"
- Show steps appearing
- Check off a few steps

**Step 4: Generate New Work Order**
- Go to PPMs page
- Generate work orders
- Open new work order
- Show steps auto-attached

---

### Demo Flow 2: Full Demo with Multiple Uploads (15 minutes)

**Part 1: First Upload (Demo File)**
```
1. Clean database → Run CLEAN_FOR_DEMO.bat
2. Show empty state → Open work order, no steps
3. Show Excel format → Open JobPlans_Demo.xlsx
4. Upload demo file → 12 job plans, 51 steps
5. Verify upload → Check database or UI
6. Load steps → Click "Load Job Plan Steps"
7. Track steps → Check/uncheck boxes
```

**Part 2: Clean and Re-upload (Show Flexibility)**
```
1. Clean database → Run CLEAN_FOR_DEMO.bat again
2. Verify clean → Check job plans count = 0
3. Upload again → Same demo file
4. Show it works → Steps load successfully
```

**Part 3: Upload Complete Dataset**
```
1. Clean database → Run CLEAN_FOR_DEMO.bat
2. Upload complete → JobPlans_Complete_Export.xlsx
3. Show statistics → 328 job plans, 1,394 steps
4. Generate work orders → Auto-attached steps
5. Final verification → Everything works!
```

---

## 🎭 Presentation Scenarios

### Scenario A: Conservative Approach (Recommended)
**Timeline**: 15 minutes
**Uploads**: 2 times

```
1. Start clean
2. Upload demo file (show process)
3. Demonstrate features
4. Clean again (show it's repeatable)
5. Upload complete file (production ready)
6. Final demo
```

**Advantages**:
- Shows the process clearly
- Demonstrates repeatability
- Ends with production data
- Low risk

---

### Scenario B: Aggressive Approach (If Confident)
**Timeline**: 20 minutes
**Uploads**: 3 times

```
1. Start clean
2. Upload demo file
3. Show features
4. Clean and upload demo again (prove repeatability)
5. Show same features work
6. Clean and upload complete file
7. Final comprehensive demo
```

**Advantages**:
- Proves system is robust
- Shows flexibility
- Impresses with multiple uploads
- Demonstrates confidence

**Risks**:
- Takes more time
- More chances for errors
- May seem repetitive

---

### Scenario C: Quick Demo (If Time Limited)
**Timeline**: 10 minutes
**Uploads**: 1 time

```
1. Start clean
2. Upload complete file directly
3. Show all features
4. Done!
```

**Advantages**:
- Fast and efficient
- Shows final result
- Less risk

**Disadvantages**:
- Doesn't show the upload process clearly
- Less impressive

---

## 🔄 Quick Reference Commands

### Clean Database
```bash
# Easiest - Double-click this file
BlazorApp1/CLEAN_FOR_DEMO.bat

# Or run in PowerShell
sqlcmd -S localhost -d CafmDb -E -i "BlazorApp1/clean_job_plans_for_demo.sql"
```

### Verify Clean
```sql
SELECT COUNT(*) FROM JobPlans;        -- Should be 0
SELECT COUNT(*) FROM JobPlanSteps;    -- Should be 0
SELECT COUNT(*) FROM WorkOrderSteps;  -- Should be 0
```

### Verify Upload
```sql
-- After demo file (51 steps)
SELECT COUNT(*) FROM JobPlans;        -- Should be 12
SELECT COUNT(*) FROM JobPlanSteps;    -- Should be 51

-- After complete file (1,394 steps)
SELECT COUNT(*) FROM JobPlans;        -- Should be 328
SELECT COUNT(*) FROM JobPlanSteps;    -- Should be 1394
```

---

## ⚡ Quick Tips

### Before Each Upload
1. ✅ Clean database
2. ✅ Verify tables are empty
3. ✅ Close any open work order pages
4. ✅ Refresh browser if needed

### During Upload
1. ✅ Wait for success message
2. ✅ Check the count (12 or 328)
3. ✅ Don't click upload twice
4. ✅ If error, read the message

### After Upload
1. ✅ Verify in database (optional)
2. ✅ Test on work order
3. ✅ Show step tracking
4. ✅ Generate new work order

---

## 🎯 Recommended Workflow for Tomorrow

### Pre-Presentation (5 minutes before)
```
1. Run CLEAN_FOR_DEMO.bat
2. Verify tables are empty
3. Have both Excel files on desktop
4. Open application
5. Navigate to PPMs page
6. Take a deep breath 😊
```

### During Presentation (15 minutes)
```
Part 1: Introduction (2 min)
- Explain the feature
- Show the problem (no steps)

Part 2: Demo Upload (5 min)
- Show JobPlans_Demo.xlsx format
- Upload demo file
- Show success (12 job plans)
- Load steps on work order
- Demonstrate step tracking

Part 3: Clean & Re-upload (3 min)
- Run CLEAN_FOR_DEMO.bat (show it's easy)
- Verify clean
- Upload demo file again
- Show it works perfectly

Part 4: Production Upload (3 min)
- Run CLEAN_FOR_DEMO.bat
- Upload JobPlans_Complete_Export.xlsx
- Show success (328 job plans)
- Generate new work order
- Show auto-attached steps

Part 5: Q&A (2 min)
- Answer questions
- Show any additional features
```

---

## 🆘 Troubleshooting During Demo

### If Upload Fails
1. Read the error message
2. Common issues:
   - Asset doesn't exist → Show Assets table
   - Duplicate job plan → Need to clean first
   - Invalid frequency → Check Excel format
3. Run CLEAN_FOR_DEMO.bat
4. Try again

### If Clean Fails
1. Check database connection
2. Close any open work order pages
3. Try SQL script directly
4. Worst case: Manually delete from tables

### If Steps Don't Show
1. Verify upload was successful
2. Check work order has asset assigned
3. Click "Load Job Plan Steps" again
4. Refresh browser page

---

## 📊 Expected Results

### After Demo File Upload
- Job Plans: 12
- Job Plan Steps: 51
- Assets covered: 3
- Frequencies: All 4 (1M, 3M, 6M, 12M)

### After Complete File Upload
- Job Plans: 328
- Job Plan Steps: 1,394
- Assets covered: 82
- Frequencies: All 4 (1M, 3M, 6M, 12M)

---

## ✅ Final Checklist

### Files Ready
- [ ] CLEAN_FOR_DEMO.bat in BlazorApp1 folder
- [ ] JobPlans_Demo.xlsx on desktop
- [ ] JobPlans_Complete_Export.xlsx on desktop
- [ ] PRESENTATION_GUIDE.md open for reference

### System Ready
- [ ] Database is clean (run cleanup script)
- [ ] Application is running
- [ ] Browser is open to PPMs page
- [ ] No errors in console

### You're Ready
- [ ] Read PRESENTATION_GUIDE.md
- [ ] Practiced cleanup process
- [ ] Tested one upload
- [ ] Confident and prepared

---

## 🎉 You're All Set!

**Remember**:
- Clean before each upload: `CLEAN_FOR_DEMO.bat`
- Start with demo file: `JobPlans_Demo.xlsx`
- End with complete file: `JobPlans_Complete_Export.xlsx`
- Be confident - you know this system!

**Good luck tomorrow!** 🚀

---

**Quick Access**:
- Cleanup: `BlazorApp1/CLEAN_FOR_DEMO.bat`
- Demo File: `artifacts/JobPlans_Demo.xlsx`
- Complete File: `artifacts/JobPlans_Complete_Export.xlsx`
- Guide: `artifacts/PRESENTATION_GUIDE.md`

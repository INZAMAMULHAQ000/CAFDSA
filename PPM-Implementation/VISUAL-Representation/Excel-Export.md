OBJECTIVE:
Export Yearly PPM Schedule Matrix into Excel with same structure as UI.

====================================================
STEP 1 — TOOLING
====================================================

Use:

EPPlus or ClosedXML

====================================================
STEP 2 — CREATE SHEET STRUCTURE
====================================================

Columns:

[ S.No | Asset Name | Frequency | 48 Week Columns ]

Total columns = 3 + 48

====================================================
STEP 3 — HEADER ROWS (IMPORTANT)
====================================================

Create 3 header rows:

------------------------------------
ROW 1 → QUARTERS
------------------------------------

Merge cells:

Q1 → columns 4–15
Q2 → columns 16–27
Q3 → columns 28–39
Q4 → columns 40–51

------------------------------------
ROW 2 → MONTHS
------------------------------------

Each month spans 4 columns:

Jan → 4
Feb → 4
...
Dec → 4

------------------------------------
ROW 3 → WEEKS
------------------------------------

Repeat:

W1 W2 W3 W4 (for each month)

====================================================
STEP 4 — FILL DATA ROWS
====================================================

For each asset:

Column 1 → S.No  
Column 2 → Asset Name  
Column 3 → Frequency  

Columns 4–51 → Week cells

====================================================
STEP 5 — APPLY COLOR LOGIC
====================================================

For each cell:

IF Scheduled → Fill GREEN  
IF Upcoming → Fill YELLOW  
IF Missed → Fill RED  
IF Empty → No fill  

====================================================
STEP 6 — STYLING
====================================================

- Center align all cells
- Add borders
- Bold headers
- Auto-fit columns (except week cells → fixed width)

====================================================
STEP 7 — FREEZE PANES
====================================================

Freeze:

Top 3 rows + first 3 columns

====================================================
STEP 8 — EXPORT FILE
====================================================

File name:

PPM_Schedule_<Year>.xlsx

====================================================
EXPECTED RESULT
====================================================

Excel looks EXACTLY like UI:

Q1 → Jan → W1–W4 → colored cells

====================================================
IMPORTANT NOTES
====================================================

- Do NOT recompute logic → reuse matrix data
- Excel must be pure representation of UI
- Keep structure identical
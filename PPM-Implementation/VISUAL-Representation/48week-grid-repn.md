OBJECTIVE:
Build Yearly PPM Schedule Matrix for visual calendar (48-week grid).

====================================================
STEP 1 — CREATE VIEW MODEL
====================================================

Create class:

YearScheduleRowDto

Fields:

- AssetId
- AssetName
- Frequency
- Weeks (List<WeekCellDto>) → size = 48

------------------------------------

Create WeekCellDto:

- Month (1–12)
- WeekNumber (1–4)
- Date (actual run date)
- Status (Scheduled / Empty)

====================================================
STEP 2 — CREATE MATRIX SERVICE
====================================================

Create service:

PpmScheduleMatrixService

Method:

GenerateYearMatrix(int year)

====================================================
STEP 3 — FETCH DATA
====================================================

Inside service:

- Get all ACTIVE PpmPlans
- Include Asset details

====================================================
STEP 4 — GENERATE RUN DATES
====================================================

For each PpmPlan:

Loop:

currentDate = StartDate

WHILE currentDate.Year == selected year:

    ADD currentDate to list

    currentDate = Add interval:
        Monthly → AddMonths(interval)
        Weekly → AddDays(7 * interval)
        Daily → AddDays(interval)

====================================================
STEP 5 — MAP DATE → WEEK SLOT
====================================================

For each run date:

month = currentDate.Month

week = CEILING(currentDate.Day / 7.0)

IF week > 4 → week = 4

----------------------------------------------------

Calculate index:

index = (month - 1) * 4 + (week - 1)

→ This gives 0–47

====================================================
STEP 6 — BUILD 48-WEEK GRID
====================================================

Initialize:

weeks = List of 48 cells (empty)

For each calculated index:

weeks[index] =

    Status = "Scheduled"
    Date = currentDate

====================================================
STEP 7 — BUILD FINAL ROW
====================================================

For each asset:

Create:

YearScheduleRowDto

- AssetName
- Frequency
- Weeks (48 cells)

====================================================
STEP 8 — RETURN DATA
====================================================

Return List<YearScheduleRowDto>

====================================================
STEP 9 — UI GRID (BASIC FIRST)
====================================================

Render table:

Rows → Assets  
Columns → 48 weeks  

For each cell:

IF Scheduled → show green block  
ELSE → empty

NO styling complexity yet

====================================================
EXPECTED RESULT
====================================================

For 1 asset:

[ ][ ][🟢][ ] [ ][ ][ ][ ] ... (48 slots)

Correctly mapped across months

====================================================
IMPORTANT NOTES
====================================================

- Ignore colors like yellow/red for now
- Ignore Excel for now
- Focus ONLY on correct placement
- Validate with 1 asset first
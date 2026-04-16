Implement Bulk PPM Excel Validation Engine using strict code-based matching.

---------------------------------------
OBJECTIVE
---------------------------------------

Validate uploaded Excel data against existing database hierarchy and assets.

Only allow execution when ALL rows are valid.

---------------------------------------
STEP 1 — CREATE DTO
---------------------------------------

Create BulkPpmDto:

- LocationCode
- BuildingCode
- FloorCode
- RoomCode
- AssetCode
- Frequency
- StartDate

---------------------------------------
STEP 2 — PARSE EXCEL
---------------------------------------

- Read Excel file
- Map rows into BulkPpmDto list

---------------------------------------
STEP 3 — VALIDATION FUNCTION
---------------------------------------

Create method:

ValidateRow(BulkPpmDto row)

---------------------------------------
VALIDATION LOGIC
---------------------------------------

1. Find Location by LocationCode
   IF NOT FOUND → return Invalid("Invalid Location")

2. Find Building WHERE:
      BuildingCode = row.BuildingCode
      AND LocationId = FoundLocation.Id
   IF NOT FOUND → return Invalid("Invalid Building")

3. Find Floor WHERE:
      FloorCode = row.FloorCode
      AND BuildingId = FoundBuilding.Id
   IF NOT FOUND → return Invalid("Invalid Floor")

4. Find Room WHERE:
      RoomCode = row.RoomCode
      AND FloorId = FoundFloor.Id
   IF NOT FOUND → return Invalid("Invalid Room")

5. Find Asset WHERE:
      AssetCode = row.AssetCode
      AND RoomId = FoundRoom.Id
   IF NOT FOUND → return Invalid("Invalid Asset")

6. IF all pass → return Valid

---------------------------------------
STEP 4 — RESULT MODEL
---------------------------------------

Return:

- RowNumber
- Status (Valid / Invalid)
- ErrorMessage

---------------------------------------
STEP 5 — UI GRID
---------------------------------------

Display:

- All rows
- Status column:
    🟢 Valid
    🔴 Invalid
- Error message per row

---------------------------------------
STEP 6 — SUMMARY PANEL
---------------------------------------

Show:

- Total Rows
- Valid Count
- Invalid Count

---------------------------------------
STEP 7 — EXECUTION CONTROL
---------------------------------------

IF InvalidCount > 0:
    Disable "Create PPM"

ELSE:
    Enable "Create PPM"

---------------------------------------
EXPECTED RESULT
---------------------------------------

- User uploads Excel
- System validates instantly
- Clear visual feedback
- No wrong data allowed
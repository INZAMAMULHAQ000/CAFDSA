| Row | Asset Name | Asset Code | Type | Tag | Frequency | Start Date | Status |
| --- | ---------- | ---------- | ---- | --- | --------- | ---------- | ------ |



is the exact extraction display i need in UI of the PPM bulk entry screen.. 

if any column is missing or mismatched give proper error pop-up and prevent the user from proceeding to the next step..
--------------------------------------------------------------------------------


Fix Bulk PPM Preview Grid to include full Excel column mapping.

---------------------------------------
OBJECTIVE
---------------------------------------

Ensure all Excel columns are correctly mapped and displayed in UI,
especially Start Date which is critical for scheduling.

---------------------------------------
ISSUE TO FIX
---------------------------------------

Currently missing:
- Start Date column in preview grid

Also ensure:
- Asset Type and Asset Tag are shown separately (not merged incorrectly)

---------------------------------------
PHASE 1 FIX — DATA MAPPING
---------------------------------------

Ensure DTO contains:

- AssetName
- AssetCode
- AssetType
- AssetTag
- Frequency
- StartDate (DateTime)

---------------------------------------
PHASE 2 FIX — UI GRID UPDATE
---------------------------------------

Update preview table to include ALL columns:

Final Grid Columns:

| Row | Asset Name | Asset Code | Asset Type | Asset Tag | Frequency | Start Date | Status |

---------------------------------------
PHASE 3 — START DATE HANDLING
---------------------------------------

- Convert Excel date properly to DateTime
- Format in UI as:

  dd-MMM-yyyy
  Example: 02-May-2026

---------------------------------------
PHASE 4 — VALID DISPLAY RULES
---------------------------------------

- Do NOT hide Start Date
- Do NOT transform Start Date silently
- Show exactly what user uploaded

---------------------------------------
PHASE 5 — VISUAL CONSISTENCY
---------------------------------------

- Keep your current styling (badges, clean UI ✅)
- Frequency can stay as:
    1M / 3M / 6M / 12M badge
- Status column stays:
    "Ready to Import"

---------------------------------------
VALIDATION CHECK (MANDATORY)
---------------------------------------

After fix, confirm:

- Start Date visible for ALL rows
- Values match Excel exactly
- No column shifting
- Row count matches Excel

---------------------------------------
EXPECTED RESULT
---------------------------------------

User uploads Excel →
Sees FULL data preview →
Can verify before processing →
System is safe for next phase

---------------------------------------
DO NOT
---------------------------------------

- Do NOT proceed to DB insert yet
- Do NOT skip Start Date
- Do NOT merge Asset Type & Tag incorrectly
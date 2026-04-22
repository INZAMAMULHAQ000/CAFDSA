OBJECTIVE:
Display Job Plans and their Steps in UI (read-only view).

====================================================
STEP 1 — API ENDPOINT
====================================================

Create API:

GET /api/ppm/{ppmId}/jobplan

Response:

{
  "ppmId": 2791,
  "assetName": "FCU",
  "frequency": "3M",
  "jobPlan": {
      "jobPlanId": 7,
      "steps": [
          { "stepNumber": 1, "description": "Clean filter" },
          { "stepNumber": 2, "description": "Check motor" }
      ]
  }
}

----------------------------------------------------
IMPORTANT:
----------------------------------------------------

- Order steps by StepNumber
- Return empty if no job plan exists

====================================================
STEP 2 — UPDATE PPM GRID UI
====================================================

Add new column:

"Job Plan"

Display:

- If exists → "View Steps (X)"
- If not → "No Job Plan"

Example:

[ View Steps (10) ]

====================================================
STEP 3 — STEP VIEW (MODAL / EXPAND)
====================================================

On click "View Steps":

Open:

Modal or Expand Row

Show:

------------------------------------
Job Plan Steps:
------------------------------------

1. Clean filter
2. Check motor
3. Inspect coil
...

----------------------------------------------------
UI RULES:
----------------------------------------------------

- Steps must be sorted
- Clean numbering
- Scroll if > 10 steps

====================================================
STEP 4 — READ-ONLY MODE
====================================================

IMPORTANT:

- No editing
- No delete
- No reorder

👉 This phase is ONLY for visibility

====================================================
STEP 5 — EMPTY STATE
====================================================

If no job plan:

Show:

"No Job Plan Configured"

====================================================
STEP 6 — PERFORMANCE
====================================================

DO NOT load all steps initially

Use:

Lazy loading → fetch when clicked

====================================================
EXPECTED RESULT
====================================================

PPM Grid:

Asset | Frequency | Job Plan
FCU   | 3M        | View Steps (10)

Click →

Modal opens:

1. Clean filter  
2. Check motor  
3. Inspect coil  

====================================================
IMPORTANT NOTES
====================================================

- Do NOT modify JobPlan here
- Do NOT connect to WO yet
- Focus only on display clarity
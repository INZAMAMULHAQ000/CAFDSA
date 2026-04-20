OBJECTIVE:
Enhance schedule matrix with status-based color logic.

====================================================
STEP 1 — EXTEND WeekCellDto
====================================================

Update:

WeekCellDto:

- Month
- WeekNumber
- Date
- Status

Status values:

- "Scheduled"
- "Upcoming"
- "Missed"
- "Empty"

====================================================
STEP 2 — DEFINE STATUS RULES
====================================================

Given:

Today = current date

------------------------------------
RULES:
------------------------------------

IF no date:
    Status = "Empty"

IF date > Today:
    Status = "Scheduled"

IF date is within next 7 days:
    Status = "Upcoming"

IF date < Today:
    Status = "Missed"

====================================================
STEP 3 — APPLY DURING MATRIX BUILD
====================================================

When assigning cell:

IF has run date:

    IF date < today:
        Status = "Missed"

    ELSE IF date <= today + 7 days:
        Status = "Upcoming"

    ELSE:
        Status = "Scheduled"

====================================================
STEP 4 — UI COLOR MAPPING
====================================================

Map:

Scheduled → GREEN  
Upcoming → YELLOW  
Missed → RED  
Empty → transparent  

====================================================
STEP 5 — LEGEND (IMPORTANT)
====================================================

Add legend on top/right:

🟢 Scheduled  
🟡 Upcoming  
🔴 Missed  

====================================================
EXPECTED RESULT
====================================================

Grid now shows:

Past → 🔴  
Near → 🟡  
Future → 🟢  

====================================================
IMPORTANT NOTES
====================================================

- Do NOT connect with Work Orders yet
- This is purely date-based simulation
- Keep logic simple and predictable
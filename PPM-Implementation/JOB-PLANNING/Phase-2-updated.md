OBJECTIVE:
Upload Job Plan Excel and attach steps to EXISTING PPMs only.

====================================================
STEP 1 — DTO (NO CHANGE)
====================================================

BulkJobPlanDto:

- AssetCode
- Frequency (1M / 3M / 6M / 12M)
- StepNumber
- StepDescription

====================================================
STEP 2 — PARSE EXCEL
====================================================

- Read all rows
- Convert to List<BulkJobPlanDto>

====================================================
STEP 3 — GROUPING (SAME AS BEFORE)
====================================================

Group by:

AssetCode + Frequency

Each group = One JobPlan

====================================================
STEP 4 — VALIDATION (UPDATED LOGIC)
====================================================

For each group:

------------------------------------
1. Asset must exist
------------------------------------

Find Asset by AssetCode

IF NOT FOUND → Reject group ❌

------------------------------------
2. PPM MUST EXIST (CRITICAL CHANGE)
------------------------------------

Find PPM by:

AssetId + Frequency

IF NOT FOUND → Reject group ❌

(ERROR: "PPM not found for Asset + Frequency")

------------------------------------
3. Prevent duplicate JobPlan
------------------------------------

Check:

IF JobPlan already exists for this PPM

→ Reject group ❌

(ERROR: "Job Plan already exists")

------------------------------------
4. Step validation (same)
------------------------------------

- StepNumbers unique
- StepNumbers start from 1
- No gaps (1,2,3...)

IF invalid → Reject ❌

------------------------------------
5. Empty step check
------------------------------------

IF StepDescription empty → Reject ❌

====================================================
STEP 5 — TRANSACTION
====================================================

BEGIN TRANSACTION

====================================================
STEP 6 — INSERT LOGIC (UPDATED)
====================================================

For each valid group:

------------------------------------
1. Get existing PPM
------------------------------------

(PpmPlanId already found)

------------------------------------
2. Create JobPlan
------------------------------------

Insert:

- PpmPlanId

------------------------------------
3. Insert Steps
------------------------------------

For each row:

Insert into JobPlanSteps:

- JobPlanId
- StepNumber
- Description

====================================================
STEP 7 — ERROR HANDLING
====================================================

IF any group fails:

→ Rollback ENTIRE transaction

(No partial job plans allowed)

====================================================
STEP 8 — RESPONSE MODEL
====================================================

Return:

- Total Groups
- Success Count
- Failed Groups
- Error messages

====================================================
EXPECTED RESULT
====================================================

IF PPM exists:

→ JobPlan created  
→ Steps inserted  

IF PPM missing:

→ Entire group rejected  

====================================================
IMPORTANT RULES
====================================================

❌ Do NOT create PPM here  
❌ Do NOT touch hierarchy  
❌ Only attach JobPlan  

====================================================
UI INTEGRATION
====================================================

Add separate button:

[ Upload Job Plan ]

This calls:

JobPlanningService.ProcessBulkJobPlansAsync()
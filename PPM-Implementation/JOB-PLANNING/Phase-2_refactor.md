OBJECTIVE:
Upload Job Plan Excel and store JobPlans based on Asset + Frequency.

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
STEP 3 — GROUPING (CRITICAL)
====================================================

Group by:

AssetCode + Frequency

Each group = One JobPlan

====================================================
STEP 4 — VALIDATION (UPDATED)
====================================================

For each group:

------------------------------------
1. Asset must exist
------------------------------------

Find Asset by AssetCode

IF NOT FOUND → Reject group ❌

------------------------------------
2. Prevent duplicate JobPlan
------------------------------------

Check:

IF JobPlan exists for:
    AssetId + Frequency

→ Reject group ❌

(ERROR: "Job Plan already exists for this Asset + Frequency")

------------------------------------
3. Frequency validation
------------------------------------

Allow only:

1M, 3M, 6M, 12M

IF invalid → Reject ❌

------------------------------------
4. Step validation
------------------------------------

- StepNumbers must be unique
- Must start from 1
- Must be continuous (1,2,3...)

IF invalid → Reject ❌

------------------------------------
5. Empty step check
------------------------------------

IF StepDescription is empty → Reject ❌

====================================================
STEP 5 — TRANSACTION
====================================================

BEGIN TRANSACTION

====================================================
STEP 6 — INSERT LOGIC
====================================================

For each valid group:

------------------------------------
1. Create JobPlan
------------------------------------

Insert into JobPlans:

- AssetId
- Frequency
- CreatedAt

------------------------------------
2. Insert Steps
------------------------------------

For each row in group:

Insert into JobPlanSteps:

- JobPlanId
- StepNumber
- Description

====================================================
STEP 7 — ERROR HANDLING
====================================================

IF any group fails:

→ Rollback ENTIRE transaction

(No partial inserts allowed)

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

Excel:

FCU001 | 3M | 1 | Clean filter
FCU001 | 3M | 2 | Check motor

→ 1 JobPlan created  
→ 2 Steps inserted  

(No PPM created)

====================================================
UI INTEGRATION
====================================================

Button:

[ Upload Job Plan ]

Triggers:

JobPlanningService.ProcessBulkJobPlansAsync()

====================================================
IMPORTANT RULES
====================================================

❌ Do NOT check PPM  
❌ Do NOT create PPM  
❌ Only depend on Asset  

====================================================
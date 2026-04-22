OBJECTIVE:
Process Excel rows and group them into:
1 PPM + 1 JobPlan + multiple JobPlanSteps

====================================================
STEP 1 — UPDATE DTO
====================================================

Create DTO:

BulkJobPlanDto

Fields:

- AssetCode
- Frequency (1M / 3M / 6M / 12M)
- StepNumber
- StepDescription

====================================================
STEP 2 — PARSE EXCEL
====================================================

- Read all rows
- Map into List<BulkJobPlanDto>

====================================================
STEP 3 — GROUPING LOGIC (CRITICAL)
====================================================

Group data:

GroupBy:

AssetCode + Frequency

Example:

Key: (FCU001, 3M)

Each group contains multiple steps

====================================================
STEP 4 — VALIDATION (PER GROUP)
====================================================

For each group:

------------------------------------
1. Asset must exist
------------------------------------

Find Asset by AssetCode

IF not found → mark group invalid

------------------------------------
2. Frequency uniqueness
------------------------------------

Check:

IF PPM already exists for:
    AssetId + Frequency

→ Reject group

------------------------------------
3. Step validation
------------------------------------

- StepNumbers must be unique
- StepNumbers must start from 1
- No missing sequence (1,2,3...)

IF invalid → Reject group

------------------------------------
4. Empty step check
------------------------------------

IF StepDescription is null/empty → Reject

====================================================
STEP 5 — TRANSACTION START
====================================================

BEGIN TRANSACTION

====================================================
STEP 6 — INSERT LOGIC (PER GROUP)
====================================================

For each valid group:

------------------------------------
1. Create PPM Plan
------------------------------------

Insert into PpmPlans:

- AssetId
- Frequency
- StartDate (can be default or from config)
- NextRunDate

------------------------------------
2. Create JobPlan
------------------------------------

Insert into JobPlans:

- PpmPlanId

------------------------------------
3. Insert Steps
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
- Error messages per group

====================================================
EXPECTED RESULT
====================================================

Excel:

3 rows (same asset + freq)

→ 1 PPM created  
→ 1 JobPlan created  
→ 3 Steps inserted  

====================================================
IMPORTANT NOTES
====================================================

- DO NOT create PPM per row ❌
- MUST group first ✅
- Transaction is mandatory 🔥
OBJECTIVE:
When creating Work Orders, automatically attach JobPlan steps based on Asset + Frequency.

====================================================
STEP 1 — IDENTIFY WO CREATION POINT
====================================================

Locate:

Your existing Work Order creation logic

(e.g., CreateWorkOrders / GenerateWO / Scheduler)

====================================================
STEP 2 — FETCH JOB PLAN
====================================================

For each WO being created:

Get:

- AssetId
- Frequency

Then:

SELECT * FROM JobPlans
WHERE AssetId = @AssetId
AND Frequency = @Frequency

----------------------------------------------------
IF NOT FOUND:
----------------------------------------------------

→ Continue WO creation WITHOUT steps (allowed)

====================================================
STEP 3 — FETCH JOB PLAN STEPS
====================================================

IF JobPlan exists:

SELECT * FROM JobPlanSteps
WHERE JobPlanId = @JobPlanId
ORDER BY StepNumber

====================================================
STEP 4 — INSERT INTO WorkOrderSteps
====================================================

For each step:

INSERT INTO WorkOrderSteps:

- WorkOrderId
- StepNumber
- Description
- Status = 'Pending'

====================================================
STEP 5 — WRAP IN TRANSACTION
====================================================

WO creation + Step insertion must be in SAME transaction

IF failure:

→ rollback everything

====================================================
STEP 6 — NO LIVE LINK (IMPORTANT)
====================================================

DO NOT reference JobPlanSteps directly

👉 Always COPY into WorkOrderSteps

(This is snapshot behavior)

====================================================
STEP 7 — PERFORMANCE
====================================================

- Fetch JobPlan once per WO
- Bulk insert steps if possible

====================================================
EXPECTED RESULT
====================================================

WO created:

WorkOrder:
FCU001 - 3M

WorkOrderSteps:

1. Clean filter       [Pending]
2. Check motor        [Pending]
3. Inspect coil       [Pending]

====================================================
EDGE CASES
====================================================

1. No JobPlan:
   → WO still created (no steps)

2. Multiple WOs:
   → Each gets its own copy of steps

3. Future edits:
   → Do NOT affect existing WOs

====================================================
DO NOT
====================================================

❌ Do NOT link WO directly to JobPlanSteps  
❌ Do NOT skip step copy  
❌ Do NOT break existing WO logic  
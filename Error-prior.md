OBJECTIVE:
Fix the LoC (Location of Work / Work Stage) behavior so that SLA triggers correctly and ONLY once per stage.

---

STEP 1: STANDARDIZE LoC VALUES

Ensure the LoC dropdown ONLY uses these fixed values:

- Assigned
- In Route
- On Site
- Work Started
- Work Completed

Do NOT allow free text input.
Do NOT use old/invalid values in UI.

---

STEP 2: UPDATE DATABASE LOGIC (NO TABLE DROP)

Do NOT delete tables.
Do NOT reseed database.

Only ensure WorkOrder has these nullable fields:

- AttendActualTime (DateTime, nullable)
- RespondActualTime (already exists)
- ResolveActualTime (already exists or to be added later)

---

STEP 3: IMPLEMENT LoC UPDATE LOGIC

When Resource updates LoC:

Pseudo-code:

IF (LoC == "On Site" AND AttendActualTime IS NULL)
{
    AttendActualTime = CURRENT SYSTEM TIME
    SAVE to database
}

---

STEP 4: PREVENT MULTIPLE TRIGGERS

Add protection:

IF (AttendActualTime IS NOT NULL)
{
    DO NOT update again
    DO NOT overwrite existing time
}

---

STEP 5: DO NOT LINK RESOLUTION TO LoC

IMPORTANT:

Do NOT trigger resolution SLA using:
- "Work Completed" LoC

Instead, resolution should be handled ONLY when:

WorkOrder.Status == "Completed"

---

STEP 6: BACKEND IMPLEMENTATION (C# EXAMPLE)

Inside your LoC update method:

--------------------------------------------------

public async Task UpdateLoC(int workOrderId, string newLoc)
{
    var wo = await _context.WorkOrders.FindAsync(workOrderId);

    if (wo == null) return;

    wo.CurrentLoC = newLoc;

    // Attend SLA trigger
    if (newLoc == "On Site" && wo.AttendActualTime == null)
    {
        wo.AttendActualTime = DateTime.UtcNow;
    }

    await _context.SaveChangesAsync();
}

--------------------------------------------------

---

STEP 7: UI BEHAVIOR

- LoC dropdown should be controlled (no manual typing)
- On change → call API immediately
- No refresh required
- No duplicate calls

---

STEP 8: TEST CASE (MANDATORY)

1. Assign WorkOrder
2. Login as Resource
3. Change LoC step by step:

Assigned → In Route → On Site

EXPECTED RESULT:

- AttendActualTime is set ONLY when "On Site" is selected
- Changing again does NOTHING
- No duplicate timestamps

---

FINAL RULES:

- SLA must trigger ONLY from events, not every update
- LoC is ONLY used for Attend trigger (On Site)
- System must be idempotent (no repeated triggers)
- Keep current DB intact (no destructive changes)

# SLA ENGINE - QUICK TESTING GUIDE

## 🚀 QUICK START

### 1. Database Setup (One-Time)
```bash
# Run these SQL scripts in order:
1. BlazorApp1/create_sla_priority_config.sql
2. BlazorApp1/alter_workorder_add_sla_fields.sql
```

### 2. Start Application
```bash
dotnet run
```
The DevDataSeeder will automatically seed SLA configurations on startup.

---

## 🧪 TEST SCENARIOS

### ✅ Test 1: P1 Critical (5min/10min/60min)

**Steps:**
1. Login as admin
2. Create new work order
3. Set Priority = "P1"
4. Save work order
5. Assign to a resource (e.g., "tech1")

**Expected Results:**
- ✓ AssignedTime is set to NOW
- ✓ RespondDueTime = NOW + 5 minutes
- ✓ AttendDueTime = NOW + 10 minutes
- ✓ ResolveDueTime = NOW + 60 minutes
- ✓ Right sidebar shows all three timers counting down
- ✓ All timers show GREEN background initially
- ✓ All statuses show "PENDING"

**Test RESPOND:**
- Login as "tech1"
- Open the work order
- Click "Accept" button (if implemented)
- ✓ RespondActualTime is recorded
- ✓ RespondStatus = "OK" (if within 5 min) or "BREACHED" (if after 5 min)

**Test ATTEND:**
- Change Level of Completion to "On Site"
- ✓ AttendActualTime is recorded
- ✓ AttendStatus = "OK" or "BREACHED"

**Test RESOLVE:**
- Mark work order as "Completed"
- ✓ ResolveActualTime is recorded
- ✓ ResolveStatus = "OK" or "BREACHED"

---

### ✅ Test 2: P4 Low Priority (24hr/48hr/NO RESOLVE)

**Steps:**
1. Create work order with Priority = "P4"
2. Assign to resource

**Expected Results:**
- ✓ RespondDueTime = NOW + 24 hours (1440 min)
- ✓ AttendDueTime = NOW + 48 hours (2880 min)
- ✓ ResolveDueTime = NULL
- ✓ Only 2 timers shown (Respond, Attend)
- ✓ No Resolve timer or status

---

### ✅ Test 3: Timer Color Changes

**Steps:**
1. Create P1 work order
2. Assign resource
3. Watch the Respond timer

**Expected Results:**
- ✓ Minutes 0-4: GREEN background (#d1fae5)
- ✓ Minute 4-5 (last 20%): ORANGE background (#fed7aa)
- ✓ After 5 minutes: RED background (#fee2e2)
- ✓ Timer shows negative time: "-00:01:30"

---

### ✅ Test 4: No Assignment = No SLA

**Steps:**
1. Create work order
2. Do NOT assign resource
3. Open work order

**Expected Results:**
- ✓ SLA sidebar shows "SLA Not Started" message
- ✓ No timers displayed
- ✓ No SLA status shown

---

### ✅ Test 5: Idempotency

**Steps:**
1. Create and assign P1 work order
2. Click "Accept" button 3 times
3. Check database

**Expected Results:**
- ✓ RespondActualTime recorded only once
- ✓ RespondStatus doesn't change after first record
- ✓ No duplicate events

---

## 📊 VERIFICATION CHECKLIST

### Database Verification
```sql
-- Check SLA configurations
SELECT * FROM SLAPriorityConfig;

-- Check work order SLA fields
SELECT 
    Id, TaskNumber, Priority,
    AssignedTime, 
    RespondDueTime, AttendDueTime, ResolveDueTime,
    RespondActualTime, AttendActualTime, ResolveActualTime,
    RespondStatus, AttendStatus, ResolveStatus
FROM dbo.WorkOrders
WHERE Id = [YOUR_WORK_ORDER_ID];
```

### UI Verification
- [ ] SLA sidebar visible on right side
- [ ] Timeline section shows all timestamps
- [ ] SLA Configuration section shows priority rules
- [ ] Live Timers section shows countdown
- [ ] SLA Status section shows OK/BREACHED/PENDING
- [ ] Timers update every second
- [ ] Colors change based on remaining time

---

## 🐛 COMMON ISSUES

### Issue: SLA sidebar not showing
**Fix:** Ensure SLASidebar component is added to TaskDetail.razor layout

### Issue: Timers not updating
**Fix:** Check that `_slaTimer` is initialized in OnInitializedAsync()

### Issue: SLA not starting on assignment
**Fix:** Verify InitializeSLAOnAssignment() is called in SelectAssignee()

### Issue: Database errors
**Fix:** Run both SQL scripts and restart application

---

## 📈 EXPECTED SLA TIMES

| Priority | Respond | Attend | Resolve |
|----------|---------|--------|---------|
| P1       | 5 min   | 10 min | 60 min  |
| P2       | 30 min  | 1 hr   | 3 hr    |
| P3       | 3 hr    | 6 hr   | 24 hr   |
| P4       | 24 hr   | 48 hr  | N/A     |

---

## 🎯 SUCCESS CRITERIA

Your SLA engine is working correctly if:

1. ✅ SLA starts ONLY when resource is assigned
2. ✅ All three timers count down in real-time
3. ✅ Timer colors change at 20% threshold
4. ✅ RESPOND event records on Accept
5. ✅ ATTEND event records on LoC = "On Site"
6. ✅ RESOLVE event records on Status = "Completed"
7. ✅ Status shows OK if within SLA, BREACHED if exceeded
8. ✅ P4 has no Resolve SLA
9. ✅ Events are idempotent (only trigger once)
10. ✅ SLA sidebar displays all information correctly

---

## 📞 NEXT STEPS

After successful testing:

1. **Review Implementation**: Check SLA_ENGINE_IMPLEMENTATION.md for full details
2. **Integrate UI**: Add Accept button and LoC change handlers to TaskDetail.razor
3. **Add Notifications**: Implement breach alerts
4. **Create Reports**: Build SLA performance dashboard
5. **Configure Per-Contract**: Extend to support contract-specific SLA rules

---

## 💡 TIPS

- Use P1 priority for quick testing (5 min respond time)
- Use browser DevTools to verify timer updates
- Check database directly to confirm SLA fields are populated
- Test with multiple resources to verify isolation
- Test edge cases: assignment before creation, multiple assignments, etc.

---

**Happy Testing! 🎉**

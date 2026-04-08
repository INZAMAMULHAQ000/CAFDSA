# SLA Tracking Fix - Testing Guide

## What Was Fixed

The SLA tracking system was failing because:
1. Priority values were stored as names ("High") instead of codes ("P2")
2. SLA configuration lookup requires priority codes (P1, P2, P3, P4)
3. SLA wasn't initializing properly when creating new work orders with assigned resources

## Changes Made

### 1. Priority Storage
- Changed from storing priority NAME ("High") to priority CODE ("P2")
- Updated `SelectPriority()` to store `p.Code` instead of `p.Name`
- Updated `SetPriorityFromLookup()` to store `code` instead of `description`
- Added `GetPriorityDisplay()` helper to show "P2 - High" format in UI

### 2. SLA Initialization on New Work Orders
- Fixed `HandleSave()` to properly initialize SLA when creating new work orders
- SLA now initializes AFTER the work order is saved (so it has an ID)
- Properly reloads SLA fields and config after initialization

### 3. SLA Sidebar Display
- Updated "Resolve" display to show "As per LOC" for P4 priority (which has no resolve SLA)
- Sidebar now shows SLA configuration immediately when priority is selected

## Database Migration Required

Run this script to update existing work orders:
```sql
-- File: migrate_priority_to_codes.sql
UPDATE WorkOrders SET Priority = 'P1' WHERE Priority IN ('Critical', 'critical', 'CRITICAL');
UPDATE WorkOrders SET Priority = 'P2' WHERE Priority IN ('High', 'high', 'HIGH');
UPDATE WorkOrders SET Priority = 'P3' WHERE Priority IN ('Medium', 'medium', 'MEDIUM');
UPDATE WorkOrders SET Priority = 'P4' WHERE Priority IN ('Low', 'low', 'LOW');
```

## Testing Steps

### Test 1: Create New Work Order with Priority and Assignment

1. Open HelpDesk page
2. Click "Create New Work Order"
3. Fill in required fields:
   - Service Type: Select any
   - Reporter: Select any
   - Building: Select any
   - Description: Enter test description
4. **Select Priority**: Type "High" or "P2" and select from dropdown
   - ✅ VERIFY: Right sidebar shows "SLA Configuration (P2)" section
   - ✅ VERIFY: Shows Respond: 30 min, Attend: 60 min, Resolve: 180 min
5. **Assign Resource**: Click "Assign to:" dropdown and select a resource
   - ✅ VERIFY: Sidebar still shows "SLA Not Started" (because WO not saved yet)
6. **Save Work Order**: Click save button
   - ✅ VERIFY: Success message appears
   - ✅ VERIFY: Sidebar now shows "Live Timers" section
   - ✅ VERIFY: Three timers appear: RESPOND, ATTEND, RESOLVE
   - ✅ VERIFY: All timers are counting down in real-time (HH:MM:SS format)
   - ✅ VERIFY: "Assigned" time is populated in Timeline section

### Test 2: Assign Resource to Existing Work Order

1. Open an existing work order that has:
   - Priority set (e.g., P2)
   - NO assigned resource
2. **Assign Resource**: Click "Assign to:" dropdown and select a resource
   - ✅ VERIFY: Sidebar immediately shows "Live Timers" section
   - ✅ VERIFY: Three timers start counting down
   - ✅ VERIFY: "Assigned" time is set to current time

### Test 3: Priority Selection Shows SLA Config

1. Create new work order or edit existing
2. **Select P1 (Critical)**:
   - ✅ VERIFY: Sidebar shows "SLA Configuration (P1)"
   - ✅ VERIFY: Respond: 5 min, Attend: 10 min, Resolve: 60 min
3. **Change to P2 (High)**:
   - ✅ VERIFY: Sidebar updates to "SLA Configuration (P2)"
   - ✅ VERIFY: Respond: 30 min, Attend: 60 min, Resolve: 180 min
4. **Change to P3 (Medium)**:
   - ✅ VERIFY: Sidebar shows "SLA Configuration (P3)"
   - ✅ VERIFY: Respond: 180 min, Attend: 360 min, Resolve: 1440 min
5. **Change to P4 (Low)**:
   - ✅ VERIFY: Sidebar shows "SLA Configuration (P4)"
   - ✅ VERIFY: Respond: 1440 min, Attend: 2880 min, Resolve: "As per LOC"

### Test 4: SLA Timer Behavior

1. Create and assign a work order with P2 priority
2. **Timeline Section**:
   - ✅ VERIFY: "Reported" shows time when window opened
   - ✅ VERIFY: "Created" shows time when form was submitted
   - ✅ VERIFY: "Assigned" shows time when resource was assigned
   - ✅ VERIFY: "Current Time" updates every second
3. **Live Timers**:
   - ✅ VERIFY: All three timers (RESPOND, ATTEND, RESOLVE) count down
   - ✅ VERIFY: Timer format is HH:MM:SS
   - ✅ VERIFY: Timer background is green when >20% time remaining
   - ✅ VERIFY: Timer background turns orange when <20% time remaining
   - ✅ VERIFY: Timer background turns red when time expires
   - ✅ VERIFY: Expired timers show negative time (e.g., -00:05:23)

### Test 5: SLA Event Triggers

1. Create and assign work order with P2 priority
2. **Respond Event**: 
   - Resource accepts the work order (changes LoC from "Assigned" to any other value)
   - ✅ VERIFY: RESPOND timer stops
   - ✅ VERIFY: Shows "✓ DONE" instead of countdown
   - ✅ VERIFY: Status shows "OK" if within time, "BREACHED" if over
3. **Attend Event**:
   - Resource changes LoC to "On Site"
   - ✅ VERIFY: ATTEND timer stops
   - ✅ VERIFY: Shows "✓ DONE"
   - ✅ VERIFY: Status shows "OK" or "BREACHED"
4. **Resolve Event**:
   - Resource changes LoC to "Work Completed" (100%)
   - ✅ VERIFY: RESOLVE timer stops
   - ✅ VERIFY: Shows "✓ DONE"
   - ✅ VERIFY: Status shows "OK" or "BREACHED"

### Test 6: Priority Display Format

1. Open any work order
2. Look at Priority field
   - ✅ VERIFY: Shows format "P2 - High" (not just "High")
   - ✅ VERIFY: Autocomplete dropdown shows "P1 - Critical", "P2 - High", etc.

## Expected SLA Times

| Priority | Respond Time | Attend Time | Resolution Time |
|----------|--------------|-------------|-----------------|
| P1 (Critical) | 5 minutes | 10 minutes | 1 hour (60 min) |
| P2 (High) | 30 minutes | 1 hour (60 min) | 3 hours (180 min) |
| P3 (Medium) | 3 hours (180 min) | 6 hours (360 min) | 24 hours (1440 min) |
| P4 (Low) | 24 hours (1440 min) | 48 hours (2880 min) | As per LOC (no fixed time) |

## Common Issues and Solutions

### Issue: Sidebar shows "SLA Not Started" even with priority selected
**Solution**: This is correct behavior. SLA only starts when a resource is ASSIGNED and the work order is SAVED.

### Issue: Timers not counting down
**Solution**: 
1. Check that work order has been saved (has an ID)
2. Check that resource is assigned
3. Check that priority is set to valid code (P1, P2, P3, P4)
4. Refresh the page

### Issue: SLA Configuration not showing
**Solution**:
1. Run the SLA migration script: `SLA_MIGRATION_COMPLETE.sql`
2. Verify SLAPriorityConfig table has data
3. Check that priority is set to valid code (P1, P2, P3, P4)

### Issue: Old work orders show "High" instead of "P2"
**Solution**: Run the migration script `migrate_priority_to_codes.sql`

## Files Modified

1. `BlazorApp1/Components/Pages/TaskDetail.razor`
   - Fixed `HandleSave()` to initialize SLA on new work orders
   - Updated `SelectPriority()` to store code instead of name
   - Updated `SetPriorityFromLookup()` to store code
   - Added `GetPriorityDisplay()` helper method
   - Updated priority input field to use display helper

2. `BlazorApp1/Components/Controls/SLASidebar.razor`
   - Updated Resolve display to show "As per LOC" for P4

3. `BlazorApp1/migrate_priority_to_codes.sql` (NEW)
   - Migration script to update existing work orders

## Verification Checklist

- [ ] Database migration script executed
- [ ] Can create new work order with priority and assignment
- [ ] SLA configuration displays when priority selected
- [ ] SLA timers start when resource assigned and WO saved
- [ ] Timers count down in real-time (second by second)
- [ ] Timer colors change based on remaining time
- [ ] Respond event captured when resource accepts
- [ ] Attend event captured when LoC changes to "On Site"
- [ ] Resolve event captured when LoC reaches 100%
- [ ] Priority displays as "P2 - High" format
- [ ] All four priorities (P1-P4) work correctly

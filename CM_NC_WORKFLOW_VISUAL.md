# CM Non-Contract (NC) Workflow - Visual Guide

## Complete Flow Diagram

```
┌─────────────────────────────────────────────────────────────────┐
│                    TECHNICIAN PORTAL                             │
└─────────────────────────────────────────────────────────────────┘
                              │
                              ▼
                    ┌──────────────────┐
                    │  Raise CM WO     │
                    │  Toggle: NC = ON │
                    │  Problem =       │
                    │  "Non-Contract   │
                    │   Work"          │
                    └──────────────────┘
                              │
                              ▼
                    ┌──────────────────┐
                    │  Status:         │
                    │  Pending Review  │
                    │  (No SLA yet)    │
                    └──────────────────┘
                              │
                              ▼
┌─────────────────────────────────────────────────────────────────┐
│                      ADMIN PORTAL                                │
└─────────────────────────────────────────────────────────────────┘
                              │
                              ▼
                    ┌──────────────────┐
                    │  Review CM       │
                    │  Approve/Reject  │
                    └──────────────────┘
                              │
                    ┌─────────┴─────────┐
                    │                   │
                    ▼                   ▼
            ┌──────────┐        ┌──────────┐
            │ REJECTED │        │ APPROVED │
            │ (Closed) │        │          │
            └──────────┘        └──────────┘
                                      │
                                      ▼
                            ┌──────────────────┐
                            │  Status:         │
                            │  Approved        │
                            │  (Awaiting       │
                            │   Assignment)    │
                            └──────────────────┘
                                      │
                    ┌─────────────────┴─────────────────┐
                    │                                   │
                    ▼                                   ▼
        ┌────────────────────┐              ┌────────────────────┐
        │  OPTION 1:         │              │  OPTION 2:         │
        │  Assign Technician │              │  Create Variation  │
        │  (Regular CM Flow) │              │  WO First          │
        └────────────────────┘              └────────────────────┘
                    │                                   │
                    │                                   ▼
                    │                       ┌────────────────────┐
                    │                       │  VWO Created       │
                    │                       │  (Child of CM)     │
                    │                       │                    │
                    │                       │  ServiceType: CM   │
                    │                       │  IsVariation: true │
                    │                       │  ParentId: CM.Id   │
                    │                       └────────────────────┘
                    │                                   │
                    │                                   ▼
                    │                       ┌────────────────────┐
                    │                       │  VWO Workflow:     │
                    │                       │  1. Add Quote      │
                    │                       │  2. Approve Quote  │
                    │                       │  3. Assign Tech    │
                    │                       │  4. Execute Job    │
                    │                       │  5. Verify         │
                    │                       │  6. Invoice        │
                    │                       │  7. Payment        │
                    │                       │  8. Close VWO      │
                    │                       └────────────────────┘
                    │                                   │
                    └───────────────┬───────────────────┘
                                    │
                                    ▼
                        ┌────────────────────┐
                        │  CM Execution      │
                        │  (If assigned)     │
                        └────────────────────┘
                                    │
                                    ▼
                        ┌────────────────────┐
                        │  CM Completed      │
                        │  Status: Pending   │
                        │  Verification      │
                        └────────────────────┘
                                    │
                                    ▼
                        ┌────────────────────┐
                        │  Admin Verifies    │
                        │  Status: Verified  │
                        └────────────────────┘
                                    │
                                    ▼
                        ┌────────────────────┐
                        │  Check: All VWOs   │
                        │  Closed?           │
                        └────────────────────┘
                                    │
                    ┌───────────────┴───────────────┐
                    │                               │
                    ▼                               ▼
            ┌──────────┐                    ┌──────────┐
            │ VWO Open │                    │ All VWOs │
            │ (Cannot  │                    │ Closed   │
            │  Close   │                    │          │
            │  CM)     │                    └──────────┘
            └──────────┘                            │
                                                    ▼
                                        ┌────────────────────┐
                                        │  Admin Closes CM   │
                                        │  Status: Closed    │
                                        └────────────────────┘
```

## Key Points

### 1. Where the "Create Variation WO" Button Appears

#### Location A: CM Manage Page (`/cm/manage`)
- **Tab**: "Approved (Awaiting Assignment)"
- **Condition**: Work order has `Problem = "Non-Contract Work"`
- **Button**: Yellow button with text "Create Variation WO"
- **After Creation**: Button changes to "View VWO (1)"

#### Location B: TaskDetail Page (When opening CM work order)
- **Location**: Bottom action bar (sticky footer)
- **Condition**: 
  - CM work order with `Problem = "Non-Contract Work"`
  - User has Admin/Manager role
  - Work order is not itself a variation
- **Button**: Yellow button with text "Create Variation WO"
- **After Creation**: Button changes to "Open Variation WO"

### 2. Automatic Detection Logic

```csharp
// In TaskDetail.razor
private bool IsNcWorkOrder => 
    (IsRmWorkOrder && task.Problem?.Trim().StartsWith("NC")) 
    || (IsCmWorkOrder && task.Problem?.Trim() == "Non-Contract Work");
```

This means:
- **RM**: Any Problem starting with "NC" (e.g., "NC - Fire in AC")
- **CM**: Exact match "Non-Contract Work"

### 3. What Happens When You Click "Create Variation WO"

#### Step 1: API Call
```
POST /api/workorders/{parentId}/create-variation?userId={userId}
```

#### Step 2: Validation
- ✅ User is Admin or Manager
- ✅ Parent work order exists
- ✅ Parent is not closed
- ✅ Parent is not itself a variation
- ✅ Parent is RM or CM type
- ⚠️ Warn if 5+ variations already exist

#### Step 3: VWO Creation
```csharp
var variationWo = new WorkOrder
{
    ParentWorkOrderId = parentId,
    IsVariation = true,
    ServiceType = "CM", // Preserves parent type
    Status = "Quote to be shared",
    // ... copies location, asset, etc. from parent
};
```

#### Step 4: Audit Log
```csharp
db.VariationAuditLogs.Add(new VariationAuditLog
{
    Action = "Created",
    Notes = $"Variation WO created against parent {parentWo.TaskNumber}"
});
```

#### Step 5: Parent Status Update
```csharp
parentWo.Status = "Variation Raised";
```

#### Step 6: Open in New Window
```javascript
window.open(
    `/workorders/{newId}`, 
    `Variation_{newId}`, 
    "width=1200,height=900,..."
);
```

### 4. Variation Work Order Lifecycle

```
Quote to be shared
    ↓
Quote Submitted (Admin adds quote)
    ↓
Quote Approved (Admin approves)
    ↓
Assigned (Admin assigns technician)
    ↓
In Progress (Technician starts work)
    ↓
Completed (Technician completes)
    ↓
Pending Verification (System auto-moves)
    ↓
Verified (Admin verifies)
    ↓
Ready for Billing (Billing unlocked)
    ↓
Invoiced (Admin adds invoice)
    ↓
Paid (Payment received)
    ↓
Closed (Auto-close)
```

### 5. Differences Between RM and CM Variations

| Aspect | RM Variation | CM Variation |
|--------|--------------|--------------|
| Parent Type | RM | CM |
| ServiceType | RM | CM |
| Trigger | NC issue in Problem field | "Non-Contract Work" toggle |
| Creation Point | After saving RM WO | After approval of CM WO |
| Button Location | TaskDetail bottom bar | CM Manage + TaskDetail |
| Workflow | Identical | Identical |
| API Endpoint | Same | Same |
| Validation | Same | Same |

### 6. User Experience Flow

#### For Technician:
1. Discover issue during work
2. Raise CM with NC toggle ON
3. Submit for review
4. Wait for approval
5. Get assigned (if regular work)
6. Execute work
7. Mark complete

#### For Admin:
1. Receive CM notification
2. Review CM details
3. Approve CM
4. See NC flag
5. Click "Create Variation WO"
6. VWO opens in new window
7. Add quote details
8. Approve quote
9. Assign technician to VWO
10. Monitor VWO execution
11. Verify VWO completion
12. Add billing details
13. Close VWO
14. Close parent CM

### 7. Visual Indicators

#### In CM List:
```
┌─────────────────────────────────────────────────┐
│ WO-000123  │ John Doe  │ AC-001  │ [NC] │ P2   │
│            │           │         │      │      │
│ [Assign] [Create Variation WO]                 │
└─────────────────────────────────────────────────┘
```

#### After VWO Created:
```
┌─────────────────────────────────────────────────┐
│ WO-000123  │ John Doe  │ AC-001  │ [NC] │ P2   │
│            │           │         │      │      │
│ [Assign] [View VWO (1)]                        │
└─────────────────────────────────────────────────┘
```

#### In TaskDetail Bottom Bar:
```
┌─────────────────────────────────────────────────┐
│ [✓ All changes saved]                           │
│                                                 │
│ [Close] [Mark Complete] [Save Task]            │
│                         [Create Variation WO]  │
└─────────────────────────────────────────────────┘
```

## Summary

✅ **FIXED**: CM NC work orders now follow the EXACT SAME workflow as RM NC work orders

✅ **CONSISTENT**: Both use the same API endpoint, validation, and audit logging

✅ **AUTOMATIC**: Variation button appears automatically based on Problem field

✅ **COMPLETE**: Full lifecycle from quote to payment to closure

✅ **GOVERNED**: Proper financial controls and verification gates

The workflow is now unified, predictable, and follows enterprise-grade governance principles.

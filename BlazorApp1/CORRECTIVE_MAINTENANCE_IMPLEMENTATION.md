# Corrective Maintenance (CM) Work Order System - Implementation Guide

## Overview

The Corrective Maintenance (CM) system enables technicians to raise work orders for issues discovered during their work. Unlike Reactive Maintenance (RM) which is client/admin-initiated, CM is technician-initiated and requires admin approval before execution.

## Key Principles

1. **Technician-Initiated**: CM work orders are created by technicians who discover issues
2. **Admin-Controlled**: All CM work orders must be approved by admin/manager before execution
3. **SLA Integrity**: SLA starts ONLY after approval + assignment (not at creation)
4. **Variation Support**: Non-contract CM work can lead to Variation Work Orders
5. **Full Lifecycle**: Complete workflow from creation to closure with verification gates

## Work Order Type Alignment

- **PPM** → Planned Preventive Maintenance (scheduled)
- **RM** → Reactive Maintenance (admin/client raised)
- **CM** → Corrective Maintenance (technician raised) ← **NEW**
- **VWO** → Variation Work Order (child of RM or CM for non-contract work)

## Database Schema

### WorkOrder Model Extensions

The existing `WorkOrder` model already supports CM through:

```csharp
public string ServiceType { get; set; } = "CM"; // Set to "CM" for corrective maintenance
public bool IsVariation { get; set; } = false;  // False for CM parent
public int? ParentWorkOrderId { get; set; }     // Null for CM, used if CM has VWO child
```

No database migration required - the existing schema fully supports CM work orders.

## Status Flow

```
Pending Review
    ↓
Approved (or Rejected → Closed)
    ↓
Assigned (SLA STARTS HERE)
    ↓
In Progress
    ↓
Completed
    ↓
Pending Verification
    ↓
Verified
    ↓
Closed
```

## Implementation Components

### 1. Service Layer

**CorrectiveMaintenanceService.cs**
- `CreateCorrectiveWorkOrder()` - Technician creates CM
- `ApproveCorrectiveWorkOrder()` - Admin approves
- `RejectCorrectiveWorkOrder()` - Admin rejects
- `AssignCorrectiveWorkOrder()` - Admin assigns (SLA starts)
- `StartCorrectiveWorkOrder()` - Technician starts work
- `CompleteCorrectiveWorkOrder()` - Technician completes
- `VerifyCorrectiveWorkOrder()` - Admin verifies
- `CloseCorrectiveWorkOrder()` - Admin closes

### 2. API Endpoints

All endpoints in `Program.cs` under `/api/cm/`:

- `POST /api/cm/create?userId=N` - Create CM
- `POST /api/cm/{id}/approve?userId=N` - Approve CM
- `POST /api/cm/{id}/reject?userId=N` - Reject CM
- `POST /api/cm/{id}/assign?userId=N` - Assign technician
- `POST /api/cm/{id}/start?userId=N` - Start work
- `POST /api/cm/{id}/complete?userId=N` - Complete work
- `POST /api/cm/{id}/verify?userId=N` - Verify completion
- `POST /api/cm/{id}/close?userId=N` - Close CM
- `GET /api/cm/pending-review` - Get pending CMs
- `GET /api/cm/assigned?userId=N` - Get assigned CMs
- `GET /api/cm/{id}` - Get CM details

### 3. UI Pages

**Technician Portal:**
- `/cm/create` - Raise new CM work order
- `/cm/my-work-orders` - View assigned CM work orders

**Admin Portal:**
- `/cm/review` - Review pending CM work orders (approve/reject)
- `/cm/manage` - Manage approved CM work orders (assign/verify/close)

### 4. DTOs

- `CorrectiveMaintenanceCreateDto` - Create CM
- `CorrectiveMaintenanceRejectDto` - Reject with reason
- `CorrectiveMaintenanceAssignDto` - Assign technician
- `CorrectiveMaintenanceCompleteDto` - Complete with notes

## Workflow Details

### Stage 1: Technician Creation

**Page**: `/cm/create`

**Form Fields**:
- Asset (required) - Dropdown of all assets
- Location (auto-populated from asset)
- Issue Description (required)
- Priority (P1-P4)
- Non-Contract toggle (Yes/No)
- Remarks (optional)

**Auto-Set**:
- ServiceType = "CM"
- Status = "Pending Review"
- RaisedBy = Current technician
- ReportedDate = Now
- SLA fields = null (not started)

**Notifications**:
- All admins/managers notified of new CM for review

### Stage 2: Admin Review

**Page**: `/cm/review`

**Admin Actions**:
1. **Approve** → Status = "Approved"
   - Technician notified of approval
   - CM moves to assignment queue
   
2. **Reject** → Status = "Rejected"
   - Requires rejection reason
   - Technician notified with reason
   - CM closed (no further action)

### Stage 3: Admin Assignment

**Page**: `/cm/manage` (Approved tab)

**Assignment Process**:
1. Admin selects technician from dropdown
2. System assigns and sets Status = "Assigned"
3. **SLA STARTS NOW** (via `SlaService.InitializeSLAOnAssignment()`)
4. Assignment history recorded
5. Assigned technician notified

**Critical Rule**: SLA does NOT start at creation - only at assignment after approval.

### Stage 4: Technician Execution

**Page**: `/cm/my-work-orders`

**Technician Actions**:
1. **Start** → Status = "In Progress"
   - Records respond event for SLA
   
2. **Complete** → Status = "Pending Verification"
   - Requires completion notes (optional)
   - Records resolve event for SLA
   - Admins notified for verification

**Restrictions**:
- Cannot modify financial fields
- Cannot create variations (admin-only)

### Stage 5: Admin Verification

**Page**: `/cm/manage` (Pending Verification tab)

**Verification Process**:
1. Admin reviews completed work
2. Verifies quality and completion
3. Status = "Verified"
4. Technician notified

### Stage 6: Closure

**Page**: `/cm/manage` (Verified tab)

**Closure Rules**:
- Can only close verified CM
- Cannot close if open variation exists
- Status = "Closed"
- FinishedDate = Now

## Non-Contract (NC) Handling

When CM is flagged as Non-Contract:

1. Admin can create Variation Work Order (VWO) under CM
2. Relationship: CM (Parent) → VWO (Child)
3. VWO follows standard variation workflow:
   - Quote → Approval → Assignment → Execution → Billing
4. CM stays active until VWO completes
5. Billing handled in VWO, not CM

**Creating VWO from CM**:
Use existing variation API: `POST /api/workorders/{cmId}/create-variation`

## SLA Integration

### SLA Start Trigger
- **NOT** at creation
- **NOT** at approval
- **ONLY** at assignment (approval + assignment)

### SLA Events
1. **Respond** - When technician starts work
2. **Attend** - When technician arrives on site (if applicable)
3. **Resolve** - When technician completes work

### SLA Configuration
Uses existing `SLAPriorityConfig` table:
- P1: Critical (fastest response)
- P2: High
- P3: Medium
- P4: Low (no resolve SLA)

## Permissions

### Technician
- ✅ Create CM
- ✅ Execute assigned CM
- ✅ Update job status
- ✅ Upload proof/documents
- ❌ Approve CM
- ❌ Assign CM
- ❌ Access billing
- ❌ Create VWO

### Admin/Manager
- ✅ Approve/Reject CM
- ✅ Assign CM
- ✅ Verify CM
- ✅ Create VWO
- ✅ Close CM
- ✅ Access all financial fields

## Notifications

### Notification Triggers
1. **CM Created** → Admins/Managers
2. **Approved** → Technician who raised it
3. **Rejected** → Technician who raised it (with reason)
4. **Assigned** → Assigned technician
5. **Started** → Admins/Managers
6. **Completed** → Admins/Managers (for verification)
7. **Verified** → Assigned technician
8. **Closed** → Assigned technician
9. **Variation Created** → Relevant parties

## Edge Cases & Validations

### System Blocks
1. ❌ Assignment before approval
2. ❌ SLA start before approval
3. ❌ Technician creating variation
4. ❌ CM without asset
5. ❌ Closing CM if VWO still open
6. ❌ Non-admin/manager approval
7. ❌ Technician modifying financial fields

### Validation Rules
- Asset is required
- Description is required
- Only approved CM can be assigned
- Only assigned CM can be started
- Only in-progress CM can be completed
- Only pending verification CM can be verified
- Only verified CM can be closed

## Integration with Existing Systems

### Variation Work Orders
- CM can have child VWO (same as RM)
- Use existing variation endpoints
- Same workflow and permissions
- Billing handled in VWO

### SLA System
- Uses existing `SlaService`
- Same three-tier SLA (Respond, Attend, Resolve)
- Same breach detection
- Same configuration

### Notification System
- Uses existing `NotificationService`
- Same notification preferences
- Same SignalR real-time updates

### Admin Dashboard
- CM metrics can be added to existing dashboard
- Same patterns as RM/PPM metrics

## Testing Checklist

### Technician Flow
- [ ] Create CM with all required fields
- [ ] View created CM in "My Work Orders"
- [ ] Receive approval notification
- [ ] Start assigned CM
- [ ] Complete CM with notes
- [ ] Receive verification notification

### Admin Flow
- [ ] Receive notification of new CM
- [ ] Review CM in pending queue
- [ ] Approve CM
- [ ] Assign technician to approved CM
- [ ] Verify SLA starts at assignment
- [ ] Verify completed CM
- [ ] Close verified CM

### Edge Cases
- [ ] Reject CM with reason
- [ ] Try to assign before approval (should fail)
- [ ] Try to close CM with open VWO (should fail)
- [ ] Create VWO from NC CM
- [ ] Verify SLA breach detection

## Future Enhancements

1. **Photo Upload** - Add photo upload to CM creation form
2. **Bulk Assignment** - Assign multiple CMs at once
3. **CM Analytics** - Dashboard metrics for CM performance
4. **Mobile Support** - Mobile-optimized CM creation
5. **Offline Mode** - Create CM offline, sync later
6. **Auto-Assignment** - Rule-based automatic assignment
7. **Escalation** - Auto-escalate overdue CMs

## Support & Maintenance

### Service Registration
Service is registered in `Program.cs`:
```csharp
builder.Services.AddScoped<BlazorApp1.Services.CorrectiveMaintenanceService>();
```

### Database
No migration required - uses existing `WorkOrders` table with `ServiceType = "CM"`.

### Monitoring
- Check SLA breach rates
- Monitor approval times
- Track rejection reasons
- Analyze NC vs Contract ratio

## Conclusion

The CM system is fully integrated with existing work order infrastructure, following established patterns for variations, SLA, and notifications. It provides a structured, admin-controlled workflow for technician-initiated maintenance while maintaining enterprise-grade governance and audit trails.

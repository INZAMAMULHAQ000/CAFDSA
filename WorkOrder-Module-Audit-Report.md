# WorkOrder Module Audit Report

## OBJECTIVE
This document provides a comprehensive technical and functional audit of the WorkOrder module, covering data models, database structure, UI components, business logic, security, and performance.

---

## SECTION 1: DATA MODELS

The WorkOrder module is built around a central `WorkOrder` entity with several related child entities for tracking resources, time, requirements, documents, and history.

### 1.1 WorkOrder (Main Entity)
- **Primary Key**: `Id` (int, IDENTITY)
- **Core Fields**:
    - `TaskNumber` (string): Human-readable identifier (e.g., WO-123).
    - `TaskId` (string): System GUID/internal reference.
    - `Description` (string): Detailed problem description.
    - `Status` (string): Current workflow state (New, In Progress, Completed).
    - `LevelOfCompletion` (string): Granular progress tracking (LoC).
    - `Priority` (string): Task urgency (Critical, High, Medium, Low).
- **Foreign Keys**:
    - `FromBuildingId` / `ToBuildingId` -> `Buildings`
    - `FromLocationId` / `ToLocationId` -> `Locations`
    - `ContractId` -> `Contracts`
    - `AssignedUserId` -> `UserAccounts` (Lead/Primary assignee)
    - `ReporterProfileId` -> `ReporterProfiles`
- **Relationships**: One-to-Many with Events, Actions, Resources, TimeRecords, Requirements, and Documents.

### 1.2 WorkOrderResource
- **Primary Key**: `Id` (int)
- **Foreign Keys**: `WorkOrderId` (WorkOrder), `UserId` (UserAccount).
- **Field**: `Role` (string: "Lead", "Support").
- **Purpose**: Enables multi-resource assignment to a single task.

### 1.3 WorkOrderTimeRecord
- **Primary Key**: `Id` (int)
- **Foreign Keys**: `WorkOrderId` (WorkOrder), `UserId` (UserAccount).
- **Fields**: `DateStarted` (DateTime), `DateFinished` (DateTime), `TotalHours` (decimal).

### 1.4 WorkOrderRequirement
- **Primary Key**: `Id` (int)
- **Fields**: `Description` (string), `RequiredQuantity` (decimal), `Status` (string: "Pending", "Fulfilled").

### 1.5 WorkOrderDocument
- **Primary Key**: `Id` (int)
- **Fields**: `FileName` (string), `FilePath` (string), `FileType` (string), `UploadedDate` (DateTime).
- **Foreign Key**: `UploadedByUserId` -> `UserAccount`.

### 1.6 WorkOrderEvent
- **Primary Key**: `Id` (int)
- **Fields**: `EventType` (string), `Description` (string), `CreatedDate` (DateTime).
- **Purpose**: Automated audit trail of system and user actions.

### 1.7 WorkOrderAssignmentHistory
- **Primary Key**: `Id` (int)
- **Foreign Keys**: `FromUserId`, `ToUserId`, `ChangedByUserId`.
- **Purpose**: Tracks the lifecycle of task ownership/leadership.

---

## SECTION 2: DATABASE STRUCTURE

The module utilizes a relational schema in SQL Server, configured via Entity Framework Core.

- **Tables Involved**: `WorkOrders`, `work_order_resources`, `work_order_time_records`, `work_order_requirements`, `work_order_documents`, `work_order_events`, `work_order_assignment_history`.
- **Foreign Key Constraints**:
    - Most relationships use `DeleteBehavior.Restrict` to prevent accidental data loss of parent records (e.g., deleting a User shouldn't delete their historical time records).
    - `WorkOrderAssignmentHistory` and `WorkOrderRequirement` use `DeleteBehavior.Cascade` for clean cleanup when a WorkOrder is deleted.
- **Indexes**:
    - Non-clustered indexes exist on all `WorkOrderId` foreign keys for fast lookup.
    - Unique index on `UniversalLookup` categories for data integrity.
- **Cascade/Restrict Behaviors**: Strict enforcement of referential integrity across Building and Location lookups.

---

## SECTION 3: UI STRUCTURE (`TaskDetail.razor`)

The `TaskDetail` component provides a sidebar-driven interface for managing all aspects of a WorkOrder.

### Sidebar Tabs
| Tab | Purpose | Type | Key Features |
| :--- | :--- | :--- | :--- |
| **General** | Main data entry | Form | Details/Notes sub-tabs; Searchable lookups for Building, Location, Priority. |
| **Actions** | Sub-task management | Table | List of individual action items required for completion. |
| **Task Events** | Audit trail | Mixed | Scrollable history of changes + manual note entry. |
| **Resources** | Multi-assignment | Table | Add/Remove staff; Lead vs Support roles. |
| **Time Records** | Labor tracking | Table | Log start/end times per user; auto-calculated hours. |
| **Requirements** | Planning | Table | Define necessary parts or tools; status tracking. |
| **Documents** | Attachments | Table | File upload/download; visual icons for file types. |
| **Assignment History** | Ownership log | Table | Read-only view of who changed the leader and when. |

---

## SECTION 4: BUSINESS LOGIC

### 4.1 LOC → Status Mapping
Automated status transitions based on Level of Completion (LoC):
- **0%** LoC (or "New Work Order"): Status = `New`
- **1-99%** LoC: Status = `In Progress`
- **100%** LoC: Status = `Completed`
- *Note: Derived automatically in `HandleSave` via `GetLocValue` logic.*

### 4.2 Assignment Logic
- **Leader**: Defined by `AssignedUserId` on the WorkOrder. Managed via a toolbar dropdown for Admins.
- **Resources**: Secondary staff assigned via the "Resources" tab. No limit on the number of support staff.

### 4.3 Time Tracking
- Users log specific time intervals.
- The system calculates `TotalHours` as `(DateFinished - DateStarted).TotalHours`.
- Logic prevents overlapping records or negative durations.

### 4.4 Requirement Handling
- Requirements track specific items needed.
- Status moves from "Pending" to "Fulfilled" or "Cancelled".

### 4.5 Document Handling
- Files are stored in `/wwwroot/uploads/workorders/`.
- File extensions and sizes are validated server-side.
- Links are generated dynamically for download.

### 4.6 Event Logging
Multiple triggers automatically create `WorkOrderEvent` records:
- Status/LoC changes.
- Priority changes.
- Location changes.
- Assignment changes.

---

## SECTION 5: SECURITY MODEL

Role-based access control (RBAC) is enforced throughout the module.

### Admin
- **Full Access**: Can create, edit, and delete all aspects of a WorkOrder.
- **Assignment**: Has permission to change the "Leader" via the toolbar.
- **Visibility**: Sees all time records and costs for all staff.

### Resource (Technician/Engineer)
- **Limited Edit**: Can only update the LoC and add personal Notes.
- **Time Logging**: Can only log and view their *own* time records.
- **View Only**: Can view Requirements and Documents but cannot delete or modify them (unless designated as Leader).
- **Restrictions**: Cannot change the Leader, Task Number, Building, or Priority.

---

## SECTION 6: WORKFLOW (END-TO-END)

1.  **Create**: Admin creates a new WorkOrder (Task # generated automatically).
2.  **Assign Leader**: Admin selects a primary UserAccount as the Leader.
3.  **Add Resources**: Leader or Admin adds additional staff members to the "Resources" tab.
4.  **Log Time**: Staff perform work and log time intervals in the "Time Records" tab.
5.  **Update LOC**: Resource updates progress (e.g., "50% - Parts Ordered").
6.  **Status Auto Change**: System updates status to "In Progress".
7.  **SLA Monitoring**: System checks for Response and Resolution breaches on every save.
8.  **Complete**: Resource sets LoC to "100% - Fully Finished". Status auto-updates to "Completed". `FinishedDate` is stamped.

---

## SECTION 7: PERFORMANCE

- **Pagination**: Implemented in primary `Tasks.razor` grid using server-side `.Skip()` and `.Take()` (25 records per page).
- **Query Strategy**: Utilizes `IDbContextFactory` to minimize connection overhead. Extensive use of `.Include()` for related data to avoid N+1 issues.
- **Global Search**: Debounced input (300ms) with server-side filtering on `TaskNumber`, `Reporter`, and `Description`.
- **Potential Risks**: Multiple large attachments could impact backup sizes; mitigated by storing files on disk rather than DB blobs.

---

## SECTION 8: KNOWN LIMITATIONS

- **Simplified Costs**: Current implementation tracks hours but doesn't calculate fiscal costs (Labor Rate * Hours).
- **Future Improvements**: Integration with a dynamic Inventory module for Requirement fulfillment.
- **Offline Mode**: Currently requires active server connection (Blazor Server).

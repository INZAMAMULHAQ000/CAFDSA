OBJECTIVE:
Implement WorkOrder Report Generation with preview + download (PDF format).

====================================================
STEP 1: CREATE REPORT ENDPOINT
====================================================

Create API:

GET /api/workorders/{id}/report

This should return a fully structured Report DTO.

----------------------------------------------------

Include:

- WorkOrder details
- SLA timestamps
- Resource data
- Materials (if exists)
- Notes & review

====================================================
STEP 2: REPORT DATA STRUCTURE
====================================================

Build a DTO:

WorkOrderReportDto:

------------------------------------

Basic Info:
- WorkOrderNumber
- ReportedByName
- CreatedByName
- Priority

------------------------------------

SLA Timeline:
- ReportedTime
- CreatedTime
- AssignedTime
- RespondedTime
- AttendedTime
- ResolvedTime

------------------------------------

Descriptions:
- IssueDescription
- ProblemNotes
- CustomerReview

------------------------------------

Resources:
- LeadResourceName
- SupportResources (List<string>)
- AssignedByName and assigned time

------------------------------------

Materials:
- MaterialName
- Quantity
- IssuedTime
- UsedTime

------------------------------------

Closure:
- ClosedDateTime
- VerifiedBy

====================================================
STEP 3: CREATE REPORT UI PAGE
====================================================

Create:

WorkOrderReport.razor

Route:

/workorder-report/{id}

----------------------------------------------------

Design layout like DOCUMENT:

HEADER:
- Company Name
- "Work Order Report"

------------------------------------

SECTION 1: BASIC INFO

- Work Order #
- Reported By
- Created By
- Priority

------------------------------------

SECTION 2: SLA TIMELINE (TABLE)

| Event        | Date Time |
|--------------|----------|
| Reported     | xxx      |
| Created      | xxx      |
| Assigned     | xxx      |
| Responded    | xxx      |
| Attended     | xxx      |
| Resolved     | xxx      |

------------------------------------

SECTION 3: ISSUE DETAILS

- Issue Description
- Problem Notes
- Customer Review

------------------------------------

SECTION 4: RESOURCE DETAILS

- Lead Resource
- Support Resources (list)
- Assigned By

------------------------------------

SECTION 5: MATERIALS

Table:

| Material | Qty | Issued | Used |

------------------------------------

SECTION 6: CLOSURE

- Closed Time
- Verified By

====================================================
STEP 4: PDF GENERATION
====================================================

Use:

- jsPDF OR
- HTML → PDF library

Button:

[Download PDF]

----------------------------------------------------

When clicked:

- Convert report page to PDF
- Download file:

WorkOrder_<Number>.pdf

====================================================
STEP 5: VIEW BUTTON (IMPORTANT)
====================================================

In TaskDetail page:

Add button:

[View Report]

----------------------------------------------------

On click:

Open:

/workorder-report/{id}

(New tab)

====================================================
STEP 6: STYLING
====================================================

- Clean white background
- Black text
- Section headings bold
- Tables with borders
- Professional spacing

NO dashboard style UI

This is a DOCUMENT, not app UI

====================================================
STEP 7: VALIDATION
====================================================

- Handle null values → show "-"
- Ensure no crash if materials empty
- Ensure support resources list safe

====================================================
GOAL
====================================================

Generate a clean, client-ready Work Order Report
with full lifecycle visibility and downloadable PDF.
We are performing UI stabilization for the WorkOrder module sidebar.

GOAL:
Replace existing mock sidebar items with a structured, grouped sidebar layout.

====================================================

REQUIREMENTS:

1. Remove old/mock sidebar items.

2. Implement grouped sidebar sections:

CORE:
- General
- Actions
- Task Events
- Resources
- Time Records

RELATIONSHIPS:
- Multiple Locations
- Multiple Reporters
- Associate Tasks
- Tasks List

PLANNING & CONTROL:
- Requirements
- SLA Times
- Calendar

SUPPORT:
- Notes
- Documents

INVENTORY & COMPLIANCE:
- Stock
- Work Permits
- Regulations

FINANCIAL:
- Financials
- Expenses
- Purchase Orders
- Sales Invoice

3. Each item should be:
- Clickable
- Routed or state-switched
- Display placeholder content for now

4. Highlight active sidebar item.

5. Do NOT implement backend logic yet.

====================================================

This step is UI-only for structural clarity.

NOTE:
tHE CHANGES WE ARE FOCUSING IS ON THE SIDEBAR OF THE WORKORDER MODULE. AND YOU SHOULD NOT TOUCH IR MODIFY THE FORMS IN THE MAIN BODY OF THE SCREEN --> ONLY THE SIDEBAR OF THIS SCREEN ALONE! NEVER TOUCH OR MODIFY OTHER PAGES OR COMPONENTS!
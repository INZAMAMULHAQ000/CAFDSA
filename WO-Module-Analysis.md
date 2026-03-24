Analyze the current WorkOrder module in the entire codebase and provide a complete architectural breakdown.

====================================================

1. DATA MODELS

List all WorkOrder-related entities/models, including:
- WorkOrder (main entity)
- Related entities (Tasks, Status, Priority, Assignment, etc.)

For each model, provide:
- Fields (name + data type)
- Foreign key relationships
- Navigation properties

====================================================

2. DATABASE STRUCTURE

List all tables related to WorkOrders:
- Table names
- Primary keys
- Foreign keys
- Any indexes related to WorkOrders

====================================================

3. RELATIONSHIPS

Clearly explain:
- WorkOrder → Building relationship (direct or indirect?)
- WorkOrder → Location relationship
- WorkOrder → Asset / Task relationships
- Any 1:1, 1:Many, or Many:Many mappings

====================================================

4. UI STRUCTURE

Identify all UI components/pages:
- Razor components / pages used
- Tabs (if any)
- Forms and input sections
- List views / tables

====================================================

5. CURRENT FEATURES

Explain what is currently implemented:
- Create WorkOrder
- Edit WorkOrder
- Delete WorkOrder
- Status handling (if exists)
- Assignment (if exists)
- Filtering (especially by Building or Location)

====================================================

6. MISSING OR INCOMPLETE AREAS

Identify:
- Fields that exist but are not used in UI
- UI elements without backend logic
- Any TODOs or partially implemented features

====================================================

7. QUERY PATTERNS

Show how WorkOrders are currently fetched:
- Any filtering by BuildingId or LocationId?
- Any performance concerns?

====================================================

8. SUMMARY

Provide a short summary:
- Current maturity level of WorkOrder module
- Key gaps
- Technical risks (if any)

====================================================

Do NOT modify any code.
This is analysis only.
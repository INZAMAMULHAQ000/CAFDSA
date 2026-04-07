Implement a full hierarchical master data structure for WorkOrder location mapping with cascade dropdown behavior.

1. DATABASE STRUCTURE:

Create the following tables with proper foreign key relationships:

- Locations (Id, Name)
- Buildings (Id, Name, LocationId)
- Floors (Id, Name, BuildingId)
- Rooms (Id, Name, FloorId)
- Assets (Id, AssetCode, AssetName, RoomId)

Ensure:
- All FK constraints are enforced
- Proper indexing on FK columns

---

2. DATA CLEANUP:

- Remove existing flat/semi-structured location/building data
- Reinitialize clean structure
- Do NOT use text-based fields for hierarchy anymore

---

3. UI IMPLEMENTATION (TaskDetail.razor):

Replace existing fields with cascade dropdowns:

Flow:
Location → Building → Floor → Room → Asset

Behavior:
- On Location change → load Buildings
- On Building change → load Floors
- On Floor change → load Rooms
- On Room change → load Assets

---

4. UX RULES:

- Child dropdowns must be disabled until parent is selected
- Changing parent resets all children
- Use async data loading for each level
- Add loading indicators (optional but preferred)

---

5. SEARCHABLE DROPDOWNS:

- All dropdowns must support search/filter (typeahead)
- No manual text input allowed

---

6. DATA BINDING:

- Store selected IDs in WorkOrder:
    LocationId
    BuildingId
    FloorId
    RoomId
    AssetId

---

7. PERFORMANCE:

- Use lightweight queries (no full table loading)
- Only fetch filtered children per selection

---

8. VALIDATION:

- Prevent saving if required hierarchy is incomplete

---

Goal:
Create a smooth, real-time cascading lookup system that feels responsive, structured, and enterprise-grade.


Also the user wants to add a child then user shall Add but to that particular parent maintaing  the child and parent relationship without any errors..

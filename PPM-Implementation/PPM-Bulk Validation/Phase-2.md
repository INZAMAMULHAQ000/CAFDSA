Perform controlled data cleanup and structured seeding for hierarchy tables.

---------------------------------------
OBJECTIVE
---------------------------------------

- Remove all existing inconsistent data
- Preserve FK integrity during deletion
- Seed clean hierarchy using structured codes
- Prepare system for strict validation

---------------------------------------
STEP 1 — SAFE DELETE (RESPECT FK ORDER)
---------------------------------------

Delete data in correct order:

DELETE FROM dbo.Assets
DELETE FROM dbo.Rooms
DELETE FROM dbo.Floors
DELETE FROM dbo.Buildings
DELETE FROM dbo.Locations

---------------------------------------
STEP 2 — VERIFY EMPTY STATE
---------------------------------------

Ensure all tables are empty:

- Locations
- Buildings
- Floors
- Rooms
- Assets

---------------------------------------
STEP 3 — SEED LOCATION
---------------------------------------

INSERT INTO dbo.Locations:
    LocationName = "Main Location"
    LocationCode = "LOC001"

---------------------------------------
STEP 4 — SEED BUILDING
---------------------------------------

INSERT INTO dbo.Buildings:
    BuildingName = "Building 01"
    BuildingCode = "LOC001-BD-01"
    LocationId = (SELECT Id FROM Locations WHERE LocationCode = "LOC001")

---------------------------------------
STEP 5 — SEED FLOOR
---------------------------------------

INSERT INTO dbo.Floors:
    FloorName = "Floor 03"
    FloorCode = "LOC001-BD-01-F03"
    BuildingId = (SELECT Id FROM Buildings WHERE BuildingCode = "LOC001-BD-01")

---------------------------------------
STEP 6 — SEED ROOM
---------------------------------------

INSERT INTO dbo.Rooms:
    RoomName = "Room 01"
    RoomCode = "LOC001-BD-01-F03-R01"
    FloorId = (SELECT Id FROM Floors WHERE FloorCode = "LOC001-BD-01-F03")

---------------------------------------
STEP 7 — SEED ASSET
---------------------------------------

INSERT INTO dbo.Assets:
    AssetName = "HVAC Unit"
    AssetCode = "LOC001-BD-01-F03-R01-HVAC-79"
    RoomId = (SELECT Id FROM Rooms WHERE RoomCode = "LOC001-BD-01-F03-R01")

---------------------------------------
STEP 8 — REPEAT PATTERN
---------------------------------------

Insert more data following SAME pattern:

- LOC001-BD-02...
- LOC001-BD-01-F01...
- LOC001-BD-01-F03-R02...

Ensure:

- Codes are consistent
- Hierarchy is correct
- No orphan records

---------------------------------------
STEP 9 — VALIDATION CHECK
---------------------------------------

Verify:

- Every Building has valid LocationId
- Every Floor has valid BuildingId
- Every Room has valid FloorId
- Every Asset has valid RoomId

---------------------------------------
STEP 10 — PREPARE FOR NEXT PHASE
---------------------------------------

DO NOT:

- Add constraints yet
- Add bulk data yet

Just ensure:

✔ Clean structure  
✔ Proper relationships  
✔ Meaningful codes  

---------------------------------------
EXPECTED RESULT
---------------------------------------

- Clean database
- Structured hierarchy
- Readable codes
- FK relationships intact
- Ready for strict validation engine
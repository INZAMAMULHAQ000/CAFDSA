Enforce strict data integrity on hierarchy and asset tables using code-based constraints.

---------------------------------------
OBJECTIVE
---------------------------------------

- Make all Code fields mandatory
- Enforce uniqueness
- Prevent duplicate or invalid entries
- Prepare system for strict validation engine

---------------------------------------
STEP 1 — ENSURE NO NULL VALUES
---------------------------------------

Verify:

SELECT * FROM Locations WHERE LocationCode IS NULL
SELECT * FROM Buildings WHERE BuildingCode IS NULL
SELECT * FROM Floors WHERE FloorCode IS NULL
SELECT * FROM Rooms WHERE RoomCode IS NULL
SELECT * FROM Assets WHERE AssetCode IS NULL

IF any exist → FIX before proceeding

---------------------------------------
STEP 2 — MAKE COLUMNS NOT NULL
---------------------------------------

ALTER TABLE dbo.Locations
ALTER COLUMN LocationCode NVARCHAR(50) NOT NULL

ALTER TABLE dbo.Buildings
ALTER COLUMN BuildingCode NVARCHAR(50) NOT NULL

ALTER TABLE dbo.Floors
ALTER COLUMN FloorCode NVARCHAR(50) NOT NULL

ALTER TABLE dbo.Rooms
ALTER COLUMN RoomCode NVARCHAR(50) NOT NULL

ALTER TABLE dbo.Assets
ALTER COLUMN AssetCode NVARCHAR(50) NOT NULL

---------------------------------------
STEP 3 — ADD UNIQUE CONSTRAINTS
---------------------------------------

ALTER TABLE dbo.Locations
ADD CONSTRAINT UQ_LocationCode UNIQUE (LocationCode)

ALTER TABLE dbo.Buildings
ADD CONSTRAINT UQ_BuildingCode UNIQUE (BuildingCode)

ALTER TABLE dbo.Floors
ADD CONSTRAINT UQ_FloorCode UNIQUE (FloorCode)

ALTER TABLE dbo.Rooms
ADD CONSTRAINT UQ_RoomCode UNIQUE (RoomCode)

ALTER TABLE dbo.Assets
ADD CONSTRAINT UQ_AssetCode UNIQUE (AssetCode)

---------------------------------------
STEP 4 — INDEXING (PERFORMANCE)
---------------------------------------

CREATE INDEX IX_LocationCode ON dbo.Locations(LocationCode)
CREATE INDEX IX_BuildingCode ON dbo.Buildings(BuildingCode)
CREATE INDEX IX_FloorCode ON dbo.Floors(FloorCode)
CREATE INDEX IX_RoomCode ON dbo.Rooms(RoomCode)
CREATE INDEX IX_AssetCode ON dbo.Assets(AssetCode)

---------------------------------------
STEP 5 — VALIDATION TEST
---------------------------------------

Try inserting:

- Duplicate codes ❌ should fail
- Null codes ❌ should fail

---------------------------------------
EXPECTED RESULT
---------------------------------------

- All codes mandatory
- All codes unique
- No duplicate data possible
- System fully controlled

---------------------------------------
STATUS: COMPLETED ✅ (2026-04-16)
---------------------------------------
- Hierarchy inversion successfully handled: Location -> Building -> Floor -> Room -> Asset.
- Mandatory LocationId enforced on Buildings.
- Redundant BuildingId removed from Locations.
- UI refined for hierarchical navigation.
- DB unique constraints and indexing verified.
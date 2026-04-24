-- Add F prefix to floor codes that don't have it
-- FLOOR: Update codes like "01" to "F01", "02" to "F02", etc.
-- Also update child room and asset codes accordingly

-- First, identify floors without F prefix (patterns like XX-01 or just 01)
-- But we need to preserve the full hierarchy pattern

-- Update floors that don't start with F
UPDATE Floors
SET FloorCode = 'F' + FloorCode
WHERE FloorCode NOT LIKE 'F%';

-- Now update room codes that reference the old floors
-- Room codes like "01-R01" should become "F01-R01"
UPDATE Rooms
SET RoomCode = 'F' + RoomCode
WHERE RoomCode LIKE '-%';

-- Update asset codes similarly
UPDATE Assets
SET AssetCode = 'F' + AssetCode
WHERE AssetCode LIKE '-%';

SELECT 'Floor codes updated' AS Result;
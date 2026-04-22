-- ====================================================
-- FETCH ASSETS FOR EXCEL GENERATION
-- Get all assets with their details for Excel files
-- ====================================================

SET NOCOUNT ON;

PRINT 'Fetching assets for Excel generation...';
PRINT '';

-- Get all assets with location details
SELECT 
    a.Id AS AssetId,
    a.AssetCode,
    a.AssetName,
    l.LocationCode,
    b.BuildingCode,
    f.FloorCode,
    r.RoomCode
FROM [dbo].[Assets] a
LEFT JOIN [dbo].[Locations] l ON a.LocationId = l.Id
LEFT JOIN [dbo].[Buildings] b ON l.BuildingId = b.Id
LEFT JOIN [dbo].[Floors] f ON l.FloorId = f.Id
LEFT JOIN [dbo].[Rooms] r ON l.RoomId = r.Id
WHERE a.AssetCode IS NOT NULL 
  AND a.AssetCode != ''
ORDER BY a.AssetCode;

PRINT '';
PRINT 'Total Assets: ';
SELECT COUNT(*) AS TotalAssets
FROM [dbo].[Assets]
WHERE AssetCode IS NOT NULL AND AssetCode != '';

GO

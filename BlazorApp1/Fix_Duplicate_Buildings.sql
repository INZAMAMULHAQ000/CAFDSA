-- ========================================
-- FIX DUPLICATE BUILDINGS
-- Removes duplicate building names
-- ========================================

USE CafmDb;
GO

PRINT '========================================';
PRINT 'FIXING DUPLICATE BUILDINGS';
PRINT '========================================';
PRINT '';

-- Find duplicates
PRINT 'Finding duplicate buildings...';
SELECT 
    Name,
    COUNT(*) AS DuplicateCount
FROM Buildings
GROUP BY Name
HAVING COUNT(*) > 1
ORDER BY COUNT(*) DESC;

PRINT '';
PRINT 'Removing duplicates (keeping the first one)...';

-- Delete duplicates, keeping only the one with the lowest ID
WITH CTE AS (
    SELECT 
        Id,
        Name,
        ROW_NUMBER() OVER (PARTITION BY Name ORDER BY Id ASC) AS RowNum
    FROM Buildings
)
DELETE FROM CTE WHERE RowNum > 1;

PRINT 'Duplicates removed!';
PRINT '';

-- Verify no duplicates remain
PRINT 'Verification - Checking for remaining duplicates:';
SELECT 
    Name,
    COUNT(*) AS Count
FROM Buildings
GROUP BY Name
HAVING COUNT(*) > 1;

IF @@ROWCOUNT = 0
BEGIN
    PRINT 'No duplicates found - database is clean!';
END
ELSE
BEGIN
    PRINT 'WARNING: Some duplicates still exist!';
END

PRINT '';
PRINT '========================================';
PRINT 'COMPLETE!';
PRINT '========================================';

GO

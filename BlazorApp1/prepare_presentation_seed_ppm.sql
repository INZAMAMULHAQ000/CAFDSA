-- ====================================================
-- SEED PPM PLANS FOR ALL ASSETS - ALL FREQUENCIES
-- Creates 1M, 3M, 6M, 12M PPM plans for every asset
-- ====================================================

SET NOCOUNT ON;

PRINT '========================================';
PRINT 'SEEDING PPM PLANS FOR PRESENTATION';
PRINT '========================================';
PRINT '';

DECLARE @TotalAssets INT;
DECLARE @ProcessedAssets INT = 0;
DECLARE @TotalPPMsCreated INT = 0;

-- Get total asset count
SELECT @TotalAssets = COUNT(*) 
FROM [dbo].[Assets] 
WHERE AssetCode IS NOT NULL AND AssetCode != '';

PRINT 'Total Assets to Process: ' + CAST(@TotalAssets AS NVARCHAR);
PRINT '';
PRINT 'Creating PPM Plans...';
PRINT '';

-- Variables for cursor
DECLARE @AssetId INT;
DECLARE @AssetCode NVARCHAR(100);
DECLARE @AssetName NVARCHAR(200);
DECLARE @LocationId INT;

-- Cursor to iterate through all assets
DECLARE asset_cursor CURSOR FOR
SELECT Id, AssetCode, AssetName, LocationId
FROM [dbo].[Assets]
WHERE AssetCode IS NOT NULL AND AssetCode != ''
ORDER BY AssetCode;

OPEN asset_cursor;
FETCH NEXT FROM asset_cursor INTO @AssetId, @AssetCode, @AssetName, @LocationId;

BEGIN TRY
    WHILE @@FETCH_STATUS = 0
    BEGIN
        -- Create 4 PPM plans (one for each frequency)
        DECLARE @FrequencyTypes TABLE (
            FreqType NVARCHAR(10),
            FreqInterval INT,
            FreqUnit NVARCHAR(20)
        );
        
        INSERT INTO @FrequencyTypes VALUES ('1M', 1, 'Month');
        INSERT INTO @FrequencyTypes VALUES ('3M', 3, 'Month');
        INSERT INTO @FrequencyTypes VALUES ('6M', 6, 'Month');
        INSERT INTO @FrequencyTypes VALUES ('12M', 12, 'Month');
        
        DECLARE @FreqType NVARCHAR(10);
        DECLARE @FreqInterval INT;
        DECLARE @FreqUnit NVARCHAR(20);
        
        DECLARE freq_cursor CURSOR FOR
        SELECT FreqType, FreqInterval, FreqUnit FROM @FrequencyTypes;
        
        OPEN freq_cursor;
        FETCH NEXT FROM freq_cursor INTO @FreqType, @FreqInterval, @FreqUnit;
        
        WHILE @@FETCH_STATUS = 0
        BEGIN
            -- Check if PPM plan already exists for this asset+frequency
            IF NOT EXISTS (
                SELECT 1 FROM [dbo].[PpmPlans] 
                WHERE AssetId = @AssetId AND FrequencyType = @FreqType
            )
            BEGIN
                -- Insert PPM Plan
                INSERT INTO [dbo].[PpmPlans] (
                    Title,
                    AssetId,
                    LocationId,
                    FrequencyType,
                    FrequencyInterval,
                    FrequencyUnit,
                    StartDate,
                    NextRunDate,
                    IsActive,
                    CreatedAt
                )
                VALUES (
                    @AssetCode + ' - ' + @FreqType + ' Maintenance',
                    @AssetId,
                    @LocationId,
                    @FreqType,
                    @FreqInterval,
                    @FreqUnit,
                    DATEADD(DAY, -30, GETDATE()), -- Started 30 days ago
                    CASE @FreqType
                        WHEN '1M' THEN DATEADD(MONTH, 1, GETDATE())
                        WHEN '3M' THEN DATEADD(MONTH, 3, GETDATE())
                        WHEN '6M' THEN DATEADD(MONTH, 6, GETDATE())
                        WHEN '12M' THEN DATEADD(MONTH, 12, GETDATE())
                    END,
                    1, -- IsActive
                    GETDATE()
                );
                
                SET @TotalPPMsCreated = @TotalPPMsCreated + 1;
            END
            
            FETCH NEXT FROM freq_cursor INTO @FreqType, @FreqInterval, @FreqUnit;
        END
        
        CLOSE freq_cursor;
        DEALLOCATE freq_cursor;
        
        DELETE FROM @FrequencyTypes;
        
        SET @ProcessedAssets = @ProcessedAssets + 1;
        
        -- Progress indicator every 10 assets
        IF @ProcessedAssets % 10 = 0
        BEGIN
            PRINT 'Processed ' + CAST(@ProcessedAssets AS NVARCHAR) + ' / ' + CAST(@TotalAssets AS NVARCHAR) + ' assets...';
        END
        
        FETCH NEXT FROM asset_cursor INTO @AssetId, @AssetCode, @AssetName, @LocationId;
    END
    
    CLOSE asset_cursor;
    DEALLOCATE asset_cursor;
    
    PRINT '';
    PRINT '========================================';
    PRINT 'PPM SEEDING COMPLETE!';
    PRINT '========================================';
    PRINT '';
    PRINT 'Summary:';
    PRINT '  Assets Processed: ' + CAST(@ProcessedAssets AS NVARCHAR);
    PRINT '  PPM Plans Created: ' + CAST(@TotalPPMsCreated AS NVARCHAR);
    PRINT '';
    
END TRY
BEGIN CATCH
    IF CURSOR_STATUS('global', 'asset_cursor') >= 0
    BEGIN
        CLOSE asset_cursor;
        DEALLOCATE asset_cursor;
    END
    
    PRINT '';
    PRINT 'ERROR: ' + ERROR_MESSAGE();
    PRINT 'Line: ' + CAST(ERROR_LINE() AS NVARCHAR);
END CATCH

-- Verification Report
PRINT 'Verification Report:';
PRINT '-------------------';
PRINT '';

-- PPM Plans by Frequency
PRINT 'PPM Plans by Frequency:';
SELECT 
    FrequencyType,
    COUNT(*) AS PlanCount
FROM [dbo].[PpmPlans]
WHERE IsActive = 1
GROUP BY FrequencyType
ORDER BY 
    CASE FrequencyType
        WHEN '1M' THEN 1
        WHEN '3M' THEN 2
        WHEN '6M' THEN 3
        WHEN '12M' THEN 4
    END;

PRINT '';
PRINT 'Assets with Complete PPM Coverage (all 4 frequencies):';
SELECT COUNT(*) AS AssetsWithAllFrequencies
FROM (
    SELECT AssetId
    FROM [dbo].[PpmPlans]
    WHERE IsActive = 1
    GROUP BY AssetId
    HAVING COUNT(DISTINCT FrequencyType) = 4
) AS Complete;

PRINT '';
PRINT 'Assets Missing PPM Plans:';
SELECT COUNT(*) AS AssetsMissingPPMs
FROM (
    SELECT a.Id
    FROM [dbo].[Assets] a
    LEFT JOIN [dbo].[PpmPlans] p ON a.Id = p.AssetId AND p.IsActive = 1
    WHERE a.AssetCode IS NOT NULL AND a.AssetCode != ''
    GROUP BY a.Id
    HAVING COUNT(DISTINCT p.FrequencyType) < 4
) AS Incomplete;

PRINT '';
PRINT 'Sample PPM Plans (First 10):';
SELECT TOP 10
    p.Id,
    a.AssetCode,
    p.Title,
    p.FrequencyType,
    p.NextRunDate,
    p.IsActive
FROM [dbo].[PpmPlans] p
INNER JOIN [dbo].[Assets] a ON p.AssetId = a.Id
ORDER BY a.AssetCode, 
    CASE p.FrequencyType
        WHEN '1M' THEN 1
        WHEN '3M' THEN 2
        WHEN '6M' THEN 3
        WHEN '12M' THEN 4
    END;

PRINT '';
PRINT 'PPM Plans ready for presentation!';
PRINT '';
GO

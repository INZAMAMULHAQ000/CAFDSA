using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BlazorApp1.Migrations
{
    /// <summary>
    /// Migration to fix hierarchical code prefixes.
    /// Ensures all codes follow the pattern:
    /// - Building: LocationCode-BuildingCode
    /// - Floor: LocationCode-BuildingCode-FloorCode
    /// - Room: LocationCode-BuildingCode-FloorCode-RoomCode
    /// - Asset: LocationCode-BuildingCode-FloorCode-RoomCode-AssetCode
    /// </summary>
    public partial class FixHierarchicalCodePrefixes : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // This migration uses SQL to update codes with proper parent prefixes
            // The order is critical: Buildings -> Floors -> Rooms -> Assets

            migrationBuilder.Sql(@"
-- ============================================
-- FIX HIERARCHICAL CODE PREFIXES
-- ============================================
-- This script updates all hierarchy codes to include full parent prefix chains
-- Order: Buildings -> Floors -> Rooms -> Assets

-- ============================================
-- STEP 1: Update Building codes
-- New format: LocationCode-BuildingCode (e.g., LOC001-B01)
-- ============================================

-- First, create a temp table to store the mapping of old to new Building codes
CREATE TABLE #BuildingCodeMapping (
    BuildingId INT PRIMARY KEY,
    OldBuildingCode NVARCHAR(100),
    NewBuildingCode NVARCHAR(200)
);

-- Populate the mapping table
INSERT INTO #BuildingCodeMapping (BuildingId, OldBuildingCode, NewBuildingCode)
SELECT
    b.Id,
    b.BuildingCode,
    -- If BuildingCode already starts with LocationCode, keep it as is
    -- Otherwise, prepend LocationCode
    CASE
        WHEN b.BuildingCode LIKE l.LocationCode + '-%' THEN b.BuildingCode
        ELSE l.LocationCode + '-' + b.BuildingCode
    END as NewBuildingCode
FROM Buildings b
INNER JOIN Locations l ON b.LocationId = l.Id
WHERE l.LocationCode IS NOT NULL AND b.BuildingCode IS NOT NULL;

-- Update Building codes
UPDATE b
SET b.BuildingCode = m.NewBuildingCode,
    b.ModifiedDate = GETDATE()
FROM Buildings b
INNER JOIN #BuildingCodeMapping m ON b.Id = m.BuildingId;

-- ============================================
-- STEP 2: Update Floor codes
-- New format: LocationCode-BuildingCode-FloorCode (e.g., LOC001-B01-F01)
-- ============================================

CREATE TABLE #FloorCodeMapping (
    FloorId INT PRIMARY KEY,
    OldFloorCode NVARCHAR(100),
    NewFloorCode NVARCHAR(300)
);

-- Populate the mapping table - extract base floor code and prepend full building prefix
INSERT INTO #FloorCodeMapping (FloorId, OldFloorCode, NewFloorCode)
SELECT
    f.Id,
    f.FloorCode,
    -- Build the new code from the full building code prefix
    CASE
        -- If FloorCode already matches the pattern BuildingCode-XXX, replace BuildingCode with full BuildingCode
        WHEN f.FloorCode LIKE b.BuildingCode + '-%' THEN
            b.BuildingCode + '-' + RIGHT(f.FloorCode, LEN(f.FloorCode) - LEN(b.BuildingCode) - 1)
        -- If FloorCode starts with new BuildingCode, keep as is
        WHEN f.FloorCode LIKE b.BuildingCode + '-%' THEN f.FloorCode
        -- Otherwise, append FloorCode to BuildingCode
        ELSE b.BuildingCode + '-' + f.FloorCode
    END as NewFloorCode
FROM Floors f
INNER JOIN Buildings b ON f.BuildingId = b.Id
WHERE b.BuildingCode IS NOT NULL AND f.FloorCode IS NOT NULL;

-- Update Floor codes
UPDATE f
SET f.FloorCode = m.NewFloorCode,
    f.ModifiedDate = GETDATE()
FROM Floors f
INNER JOIN #FloorCodeMapping m ON f.Id = m.FloorId;

-- ============================================
-- STEP 3: Update Room codes
-- New format: LocationCode-BuildingCode-FloorCode-RoomCode (e.g., LOC001-B01-F01-R01)
-- ============================================

CREATE TABLE #RoomCodeMapping (
    RoomId INT PRIMARY KEY,
    OldRoomCode NVARCHAR(100),
    NewRoomCode NVARCHAR(400)
);

-- Populate the mapping table
INSERT INTO #RoomCodeMapping (RoomId, OldRoomCode, NewRoomCode)
SELECT
    r.Id,
    r.RoomCode,
    CASE
        -- If RoomCode already starts with FloorCode, build from full FloorCode
        WHEN r.RoomCode LIKE f.FloorCode + '-%' THEN
            f.FloorCode + '-' + RIGHT(r.RoomCode, LEN(r.RoomCode) - LEN(f.FloorCode) - 1)
        -- If RoomCode starts with new FloorCode, keep as is
        WHEN r.RoomCode LIKE f.FloorCode + '-%' THEN r.RoomCode
        -- Otherwise, append RoomCode to FloorCode
        ELSE f.FloorCode + '-' + r.RoomCode
    END as NewRoomCode
FROM Rooms r
INNER JOIN Floors f ON r.FloorId = f.Id
WHERE f.FloorCode IS NOT NULL AND r.RoomCode IS NOT NULL;

-- Update Room codes
UPDATE r
SET r.RoomCode = m.NewRoomCode,
    r.ModifiedDate = GETDATE()
FROM Rooms r
INNER JOIN #RoomCodeMapping m ON r.Id = m.RoomId;

-- ============================================
-- STEP 4: Update Asset codes
-- New format: LocationCode-BuildingCode-FloorCode-RoomCode-AssetCode (e.g., LOC001-B01-F01-R01-AST001)
-- ============================================

CREATE TABLE #AssetCodeMapping (
    AssetId INT PRIMARY KEY,
    OldAssetCode NVARCHAR(100),
    NewAssetCode NVARCHAR(500)
);

-- Populate the mapping table
INSERT INTO #AssetCodeMapping (AssetId, OldAssetCode, NewAssetCode)
SELECT
    a.Id,
    a.AssetCode,
    CASE
        -- If AssetCode already starts with RoomCode, build from full RoomCode
        WHEN a.AssetCode LIKE r.RoomCode + '-%' THEN
            r.RoomCode + '-' + RIGHT(a.AssetCode, LEN(a.AssetCode) - LEN(r.RoomCode) - 1)
        -- If AssetCode starts with new RoomCode, keep as is
        WHEN a.AssetCode LIKE r.RoomCode + '-%' THEN a.AssetCode
        -- Otherwise, append AssetCode to RoomCode
        ELSE r.RoomCode + '-' + a.AssetCode
    END as NewAssetCode
FROM Assets a
INNER JOIN Rooms r ON a.RoomId = r.Id
WHERE r.RoomCode IS NOT NULL AND a.AssetCode IS NOT NULL;

-- Update Asset codes
UPDATE a
SET a.AssetCode = m.NewAssetCode,
    a.ModifiedDate = GETDATE()
FROM Assets a
INNER JOIN #AssetCodeMapping m ON a.Id = m.AssetId;

-- ============================================
-- STEP 5: Clean up temp tables
-- ============================================
DROP TABLE #BuildingCodeMapping;
DROP TABLE #FloorCodeMapping;
DROP TABLE #RoomCodeMapping;
DROP TABLE #AssetCodeMapping;

-- ============================================
-- STEP 6: Update unique indexes to accommodate longer codes
-- ============================================
");

            // Alter column lengths to accommodate longer codes
            migrationBuilder.AlterColumn<string>(
                name: "BuildingCode",
                table: "Buildings",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "FloorCode",
                table: "Floors",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "RoomCode",
                table: "Rooms",
                type: "nvarchar(400)",
                maxLength: 400,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "AssetCode",
                table: "Assets",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Revert column lengths
            migrationBuilder.AlterColumn<string>(
                name: "BuildingCode",
                table: "Buildings",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<string>(
                name: "FloorCode",
                table: "Floors",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(300)",
                oldMaxLength: 300);

            migrationBuilder.AlterColumn<string>(
                name: "RoomCode",
                table: "Rooms",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(400)",
                oldMaxLength: 400);

            migrationBuilder.AlterColumn<string>(
                name: "AssetCode",
                table: "Assets",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500);

            // Note: Code values cannot be automatically reverted as the transformation is not reversible
            // Manual intervention would be required to restore original codes
        }
    }
}

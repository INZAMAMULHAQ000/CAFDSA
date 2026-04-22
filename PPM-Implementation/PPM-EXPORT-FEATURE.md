# PPM Schedule Export Feature

## Overview
Implemented comprehensive Excel export functionality for PPM schedules with full recurring date calculations.

## Features Implemented

### 1. Single Asset Export
- **Location**: Asset PPM Detail Modal (popup when clicking asset in Year Matrix)
- **Button**: Green "Export" button in modal footer
- **Output**: Excel file with:
  - Asset details (Code, Name, Location, Building)
  - Separate sections for each frequency (1M, 3M, 6M, 12M)
  - Complete schedule table with:
    - Occurrence number
    - Scheduled date (dd/MM/yyyy format)
    - Day of week
  - Color-coded by frequency
  - All recurring dates calculated for 2 years ahead

### 2. Bulk Export (All Assets)
- **Location**: PPM Year Matrix page
- **Button**: Blue download icon button in top-right toolbar (next to green Excel export)
- **Output**: Excel file with:
  - All assets with active PPM plans
  - One row per asset per frequency
  - Columns:
    - Asset Code
    - Asset Name
    - Location
    - Building
    - Frequency
    - Start Date
    - Date 1, Date 2, Date 3... (all recurring dates)
  - Color-coded rows by frequency
  - Frozen header row and first 6 columns for easy navigation
  - Up to 2 years of recurring dates calculated

## Technical Implementation

### New Service: `PpmExportService.cs`
```csharp
- ExportAssetPpmScheduleAsync(int assetId, int yearsAhead = 2)
  → Exports single asset's PPM schedules with all frequencies
  
- ExportBulkPpmScheduleAsync(int yearsAhead = 2)
  → Exports all assets' PPM schedules in bulk format
  
- GenerateRecurringDates(PpmPlan plan, int yearsAhead)
  → Calculates all recurring dates using PpmService.AdvanceDate()
```

### Updated Files
1. **BlazorApp1/Services/PpmExportService.cs** (NEW)
   - Complete export service with ClosedXML integration
   
2. **BlazorApp1/Program.cs**
   - Registered PpmExportService as scoped service
   
3. **BlazorApp1/Components/Modals/AssetPpmDetailModal.razor**
   - Injected PpmExportService
   - Implemented ExportAssetPlans() method
   - Export button now functional
   
4. **BlazorApp1/Components/Pages/PpmYearMatrix.razor**
   - Injected PpmExportService (as BulkExportService)
   - Added bulk export button to toolbar
   - Implemented ExportBulkSchedules() method
   - Added CSS styling for bulk export button

## Export Format Examples

### Single Asset Export
```
PPM Schedule - Air Conditioner Unit 1
Asset Code: AC-001
Location: Main Campus
Building: Building A

Frequency: 1M
Start Date: 01/01/2027
Last Run: 01/12/2027
Next Run: 01/01/2028

Occurrence # | Scheduled Date | Day of Week
1           | 01/01/2028     | Monday
2           | 01/02/2028     | Tuesday
3           | 01/03/2028     | Wednesday
...
```

### Bulk Export
```
Asset Code | Asset Name | Location | Building | Frequency | Start Date | Date 1 | Date 2 | Date 3 | ...
AC-001     | AC Unit 1  | Campus   | Bldg A   | 1M        | 01/01/2027 | 01/01/2028 | 01/02/2028 | 01/03/2028 | ...
AC-001     | AC Unit 1  | Campus   | Bldg A   | 3M        | 01/01/2027 | 01/01/2028 | 01/04/2028 | 01/07/2028 | ...
```

## Color Coding
- **1M**: Light Blue (#E8EBFE)
- **3M**: Light Purple (#F3EAFF)
- **6M**: Light Green (#E0F7F0)
- **12M**: Light Orange (#FFF4E0)

## Usage

### Export Single Asset Schedule
1. Navigate to PPM Year Matrix
2. Click on any asset name to open the detail modal
3. Click the green "Export" button in the footer
4. Excel file downloads automatically: `PPM_Schedule_{AssetCode}_{Date}.xlsx`

### Export All Schedules (Bulk)
1. Navigate to PPM Year Matrix
2. Click the blue download icon button in the top-right toolbar
3. Excel file downloads automatically: `PPM_All_Schedules_{Date}.xlsx`

## Notes
- All dates are calculated using the existing `PpmService.AdvanceDate()` method
- Respects frequency rules (1M, 3M, 6M, 12M)
- Handles day-of-week and day-of-month constraints
- Respects EndDate if set, otherwise calculates for specified years ahead
- Uses ClosedXML library (already installed in project)
- File download uses existing JavaScript `downloadFile()` function

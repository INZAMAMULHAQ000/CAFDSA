# Excel Export Implementation TODO
# Yearly PPM Schedule Matrix

## OBJECTIVE
Export Yearly PPM Schedule Matrix into Excel with same structure as UI (PpmYearMatrix.razor)

## CURRENT STATE ANALYSIS
- ✅ PpmScheduleMatrixService exists and generates matrix data
- ✅ YearScheduleRowDto and WeekCellDto models exist
- ✅ PpmYearMatrix.razor UI component exists with 48-week grid
- ✅ MiniExcel package is already installed (v1.31.2)
- ✅ AssetExportService shows pattern for Excel exports
- ❌ No Excel export service for PPM matrix exists
- ❌ No export button in PpmYearMatrix.razor

## IMPLEMENTATION PLAN

### PHASE 1: Create Excel Export Service
**File**: `BlazorApp1/Services/PpmMatrixExportService.cs`

**Tasks**:
1. Create new service class `PpmMatrixExportService`
2. Inject `PpmScheduleMatrixService` dependency
3. Implement method: `ExportYearMatrixToExcelAsync(int year)`
4. Use MiniExcel to create workbook with proper structure
5. Implement 3-header-row structure:
   - Row 1: Quarters (Q1-Q4, merged cells)
   - Row 2: Months (Jan-Dec, 4 columns each)
   - Row 3: Weeks (W1-W4 for each month)
6. Fill data rows for each asset:
   - Column 1: S.No
   - Column 2: Asset Name (with Asset Code)
   - Column 3: Frequency
   - Columns 4-51: 48 week cells
7. Apply color logic to week cells:
   - Scheduled → GREEN (#27ae60)
   - Upcoming → YELLOW (#f1c40f)
   - Missed → RED (#e74c3c)
   - Empty → No fill
8. Apply styling:
   - Center align all cells
   - Add borders to all cells
   - Bold headers
   - Auto-fit columns (except week cells → fixed width)
9. Freeze panes: Top 3 rows + first 3 columns
10. Return byte[] for download

**Dependencies**:
- MiniExcelLibs (already installed)
- BlazorApp1.Models (YearScheduleRowDto, WeekCellDto)
- BlazorApp1.Services (PpmScheduleMatrixService)

### PHASE 2: Register Service in DI Container
**File**: `BlazorApp1/Program.cs`

**Tasks**:
1. Add service registration:
   ```csharp
   builder.Services.AddScoped<PpmMatrixExportService>();
   ```

### PHASE 3: Add Export Button to UI
**File**: `BlazorApp1/Components/Pages/PpmYearMatrix.razor`

**Tasks**:
1. Inject `PpmMatrixExportService` service
2. Add export button in top bar (right side, near refresh button)
3. Implement `ExportToExcel` method in @code block:
   - Call export service
   - Trigger file download with name: `PPM_Schedule_{Year}.xlsx`
4. Add loading state during export
5. Handle errors gracefully

**Button Design**:
- Icon: Excel icon (fa-file-excel)
- Tooltip: "Export to Excel"
- Position: After refresh button in top bar right

### PHASE 4: Testing & Validation
**Validation Checklist**:
- [ ] Excel file downloads with correct name
- [ ] File opens successfully in Excel
- [ ] Header rows match UI exactly:
  - [ ] Quarters (Q1-Q4) properly merged
  - [ ] Months (Jan-Dec) span 4 columns each
  - [ ] Weeks (W1-W4) repeat for each month
- [ ] Data rows display correctly:
  - [ ] S.No sequential numbering
  - [ ] Asset Name and Code displayed
  - [ ] Frequency shown
  - [ ] Week cells at correct positions
- [ ] Color coding matches UI:
  - [ ] Green for Scheduled
  - [ ] Yellow for Upcoming
  - [ ] Red for Missed
  - [ ] Transparent for Empty
- [ ] Styling applied:
  - [ ] All cells center-aligned
  - [ ] Borders present on all cells
  - [ ] Headers are bold
  - [ ] Column widths appropriate
- [ ] Freeze panes working:
  - [ ] Top 3 rows frozen
  - [ ] First 3 columns frozen
- [ ] Data accuracy:
  - [ ] Same number of rows as UI
  - [ ] Same cell positions as UI
  - [ ] Same colors as UI

## DETAILED IMPLEMENTATION NOTES

### Excel Structure Specification
```
Columns: 51 total
- Col 1: S.No (width: 44px)
- Col 2: Asset Name (width: 180px)
- Col 3: Frequency (width: 56px)
- Cols 4-51: 48 week cells (width: 24px each)

Header Rows:
- Row 1: 
  * Col 1-3: Empty (span 3 rows)
  * Col 4-15: Q1 (merged, 12 cols)
  * Col 16-27: Q2 (merged, 12 cols)
  * Col 28-39: Q3 (merged, 12 cols)
  * Col 40-51: Q4 (merged, 12 cols)

- Row 2:
  * Col 1-3: Empty (span 2 rows)
  * Col 4-7: Jan (merged, 4 cols)
  * Col 8-11: Feb (merged, 4 cols)
  * ... (repeat for all 12 months)

- Row 3:
  * Col 1: S.No
  * Col 2: Asset Name
  * Col 3: Frequency
  * Col 4-51: W1 W2 W3 W4 (repeated 12 times)
```

### Color Mapping (from UI)
- Scheduled: #27ae60 (green)
- Upcoming: #f1c40f (yellow)
- Missed: #e74c3c (red)
- Empty: transparent

### File Naming Convention
`PPM_Schedule_{Year}.xlsx`
Example: `PPM_Schedule_2026.xlsx`

## RISK MITIGATION
1. **MiniExcel Limitations**: Check if MiniExcel supports:
   - Cell merging for headers
   - Cell background colors
   - Freeze panes
   - Column width setting

   If not, consider switching to ClosedXML or EPPlus

2. **Performance**: Large datasets may cause:
   - Slow export
   - Memory issues

   Mitigation: Add loading indicator, consider pagination

3. **Data Consistency**: Ensure Excel matches UI exactly:
   - Use same data source (PpmScheduleMatrixService)
   - Don't recompute logic
   - Validate against UI output

## EXECUTION ORDER
1. ✅ Create TODO document (this file)
2. ⏭️ Create PpmMatrixExportService
3. ⏭️ Register service in Program.cs
4. ⏭️ Add export button to PpmYearMatrix.razor
5. ⏭️ Test and validate

## BACKUP PLAN
If MiniExcel doesn't support required features:
1. Install ClosedXML package
2. Update PpmMatrixExportService to use ClosedXML
3. Update Program.cs if needed
4. Re-test all functionality

## SUCCESS CRITERIA
✅ Excel export produces file that looks EXACTLY like UI
✅ All colors, headers, and data match perfectly
✅ File opens and displays correctly in Excel
✅ Export process is smooth with proper loading states

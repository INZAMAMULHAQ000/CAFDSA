# Multi-Frequency PPM System - Architecture

## System Architecture

```
┌─────────────────────────────────────────────────────────────────┐
│                         USER INTERFACE                          │
├─────────────────────────────────────────────────────────────────┤
│                                                                 │
│  ┌──────────────────────────────────────────────────────────┐  │
│  │           PPM Year Matrix Page                           │  │
│  │  ┌────────────────────────────────────────────────────┐  │  │
│  │  │  Frequency Filter: [All ▼] [1M] [3M] [6M] [12M]   │  │  │
│  │  └────────────────────────────────────────────────────┘  │  │
│  │                                                          │  │
│  │  ┌────────────────────────────────────────────────────┐  │  │
│  │  │  Asset Grid (Clickable)                            │  │  │
│  │  │  ┌──────────────────────────────────────────────┐  │  │  │
│  │  │  │ SITE01-01-01-R01-AST1 [1M] ████░░░░████░░░░  │  │  │  │
│  │  │  │ SITE01-01-01-R01-AST2 [3M] ░░░░████░░░░████  │  │  │  │
│  │  │  │ SITE01-01-01-R01-AST3 [6M] ░░░░░░░░████░░░░  │  │  │  │
│  │  │  └──────────────────────────────────────────────┘  │  │  │
│  │  └────────────────────────────────────────────────────┘  │  │
│  └──────────────────────────────────────────────────────────┘  │
│                              │                                  │
│                              │ Click Asset                      │
│                              ▼                                  │
│  ┌──────────────────────────────────────────────────────────┐  │
│  │         Asset PPM Detail Modal                           │  │
│  │  ┌────────────┐  ┌────────────┐  ┌────────────┐  ┌────┐ │  │
│  │  │    1M      │  │    3M      │  │    6M      │  │12M │ │  │
│  │  │  ✓ Active  │  │  ✓ Active  │  │ ✗ Missing  │  │✓   │ │  │
│  │  │  Next: ... │  │  Next: ... │  │  [Create]  │  │... │ │  │
│  │  │  [Edit]    │  │  [Edit]    │  │            │  │[E] │ │  │
│  │  └────────────┘  └────────────┘  └────────────┘  └────┘ │  │
│  └──────────────────────────────────────────────────────────┘  │
│                                                                 │
└─────────────────────────────────────────────────────────────────┘
                              │
                              ▼
┌─────────────────────────────────────────────────────────────────┐
│                       SERVICE LAYER                             │
├─────────────────────────────────────────────────────────────────┤
│                                                                 │
│  ┌──────────────────────────────────────────────────────────┐  │
│  │  PpmService                                              │  │
│  │  • GetPlansByAssetAsync(assetId)                        │  │
│  │  • GetAssetPpmSummaryAsync(assetId)                     │  │
│  │  • IsFrequencyAvailableAsync(assetId, frequency)        │  │
│  │  • GetAvailableFrequenciesAsync(assetId)                │  │
│  └──────────────────────────────────────────────────────────┘  │
│                                                                 │
│  ┌──────────────────────────────────────────────────────────┐  │
│  │  PpmScheduleMatrixService                                │  │
│  │  • GenerateYearMatrixAsync(year, frequencyFilter)       │  │
│  └──────────────────────────────────────────────────────────┘  │
│                                                                 │
└─────────────────────────────────────────────────────────────────┘
                              │
                              ▼
┌─────────────────────────────────────────────────────────────────┐
│                       DATA LAYER                                │
├─────────────────────────────────────────────────────────────────┤
│                                                                 │
│  ┌──────────────────────────────────────────────────────────┐  │
│  │  PpmPlans Table                                          │  │
│  │  ┌────────────────────────────────────────────────────┐  │  │
│  │  │ Id │ AssetId │ FrequencyType │ NextRunDate │ ...   │  │  │
│  │  ├────┼─────────┼───────────────┼─────────────┼───────┤  │  │
│  │  │ 1  │   123   │      1M       │  2026-05-01 │ ...   │  │  │
│  │  │ 2  │   123   │      3M       │  2026-06-01 │ ...   │  │  │
│  │  │ 3  │   123   │      6M       │  2026-07-01 │ ...   │  │  │
│  │  │ 4  │   123   │     12M       │  2026-12-01 │ ...   │  │  │
│  │  │ 5  │   456   │      1M       │  2026-05-15 │ ...   │  │  │
│  │  └────┴─────────┴───────────────┴─────────────┴───────┘  │  │
│  │                                                          │  │
│  │  Constraints:                                            │  │
│  │  • UNIQUE(AssetId, FrequencyType) ← Key constraint!     │  │
│  │  • FK to Assets table                                    │  │
│  │                                                          │  │
│  │  Indexes:                                                │  │
│  │  • IX_PpmPlans_FrequencyType (for filtering)            │  │
│  │  • IX_PpmPlans_Asset_Frequency (for lookups)            │  │
│  └──────────────────────────────────────────────────────────┘  │
│                                                                 │
└─────────────────────────────────────────────────────────────────┘
```

## Data Flow

### 1. Loading Year Matrix with Filter

```
User selects "1M" filter
        │
        ▼
PpmYearMatrix.razor
  selectedFrequency = "1M"
        │
        ▼
MatrixService.GenerateYearMatrixAsync(2026, "1M")
        │
        ▼
Database Query:
  SELECT * FROM PpmPlans 
  WHERE IsActive = 1 
    AND FrequencyType = '1M'
        │
        ▼
Returns: List<YearScheduleRowDto>
  - Only 1M frequency plans
        │
        ▼
UI displays filtered matrix
```

### 2. Opening Asset Detail Modal

```
User clicks asset "SITE01-01-01-R01-AST1"
        │
        ▼
PpmYearMatrix.razor
  ShowAssetDetail(assetId: 123)
        │
        ▼
AssetPpmDetailModal.razor
  IsVisible = true
  AssetId = 123
        │
        ▼
PpmService.GetAssetPpmSummaryAsync(123)
        │
        ▼
Database Queries:
  1. Get Asset details
  2. Get all PpmPlans for AssetId = 123
  3. Count WorkOrders for each plan
  4. Check JobPlan existence
        │
        ▼
Returns: AssetPpmSummaryDto
  {
    AssetId: 123,
    AssetCode: "SITE01-01-01-R01-AST1",
    AssetName: "Chiller Unit 1",
    Plan1M: { ... },
    Plan3M: { ... },
    Plan6M: null,
    Plan12M: { ... }
  }
        │
        ▼
Modal displays 4 frequency cards
  - 1M: Active (shows data)
  - 3M: Active (shows data)
  - 6M: Empty (shows create button)
  - 12M: Active (shows data)
```

### 3. Creating New Frequency Plan

```
User clicks "Create 6M Plan" in modal
        │
        ▼
AssetPpmDetailModal.razor
  CreatePlan("6M")
        │
        ▼
NavigationManager.NavigateTo(
  "/ppms/single?assetId=123&frequency=6M"
)
        │
        ▼
PpmSingleEntry.razor
  - Pre-fills AssetId = 123
  - Pre-selects FrequencyType = "6M"
  - User completes form
        │
        ▼
PpmService.SavePlanAsync(newPlan)
        │
        ▼
Database Insert:
  INSERT INTO PpmPlans 
  (AssetId, FrequencyType, ...)
  VALUES (123, '6M', ...)
        │
        ▼
Constraint Check:
  UNIQUE(123, '6M') ✓ OK
        │
        ▼
Success! New 6M plan created
```

## Component Relationships

```
┌─────────────────────────────────────────────────────────────┐
│                    PpmSelection.razor                       │
│                    (Entry Point)                            │
└────────────────────────┬────────────────────────────────────┘
                         │
         ┌───────────────┼───────────────┐
         │               │               │
         ▼               ▼               ▼
┌────────────────┐ ┌──────────────┐ ┌──────────────────┐
│ PpmSingleEntry │ │ PpmBulkEntry │ │ PpmYearMatrix    │
│                │ │              │ │                  │
│ • Create PPM   │ │ • Import     │ │ • View Matrix    │
│ • Edit PPM     │ │ • Validate   │ │ • Filter by Freq │
│ • Select Freq  │ │              │ │ • Click Asset    │
└────────────────┘ └──────────────┘ └────────┬─────────┘
                                              │
                                              ▼
                                    ┌──────────────────────┐
                                    │ AssetPpmDetailModal  │
                                    │                      │
                                    │ • Show all 4 freqs   │
                                    │ • Create missing     │
                                    │ • Edit existing      │
                                    │ • View WOs           │
                                    └──────────────────────┘
```

## Database Relationships

```
┌──────────────┐
│   Assets     │
│              │
│ • Id (PK)    │
│ • Code       │
│ • Name       │
└──────┬───────┘
       │
       │ 1:N (One asset, many PPM plans)
       │
       ▼
┌──────────────────────────────────────┐
│           PpmPlans                   │
│                                      │
│ • Id (PK)                            │
│ • AssetId (FK) ──────────────────┐   │
│ • FrequencyType                  │   │
│ • NextRunDate                    │   │
│ • ...                            │   │
│                                  │   │
│ UNIQUE(AssetId, FrequencyType) ◄─┘   │
└──────┬───────────────────────────────┘
       │
       │ 1:1 (One PPM, one job plan)
       │
       ▼
┌──────────────────┐
│    JobPlans      │
│                  │
│ • JobPlanId (PK) │
│ • PpmPlanId (FK) │
│ • Name           │
└──────┬───────────┘
       │
       │ 1:N (One job plan, many steps)
       │
       ▼
┌──────────────────┐
│  JobPlanSteps    │
│                  │
│ • StepId (PK)    │
│ • JobPlanId (FK) │
│ • StepNumber     │
│ • Description    │
└──────────────────┘
```

## Frequency Distribution Example

```
Asset: SITE01-01-01-R01-AST1 (Chiller Unit)
│
├── PPM Plan #1 (1M - Monthly)
│   ├── Next Run: 2026-05-01
│   ├── Job Plan: "Monthly Inspection"
│   │   ├── Step 1: Check refrigerant levels
│   │   ├── Step 2: Inspect electrical connections
│   │   └── Step 3: Clean filters
│   └── Work Orders: 12 (one per month)
│
├── PPM Plan #2 (3M - Quarterly)
│   ├── Next Run: 2026-06-01
│   ├── Job Plan: "Quarterly Service"
│   │   ├── Step 1: Full system inspection
│   │   ├── Step 2: Replace filters
│   │   ├── Step 3: Lubricate moving parts
│   │   └── Step 4: Test safety controls
│   └── Work Orders: 4 (one per quarter)
│
├── PPM Plan #3 (6M - Semi-Annual)
│   ├── Next Run: 2026-07-01
│   ├── Job Plan: "Deep Cleaning"
│   │   ├── Step 1: Complete system shutdown
│   │   ├── Step 2: Deep clean coils
│   │   ├── Step 3: Descale heat exchanger
│   │   └── Step 4: System restart and test
│   └── Work Orders: 2 (twice per year)
│
└── PPM Plan #4 (12M - Annual)
    ├── Next Run: 2026-12-01
    ├── Job Plan: "Annual Certification"
    │   ├── Step 1: Full system audit
    │   ├── Step 2: Pressure testing
    │   ├── Step 3: Efficiency testing
    │   ├── Step 4: Compliance documentation
    │   └── Step 5: Certification renewal
    └── Work Orders: 1 (once per year)
```

## State Management

```
┌─────────────────────────────────────────────────────────┐
│              PpmYearMatrix Component State              │
├─────────────────────────────────────────────────────────┤
│                                                         │
│  selectedYear: int = 2026                               │
│  selectedFrequency: string = "All"                      │
│  rows: List<YearScheduleRowDto>? = null                 │
│  isLoading: bool = true                                 │
│  showAssetModal: bool = false                           │
│  selectedAssetId: int = 0                               │
│                                                         │
└─────────────────────────────────────────────────────────┘
                         │
                         │ User changes frequency
                         ▼
┌─────────────────────────────────────────────────────────┐
│  selectedFrequency = "1M"                               │
│  LoadMatrix() triggered                                 │
│  isLoading = true                                       │
└─────────────────────────────────────────────────────────┘
                         │
                         │ Service call
                         ▼
┌─────────────────────────────────────────────────────────┐
│  rows = await MatrixService.GenerateYearMatrixAsync(   │
│    selectedYear,                                        │
│    selectedFrequency                                    │
│  )                                                      │
│  isLoading = false                                      │
└─────────────────────────────────────────────────────────┘
                         │
                         │ User clicks asset
                         ▼
┌─────────────────────────────────────────────────────────┐
│  selectedAssetId = 123                                  │
│  showAssetModal = true                                  │
└─────────────────────────────────────────────────────────┘
                         │
                         │ Modal loads
                         ▼
┌─────────────────────────────────────────────────────────┐
│         AssetPpmDetailModal Component State             │
├─────────────────────────────────────────────────────────┤
│                                                         │
│  IsVisible: bool = true                                 │
│  AssetId: int = 123                                     │
│  AssetSummary: AssetPpmSummaryDto? = null               │
│                                                         │
└─────────────────────────────────────────────────────────┘
                         │
                         │ Load summary
                         ▼
┌─────────────────────────────────────────────────────────┐
│  AssetSummary = await PpmService                        │
│    .GetAssetPpmSummaryAsync(AssetId)                    │
│                                                         │
│  AssetSummary = {                                       │
│    Plan1M: { ... },                                     │
│    Plan3M: { ... },                                     │
│    Plan6M: null,                                        │
│    Plan12M: { ... }                                     │
│  }                                                      │
└─────────────────────────────────────────────────────────┘
```

## Performance Considerations

### Indexes Impact

```
Query: Get all 1M frequency PPMs
WITHOUT INDEX:
  Table Scan → 10,000 rows → 500ms

WITH IX_PpmPlans_FrequencyType:
  Index Seek → 2,500 rows → 50ms
  
Performance Gain: 10x faster
```

### Composite Index Benefits

```
Query: Get all PPMs for Asset 123
WITHOUT INDEX:
  Table Scan → 10,000 rows → 500ms

WITH IX_PpmPlans_Asset_Frequency:
  Index Seek → 4 rows → 5ms
  
Performance Gain: 100x faster
```

## Security Considerations

### Constraint Protection

```
Attempt: Create duplicate 1M plan for Asset 123

Database:
  CHECK CONSTRAINT UQ_PpmPlans_Asset_Frequency
  (AssetId=123, FrequencyType='1M')
  
  EXISTING: (123, '1M') ✓ Found
  
  RESULT: Constraint Violation
  ERROR: Cannot insert duplicate key
  
Protection: ✓ Data integrity maintained
```

## Scalability

### Current System
- 1,000 assets × 1 PPM each = 1,000 rows
- Query time: ~50ms

### New System
- 1,000 assets × 4 PPMs each = 4,000 rows
- Query time with indexes: ~50ms (same!)
- Filtering reduces result set

### Growth Projection
- 10,000 assets × 4 PPMs = 40,000 rows
- With proper indexes: <100ms query time
- Acceptable performance ✓

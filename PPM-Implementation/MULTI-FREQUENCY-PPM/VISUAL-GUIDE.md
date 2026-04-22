# Multi-Frequency PPM System - Visual Guide

## Before vs After

### BEFORE: Single Frequency Per Asset

```
┌─────────────────────────────────────────────────────────────┐
│                    Year Matrix View                         │
├─────────────────────────────────────────────────────────────┤
│                                                             │
│  Asset                    Freq   Jan Feb Mar Apr May Jun    │
│  ─────────────────────────────────────────────────────────  │
│  SITE01-01-01-R01-AST1    1M     ■   ■   ■   ■   ■   ■     │
│  SITE01-01-01-R01-AST2    3M         ■       ■       ■     │
│  SITE01-01-01-R01-AST3    6M             ■           ■     │
│                                                             │
│  Problem: Each asset shows only ONE frequency!              │
│  Cannot see other maintenance schedules                     │
│                                                             │
└─────────────────────────────────────────────────────────────┘

User wants to add 3M maintenance to AST1:
❌ Cannot create - asset already has 1M plan
❌ Must delete 1M to create 3M
❌ Loses all 1M history and work orders
```

### AFTER: Multiple Frequencies Per Asset

```
┌─────────────────────────────────────────────────────────────┐
│                    Year Matrix View                         │
├─────────────────────────────────────────────────────────────┤
│                                                             │
│  Filter: [All ▼] [1M] [3M] [6M] [12M]  ← NEW FILTER!       │
│                                                             │
│  Asset                    Freq   Jan Feb Mar Apr May Jun    │
│  ─────────────────────────────────────────────────────────  │
│  SITE01-01-01-R01-AST1    1M     ■   ■   ■   ■   ■   ■     │
│  SITE01-01-01-R01-AST1    3M         ■       ■       ■     │
│  SITE01-01-01-R01-AST1    6M             ■           ■     │
│  SITE01-01-01-R01-AST1    12M                        ■     │
│  SITE01-01-01-R01-AST2    1M     ■   ■   ■   ■   ■   ■     │
│  SITE01-01-01-R01-AST2    3M         ■       ■       ■     │
│                                                             │
│  ✓ Same asset appears multiple times (one per frequency)   │
│  ✓ Click asset name to see all frequencies in modal        │
│  ✓ Filter to view specific frequency only                  │
│                                                             │
└─────────────────────────────────────────────────────────────┘

User wants to add 3M maintenance to AST1:
✅ Click AST1 → Opens modal
✅ See all 4 frequency slots
✅ Click "Create 3M Plan"
✅ All existing plans remain intact
```

## User Journey: Creating Multiple Frequencies

### Step 1: View Year Matrix

```
┌────────────────────────────────────────────────────────────────┐
│  PPM Year Matrix - 2026                                        │
├────────────────────────────────────────────────────────────────┤
│                                                                │
│  [← Back]  Year: [◄ 2026 ►]  Filter: [All ▼]  [🔄] [📊]      │
│                                                                │
│  ┌──────────────────────────────────────────────────────────┐ │
│  │ S.No │ Asset              │ Freq │ Jan │ Feb │ Mar │ ... │ │
│  ├──────┼────────────────────┼──────┼─────┼─────┼─────┼─────┤ │
│  │  1   │ Chiller Unit 1     │  1M  │  ■  │  ■  │  ■  │ ... │ │
│  │      │ SITE01-01-01-R01-1 │      │     │     │     │     │ │
│  │      │     👆 CLICK ME!    │      │     │     │     │     │ │
│  └──────┴────────────────────┴──────┴─────┴─────┴─────┴─────┘ │
│                                                                │
└────────────────────────────────────────────────────────────────┘
```

### Step 2: Asset Detail Modal Opens

```
┌────────────────────────────────────────────────────────────────┐
│  Chiller Unit 1                                          [✕]   │
│  SITE01-01-01-R01-1                    2 of 4 PPM Plans        │
├────────────────────────────────────────────────────────────────┤
│                                                                │
│  ┌──────────────────┐  ┌──────────────────┐                   │
│  │      1M          │  │      3M          │                   │
│  │   ✓ Active       │  │   ✓ Active       │                   │
│  ├──────────────────┤  ├──────────────────┤                   │
│  │ 📅 Next Run:     │  │ 📅 Next Run:     │                   │
│  │    May 01, 2026  │  │    Jun 01, 2026  │                   │
│  │                  │  │                  │                   │
│  │ 🕐 Last Run:     │  │ 🕐 Last Run:     │                   │
│  │    Apr 01, 2026  │  │    Mar 01, 2026  │                   │
│  │                  │  │                  │                   │
│  │ ✓ Tasks: 12      │  │ ✓ Tasks: 4       │                   │
│  │ ✓ Job Plan: 5    │  │ ✓ Job Plan: 8    │                   │
│  │                  │  │                  │                   │
│  │ [✏️ Edit]  [📋]  │  │ [✏️ Edit]  [📋]  │                   │
│  └──────────────────┘  └──────────────────┘                   │
│                                                                │
│  ┌──────────────────┐  ┌──────────────────┐                   │
│  │      6M          │  │      12M         │                   │
│  │  ✗ Not Created   │  │  ✗ Not Created   │                   │
│  ├──────────────────┤  ├──────────────────┤                   │
│  │                  │  │                  │                   │
│  │       ➕         │  │       ➕         │                   │
│  │                  │  │                  │                   │
│  │  No 6M plan      │  │  No 12M plan     │                   │
│  │                  │  │                  │                   │
│  │ [+ Create 6M]    │  │ [+ Create 12M]   │                   │
│  │     👆 CLICK!    │  │                  │                   │
│  └──────────────────┘  └──────────────────┘                   │
│                                                                │
├────────────────────────────────────────────────────────────────┤
│  ℹ️ Each asset can have up to 4 PPM plans (1M, 3M, 6M, 12M)  │
│                                      [📊 Export] [Close]       │
└────────────────────────────────────────────────────────────────┘
```

### Step 3: Create New Frequency Plan

```
┌────────────────────────────────────────────────────────────────┐
│  Create PPM Plan                                               │
├────────────────────────────────────────────────────────────────┤
│                                                                │
│  Asset: Chiller Unit 1 (SITE01-01-01-R01-1)  ← Pre-filled!    │
│                                                                │
│  Frequency: [6M ▼]  ← Pre-selected!                            │
│                                                                │
│  Start Date: [2026-05-01]                                      │
│                                                                │
│  Title: [PPM - Chiller Unit 1 - 6M]                            │
│                                                                │
│  Description:                                                  │
│  ┌──────────────────────────────────────────────────────────┐ │
│  │ Semi-annual deep cleaning and inspection                 │ │
│  └──────────────────────────────────────────────────────────┘ │
│                                                                │
│  [Cancel]  [Save PPM Plan]                                     │
│                                                                │
└────────────────────────────────────────────────────────────────┘
```

### Step 4: Success - All Frequencies Visible

```
┌────────────────────────────────────────────────────────────────┐
│  PPM Year Matrix - 2026                                        │
├────────────────────────────────────────────────────────────────┤
│                                                                │
│  Filter: [All ▼]  ← Shows all frequencies                      │
│                                                                │
│  ┌──────────────────────────────────────────────────────────┐ │
│  │ S.No │ Asset              │ Freq │ Jan │ Feb │ ... │ Dec │ │
│  ├──────┼────────────────────┼──────┼─────┼─────┼─────┼─────┤ │
│  │  1   │ Chiller Unit 1     │  1M  │  ■  │  ■  │ ... │  ■  │ │
│  │  2   │ Chiller Unit 1     │  3M  │     │  ■  │ ... │     │ │
│  │  3   │ Chiller Unit 1     │  6M  │     │     │ ... │  ■  │ │
│  │      │                    │      │     │     │     │     │ │
│  │      │  ✓ Now has 3 PPM plans!                           │ │
│  └──────┴────────────────────┴──────┴─────┴─────┴─────┴─────┘ │
│                                                                │
└────────────────────────────────────────────────────────────────┘
```

## Filtering Feature

### View All Frequencies

```
Filter: [All ▼]

┌─────────────────────────────────────────────────────────┐
│ Asset A - 1M   ■ ■ ■ ■ ■ ■ ■ ■ ■ ■ ■ ■                 │
│ Asset A - 3M     ■     ■     ■     ■                   │
│ Asset A - 6M         ■           ■                     │
│ Asset B - 1M   ■ ■ ■ ■ ■ ■ ■ ■ ■ ■ ■ ■                 │
│ Asset B - 12M                      ■                   │
│ Asset C - 3M     ■     ■     ■     ■                   │
└─────────────────────────────────────────────────────────┘
Shows: 6 rows (all frequencies)
```

### Filter by 1M Only

```
Filter: [1M ▼]

┌─────────────────────────────────────────────────────────┐
│ Asset A - 1M   ■ ■ ■ ■ ■ ■ ■ ■ ■ ■ ■ ■                 │
│ Asset B - 1M   ■ ■ ■ ■ ■ ■ ■ ■ ■ ■ ■ ■                 │
└─────────────────────────────────────────────────────────┘
Shows: 2 rows (only monthly maintenance)
```

### Filter by 3M Only

```
Filter: [3M ▼]

┌─────────────────────────────────────────────────────────┐
│ Asset A - 3M     ■     ■     ■     ■                   │
│ Asset C - 3M     ■     ■     ■     ■                   │
└─────────────────────────────────────────────────────────┘
Shows: 2 rows (only quarterly maintenance)
```

## Modal States

### Asset with All 4 Frequencies

```
┌────────────────────────────────────────────────────────┐
│  Critical Equipment X              4 of 4 PPM Plans    │
├────────────────────────────────────────────────────────┤
│  ┌──────────┐ ┌──────────┐ ┌──────────┐ ┌──────────┐ │
│  │   1M ✓   │ │   3M ✓   │ │   6M ✓   │ │  12M ✓   │ │
│  │  Active  │ │  Active  │ │  Active  │ │  Active  │ │
│  │  [Edit]  │ │  [Edit]  │ │  [Edit]  │ │  [Edit]  │ │
│  └──────────┘ └──────────┘ └──────────┘ └──────────┘ │
│                                                        │
│  ✓ Complete maintenance coverage!                     │
└────────────────────────────────────────────────────────┘
```

### Asset with No Frequencies

```
┌────────────────────────────────────────────────────────┐
│  New Equipment Y                   0 of 4 PPM Plans    │
├────────────────────────────────────────────────────────┤
│  ┌──────────┐ ┌──────────┐ ┌──────────┐ ┌──────────┐ │
│  │   1M ✗   │ │   3M ✗   │ │   6M ✗   │ │  12M ✗   │ │
│  │ Missing  │ │ Missing  │ │ Missing  │ │ Missing  │ │
│  │ [Create] │ │ [Create] │ │ [Create] │ │ [Create] │ │
│  └──────────┘ └──────────┘ └──────────┘ └──────────┘ │
│                                                        │
│  ⚠️ No maintenance plans configured                    │
└────────────────────────────────────────────────────────┘
```

### Asset with Mixed Frequencies

```
┌────────────────────────────────────────────────────────┐
│  Standard Equipment Z              2 of 4 PPM Plans    │
├────────────────────────────────────────────────────────┤
│  ┌──────────┐ ┌──────────┐ ┌──────────┐ ┌──────────┐ │
│  │   1M ✓   │ │   3M ✗   │ │   6M ✗   │ │  12M ✓   │ │
│  │  Active  │ │ Missing  │ │ Missing  │ │  Active  │ │
│  │  [Edit]  │ │ [Create] │ │ [Create] │ │  [Edit]  │ │
│  └──────────┘ └──────────┘ └──────────┘ └──────────┘ │
│                                                        │
│  ℹ️ Consider adding 3M and 6M maintenance              │
└────────────────────────────────────────────────────────┘
```

## Data Structure Visualization

### Database: Before

```
PpmPlans Table
┌────┬─────────┬──────────────┬─────────────┐
│ Id │ AssetId │ FrequencyType│ NextRunDate │
├────┼─────────┼──────────────┼─────────────┤
│ 1  │   100   │     1M       │ 2026-05-01  │
│ 2  │   101   │     3M       │ 2026-06-01  │
│ 3  │   102   │     6M       │ 2026-07-01  │
└────┴─────────┴──────────────┴─────────────┘

Constraint: UNIQUE(AssetId)
Problem: ❌ Asset 100 cannot have another PPM
```

### Database: After

```
PpmPlans Table
┌────┬─────────┬──────────────┬─────────────┐
│ Id │ AssetId │ FrequencyType│ NextRunDate │
├────┼─────────┼──────────────┼─────────────┤
│ 1  │   100   │     1M       │ 2026-05-01  │
│ 2  │   100   │     3M       │ 2026-06-01  │ ← Same asset!
│ 3  │   100   │     6M       │ 2026-07-01  │ ← Same asset!
│ 4  │   100   │    12M       │ 2026-12-01  │ ← Same asset!
│ 5  │   101   │     1M       │ 2026-05-15  │
│ 6  │   101   │     3M       │ 2026-06-15  │ ← Same asset!
└────┴─────────┴──────────────┴─────────────┘

Constraint: UNIQUE(AssetId, FrequencyType)
Solution: ✓ Asset 100 has 4 different frequencies!
```

## Real-World Example

### Scenario: Hospital Chiller Unit

```
Asset: HOSP-HVAC-CH01 (Critical Chiller)

┌─────────────────────────────────────────────────────────┐
│                    Maintenance Schedule                 │
├─────────────────────────────────────────────────────────┤
│                                                         │
│  1M - Monthly Inspection                                │
│  ├─ Check refrigerant levels                            │
│  ├─ Inspect electrical connections                      │
│  ├─ Clean filters                                       │
│  └─ Test safety controls                                │
│                                                         │
│  3M - Quarterly Service                                 │
│  ├─ Replace filters                                     │
│  ├─ Lubricate moving parts                              │
│  ├─ Test all sensors                                    │
│  └─ Calibrate controls                                  │
│                                                         │
│  6M - Semi-Annual Deep Clean                            │
│  ├─ System shutdown                                     │
│  ├─ Deep clean coils                                    │
│  ├─ Descale heat exchanger                              │
│  └─ Full system test                                    │
│                                                         │
│  12M - Annual Certification                             │
│  ├─ Complete system audit                               │
│  ├─ Pressure testing                                    │
│  ├─ Efficiency testing                                  │
│  ├─ Compliance documentation                            │
│  └─ Certification renewal                               │
│                                                         │
└─────────────────────────────────────────────────────────┘

Result: Comprehensive maintenance coverage!
        All frequencies tracked separately
        Each with own job plan and work orders
```

## Color Coding

### Frequency Badges

```
┌──────┐  ┌──────┐  ┌──────┐  ┌──────┐
│  1M  │  │  3M  │  │  6M  │  │ 12M  │
│ Blue │  │Purple│  │Green │  │Orange│
└──────┘  └──────┘  └──────┘  └──────┘
```

### Status Indicators

```
┌─────────┐  ┌──────────┐  ┌─────────┐
│ Active  │  │ Inactive │  │ Missing │
│  Green  │  │   Red    │  │  Gray   │
└─────────┘  └──────────┘  └─────────┘
```

### Work Order Status

```
┌───────────┐  ┌──────────┐  ┌────────┐
│ Scheduled │  │ Upcoming │  │ Missed │
│   Green   │  │  Yellow  │  │  Red   │
└───────────┘  └──────────┘  └────────┘
```

## Summary

### What Users See

✅ **Year Matrix**: All frequencies for all assets
✅ **Filter Dropdown**: Focus on specific frequency
✅ **Clickable Assets**: Quick access to details
✅ **Modal View**: All 4 frequencies at a glance
✅ **Create Buttons**: Easy to add missing frequencies
✅ **Edit Links**: Quick navigation to existing plans

### What Users Get

✅ **Complete Coverage**: Up to 4 maintenance schedules per asset
✅ **Better Visibility**: See all frequencies in one place
✅ **Easy Management**: Create, edit, view from one modal
✅ **Smart Filtering**: Focus on what matters
✅ **Data Integrity**: System prevents duplicates

### What System Ensures

✅ **No Duplicates**: Constraint prevents same frequency twice
✅ **Fast Queries**: Indexes ensure quick loading
✅ **Data Safety**: Cascade delete maintains integrity
✅ **Scalability**: Handles thousands of assets
✅ **Backward Compatible**: Existing data works as-is

---

**This visual guide shows exactly what users will experience after implementation!**

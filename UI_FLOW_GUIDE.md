# Hierarchical Location System - UI Flow Guide

## Visual Walkthrough

This guide shows exactly what the user sees and experiences when using the hierarchical location system.

---

## 📱 Initial State - All Dropdowns Disabled

When the user first opens the Work Order form:

```
┌─────────────────────────────────────────────────────────────────┐
│ Location Hierarchy                                              │
├─────────────────────────────────────────────────────────────────┤
│                                                                 │
│ Location    [No selection ▼]                             [+]   │
│             ↑ ENABLED - User can select                        │
│                                                                 │
│ Building    [No selection ▼]                             [+]   │
│             ↑ DISABLED - Grayed out                            │
│                                                                 │
│ Floor       [No selection ▼]                             [+]   │
│             ↑ DISABLED - Grayed out                            │
│                                                                 │
│ Room        [No selection ▼]                             [+]   │
│             ↑ DISABLED - Grayed out                            │
│                                                                 │
│ Asset       [No selection ▼]                             [+]   │
│             ↑ DISABLED - Grayed out                            │
│                                                                 │
└─────────────────────────────────────────────────────────────────┘
```

**User Action**: Click on Location dropdown

---

## 🔽 Step 1 - Location Dropdown Opens

```
┌─────────────────────────────────────────────────────────────────┐
│ Location Hierarchy                                              │
├─────────────────────────────────────────────────────────────────┤
│                                                                 │
│ Location    [No selection ▼]                             [+]   │
│             ┌─────────────────────────────────┐                │
│             │ 🔍 Search locations...          │                │
│             ├─────────────────────────────────┤                │
│             │ Main Campus                     │ ◄── Hover      │
│             │ Research Lab                    │                │
│             │ Admin Office                    │                │
│             │ Building 4                      │                │
│             │ Building 5                      │                │
│             └─────────────────────────────────┘                │
│                                                                 │
│ Building    [No selection ▼]                             [+]   │
│ Floor       [No selection ▼]                             [+]   │
│ Room        [No selection ▼]                             [+]   │
│ Asset       [No selection ▼]                             [+]   │
│                                                                 │
└─────────────────────────────────────────────────────────────────┘
```

**User Action**: Click "Main Campus"

---

## ✅ Step 2 - Location Selected, Building Enabled

```
┌─────────────────────────────────────────────────────────────────┐
│ Location Hierarchy                                              │
├─────────────────────────────────────────────────────────────────┤
│                                                                 │
│ Location    [Main Campus ▼]                              [+]   │
│             ↑ SELECTED ✓                                        │
│                                                                 │
│ Building    [Select Building ▼]                          [+]   │
│             ↑ NOW ENABLED - User can select                    │
│             ↑ Loading buildings...                             │
│                                                                 │
│ Floor       [No selection ▼]                             [+]   │
│             ↑ Still DISABLED                                   │
│                                                                 │
│ Room        [No selection ▼]                             [+]   │
│             ↑ Still DISABLED                                   │
│                                                                 │
│ Asset       [No selection ▼]                             [+]   │
│             ↑ Still DISABLED                                   │
│                                                                 │
└─────────────────────────────────────────────────────────────────┘
```

**User Action**: Click on Building dropdown

---

## 🔽 Step 3 - Building Dropdown Opens

```
┌─────────────────────────────────────────────────────────────────┐
│ Location Hierarchy                                              │
├─────────────────────────────────────────────────────────────────┤
│                                                                 │
│ Location    [Main Campus ▼]                              [+]   │
│                                                                 │
│ Building    [Select Building ▼]                          [+]   │
│             ┌─────────────────────────────────┐                │
│             │ 🔍 Search buildings...          │                │
│             ├─────────────────────────────────┤                │
│             │ Main Campus (MC01)              │ ◄── Hover      │
│             │ Research Lab (RL02)             │                │
│             │ Admin Office (AO03)             │                │
│             │ Building 4                      │                │
│             │ Building 5                      │                │
│             └─────────────────────────────────┘                │
│                                                                 │
│ Floor       [No selection ▼]                             [+]   │
│ Room        [No selection ▼]                             [+]   │
│ Asset       [No selection ▼]                             [+]   │
│                                                                 │
└─────────────────────────────────────────────────────────────────┘
```

**User Action**: Click "Main Campus (MC01)"

---

## ✅ Step 4 - Building Selected, Floor Enabled

```
┌─────────────────────────────────────────────────────────────────┐
│ Location Hierarchy                                              │
├─────────────────────────────────────────────────────────────────┤
│                                                                 │
│ Location    [Main Campus ▼]                              [+]   │
│             ↑ SELECTED ✓                                        │
│                                                                 │
│ Building    [Main Campus (MC01) ▼]                       [+]   │
│             ↑ SELECTED ✓                                        │
│                                                                 │
│ Floor       [Select Floor ▼]                             [+]   │
│             ↑ NOW ENABLED - User can select                    │
│             ↑ Loading floors for Main Campus...                │
│                                                                 │
│ Room        [No selection ▼]                             [+]   │
│             ↑ Still DISABLED                                   │
│                                                                 │
│ Asset       [No selection ▼]                             [+]   │
│             ↑ Still DISABLED                                   │
│                                                                 │
└─────────────────────────────────────────────────────────────────┘
```

**User Action**: Click on Floor dropdown

---

## 🔽 Step 5 - Floor Dropdown Opens

```
┌─────────────────────────────────────────────────────────────────┐
│ Location Hierarchy                                              │
├─────────────────────────────────────────────────────────────────┤
│                                                                 │
│ Location    [Main Campus ▼]                              [+]   │
│ Building    [Main Campus (MC01) ▼]                       [+]   │
│                                                                 │
│ Floor       [Select Floor ▼]                             [+]   │
│             ┌─────────────────────────────────┐                │
│             │ 🔍 Search floors...             │                │
│             ├─────────────────────────────────┤                │
│             │ Ground Floor                    │ ◄── Hover      │
│             │ First Floor                     │                │
│             │ Second Floor                    │                │
│             └─────────────────────────────────┘                │
│             ↑ Only floors for Main Campus shown                │
│                                                                 │
│ Room        [No selection ▼]                             [+]   │
│ Asset       [No selection ▼]                             [+]   │
│                                                                 │
└─────────────────────────────────────────────────────────────────┘
```

**User Action**: Click "Ground Floor"

---

## ✅ Step 6 - Floor Selected, Room Enabled

```
┌─────────────────────────────────────────────────────────────────┐
│ Location Hierarchy                                              │
├─────────────────────────────────────────────────────────────────┤
│                                                                 │
│ Location    [Main Campus ▼]                              [+]   │
│ Building    [Main Campus (MC01) ▼]                       [+]   │
│ Floor       [Ground Floor ▼]                             [+]   │
│             ↑ SELECTED ✓                                        │
│                                                                 │
│ Room        [Select Room ▼]                              [+]   │
│             ↑ NOW ENABLED - User can select                    │
│             ↑ Loading rooms for Ground Floor...                │
│                                                                 │
│ Asset       [No selection ▼]                             [+]   │
│             ↑ Still DISABLED                                   │
│                                                                 │
└─────────────────────────────────────────────────────────────────┘
```

**User Action**: Click on Room dropdown

---

## 🔽 Step 7 - Room Dropdown Opens

```
┌─────────────────────────────────────────────────────────────────┐
│ Location Hierarchy                                              │
├─────────────────────────────────────────────────────────────────┤
│                                                                 │
│ Location    [Main Campus ▼]                              [+]   │
│ Building    [Main Campus (MC01) ▼]                       [+]   │
│ Floor       [Ground Floor ▼]                             [+]   │
│                                                                 │
│ Room        [Select Room ▼]                              [+]   │
│             ┌─────────────────────────────────┐                │
│             │ 🔍 Search rooms...              │                │
│             ├─────────────────────────────────┤                │
│             │ Room 101                        │ ◄── Hover      │
│             │ Room 102                        │                │
│             │ Room 103                        │                │
│             └─────────────────────────────────┘                │
│             ↑ Only rooms on Ground Floor shown                 │
│                                                                 │
│ Asset       [No selection ▼]                             [+]   │
│                                                                 │
└─────────────────────────────────────────────────────────────────┘
```

**User Action**: Click "Room 101"

---

## ✅ Step 8 - Room Selected, Asset Enabled

```
┌─────────────────────────────────────────────────────────────────┐
│ Location Hierarchy                                              │
├─────────────────────────────────────────────────────────────────┤
│                                                                 │
│ Location    [Main Campus ▼]                              [+]   │
│ Building    [Main Campus (MC01) ▼]                       [+]   │
│ Floor       [Ground Floor ▼]                             [+]   │
│ Room        [Room 101 ▼]                                 [+]   │
│             ↑ SELECTED ✓                                        │
│                                                                 │
│ Asset       [Select Asset ▼]                             [+]   │
│             ↑ NOW ENABLED - User can select                    │
│             ↑ Loading assets in Room 101...                    │
│                                                                 │
└─────────────────────────────────────────────────────────────────┘
```

**User Action**: Click on Asset dropdown

---

## 🔽 Step 9 - Asset Dropdown Opens

```
┌─────────────────────────────────────────────────────────────────┐
│ Location Hierarchy                                              │
├─────────────────────────────────────────────────────────────────┤
│                                                                 │
│ Location    [Main Campus ▼]                              [+]   │
│ Building    [Main Campus (MC01) ▼]                       [+]   │
│ Floor       [Ground Floor ▼]                             [+]   │
│ Room        [Room 101 ▼]                                 [+]   │
│                                                                 │
│ Asset       [Select Asset ▼]                             [+]   │
│             ┌──────────────────────────────────────────┐       │
│             │ 🔍 Search assets...                      │       │
│             ├──────────────────────────────────────────┤       │
│             │ AC-101-001 - Air Conditioner Unit        │ ◄─┐   │
│             │ PC-101-001 - Desktop Computer            │   │   │
│             └──────────────────────────────────────────┘   │   │
│             ↑ Only assets in Room 101 shown               Hover│
│                                                                 │
└─────────────────────────────────────────────────────────────────┘
```

**User Action**: Click "AC-101-001 - Air Conditioner Unit"

---

## ✅ Step 10 - Complete Hierarchy Selected

```
┌─────────────────────────────────────────────────────────────────┐
│ Location Hierarchy                                              │
├─────────────────────────────────────────────────────────────────┤
│                                                                 │
│ Location    [Main Campus ▼]                              [+]   │
│             ✓ SELECTED                                          │
│                                                                 │
│ Building    [Main Campus (MC01) ▼]                       [+]   │
│             ✓ SELECTED                                          │
│                                                                 │
│ Floor       [Ground Floor ▼]                             [+]   │
│             ✓ SELECTED                                          │
│                                                                 │
│ Room        [Room 101 ▼]                                 [+]   │
│             ✓ SELECTED                                          │
│                                                                 │
│ Asset       [AC-101-001 - Air Conditioner Unit ▼]        [+]   │
│             ✓ SELECTED                                          │
│                                                                 │
└─────────────────────────────────────────────────────────────────┘

✅ Full hierarchy selected!
✅ WorkOrder will save with:
   - LocationId = 1
   - BuildingId = 1
   - FloorId = 1
   - RoomId = 1
   - AssetId = 1
```

---

## 🔄 Reset Behavior - Changing Parent

**Scenario**: User changes Building selection

### Before Change:
```
Location    [Main Campus ▼]           ✓
Building    [Main Campus (MC01) ▼]    ✓
Floor       [Ground Floor ▼]          ✓
Room        [Room 101 ▼]              ✓
Asset       [AC-101-001... ▼]         ✓
```

**User Action**: Click Building dropdown and select "Research Lab (RL02)"

### After Change:
```
Location    [Main Campus ▼]           ✓ (unchanged)
Building    [Research Lab (RL02) ▼]   ✓ (changed)
Floor       [Select Floor ▼]          ⚠️ RESET (enabled)
Room        [No selection ▼]          ⚠️ RESET (disabled)
Asset       [No selection ▼]          ⚠️ RESET (disabled)
```

**Result**: All child selections automatically reset to prevent invalid relationships.

---

## ➕ Add New Item Flow

**Scenario**: User wants to add a new Floor

### Step 1: Click "+" Button
```
┌─────────────────────────────────────────────────────────────────┐
│ Location    [Main Campus ▼]                              [+]   │
│ Building    [Main Campus (MC01) ▼]                       [+]   │
│ Floor       [Ground Floor ▼]                             [+] ◄─┐
│                                                              Click
└─────────────────────────────────────────────────────────────────┘
```

### Step 2: Modal Opens
```
┌─────────────────────────────────────────────────────────────────┐
│                                                                 │
│                    ┌──────────────────────────┐                │
│                    │  🏢 Add New Floor        │                │
│                    ├──────────────────────────┤                │
│                    │                          │                │
│                    │  Floor Name *            │                │
│                    │  [Third Floor_____]      │                │
│                    │                          │                │
│                    │  Building *              │                │
│                    │  [Main Campus (MC01) ▼]  │                │
│                    │  ↑ Auto-filled           │                │
│                    │  ↑ Disabled (locked)     │                │
│                    │                          │                │
│                    │  [Cancel]  [💾 Save]     │                │
│                    │                          │                │
│                    └──────────────────────────┘                │
│                                                                 │
└─────────────────────────────────────────────────────────────────┘
```

### Step 3: After Save
```
┌─────────────────────────────────────────────────────────────────┐
│ Location    [Main Campus ▼]                              [+]   │
│ Building    [Main Campus (MC01) ▼]                       [+]   │
│ Floor       [Select Floor ▼]                             [+]   │
│             ┌─────────────────────────────────┐                │
│             │ Ground Floor                    │                │
│             │ First Floor                     │                │
│             │ Second Floor                    │                │
│             │ Third Floor                     │ ◄── NEW!       │
│             └─────────────────────────────────┘                │
│                                                                 │
└─────────────────────────────────────────────────────────────────┘
```

---

## 🔍 Search/Filter Behavior

**Scenario**: User types in dropdown search

### Typing "first"
```
┌─────────────────────────────────────────────────────────────────┐
│ Floor       [Select Floor ▼]                             [+]   │
│             ┌─────────────────────────────────┐                │
│             │ 🔍 first___                     │ ◄── User typing│
│             ├─────────────────────────────────┤                │
│             │ First Floor                     │ ◄── Matches    │
│             └─────────────────────────────────┘                │
│             ↑ Other floors hidden (filtered)                   │
│                                                                 │
└─────────────────────────────────────────────────────────────────┘
```

---

## ⚠️ Validation Messages

### Scenario 1: Required Field Missing
```
┌─────────────────────────────────────────────────────────────────┐
│                    ┌──────────────────────────┐                │
│                    │  🏢 Add New Floor        │                │
│                    ├──────────────────────────┤                │
│                    │                          │                │
│                    │  Floor Name *            │                │
│                    │  [____________]           │                │
│                    │  ⚠️ Floor name required  │ ◄── Error      │
│                    │                          │                │
│                    │  [Cancel]  [💾 Save]     │                │
│                    │                          │                │
│                    └──────────────────────────┘                │
└─────────────────────────────────────────────────────────────────┘
```

### Scenario 2: Incomplete Hierarchy Warning
```
┌─────────────────────────────────────────────────────────────────┐
│ ⚠️ Warning: Building selection is required                      │
├─────────────────────────────────────────────────────────────────┤
│ Location    [Main Campus ▼]                              [+]   │
│ Building    [No selection ▼]                             [+]   │
│             ↑ Required!                                         │
└─────────────────────────────────────────────────────────────────┘
```

---

## 📊 Summary of User Experience

### What Users Love ❤️
✅ **Intuitive**: Clear visual feedback on what's enabled/disabled
✅ **Fast**: Instant cascading, no page reloads
✅ **Safe**: Can't make invalid selections
✅ **Convenient**: Quick-add buttons for new items
✅ **Smart**: Auto-reset prevents orphaned data

### Key UX Principles Applied
1. **Progressive Disclosure**: Only show relevant options
2. **Immediate Feedback**: Visual state changes instantly
3. **Error Prevention**: Disabled state prevents mistakes
4. **Efficiency**: Minimal clicks to complete task
5. **Consistency**: Same pattern for all levels

---

This UI flow provides a smooth, enterprise-grade user experience that guides users through the hierarchical selection process naturally and efficiently.

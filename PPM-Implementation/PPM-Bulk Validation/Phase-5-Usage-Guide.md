# Phase 5 - Work Order Generation Usage Guide

## Quick Start

### Step 1: Navigate to PPM Management
1. Go to the main menu
2. Click on "PPM Management" or navigate to `/ppms`
3. Select "Single Entry" to access the PPM schedules page

### Step 2: Select PPM Plans
1. View the list of all PPM schedules
2. Use checkboxes to select one or more PPM plans
3. You can select multiple plans for bulk work order generation
4. The "Generate Work Orders" button will appear when plans are selected

### Step 3: Configure SLA Times
1. Click the "Generate Work Orders" button
2. A modal will open with SLA configuration options:
   - **Schedule Time**: Time of day for the work (default: 12:00 AM)
   - **Response Time**: Hours after schedule time to respond (default: 10 hours)
   - **Attend Time**: Hours after schedule time to attend (default: 5 hours)
   - **Resolve Time**: Days after schedule time to resolve (default: 3 days)
3. Adjust the times as needed or use the defaults
4. Click "Confirm & Generate"

### Step 4: View Generated Work Orders
1. After successful generation, work order cards will appear below the PPM table
2. Each card shows:
   - Work order number (e.g., WO-000123)
   - Description
   - Asset name
   - Scheduled date
   - SLA countdown with color coding
   - Status badge
3. Click any card to navigate to the full work order details

## Features

### Bulk Generation
- Select multiple PPM plans at once
- All work orders are created in a single transaction
- If any creation fails, the entire batch is rolled back
- Success notification shows the count of created work orders

### SLA Configuration
- Flexible time configuration per generation batch
- Times are relative to the scheduled date
- All SLA times are automatically calculated and stored
- SLA status starts as "PENDING"

### Work Order Details
Each generated work order includes:
- Unique task number (auto-generated)
- Title: "PPM - {AssetName} - {PlanTitle}"
- Type: Maintenance
- Service Type: PPM
- Status: Open
- Priority: Medium
- Asset and location hierarchy
- Scheduled date/time
- SLA due times (Respond, Attend, Resolve)
- SLA status tracking

### PPM Plan Updates
After work order generation:
- LastRunDate is set to the current NextRunDate
- NextRunDate is recalculated based on frequency:
  - 1M: +1 month
  - 3M: +3 months
  - 6M: +6 months
  - 12M: +12 months

## Tips & Best Practices

### Selecting Plans
- Use the search box to filter plans by title, asset, location, or frequency
- Select plans with similar schedules for consistent SLA times
- Check the "Next Due" column to prioritize overdue or due-soon plans

### SLA Configuration
- **Morning Schedules**: Use 8:00 AM or 9:00 AM for business hours work
- **Night Schedules**: Use 12:00 AM for overnight maintenance
- **Response Time**: Typically 2-10 hours for PPM work
- **Attend Time**: Usually same day or next day
- **Resolve Time**: 1-3 days for routine PPM, 5-7 days for complex work

### Monitoring Work Orders
- Generated work orders appear immediately in the cards section
- Click a card to view full details and manage the work order
- Use the SLA countdown to prioritize urgent work
- Color coding:
  - **Green**: Within SLA, plenty of time
  - **Yellow**: Less than 24 hours remaining
  - **Red**: SLA breached or overdue

### Error Handling
- If generation fails, check the error notification for details
- Common issues:
  - Invalid asset or location data
  - Database connection problems
  - Duplicate work orders (check if WOs already exist)
- Failed generations do not affect the PPM plans
- You can retry generation after fixing issues

## Navigation

### From PPM Page
- Click "Generate Work Orders" → Configure SLA → View generated WOs
- Click WO card → Navigate to Work Order Details page

### From Work Order Details
- View full SLA timeline
- Assign resources
- Update status
- Add actions and time records
- Mark as completed

## Keyboard Shortcuts
- **Ctrl + Click**: Select multiple plans
- **Shift + Click**: Select range of plans
- **Esc**: Close modal

## Troubleshooting

### Work Orders Not Appearing
- Check if generation was successful (look for success notification)
- Refresh the page
- Check the Work Orders section below the PPM table

### SLA Times Incorrect
- Verify the schedule time in the modal
- Check timezone settings
- Ensure response/attend/resolve times are reasonable

### Cannot Generate Work Orders
- Ensure at least one plan is selected
- Check that selected plans are active
- Verify asset and location data is complete

### PPM Plan Not Updating
- Check if work order was created successfully
- Verify the plan's frequency settings
- Ensure the plan is not past its end date

## Support

For additional help:
1. Check the implementation summary document
2. Review the Phase-5 specification
3. Contact the development team
4. Check application logs for detailed error messages

## Next Steps

After generating work orders:
1. Assign resources to the work orders
2. Monitor SLA compliance
3. Update work order status as work progresses
4. Complete work orders and add resolution notes
5. Review PPM schedule for next occurrence

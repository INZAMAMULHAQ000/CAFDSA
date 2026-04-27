# Corrective Maintenance - Navigation Guide

## 🎯 Quick Access

### For Resources/Technicians

After logging in, you'll see these new menu items in the left navigation:

**Corrective Maintenance Section:**
- 📝 **Raise CM Work Order** → `/cm/create`
  - Create new corrective maintenance work orders
  - Report issues discovered during work
  
- 🔧 **My CM Work Orders** → `/cm/my-work-orders`
  - View all CMs assigned to you
  - Start and complete work
  - Track SLA status

### For Admins/Managers

After logging in, you'll see these new menu items in the left navigation:

**Corrective Maintenance Section:**
- ✅ **Review CM Queue** → `/cm/review`
  - Review pending CM work orders
  - Approve or reject with reason
  - See badge count of pending items
  
- ⚙️ **Manage CM** → `/cm/manage`
  - Assign technicians to approved CMs
  - Verify completed work
  - Close verified CMs
  - Monitor SLA status

## 📱 Navigation Structure

```
Left Sidebar Navigation
├── Dashboard
├── [Admin-only sections...]
│
├── ─────────────────────────────
│   Corrective Maintenance
├── ─────────────────────────────
│
├── 📝 Raise CM Work Order        (Resources/Technicians)
├── 🔧 My CM Work Orders          (Resources/Technicians)
│
├── ✅ Review CM Queue            (Admins/Managers)
├── ⚙️ Manage CM                  (Admins/Managers)
│
└── ─────────────────────────────
    Help Desk
```

## 🔐 Role-Based Access

| Page | Resource | Technician | Manager | Admin |
|------|----------|------------|---------|-------|
| Raise CM Work Order | ✅ | ✅ | ✅ | ✅ |
| My CM Work Orders | ✅ | ✅ | ✅ | ✅ |
| Review CM Queue | ❌ | ❌ | ✅ | ✅ |
| Manage CM | ❌ | ❌ | ✅ | ✅ |

## 🚀 Getting Started

### As a Resource/Technician:

1. **Log in** to the system
2. Look at the **left sidebar navigation**
3. Find the **"Corrective Maintenance"** section
4. Click **"Raise CM Work Order"** to create a new CM
5. Click **"My CM Work Orders"** to see your assigned work

### As an Admin/Manager:

1. **Log in** to the system
2. Look at the **left sidebar navigation**
3. Find the **"Corrective Maintenance"** section
4. Click **"Review CM Queue"** to see pending CMs (with badge count)
5. Click **"Manage CM"** to assign, verify, and close CMs

## 🎨 Visual Indicators

- **Badge Counts**: Red badges show number of pending items
- **Status Colors**: 
  - 🟢 Green = OK/Verified
  - 🟡 Yellow = Pending/Warning
  - 🔴 Red = Breached/Critical
  - 🔵 Blue = In Progress
  - ⚫ Gray = Closed/Inactive

## 💡 Tips

1. **Resources = Technicians**: Both roles have the same CM access
2. **Badge Alerts**: Watch for red badges on "Review CM Queue" - these need attention
3. **SLA Tracking**: All assigned CMs show SLA status in real-time
4. **Quick Actions**: Most actions are one-click from the list views

## 🔄 Workflow at a Glance

```
Resource/Technician                Admin/Manager
─────────────────                 ──────────────

1. Raise CM Work Order    →    2. Review CM Queue
   (/cm/create)                    (/cm/review)
                                   - Approve or Reject

                          →    3. Manage CM
                                   (/cm/manage)
                                   - Assign to Resource

4. My CM Work Orders      ←    
   (/cm/my-work-orders)
   - Start Work
   - Complete Work
   
                          →    5. Manage CM
                                   (/cm/manage)
                                   - Verify Completion
                                   - Close CM
```

## 📞 Need Help?

If you don't see the CM menu items:
1. Ensure you're logged in
2. Check your user role (Resource, Technician, Manager, or Admin)
3. Refresh the page (Ctrl+F5)
4. Contact your system administrator

## 🆕 What's New

**Navigation Updates:**
- ✅ Added "Corrective Maintenance" section to sidebar
- ✅ Resources can now create and manage CMs
- ✅ Technicians can now create and manage CMs
- ✅ Admins/Managers have dedicated review and management pages
- ✅ Badge counts show pending items
- ✅ Section dividers for better organization

---

**Last Updated**: April 27, 2026  
**Version**: 1.0

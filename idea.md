Now we ant to create the HIGH LEVEL advanced CAFM software.

the current template should needed to be changed to helpdesk management!

edit the entire template to helpdesk management!

the landing dashboard should show these following details 

1. Tasks logged this week
2. Tasks Due this week
3. Tasks Overdue this week
4. Tasks Completed this week
5. Tasks Completed On Time this week
6. Tasks Completed Late this week
7. PPMs Issued this Month
8. PPMs Due this Month
9. PPMs Overdue this Month
10. PPMs Completed this Month
11. PPMs Completed On Time this Month
12. PPMs Completed Late this Month
13. PPms Not Issued this month

the left side panel should have these following options
1. Tasks
2. PPMs
3. Reports
4. Settings 
5. Help Desk

the right side panel should have these following options
1. Notifications
2. Profile
3. Logout

the footer should have these following options
1. About Us
2. Contact Us
3. Privacy Policy
4. Terms of Service
5. FAQ

The tasks module shows the workorders raised by the Helpdesk.

The tasks module should have these details as a table view in tasks module (Onclick from side bar).
{
task number (auto generated)
task ID (auto generated)
Logged By (Auto fetched)
Task reported Date (Auto fetched)
Reporter 
Task Type (dropdown list with options like "Maintenance", "Repairs", "Installation", "Removal", "Service", "Other")
Task Description (textbox)
Status
Task History Status
Category (dropdown list with options like "IT", "Network", "Hardware", "Software", "Other")
Problem (textbox)
Priority (dropdown list with options like "High", "Medium", "Low")
Level of Completion (dropdown list with options like "Not Started", "In Progress", "Completed")
Task Due Date (date picker)
Time left (calculated field)
Building (dropdown list with options like "Building 1", "Building 2", "Building 3", "Building 4", "Building 5", "Building 6", "Building 7", "Building 8", "Building 9", "Building 10", "Building 11", "Building 12", "Building 13", "Building 14", "Building 15", "Building 16", "Building 17" also to add a new location)
Location (dropdown also to add a new location)
Contract (dropdown list with options like "Contract 1", "Contract 2", "Contract 3", "Contract 4", "Contract 5", "Contract 6", "Contract 7", "Contract 8", "Contract 9", "Contract 10", "Contract 11", "Contract 12", "Contract 13", "Contract 14", "Contract 15", "Contract 16", "Contract 17")
Discipline (dropdown list with options like "IT", "Network", "Hardware", "Software", "Other")
Asset Code
Asset Name (textbox)
Fault Code
Time Taken
Invoice status
Respond date
Respond date (SLA)
Respond Pass
Attend Date (SLA)
Attend pass
Contain date (SLA)
Contain pass
Fix Date (SLA)
Fix pass
User Defined Date (SLA)
User Defined Pass
Timezone
Respond date
Attend date 
Contain date
Fix date
User defined date
}

To create a new Task, click on the "Create New Task" button.

these are the input fields for creating a new Task.
<!-- top row-->
<!-- left column -->
1. Reporter (Auto fetched the previous logged in user and also able to create a new user too)
2. Email
3. Building (search in dropdown , Add new)
4. Location (search in dropdown , Add new)
5. Priority (dropdown list with options like "High", "Medium", "Low")
6. Contract (dropdown list with options like "Contract 1", "Contract 2", "Contract 3")
<!-- right column -->
7. Phoneno (textbox)
8. Req. ID (Auto generated)
9. From Department (dropdown list with options like "IT", "Network", "Hardware", "Software", "Other")
10. Category (dropdown list with options like "IT", "Network", "Hardware", "Software", "Other")
11. To Department (dropdown list with options like "IT", "Network", "Hardware", "Software", "Other")
12. Item
13. Discipline (dropdown list with options like "IT", "Network", "Hardware", "Software", "Other")
14. LoC (Leve of Completion dropdown list with options like "Not Started", "In Progress", "Completed")
<!-- middle row -->
15. Problem (Dropdown list with options like "Maintenance", "Repairs", "Installation", "Removal", "Service", "Other")
16. Task Description (textbox)
<!-- Bottom row -->
<!-- left column-->
17. Fault Code (Dropdown list with options like "Fault Code 1", "Fault Code 2", "Fault Code 3")
18. Cost Centre (Dropdown list with options like "Cost Centre 1", "Cost Centre 2", "Cost Centre 3")
19. Asset Code (Dropdown list with options like "Asset Code 1", "Asset Code 2", "Asset Code 3")
20. Compliance (Dropdown list with options like "Compliance 1", "Compliance 2", "Compliance 3")
<!-- right column-->
21. Serv.Type (Dropdown list with options like "Serv.Type 1", "Serv.Type 2", "Serv.Type 3")
22. Cost Code (Dropdown list with options like "Cost Code 1", "Cost Code 2", "Cost Code 3")
23. Source (Dropdown list with options like "Source 1", "Source 2", "Source 3")
24. user Defined (Dropdown list with options like "user Defined 1", "user Defined 2", "user Defined 3")











Asset (dropdown list with options like "Building", "Room", "Equipment", "Furniture", "IT Equipment", "Other")
Asset ID (textbox)
Asset Description (textbox)
Asset Location (textbox)
Asset Serial Number (textbox)
Asset Model (textbox)
Asset Manufacturer (textbox)
Asset Warranty Expiry Date (date picker)
Asset Purchase Date (date picker)
Asset Cost (textbox)
Asset Value (textbox)

The PPMs module shows the Planned Preventive Maintenance schedules for the Helpdesk.

There are Many loop holes in Work Order Management System, which can lead to errors and inefficiencies in the system. Here are some common errors and rectify them Once and for all.

Expected Behaviour :
1. The admin raises a Work Order (Reactive Maintanance)[RM service type] complaint.
2. Assigns to a Resource (say Resource A).
3. Resource A gets a Notification in Notification bar
4. Resource Also has the updated list view in frontpage.
4. Resource A works on it and updates the Work Order. (Admin is notified by notification panel instantly)
5. Work Order is completed. (Admin is notified by notification panel instantly)

-- Here once the Resource completed the Work order the SLA is also updated instantly. (This is correct)

6. The admin raises a Preventive Maintenance (PM) service type complaint.
7. Assigns to a Resource (say Resource B).
8. Resource B gets a Notification.
9. Resource B works on it and updates the Work Order. (Admin is notified by notification panel instantly)
10. Work Order is closed. (Admin is notified by notification panel instantly)

--Here Once the Admin closes the Work order the SLA is also updated instantly. (This is correct) [MARK AS CLOSED BUTTON]

Actual Behaviour :
1. The admin raises a Work Order (Reactive Maintanance)[RM service type] complaint.
2. Assigns to a Resource (say Resource A).
3. Resource A gets a Notification in Notification bar
4. Resource Fails to see the updated list view in frontpage.
4. Resource A works on it and updates the Work Order. (Admin is not notified by notification panel instantly)
5. Work Order is completed. (Admin is not notified by notification panel instantly)

-- Here once the Resource completed the Work order the SLA is not updated instantly and still the SLA timer at top and sidebars is running. (This is in correct)


Admin -> Assigns -> Resource -> SLA starts -> Resource notification updates -> Resource Accept the WO -> Response SLA stops since resource responded by changing Loc to Accepted -> Admin gets notified -> Resource completes the WO -> Completion SLA stops since resource completed the WO -> Both Resource and Admin gets notified -> Admin closes the WO by clicking the button "Mark as Closed" -> 


Since the Admin view has the green button at top ("Mark as Complete") we need to change it as Mark as closed. because our application tells Completed [resource completed the WO] and Closed [Admin closed the WO (which means Wo ticket is no longer active but still shown in tasks list view)] so begin with here or as per your best plan..!!
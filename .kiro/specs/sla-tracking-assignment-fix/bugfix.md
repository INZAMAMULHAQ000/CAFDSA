# Bugfix Requirements Document

## Introduction

The SLA (Service Level Agreement) tracking system is not functioning correctly after work order assignment. Despite having the infrastructure in place (SlaService, database fields, SLASidebar component), multiple issues prevent proper SLA tracking, display, and updates. This affects the ability to monitor response times, attendance times, and resolution times for assigned work orders, which is critical for service delivery compliance.

## Bug Analysis

### Current Behavior (Defect)

1.1 WHEN a resource is assigned to a work order THEN the system displays "N/A" for the assigned timestamp instead of capturing the actual assignment time

1.2 WHEN a work order has been assigned and has a priority THEN the system displays "RESPONSE SLA: N/A (N/A)" and "RESOLUTION SLA: N/A (N/A)" in the top header bar instead of showing calculated SLA times

1.3 WHEN a work order is assigned THEN the sidebar displays "SLA Not Started" message instead of showing the SLA configuration and live countdown timers

1.4 WHEN a user clicks on a priority field THEN the system does not display the corresponding SLA timing table (Response, Attend, Resolution) in the right sidebar

1.5 WHEN the resource updates the LOC (Level of Completion/Location Status) to "On Site" THEN the system does not record the attend event or update the attend SLA timer

1.6 WHEN an SLA timer exceeds its configured limit THEN the system does not display "BREACHED" in red color or update the status field

1.7 WHEN the work order detail page loads with an assigned work order THEN the SLA configuration is not loaded from the database, preventing display of SLA timings

1.8 WHEN the SLA sidebar component renders THEN it does not automatically refresh the countdown timers, showing static time values instead of live countdowns

### Expected Behavior (Correct)

2.1 WHEN a resource is assigned to a work order THEN the system SHALL capture the current timestamp in the AssignedTime field and display it in the sidebar

2.2 WHEN a work order has been assigned and has a priority THEN the system SHALL calculate and display Response SLA and Resolution SLA times with countdown timers in the top header bar

2.3 WHEN a work order is assigned THEN the sidebar SHALL display the SLA configuration table showing Response, Attend, and Resolution time limits based on the priority, along with live countdown timers for each metric

2.4 WHEN a user selects a priority for a work order THEN the system SHALL load the corresponding SLA configuration and display all three SLA timings (Response, Attend, Resolution) in both the header and sidebar

2.5 WHEN the resource updates the LOC to "On Site" THEN the system SHALL call SlaService.RecordAttendEvent to capture the attend timestamp and update the attend SLA status

2.6 WHEN an SLA timer exceeds its configured limit THEN the system SHALL display "BREACHED" in red color and update the corresponding status field (RespondStatus, AttendStatus, or ResolveStatus) to "BREACHED"

2.7 WHEN the work order detail page loads with an assigned work order THEN the system SHALL load the SLA configuration from the database using SlaService.GetSLAConfig and pass it to the SLASidebar component

2.8 WHEN the SLA sidebar component renders THEN it SHALL implement a timer that refreshes every second to update countdown displays, showing live remaining time for each SLA metric

### Unchanged Behavior (Regression Prevention)

3.1 WHEN a work order is created without assignment THEN the system SHALL CONTINUE TO display "SLA Not Started" message and not initialize SLA tracking

3.2 WHEN a work order is assigned but has no priority set THEN the system SHALL CONTINUE TO prevent SLA initialization and display appropriate "N/A" values

3.3 WHEN a work order is already assigned and SelectAssignee is called again THEN the system SHALL CONTINUE TO prevent re-initialization of SLA tracking (preserving original AssignedTime)

3.4 WHEN the SLA sidebar displays completed SLA events (RespondActualTime, AttendActualTime, ResolveActualTime are set) THEN the system SHALL CONTINUE TO show "✓ DONE" instead of countdown timers

3.5 WHEN a priority P4 work order is assigned THEN the system SHALL CONTINUE TO not display a Resolution SLA timer (as P4 has no resolve SLA requirement)

3.6 WHEN the work order status is changed to "Closed" THEN the system SHALL CONTINUE TO record the resolve event and calculate final SLA status

3.7 WHEN an admin views the work order THEN the system SHALL CONTINUE TO display all SLA information in read-only format without allowing manual SLA field edits

3.8 WHEN the ReportedTime and CreatedTime fields are displayed in the sidebar THEN the system SHALL CONTINUE TO show these timestamps correctly without modification

OBJECTIVE:
Implement PPM Frequency System with flexible scheduling and NextRunDate calculation.

====================================================
STEP 1: DATABASE FIELDS (PPMPlans)
====================================================

Add:

- FrequencyType (string) // Daily, Weekly, Monthly
- FrequencyInterval (int)

- DayOfWeek (string, nullable)
- DayOfMonth (int, nullable)

- StartDate (DateTime)
- EndDate (DateTime, nullable)

- LastRunDate (DateTime, nullable)
- NextRunDate (DateTime)

====================================================
STEP 2: UI BEHAVIOR
====================================================

When user selects FrequencyType:

IF Daily:
- Show Interval (every X days)

IF Weekly:
- Show Interval
- Show DayOfWeek dropdown

IF Monthly:
- Show Interval
- Show DayOfMonth (1–31)

Hide unused fields dynamically

====================================================
STEP 3: NEXT RUN DATE CALCULATION
====================================================

On Save:

Calculate NextRunDate:

CASE Daily:
NextRunDate = StartDate + Interval

CASE Weekly:
Find next matching DayOfWeek
Apply Interval (weeks)

CASE Monthly:
Set to DayOfMonth
Apply Interval (months)

====================================================
STEP 4: VALIDATION
====================================================

- Interval must be > 0
- Weekly requires DayOfWeek
- Monthly requires DayOfMonth
- NextRunDate must be >= today

====================================================
GOAL
====================================================

Create a flexible and reliable PPM scheduling system
that correctly calculates NextRunDate.
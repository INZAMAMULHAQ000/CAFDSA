# Hierarchical Location System - Deployment Checklist

## Pre-Deployment Verification

### ✅ Code Review
- [ ] All new files created (17 files)
- [ ] All existing files updated (4 files)
- [ ] No compilation errors
- [ ] No diagnostic warnings
- [ ] Code follows project conventions

### ✅ Database Preparation
- [ ] Backup current database
- [ ] Review migration script
- [ ] Test migration on development database
- [ ] Verify foreign key constraints
- [ ] Verify indexes created
- [ ] Verify sample data seeded

### ✅ Testing
- [ ] Unit tests pass (if applicable)
- [ ] Integration tests pass (if applicable)
- [ ] Manual testing completed
- [ ] Cascading behavior verified
- [ ] Add functionality verified
- [ ] Validation rules verified

---

## Deployment Steps

### Step 1: Database Migration

#### 1.1 Backup Database
```bash
# SQL Server backup command
BACKUP DATABASE [YourDatabaseName] 
TO DISK = 'C:\Backups\YourDatabase_PreHierarchy.bak'
WITH FORMAT, INIT, NAME = 'Pre-Hierarchy Backup';
```

#### 1.2 Run Migration Script
```bash
# Option A: Using sqlcmd
sqlcmd -S your_server_name -d your_database_name -i BlazorApp1/create_hierarchical_location_structure.sql

# Option B: Using SQL Server Management Studio
# 1. Open SSMS
# 2. Connect to your server
# 3. Open file: BlazorApp1/create_hierarchical_location_structure.sql
# 4. Execute (F5)
```

#### 1.3 Verify Migration
```sql
-- Check tables created
SELECT * FROM INFORMATION_SCHEMA.TABLES 
WHERE TABLE_NAME IN ('Floors', 'Rooms', 'Assets');

-- Check columns added to WorkOrders
SELECT COLUMN_NAME, DATA_TYPE 
FROM INFORMATION_SCHEMA.COLUMNS 
WHERE TABLE_NAME = 'WorkOrders' 
AND COLUMN_NAME IN ('FloorId', 'RoomId', 'AssetId');

-- Check foreign keys
SELECT 
    fk.name AS ForeignKey,
    OBJECT_NAME(fk.parent_object_id) AS TableName,
    COL_NAME(fkc.parent_object_id, fkc.parent_column_id) AS ColumnName,
    OBJECT_NAME(fk.referenced_object_id) AS ReferencedTable
FROM sys.foreign_keys AS fk
INNER JOIN sys.foreign_key_columns AS fkc 
    ON fk.object_id = fkc.constraint_object_id
WHERE OBJECT_NAME(fk.parent_object_id) IN ('Floors', 'Rooms', 'Assets', 'WorkOrders')
ORDER BY TableName;

-- Check sample data
SELECT COUNT(*) AS FloorCount FROM Floors;
SELECT COUNT(*) AS RoomCount FROM Rooms;
SELECT COUNT(*) AS AssetCount FROM Assets;
```

Expected Results:
- 3 tables created (Floors, Rooms, Assets)
- 3 columns added to WorkOrders
- 6 foreign keys created
- 7 floors, 10 rooms, 10 assets seeded

---

### Step 2: Application Deployment

#### 2.1 Build Application
```bash
cd BlazorApp1
dotnet clean
dotnet build --configuration Release
```

#### 2.2 Run Tests (if applicable)
```bash
dotnet test
```

#### 2.3 Publish Application
```bash
dotnet publish --configuration Release --output ./publish
```

#### 2.4 Deploy to Server
```bash
# Copy published files to server
# Update connection string in appsettings.json
# Restart application/IIS
```

---

### Step 3: Post-Deployment Verification

#### 3.1 Smoke Tests
- [ ] Application starts without errors
- [ ] Database connection successful
- [ ] Home page loads
- [ ] Work Order form loads

#### 3.2 Functional Tests
- [ ] Location dropdown loads
- [ ] Building dropdown enables after location selection
- [ ] Floor dropdown enables after building selection
- [ ] Room dropdown enables after floor selection
- [ ] Asset dropdown enables after room selection
- [ ] Search/filter works in dropdowns
- [ ] Add buttons open modals
- [ ] Modals save successfully
- [ ] Dropdowns refresh after add
- [ ] Work order saves with hierarchy

#### 3.3 Data Integrity Tests
```sql
-- Test 1: Verify no orphaned floors
SELECT f.* FROM Floors f
LEFT JOIN Buildings b ON f.BuildingId = b.Id
WHERE b.Id IS NULL;
-- Expected: 0 rows

-- Test 2: Verify no orphaned rooms
SELECT r.* FROM Rooms r
LEFT JOIN Floors f ON r.FloorId = f.Id
WHERE f.Id IS NULL;
-- Expected: 0 rows

-- Test 3: Verify no orphaned assets
SELECT a.* FROM Assets a
LEFT JOIN Rooms r ON a.RoomId = r.Id
WHERE r.Id IS NULL;
-- Expected: 0 rows

-- Test 4: Verify WorkOrder relationships
SELECT 
    wo.Id,
    wo.FloorId,
    f.Name AS FloorName,
    wo.RoomId,
    r.Name AS RoomName,
    wo.AssetId,
    a.AssetCode
FROM WorkOrders wo
LEFT JOIN Floors f ON wo.FloorId = f.Id
LEFT JOIN Rooms r ON wo.RoomId = r.Id
LEFT JOIN Assets a ON wo.AssetId = a.Id
WHERE wo.FloorId IS NOT NULL OR wo.RoomId IS NOT NULL OR wo.AssetId IS NOT NULL;
-- Verify all joins resolve correctly
```

---

## Rollback Plan

### If Issues Occur

#### Option 1: Rollback Database Only
```sql
-- Drop new foreign keys from WorkOrders
ALTER TABLE WorkOrders DROP CONSTRAINT FK_WorkOrders_Floors_FloorId;
ALTER TABLE WorkOrders DROP CONSTRAINT FK_WorkOrders_Rooms_RoomId;
ALTER TABLE WorkOrders DROP CONSTRAINT FK_WorkOrders_Assets_AssetId;

-- Drop new columns from WorkOrders
ALTER TABLE WorkOrders DROP COLUMN FloorId;
ALTER TABLE WorkOrders DROP COLUMN RoomId;
ALTER TABLE WorkOrders DROP COLUMN AssetId;

-- Drop new tables
DROP TABLE Assets;
DROP TABLE Rooms;
DROP TABLE Floors;
```

#### Option 2: Full Database Restore
```bash
# Restore from backup
RESTORE DATABASE [YourDatabaseName] 
FROM DISK = 'C:\Backups\YourDatabase_PreHierarchy.bak'
WITH REPLACE;
```

#### Option 3: Rollback Application Code
```bash
# Revert to previous commit
git revert HEAD
git push

# Or checkout previous version
git checkout <previous-commit-hash>
```

---

## Performance Monitoring

### Queries to Monitor

#### 1. Cascading Dropdown Performance
```sql
-- Monitor Floor loading time
SET STATISTICS TIME ON;
SELECT * FROM Floors WHERE BuildingId = 1;
SET STATISTICS TIME OFF;

-- Monitor Room loading time
SET STATISTICS TIME ON;
SELECT * FROM Rooms WHERE FloorId = 1;
SET STATISTICS TIME OFF;

-- Monitor Asset loading time
SET STATISTICS TIME ON;
SELECT * FROM Assets WHERE RoomId = 1;
SET STATISTICS TIME OFF;
```

Expected: All queries < 50ms

#### 2. Index Usage
```sql
-- Check index usage
SELECT 
    OBJECT_NAME(s.object_id) AS TableName,
    i.name AS IndexName,
    s.user_seeks,
    s.user_scans,
    s.user_lookups,
    s.user_updates
FROM sys.dm_db_index_usage_stats s
INNER JOIN sys.indexes i ON s.object_id = i.object_id AND s.index_id = i.index_id
WHERE OBJECT_NAME(s.object_id) IN ('Floors', 'Rooms', 'Assets')
ORDER BY TableName, IndexName;
```

#### 3. Missing Indexes
```sql
-- Check for missing indexes
SELECT 
    OBJECT_NAME(d.object_id) AS TableName,
    d.equality_columns,
    d.inequality_columns,
    d.included_columns,
    s.avg_user_impact,
    s.user_seeks
FROM sys.dm_db_missing_index_details d
INNER JOIN sys.dm_db_missing_index_stats s ON d.index_handle = s.index_handle
WHERE OBJECT_NAME(d.object_id) IN ('Floors', 'Rooms', 'Assets', 'WorkOrders')
ORDER BY s.avg_user_impact DESC;
```

---

## User Training

### Training Materials Checklist
- [ ] Quick Start Guide distributed
- [ ] UI Flow Guide available
- [ ] Video tutorial recorded (optional)
- [ ] FAQ document created
- [ ] Support contact information provided

### Key Training Points
1. **Cascading Behavior**: Explain parent-child relationships
2. **Add Functionality**: Show how to use "+" buttons
3. **Search Feature**: Demonstrate typeahead search
4. **Reset Behavior**: Explain why children reset
5. **Validation**: Show required field messages

---

## Support Preparation

### Documentation Checklist
- [ ] HIERARCHICAL_LOCATION_QUICKSTART.md accessible
- [ ] HIERARCHICAL_LOCATION_IMPLEMENTATION.md accessible
- [ ] ARCHITECTURE_DIAGRAM.md accessible
- [ ] UI_FLOW_GUIDE.md accessible
- [ ] This deployment checklist accessible

### Support Team Briefing
- [ ] Support team trained on new features
- [ ] Known issues documented
- [ ] Escalation path defined
- [ ] Monitoring dashboard configured

### Common Issues & Solutions

#### Issue 1: Dropdowns Not Loading
**Symptoms**: Dropdowns show "No selection" but don't populate
**Solution**: 
1. Check database connection
2. Verify migration ran successfully
3. Check browser console for errors
4. Verify DbContext includes new DbSets

#### Issue 2: Add Buttons Not Working
**Symptoms**: Clicking "+" does nothing
**Solution**:
1. Check modal component references
2. Verify event handlers exist
3. Check browser console for JavaScript errors

#### Issue 3: Validation Errors
**Symptoms**: Cannot save work order
**Solution**:
1. Verify all required parent selections made
2. Check foreign key constraints
3. Verify data types match

---

## Success Criteria

### Deployment Successful If:
✅ Database migration completed without errors
✅ Application builds and deploys successfully
✅ All smoke tests pass
✅ All functional tests pass
✅ Performance metrics within acceptable range
✅ No critical errors in logs
✅ Users can create work orders with hierarchy
✅ Data integrity maintained

### Metrics to Track
- **Response Time**: Dropdown load time < 100ms
- **Error Rate**: < 1% of operations
- **User Adoption**: % of work orders using hierarchy
- **Data Quality**: % of complete hierarchies

---

## Post-Deployment Tasks

### Week 1
- [ ] Monitor error logs daily
- [ ] Track performance metrics
- [ ] Gather user feedback
- [ ] Address any critical issues

### Week 2-4
- [ ] Analyze usage patterns
- [ ] Optimize slow queries if needed
- [ ] Update documentation based on feedback
- [ ] Plan Phase 2 enhancements

### Month 2+
- [ ] Review data quality
- [ ] Assess user adoption
- [ ] Identify improvement opportunities
- [ ] Plan additional features

---

## Sign-Off

### Deployment Team
- [ ] Database Administrator: _________________ Date: _______
- [ ] Lead Developer: _________________ Date: _______
- [ ] QA Lead: _________________ Date: _______
- [ ] Project Manager: _________________ Date: _______

### Approval
- [ ] Technical Lead: _________________ Date: _______
- [ ] Business Owner: _________________ Date: _______

---

## Emergency Contacts

**Database Issues**: [DBA Name] - [Phone] - [Email]
**Application Issues**: [Dev Lead] - [Phone] - [Email]
**Business Questions**: [Product Owner] - [Phone] - [Email]
**After Hours**: [On-Call] - [Phone]

---

## Notes

_Use this section to document any deployment-specific notes, issues encountered, or deviations from the plan._

---

**Deployment Date**: _______________
**Deployed By**: _______________
**Environment**: [ ] Development [ ] Staging [ ] Production
**Status**: [ ] Success [ ] Partial [ ] Rollback Required

---

Good luck with your deployment! 🚀

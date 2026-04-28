-- ====================================================
-- PEOPLE MANAGEMENT INTEGRATION
-- Add PersonId to existing user_accounts table
-- ====================================================

USE [CafmDb];
GO

PRINT 'Adding PersonId column to user_accounts table...';
GO

-- Check if PersonId column already exists
IF NOT EXISTS (
    SELECT 1 
    FROM sys.columns 
    WHERE object_id = OBJECT_ID('user_accounts') 
    AND name = 'PersonId'
)
BEGIN
    -- Add nullable PersonId column
    ALTER TABLE user_accounts
    ADD PersonId INT NULL;
    
    PRINT '[SUCCESS] PersonId column added to user_accounts';
    
    -- Create foreign key to People table
    ALTER TABLE user_accounts
    ADD CONSTRAINT FK_user_accounts_People 
        FOREIGN KEY (PersonId) REFERENCES People(PersonId)
        ON DELETE SET NULL; -- Preserve user accounts if person is deleted
    
    PRINT '[SUCCESS] Foreign key FK_user_accounts_People created';
    
    -- Create unique index on PersonId (one user account per person)
    CREATE UNIQUE NONCLUSTERED INDEX UX_user_accounts_PersonId
    ON user_accounts(PersonId)
    WHERE PersonId IS NOT NULL; -- Partial index to allow NULLs
    
    PRINT '[SUCCESS] Unique index UX_user_accounts_PersonId created';
END
ELSE
BEGIN
    PRINT '[INFO] PersonId column already exists in user_accounts';
END
GO

-- Verification
PRINT '';
PRINT '====================================================';
PRINT 'VERIFICATION';
PRINT '====================================================';

SELECT 
    c.name AS ColumnName,
    t.name AS DataType,
    c.max_length AS MaxLength,
    c.is_nullable AS IsNullable
FROM sys.columns c
INNER JOIN sys.types t ON c.user_type_id = t.user_type_id
WHERE c.object_id = OBJECT_ID('user_accounts')
AND c.name = 'PersonId';

SELECT 
    fk.name AS ForeignKeyName,
    OBJECT_NAME(fk.parent_object_id) AS TableName,
    COL_NAME(fkc.parent_object_id, fkc.parent_column_id) AS ColumnName,
    OBJECT_NAME(fk.referenced_object_id) AS ReferencedTable,
    COL_NAME(fkc.referenced_object_id, fkc.referenced_column_id) AS ReferencedColumn
FROM sys.foreign_keys fk
INNER JOIN sys.foreign_key_columns fkc ON fk.object_id = fkc.constraint_object_id
WHERE fk.name = 'FK_user_accounts_People';

SELECT 
    i.name AS IndexName,
    i.is_unique AS IsUnique,
    COL_NAME(ic.object_id, ic.column_id) AS ColumnName
FROM sys.indexes i
INNER JOIN sys.index_columns ic ON i.object_id = ic.object_id AND i.index_id = ic.index_id
WHERE i.object_id = OBJECT_ID('user_accounts')
AND i.name = 'UX_user_accounts_PersonId';

PRINT '';
PRINT '====================================================';
PRINT '[SUCCESS] People Management Integration Complete!';
PRINT '====================================================';
PRINT '';
PRINT 'NOTES:';
PRINT '- Existing user accounts have PersonId = NULL';
PRINT '- New users created via People Management will have PersonId';
PRINT '- One user account per person (enforced by unique index)';
PRINT '- User accounts preserved if person is deleted (SET NULL)';
PRINT '====================================================';
GO

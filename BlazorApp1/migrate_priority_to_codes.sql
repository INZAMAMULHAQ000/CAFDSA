-- ====================================================
-- MIGRATE PRIORITY VALUES FROM NAMES TO CODES
-- ====================================================
-- This script updates existing WorkOrders that have priority names
-- (Critical, High, Medium, Low) to use priority codes (P1, P2, P3, P4)

-- Update Critical -> P1
UPDATE WorkOrders
SET Priority = 'P1'
WHERE Priority IN ('Critical', 'critical', 'CRITICAL');

-- Update High -> P2
UPDATE WorkOrders
SET Priority = 'P2'
WHERE Priority IN ('High', 'high', 'HIGH');

-- Update Medium -> P3
UPDATE WorkOrders
SET Priority = 'P3'
WHERE Priority IN ('Medium', 'medium', 'MEDIUM');

-- Update Low -> P4
UPDATE WorkOrders
SET Priority = 'P4'
WHERE Priority IN ('Low', 'low', 'LOW');

-- Show results
SELECT Priority, COUNT(*) as Count
FROM WorkOrders
GROUP BY Priority
ORDER BY Priority;

PRINT 'Priority migration complete. All priorities should now use codes (P1, P2, P3, P4).';

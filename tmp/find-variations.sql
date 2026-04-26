USE CafmDb;

-- Find closed RM tickets with variations
SELECT 
    wo.Id,
    wo.TaskNumber,
    wo.Status,
    wo.ServiceType,
    wo.Description,
    COUNT(var.Id) as VariationCount
FROM WorkOrders wo
LEFT JOIN WorkOrders var ON wo.Id = var.ParentWorkOrderId AND var.IsVariation = 1
WHERE wo.ServiceType = 'RM'
GROUP BY wo.Id, wo.TaskNumber, wo.Status, wo.ServiceType, wo.Description
HAVING COUNT(var.Id) > 0
ORDER BY wo.Status, VariationCount DESC;

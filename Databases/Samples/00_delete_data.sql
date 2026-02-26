/* ===================== SYSTEM ===================== */
USE [OJTSP26_system];
GO
DELETE FROM [NotificationLogs];
DELETE FROM [SystemMaintenance];

/* ===================== IDENTITY ===================== */
USE [OJTSP26_identity];
GO
DELETE FROM [Users];
DELETE FROM [Roles];

/* ===================== RETAIL ===================== */
USE [OJTSP26_retail];
GO
DELETE FROM [StoreManagers];
DELETE FROM [Stores];
DELETE FROM [Franchises];

/* ===================== ORDER ===================== */
USE [OJTSP26_order];
GO
DELETE FROM [OrderItems];
DELETE FROM [OrderReceipts];
DELETE FROM [OrderChangeRequests];
DELETE FROM [OrderStatusHistory];
DELETE FROM [OrderValidationLogs];
DELETE FROM [Orders];

/* ===================== INVENTORY ===================== */
USE [OJTSP26_inventory];
GO
DELETE FROM [InventoryTransactions];
DELETE FROM [StockAdjustmentRequests];
DELETE FROM [InventoryBatches];
DELETE FROM [Inventory];
DELETE FROM [BatchPriorityRules];
DELETE FROM [ProductOrderingRules];
DELETE FROM [Products];
DELETE FROM [Warehouses];

/* ===================== FINANCE ===================== */
USE [OJTSP26_finance];
GO
DELETE FROM [PaymentStatusHistory];
DELETE FROM [Payments];
DELETE FROM [CreditExceptions];
DELETE FROM [CreditRequests];
DELETE FROM [CreditRiskAssessments];
DELETE FROM [AuditLogs];
DELETE FROM [StoreCredit];

/* ===================== REPORT ===================== */
USE [OJTSP26_report];
GO
DELETE FROM [RevenueSnapshots];
DELETE FROM [InventorySnapshots];

/* ===================== FEEDBACK ===================== */
USE [OJTSP26_feedback];
GO
DELETE FROM [OrderFeedback];
DELETE FROM [SystemFeedback];

PRINT '=== ALL SAMPLE DATA CLEARED ===';

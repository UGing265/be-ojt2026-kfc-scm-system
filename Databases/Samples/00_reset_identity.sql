/* ===================== SYSTEM ===================== */
USE [OJTSP26_system];
GO
DBCC CHECKIDENT ('SystemMaintenance', RESEED, 0);
DBCC CHECKIDENT ('NotificationLogs', RESEED, 0);

/* ===================== IDENTITY ===================== */
USE [OJTSP26_identity];
GO
DBCC CHECKIDENT ('Roles', RESEED, 0);
DBCC CHECKIDENT ('Users', RESEED, 0);

/* ===================== RETAIL ===================== */
USE [OJTSP26_retail];
GO
DBCC CHECKIDENT ('Franchises', RESEED, 0);
DBCC CHECKIDENT ('Stores', RESEED, 0);
DBCC CHECKIDENT ('StoreManagers', RESEED, 0);

/* ===================== ORDER ===================== */
USE [OJTSP26_order];
GO
DBCC CHECKIDENT ('Orders', RESEED, 0);
DBCC CHECKIDENT ('OrderItems', RESEED, 0);
DBCC CHECKIDENT ('OrderReceipts', RESEED, 0);
DBCC CHECKIDENT ('OrderChangeRequests', RESEED, 0);
DBCC CHECKIDENT ('OrderStatusHistory', RESEED, 0);
DBCC CHECKIDENT ('OrderValidationLogs', RESEED, 0);

/* ===================== INVENTORY ===================== */
USE [OJTSP26_inventory];
GO
DBCC CHECKIDENT ('Warehouses', RESEED, 0);
DBCC CHECKIDENT ('Products', RESEED, 0);
DBCC CHECKIDENT ('ProductOrderingRules', RESEED, 0);
DBCC CHECKIDENT ('BatchPriorityRules', RESEED, 0);
DBCC CHECKIDENT ('Inventory', RESEED, 0);
DBCC CHECKIDENT ('InventoryBatches', RESEED, 0);
DBCC CHECKIDENT ('InventoryTransactions', RESEED, 0);
DBCC CHECKIDENT ('StockAdjustmentRequests', RESEED, 0);

/* ===================== FINANCE ===================== */
USE [OJTSP26_finance];
GO
DBCC CHECKIDENT ('CreditRequests', RESEED, 0);
DBCC CHECKIDENT ('CreditExceptions', RESEED, 0);
DBCC CHECKIDENT ('Payments', RESEED, 0);
DBCC CHECKIDENT ('PaymentStatusHistory', RESEED, 0);
DBCC CHECKIDENT ('CreditRiskAssessments', RESEED, 0);
DBCC CHECKIDENT ('AuditLogs', RESEED, 0);

/* ===================== REPORT ===================== */
USE [OJTSP26_report];
GO
DBCC CHECKIDENT ('RevenueSnapshots', RESEED, 0);
DBCC CHECKIDENT ('InventorySnapshots', RESEED, 0);

/* ===================== FEEDBACK ===================== */
USE [OJTSP26_feedback];
GO
DBCC CHECKIDENT ('SystemFeedback', RESEED, 0);
DBCC CHECKIDENT ('OrderFeedback', RESEED, 0);

PRINT '=== ALL IDENTITY RESET TO START FROM 1 ===';

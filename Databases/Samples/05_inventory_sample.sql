USE [OJTSP26_inventory];
GO

/* =========================
   WAREHOUSES
========================= */

INSERT INTO [Warehouses] ([name], [location], [status], [created_at])
SELECT 'KFC North Vietnam Warehouse', 'Bac Ninh Province, Vietnam', 'Active', '2023-01-01 09:00:00'
WHERE NOT EXISTS (SELECT 1 FROM Warehouses WHERE name='KFC North Vietnam Warehouse');

INSERT INTO [Warehouses] ([name], [location], [status], [created_at])
SELECT 'KFC South Vietnam Warehouse', 'Binh Duong Province, Vietnam', 'Active', '2023-01-01 09:00:00'
WHERE NOT EXISTS (SELECT 1 FROM Warehouses WHERE name='KFC South Vietnam Warehouse');


/* =========================
   PRODUCTS
========================= */

INSERT INTO [Products] ([name], [unit], [status])
SELECT 'Chicken Breast','kg','Active'
WHERE NOT EXISTS (SELECT 1 FROM Products WHERE name='Chicken Breast');

INSERT INTO [Products] ([name], [unit], [status])
SELECT 'Chicken Wings','kg','Active'
WHERE NOT EXISTS (SELECT 1 FROM Products WHERE name='Chicken Wings');

INSERT INTO [Products] ([name], [unit], [status])
SELECT 'French Fries','kg','Active'
WHERE NOT EXISTS (SELECT 1 FROM Products WHERE name='French Fries');

INSERT INTO [Products] ([name], [unit], [status])
SELECT 'Coleslaw Mix','kg','Active'
WHERE NOT EXISTS (SELECT 1 FROM Products WHERE name='Coleslaw Mix');

INSERT INTO [Products] ([name], [unit], [status])
SELECT 'Burger Buns','pcs','Active'
WHERE NOT EXISTS (SELECT 1 FROM Products WHERE name='Burger Buns');


/* =========================
   PRODUCT ORDERING RULES
========================= */

INSERT INTO [ProductOrderingRules]
([product_id], [min_order_quantity], [min_order_value], [shipment_type], [created_by], [created_at])
SELECT p.id, 10, 100, 'Frozen', 1, GETDATE()
FROM Products p
WHERE p.name='Chicken Breast'
AND NOT EXISTS (SELECT 1 FROM ProductOrderingRules WHERE product_id=p.id);


/* =========================
   INVENTORY
========================= */

INSERT INTO [Inventory] ([warehouse_id], [product_id], [quantity])
SELECT w.id, p.id, 500
FROM Warehouses w, Products p
WHERE w.name='KFC North Vietnam Warehouse'
AND p.name='Chicken Breast'
AND NOT EXISTS (
    SELECT 1 FROM Inventory 
    WHERE warehouse_id=w.id AND product_id=p.id
);


/* =========================
   INVENTORY BATCHES
========================= */

INSERT INTO [InventoryBatches]
([warehouse_id], [product_id], [batch_code], [expiry_date], [quantity], [warehouse_location], [status])
SELECT w.id, p.id, 'CB-2024-001', '2024-03-15', 250, 'A-01-01', 'Active'
FROM Warehouses w, Products p
WHERE w.name='KFC North Vietnam Warehouse'
AND p.name='Chicken Breast'
AND NOT EXISTS (SELECT 1 FROM InventoryBatches WHERE batch_code='CB-2024-001');


/* =========================
   INVENTORY TRANSACTIONS
========================= */

INSERT INTO [InventoryTransactions]
([warehouse_id], [product_id], [batch_id], [transaction_type], [quantity], [related_order_id], [created_by], [approved_by], [created_at])
SELECT
    b.warehouse_id,
    b.product_id,
    b.id,
    'Stock In',
    250,
    NULL,
    1,
    1,
    GETDATE()
FROM InventoryBatches b
WHERE b.batch_code='CB-2024-001'
AND NOT EXISTS (
    SELECT 1 FROM InventoryTransactions WHERE batch_id=b.id
);


/* =========================
   STOCK ADJUSTMENT REQUEST
========================= */

INSERT INTO [StockAdjustmentRequests]
([warehouse_id], [product_id], [batch_id], [adjustment_type], [old_quantity], [new_quantity], [reason], [requested_by], [approved_by], [status], [approved_at], [created_at])
SELECT
    b.warehouse_id,
    b.product_id,
    b.id,
    'Damage',
    250,
    240,
    'Sample adjustment',
    1,
    1,
    'Approved',
    GETDATE(),
    GETDATE()
FROM InventoryBatches b
WHERE b.batch_code='CB-2024-001'
AND NOT EXISTS (
    SELECT 1 FROM StockAdjustmentRequests WHERE batch_id=b.id
);

PRINT '=== INVENTORY SAMPLE INSERTED (SAFE) ===';

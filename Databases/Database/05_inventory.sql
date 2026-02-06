CREATE DATABASE [OJTSP26_inventory];
GO

USE [OJTSP26_inventory];
GO

-- =========================
-- Table: Warehouses
-- =========================
CREATE TABLE [Warehouses] (
    [id] INT IDENTITY(1,1) PRIMARY KEY,
    [name] NVARCHAR(100) NOT NULL,
    [location] NVARCHAR(255),
    [status] NVARCHAR(20) DEFAULT 'Active',
    [created_at] DATETIME2
);

-- =========================
-- Table: Products
-- =========================
CREATE TABLE [Products] (
    [id] INT IDENTITY(1,1) PRIMARY KEY,
    [name] NVARCHAR(100) NOT NULL,
    [unit] NVARCHAR(20) NOT NULL,
    [status] NVARCHAR(20) DEFAULT 'Active'
);

-- =========================
-- Table: ProductOrderingRules
-- =========================
CREATE TABLE [ProductOrderingRules] (
    [id] INT IDENTITY(1,1) PRIMARY KEY,
    [product_id] INT UNIQUE NOT NULL,
    [min_order_quantity] INT DEFAULT 1,
    [min_order_value] DECIMAL(10,2) DEFAULT 0,
    [shipment_type] NVARCHAR(30) DEFAULT 'Standard',
    [created_by] INT,
    [created_at] DATETIME2,
    CONSTRAINT [FK_ProductOrderingRules_Products]
        FOREIGN KEY ([product_id]) REFERENCES [Products]([id])
);

-- =========================
-- Table: BatchPriorityRules
-- =========================
CREATE TABLE [BatchPriorityRules] (
    [id] INT IDENTITY(1,1) PRIMARY KEY,
    [product_id] INT NOT NULL,
    [priority_criteria] NVARCHAR(50) DEFAULT 'expiry_date',
    [override_allowed] BIT DEFAULT 0,
    [created_by] INT,
    [created_at] DATETIME2,
    CONSTRAINT [FK_BatchPriorityRules_Products]
        FOREIGN KEY ([product_id]) REFERENCES [Products]([id])
);

-- =========================
-- Table: Inventory
-- =========================
CREATE TABLE [Inventory] (
    [id] INT IDENTITY(1,1) PRIMARY KEY,
    [warehouse_id] INT NOT NULL,
    [product_id] INT NOT NULL,
    [quantity] INT NOT NULL,
    CONSTRAINT [FK_Inventory_Warehouses]
        FOREIGN KEY ([warehouse_id]) REFERENCES [Warehouses]([id]),
    CONSTRAINT [FK_Inventory_Products]
        FOREIGN KEY ([product_id]) REFERENCES [Products]([id])
);

-- =========================
-- Table: InventoryBatches
-- =========================
CREATE TABLE [InventoryBatches] (
    [id] INT IDENTITY(1,1) PRIMARY KEY,
    [warehouse_id] INT NOT NULL,
    [product_id] INT NOT NULL,
    [batch_code] NVARCHAR(50),
    [expiry_date] DATE,
    [quantity] INT,
    [warehouse_location] NVARCHAR(50),
    [status] NVARCHAR(20),
    CONSTRAINT [FK_InventoryBatches_Warehouses]
        FOREIGN KEY ([warehouse_id]) REFERENCES [Warehouses]([id]),
    CONSTRAINT [FK_InventoryBatches_Products]
        FOREIGN KEY ([product_id]) REFERENCES [Products]([id])
);

-- =========================
-- Table: InventoryTransactions
-- =========================
CREATE TABLE [InventoryTransactions] (
    [id] INT IDENTITY(1,1) PRIMARY KEY,
    [warehouse_id] INT NOT NULL,
    [product_id] INT,
    [batch_id] INT,
    [transaction_type] NVARCHAR(30),
    [quantity] INT,
    [related_order_id] INT,
    [created_by] INT,
    [approved_by] INT,
    [created_at] DATETIME2,
    CONSTRAINT [FK_InventoryTransactions_Warehouses]
        FOREIGN KEY ([warehouse_id]) REFERENCES [Warehouses]([id]),
    CONSTRAINT [FK_InventoryTransactions_Products]
        FOREIGN KEY ([product_id]) REFERENCES [Products]([id]),
    CONSTRAINT [FK_InventoryTransactions_Batches]
        FOREIGN KEY ([batch_id]) REFERENCES [InventoryBatches]([id])
);

-- =========================
-- Table: StockAdjustmentRequests
-- =========================
CREATE TABLE [StockAdjustmentRequests] (
    [id] INT IDENTITY(1,1) PRIMARY KEY,
    [warehouse_id] INT NOT NULL,
    [product_id] INT,
    [batch_id] INT,
    [adjustment_type] NVARCHAR(30),
    [old_quantity] INT,
    [new_quantity] INT,
    [reason] NVARCHAR(255),
    [requested_by] INT,
    [approved_by] INT,
    [status] NVARCHAR(20),
    [approved_at] DATETIME2,
    [created_at] DATETIME2,
    CONSTRAINT [FK_StockAdjustmentRequests_Warehouses]
        FOREIGN KEY ([warehouse_id]) REFERENCES [Warehouses]([id]),
    CONSTRAINT [FK_StockAdjustmentRequests_Products]
        FOREIGN KEY ([product_id]) REFERENCES [Products]([id]),
    CONSTRAINT [FK_StockAdjustmentRequests_Batches]
        FOREIGN KEY ([batch_id]) REFERENCES [InventoryBatches]([id])
);

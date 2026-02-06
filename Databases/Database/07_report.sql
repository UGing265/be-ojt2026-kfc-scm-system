CREATE DATABASE [OJTSP26_report];
GO

USE [OJTSP26_report];
GO

-- =========================
-- Table: RevenueSnapshots
-- =========================
CREATE TABLE [RevenueSnapshots] (
    [id] INT IDENTITY(1,1) PRIMARY KEY,
    [snapshot_date] DATE,
    [store_id] INT,
    [total_revenue] DECIMAL(15,2),
    [total_orders] INT,
    [avg_order_value] DECIMAL(10,2),
    [created_at] DATETIME2
);

-- =========================
-- Table: InventorySnapshots
-- =========================
CREATE TABLE [InventorySnapshots] (
    [id] INT IDENTITY(1,1) PRIMARY KEY,
    [snapshot_date] DATE,
    [product_id] INT,
    [on_hand_quantity] INT,
    [available_quantity] INT,
    [created_at] DATETIME2
);

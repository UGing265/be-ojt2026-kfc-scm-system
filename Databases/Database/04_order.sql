CREATE DATABASE [OJTSP26_order];
GO

USE [OJTSP26_order];
GO

-- =========================
-- Table: Orders
-- =========================
CREATE TABLE [Orders] (
    [id] INT IDENTITY(1,1) PRIMARY KEY,
    [store_id] INT NOT NULL,
    [created_by] INT NOT NULL,
    [status] NVARCHAR(30) DEFAULT 'Draft',
    [total_amount] DECIMAL(12,2),
    [moq_compliant] BIT DEFAULT 1,
    [mov_compliant] BIT DEFAULT 1,
    [credit_check_passed] BIT DEFAULT 0,
    [priority_level] NVARCHAR(20) DEFAULT 'Normal',
    [estimated_delivery_date] DATE,
    [actual_delivery_date] DATE,
    [created_at] DATETIME2,
    [updated_at] DATETIME2
);

-- =========================
-- Table: OrderItems
-- =========================
CREATE TABLE [OrderItems] (
    [id] INT IDENTITY(1,1) PRIMARY KEY,
    [order_id] INT NOT NULL,
    [product_id] INT NOT NULL,
    [quantity] INT NOT NULL,
    [price] DECIMAL(10,2),
    CONSTRAINT [FK_OrderItems_Orders]
        FOREIGN KEY ([order_id]) REFERENCES [Orders]([id])
);

-- =========================
-- Table: OrderReceipts
-- =========================
CREATE TABLE [OrderReceipts] (
    [id] INT IDENTITY(1,1) PRIMARY KEY,
    [order_id] INT NOT NULL,
    [received_by] INT NOT NULL,
    [received_at] DATETIME2,
    [status] NVARCHAR(20),
    CONSTRAINT [FK_OrderReceipts_Orders]
        FOREIGN KEY ([order_id]) REFERENCES [Orders]([id])
);

-- =========================
-- Table: OrderChangeRequests
-- =========================
CREATE TABLE [OrderChangeRequests] (
    [id] INT IDENTITY(1,1) PRIMARY KEY,
    [order_id] INT NOT NULL,
    [requested_by] INT NOT NULL,
    [type] NVARCHAR(30),
    [reason] NVARCHAR(255),
    [status] NVARCHAR(20) DEFAULT 'Pending',
    [approved_by] INT,
    CONSTRAINT [FK_OrderChangeRequests_Orders]
        FOREIGN KEY ([order_id]) REFERENCES [Orders]([id])
);

-- =========================
-- Table: OrderStatusHistory
-- =========================
CREATE TABLE [OrderStatusHistory] (
    [id] INT IDENTITY(1,1) PRIMARY KEY,
    [order_id] INT NOT NULL,
    [old_status] NVARCHAR(30),
    [new_status] NVARCHAR(30),
    [changed_by] INT,
    [changed_at] DATETIME2,
    CONSTRAINT [FK_OrderStatusHistory_Orders]
        FOREIGN KEY ([order_id]) REFERENCES [Orders]([id])
);

-- =========================
-- Table: OrderValidationLogs
-- =========================
CREATE TABLE [OrderValidationLogs] (
    [id] INT IDENTITY(1,1) PRIMARY KEY,
    [order_id] INT NOT NULL,
    [validation_type] NVARCHAR(50),
    [validation_result] NVARCHAR(20),
    [validation_details] NVARCHAR(MAX),
    [validated_at] DATETIME2,
    CONSTRAINT [FK_OrderValidationLogs_Orders]
        FOREIGN KEY ([order_id]) REFERENCES [Orders]([id])
);

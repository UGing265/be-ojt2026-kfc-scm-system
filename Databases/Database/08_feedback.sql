CREATE DATABASE [OJTSP26_feedback];
GO

USE [OJTSP26_feedback];
GO

-- =========================
-- Table: SystemFeedback
-- =========================
CREATE TABLE [SystemFeedback] (
    [id] INT IDENTITY(1,1) PRIMARY KEY,
    [sent_by] INT NOT NULL,
    [description] NVARCHAR(MAX) NOT NULL
);

-- =========================
-- Table: OrderFeedback
-- =========================
CREATE TABLE [OrderFeedback] (
    [id] INT IDENTITY(1,1) PRIMARY KEY,
    [order_id] INT,
    [store_manager_id] INT,
    [feedback_type] NVARCHAR(30),
    [severity] NVARCHAR(20),
    [content] NVARCHAR(500),
    [resolved] BIT,
    [resolved_by] INT,
    [resolved_at] DATETIME2,
    [created_at] DATETIME2
);

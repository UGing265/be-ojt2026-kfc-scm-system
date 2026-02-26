CREATE DATABASE [OJTSP26_finance];
GO

USE [OJTSP26_finance];
GO

-- =========================
-- Table: StoreCredit
-- =========================
CREATE TABLE [StoreCredit] (
    [store_id] INT PRIMARY KEY,
    [credit_limit] DECIMAL(12,2),
    [used_amount] DECIMAL(12,2),
    [available_credit] DECIMAL(12,2),
    [status] NVARCHAR(20),
    [last_updated] DATETIME2,
    [updated_by] INT
);

-- =========================
-- Table: CreditRequests
-- =========================
CREATE TABLE [CreditRequests] (
    [id] INT IDENTITY(1,1) PRIMARY KEY,
    [store_id] INT,
    [requested_limit] DECIMAL(12,2),
    [reason] NVARCHAR(255),
    [status] NVARCHAR(20),
    [approved_by] INT
);

-- =========================
-- Table: CreditExceptions
-- =========================
CREATE TABLE [CreditExceptions] (
    [id] INT IDENTITY(1,1) PRIMARY KEY,
    [order_id] INT,
    [store_id] INT,
    [approved_by] INT,
    [decision] NVARCHAR(20),
    [comment] NVARCHAR(255),
    [created_at] DATETIME2
);

-- =========================
-- Table: Payments
-- =========================
CREATE TABLE [Payments] (
    [id] INT IDENTITY(1,1) PRIMARY KEY,
    [store_id] INT,
    [amount] DECIMAL(12,2),
    [status] NVARCHAR(20),
    [confirmed_by] INT,
    [created_at] DATETIME2
);

-- =========================
-- Table: PaymentStatusHistory
-- =========================
CREATE TABLE [PaymentStatusHistory] (
    [id] INT IDENTITY(1,1) PRIMARY KEY,
    [payment_id] INT,
    [old_status] NVARCHAR(20),
    [new_status] NVARCHAR(20),
    [changed_by] INT,
    [changed_at] DATETIME2,
    CONSTRAINT [FK_PaymentStatusHistory_Payments]
        FOREIGN KEY ([payment_id]) REFERENCES [Payments]([id])
);

-- =========================
-- Table: CreditRiskAssessments
-- =========================
CREATE TABLE [CreditRiskAssessments] (
    [id] INT IDENTITY(1,1) PRIMARY KEY,
    [store_id] INT,
    [risk_score] INT,
    [risk_category] NVARCHAR(20),
    [overdue_days] INT,
    [assessed_by] INT,
    [created_at] DATETIME2
);

-- =========================
-- Table: AuditLogs
-- =========================
CREATE TABLE [AuditLogs] (
    [id] INT IDENTITY(1,1) PRIMARY KEY,
    [actor_id] INT,
    [action] NVARCHAR(50),
    [entity_type] NVARCHAR(50),
    [entity_id] INT,
    [old_value] NVARCHAR(MAX),
    [new_value] NVARCHAR(MAX),
    [is_critical_action] BIT DEFAULT 0,
    [ip_address] NVARCHAR(45),
    [user_agent] NVARCHAR(MAX),
    [session_id] NVARCHAR(100),
    [created_at] DATETIME2
);

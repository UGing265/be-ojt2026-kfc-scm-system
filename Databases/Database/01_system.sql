CREATE DATABASE [OJTSP26_system];
GO

USE [OJTSP26_system];
GO

-- =========================
-- Table: SystemMaintenance
-- =========================
CREATE TABLE [SystemMaintenance] (
    [id] INT IDENTITY(1,1) PRIMARY KEY,
    [started_by] INT NOT NULL,
    [start_time] DATETIME2,
    [end_time] DATETIME2,
    [reason] NVARCHAR(255),
    [affected_modules] NVARCHAR(MAX),
    [maintenance_mode] NVARCHAR(20),
    [notification_sent] BIT DEFAULT 0,
    [created_at] DATETIME2
);

-- =========================
-- Table: NotificationLogs
-- =========================
CREATE TABLE [NotificationLogs] (
    [id] INT IDENTITY(1,1) PRIMARY KEY,
    [recipient_id] INT,
    [channel] NVARCHAR(20),
    [event_type] NVARCHAR(50),
    [content] NVARCHAR(500),
    [status] NVARCHAR(20),
    [created_at] DATETIME2
);

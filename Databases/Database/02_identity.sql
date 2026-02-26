CREATE DATABASE [OJTSP26_identity];
GO

USE [OJTSP26_identity];
GO

-- =========================
-- Table: Roles
-- =========================
CREATE TABLE [Roles] (
    [id] INT IDENTITY(1,1) PRIMARY KEY,
    [name] NVARCHAR(30) UNIQUE NOT NULL
);

-- =========================
-- Table: Users
-- =========================
CREATE TABLE [Users] (
    [id] INT IDENTITY(1,1) PRIMARY KEY,
    [username] NVARCHAR(50) UNIQUE NOT NULL,
    [email] NVARCHAR(100) UNIQUE NOT NULL,
    [password_hash] NVARCHAR(255) NOT NULL,
    [role_id] INT NOT NULL,
    [status] NVARCHAR(20) DEFAULT 'Active',
    [created_at] DATETIME2,
    CONSTRAINT [FK_Users_Roles]
        FOREIGN KEY ([role_id]) REFERENCES [Roles]([id])
);

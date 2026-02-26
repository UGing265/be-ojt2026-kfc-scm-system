CREATE DATABASE [OJTSP26_retail];
GO

USE [OJTSP26_retail];
GO

-- =========================
-- Table: Franchises
-- =========================
CREATE TABLE [Franchises] (
    [id] INT IDENTITY(1,1) PRIMARY KEY,
    [owner_id] INT NOT NULL,
    [name] NVARCHAR(100) NOT NULL,
    [status] NVARCHAR(20) DEFAULT 'Active'
);

-- =========================
-- Table: Stores
-- =========================
CREATE TABLE [Stores] (
    [id] INT IDENTITY(1,1) PRIMARY KEY,
    [franchise_id] INT NOT NULL,
    [name] NVARCHAR(100) NOT NULL,
    [status] NVARCHAR(20) DEFAULT 'Active',
    CONSTRAINT [FK_Stores_Franchises]
        FOREIGN KEY ([franchise_id]) REFERENCES [Franchises]([id])
);

-- =========================
-- Table: StoreManagers
-- =========================
CREATE TABLE [StoreManagers] (
    [id] INT IDENTITY(1,1) PRIMARY KEY,
    [store_id] INT NOT NULL,
    [user_id] INT NOT NULL,
    [approved_by] INT,
    [status] NVARCHAR(20) DEFAULT 'Pending',
    CONSTRAINT [FK_StoreManagers_Stores]
        FOREIGN KEY ([store_id]) REFERENCES [Stores]([id])
);

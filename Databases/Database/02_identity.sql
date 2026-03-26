USE [master]
GO
IF DB_ID('OJTSP26_identity') IS NOT NULL
BEGIN
    ALTER DATABASE [OJTSP26_identity] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE [OJTSP26_identity];
END
GO
CREATE DATABASE [OJTSP26_identity];
GO
USE [OJTSP26_identity]
GO

-- =========================
-- Table: Roles
-- =========================
CREATE TABLE [dbo].[Roles] (
    [id]   INT IDENTITY(1,1) NOT NULL,
    [name] NVARCHAR(30) NOT NULL,
    CONSTRAINT [PK_Roles] PRIMARY KEY CLUSTERED ([id]),
    CONSTRAINT [UQ_Roles_name] UNIQUE ([name])
) ON [PRIMARY]
GO

-- =========================
-- Table: Users
-- =========================
CREATE TABLE [dbo].[Users] (
    [id]            INT IDENTITY(1,1) NOT NULL,
    [username]      NVARCHAR(50) NOT NULL,
    [email]         NVARCHAR(100) NOT NULL,
    [password_hash] NVARCHAR(255) NOT NULL,
    [role_id]       INT NOT NULL,
    [status]        NVARCHAR(20) NOT NULL DEFAULT 'Active',
    [created_at]    DATETIME NULL DEFAULT (GETDATE()),
    [fullname]      NVARCHAR(50) NULL,
    [phone]         NVARCHAR(12) NULL,
    [manager_id]    INT NULL,
    [is_active_mail] BIT NOT NULL DEFAULT 0,
    CONSTRAINT [PK_Users] PRIMARY KEY CLUSTERED ([id]),
    CONSTRAINT [UQ_Users_email] UNIQUE ([email]),
    CONSTRAINT [UQ_Users_username] UNIQUE ([username])
) ON [PRIMARY]
GO

-- =========================
-- Table: EmailVerificationTokens
-- =========================
CREATE TABLE [dbo].[EmailVerificationTokens] (
    [id]              INT IDENTITY(1,1) NOT NULL,
    [user_id]         INT NOT NULL,
    [otp_code]        NVARCHAR(10) NOT NULL,
    [expiration_time] DATETIME2(7) NOT NULL,
    [is_used]         BIT NOT NULL DEFAULT 0,
    [created_at]      DATETIME2(7) NOT NULL DEFAULT (GETDATE()),
    CONSTRAINT [PK_EmailVerificationTokens] PRIMARY KEY CLUSTERED ([id])
) ON [PRIMARY]
GO

-- =========================
-- Table: PasswordResetTokens
-- =========================
CREATE TABLE [dbo].[PasswordResetTokens] (
    [id]              INT IDENTITY(1,1) NOT NULL,
    [user_id]         INT NOT NULL,
    [otp_code]        NVARCHAR(10) NOT NULL,
    [expiration_time] DATETIME NOT NULL,
    [is_used]         BIT NOT NULL DEFAULT 0,
    [created_at]      DATETIME NOT NULL DEFAULT (GETDATE()),
    CONSTRAINT [PK_PasswordResetTokens] PRIMARY KEY CLUSTERED ([id])
) ON [PRIMARY]
GO

-- Foreign Keys
ALTER TABLE [dbo].[Users]
    ADD CONSTRAINT [FK_Users_Roles] FOREIGN KEY ([role_id]) REFERENCES [dbo].[Roles] ([id])
GO
ALTER TABLE [dbo].[EmailVerificationTokens]
    ADD CONSTRAINT [FK_EmailVerificationTokens_Users] FOREIGN KEY ([user_id]) REFERENCES [dbo].[Users] ([id]) ON DELETE CASCADE
GO
ALTER TABLE [dbo].[PasswordResetTokens]
    ADD CONSTRAINT [FK_PasswordResetTokens_Users] FOREIGN KEY ([user_id]) REFERENCES [dbo].[Users] ([id]) ON DELETE CASCADE
GO

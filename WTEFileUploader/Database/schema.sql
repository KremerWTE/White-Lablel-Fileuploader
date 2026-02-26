-- =============================================================================
-- WTE File Upload Portal - Complete Database Setup Script
-- =============================================================================
-- This script creates the database, login, user, schema, and seed data
-- Server: 69.166.143.87
-- Database: WTEFileMgr
-- Login: WteFileApp
-- Password: 0neStrongP@ssw0rd###
--
-- INSTRUCTIONS:
-- 1. Connect to SQL Server as a user with sysadmin or dbcreator privileges
-- 2. Run this entire script
-- 3. Verify the database and login were created successfully
-- =============================================================================

-- Switch to master database to create new database and login
USE master;
GO

-- Create database if it doesn't exist
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'WTEFileMgr')
BEGIN
    CREATE DATABASE WTEFileMgr;
    PRINT 'Database WTEFileMgr created successfully.';
END
ELSE
BEGIN
    PRINT 'Database WTEFileMgr already exists.';
END
GO

-- Create SQL Server login if it doesn't exist
IF NOT EXISTS (SELECT name FROM sys.server_principals WHERE name = 'WteFileApp')
BEGIN
    CREATE LOGIN WteFileApp WITH PASSWORD = 'YOUR_DB_PASSWORD',
        DEFAULT_DATABASE = WTEFileMgr,
        CHECK_POLICY = ON,
        CHECK_EXPIRATION = OFF;
    PRINT 'Login WteFileApp created successfully.';
END
ELSE
BEGIN
    PRINT 'Login WteFileApp already exists.';
END
GO

-- Switch to the application database
USE WTEFileMgr;
GO

-- Create database user for the login if it doesn't exist
IF NOT EXISTS (SELECT name FROM sys.database_principals WHERE name = 'WteFileApp')
BEGIN
    CREATE USER WteFileApp FOR LOGIN WteFileApp;
    PRINT 'Database user WteFileApp created successfully.';
END
ELSE
BEGIN
    PRINT 'Database user WteFileApp already exists.';
END
GO

-- Grant necessary permissions to the application user
-- Grant read/write permissions on the database
ALTER ROLE db_datareader ADD MEMBER WteFileApp;
ALTER ROLE db_datawriter ADD MEMBER WteFileApp;
PRINT 'Granted db_datareader and db_datawriter roles to WteFileApp.';
GO

-- =============================================================================
-- CREATE SCHEMA TABLES
-- =============================================================================

-- Client Domains Table
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[ClientDomains]') AND type in (N'U'))
BEGIN
    CREATE TABLE ClientDomains (
        DomainID UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
        DomainName VARCHAR(255) NOT NULL UNIQUE,
        FirstSeenDate DATETIME NOT NULL DEFAULT GETUTCDATE(),
        TotalUploads INT NOT NULL DEFAULT 0
    );

    CREATE INDEX IX_ClientDomains_DomainName ON ClientDomains(DomainName);
    PRINT 'Table ClientDomains created successfully.';
END
ELSE
BEGIN
    PRINT 'Table ClientDomains already exists.';
END
GO

-- Uploads Table
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Uploads]') AND type in (N'U'))
BEGIN
    CREATE TABLE Uploads (
        UploadID UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
        Email VARCHAR(255) NOT NULL,
        FileName VARCHAR(500) NOT NULL,
        OriginalFileName VARCHAR(500) NOT NULL,
        FileSize BIGINT NOT NULL,
        Notes NTEXT NULL,
        UploadDate DATETIME NOT NULL DEFAULT GETUTCDATE(),
        S3Path VARCHAR(1000) NOT NULL,
        IPAddress VARCHAR(45) NOT NULL,
        DomainID UNIQUEIDENTIFIER NOT NULL,
        FOREIGN KEY (DomainID) REFERENCES ClientDomains(DomainID)
    );

    CREATE INDEX IX_Uploads_Email ON Uploads(Email);
    CREATE INDEX IX_Uploads_DomainID ON Uploads(DomainID);
    CREATE INDEX IX_Uploads_UploadDate ON Uploads(UploadDate DESC);
    PRINT 'Table Uploads created successfully.';
END
ELSE
BEGIN
    PRINT 'Table Uploads already exists.';
END
GO

-- Admins Table
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Admins]') AND type in (N'U'))
BEGIN
    CREATE TABLE Admins (
        AdminID UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
        Email VARCHAR(255) NOT NULL UNIQUE,
        CreatedDate DATETIME NOT NULL DEFAULT GETUTCDATE(),
        LastLoginDate DATETIME NULL,
        IsActive BIT NOT NULL DEFAULT 1
    );
    PRINT 'Table Admins created successfully.';
END
ELSE
BEGIN
    PRINT 'Table Admins already exists.';
END
GO

-- Admin Login Tokens Table
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[AdminLoginTokens]') AND type in (N'U'))
BEGIN
    CREATE TABLE AdminLoginTokens (
        TokenID UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
        AdminEmail VARCHAR(255) NOT NULL,
        Token VARCHAR(14) NOT NULL,
        ExpiresAt DATETIME NOT NULL,
        IsUsed BIT NOT NULL DEFAULT 0,
        CreatedAt DATETIME NOT NULL DEFAULT GETUTCDATE()
    );

    CREATE INDEX IX_AdminLoginTokens_Token ON AdminLoginTokens(Token);
    CREATE INDEX IX_AdminLoginTokens_ExpiresAt ON AdminLoginTokens(ExpiresAt);
    PRINT 'Table AdminLoginTokens created successfully.';
END
ELSE
BEGIN
    PRINT 'Table AdminLoginTokens already exists.';
END
GO

-- =============================================================================
-- SEED DATA
-- =============================================================================

-- Insert admin user (eric@wte.net) if not exists
IF NOT EXISTS (SELECT 1 FROM Admins WHERE Email = 'eric@wte.net')
BEGIN
    INSERT INTO Admins (Email) VALUES ('eric@wte.net');
    PRINT 'Admin user eric@wte.net created successfully.';
END
ELSE
BEGIN
    PRINT 'Admin user eric@wte.net already exists.';
END
GO

-- =============================================================================
-- VERIFICATION
-- =============================================================================

PRINT '';
PRINT '=============================================================================';
PRINT 'SETUP COMPLETE - Verification Results';
PRINT '=============================================================================';
PRINT '';

-- Verify database
IF EXISTS (SELECT name FROM sys.databases WHERE name = 'WTEFileMgr')
    PRINT '[OK] Database WTEFileMgr exists';
ELSE
    PRINT '[ERROR] Database WTEFileMgr does not exist!';

-- Verify login
IF EXISTS (SELECT name FROM sys.server_principals WHERE name = 'WteFileApp')
    PRINT '[OK] Login WteFileApp exists';
ELSE
    PRINT '[ERROR] Login WteFileApp does not exist!';

-- Verify user
IF EXISTS (SELECT name FROM sys.database_principals WHERE name = 'WteFileApp')
    PRINT '[OK] Database user WteFileApp exists';
ELSE
    PRINT '[ERROR] Database user WteFileApp does not exist!';

-- Verify tables
DECLARE @TableCount INT;
SELECT @TableCount = COUNT(*)
FROM sys.objects
WHERE type = 'U'
AND name IN ('ClientDomains', 'Uploads', 'Admins', 'AdminLoginTokens');

IF @TableCount = 4
    PRINT '[OK] All 4 tables created';
ELSE
    PRINT '[ERROR] Expected 4 tables, found ' + CAST(@TableCount AS VARCHAR(10));

-- Verify admin user
IF EXISTS (SELECT 1 FROM Admins WHERE Email = 'eric@wte.net')
    PRINT '[OK] Admin user eric@wte.net exists';
ELSE
    PRINT '[ERROR] Admin user eric@wte.net does not exist!';

PRINT '';
PRINT 'Database setup complete. Connection string for appsettings.json:';
PRINT 'Server=69.166.143.87;Database=WTEFileMgr;User Id=WteFileApp;Password=0neStrongP@ssw0rd###;TrustServerCertificate=True;';
PRINT '';
PRINT '=============================================================================';
GO

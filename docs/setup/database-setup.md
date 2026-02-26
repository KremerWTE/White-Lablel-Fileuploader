# Database Setup Instructions

This document provides instructions for setting up the SQL Server database for the WTE File Upload Portal.

## Database Connection Information

- **Server:** 10.100.1.87
- **Database:** WTEFileMgr
- **User:** WteFileApp
- **Password:** 0neStrongP@ssw0rd###

## Prerequisites

- SQL Server command-line tools (`sqlcmd`) installed
- Network access to SQL Server at 10.100.1.87
- WteFileApp user credentials

## Running the Schema Script

The database schema is defined in `/WTEFileUploader/Database/schema.sql` and creates the following tables:

- **ClientDomains** - Stores client domain information
- **Uploads** - Tracks file upload records
- **Admins** - Admin user accounts
- **AdminLoginTokens** - Temporary login tokens for admin authentication

### Option 1: Using sqlcmd (Recommended)

From the project root directory, run:

```bash
sqlcmd -S 10.100.1.87 -U WteFileApp -P "0neStrongP@ssw0rd###" -d WTEFileMgr -i WTEFileUploader/Database/schema.sql
```

### Option 2: Using SQL Server Management Studio (SSMS)

1. Open SQL Server Management Studio
2. Connect to server: 10.100.1.87
3. Use credentials: WteFileApp / 0neStrongP@ssw0rd###
4. Open the schema.sql file
5. Ensure the database context is set to WTEFileMgr
6. Execute the script

### Option 3: Using Azure Data Studio

1. Open Azure Data Studio
2. Create a new connection to 10.100.1.87
3. Use SQL Login with WteFileApp credentials
4. Open schema.sql file
5. Select WTEFileMgr database
6. Run the script

## Verification Steps

After running the schema script, verify the setup:

### 1. Verify Tables Created

```sql
USE WTEFileMgr;
GO

SELECT TABLE_NAME
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_TYPE = 'BASE TABLE'
ORDER BY TABLE_NAME;
```

Expected output should show:
- AdminLoginTokens
- Admins
- ClientDomains
- Uploads

### 2. Verify Initial Admin User

```sql
SELECT * FROM Admins;
```

Expected: One row with email 'admin@wte.net'

### 3. Verify Indexes

```sql
SELECT
    t.name AS TableName,
    i.name AS IndexName,
    i.type_desc AS IndexType
FROM sys.indexes i
INNER JOIN sys.tables t ON i.object_id = t.object_id
WHERE t.name IN ('ClientDomains', 'Uploads', 'AdminLoginTokens')
ORDER BY t.name, i.name;
```

### 4. Test Application Connection

Start the application:

```bash
cd WTEFileUploader
dotnet run
```

Expected: Application starts without database connection errors in the console.

## Manual Testing Checklist

### Client Upload Flow

- [ ] Navigate to the landing page (https://localhost:5001)
- [ ] Enter a valid email address
- [ ] Upload a small test file (< 10MB)
- [ ] Verify success message appears
- [ ] Check S3 bucket for uploaded file
- [ ] Query Uploads table to verify database record:
  ```sql
  SELECT TOP 10 * FROM Uploads ORDER BY UploadDate DESC;
  ```
- [ ] Check email inbox for confirmation (if SMTP is configured)

### Admin Authentication Flow

- [ ] Navigate to /Admin/Login
- [ ] Enter admin@wte.net email
- [ ] Check email for OTP code
- [ ] Enter the OTP code
- [ ] Verify successful login and redirect to dashboard
- [ ] Verify AdminLoginTokens table shows the token marked as used:
  ```sql
  SELECT TOP 10 * FROM AdminLoginTokens ORDER BY CreatedAt DESC;
  ```

### Admin Dashboard Flow

- [ ] Verify uploaded files appear in the dashboard
- [ ] Check that client domain information is displayed correctly
- [ ] Test file download functionality
- [ ] Verify download creates presigned S3 URL
- [ ] Confirm file downloads successfully
- [ ] Test pagination (if multiple uploads exist)
- [ ] Test filtering by email or domain

## Troubleshooting

### Cannot Connect to SQL Server

- Verify network connectivity: `ping 10.100.1.87`
- Check firewall rules allow SQL Server port (default 1433)
- Verify WteFileApp user has correct permissions

### Schema Script Fails

- Check if tables already exist (script does not include DROP statements)
- Verify database WTEFileMgr exists
- Check user has CREATE TABLE permissions

### Application Cannot Connect

- Verify connection string in appsettings.json matches server details
- Check SQL Server allows SQL Authentication (not just Windows Authentication)
- Verify WteFileApp user has SELECT, INSERT, UPDATE permissions on all tables

### Admin Login Not Working

- Verify SMTP settings in appsettings.json for email delivery
- Check AdminLoginTokens table for generated tokens
- Verify admin@wte.net exists in Admins table
- Check token expiration time (15 minutes default)

## Security Notes

- The password in this document is for development/testing purposes
- Production deployments should use:
  - Azure Key Vault or similar secret management
  - Environment variables for sensitive configuration
  - Principle of least privilege for database user permissions
- Never commit appsettings.json with actual passwords to source control
- Use appsettings.Production.json with secure configuration management

## Support

For issues or questions, contact:
- Technical Support: support@wte.net
- Internal IT: Check with database administrators for server access

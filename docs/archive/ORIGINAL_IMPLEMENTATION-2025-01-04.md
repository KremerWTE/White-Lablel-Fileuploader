# WTE File Upload Portal Implementation Plan

> **For Claude:** REQUIRED SUB-SKILL: Use superpowers:executing-plans to implement this plan task-by-task.

**Goal:** Build a professional dark-mode file upload portal allowing clients to upload files up to 5GB to S3, with admin dashboard for file management.

**Architecture:** ASP.NET Core 8.0 Razor Pages with direct-to-S3 uploads using pre-signed URLs. Session-based client flow, OTP-based admin authentication, SQL Server audit logging, SocketLabs email notifications.

**Tech Stack:** ASP.NET Core 8.0, Entity Framework Core, SQL Server, AWS S3 SDK, Serilog, SocketLabs SMTP

---

## Task 1: Project Initialization and Dependencies

**Files:**
- Create: `WTEFileUploader.sln`
- Create: `WTEFileUploader/WTEFileUploader.csproj`
- Create: `WTEFileUploader/Program.cs`
- Create: `WTEFileUploader/appsettings.json`
- Create: `WTEFileUploader/appsettings.Development.json`

**Step 1: Create ASP.NET Core Razor Pages project**

Run:
```bash
dotnet new sln -n WTEFileUploader
dotnet new razor -n WTEFileUploader -f net8.0
dotnet sln add WTEFileUploader/WTEFileUploader.csproj
cd WTEFileUploader
```

Expected: Project created with default Razor Pages structure

**Step 2: Add required NuGet packages**

Run:
```bash
dotnet add package Microsoft.EntityFrameworkCore --version 8.0.0
dotnet add package Microsoft.EntityFrameworkCore.SqlServer --version 8.0.0
dotnet add package Microsoft.EntityFrameworkCore.Tools --version 8.0.0
dotnet add package AWSSDK.S3 --version 3.7.0
dotnet add package Serilog.AspNetCore --version 8.0.0
dotnet add package Serilog.Sinks.Console --version 5.0.0
dotnet add package Serilog.Sinks.File --version 5.0.0
```

Expected: All packages installed successfully

**Step 3: Configure appsettings.json**

File: `WTEFileUploader/appsettings.json`

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=10.100.1.87;Database=WTEFileMgr;User Id=WteFileApp;Password=0neStrongP@ssw0rd###;TrustServerCertificate=True"
  },
  "AWS": {
    "AccessKey": "YOUR_AWS_ACCESS_KEY_ID",
    "SecretKey": "YOUR_AWS_SECRET_ACCESS_KEY",
    "Region": "us-east-1",
    "S3": {
      "BucketName": "ncvets",
      "Folder": "assets",
      "PublicUrlBase": "https://ncvets.s3.us-east-1.amazonaws.com/assets"
    }
  },
  "Email": {
    "SmtpHost": "smtp.example.com",
    "SmtpPort": 587,
    "SmtpUser": "YOUR_SMTP_USER",
    "SmtpPassword": "YOUR_DB_PASSWORD",
    "FromAddress": "reports@wte.com",
    "SalesEmail": "sales@wte.net"
  },
  "RateLimit": {
    "MaxUploadsPerHour": 10
  },
  "Upload": {
    "MaxFileSizeBytes": 5368709120,
    "AllowedExtensions": [".pdf", ".docx", ".xlsx", ".jpg", ".jpeg", ".png", ".zip"]
  },
  "Session": {
    "IdleTimeoutMinutes": 20
  },
  "Serilog": {
    "MinimumLevel": {
      "Default": "Information",
      "Override": {
        "Microsoft": "Warning",
        "System": "Warning"
      }
    },
    "WriteTo": [
      {
        "Name": "Console"
      },
      {
        "Name": "File",
        "Args": {
          "path": "logs/wte-uploader-.log",
          "rollingInterval": "Day",
          "retainedFileCountLimit": 30
        }
      }
    ]
  },
  "AllowedHosts": "*"
}
```

**Step 4: Create development settings**

File: `WTEFileUploader/appsettings.Development.json`

```json
{
  "Serilog": {
    "MinimumLevel": {
      "Default": "Debug"
    }
  }
}
```

**Step 5: Verify project builds**

Run:
```bash
dotnet build
```

Expected: Build succeeded with 0 warnings

**Step 6: Commit**

Run:
```bash
git add .
git commit -m "feat: initialize ASP.NET Core Razor Pages project with dependencies

- Add EF Core, AWS S3 SDK, Serilog packages
- Configure appsettings with S3, email, database credentials
- Set up Serilog for structured logging"
```

---

## Task 2: Database Schema and Models

**Files:**
- Create: `Database/schema.sql`
- Create: `Data/Models/Upload.cs`
- Create: `Data/Models/ClientDomain.cs`
- Create: `Data/Models/Admin.cs`
- Create: `Data/Models/AdminLoginToken.cs`
- Create: `Data/ApplicationDbContext.cs`

**Step 1: Create database schema script**

File: `Database/schema.sql`

```sql
-- WTE File Upload Portal Database Schema
-- Database: WTEFileMgr
-- Server: 10.100.1.87

USE WTEFileMgr;
GO

-- Client Domains Table
CREATE TABLE ClientDomains (
    DomainID UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    DomainName VARCHAR(255) NOT NULL UNIQUE,
    FirstSeenDate DATETIME NOT NULL DEFAULT GETDATE(),
    TotalUploads INT NOT NULL DEFAULT 0
);

CREATE INDEX IX_ClientDomains_DomainName ON ClientDomains(DomainName);
GO

-- Uploads Table
CREATE TABLE Uploads (
    UploadID UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    Email VARCHAR(255) NOT NULL,
    FileName VARCHAR(500) NOT NULL,
    OriginalFileName VARCHAR(500) NOT NULL,
    FileSize BIGINT NOT NULL,
    Notes NTEXT NULL,
    UploadDate DATETIME NOT NULL DEFAULT GETDATE(),
    S3Path VARCHAR(1000) NOT NULL,
    IPAddress VARCHAR(45) NOT NULL,
    DomainID UNIQUEIDENTIFIER NOT NULL,
    FOREIGN KEY (DomainID) REFERENCES ClientDomains(DomainID)
);

CREATE INDEX IX_Uploads_Email ON Uploads(Email);
CREATE INDEX IX_Uploads_DomainID ON Uploads(DomainID);
CREATE INDEX IX_Uploads_UploadDate ON Uploads(UploadDate DESC);
GO

-- Admins Table
CREATE TABLE Admins (
    AdminID UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    Email VARCHAR(255) NOT NULL UNIQUE,
    CreatedDate DATETIME NOT NULL DEFAULT GETDATE(),
    LastLoginDate DATETIME NULL,
    IsActive BIT NOT NULL DEFAULT 1
);
GO

-- Admin Login Tokens Table
CREATE TABLE AdminLoginTokens (
    TokenID UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    AdminEmail VARCHAR(255) NOT NULL,
    Token VARCHAR(14) NOT NULL,
    ExpiresAt DATETIME NOT NULL,
    IsUsed BIT NOT NULL DEFAULT 0,
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE()
);

CREATE INDEX IX_AdminLoginTokens_Token ON AdminLoginTokens(Token);
CREATE INDEX IX_AdminLoginTokens_ExpiresAt ON AdminLoginTokens(ExpiresAt);
GO

-- Insert first admin user
INSERT INTO Admins (Email) VALUES ('admin@wte.net');
GO
```

**Step 2: Create ClientDomain model**

File: `Data/Models/ClientDomain.cs`

```csharp
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WTEFileUploader.Data.Models;

[Table("ClientDomains")]
public class ClientDomain
{
    [Key]
    public Guid DomainID { get; set; } = Guid.NewGuid();

    [Required]
    [MaxLength(255)]
    public string DomainName { get; set; } = string.Empty;

    public DateTime FirstSeenDate { get; set; } = DateTime.UtcNow;

    public int TotalUploads { get; set; } = 0;

    // Navigation property
    public virtual ICollection<Upload> Uploads { get; set; } = new List<Upload>();
}
```

**Step 3: Create Upload model**

File: `Data/Models/Upload.cs`

```csharp
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WTEFileUploader.Data.Models;

[Table("Uploads")]
public class Upload
{
    [Key]
    public Guid UploadID { get; set; } = Guid.NewGuid();

    [Required]
    [MaxLength(255)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [MaxLength(500)]
    public string FileName { get; set; } = string.Empty;

    [Required]
    [MaxLength(500)]
    public string OriginalFileName { get; set; } = string.Empty;

    [Required]
    public long FileSize { get; set; }

    public string? Notes { get; set; }

    public DateTime UploadDate { get; set; } = DateTime.UtcNow;

    [Required]
    [MaxLength(1000)]
    public string S3Path { get; set; } = string.Empty;

    [Required]
    [MaxLength(45)]
    public string IPAddress { get; set; } = string.Empty;

    [Required]
    public Guid DomainID { get; set; }

    // Navigation property
    [ForeignKey("DomainID")]
    public virtual ClientDomain? ClientDomain { get; set; }
}
```

**Step 4: Create Admin model**

File: `Data/Models/Admin.cs`

```csharp
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WTEFileUploader.Data.Models;

[Table("Admins")]
public class Admin
{
    [Key]
    public Guid AdminID { get; set; } = Guid.NewGuid();

    [Required]
    [MaxLength(255)]
    public string Email { get; set; } = string.Empty;

    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    public DateTime? LastLoginDate { get; set; }

    public bool IsActive { get; set; } = true;
}
```

**Step 5: Create AdminLoginToken model**

File: `Data/Models/AdminLoginToken.cs`

```csharp
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WTEFileUploader.Data.Models;

[Table("AdminLoginTokens")]
public class AdminLoginToken
{
    [Key]
    public Guid TokenID { get; set; } = Guid.NewGuid();

    [Required]
    [MaxLength(255)]
    public string AdminEmail { get; set; } = string.Empty;

    [Required]
    [MaxLength(14)]
    public string Token { get; set; } = string.Empty;

    [Required]
    public DateTime ExpiresAt { get; set; }

    public bool IsUsed { get; set; } = false;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
```

**Step 6: Create ApplicationDbContext**

File: `Data/ApplicationDbContext.cs`

```csharp
using Microsoft.EntityFrameworkCore;
using WTEFileUploader.Data.Models;

namespace WTEFileUploader.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Upload> Uploads { get; set; }
    public DbSet<ClientDomain> ClientDomains { get; set; }
    public DbSet<Admin> Admins { get; set; }
    public DbSet<AdminLoginToken> AdminLoginTokens { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure Upload -> ClientDomain relationship
        modelBuilder.Entity<Upload>()
            .HasOne(u => u.ClientDomain)
            .WithMany(d => d.Uploads)
            .HasForeignKey(u => u.DomainID)
            .OnDelete(DeleteBehavior.Restrict);

        // Configure unique constraint on ClientDomains.DomainName
        modelBuilder.Entity<ClientDomain>()
            .HasIndex(d => d.DomainName)
            .IsUnique();

        // Configure unique constraint on Admins.Email
        modelBuilder.Entity<Admin>()
            .HasIndex(a => a.Email)
            .IsUnique();
    }
}
```

**Step 7: Verify project builds**

Run:
```bash
dotnet build
```

Expected: Build succeeded

**Step 8: Commit**

Run:
```bash
git add Database/ Data/
git commit -m "feat: add database schema and EF Core models

- Create SQL schema script with 4 tables
- Add Upload, ClientDomain, Admin, AdminLoginToken models
- Configure ApplicationDbContext with relationships
- Add indexes for performance"
```

---

## Task 3: S3 Service (TDD)

**Files:**
- Create: `Services/S3Service.cs`
- Create: `Services/Models/PreSignedUrlResponse.cs`
- Create: `Tests/Services/S3ServiceTests.cs` (optional for now, focus on integration)

**Step 1: Create PreSignedUrlResponse model**

File: `Services/Models/PreSignedUrlResponse.cs`

```csharp
namespace WTEFileUploader.Services.Models;

public class PreSignedUrlResponse
{
    public string PresignedUrl { get; set; } = string.Empty;
    public string S3Path { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
}
```

**Step 2: Create S3Service interface**

File: `Services/IS3Service.cs`

```csharp
using WTEFileUploader.Services.Models;

namespace WTEFileUploader.Services;

public interface IS3Service
{
    Task<PreSignedUrlResponse> GeneratePreSignedUploadUrlAsync(string originalFileName, string contentType);
    string GeneratePreSignedDownloadUrl(string s3Path);
}
```

**Step 3: Implement S3Service**

File: `Services/S3Service.cs`

```csharp
using Amazon;
using Amazon.S3;
using Amazon.S3.Model;
using WTEFileUploader.Services.Models;

namespace WTEFileUploader.Services;

public class S3Service : IS3Service
{
    private readonly IAmazonS3 _s3Client;
    private readonly string _bucketName;
    private readonly string _folder;
    private readonly ILogger<S3Service> _logger;

    public S3Service(IConfiguration configuration, ILogger<S3Service> logger)
    {
        _logger = logger;

        var accessKey = configuration["AWS:AccessKey"] ?? throw new InvalidOperationException("AWS AccessKey not configured");
        var secretKey = configuration["AWS:SecretKey"] ?? throw new InvalidOperationException("AWS SecretKey not configured");
        var region = configuration["AWS:Region"] ?? throw new InvalidOperationException("AWS Region not configured");
        _bucketName = configuration["AWS:S3:BucketName"] ?? throw new InvalidOperationException("AWS S3 BucketName not configured");
        _folder = configuration["AWS:S3:Folder"] ?? "assets";

        var credentials = new Amazon.Runtime.BasicAWSCredentials(accessKey, secretKey);
        var regionEndpoint = RegionEndpoint.GetBySystemName(region);
        _s3Client = new AmazonS3Client(credentials, regionEndpoint);
    }

    public async Task<PreSignedUrlResponse> GeneratePreSignedUploadUrlAsync(string originalFileName, string contentType)
    {
        try
        {
            // Generate GUID for unique filename
            var guid = Guid.NewGuid().ToString();
            var extension = Path.GetExtension(originalFileName);
            var fileNameWithoutExt = Path.GetFileNameWithoutExtension(originalFileName);
            var fileNameWithGuid = $"{fileNameWithoutExt}-{guid}{extension}";

            // Build S3 path with date structure: assets/YYYY/MM/DD/filename-guid.ext
            var now = DateTime.UtcNow;
            var s3Path = $"{_folder}/{now:yyyy}/{now:MM}/{now:dd}/{fileNameWithGuid}";

            // Generate pre-signed PUT URL (15-minute expiration)
            var request = new GetPreSignedUrlRequest
            {
                BucketName = _bucketName,
                Key = s3Path,
                Verb = HttpVerb.PUT,
                Expires = DateTime.UtcNow.AddMinutes(15),
                ContentType = contentType
            };

            var presignedUrl = await _s3Client.GetPreSignedURLAsync(request);

            _logger.LogInformation("Generated pre-signed upload URL for {FileName} at {S3Path}", originalFileName, s3Path);

            return new PreSignedUrlResponse
            {
                PresignedUrl = presignedUrl,
                S3Path = s3Path,
                FileName = fileNameWithGuid
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to generate pre-signed upload URL for {FileName}", originalFileName);
            throw;
        }
    }

    public string GeneratePreSignedDownloadUrl(string s3Path)
    {
        try
        {
            // Generate pre-signed GET URL (5-minute expiration)
            var request = new GetPreSignedUrlRequest
            {
                BucketName = _bucketName,
                Key = s3Path,
                Verb = HttpVerb.GET,
                Expires = DateTime.UtcNow.AddMinutes(5)
            };

            var presignedUrl = _s3Client.GetPreSignedURL(request);

            _logger.LogInformation("Generated pre-signed download URL for {S3Path}", s3Path);

            return presignedUrl;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to generate pre-signed download URL for {S3Path}", s3Path);
            throw;
        }
    }
}
```

**Step 4: Verify project builds**

Run:
```bash
dotnet build
```

Expected: Build succeeded

**Step 5: Commit**

Run:
```bash
git add Services/
git commit -m "feat: implement S3Service for pre-signed URLs

- Generate pre-signed upload URLs with 15-min expiration
- Generate pre-signed download URLs with 5-min expiration
- Add GUID to filenames for uniqueness
- Organize files by date: assets/YYYY/MM/DD/"
```

---

## Task 4: Email Service (TDD)

**Files:**
- Create: `Services/IEmailService.cs`
- Create: `Services/EmailService.cs`
- Create: `EmailTemplates/upload-confirmation.html`
- Create: `EmailTemplates/sales-notification.html`
- Create: `EmailTemplates/admin-otp.html`

**Step 1: Create email templates - Upload Confirmation**

File: `EmailTemplates/upload-confirmation.html`

```html
<!DOCTYPE html>
<html>
<head>
    <style>
        body { font-family: Arial, sans-serif; background-color: #1a1a1a; color: #f0f0f0; padding: 20px; margin: 0; }
        .container { max-width: 600px; margin: 0 auto; background-color: #2d2d2d; padding: 30px; border-radius: 8px; }
        .logo { text-align: center; margin-bottom: 30px; }
        .logo img { max-width: 200px; }
        h1 { color: #f0f0f0; font-size: 24px; margin-bottom: 20px; }
        p { line-height: 1.6; font-size: 16px; }
        .details { background-color: #1a1a1a; padding: 15px; border-radius: 4px; margin: 20px 0; }
        .footer { text-align: center; margin-top: 30px; font-size: 14px; color: #888; }
    </style>
</head>
<body>
    <div class="container">
        <div class="logo">
            <img src="https://www.wte.net/app_themes/wte2022/assets/img/wte-text-logo_white@2x.png" alt="WTE Solutions">
        </div>
        <h1>File Upload Confirmation</h1>
        <p>Thank you for uploading your file to WTE Solutions. We have successfully received your submission.</p>
        <div class="details">
            <strong>File:</strong> {{fileName}}<br>
            <strong>Upload Date:</strong> {{uploadDate}}
        </div>
        <p>Our team will review your file and reach out if we need any additional information.</p>
        <div class="footer">
            <p>If you have any questions, please contact us at support@wte.net</p>
            <p>&copy; 2025 WTE Solutions. All rights reserved.</p>
        </div>
    </div>
</body>
</html>
```

**Step 2: Create email templates - Sales Notification**

File: `EmailTemplates/sales-notification.html`

```html
<!DOCTYPE html>
<html>
<head>
    <style>
        body { font-family: Arial, sans-serif; background-color: #1a1a1a; color: #f0f0f0; padding: 20px; margin: 0; }
        .container { max-width: 700px; margin: 0 auto; background-color: #2d2d2d; padding: 30px; border-radius: 8px; }
        .logo { text-align: center; margin-bottom: 30px; }
        .logo img { max-width: 200px; }
        h1 { color: #f0f0f0; font-size: 24px; margin-bottom: 20px; }
        table { width: 100%; border-collapse: collapse; margin: 20px 0; }
        th, td { padding: 12px; text-align: left; border-bottom: 1px solid #4a4a4a; }
        th { background-color: #1a1a1a; font-weight: bold; }
        .notes { background-color: #1a1a1a; padding: 15px; border-radius: 4px; margin: 20px 0; }
        .footer { text-align: center; margin-top: 30px; font-size: 14px; color: #888; }
    </style>
</head>
<body>
    <div class="container">
        <div class="logo">
            <img src="https://www.wte.net/app_themes/wte2022/assets/img/wte-text-logo_white@2x.png" alt="WTE Solutions">
        </div>
        <h1>New File Upload</h1>
        <p>A client has uploaded a new file to the WTE portal.</p>
        <table>
            <tr>
                <th>Field</th>
                <th>Value</th>
            </tr>
            <tr>
                <td>Uploader Email</td>
                <td>{{uploaderEmail}}</td>
            </tr>
            <tr>
                <td>Client Domain</td>
                <td>{{clientDomain}}</td>
            </tr>
            <tr>
                <td>Filename</td>
                <td>{{fileName}}</td>
            </tr>
            <tr>
                <td>File (with GUID)</td>
                <td>{{fileNameWithGuid}}</td>
            </tr>
            <tr>
                <td>File Size</td>
                <td>{{fileSize}}</td>
            </tr>
            <tr>
                <td>Upload Date</td>
                <td>{{uploadDate}}</td>
            </tr>
        </table>
        <div class="notes">
            <strong>Notes from uploader:</strong><br>
            {{notes}}
        </div>
        <p>Log in to the admin portal to download and review the file.</p>
        <div class="footer">
            <p>&copy; 2025 WTE Solutions. All rights reserved.</p>
        </div>
    </div>
</body>
</html>
```

**Step 3: Create email templates - Admin OTP**

File: `EmailTemplates/admin-otp.html`

```html
<!DOCTYPE html>
<html>
<head>
    <style>
        body { font-family: Arial, sans-serif; background-color: #1a1a1a; color: #f0f0f0; padding: 20px; margin: 0; }
        .container { max-width: 600px; margin: 0 auto; background-color: #2d2d2d; padding: 30px; border-radius: 8px; }
        .logo { text-align: center; margin-bottom: 30px; }
        .logo img { max-width: 200px; }
        h1 { color: #f0f0f0; font-size: 24px; margin-bottom: 20px; }
        p { line-height: 1.6; font-size: 16px; }
        .code { background-color: #1a1a1a; padding: 20px; border-radius: 4px; margin: 20px 0; text-align: center; font-size: 32px; font-weight: bold; letter-spacing: 3px; color: #0066cc; }
        .footer { text-align: center; margin-top: 30px; font-size: 14px; color: #888; }
    </style>
</head>
<body>
    <div class="container">
        <div class="logo">
            <img src="https://www.wte.net/app_themes/wte2022/assets/img/wte-text-logo_white@2x.png" alt="WTE Solutions">
        </div>
        <h1>Admin Login Code</h1>
        <p>Your one-time login code for the WTE File Upload Admin Portal:</p>
        <div class="code">{{otpCode}}</div>
        <p>This code will expire in 15 minutes. Do not share this code with anyone.</p>
        <div class="footer">
            <p>If you did not request this code, please ignore this email.</p>
            <p>&copy; 2025 WTE Solutions. All rights reserved.</p>
        </div>
    </div>
</body>
</html>
```

**Step 4: Create EmailService interface**

File: `Services/IEmailService.cs`

```csharp
using WTEFileUploader.Data.Models;

namespace WTEFileUploader.Services;

public interface IEmailService
{
    Task SendUploadConfirmationAsync(string toEmail, string fileName);
    Task SendSalesNotificationAsync(Upload upload);
    Task SendAdminOTPAsync(string adminEmail, string otpCode);
}
```

**Step 5: Implement EmailService**

File: `Services/EmailService.cs`

```csharp
using System.Net;
using System.Net.Mail;
using WTEFileUploader.Data.Models;

namespace WTEFileUploader.Services;

public class EmailService : IEmailService
{
    private readonly string _smtpHost;
    private readonly int _smtpPort;
    private readonly string _smtpUser;
    private readonly string _smtpPassword;
    private readonly string _fromAddress;
    private readonly string _salesEmail;
    private readonly ILogger<EmailService> _logger;

    public EmailService(IConfiguration configuration, ILogger<EmailService> logger)
    {
        _logger = logger;
        _smtpHost = configuration["Email:SmtpHost"] ?? throw new InvalidOperationException("SMTP Host not configured");
        _smtpPort = int.Parse(configuration["Email:SmtpPort"] ?? "587");
        _smtpUser = configuration["Email:SmtpUser"] ?? throw new InvalidOperationException("SMTP User not configured");
        _smtpPassword = configuration["Email:SmtpPassword"] ?? throw new InvalidOperationException("SMTP Password not configured");
        _fromAddress = configuration["Email:FromAddress"] ?? throw new InvalidOperationException("From Address not configured");
        _salesEmail = configuration["Email:SalesEmail"] ?? throw new InvalidOperationException("Sales Email not configured");
    }

    public async Task SendUploadConfirmationAsync(string toEmail, string fileName)
    {
        try
        {
            var template = await LoadTemplateAsync("upload-confirmation.html");
            var body = template
                .Replace("{{fileName}}", fileName)
                .Replace("{{uploadDate}}", DateTime.Now.ToString("MMMM dd, yyyy h:mm tt"));

            await SendEmailAsync(toEmail, "File Upload Confirmation - WTE Solutions", body);

            _logger.LogInformation("Sent upload confirmation email to {Email}", toEmail);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send upload confirmation email to {Email}", toEmail);
            throw;
        }
    }

    public async Task SendSalesNotificationAsync(Upload upload)
    {
        try
        {
            var template = await LoadTemplateAsync("sales-notification.html");
            var body = template
                .Replace("{{uploaderEmail}}", upload.Email)
                .Replace("{{fileName}}", upload.OriginalFileName)
                .Replace("{{fileNameWithGuid}}", upload.FileName)
                .Replace("{{fileSize}}", FormatFileSize(upload.FileSize))
                .Replace("{{notes}}", upload.Notes ?? "No notes provided")
                .Replace("{{uploadDate}}", upload.UploadDate.ToString("MMMM dd, yyyy h:mm tt"))
                .Replace("{{clientDomain}}", upload.ClientDomain?.DomainName ?? "Unknown");

            await SendEmailAsync(_salesEmail, $"New File Upload from {upload.Email}", body);

            _logger.LogInformation("Sent sales notification email for upload {UploadID}", upload.UploadID);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send sales notification email for upload {UploadID}", upload.UploadID);
            throw;
        }
    }

    public async Task SendAdminOTPAsync(string adminEmail, string otpCode)
    {
        try
        {
            var template = await LoadTemplateAsync("admin-otp.html");
            var body = template.Replace("{{otpCode}}", otpCode);

            await SendEmailAsync(adminEmail, "WTE Admin Portal - Login Code", body);

            _logger.LogInformation("Sent admin OTP email to {Email}", adminEmail);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send admin OTP email to {Email}", adminEmail);
            throw;
        }
    }

    private async Task<string> LoadTemplateAsync(string templateName)
    {
        var path = Path.Combine(Directory.GetCurrentDirectory(), "EmailTemplates", templateName);
        if (!File.Exists(path))
        {
            throw new FileNotFoundException($"Email template not found: {templateName}");
        }
        return await File.ReadAllTextAsync(path);
    }

    private async Task SendEmailAsync(string to, string subject, string htmlBody)
    {
        using var smtp = new SmtpClient(_smtpHost, _smtpPort);
        smtp.Credentials = new NetworkCredential(_smtpUser, _smtpPassword);
        smtp.EnableSsl = true;

        var message = new MailMessage
        {
            From = new MailAddress(_fromAddress),
            Subject = subject,
            Body = htmlBody,
            IsBodyHtml = true
        };
        message.To.Add(to);

        await smtp.SendMailAsync(message);
    }

    private string FormatFileSize(long bytes)
    {
        string[] sizes = { "B", "KB", "MB", "GB", "TB" };
        double len = bytes;
        int order = 0;
        while (len >= 1024 && order < sizes.Length - 1)
        {
            order++;
            len = len / 1024;
        }
        return $"{len:0.##} {sizes[order]}";
    }
}
```

**Step 6: Verify project builds**

Run:
```bash
dotnet build
```

Expected: Build succeeded

**Step 7: Commit**

Run:
```bash
git add Services/ EmailTemplates/
git commit -m "feat: implement EmailService with HTML templates

- Add upload confirmation email template
- Add sales notification email template
- Add admin OTP email template
- Configure SocketLabs SMTP integration
- Add file size formatting helper"
```

---

## Task 5: Admin Authentication Service (TDD)

**Files:**
- Create: `Services/IAdminAuthService.cs`
- Create: `Services/AdminAuthService.cs`

**Step 1: Create AdminAuthService interface**

File: `Services/IAdminAuthService.cs`

```csharp
namespace WTEFileUploader.Services;

public interface IAdminAuthService
{
    string GenerateOTP();
    Task<bool> SendOTPAsync(string adminEmail);
    Task<bool> ValidateOTPAsync(string adminEmail, string code);
}
```

**Step 2: Implement AdminAuthService**

File: `Services/AdminAuthService.cs`

```csharp
using Microsoft.EntityFrameworkCore;
using WTEFileUploader.Data;
using WTEFileUploader.Data.Models;

namespace WTEFileUploader.Services;

public class AdminAuthService : IAdminAuthService
{
    private const string OTP_CHARS = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
    private readonly ApplicationDbContext _context;
    private readonly IEmailService _emailService;
    private readonly ILogger<AdminAuthService> _logger;

    public AdminAuthService(
        ApplicationDbContext context,
        IEmailService emailService,
        ILogger<AdminAuthService> logger)
    {
        _context = context;
        _emailService = emailService;
        _logger = logger;
    }

    public string GenerateOTP()
    {
        var random = new Random();
        var code = new char[12];
        for (int i = 0; i < 12; i++)
        {
            code[i] = OTP_CHARS[random.Next(OTP_CHARS.Length)];
        }
        return FormatOTP(new string(code));
    }

    private string FormatOTP(string code)
    {
        // Remove any existing hyphens
        code = code.Replace("-", "");

        // Format as XXXX-XXXX-XXXX
        if (code.Length == 12)
        {
            return $"{code.Substring(0, 4)}-{code.Substring(4, 4)}-{code.Substring(8, 4)}";
        }

        return code;
    }

    public async Task<bool> SendOTPAsync(string adminEmail)
    {
        try
        {
            // Verify admin exists and is active
            var admin = await _context.Admins
                .FirstOrDefaultAsync(a => a.Email == adminEmail && a.IsActive);

            if (admin == null)
            {
                _logger.LogWarning("OTP requested for non-existent or inactive admin: {Email}", adminEmail);
                return false;
            }

            // Generate OTP
            var otp = GenerateOTP();

            // Store in database
            var token = new AdminLoginToken
            {
                AdminEmail = adminEmail,
                Token = otp,
                ExpiresAt = DateTime.UtcNow.AddMinutes(15),
                IsUsed = false
            };

            _context.AdminLoginTokens.Add(token);
            await _context.SaveChangesAsync();

            // Send email
            await _emailService.SendAdminOTPAsync(adminEmail, otp);

            _logger.LogInformation("OTP generated and sent to {Email}", adminEmail);

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send OTP to {Email}", adminEmail);
            return false;
        }
    }

    public async Task<bool> ValidateOTPAsync(string adminEmail, string code)
    {
        try
        {
            // Find valid token
            var token = await _context.AdminLoginTokens
                .Where(t => t.AdminEmail == adminEmail
                         && t.Token == code
                         && !t.IsUsed
                         && t.ExpiresAt > DateTime.UtcNow)
                .OrderByDescending(t => t.CreatedAt)
                .FirstOrDefaultAsync();

            if (token == null)
            {
                _logger.LogWarning("Invalid OTP attempt for {Email}", adminEmail);
                return false;
            }

            // Mark as used
            token.IsUsed = true;
            await _context.SaveChangesAsync();

            // Update last login
            var admin = await _context.Admins.FirstOrDefaultAsync(a => a.Email == adminEmail);
            if (admin != null)
            {
                admin.LastLoginDate = DateTime.UtcNow;
                await _context.SaveChangesAsync();
            }

            _logger.LogInformation("OTP validated successfully for {Email}", adminEmail);

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to validate OTP for {Email}", adminEmail);
            return false;
        }
    }
}
```

**Step 3: Verify project builds**

Run:
```bash
dotnet build
```

Expected: Build succeeded

**Step 4: Commit**

Run:
```bash
git add Services/
git commit -m "feat: implement AdminAuthService for OTP authentication

- Generate 12-character alphanumeric OTP codes
- Format as XXXX-XXXX-XXXX
- Send OTP via email
- Validate OTP with single-use and expiration checks
- Update admin last login date"
```

---

## Task 6: Rate Limiting Service

**Files:**
- Create: `Services/IRateLimitService.cs`
- Create: `Services/RateLimitService.cs`

**Step 1: Create RateLimitService interface**

File: `Services/IRateLimitService.cs`

```csharp
namespace WTEFileUploader.Services;

public interface IRateLimitService
{
    bool IsAllowed(string ipAddress);
    int GetRemainingAttempts(string ipAddress);
}
```

**Step 2: Implement RateLimitService**

File: `Services/RateLimitService.cs`

```csharp
using Microsoft.Extensions.Caching.Memory;

namespace WTEFileUploader.Services;

public class RateLimitService : IRateLimitService
{
    private readonly IMemoryCache _cache;
    private readonly int _maxUploadsPerHour;
    private readonly ILogger<RateLimitService> _logger;

    public RateLimitService(
        IMemoryCache cache,
        IConfiguration configuration,
        ILogger<RateLimitService> logger)
    {
        _cache = cache;
        _logger = logger;
        _maxUploadsPerHour = int.Parse(configuration["RateLimit:MaxUploadsPerHour"] ?? "10");
    }

    public bool IsAllowed(string ipAddress)
    {
        var cacheKey = $"rate_limit_{ipAddress}";

        if (!_cache.TryGetValue(cacheKey, out List<DateTime>? uploadTimes))
        {
            uploadTimes = new List<DateTime>();
        }

        // Remove uploads older than 1 hour (sliding window)
        var oneHourAgo = DateTime.UtcNow.AddHours(-1);
        uploadTimes = uploadTimes!.Where(t => t > oneHourAgo).ToList();

        // Check if limit exceeded
        if (uploadTimes.Count >= _maxUploadsPerHour)
        {
            _logger.LogWarning("Rate limit exceeded for IP {IPAddress}", ipAddress);
            return false;
        }

        // Record this attempt
        uploadTimes.Add(DateTime.UtcNow);

        // Update cache
        var cacheOptions = new MemoryCacheEntryOptions()
            .SetAbsoluteExpiration(TimeSpan.FromHours(1));
        _cache.Set(cacheKey, uploadTimes, cacheOptions);

        _logger.LogDebug("Rate limit check passed for IP {IPAddress} ({Count}/{Max})",
            ipAddress, uploadTimes.Count, _maxUploadsPerHour);

        return true;
    }

    public int GetRemainingAttempts(string ipAddress)
    {
        var cacheKey = $"rate_limit_{ipAddress}";

        if (!_cache.TryGetValue(cacheKey, out List<DateTime>? uploadTimes))
        {
            return _maxUploadsPerHour;
        }

        var oneHourAgo = DateTime.UtcNow.AddHours(-1);
        var recentUploads = uploadTimes!.Count(t => t > oneHourAgo);

        return Math.Max(0, _maxUploadsPerHour - recentUploads);
    }
}
```

**Step 3: Verify project builds**

Run:
```bash
dotnet build
```

Expected: Build succeeded

**Step 4: Commit**

Run:
```bash
git add Services/
git commit -m "feat: implement RateLimitService for IP-based throttling

- Track upload attempts per IP in memory cache
- Sliding window of 1 hour
- Configurable max uploads per hour (default 10)
- Calculate remaining attempts for user feedback"
```

---

## Task 7: Configure Dependency Injection and Middleware

**Files:**
- Modify: `Program.cs`

**Step 1: Configure Program.cs with all services**

File: `Program.cs`

```csharp
using Microsoft.EntityFrameworkCore;
using Serilog;
using WTEFileUploader.Data;
using WTEFileUploader.Services;

var builder = WebApplication.CreateBuilder(args);

// Configure Serilog
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .CreateLogger();

builder.Host.UseSerilog();

// Add services to the container
builder.Services.AddRazorPages();

// Add session support
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(
        int.Parse(builder.Configuration["Session:IdleTimeoutMinutes"] ?? "20"));
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    options.Cookie.SameSite = SameSiteMode.Strict;
});

// Add memory cache for rate limiting
builder.Services.AddMemoryCache();

// Add DbContext
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Register application services
builder.Services.AddScoped<IS3Service, S3Service>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<IAdminAuthService, AdminAuthService>();
builder.Services.AddSingleton<IRateLimitService, RateLimitService>();

// Add CORS if needed
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseCors();

app.UseAuthorization();

app.UseSession();

app.MapRazorPages();

try
{
    Log.Information("Starting WTE File Upload Portal");
    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application failed to start");
}
finally
{
    Log.CloseAndFlush();
}
```

**Step 2: Verify project builds**

Run:
```bash
dotnet build
```

Expected: Build succeeded

**Step 3: Commit**

Run:
```bash
git add Program.cs
git commit -m "feat: configure dependency injection and middleware

- Add Serilog for structured logging
- Configure session management with secure cookies
- Register all application services (S3, Email, AdminAuth, RateLimit)
- Add DbContext with SQL Server connection
- Enable HSTS and HTTPS redirection"
```

---

## Task 8: Landing Page (Index) - Client Email Entry

**Files:**
- Modify: `Pages/Index.cshtml`
- Modify: `Pages/Index.cshtml.cs`
- Create: `wwwroot/css/site.css`

**Step 1: Create dark mode CSS**

File: `wwwroot/css/site.css`

```css
/* WTE File Upload Portal - Dark Mode Styles */

:root {
    --bg-dark: #1a1a1a;
    --bg-card: #2d2d2d;
    --text-primary: #f0f0f0;
    --text-secondary: #888;
    --primary-blue: #0066cc;
    --primary-blue-hover: #0052a3;
    --success-green: #28a745;
    --error-red: #dc3545;
    --warning-yellow: #ffc107;
    --border-gray: #4a4a4a;
}

* {
    margin: 0;
    padding: 0;
    box-sizing: border-box;
}

body {
    font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, 'Helvetica Neue', Arial, sans-serif;
    background-color: var(--bg-dark);
    color: var(--text-primary);
    line-height: 1.6;
    min-height: 100vh;
}

.container {
    max-width: 600px;
    margin: 0 auto;
    padding: 40px 20px;
}

.logo-container {
    text-align: center;
    margin-bottom: 40px;
}

.logo {
    max-width: 250px;
    height: auto;
}

.card {
    background-color: var(--bg-card);
    padding: 40px;
    border-radius: 8px;
    box-shadow: 0 4px 6px rgba(0, 0, 0, 0.3);
}

h1 {
    font-size: 28px;
    margin-bottom: 20px;
    color: var(--text-primary);
}

p {
    margin-bottom: 20px;
    color: var(--text-primary);
}

.form-group {
    margin-bottom: 20px;
}

label {
    display: block;
    margin-bottom: 8px;
    font-weight: 600;
    color: var(--text-primary);
}

input[type="email"],
input[type="text"],
textarea {
    width: 100%;
    padding: 12px 16px;
    background-color: var(--bg-dark);
    border: 1px solid var(--border-gray);
    border-radius: 4px;
    color: var(--text-primary);
    font-size: 16px;
    transition: border-color 0.3s;
}

input[type="email"]:focus,
input[type="text"]:focus,
textarea:focus {
    outline: none;
    border-color: var(--primary-blue);
}

.error-message {
    color: var(--error-red);
    font-size: 14px;
    margin-top: 8px;
}

.success-message {
    color: var(--success-green);
    font-size: 14px;
    margin-top: 8px;
}

.btn {
    padding: 14px 32px;
    font-size: 16px;
    font-weight: 600;
    border: none;
    border-radius: 4px;
    cursor: pointer;
    transition: background-color 0.3s, transform 0.1s;
    width: 100%;
}

.btn-primary {
    background-color: var(--primary-blue);
    color: white;
}

.btn-primary:hover {
    background-color: var(--primary-blue-hover);
}

.btn-primary:active {
    transform: scale(0.98);
}

.btn:disabled {
    opacity: 0.5;
    cursor: not-allowed;
}

.footer {
    text-align: center;
    margin-top: 40px;
    color: var(--text-secondary);
    font-size: 14px;
}

/* Upload page specific */
.file-drop-zone {
    border: 2px dashed var(--border-gray);
    border-radius: 8px;
    padding: 40px 20px;
    text-align: center;
    background-color: var(--bg-dark);
    cursor: pointer;
    transition: border-color 0.3s, background-color 0.3s;
}

.file-drop-zone:hover,
.file-drop-zone.drag-over {
    border-color: var(--primary-blue);
    background-color: rgba(0, 102, 204, 0.1);
}

.file-drop-zone input[type="file"] {
    display: none;
}

.progress-container {
    display: none;
    margin-top: 20px;
}

.progress-bar {
    width: 100%;
    height: 8px;
    background-color: var(--border-gray);
    border-radius: 4px;
    overflow: hidden;
}

.progress-fill {
    height: 100%;
    background-color: var(--primary-blue);
    width: 0%;
    transition: width 0.3s;
}

.progress-text {
    text-align: center;
    margin-top: 10px;
    font-size: 14px;
    color: var(--text-secondary);
}

/* Modal */
.modal {
    display: none;
    position: fixed;
    top: 0;
    left: 0;
    width: 100%;
    height: 100%;
    background-color: rgba(0, 0, 0, 0.8);
    z-index: 1000;
}

.modal-content {
    background-color: var(--bg-card);
    margin: 10% auto;
    padding: 40px;
    border-radius: 8px;
    max-width: 500px;
    text-align: center;
}

.modal-close {
    margin-top: 20px;
}

/* Responsive */
@media (max-width: 768px) {
    .container {
        padding: 20px 15px;
    }

    .card {
        padding: 30px 20px;
    }

    h1 {
        font-size: 24px;
    }
}
```

**Step 2: Create Index page model**

File: `Pages/Index.cshtml.cs`

```csharp
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using WTEFileUploader.Services;

namespace WTEFileUploader.Pages;

public class IndexModel : PageModel
{
    private readonly IRateLimitService _rateLimitService;
    private readonly ILogger<IndexModel> _logger;

    [BindProperty]
    [Required(ErrorMessage = "Email address is required")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address")]
    public string Email { get; set; } = string.Empty;

    public string? ErrorMessage { get; set; }

    public IndexModel(IRateLimitService rateLimitService, ILogger<IndexModel> logger)
    {
        _rateLimitService = rateLimitService;
        _logger = logger;
    }

    public void OnGet()
    {
        // Clear any existing session
        HttpContext.Session.Clear();
    }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        // Get client IP
        var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown";

        // Check rate limit
        if (!_rateLimitService.IsAllowed(ipAddress))
        {
            var remaining = _rateLimitService.GetRemainingAttempts(ipAddress);
            ErrorMessage = "Upload limit reached. Please try again later.";
            _logger.LogWarning("Rate limit exceeded for IP {IPAddress}", ipAddress);
            return Page();
        }

        // Store email in session
        HttpContext.Session.SetString("UserEmail", Email);
        HttpContext.Session.SetString("UserIP", ipAddress);

        _logger.LogInformation("Email validated for {Email} from IP {IPAddress}", Email, ipAddress);

        // Redirect to upload page
        return RedirectToPage("/Upload");
    }
}
```

**Step 3: Create Index page view**

File: `Pages/Index.cshtml`

```cshtml
@page
@model IndexModel
@{
    ViewData["Title"] = "File Upload - WTE Solutions";
}

<div class="container">
    <div class="logo-container">
        <img src="https://www.wte.net/app_themes/wte2022/assets/img/wte-text-logo_white@2x.png" alt="WTE Solutions" class="logo">
    </div>

    <div class="card">
        <h1>Secure File Upload</h1>
        <p>Welcome to the WTE Solutions file upload portal. Please enter your email address to begin.</p>

        <form method="post">
            <div class="form-group">
                <label for="Email">Email Address</label>
                <input type="email" id="Email" name="Email" asp-for="Email" placeholder="your.email@example.com" required>
                <span asp-validation-for="Email" class="error-message"></span>
                @if (!string.IsNullOrEmpty(Model.ErrorMessage))
                {
                    <div class="error-message">@Model.ErrorMessage</div>
                }
            </div>

            <button type="submit" class="btn btn-primary">Continue</button>
        </form>
    </div>

    <div class="footer">
        <p>&copy; 2025 WTE Solutions. All rights reserved.</p>
    </div>
</div>

@section Scripts {
    <partial name="_ValidationScriptsPartial" />
}
```

**Step 4: Verify project builds and test**

Run:
```bash
dotnet build
dotnet run
```

Expected: Application runs, navigate to https://localhost:5001, see landing page

**Step 5: Commit**

Run:
```bash
git add Pages/Index.* wwwroot/css/site.css
git commit -m "feat: create landing page for email entry

- Dark mode UI with WTE branding
- Email validation (client and server-side)
- Rate limiting check before allowing upload
- Session storage for email and IP
- Responsive design for mobile"
```

---

## Task 9: Upload Page with Direct S3 Upload

**Files:**
- Create: `Pages/Upload.cshtml`
- Create: `Pages/Upload.cshtml.cs`
- Create: `Pages/Api/GetPresignedUrl.cshtml.cs`
- Create: `Pages/Api/CompleteUpload.cshtml.cs`
- Create: `wwwroot/js/upload.js`

**Step 1: Create Upload page model**

File: `Pages/Upload.cshtml.cs`

```csharp
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WTEFileUploader.Pages;

public class UploadModel : PageModel
{
    public string UserEmail { get; set; } = string.Empty;
    public string MaskedEmail { get; set; } = string.Empty;
    public string[] AllowedExtensions { get; set; } = Array.Empty<string>();
    public long MaxFileSizeBytes { get; set; }

    private readonly IConfiguration _configuration;

    public UploadModel(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public IActionResult OnGet()
    {
        // Check if email exists in session
        var email = HttpContext.Session.GetString("UserEmail");
        if (string.IsNullOrEmpty(email))
        {
            return RedirectToPage("/Index");
        }

        UserEmail = email;
        MaskedEmail = MaskEmail(email);
        AllowedExtensions = _configuration.GetSection("Upload:AllowedExtensions").Get<string[]>()
            ?? new[] { ".pdf", ".docx", ".xlsx", ".jpg", ".jpeg", ".png", ".zip" };
        MaxFileSizeBytes = long.Parse(_configuration["Upload:MaxFileSizeBytes"] ?? "5368709120");

        return Page();
    }

    private string MaskEmail(string email)
    {
        var parts = email.Split('@');
        if (parts.Length != 2) return email;

        var username = parts[0];
        var domain = parts[1];

        if (username.Length <= 2)
        {
            return $"{username[0]}***@{domain}";
        }

        return $"{username.Substring(0, 3)}***@{domain}";
    }
}
```

**Step 2: Create API endpoint for pre-signed URL**

File: `Pages/Api/GetPresignedUrl.cshtml.cs`

```csharp
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WTEFileUploader.Services;

namespace WTEFileUploader.Pages.Api;

public class GetPresignedUrlModel : PageModel
{
    private readonly IS3Service _s3Service;
    private readonly ILogger<GetPresignedUrlModel> _logger;

    public GetPresignedUrlModel(IS3Service s3Service, ILogger<GetPresignedUrlModel> logger)
    {
        _s3Service = s3Service;
        _logger = logger;
    }

    public async Task<IActionResult> OnPostAsync([FromBody] PresignedUrlRequest request)
    {
        try
        {
            // Verify session
            var email = HttpContext.Session.GetString("UserEmail");
            if (string.IsNullOrEmpty(email))
            {
                return Unauthorized(new { error = "Session expired. Please start over." });
            }

            // Validate request
            if (string.IsNullOrEmpty(request.FileName) || string.IsNullOrEmpty(request.ContentType))
            {
                return BadRequest(new { error = "Invalid request" });
            }

            // Generate pre-signed URL
            var response = await _s3Service.GeneratePreSignedUploadUrlAsync(request.FileName, request.ContentType);

            return new JsonResult(new
            {
                presignedUrl = response.PresignedUrl,
                s3Path = response.S3Path,
                fileName = response.FileName
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to generate pre-signed URL for {FileName}", request.FileName);
            return StatusCode(500, new { error = "Failed to generate upload URL" });
        }
    }
}

public class PresignedUrlRequest
{
    public string FileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
}
```

**Step 3: Create API endpoint for upload completion**

File: `Pages/Api/CompleteUpload.cshtml.cs`

```csharp
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using WTEFileUploader.Data;
using WTEFileUploader.Data.Models;
using WTEFileUploader.Services;

namespace WTEFileUploader.Pages.Api;

public class CompleteUploadModel : PageModel
{
    private readonly ApplicationDbContext _context;
    private readonly IEmailService _emailService;
    private readonly ILogger<CompleteUploadModel> _logger;

    public CompleteUploadModel(
        ApplicationDbContext context,
        IEmailService emailService,
        ILogger<CompleteUploadModel> logger)
    {
        _context = context;
        _emailService = emailService;
        _logger = logger;
    }

    public async Task<IActionResult> OnPostAsync([FromBody] CompleteUploadRequest request)
    {
        try
        {
            // Verify session
            var email = HttpContext.Session.GetString("UserEmail");
            var ipAddress = HttpContext.Session.GetString("UserIP");

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(ipAddress))
            {
                return Unauthorized(new { error = "Session expired. Please start over." });
            }

            // Extract domain from email
            var domain = email.Split('@')[1];

            // Get or create client domain
            var clientDomain = await _context.ClientDomains
                .FirstOrDefaultAsync(d => d.DomainName == domain);

            if (clientDomain == null)
            {
                clientDomain = new ClientDomain
                {
                    DomainName = domain,
                    FirstSeenDate = DateTime.UtcNow,
                    TotalUploads = 0
                };
                _context.ClientDomains.Add(clientDomain);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Created new client domain: {Domain}", domain);
            }

            // Increment upload count
            clientDomain.TotalUploads++;

            // Create upload record
            var upload = new Upload
            {
                Email = email,
                FileName = request.FileName,
                OriginalFileName = request.OriginalFileName,
                FileSize = request.FileSize,
                Notes = request.Notes,
                S3Path = request.S3Path,
                IPAddress = ipAddress,
                DomainID = clientDomain.DomainID,
                UploadDate = DateTime.UtcNow
            };

            _context.Uploads.Add(upload);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Upload recorded: {UploadID} from {Email}", upload.UploadID, email);

            // Load ClientDomain for email
            upload.ClientDomain = clientDomain;

            // Send emails asynchronously (fire-and-forget)
            _ = Task.Run(async () =>
            {
                try
                {
                    await _emailService.SendUploadConfirmationAsync(email, request.OriginalFileName);
                    await _emailService.SendSalesNotificationAsync(upload);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to send emails for upload {UploadID}", upload.UploadID);
                }
            });

            return new JsonResult(new { success = true, uploadId = upload.UploadID });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to complete upload for {FileName}", request.FileName);
            return StatusCode(500, new { error = "Failed to complete upload" });
        }
    }
}

public class CompleteUploadRequest
{
    public string FileName { get; set; } = string.Empty;
    public string OriginalFileName { get; set; } = string.Empty;
    public long FileSize { get; set; }
    public string? Notes { get; set; }
    public string S3Path { get; set; } = string.Empty;
}
```

**Step 4: Create client-side upload JavaScript**

File: `wwwroot/js/upload.js`

```javascript
(function () {
    const fileInput = document.getElementById('fileInput');
    const dropZone = document.getElementById('dropZone');
    const uploadForm = document.getElementById('uploadForm');
    const progressContainer = document.getElementById('progressContainer');
    const progressFill = document.getElementById('progressFill');
    const progressText = document.getElementById('progressText');
    const uploadButton = document.getElementById('uploadButton');
    const errorMessage = document.getElementById('errorMessage');
    const successModal = document.getElementById('successModal');
    const emailToggle = document.getElementById('emailToggle');
    const maskedEmail = document.getElementById('maskedEmail');
    const fullEmail = document.getElementById('fullEmail');

    let selectedFile = null;
    const maxFileSize = parseInt(uploadForm.dataset.maxFileSize);
    const allowedExtensions = uploadForm.dataset.allowedExtensions.split(',');

    // Email visibility toggle
    emailToggle.addEventListener('click', function () {
        const isHidden = maskedEmail.style.display !== 'none';
        maskedEmail.style.display = isHidden ? 'none' : 'inline';
        fullEmail.style.display = isHidden ? 'inline' : 'none';
        emailToggle.textContent = isHidden ? '👁️' : '🔒';
    });

    // File input change
    fileInput.addEventListener('change', function (e) {
        handleFile(e.target.files[0]);
    });

    // Drag and drop
    dropZone.addEventListener('click', function () {
        fileInput.click();
    });

    dropZone.addEventListener('dragover', function (e) {
        e.preventDefault();
        dropZone.classList.add('drag-over');
    });

    dropZone.addEventListener('dragleave', function () {
        dropZone.classList.remove('drag-over');
    });

    dropZone.addEventListener('drop', function (e) {
        e.preventDefault();
        dropZone.classList.remove('drag-over');
        handleFile(e.dataTransfer.files[0]);
    });

    // Form submission
    uploadForm.addEventListener('submit', async function (e) {
        e.preventDefault();

        if (!selectedFile) {
            showError('Please select a file to upload');
            return;
        }

        await uploadFile();
    });

    function handleFile(file) {
        if (!file) return;

        // Validate file extension
        const extension = '.' + file.name.split('.').pop().toLowerCase();
        if (!allowedExtensions.includes(extension)) {
            showError(`File type not allowed. Allowed types: ${allowedExtensions.join(', ')}`);
            return;
        }

        // Validate file size
        if (file.size > maxFileSize) {
            showError('File exceeds 5GB maximum size');
            return;
        }

        selectedFile = file;
        document.getElementById('fileName').textContent = file.name;
        document.getElementById('fileSize').textContent = formatFileSize(file.size);
        document.getElementById('fileInfo').style.display = 'block';
        hideError();
    }

    async function uploadFile() {
        try {
            uploadButton.disabled = true;
            progressContainer.style.display = 'block';
            updateProgress(0, 'Preparing upload...');

            // Step 1: Get pre-signed URL
            const presignedResponse = await fetch('/Api/GetPresignedUrl', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json'
                },
                body: JSON.stringify({
                    fileName: selectedFile.name,
                    contentType: selectedFile.type || 'application/octet-stream'
                })
            });

            if (!presignedResponse.ok) {
                throw new Error('Failed to get upload URL');
            }

            const presignedData = await presignedResponse.json();
            updateProgress(10, 'Uploading to S3...');

            // Step 2: Upload to S3
            await uploadToS3(presignedData.presignedUrl, selectedFile);

            updateProgress(90, 'Finalizing upload...');

            // Step 3: Complete upload
            const notes = document.getElementById('notes').value;
            const completeResponse = await fetch('/Api/CompleteUpload', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json'
                },
                body: JSON.stringify({
                    fileName: presignedData.fileName,
                    originalFileName: selectedFile.name,
                    fileSize: selectedFile.size,
                    notes: notes,
                    s3Path: presignedData.s3Path
                })
            });

            if (!completeResponse.ok) {
                throw new Error('Failed to complete upload');
            }

            updateProgress(100, 'Upload complete!');
            showSuccessModal();
        } catch (error) {
            console.error('Upload error:', error);
            showError('Upload failed. Please try again or contact support.');
            uploadButton.disabled = false;
            progressContainer.style.display = 'none';
        }
    }

    function uploadToS3(presignedUrl, file) {
        return new Promise((resolve, reject) => {
            const xhr = new XMLHttpRequest();

            xhr.upload.addEventListener('progress', function (e) {
                if (e.lengthComputable) {
                    const percentComplete = Math.round((e.loaded / e.total) * 80) + 10; // 10-90%
                    updateProgress(percentComplete, `Uploading... ${percentComplete}%`);
                }
            });

            xhr.addEventListener('load', function () {
                if (xhr.status === 200) {
                    resolve();
                } else {
                    reject(new Error(`S3 upload failed with status ${xhr.status}`));
                }
            });

            xhr.addEventListener('error', function () {
                reject(new Error('Network error during upload'));
            });

            xhr.open('PUT', presignedUrl);
            xhr.setRequestHeader('Content-Type', file.type || 'application/octet-stream');
            xhr.send(file);
        });
    }

    function updateProgress(percent, text) {
        progressFill.style.width = percent + '%';
        progressText.textContent = text;
    }

    function showError(message) {
        errorMessage.textContent = message;
        errorMessage.style.display = 'block';
    }

    function hideError() {
        errorMessage.style.display = 'none';
    }

    function showSuccessModal() {
        successModal.style.display = 'block';
    }

    window.closeSuccessModal = function () {
        window.location.href = '/';
    };

    function formatFileSize(bytes) {
        const sizes = ['B', 'KB', 'MB', 'GB'];
        if (bytes === 0) return '0 B';
        const i = Math.floor(Math.log(bytes) / Math.log(1024));
        return Math.round(bytes / Math.pow(1024, i) * 100) / 100 + ' ' + sizes[i];
    }
})();
```

**Step 5: Create Upload page view**

File: `Pages/Upload.cshtml`

```cshtml
@page
@model UploadModel
@{
    ViewData["Title"] = "Upload File - WTE Solutions";
}

<div class="container">
    <div class="logo-container">
        <img src="https://www.wte.net/app_themes/wte2022/assets/img/wte-text-logo_white@2x.png" alt="WTE Solutions" class="logo">
    </div>

    <div class="card">
        <div style="margin-bottom: 20px; text-align: center;">
            <span id="maskedEmail">@Model.MaskedEmail</span>
            <span id="fullEmail" style="display: none;">@Model.UserEmail</span>
            <button type="button" id="emailToggle" style="background: none; border: none; cursor: pointer; font-size: 18px; margin-left: 10px;">👁️</button>
        </div>

        <h1>Upload Your File</h1>
        <p>Drag and drop your file below, or click to browse. Maximum file size: 5GB.</p>
        <p style="font-size: 14px; color: var(--text-secondary);">Allowed file types: @string.Join(", ", Model.AllowedExtensions)</p>

        <form id="uploadForm" data-max-file-size="@Model.MaxFileSizeBytes" data-allowed-extensions="@string.Join(",", Model.AllowedExtensions)">
            <div class="file-drop-zone" id="dropZone">
                <input type="file" id="fileInput" accept="@string.Join(",", Model.AllowedExtensions)">
                <p style="font-size: 18px; margin-bottom: 10px;">📁 Drop file here or click to browse</p>
                <p style="font-size: 14px; color: var(--text-secondary);">Supports files up to 5GB</p>
            </div>

            <div id="fileInfo" style="display: none; margin-top: 20px; padding: 15px; background-color: var(--bg-dark); border-radius: 4px;">
                <p><strong>Selected file:</strong> <span id="fileName"></span></p>
                <p><strong>Size:</strong> <span id="fileSize"></span></p>
            </div>

            <div class="form-group" style="margin-top: 20px;">
                <label for="notes">Notes about the file (optional)</label>
                <textarea id="notes" name="notes" rows="4" placeholder="Add any context or notes about this file..." maxlength="2000"></textarea>
            </div>

            <div id="errorMessage" class="error-message" style="display: none; margin-bottom: 20px;"></div>

            <div id="progressContainer" class="progress-container">
                <div class="progress-bar">
                    <div id="progressFill" class="progress-fill"></div>
                </div>
                <div id="progressText" class="progress-text">Uploading...</div>
            </div>

            <button type="submit" id="uploadButton" class="btn btn-primary" style="margin-top: 20px;">Upload File</button>
        </form>
    </div>

    <div class="footer">
        <p>&copy; 2025 WTE Solutions. All rights reserved.</p>
    </div>
</div>

<!-- Success Modal -->
<div id="successModal" class="modal">
    <div class="modal-content">
        <h2 style="color: var(--success-green); margin-bottom: 20px;">✓ Upload Successful</h2>
        <p>Thank you! Your file has been securely received.</p>
        <p style="font-size: 14px; color: var(--text-secondary); margin-top: 10px;">
            You will receive a confirmation email shortly.
        </p>
        <button onclick="closeSuccessModal()" class="btn btn-primary modal-close">Upload Another File</button>
    </div>
</div>

@section Scripts {
    <script src="~/js/upload.js"></script>
}
```

**Step 6: Add empty API page views**

File: `Pages/Api/GetPresignedUrl.cshtml`

```cshtml
@page
@model GetPresignedUrlModel
```

File: `Pages/Api/CompleteUpload.cshtml`

```cshtml
@page
@model CompleteUploadModel
```

**Step 7: Verify project builds**

Run:
```bash
dotnet build
```

Expected: Build succeeded

**Step 8: Commit**

Run:
```bash
git add Pages/Upload.* Pages/Api/ wwwroot/js/upload.js
git commit -m "feat: implement upload page with direct S3 upload

- Session-based email verification
- Drag-and-drop file input with validation
- Direct-to-S3 upload via pre-signed URLs
- Real-time progress tracking
- API endpoints for pre-signed URL and upload completion
- Auto-create client domains
- Send confirmation and sales notification emails
- Success modal with upload another option"
```

---

## Task 10: Admin Login Page

**Files:**
- Create: `Pages/Admin/Login.cshtml`
- Create: `Pages/Admin/Login.cshtml.cs`
- Create: `Pages/Admin/Logout.cshtml.cs`

**Step 1: Create Admin Login page model**

File: `Pages/Admin/Login.cshtml.cs`

```csharp
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using WTEFileUploader.Services;

namespace WTEFileUploader.Pages.Admin;

public class LoginModel : PageModel
{
    private readonly IAdminAuthService _adminAuthService;
    private readonly ILogger<LoginModel> _logger;

    [BindProperty]
    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Invalid email address")]
    public string Email { get; set; } = string.Empty;

    [BindProperty]
    public string? OTPCode { get; set; }

    public bool OTPSent { get; set; }
    public string? ErrorMessage { get; set; }

    public LoginModel(IAdminAuthService adminAuthService, ILogger<LoginModel> logger)
    {
        _adminAuthService = adminAuthService;
        _logger = logger;
    }

    public void OnGet()
    {
        // Clear any existing admin session
        HttpContext.Session.Remove("AdminEmail");
    }

    public async Task<IActionResult> OnPostSendOTPAsync()
    {
        if (string.IsNullOrEmpty(Email) || !new EmailAddressAttribute().IsValid(Email))
        {
            ErrorMessage = "Please enter a valid email address";
            return Page();
        }

        var sent = await _adminAuthService.SendOTPAsync(Email);

        if (!sent)
        {
            ErrorMessage = "This email is not authorized for admin access";
            _logger.LogWarning("Unauthorized admin login attempt: {Email}", Email);
            return Page();
        }

        OTPSent = true;
        HttpContext.Session.SetString("AdminEmailPending", Email);

        _logger.LogInformation("OTP sent to admin email: {Email}", Email);

        return Page();
    }

    public async Task<IActionResult> OnPostVerifyOTPAsync()
    {
        var pendingEmail = HttpContext.Session.GetString("AdminEmailPending");

        if (string.IsNullOrEmpty(pendingEmail))
        {
            ErrorMessage = "Session expired. Please request a new code.";
            return Page();
        }

        if (string.IsNullOrEmpty(OTPCode))
        {
            ErrorMessage = "Please enter the code from your email";
            OTPSent = true;
            Email = pendingEmail;
            return Page();
        }

        var isValid = await _adminAuthService.ValidateOTPAsync(pendingEmail, OTPCode);

        if (!isValid)
        {
            ErrorMessage = "Invalid or expired code. Please try again.";
            OTPSent = true;
            Email = pendingEmail;
            _logger.LogWarning("Invalid OTP attempt for admin: {Email}", pendingEmail);
            return Page();
        }

        // Set admin session
        HttpContext.Session.SetString("AdminEmail", pendingEmail);
        HttpContext.Session.Remove("AdminEmailPending");

        _logger.LogInformation("Admin logged in successfully: {Email}", pendingEmail);

        return RedirectToPage("/Admin/Dashboard");
    }
}
```

**Step 2: Create Admin Login page view**

File: `Pages/Admin/Login.cshtml`

```cshtml
@page
@model LoginModel
@{
    ViewData["Title"] = "Admin Login - WTE Solutions";
}

<div class="container">
    <div class="logo-container">
        <img src="https://www.wte.net/app_themes/wte2022/assets/img/wte-text-logo_white@2x.png" alt="WTE Solutions" class="logo">
    </div>

    <div class="card">
        <h1>Admin Portal Login</h1>

        @if (!Model.OTPSent)
        {
            <p>Enter your admin email address to receive a one-time login code.</p>

            <form method="post" asp-page-handler="SendOTP">
                <div class="form-group">
                    <label for="Email">Email Address</label>
                    <input type="email" id="Email" name="Email" asp-for="Email" placeholder="admin@wte.net" required>
                    <span asp-validation-for="Email" class="error-message"></span>
                </div>

                @if (!string.IsNullOrEmpty(Model.ErrorMessage))
                {
                    <div class="error-message" style="margin-bottom: 20px;">@Model.ErrorMessage</div>
                }

                <button type="submit" class="btn btn-primary">Send Login Code</button>
            </form>
        }
        else
        {
            <p>A login code has been sent to <strong>@Model.Email</strong></p>
            <p style="font-size: 14px; color: var(--text-secondary);">The code will expire in 15 minutes.</p>

            <form method="post" asp-page-handler="VerifyOTP">
                <input type="hidden" asp-for="Email" />

                <div class="form-group">
                    <label for="OTPCode">Enter Login Code</label>
                    <input type="text" id="OTPCode" name="OTPCode" asp-for="OTPCode"
                           placeholder="XXXX-XXXX-XXXX"
                           maxlength="14"
                           style="font-size: 20px; letter-spacing: 2px; text-align: center;"
                           required>
                    <span asp-validation-for="OTPCode" class="error-message"></span>
                </div>

                @if (!string.IsNullOrEmpty(Model.ErrorMessage))
                {
                    <div class="error-message" style="margin-bottom: 20px;">@Model.ErrorMessage</div>
                }

                <button type="submit" class="btn btn-primary">Verify Code</button>
            </form>

            <div style="margin-top: 20px; text-align: center;">
                <a href="/Admin/Login" style="color: var(--primary-blue); text-decoration: none;">Request a new code</a>
            </div>
        }
    </div>

    <div class="footer">
        <p>&copy; 2025 WTE Solutions. All rights reserved.</p>
    </div>
</div>

@section Scripts {
    <partial name="_ValidationScriptsPartial" />

    <script>
        // Auto-format OTP input
        const otpInput = document.getElementById('OTPCode');
        if (otpInput) {
            otpInput.addEventListener('input', function(e) {
                let value = e.target.value.replace(/[^A-Z0-9]/gi, '').toUpperCase();
                if (value.length > 12) value = value.substring(0, 12);

                // Format as XXXX-XXXX-XXXX
                if (value.length > 8) {
                    e.target.value = value.substring(0, 4) + '-' + value.substring(4, 8) + '-' + value.substring(8);
                } else if (value.length > 4) {
                    e.target.value = value.substring(0, 4) + '-' + value.substring(4);
                } else {
                    e.target.value = value;
                }
            });
        }
    </script>
}
```

**Step 3: Create Logout page**

File: `Pages/Admin/Logout.cshtml.cs`

```csharp
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WTEFileUploader.Pages.Admin;

public class LogoutModel : PageModel
{
    public IActionResult OnGet()
    {
        HttpContext.Session.Clear();
        return RedirectToPage("/Admin/Login");
    }
}
```

File: `Pages/Admin/Logout.cshtml`

```cshtml
@page
@model LogoutModel
```

**Step 4: Verify project builds**

Run:
```bash
dotnet build
```

Expected: Build succeeded

**Step 5: Commit**

Run:
```bash
git add Pages/Admin/Login.* Pages/Admin/Logout.*
git commit -m "feat: implement admin login with OTP authentication

- Two-step login: email then OTP code
- 12-character alphanumeric code (XXXX-XXXX-XXXX)
- Auto-format OTP input with hyphens
- Session-based admin authentication
- 15-minute code expiration
- Logout functionality"
```

---

## Task 11: Admin Dashboard

**Files:**
- Create: `Pages/Admin/Dashboard.cshtml`
- Create: `Pages/Admin/Dashboard.cshtml.cs`
- Create: `Pages/Admin/Api/DownloadFile.cshtml.cs`

**Step 1: Create Dashboard page model**

File: `Pages/Admin/Dashboard.cshtml.cs`

```csharp
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using WTEFileUploader.Data;
using WTEFileUploader.Data.Models;

namespace WTEFileUploader.Pages.Admin;

public class DashboardModel : PageModel
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<DashboardModel> _logger;

    public string AdminEmail { get; set; } = string.Empty;
    public List<Upload> Uploads { get; set; } = new();
    public List<string> Domains { get; set; } = new();

    [BindProperty(SupportsGet = true)]
    public string? SearchQuery { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? FilterDomain { get; set; }

    [BindProperty(SupportsGet = true)]
    public int PageNumber { get; set; } = 1;

    public int TotalPages { get; set; }
    public int PageSize { get; set; } = 50;

    public DashboardModel(ApplicationDbContext context, ILogger<DashboardModel> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<IActionResult> OnGetAsync()
    {
        // Check admin session
        var adminEmail = HttpContext.Session.GetString("AdminEmail");
        if (string.IsNullOrEmpty(adminEmail))
        {
            return RedirectToPage("/Admin/Login");
        }

        AdminEmail = adminEmail;

        // Get all domains for filter dropdown
        Domains = await _context.ClientDomains
            .OrderBy(d => d.DomainName)
            .Select(d => d.DomainName)
            .ToListAsync();

        // Build query
        var query = _context.Uploads
            .Include(u => u.ClientDomain)
            .AsQueryable();

        // Apply search filter
        if (!string.IsNullOrEmpty(SearchQuery))
        {
            query = query.Where(u =>
                u.Email.Contains(SearchQuery) ||
                u.OriginalFileName.Contains(SearchQuery) ||
                u.FileName.Contains(SearchQuery));
        }

        // Apply domain filter
        if (!string.IsNullOrEmpty(FilterDomain))
        {
            query = query.Where(u => u.ClientDomain != null && u.ClientDomain.DomainName == FilterDomain);
        }

        // Get total count for pagination
        var totalCount = await query.CountAsync();
        TotalPages = (int)Math.Ceiling(totalCount / (double)PageSize);

        // Get paginated results
        Uploads = await query
            .OrderByDescending(u => u.UploadDate)
            .Skip((PageNumber - 1) * PageSize)
            .Take(PageSize)
            .ToListAsync();

        _logger.LogInformation("Admin {Email} viewing dashboard page {Page}", adminEmail, PageNumber);

        return Page();
    }

    public string FormatFileSize(long bytes)
    {
        string[] sizes = { "B", "KB", "MB", "GB", "TB" };
        double len = bytes;
        int order = 0;
        while (len >= 1024 && order < sizes.Length - 1)
        {
            order++;
            len = len / 1024;
        }
        return $"{len:0.##} {sizes[order]}";
    }

    public string MaskEmail(string email)
    {
        var parts = email.Split('@');
        if (parts.Length != 2) return email;

        var username = parts[0];
        var domain = parts[1];

        if (username.Length <= 2)
        {
            return $"{username[0]}***@{domain}";
        }

        return $"{username[0]}***@{domain}";
    }
}
```

**Step 2: Create Download API endpoint**

File: `Pages/Admin/Api/DownloadFile.cshtml.cs`

```csharp
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using WTEFileUploader.Data;
using WTEFileUploader.Services;

namespace WTEFileUploader.Pages.Admin.Api;

public class DownloadFileModel : PageModel
{
    private readonly ApplicationDbContext _context;
    private readonly IS3Service _s3Service;
    private readonly ILogger<DownloadFileModel> _logger;

    public DownloadFileModel(
        ApplicationDbContext context,
        IS3Service s3Service,
        ILogger<DownloadFileModel> logger)
    {
        _context = context;
        _s3Service = s3Service;
        _logger = logger;
    }

    public async Task<IActionResult> OnGetAsync(Guid uploadId)
    {
        // Check admin session
        var adminEmail = HttpContext.Session.GetString("AdminEmail");
        if (string.IsNullOrEmpty(adminEmail))
        {
            return Unauthorized();
        }

        // Get upload record
        var upload = await _context.Uploads.FindAsync(uploadId);
        if (upload == null)
        {
            return NotFound();
        }

        // Generate pre-signed download URL
        var downloadUrl = _s3Service.GeneratePreSignedDownloadUrl(upload.S3Path);

        _logger.LogInformation("Admin {AdminEmail} downloading file {UploadID}", adminEmail, uploadId);

        // Redirect to S3 download URL
        return Redirect(downloadUrl);
    }
}
```

File: `Pages/Admin/Api/DownloadFile.cshtml`

```cshtml
@page
@model DownloadFileModel
```

**Step 3: Create Dashboard page view**

File: `Pages/Admin/Dashboard.cshtml`

```cshtml
@page
@model DashboardModel
@{
    ViewData["Title"] = "Admin Dashboard - WTE Solutions";
}

<style>
    .dashboard-header {
        display: flex;
        justify-content: space-between;
        align-items: center;
        margin-bottom: 30px;
        padding-bottom: 20px;
        border-bottom: 1px solid var(--border-gray);
    }

    .filters {
        display: grid;
        grid-template-columns: 1fr 1fr;
        gap: 20px;
        margin-bottom: 30px;
    }

    .table-container {
        overflow-x: auto;
    }

    table {
        width: 100%;
        border-collapse: collapse;
    }

    th {
        background-color: var(--bg-dark);
        padding: 12px;
        text-align: left;
        font-weight: 600;
        border-bottom: 2px solid var(--border-gray);
    }

    td {
        padding: 12px;
        border-bottom: 1px solid var(--border-gray);
    }

    tr:hover {
        background-color: var(--bg-dark);
    }

    .pagination {
        display: flex;
        justify-content: center;
        align-items: center;
        gap: 10px;
        margin-top: 30px;
    }

    .pagination a, .pagination span {
        padding: 8px 12px;
        background-color: var(--bg-dark);
        border-radius: 4px;
        text-decoration: none;
        color: var(--text-primary);
    }

    .pagination a:hover {
        background-color: var(--primary-blue);
    }

    .pagination .current {
        background-color: var(--primary-blue);
        font-weight: 600;
    }

    .btn-small {
        padding: 6px 12px;
        font-size: 14px;
        background-color: var(--primary-blue);
        color: white;
        border: none;
        border-radius: 4px;
        cursor: pointer;
        text-decoration: none;
        display: inline-block;
    }

    .btn-small:hover {
        background-color: var(--primary-blue-hover);
    }

    .notes-preview {
        max-width: 200px;
        overflow: hidden;
        text-overflow: ellipsis;
        white-space: nowrap;
    }

    @media (max-width: 768px) {
        .filters {
            grid-template-columns: 1fr;
        }

        table {
            font-size: 14px;
        }

        th, td {
            padding: 8px;
        }
    }
</style>

<div class="container" style="max-width: 1200px;">
    <div class="logo-container">
        <img src="https://www.wte.net/app_themes/wte2022/assets/img/wte-text-logo_white@2x.png" alt="WTE Solutions" class="logo" style="max-width: 200px;">
    </div>

    <div class="dashboard-header">
        <h1>Admin Dashboard</h1>
        <div>
            <span style="margin-right: 20px;">@Model.AdminEmail</span>
            <a href="/Admin/Logout" class="btn-small">Logout</a>
        </div>
    </div>

    <div class="card">
        <h2 style="margin-bottom: 20px;">File Uploads</h2>

        <form method="get" class="filters">
            <div class="form-group">
                <label for="SearchQuery">Search</label>
                <input type="text" id="SearchQuery" name="SearchQuery" asp-for="SearchQuery" placeholder="Search by email or filename...">
            </div>

            <div class="form-group">
                <label for="FilterDomain">Filter by Domain</label>
                <select id="FilterDomain" name="FilterDomain" asp-for="FilterDomain">
                    <option value="">All Domains</option>
                    @foreach (var domain in Model.Domains)
                    {
                        <option value="@domain" selected="@(Model.FilterDomain == domain)">@domain</option>
                    }
                </select>
            </div>

            <div style="grid-column: 1 / -1; display: flex; gap: 10px;">
                <button type="submit" class="btn btn-primary">Apply Filters</button>
                <a href="/Admin/Dashboard" class="btn" style="background-color: var(--bg-dark);">Clear</a>
            </div>
        </form>

        <div class="table-container">
            <table>
                <thead>
                    <tr>
                        <th>Upload Date</th>
                        <th>Uploader</th>
                        <th>Filename</th>
                        <th>Size</th>
                        <th>Domain</th>
                        <th>Notes</th>
                        <th>Actions</th>
                    </tr>
                </thead>
                <tbody>
                    @if (!Model.Uploads.Any())
                    {
                        <tr>
                            <td colspan="7" style="text-align: center; padding: 40px; color: var(--text-secondary);">
                                No uploads found
                            </td>
                        </tr>
                    }
                    @foreach (var upload in Model.Uploads)
                    {
                        <tr>
                            <td>@upload.UploadDate.ToString("MMM dd, yyyy h:mm tt")</td>
                            <td>@Model.MaskEmail(upload.Email)</td>
                            <td title="@upload.FileName">@upload.OriginalFileName</td>
                            <td>@Model.FormatFileSize(upload.FileSize)</td>
                            <td>@upload.ClientDomain?.DomainName</td>
                            <td>
                                @if (!string.IsNullOrEmpty(upload.Notes))
                                {
                                    <span class="notes-preview" title="@upload.Notes">@upload.Notes</span>
                                }
                                else
                                {
                                    <span style="color: var(--text-secondary);">-</span>
                                }
                            </td>
                            <td>
                                <a href="/Admin/Api/DownloadFile?uploadId=@upload.UploadID" class="btn-small">Download</a>
                            </td>
                        </tr>
                    }
                </tbody>
            </table>
        </div>

        @if (Model.TotalPages > 1)
        {
            <div class="pagination">
                @if (Model.PageNumber > 1)
                {
                    <a href="?PageNumber=@(Model.PageNumber - 1)&SearchQuery=@Model.SearchQuery&FilterDomain=@Model.FilterDomain">← Previous</a>
                }

                <span class="current">Page @Model.PageNumber of @Model.TotalPages</span>

                @if (Model.PageNumber < Model.TotalPages)
                {
                    <a href="?PageNumber=@(Model.PageNumber + 1)&SearchQuery=@Model.SearchQuery&FilterDomain=@Model.FilterDomain">Next →</a>
                }
            </div>
        }
    </div>
</div>

@section Scripts {
    <script>
        // Auto-format select on load
        const filterDomain = document.getElementById('FilterDomain');
        if (filterDomain && '@Model.FilterDomain' !== '') {
            filterDomain.value = '@Model.FilterDomain';
        }
    </script>
}
```

**Step 4: Verify project builds**

Run:
```bash
dotnet build
```

Expected: Build succeeded

**Step 5: Commit**

Run:
```bash
git add Pages/Admin/Dashboard.* Pages/Admin/Api/DownloadFile.*
git commit -m "feat: implement admin dashboard with file management

- View all uploads with pagination (50 per page)
- Search by email or filename
- Filter by client domain
- Masked email display for privacy
- Download files via pre-signed S3 URLs
- Responsive table design
- Session-based admin authentication check"
```

---

## Task 12: Database Setup and Testing

**Files:**
- None (run SQL script manually)

**Step 1: Run database schema script**

Run on SQL Server:
```bash
# Connect to SQL Server and run the schema.sql script
# Server: 10.100.1.87
# Database: WTEFileMgr
# User: WteFileApp
```

Or use command line:
```bash
sqlcmd -S 10.100.1.87 -U WteFileApp -P "0neStrongP@ssw0rd###" -d WTEFileMgr -i Database/schema.sql
```

Expected: Tables created successfully, first admin inserted

**Step 2: Verify database connection**

Run:
```bash
dotnet run
```

Navigate to the app and test database connectivity

Expected: Application starts without database errors

**Step 3: Test full upload flow**

Manual testing:
1. Navigate to landing page
2. Enter email address
3. Upload a small test file
4. Verify file appears in S3
5. Verify database record created
6. Check email inbox for confirmation (if SMTP configured)

**Step 4: Test admin flow**

Manual testing:
1. Navigate to /Admin/Login
2. Enter admin@wte.net
3. Check email for OTP code
4. Enter code and verify dashboard access
5. Verify file appears in dashboard
6. Test download functionality

**Step 5: Commit test results (if any code changes needed)**

Run:
```bash
git add .
git commit -m "test: verify database setup and end-to-end flows

- Confirmed SQL schema creation
- Tested client upload flow
- Tested admin authentication and dashboard
- Verified S3 integration and email sending"
```

---

## Task 13: Error Handling and Production Hardening

**Files:**
- Create: `Pages/Error.cshtml`
- Create: `Pages/Error.cshtml.cs`
- Modify: `Program.cs`

**Step 1: Create error page**

File: `Pages/Error.cshtml.cs`

```csharp
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Diagnostics;

namespace WTEFileUploader.Pages;

[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
[IgnoreAntiforgeryToken]
public class ErrorModel : PageModel
{
    public string? RequestId { get; set; }
    public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);

    private readonly ILogger<ErrorModel> _logger;

    public ErrorModel(ILogger<ErrorModel> logger)
    {
        _logger = logger;
    }

    public void OnGet()
    {
        RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier;
    }
}
```

File: `Pages/Error.cshtml`

```cshtml
@page
@model ErrorModel
@{
    ViewData["Title"] = "Error";
}

<div class="container">
    <div class="logo-container">
        <img src="https://www.wte.net/app_themes/wte2022/assets/img/wte-text-logo_white@2x.png" alt="WTE Solutions" class="logo">
    </div>

    <div class="card" style="text-align: center;">
        <h1 style="color: var(--error-red); margin-bottom: 20px;">Oops! Something went wrong</h1>
        <p>We're sorry, but something unexpected happened. Please try again.</p>

        @if (Model.ShowRequestId)
        {
            <p style="font-size: 14px; color: var(--text-secondary); margin-top: 20px;">
                Error ID: @Model.RequestId
            </p>
        }

        <div style="margin-top: 30px;">
            <a href="/" class="btn btn-primary">Return Home</a>
        </div>
    </div>

    <div class="footer">
        <p>If this problem persists, please contact support@wte.net</p>
        <p>&copy; 2025 WTE Solutions. All rights reserved.</p>
    </div>
</div>
```

**Step 2: Add global exception handling to Program.cs**

Modify: `Program.cs` (add after existing middleware)

```csharp
// Add before app.Run():

// Global exception handler
app.Use(async (context, next) =>
{
    try
    {
        await next();
    }
    catch (Exception ex)
    {
        var logger = context.RequestServices.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Unhandled exception occurred");

        if (!context.Response.HasStarted)
        {
            context.Response.Redirect("/Error");
        }
    }
});
```

**Step 3: Add security headers**

Modify: `Program.cs` (add after existing middleware)

```csharp
// Add after app.UseHttpsRedirection():

// Security headers
app.Use(async (context, next) =>
{
    context.Response.Headers.Add("X-Content-Type-Options", "nosniff");
    context.Response.Headers.Add("X-Frame-Options", "DENY");
    context.Response.Headers.Add("X-XSS-Protection", "1; mode=block");
    context.Response.Headers.Add("Referrer-Policy", "strict-origin-when-cross-origin");

    await next();
});
```

**Step 4: Verify project builds**

Run:
```bash
dotnet build
```

Expected: Build succeeded

**Step 5: Commit**

Run:
```bash
git add Pages/Error.* Program.cs
git commit -m "feat: add error handling and security hardening

- Global exception handler with user-friendly error page
- Security headers (X-Content-Type-Options, X-Frame-Options, etc.)
- Centralized error logging
- Production-ready error handling"
```

---

## Task 14: Background Token Cleanup Service

**Files:**
- Create: `Services/TokenCleanupService.cs`
- Modify: `Program.cs`

**Step 1: Create background cleanup service**

File: `Services/TokenCleanupService.cs`

```csharp
using WTEFileUploader.Data;

namespace WTEFileUploader.Services;

public class TokenCleanupService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<TokenCleanupService> _logger;

    public TokenCleanupService(IServiceProvider serviceProvider, ILogger<TokenCleanupService> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Token Cleanup Service started");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await CleanupExpiredTokensAsync();

                // Run every hour
                await Task.Delay(TimeSpan.FromHours(1), stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in Token Cleanup Service");

                // Wait before retrying
                await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);
            }
        }

        _logger.LogInformation("Token Cleanup Service stopped");
    }

    private async Task CleanupExpiredTokensAsync()
    {
        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        // Delete tokens older than 1 hour
        var cutoff = DateTime.UtcNow.AddHours(-1);
        var expiredTokens = context.AdminLoginTokens
            .Where(t => t.ExpiresAt < cutoff)
            .ToList();

        if (expiredTokens.Any())
        {
            context.AdminLoginTokens.RemoveRange(expiredTokens);
            await context.SaveChangesAsync();

            _logger.LogInformation("Cleaned up {Count} expired admin login tokens", expiredTokens.Count);
        }
    }
}
```

**Step 2: Register background service in Program.cs**

Modify: `Program.cs` (add after service registrations)

```csharp
// Add after other service registrations:
builder.Services.AddHostedService<TokenCleanupService>();
```

**Step 3: Verify project builds**

Run:
```bash
dotnet build
```

Expected: Build succeeded

**Step 4: Commit**

Run:
```bash
git add Services/TokenCleanupService.cs Program.cs
git commit -m "feat: add background service for token cleanup

- Delete expired admin login tokens hourly
- Keeps database clean and performant
- Automatic cleanup of tokens older than 1 hour
- Resilient to errors with retry logic"
```

---

## Task 15: Documentation and Deployment Prep

**Files:**
- Create: `README.md`
- Create: `.gitignore`
- Create: `DEPLOYMENT.md`

**Step 1: Create comprehensive README**

File: `README.md`

```markdown
# WTE File Upload Portal

Professional dark-mode web portal for WTE Solutions clients to securely upload large files (up to 5GB) to Amazon S3, with admin dashboard for file management.

## Features

- **Client Upload Flow:**
  - Simple email-based entry (no authentication required)
  - Drag-and-drop file upload supporting files up to 5GB
  - Direct-to-S3 uploads with pre-signed URLs
  - Real-time progress tracking
  - Automated email confirmations

- **Admin Portal:**
  - Secure OTP-based authentication (12-character code)
  - View all uploaded files with search and filtering
  - Download files via pre-signed S3 URLs
  - Pagination and domain-based organization

- **Security:**
  - IP-based rate limiting (10 uploads/hour)
  - Session-based authentication
  - Secure cookies (HttpOnly, Secure, SameSite)
  - SQL injection prevention via EF Core
  - XSS protection with auto-encoding
  - Security headers (X-Frame-Options, etc.)

## Technology Stack

- ASP.NET Core 8.0 Razor Pages
- Entity Framework Core with SQL Server
- AWS S3 SDK for .NET
- SocketLabs SMTP for email
- Serilog for structured logging

## Prerequisites

- .NET 8.0 SDK
- SQL Server 2019+ (or Azure SQL Database)
- AWS S3 bucket with credentials
- SocketLabs account for email

## Setup

### 1. Clone Repository

\`\`\`bash
git clone <repository-url>
cd WTEFileUploader
\`\`\`

### 2. Configure Database

Run the schema script on SQL Server:

\`\`\`bash
sqlcmd -S 10.100.1.87 -U WteFileApp -P "0neStrongP@ssw0rd###" -d WTEFileMgr -i Database/schema.sql
\`\`\`

Or manually execute `Database/schema.sql` in SQL Server Management Studio.

### 3. Configure Settings

Update `appsettings.json` with your credentials:

- **Database:** Connection string for SQL Server
- **AWS:** S3 bucket name, access key, secret key, region
- **Email:** SocketLabs SMTP credentials
- **RateLimit:** Max uploads per hour (default: 10)

### 4. Run Application

\`\`\`bash
cd WTEFileUploader
dotnet restore
dotnet build
dotnet run
\`\`\`

Navigate to `https://localhost:5001`

### 5. First Admin Login

The first admin user (`admin@wte.net`) is created automatically by the schema script. To add more admins:

\`\`\`sql
INSERT INTO Admins (Email) VALUES ('neweadmin@wte.net');
\`\`\`

## Project Structure

\`\`\`
WTEFileUploader/
├── Data/                       # EF Core models and DbContext
├── Database/                   # SQL schema scripts
├── EmailTemplates/             # HTML email templates
├── Pages/                      # Razor Pages
│   ├── Admin/                  # Admin portal pages
│   └── Api/                    # API endpoints
├── Services/                   # Business logic services
├── wwwroot/                    # Static files (CSS, JS)
└── appsettings.json            # Configuration
\`\`\`

## Deployment

See [DEPLOYMENT.md](DEPLOYMENT.md) for detailed deployment instructions.

## License

© 2025 WTE Solutions. All rights reserved.
```

**Step 2: Create .gitignore**

File: `.gitignore`

```
## Ignore Visual Studio temporary files, build results, and
## files generated by popular Visual Studio add-ons.

# User-specific files
*.rsuser
*.suo
*.user
*.userosscache
*.sln.docstates

# Build results
[Dd]ebug/
[Dd]ebugPublic/
[Rr]elease/
[Rr]eleases/
x64/
x86/
[Aa][Rr][Mm]/
[Aa][Rr][Mm]64/
bld/
[Bb]in/
[Oo]bj/
[Ll]og/
[Ll]ogs/

# Visual Studio cache/options directory
.vs/

# Visual Studio Code
.vscode/

# Rider
.idea/

# Logs
logs/
*.log

# Environment files
.env
.env.local
.env.production

# OS files
.DS_Store
Thumbs.db

# NuGet
*.nupkg
*.snupkg
.nuget/

# Publish profiles
PublishProfiles/
```

**Step 3: Create deployment guide**

File: `DEPLOYMENT.md`

```markdown
# WTE File Upload Portal - Deployment Guide

## Pre-Deployment Checklist

- [ ] SQL Server database created and schema.sql executed
- [ ] S3 bucket created with appropriate permissions
- [ ] SocketLabs SMTP credentials obtained
- [ ] SSL certificate ready (for production HTTPS)
- [ ] First admin user inserted into database

## Deployment Options

### Option 1: IIS (Windows Server)

**Step 1: Publish Application**

\`\`\`bash
dotnet publish -c Release -o ./publish
\`\`\`

**Step 2: Configure IIS**

1. Install ASP.NET Core Hosting Bundle
2. Create new website in IIS Manager
3. Set physical path to `./publish` folder
4. Configure application pool (No Managed Code)
5. Bind to port 443 with SSL certificate

**Step 3: Configure appsettings.json**

Copy production settings to `./publish/appsettings.json`

**Step 4: Start Application**

Start website in IIS Manager

### Option 2: Azure App Service

**Step 1: Create Azure Resources**

\`\`\`bash
az group create --name wte-fileuploader-rg --location eastus
az appservice plan create --name wte-plan --resource-group wte-fileuploader-rg --sku B1
az webapp create --name wte-fileuploader --resource-group wte-fileuploader-rg --plan wte-plan
\`\`\`

**Step 2: Configure Application Settings**

Set environment variables in Azure Portal:
- ConnectionStrings__DefaultConnection
- AWS__AccessKey
- AWS__SecretKey
- Email__SmtpPassword

**Step 3: Deploy Application**

\`\`\`bash
dotnet publish -c Release
cd bin/Release/net8.0/publish
az webapp deployment source config-zip --resource-group wte-fileuploader-rg --name wte-fileuploader --src ./publish.zip
\`\`\`

### Option 3: Docker

**Step 1: Create Dockerfile**

See `Dockerfile` in repository root

**Step 2: Build Image**

\`\`\`bash
docker build -t wte-fileuploader .
\`\`\`

**Step 3: Run Container**

\`\`\`bash
docker run -d -p 80:80 -p 443:443 --env-file .env wte-fileuploader
\`\`\`

## Post-Deployment

### 1. Verify Database Connection

Check logs for database connection success

### 2. Test Upload Flow

1. Navigate to landing page
2. Upload test file
3. Verify file in S3
4. Check email delivery

### 3. Test Admin Portal

1. Navigate to /Admin/Login
2. Request OTP code
3. Verify dashboard access
4. Test file download

### 4. Configure Monitoring

- Set up log aggregation (e.g., Azure Monitor, Seq)
- Configure alerts for errors
- Monitor S3 upload success rates

## Troubleshooting

**Database Connection Errors:**
- Verify firewall allows connection to SQL Server
- Check connection string credentials

**S3 Upload Failures:**
- Verify AWS credentials and bucket permissions
- Check bucket region matches configuration

**Email Not Sending:**
- Verify SocketLabs credentials
- Check SMTP port 587 is not blocked by firewall

## Security Hardening

- [ ] Rotate AWS credentials after initial deployment
- [ ] Store secrets in Azure Key Vault or AWS Secrets Manager
- [ ] Enable SQL Server encryption (TLS)
- [ ] Configure Web Application Firewall (WAF)
- [ ] Set up DDoS protection
- [ ] Regular security updates for dependencies

## Maintenance

**Weekly:**
- Review application logs for errors
- Monitor database size

**Monthly:**
- Update NuGet packages
- Review S3 costs and storage usage
- Audit admin user list

**Quarterly:**
- Security vulnerability assessment
- Performance optimization review
```

**Step 4: Verify files created**

Run:
```bash
ls -la
```

Expected: README.md, .gitignore, DEPLOYMENT.md present

**Step 5: Commit**

Run:
```bash
git add README.md .gitignore DEPLOYMENT.md
git commit -m "docs: add comprehensive documentation and deployment guide

- README with setup instructions and project overview
- .gitignore for build artifacts and sensitive files
- DEPLOYMENT.md with IIS, Azure, and Docker deployment options
- Troubleshooting guide and security checklist"
```

---

## Final Step: Complete Implementation

**Verification Checklist:**

- [ ] All services implemented and tested
- [ ] Database schema created
- [ ] Client upload flow working end-to-end
- [ ] Admin authentication and dashboard functional
- [ ] S3 uploads successful
- [ ] Emails sending via SocketLabs
- [ ] Rate limiting tested
- [ ] Error handling verified
- [ ] Documentation complete
- [ ] Code committed to repository

**Final Commit:**

Run:
```bash
git log --oneline
git status
```

Expected: Clean working directory, all commits present

---

## Summary

This implementation plan provides 15 comprehensive tasks covering:

1. Project initialization and dependencies
2. Database schema and EF Core models
3. S3 service for pre-signed URLs
4. Email service with HTML templates
5. Admin authentication service (OTP)
6. Rate limiting service
7. Dependency injection and middleware configuration
8. Landing page (email entry)
9. Upload page with direct S3 upload
10. Admin login page (OTP)
11. Admin dashboard with file management
12. Database setup and testing
13. Error handling and security hardening
14. Background token cleanup service
15. Documentation and deployment preparation

Each task is broken down into granular steps (2-5 minutes each) with exact file paths, complete code, and verification steps. The plan follows TDD principles where applicable and includes frequent commits for version control.

**Total estimated time:** 5-6 weeks for one developer (following the design document's timeline)

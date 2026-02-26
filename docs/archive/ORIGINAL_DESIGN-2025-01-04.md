# WTE Solutions File Upload Portal - Design Document

**Date:** 2025-01-04
**Project:** Professional Client File Upload Portal with Admin Dashboard
**Technology:** ASP.NET Core 8.0 with Razor Pages

---

## 1. Executive Summary

This document outlines the design for a professional, dark-mode web portal allowing WTE Solutions' clients to securely upload large files (up to 5GB) to Amazon S3 storage. The system includes an admin dashboard for file management, email notifications via SocketLabs, and comprehensive audit logging to SQL Server.

### Key Features
- Passwordless client file upload (email verification only)
- Direct-to-S3 uploads with pre-signed URLs for 5GB file support
- Admin portal with 12-character OTP authentication
- Automated email notifications to uploaders and sales team
- Date-based S3 organization and domain-based client tracking
- IP-based rate limiting for abuse prevention

---

## 2. System Architecture

### 2.1 Technology Stack

| Component | Technology | Purpose |
|-----------|-----------|---------|
| Framework | ASP.NET Core 8.0 Razor Pages | Web application layer |
| Database | SQL Server (WTEFileMgr) | Audit logging and metadata |
| Storage | Amazon S3 (ncvets bucket) | File storage |
| Email | SocketLabs SMTP | Transactional emails |
| Logging | Serilog | Structured application logging |
| Cloud Provider | AWS (us-east-1) | S3 storage infrastructure |

### 2.2 Architecture Pattern

**Razor Pages** was selected for its simplicity and page-focused model. The application has distinct, form-heavy workflows that don't require complex routing or shared controller logic.

**Three-Tier Architecture:**
- **Presentation:** Razor Pages (.cshtml) for UI and user interaction
- **Business Logic:** Service classes (S3Service, EmailService, AdminAuthService, RateLimitService)
- **Data Layer:** Entity Framework Core with SQL Server

### 2.3 Project Structure

```
WTEFileUploader/
├── Pages/
│   ├── Index.cshtml                  # Landing page (email entry)
│   ├── Index.cshtml.cs
│   ├── Upload.cshtml                 # File upload page
│   ├── Upload.cshtml.cs
│   └── Admin/
│       ├── Login.cshtml              # Admin authentication
│       ├── Login.cshtml.cs
│       ├── Dashboard.cshtml          # File listing/management
│       ├── Dashboard.cshtml.cs
│       └── Logout.cshtml
├── Services/
│   ├── S3Service.cs                  # S3 pre-signed URL generation
│   ├── EmailService.cs               # SocketLabs integration
│   ├── AdminAuthService.cs           # OTP generation/validation
│   └── RateLimitService.cs           # IP-based rate limiting
├── Data/
│   ├── Models/
│   │   ├── Upload.cs
│   │   ├── ClientDomain.cs
│   │   ├── Admin.cs
│   │   └── AdminLoginToken.cs
│   └── ApplicationDbContext.cs
├── Database/
│   └── schema.sql                    # Initial schema setup script
├── EmailTemplates/
│   ├── upload-confirmation.html      # Client confirmation email
│   └── sales-notification.html       # Sales team notification
├── wwwroot/
│   ├── css/
│   │   └── site.css                  # Dark mode styling
│   └── js/
│       └── upload.js                 # S3 direct upload logic
└── appsettings.json                  # Configuration
```

---

## 3. Database Schema

### 3.1 Connection Information

- **Server:** 10.100.1.87
- **Database:** WTEFileMgr
- **Username:** WteFileApp
- **Password:** 0neStrongP@ssw0rd###

### 3.2 Tables

#### Uploads Table
Stores metadata for every file upload with full audit trail.

```sql
CREATE TABLE Uploads (
    UploadID UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    Email VARCHAR(255) NOT NULL,
    FileName VARCHAR(500) NOT NULL,              -- includes GUID suffix
    OriginalFileName VARCHAR(500) NOT NULL,      -- without GUID for display
    FileSize BIGINT NOT NULL,                    -- bytes
    Notes NTEXT NULL,                            -- user-provided context
    UploadDate DATETIME NOT NULL DEFAULT GETDATE(),
    S3Path VARCHAR(1000) NOT NULL,               -- full path: assets/2025/01/04/file-guid.ext
    IPAddress VARCHAR(45) NOT NULL,              -- IPv4 or IPv6
    DomainID UNIQUEIDENTIFIER NOT NULL,
    FOREIGN KEY (DomainID) REFERENCES ClientDomains(DomainID)
);

CREATE INDEX IX_Uploads_Email ON Uploads(Email);
CREATE INDEX IX_Uploads_DomainID ON Uploads(DomainID);
CREATE INDEX IX_Uploads_UploadDate ON Uploads(UploadDate DESC);
```

#### ClientDomains Table
Automatically tracks unique client domains from email addresses.

```sql
CREATE TABLE ClientDomains (
    DomainID UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    DomainName VARCHAR(255) NOT NULL UNIQUE,     -- e.g., acme.com
    FirstSeenDate DATETIME NOT NULL DEFAULT GETDATE(),
    TotalUploads INT NOT NULL DEFAULT 0          -- incremented on each upload
);

CREATE INDEX IX_ClientDomains_DomainName ON ClientDomains(DomainName);
```

**Domain Auto-Creation Logic:**
- Extract domain from email address (e.g., john@acme.com → acme.com)
- Check if domain exists in ClientDomains
- If not exists, INSERT new domain record
- Link upload to domain via DomainID foreign key

#### Admins Table
Whitelist of authorized admin email addresses.

```sql
CREATE TABLE Admins (
    AdminID UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    Email VARCHAR(255) NOT NULL UNIQUE,
    CreatedDate DATETIME NOT NULL DEFAULT GETDATE(),
    LastLoginDate DATETIME NULL,
    IsActive BIT NOT NULL DEFAULT 1              -- soft delete capability
);
```

**Initial Setup:**
First admin must be manually inserted via SQL:
```sql
INSERT INTO Admins (Email) VALUES ('admin@wte.net');
```

#### AdminLoginTokens Table
Stores one-time password codes for admin authentication.

```sql
CREATE TABLE AdminLoginTokens (
    TokenID UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    AdminEmail VARCHAR(255) NOT NULL,
    Token VARCHAR(14) NOT NULL,                   -- XXXX-XXXX-XXXX format
    ExpiresAt DATETIME NOT NULL,                  -- 15 minutes from creation
    IsUsed BIT NOT NULL DEFAULT 0,                -- single-use tokens
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE()
);

CREATE INDEX IX_AdminLoginTokens_Token ON AdminLoginTokens(Token);
CREATE INDEX IX_AdminLoginTokens_ExpiresAt ON AdminLoginTokens(ExpiresAt);
```

**Token Lifecycle:**
1. Admin requests login → generate token
2. Token expires after 15 minutes
3. Once used, IsUsed = 1 (cannot reuse)
4. Background job deletes expired tokens hourly

---

## 4. User Upload Flow

### 4.1 Landing Page (Index.cshtml)

**Purpose:** Collect and validate client email address.

**UI Elements:**
- WTE logo: `https://www.wte.net/app_themes/wte2022/assets/img/wte-text-logo_white@2x.png`
- Dark background (#1a1a1a or similar)
- Single email input field with placeholder
- Submit button (prominent CTA styling)
- Real-time validation feedback

**Validation:**
- **Client-Side:** Regex pattern for email format
- **Server-Side:**
  - Email format validation
  - IP rate limit check (10 uploads/hour)
  - Session creation

**On Success:**
- Store email in ASP.NET Core session
- Redirect to `/Upload`

**Error Handling:**
- Invalid email format: "Please enter a valid email address"
- Rate limit exceeded: "Upload limit reached. Please try again in [X] minutes."

### 4.2 Upload Page (Upload.cshtml)

**Purpose:** Allow client to upload file with notes directly to S3.

**Session Guard:**
- Check if session contains valid email
- If missing, redirect to landing page

**UI Elements:**
- Header showing client email (default visible, toggle icon to hide/show)
- File input with drag-and-drop zone
- "Notes about the file" textarea (optional, max 2000 chars)
- Allowed file types displayed: PDF, DOCX, XLSX, JPG, PNG, ZIP
- Maximum size notice: 5GB
- Upload button
- Progress bar (appears during upload)

**Upload Process:**

1. **Client selects file**
   - JavaScript validates extension (.pdf, .docx, .xlsx, .jpg, .png, .zip)
   - Validates file size (≤ 5GB = 5,368,709,120 bytes)
   - Shows error if validation fails

2. **Request pre-signed URL**
   - AJAX POST to `/api/upload/presigned-url`
   - Payload: `{ fileName: "document.pdf", contentType: "application/pdf" }`
   - Backend generates: `document-{GUID}.pdf`
   - Backend creates S3 path: `assets/2025/01/04/document-{GUID}.pdf`
   - Returns: `{ presignedUrl: "https://...", s3Path: "...", fileName: "..." }`

3. **Upload directly to S3**
   - JavaScript performs HTTP PUT to pre-signed URL
   - Shows progress bar (xhr.upload.onprogress)
   - No backend involvement during upload (saves bandwidth)

4. **Confirm upload completion**
   - On S3 success, AJAX POST to `/api/upload/complete`
   - Payload: `{ email, fileName, originalFileName, fileSize, notes, s3Path, ipAddress }`
   - Backend:
     - Logs to database (Uploads table)
     - Auto-creates/links ClientDomain
     - Sends confirmation email to uploader
     - Sends notification email to sales@wte.net
   - Returns: `{ success: true }`

5. **Show confirmation**
   - Modal popup: "Thank you! Your file has been securely received."
   - Option to upload another file (redirects to landing)

**Error Handling:**
- File too large: "File exceeds 5GB maximum size"
- Invalid type: "Please upload a PDF, DOCX, XLSX, JPG, PNG, or ZIP file"
- Network timeout: "Upload failed. Please check your connection and try again."
- S3 upload failure: "Upload failed. Please try again or contact support."
- Backend completion failure: "File uploaded but confirmation failed. Please contact support with filename: [X]"

---

## 5. Admin Portal

### 5.1 Admin Login (Admin/Login.cshtml)

**Purpose:** Authenticate administrators via one-time password sent to email.

**UI Elements:**
- WTE logo on dark background
- Email input field
- "Send Login Code" button
- Code entry screen (appears after email submission)
- Four input fields for XXXX-XXXX-XXXX format

**Authentication Flow:**

1. **Admin enters email**
   - Submit email address
   - Backend checks if email exists in Admins table
   - If not found: "Email not authorized"
   - If found: proceed to step 2

2. **Generate OTP**
   - Create 12-character alphanumeric code
   - Character set: `ABCDEFGHJKLMNPQRSTUVWXYZ23456789` (excludes confusing 0/O, 1/I)
   - Format with hyphens: `XXXX-XXXX-XXXX`
   - Store in AdminLoginTokens table
   - Set expiration: 15 minutes from now
   - Send email via SocketLabs

3. **Admin enters code**
   - Four input fields auto-advance on typing
   - Submit code for validation
   - Backend validates:
     - Token exists in database
     - Matches admin email
     - Not expired (< 15 minutes)
     - Not already used (IsUsed = 0)
   - If invalid: "Invalid or expired code. Please request a new one."
   - If valid:
     - Mark token as used (IsUsed = 1)
     - Update Admins.LastLoginDate
     - Create admin session
     - Redirect to `/Admin/Dashboard`

**Security Features:**
- Tokens single-use (cannot reuse code)
- 15-minute expiration
- Failed attempts logged for monitoring
- Session-based authentication after login

### 5.2 Admin Dashboard (Admin/Dashboard.cshtml)

**Purpose:** View, filter, and download uploaded files.

**Session Guard:**
- Check if admin session exists
- If missing, redirect to `/Admin/Login`

**UI Layout:**

**Header:**
- WTE logo (left)
- Admin email (right)
- Logout button

**Filter Panel:**
- Search box: "Search by email or filename"
- Domain dropdown: "All Domains" + list from ClientDomains table
- Date range picker: "From" and "To" dates
- File type filter: checkboxes for PDF, DOCX, XLSX, JPG, PNG, ZIP
- "Apply Filters" button
- "Clear Filters" button

**File Listing Table (Paginated - 50 per page):**

| Upload Date | Uploader | Filename | Size | Domain | Notes | Actions |
|-------------|----------|----------|------|--------|-------|---------|
| 2025-01-04 10:30 | j***@acme.com | document.pdf | 2.4 MB | acme.com | [View] | [Download] |

**Table Features:**
- Sortable columns (date, size)
- Hover on filename shows full S3 path with GUID
- Email masking in table view (e***@example.com)
- Notes column: truncated with "View" link (modal popup for full text)
- Download button per file

**Download Action:**
1. Admin clicks "Download" button
2. Backend generates pre-signed S3 GET URL (5-minute expiration)
3. Backend logs download event (future: AdminAuditLog table)
4. Redirect browser to pre-signed URL
5. Browser downloads file directly from S3

**Pagination:**
- Show "Page X of Y"
- Previous/Next buttons
- Jump to page input

---

## 6. Backend Services

### 6.1 S3Service.cs

**Responsibilities:**
- Generate pre-signed URLs for upload and download
- Construct date-based S3 paths
- Append GUID to filenames for uniqueness

**Methods:**

```csharp
public class S3Service
{
    public async Task<PreSignedUrlResponse> GeneratePreSignedUploadUrl(
        string originalFileName,
        string contentType)
    {
        // 1. Generate GUID
        var guid = Guid.NewGuid().ToString();
        var extension = Path.GetExtension(originalFileName);
        var fileNameWithGuid = $"{Path.GetFileNameWithoutExtension(originalFileName)}-{guid}{extension}";

        // 2. Build S3 path with date structure
        var now = DateTime.UtcNow;
        var s3Path = $"assets/{now:yyyy}/{now:MM}/{now:dd}/{fileNameWithGuid}";

        // 3. Generate pre-signed PUT URL (15-minute expiration)
        var request = new GetPreSignedUrlRequest
        {
            BucketName = _bucketName,
            Key = s3Path,
            Verb = HttpVerb.PUT,
            Expires = DateTime.UtcNow.AddMinutes(15),
            ContentType = contentType
        };
        var url = _s3Client.GetPreSignedURL(request);

        return new PreSignedUrlResponse
        {
            PresignedUrl = url,
            S3Path = s3Path,
            FileName = fileNameWithGuid
        };
    }

    public string GeneratePreSignedDownloadUrl(string s3Path)
    {
        // Generate pre-signed GET URL (5-minute expiration)
        var request = new GetPreSignedUrlRequest
        {
            BucketName = _bucketName,
            Key = s3Path,
            Verb = HttpVerb.GET,
            Expires = DateTime.UtcNow.AddMinutes(5)
        };
        return _s3Client.GetPreSignedURL(request);
    }
}
```

**Configuration:**
- AWS credentials from appsettings.json
- Bucket: ncvets
- Region: us-east-1

### 6.2 EmailService.cs

**Responsibilities:**
- Send branded HTML emails via SocketLabs SMTP
- Two templates: upload confirmation and sales notification

**Methods:**

```csharp
public class EmailService
{
    public async Task SendUploadConfirmation(string toEmail, string fileName)
    {
        var subject = "File Upload Confirmation - WTE Solutions";
        var body = LoadTemplate("upload-confirmation.html")
            .Replace("{{fileName}}", fileName)
            .Replace("{{uploadDate}}", DateTime.Now.ToString("MMMM dd, yyyy h:mm tt"));

        await SendEmailAsync(toEmail, subject, body);
    }

    public async Task SendSalesNotification(Upload upload)
    {
        var subject = $"New File Upload from {upload.Email}";
        var body = LoadTemplate("sales-notification.html")
            .Replace("{{uploaderEmail}}", upload.Email)
            .Replace("{{fileName}}", upload.OriginalFileName)
            .Replace("{{fileNameWithGuid}}", upload.FileName)
            .Replace("{{fileSize}}", FormatFileSize(upload.FileSize))
            .Replace("{{notes}}", upload.Notes ?? "No notes provided")
            .Replace("{{uploadDate}}", upload.UploadDate.ToString("MMMM dd, yyyy h:mm tt"))
            .Replace("{{clientDomain}}", upload.ClientDomain.DomainName);

        await SendEmailAsync("sales@wte.net", subject, body);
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
}
```

**Email Templates:**
- Stored in `EmailTemplates/` folder as .html files
- Dark-themed to match portal branding
- Include WTE logo
- Responsive for mobile email clients

**Template Structure:**

*upload-confirmation.html:*
- Header: WTE logo
- Message: "Thank you for uploading your file"
- Details: Filename, upload date
- Footer: "If you have questions, contact support@wte.net"

*sales-notification.html:*
- Header: "New File Upload"
- Table with upload details:
  - Uploader Email
  - Filename (with GUID)
  - File Size
  - Client Domain
  - Notes
  - Upload Date
- Download link (pre-signed URL - optional, expires in 24 hours)

### 6.3 AdminAuthService.cs

**Responsibilities:**
- Generate secure 12-character OTP codes
- Validate OTP codes
- Send OTP via email

**Methods:**

```csharp
public class AdminAuthService
{
    private const string OTP_CHARS = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";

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
        // XXXX-XXXX-XXXX
        return $"{code.Substring(0, 4)}-{code.Substring(4, 4)}-{code.Substring(8, 4)}";
    }

    public async Task<bool> SendOTP(string adminEmail)
    {
        // 1. Verify admin exists
        var admin = await _context.Admins.FirstOrDefaultAsync(a => a.Email == adminEmail && a.IsActive);
        if (admin == null) return false;

        // 2. Generate OTP
        var otp = GenerateOTP();

        // 3. Store in database
        var token = new AdminLoginToken
        {
            AdminEmail = adminEmail,
            Token = otp,
            ExpiresAt = DateTime.UtcNow.AddMinutes(15),
            IsUsed = false
        };
        _context.AdminLoginTokens.Add(token);
        await _context.SaveChangesAsync();

        // 4. Send email
        await _emailService.SendOTPEmail(adminEmail, otp);

        return true;
    }

    public async Task<bool> ValidateOTP(string adminEmail, string code)
    {
        var token = await _context.AdminLoginTokens
            .Where(t => t.AdminEmail == adminEmail
                     && t.Token == code
                     && !t.IsUsed
                     && t.ExpiresAt > DateTime.UtcNow)
            .OrderByDescending(t => t.CreatedAt)
            .FirstOrDefaultAsync();

        if (token == null) return false;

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

        return true;
    }
}
```

**Background Cleanup:**
Implement hosted service to delete expired tokens:

```csharp
public class TokenCleanupService : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            // Delete tokens older than 1 hour
            var cutoff = DateTime.UtcNow.AddHours(-1);
            var expiredTokens = await _context.AdminLoginTokens
                .Where(t => t.ExpiresAt < cutoff)
                .ToListAsync();

            _context.AdminLoginTokens.RemoveRange(expiredTokens);
            await _context.SaveChangesAsync();

            // Run every hour
            await Task.Delay(TimeSpan.FromHours(1), stoppingToken);
        }
    }
}
```

### 6.4 RateLimitService.cs

**Responsibilities:**
- Track upload attempts per IP address
- Enforce limit: 10 uploads per hour
- Sliding window implementation

**Implementation:**

```csharp
public class RateLimitService
{
    private readonly IMemoryCache _cache;
    private const int MAX_UPLOADS_PER_HOUR = 10;

    public bool IsAllowed(string ipAddress)
    {
        var cacheKey = $"rate_limit_{ipAddress}";

        if (!_cache.TryGetValue(cacheKey, out List<DateTime> uploadTimes))
        {
            uploadTimes = new List<DateTime>();
        }

        // Remove uploads older than 1 hour (sliding window)
        var oneHourAgo = DateTime.UtcNow.AddHours(-1);
        uploadTimes = uploadTimes.Where(t => t > oneHourAgo).ToList();

        // Check if limit exceeded
        if (uploadTimes.Count >= MAX_UPLOADS_PER_HOUR)
        {
            return false;
        }

        // Record this attempt
        uploadTimes.Add(DateTime.UtcNow);

        // Update cache
        var cacheOptions = new MemoryCacheEntryOptions()
            .SetAbsoluteExpiration(TimeSpan.FromHours(1));
        _cache.Set(cacheKey, uploadTimes, cacheOptions);

        return true;
    }

    public int GetRemainingAttempts(string ipAddress)
    {
        var cacheKey = $"rate_limit_{ipAddress}";

        if (!_cache.TryGetValue(cacheKey, out List<DateTime> uploadTimes))
        {
            return MAX_UPLOADS_PER_HOUR;
        }

        var oneHourAgo = DateTime.UtcNow.AddHours(-1);
        var recentUploads = uploadTimes.Count(t => t > oneHourAgo);

        return Math.Max(0, MAX_UPLOADS_PER_HOUR - recentUploads);
    }
}
```

**Middleware Integration:**
Apply to Index and Upload pages via page filter or middleware.

---

## 7. Configuration Management

### 7.1 appsettings.json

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
          "retainedFileCountLimit": 30,
          "outputTemplate": "{Timestamp:yyyy-MM-dd HH:mm:ss.fff} [{Level:u3}] {Message:lj}{NewLine}{Exception}"
        }
      }
    ]
  },
  "AllowedHosts": "*"
}
```

### 7.2 Environment Variables (Production Best Practice)

For production deployments, override sensitive settings with environment variables:

```bash
ConnectionStrings__DefaultConnection="Server=..."
AWS__AccessKey="..."
AWS__SecretKey="..."
Email__SmtpPassword="..."
```

Or use Azure App Configuration / AWS Secrets Manager for enterprise security.

---

## 8. Security Considerations

### 8.1 Authentication & Authorization

**Client Upload:**
- No authentication required (business requirement)
- Email validation only
- Session-based tracking
- IP rate limiting prevents abuse

**Admin Portal:**
- OTP-based authentication (12-character code)
- Codes single-use, expire after 15 minutes
- Session-based access after login
- No password storage required

### 8.2 Data Protection

**In Transit:**
- HTTPS enforced via HSTS middleware
- TLS 1.2+ for all connections
- Secure cookies: HttpOnly, Secure, SameSite=Strict

**At Rest:**
- Files stored in S3 with server-side encryption (SSE-S3)
- Database passwords hashed (future: if adding user accounts)
- Sensitive config in environment variables/Azure Key Vault

### 8.3 Input Validation

**Email Validation:**
- Client-side: regex pattern
- Server-side: regex + domain verification
- Max length: 255 characters

**File Validation:**
- Extension whitelist: .pdf, .docx, .xlsx, .jpg, .jpeg, .png, .zip
- Size limit: 5GB (5,368,709,120 bytes)
- Server-side verification before pre-signed URL generation

**Notes Field:**
- Max length: 2000 characters
- HTML encoding to prevent XSS
- No script tags or dangerous content allowed

### 8.4 SQL Injection Prevention

- Entity Framework Core with parameterized queries
- No raw SQL concatenation
- Input sanitization for all user inputs

### 8.5 Cross-Site Scripting (XSS) Prevention

- Razor Pages auto-encode all output by default
- `@Html.Raw()` only used for trusted content
- Content Security Policy headers configured

### 8.6 Cross-Site Request Forgery (CSRF) Prevention

- ASP.NET Core anti-forgery tokens on all forms
- Validate tokens on POST requests
- SameSite cookie attribute set to Strict

### 8.7 Rate Limiting

**IP-Based Upload Limiting:**
- 10 uploads per hour per IP address
- Sliding window implementation
- Prevents automated abuse

**Future Enhancements:**
- Email-based rate limiting
- CAPTCHA for suspicious activity
- Cloudflare or similar DDoS protection

### 8.8 Error Handling

**User-Facing:**
- Generic error messages (no stack traces)
- Custom error pages (404, 500)
- Friendly messaging for all failures

**Logging:**
- Detailed error logs via Serilog
- Structured logging with context (IP, email, timestamp)
- Retained for 30 days

### 8.9 S3 Security

**Bucket Configuration:**
- Private bucket (no public access)
- Pre-signed URLs for all operations
- Time-limited access (15 min upload, 5 min download)
- Server-side encryption enabled

**IAM Permissions:**
- Minimal permissions for access key
- Only allow PutObject and GetObject on specific bucket
- No DeleteObject permission (prevent accidental deletion)

---

## 9. UI/UX Design Guidelines

### 9.1 Dark Mode Theme

**Color Palette:**
- Background: #1a1a1a (dark gray, not pure black)
- Cards/Panels: #2d2d2d
- Text: #f0f0f0 (off-white for readability)
- Primary CTA: #0066cc (WTE blue - verify with brand guidelines)
- Secondary: #4a4a4a
- Success: #28a745
- Error: #dc3545
- Warning: #ffc107

### 9.2 Typography

- Font: System fonts (San Francisco, Segoe UI, Roboto) for performance
- Headings: Bold, 24-32px
- Body: Regular, 16px
- Small text: 14px

### 9.3 Components

**Buttons:**
- Primary: Solid background, white text, slight shadow
- Hover: Lighten background 10%
- Disabled: 50% opacity

**Forms:**
- Input fields: Light border on dark background
- Focus: Blue border highlight
- Error: Red border + error message below
- Success: Green border

**Cards:**
- Slight shadow for depth
- Rounded corners (8px border-radius)
- Padding: 24px

**Progress Bar:**
- Height: 8px
- Background: #4a4a4a
- Fill: #0066cc (blue)
- Smooth animation

### 9.4 Responsive Design

**Breakpoints:**
- Mobile: < 768px
- Tablet: 768px - 1024px
- Desktop: > 1024px

**Mobile Optimizations:**
- Stack form elements vertically
- Larger touch targets (min 44px)
- Simplified navigation
- Collapsible filters on admin dashboard

### 9.5 Accessibility

- WCAG 2.1 AA compliance target
- Color contrast ratio ≥ 4.5:1 for text
- Keyboard navigation support
- ARIA labels for screen readers
- Focus indicators visible

---

## 10. Deployment & Operations

### 10.1 Deployment Steps

**1. Database Setup**
```sql
-- Run schema.sql on SQL Server
-- Server: 10.100.1.87
-- Database: WTEFileMgr
-- User: WteFileApp

-- Insert first admin
INSERT INTO Admins (Email) VALUES ('admin@wte.net');
```

**2. S3 Configuration**
- Verify bucket exists: `ncvets`
- Enable server-side encryption (SSE-S3)
- Set bucket policy for private access
- Test IAM credentials have PutObject/GetObject permissions

**3. Application Deployment**
```bash
# Publish application
dotnet publish -c Release -o ./publish

# Deploy to IIS / Azure App Service / AWS Elastic Beanstalk
# Configure appsettings.json or environment variables
```

**4. SMTP Verification**
```bash
# Test SocketLabs connectivity
telnet smtp.example.com 587

# Send test email via application
# Verify SPF/DKIM records for reports@wte.com
```

**5. HTTPS Configuration**
- Obtain SSL certificate (Let's Encrypt, DigiCert, etc.)
- Configure in IIS / reverse proxy
- Enable HSTS headers
- Redirect HTTP → HTTPS

**6. Monitoring Setup**
- Configure log aggregation (Seq, Splunk, Azure Monitor)
- Set up alerts for errors
- Monitor S3 upload success rates
- Track email delivery metrics

### 10.2 Environment Configuration

**Development:**
- Local SQL Server or Docker container
- LocalStack for S3 testing (optional)
- MailTrap for email testing

**Staging:**
- Separate S3 bucket prefix (e.g., `assets-staging/`)
- Copy of production database (sanitized data)
- Email sent to test addresses only

**Production:**
- Environment variables for all secrets
- Azure Key Vault / AWS Secrets Manager
- Production S3 bucket
- Real SocketLabs credentials

### 10.3 Monitoring & Alerting

**Key Metrics:**
- Upload success rate (target: >99%)
- Email delivery rate (target: >98%)
- Page load times (target: <2s)
- Error rate (target: <0.5%)
- Rate limit triggers (monitor for abuse)

**Alerts:**
- Upload failures > 5% in 15 minutes
- Email sending failures
- Database connection errors
- S3 connectivity issues
- Disk space on log drive

**Logging:**
- Serilog to file (30-day retention)
- Structured JSON logs for parsing
- Include context: IP, email, uploadID, timestamp
- Sensitive data redacted (passwords, tokens)

### 10.4 Backup & Disaster Recovery

**Database:**
- Daily automated backups
- Retain for 30 days
- Test restore quarterly

**S3 Files:**
- S3 versioning enabled (optional)
- Cross-region replication (optional, for critical data)
- Lifecycle policy: move to Glacier after 1 year (cost savings)

**Application:**
- Code in Git repository
- Infrastructure as Code (Terraform/ARM templates)
- Documented deployment process

### 10.5 Maintenance

**Regular Tasks:**
- Review logs weekly
- Monitor database size (cleanup old AdminLoginTokens)
- Update NuGet packages monthly
- Review S3 costs and storage usage
- Audit admin user list quarterly

**Security Updates:**
- Apply .NET security patches within 7 days
- Update AWS SDK when vulnerabilities announced
- Review rate limit effectiveness monthly

---

## 11. Future Enhancements (Out of Scope)

These features are not part of the initial release but may be considered for future versions:

1. **Multi-File Upload:** Allow uploading multiple files in one session
2. **File Preview:** Thumbnail/preview generation for images and PDFs
3. **Advanced Admin Features:**
   - Bulk download (ZIP multiple files)
   - File deletion capability
   - User management UI for adding/removing admins
   - Audit log for admin actions (who downloaded what, when)
4. **Client Features:**
   - Upload history (if client returns with same email)
   - Download uploaded file (time-limited link)
5. **Integrations:**
   - Webhook notifications on upload
   - CRM integration (Salesforce, HubSpot)
   - Slack notifications to sales channel
6. **Enhanced Security:**
   - Two-factor authentication for admins
   - Virus scanning for uploaded files (ClamAV integration)
   - More granular admin roles (view-only vs. full access)
7. **Analytics:**
   - Dashboard showing upload trends
   - Client domain statistics
   - File type distribution
8. **Performance:**
   - S3 Transfer Acceleration for faster uploads
   - CDN for static assets
   - Redis cache for rate limiting (multi-server support)

---

## 12. Testing Strategy

### 12.1 Unit Tests

**Services:**
- S3Service: Pre-signed URL generation, path construction
- AdminAuthService: OTP generation, validation logic
- RateLimitService: Sliding window calculations
- EmailService: Template loading, variable substitution

**Expected Coverage:** >80%

### 12.2 Integration Tests

**Database:**
- EF Core context operations
- Foreign key constraints
- Index performance

**S3:**
- Upload with pre-signed URL
- Download with pre-signed URL
- Error handling (invalid credentials, bucket not found)

**Email:**
- SMTP connectivity
- Email delivery success

### 12.3 End-to-End Tests

**User Upload Flow:**
1. Enter email → verify session created
2. Upload file → verify S3 upload, database entry, emails sent
3. Invalid file → verify error messages

**Admin Flow:**
1. Request OTP → verify email received, token in database
2. Enter OTP → verify session created
3. View uploads → verify filtering, pagination
4. Download file → verify pre-signed URL works

### 12.4 Security Testing

- SQL injection attempts (automated scanner)
- XSS attacks (input script tags, verify encoding)
- CSRF token validation
- Rate limiting bypass attempts
- Session hijacking prevention

### 12.5 Load Testing

**Scenarios:**
- 100 concurrent uploads
- 1000 requests/minute to landing page
- Large file uploads (5GB)

**Targets:**
- Server CPU < 70%
- Response time < 2s for pages
- No failed uploads under normal load

---

## 13. Documentation Deliverables

### 13.1 User Documentation

**Client Guide:**
- How to upload files
- Acceptable file types and sizes
- What happens after upload
- Troubleshooting common issues

**Admin Guide:**
- How to log in
- Filtering and searching files
- Downloading files
- Adding new admins (via SQL)

### 13.2 Technical Documentation

**Developer Setup:**
- Prerequisites (.NET 8, SQL Server, AWS account)
- Local development configuration
- Running the application
- Database schema setup

**API Documentation:**
- Pre-signed URL endpoint
- Upload completion endpoint
- Response formats and error codes

**Deployment Guide:**
- Production configuration checklist
- Environment variable reference
- Troubleshooting deployment issues

---

## 14. Project Timeline Estimate

**Phase 1: Foundation (Week 1)**
- Project setup and dependencies
- Database schema creation
- Basic Razor Pages structure
- Configuration management

**Phase 2: Core Upload Flow (Week 2)**
- Landing page with validation
- Upload page UI
- S3Service implementation
- Client-side upload logic

**Phase 3: Email & Logging (Week 3)**
- EmailService implementation
- HTML email templates
- Database logging
- Domain auto-creation logic

**Phase 4: Admin Portal (Week 4)**
- Admin authentication (OTP)
- Dashboard UI
- Filtering and pagination
- Download functionality

**Phase 5: Polish & Testing (Week 5)**
- Rate limiting
- Error handling
- Responsive design refinement
- Security hardening
- Unit and integration tests

**Phase 6: Deployment (Week 6)**
- Staging environment setup
- Production deployment
- Monitoring configuration
- User acceptance testing

**Total: 6 weeks** (assuming 1 full-time developer)

---

## 15. Success Criteria

The project will be considered successful when:

1. ✅ Clients can upload files up to 5GB without errors
2. ✅ Uploads trigger confirmation emails to uploader
3. ✅ Uploads trigger notification emails to sales@wte.net
4. ✅ Files stored in S3 with unique GUID-appended names
5. ✅ Files organized in S3 by date (assets/YYYY/MM/DD/)
6. ✅ All uploads logged to SQL Server database
7. ✅ Client domains auto-created and linked
8. ✅ Admins can log in with OTP codes
9. ✅ Admin dashboard shows all uploads with filtering
10. ✅ Admins can download files via pre-signed URLs
11. ✅ Rate limiting prevents abuse (10 uploads/hour per IP)
12. ✅ Dark mode UI matches WTE branding
13. ✅ Responsive design works on mobile devices
14. ✅ No sensitive errors exposed to users
15. ✅ Application logs errors for debugging

---

## 16. Open Questions / Decisions Needed

1. **Branding Colors:** Confirm exact hex codes for WTE blue and other brand colors
2. **Admin Email:** Who should be the first admin user? (admin@wte.net assumed)
3. **File Retention:** How long should files be kept in S3? (Forever, or archive after X months?)
4. **Upload Limits:** Is 10 uploads/hour per IP too restrictive or too lenient?
5. **OTP Delivery:** Are 15 minutes sufficient for OTP expiration, or should it be shorter/longer?
6. **S3 Public Access:** Should admins be able to generate public share links for clients? (Not in scope, but good to know)
7. **Notifications:** Should there be a way to disable email notifications for specific uploads? (e.g., internal testing)

---

## Appendix A: Technology Reference

**NuGet Packages:**
- `Microsoft.EntityFrameworkCore` (8.0+)
- `Microsoft.EntityFrameworkCore.SqlServer` (8.0+)
- `AWSSDK.S3` (3.7+)
- `Serilog.AspNetCore` (8.0+)
- `Serilog.Sinks.Console`
- `Serilog.Sinks.File`

**AWS Permissions (IAM Policy):**
```json
{
  "Version": "2012-10-17",
  "Statement": [
    {
      "Effect": "Allow",
      "Action": [
        "s3:PutObject",
        "s3:GetObject"
      ],
      "Resource": "arn:aws:s3:::ncvets/assets/*"
    }
  ]
}
```

**Recommended Hosting:**
- Azure App Service (Windows) with SQL Database
- AWS Elastic Beanstalk with RDS SQL Server
- Self-hosted IIS with on-premises SQL Server

---

## Appendix B: Sample Email Templates

### Upload Confirmation Email

```html
<!DOCTYPE html>
<html>
<head>
    <style>
        body { font-family: Arial, sans-serif; background-color: #1a1a1a; color: #f0f0f0; padding: 20px; }
        .container { max-width: 600px; margin: 0 auto; background-color: #2d2d2d; padding: 30px; border-radius: 8px; }
        .logo { text-align: center; margin-bottom: 30px; }
        .logo img { max-width: 200px; }
        h1 { color: #f0f0f0; font-size: 24px; }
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

### Sales Notification Email

```html
<!DOCTYPE html>
<html>
<head>
    <style>
        body { font-family: Arial, sans-serif; background-color: #1a1a1a; color: #f0f0f0; padding: 20px; }
        .container { max-width: 700px; margin: 0 auto; background-color: #2d2d2d; padding: 30px; border-radius: 8px; }
        .logo { text-align: center; margin-bottom: 30px; }
        .logo img { max-width: 200px; }
        h1 { color: #f0f0f0; font-size: 24px; }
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

---

**End of Design Document**

---

This design document is ready for implementation. Next steps:
1. Review and approve design
2. Set up development environment
3. Begin Phase 1 implementation
4. Regular check-ins for progress updates

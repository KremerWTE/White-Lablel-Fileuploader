# WTE File Upload Portal - Project Description

## Overview

The **WTE File Upload Portal** is a professional, enterprise-grade web application built for WTE Solutions clients to securely upload large files (up to 5GB) directly to Amazon S3 cloud storage. The portal features a dark-mode interface, admin management dashboard, and comprehensive audit trail capabilities.

## Project Type

**ASP.NET Core 9.0 Razor Pages Web Application** with Entity Framework Core and AWS S3 integration.

## Key Features

### Client Portal
- **Simple Email-Based Access** - No authentication required, just enter email to upload
- **Large File Support** - Upload files up to 5GB in size
- **Direct S3 Upload** - Files upload directly to AWS S3 using pre-signed URLs for optimal performance
- **Drag-and-Drop Interface** - Modern, intuitive file upload with real-time progress tracking
- **File Type Validation** - Whitelist-based validation supporting documents, images, code files, archives, and more
- **Rate Limiting** - IP-based protection (10 uploads per hour) to prevent abuse
- **Email Notifications** - Automatic confirmation emails sent to clients upon successful upload
- **Upload Notes** - Add context or comments to uploads for better communication

### Admin Portal
- **Secure OTP Authentication** - One-time password login system (no password storage)
- **File Management Dashboard** - View, search, filter, and download all uploaded files
- **Domain-Based Organization** - Automatic client domain extraction and grouping
- **Download Capability** - Secure download of files via temporary pre-signed URLs
- **Audit Trail** - Complete metadata tracking (IP addresses, timestamps, file sizes)
- **Pagination & Search** - Efficient browsing of large file collections
- **Sales Notifications** - Automatic email alerts to sales team on new uploads

### Security Features
- IP-based rate limiting to prevent abuse
- Session-based authentication with secure cookies
- OTP-based admin login (12-character tokens, 15-minute expiration)
- SQL injection prevention via Entity Framework Core parameterization
- XSS protection through Razor Pages auto-encoding
- Security headers (X-Frame-Options, X-Content-Type-Options, etc.)
- GUID-based filename uniqueness to prevent overwrites
- Time-limited pre-signed URLs (15 minutes for uploads, 5 minutes for downloads)
- Server-side email and file type validation

## Technology Stack

### Backend
- **Framework**: ASP.NET Core 9.0 (Razor Pages)
- **Database**: Entity Framework Core 9.0 with SQL Server 2019+
- **Cloud Storage**: Amazon S3 SDK for .NET (v3.7.0)
- **Logging**: Serilog with structured logging (file + console sinks)
- **Session Management**: Distributed Memory Cache
- **Email Service**: SocketLabs SMTP integration

### Frontend
- **CSS Framework**: Bootstrap
- **Styling**: Custom dark-mode theme (site.css)
- **JavaScript**: Vanilla JS for upload handling and UI interactions
- **UI Features**: Drag-and-drop, progress bars, modal dialogs

### Infrastructure
- **Database**: SQL Server 2019+ (hosted at 10.100.1.87)
- **Cloud Storage**: AWS S3 (ncvets bucket, assets folder)
- **Email**: SocketLabs SMTP (smtp.example.com:587)
- **Deployment**: IIS, Azure App Service, or Docker

## Architecture

### Project Structure

```
WTEFileUploader/
├── Data/                           # Entity Framework data layer
│   ├── ApplicationDbContext.cs     # Database context
│   └── Models/                     # Data models (Upload, Admin, etc.)
├── Pages/                          # Razor Pages (UI + API endpoints)
│   ├── Index.cshtml/cs            # Landing page
│   ├── Upload.cshtml/cs           # File upload interface
│   ├── Admin/                     # Admin portal pages
│   └── Api/                       # API endpoints
├── Services/                       # Business logic layer
│   ├── S3Service.cs               # AWS S3 operations
│   ├── EmailService.cs            # Email notifications
│   ├── AdminAuthService.cs        # OTP authentication
│   └── RateLimitService.cs        # IP rate limiting
├── EmailTemplates/                 # HTML email templates
├── Database/                       # SQL schema definitions
├── wwwroot/                        # Static files (CSS, JS, images)
└── Documentation/                  # Project documentation
```

### Data Models

- **Upload** - Records each file upload with metadata (filename, size, S3 path, IP, domain, notes)
- **ClientDomain** - Tracks unique client domains extracted from email addresses
- **Admin** - Admin user accounts with email and login tracking
- **AdminLoginToken** - Temporary OTP tokens for admin authentication

### Core Services

- **S3Service** - Manages AWS S3 operations (pre-signed URLs, file organization)
- **EmailService** - Handles all email communications (confirmations, notifications, OTP)
- **AdminAuthService** - Manages OTP generation, validation, and admin sessions
- **RateLimitService** - IP-based rate limiting with sliding window approach
- **TokenCleanupService** - Background service for expired token cleanup

## User Workflows

### Client Upload Flow

1. User enters email address on landing page
2. Email validation and rate limit check
3. User selects file (drag-and-drop or browse)
4. Client requests pre-signed S3 URL from backend
5. File uploads directly to S3 via browser
6. Upload completion triggers:
   - Database record creation
   - Confirmation email to client
   - Notification email to sales team
7. Success modal displayed to user

### Admin Portal Flow

1. Admin enters email address
2. 12-character OTP sent via email
3. Admin enters OTP (15-minute validity)
4. Session created upon successful validation
5. Dashboard displays all uploads with filtering options
6. Admin can download files via temporary pre-signed URLs

## Database Schema

### Key Tables

- **ClientDomains** - Domain tracking (DomainID, DomainName, FirstSeenDate, TotalUploads)
- **Uploads** - File upload records (UploadID, Email, FileName, S3Path, FileSize, Notes, UploadDate, IPAddress)
- **Admins** - Admin users (AdminID, Email, CreatedDate, LastLoginDate, IsActive)
- **AdminLoginTokens** - OTP tokens (TokenID, AdminEmail, Token, ExpiresAt, IsUsed)

All tables use GUID primary keys with appropriate indexes for optimal query performance.

## Configuration

### Required Settings (appsettings.json)

- **SQL Server Connection** - Database connection string
- **AWS Credentials** - Access key, secret key, S3 bucket name
- **SocketLabs SMTP** - Server ID, username, password
- **Rate Limiting** - Uploads per hour limit (default: 10)
- **Session Settings** - Timeout (default: 20 minutes)
- **File Upload Limits** - Max file size (default: 5GB)
- **Allowed File Extensions** - Whitelist of permitted file types
- **Logging Configuration** - Serilog settings with 30-day retention

## Deployment Options

The application supports three deployment strategies:

1. **IIS (Windows Server)** - Traditional Windows hosting with ASP.NET Core Hosting Bundle
2. **Azure App Service** - Cloud hosting with managed infrastructure
3. **Docker** - Containerized deployment for flexibility

Detailed deployment instructions are available in `Documentation/DEPLOYMENT.md`.

## Security Considerations

- All sensitive credentials stored in configuration files (not in code)
- HTTPS required for production deployment
- Secure session management with HTTP-only cookies
- Time-limited access to S3 files via pre-signed URLs
- No password storage (OTP-based authentication)
- Comprehensive input validation on client and server side
- Rate limiting to prevent abuse
- Security headers configured for production

## Logging and Monitoring

- **Serilog Integration** - Structured logging with JSON formatting
- **Multiple Sinks** - Console output and daily rotating file logs
- **30-Day Retention** - Automatic log file cleanup
- **Audit Trail** - All uploads tracked with IP addresses and timestamps
- **Error Tracking** - Detailed error logging for troubleshooting

## File Organization in S3

Files are organized in S3 using a date-based structure with GUID-based filenames:

```
s3://ncvets/assets/YYYY/MM/DD/original-filename-GUID.ext
```

This structure provides:
- Chronological organization
- Prevention of filename conflicts
- Easy backup and archival strategies

## Email Templates

Three HTML email templates are included:

1. **upload-confirmation.html** - Sent to clients after successful upload
2. **sales-notification.html** - Sent to sales@wte.net on new uploads
3. **admin-otp.html** - Sent to admins with OTP codes

All templates feature professional branding and responsive design.

## Performance Optimizations

- **Direct S3 Upload** - Files never touch the web server, reducing bandwidth and processing
- **Pre-signed URLs** - Secure temporary access without server-side proxy
- **Async/Await** - All I/O operations are non-blocking
- **Distributed Caching** - Session and rate limit data stored in memory cache
- **Database Indexes** - Optimized for common query patterns
- **Connection Pooling** - Efficient database connection management

## Maintenance

- **Token Cleanup** - Background service automatically removes expired OTP tokens
- **Log Rotation** - Daily log files with 30-day retention
- **Session Cleanup** - Automatic expiration of idle sessions (20 minutes)
- **Rate Limit Cleanup** - Automatic removal of old rate limit entries

## Documentation

Comprehensive documentation is available in the `Documentation/` folder:

- **README.md** - Quick start guide and feature overview
- **DATABASE_SETUP.md** - Database installation and configuration
- **DEPLOYMENT.md** - Deployment instructions for IIS, Azure, and Docker
- **prompt.md** - Original project requirements and specifications

## Support and Contact

For questions or issues related to this project, contact WTE Solutions technical team.

---

**Project Version**: 1.0
**Last Updated**: November 2025
**Built With**: ASP.NET Core 9.0 | Entity Framework Core | AWS S3 | SQL Server
**Maintained By**: WTE Solutions Development Team


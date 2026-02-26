# WTE File Upload Portal

Professional dark-mode web portal for WTE Solutions clients to securely upload large files (up to 5GB) to Amazon S3, with comprehensive admin dashboard for file management, system monitoring, and log viewing.

---

## 🧭 Quick Navigation

**New to the project?** Start here:
- **[MASTER_TODO.md](MASTER_TODO.md)** - See what needs to be done (9/32 tasks completed)
- **[MASTER_PROJECT_PLAN.md](MASTER_PROJECT_PLAN.md)** - Understand the project roadmap
- **[NEXT_STEPS.md](NEXT_STEPS.md)** - Current focus and immediate tasks

**Ready to deploy?**
- **[.github/workflows/SETUP_GUIDE.md](.github/workflows/SETUP_GUIDE.md)** - Complete deployment setup (~1.5-2.5 hours)
- **[.github/workflows/QUICK_REFERENCE.md](.github/workflows/QUICK_REFERENCE.md)** - Daily deployment operations

**Looking for docs?**
- **[docs/setup/database-setup.md](docs/setup/database-setup.md)** - Database configuration
- **[docs/archive/](docs/archive/)** - Historical decisions and archived plans
- **Unit Tests** - See `WTEFileUploader.Tests/` directory

---

## ✨ Features

### Client Upload Flow
- ✅ Simple email-based entry (no authentication required)
- ✅ Drag-and-drop file upload supporting files up to 5GB
- ✅ Direct-to-S3 uploads with pre-signed URLs (3x faster than server proxy)
- ✅ Real-time progress tracking with upload speed metrics
- ✅ Automated email confirmations to clients and sales team
- ✅ Client-side upload performance tracking (duration, speed, timestamps)

### Admin Portal
- ✅ Secure OTP-based authentication (12-character code via email)
- ✅ **Dashboard:** View all uploaded files with search and filtering
- ✅ **Health Check:** Monitor system status (database, S3, email, resources)
- ✅ **Log Viewer:** Advanced filtering and analysis of application logs
  - Filter by level, category, date range, search term
  - Read from both database and file logs
  - Structured property parsing and display
  - Download logs functionality
- ✅ Download files via pre-signed S3 URLs
- ✅ Pagination and domain-based organization
- ✅ Admin landing page with automatic redirect

### Security & Monitoring
- ✅ IP-based rate limiting (10 uploads/hour)
- ✅ Session-based authentication with 120-minute timeout
- ✅ Secure cookies (HttpOnly, SameSite)
- ✅ SQL injection prevention via Entity Framework Core
- ✅ XSS protection with auto-encoding
- ✅ Security headers (X-Frame-Options, etc.)
- ✅ Comprehensive structured logging (file + database)
- ✅ Performance tracking for S3, upload, and email operations
- ⏳ HTTPS-only cookies in production (TODO #4)
- ⏳ Content Security Policy headers (TODO #5)
- ⏳ Email retry logic with Hangfire (TODO #3)

### Developer Experience
- ✅ Unit test framework with 16 passing tests (S3Service coverage)
- ✅ GitHub Actions CI/CD pipelines (stage + production)
- ✅ Automated deployments with self-hosted runner support
- ✅ Comprehensive documentation and setup guides
- ⏳ Additional unit tests for other services (TODO #10-13)

## 🛠️ Technology Stack

**Backend:**
- ASP.NET Core 9.0 Razor Pages
- Entity Framework Core 9.0 with SQL Server
- AWS S3 SDK for .NET (v3.7.0)
- Serilog 8.0 with console, file, and SQL Server sinks

**Infrastructure:**
- SQL Server 2019+ (or Azure SQL Database)
- AWS S3 for file storage
- SocketLabs SMTP for email delivery
- GitHub Actions for CI/CD

**Monitoring & Observability:**
- Serilog structured logging (database + file)
- Health check endpoints
- Performance metrics tracking
- Admin log viewer with filtering

## 📋 Prerequisites

- **.NET 9.0 SDK** - [Download](https://dotnet.microsoft.com/download/dotnet/9.0)
- **SQL Server 2019+** or Azure SQL Database
- **AWS S3 bucket** with IAM credentials
- **SocketLabs account** for email (or alternative SMTP service)
- **Visual Studio 2022** or VS Code (recommended for development)

## 🚀 Quick Start

### 1. Clone Repository

```bash
git clone https://github.com/wtesolutions/FileUploader.git
cd FileUploader
```

### 2. Configure Database

See **[DATABASE_SETUP.md](DATABASE_SETUP.md)** for complete instructions.

Quick setup:
```bash
# Run schema script on SQL Server
sqlcmd -S <your-server> -U <username> -P <password> -d WTEFileMgr -i WTEFileUploader/Database/schema.sql
```

Or execute `WTEFileUploader/Database/schema.sql` in SQL Server Management Studio.

### 3. Configure Application Settings

⚠️ **Important:** Never commit credentials to source control!

Update `WTEFileUploader/appsettings.json` with your settings:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=<server>;Database=WTEFileMgr;User Id=<user>;Password=<password>;TrustServerCertificate=True"
  },
  "AWS": {
    "AccessKey": "<your-access-key>",
    "SecretKey": "<your-secret-key>",
    "Region": "us-east-1",
    "S3": {
      "BucketName": "<your-bucket>",
      "Folder": "assets"
    }
  },
  "Email": {
    "SmtpHost": "smtp.example.com",
    "SmtpPort": 587,
    "SmtpUser": "<your-smtp-user>",
    "SmtpPassword": "<your-smtp-password>",
    "FromAddress": "reports@wte.net",
    "SalesEmail": "sales@wte.net"
  }
}
```

**Best Practice:** Use environment variables or Azure Key Vault for production credentials.

### 4. Run Application

```bash
cd WTEFileUploader
dotnet restore
dotnet build
dotnet run
```

Navigate to `https://localhost:5001`

### 5. First Admin Login

The schema script creates the first admin user: `admin@wte.net`

To add more admins:
```sql
INSERT INTO Admins (Email) VALUES ('newadmin@wte.net');
```

Access admin portal at: `https://localhost:5001/Admin`

---

## 🎯 Common Development Tasks

### Starting a New Sprint
1. Review `MASTER_PROJECT_PLAN.md` for sprint details
2. Check `MASTER_TODO.md` for specific items
3. Update `NEXT_STEPS.md` with current focus
4. Test thoroughly before moving to next sprint

### Adding a New Feature
1. Check if it's in `MASTER_TODO.md` already
2. If new, add to appropriate sprint in `MASTER_PROJECT_PLAN.md`
3. Estimate effort and priority
4. Create unit tests (see `WTEFileUploader.Tests/`)
5. Update documentation

### Deploying Changes
1. Push to `stage` branch for testing
2. Verify stage workflow passes
3. Create PR to `main` after QA approval
4. Deployment workflow runs automatically
5. Approve deployment when prompted
6. See [.github/workflows/QUICK_REFERENCE.md](.github/workflows/QUICK_REFERENCE.md)

### Troubleshooting Deployment
1. Check GitHub Actions logs
2. Review [.github/workflows/SETUP_GUIDE.md](.github/workflows/SETUP_GUIDE.md) (Part 7: Troubleshooting)
3. Verify GitHub Secrets configured
4. Check IIS application logs
5. Verify runner is online

---

## 📁 Project Structure

```
FileUploader/
├── .github/workflows/          # CI/CD pipelines
│   ├── deploy-to-iis.yml       # Production deployment
│   ├── stage-build-test.yml    # QA testing workflow
│   ├── SETUP_GUIDE.md          # Complete deployment guide
│   └── QUICK_REFERENCE.md      # Daily operations reference
│
├── docs/                       # Documentation
│   ├── planning/               # Project planning documents
│   ├── setup/                  # Setup and configuration guides
│   ├── reports/                # Analysis and test reports
│   ├── reference/              # Technical references
│   └── archive/                # Historical documents
│
├── sessions/                   # Session notes and summaries
│   ├── recent/                 # Last 10 sessions
│   └── archive/YYYY-MM/        # Archived sessions by month
│
├── WTEFileUploader/            # Main application
│   ├── Data/                   # EF Core models and DbContext
│   ├── Database/               # SQL schema scripts
│   ├── EmailTemplates/         # HTML email templates
│   ├── Pages/                  # Razor Pages
│   │   ├── Admin/              # Admin portal
│   │   │   ├── Dashboard.cshtml    # Upload management
│   │   │   ├── HealthCheck.cshtml  # System monitoring
│   │   │   ├── Logs.cshtml         # Log viewer
│   │   │   ├── Index.cshtml        # Landing page
│   │   │   └── Login.cshtml        # OTP authentication
│   │   └── Api/                # API endpoints
│   │       ├── GetPresignedUrl.cshtml.cs    # S3 pre-signed URLs
│   │       └── CompleteUpload.cshtml.cs     # Upload completion
│   ├── Services/               # Business logic
│   │   ├── S3Service.cs            # AWS S3 operations
│   │   ├── EmailService.cs         # Email notifications
│   │   ├── RateLimitService.cs     # Rate limiting
│   │   ├── LogReader.cs            # Log aggregation
│   │   └── AdminAuthService.cs     # OTP authentication
│   ├── Utils/                  # Utility classes
│   │   └── LoggingExtensions.cs    # Structured logging helpers
│   ├── wwwroot/                # Static files (CSS, JS, images)
│   ├── logs/                   # Application log files
│   └── appsettings.json        # Configuration
│
├── WTEFileUploader.Tests/     # Unit tests
│   └── Services/               # Service tests (16 tests)
│
├── CLAUDE.md                   # Claude Code directives (AI assistant)
├── MASTER_TODO.md              # Comprehensive task list (23 remaining)
├── MASTER_PROJECT_PLAN.md      # High-level project strategy
├── NEXT_STEPS.md               # Current focus and next tasks
└── README.md                   # This file
```

---

## 📚 Documentation

- **[MASTER_TODO.md](MASTER_TODO.md)** - Comprehensive task list (9/32 completed)
- **[MASTER_PROJECT_PLAN.md](MASTER_PROJECT_PLAN.md)** - High-level project strategy
- **[NEXT_STEPS.md](NEXT_STEPS.md)** - Current focus and immediate next tasks
- **[docs/setup/database-setup.md](docs/setup/database-setup.md)** - Database configuration
- **[.github/workflows/SETUP_GUIDE.md](.github/workflows/SETUP_GUIDE.md)** - Complete deployment guide
- **[.github/workflows/QUICK_REFERENCE.md](.github/workflows/QUICK_REFERENCE.md)** - Daily operations

---

## 📊 Current Status

**Progress:** 9/32 tasks completed (28%)
**Remaining Work:** 23 items (~38-59 hours)

### ✅ Completed Major Features
- Direct-to-S3 upload architecture
- Rate limiting fix
- Unit test framework (16 tests)
- GitHub Actions CI/CD pipelines
- Health check endpoint
- Comprehensive logging system
- Client upload performance tracking

### 🎯 Next Priority
**Item #1: Remove Hardcoded Credentials** ⚠️ URGENT
- Security risk - 2-3 hours effort
- See [MASTER_TODO.md](MASTER_TODO.md) item #1 for checklist
- See [MASTER_PROJECT_PLAN.md](MASTER_PROJECT_PLAN.md) Sprint 1 for details

---

## 🔗 External Resources

- **GitHub Repository:** https://github.com/wtesolutions/FileUploader
- **Production URL:** https://fileuploader.wte.net (pending deployment)
- **Admin Panel:** https://fileuploader.wte.net/Admin
- **Health Check:** https://fileuploader.wte.net/Admin/HealthCheck

---

## 🚢 Deployment

### GitHub Actions CI/CD

This project includes automated deployment pipelines:

- **Stage Pipeline:** Builds and tests on `stage` branch
- **Production Pipeline:** Deploys to IIS on `main` branch with manual approval

**Complete setup guide:** [.github/workflows/SETUP_GUIDE.md](.github/workflows/SETUP_GUIDE.md)

**Quick commands:** [.github/workflows/QUICK_REFERENCE.md](.github/workflows/QUICK_REFERENCE.md)

### Manual Deployment

See archived deployment guide: `docs/archive/DEPLOYMENT.md`

---

## 🧪 Testing

Run unit tests:
```bash
cd WTEFileUploader.Tests
dotnet test
```

**Current Coverage:** 16 tests for S3Service (100% coverage)

**TODO:** Add tests for EmailService, RateLimitService, AdminAuthService (see MASTER_TODO.md)

---

## 🤝 Contributing

1. Create feature branch from `stage`
2. Make changes and test locally
3. Push and create PR to `stage` branch
4. After QA approval, merge to `main` for production deployment

---

## 📄 License

© 2025 WTE Solutions. All rights reserved.

---

## 🔗 Quick Links

- **Live Site:** https://fileuploader.wte.net
- **Admin Portal:** https://fileuploader.wte.net/Admin
- **Health Check:** https://fileuploader.wte.net/Admin/HealthCheck
- **GitHub:** https://github.com/wtesolutions/FileUploader

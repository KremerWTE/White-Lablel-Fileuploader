# Master TODO - WTE File Upload Portal

**Last Updated:** 2026-02-26
**Progress:** 20/32 completed (63%) | 12 remaining
**Current .NET Version:** 9.0
**Current Phase:** Feature-Complete v1 — Awaiting Production Deployment

---

## 🔴 CRITICAL PRIORITY

### Sprint 1: Security Fixes

- [ ] **#1** Remove hardcoded credentials ⚠️ **URGENT** (2-3 hrs)
  - [ ] Add appsettings files to .gitignore
  - [ ] Move to environment variables
  - [ ] Rotate DB password
  - [ ] Rotate AWS credentials
  - [ ] Rotate SMTP password
  - [ ] Remove from git history (BFG)
  - [ ] Update deployment docs
  - **Status:** User has requested to skip .gitignore changes for now

- [x] **#2** Remove dangerous file extensions ✅ (2026-02-26)
  - [x] Remove: `.env`, `.key`, `.pem`, `.pfx`, `.sql`, `.ini`, `.toml`
  - [x] Updated allowed extensions list in appsettings.json

---

## 🟡 HIGH PRIORITY

### Sprint 1: Reliability Improvements

- [ ] **#3** Fix email send failures (4-6 hrs)
  - [ ] Install Hangfire packages
  - [ ] Configure Hangfire in Program.cs
  - [ ] Create IBackgroundJobService
  - [ ] Update CompleteUpload to queue emails
  - [ ] Configure retry policy (3 attempts)
  - [ ] Add admin dashboard link
  - [ ] Test failure scenarios

- [ ] **#4** Fix session cookie security (1 hr)
  - [ ] HTTPS-only cookies in production
  - [ ] Add HSTS enforcement
  - [ ] Test dev (HTTP) and prod (HTTPS)
  - [ ] Update documentation

- [ ] **#5** Add Content Security Policy (2 hrs)
  - [ ] Add CSP headers to middleware
  - [ ] Test for violations
  - [ ] Adjust policy as needed
  - [ ] Document CSP configuration

- [ ] **#6** Add startup configuration validation (1.5 hrs)
  - [ ] Create validation method
  - [ ] Check all required settings
  - [ ] Fail fast with clear errors
  - [ ] Test with missing config
  - [ ] Update documentation

### Sprint 2: Data & Performance

- [ ] **#7** Add notes length validation (1 hr)
  - [ ] Server-side validation (2000 chars)
  - [ ] Update database schema
  - [ ] Client character counter
  - [ ] Test validation

- [ ] **#8** Add database connection resilience (1 hr)
  - [ ] Configure retry on failure
  - [ ] Add retry logging
  - [ ] Set command timeouts
  - [ ] Update documentation

---

## 🟢 MEDIUM PRIORITY

### Sprint 1: Quick Optimization

- [ ] **#9** Optimize token cleanup query (30 min)
  - [ ] Use ExecuteDeleteAsync
  - [ ] Add delete count logging
  - [ ] Test cleanup service

### Sprint 2: Code Quality

- [ ] **#10** Consolidate upload processing logic (3-4 hrs)
  - [ ] Create IUploadProcessingService
  - [ ] Extract shared logic to service
  - [ ] Update both upload endpoints
  - [ ] Create unit tests
  - [ ] Test both flows

- [ ] **#11** Consolidate email masking (1 hr)
  - [ ] Create EmailUtility class
  - [ ] Update all usages
  - [ ] Create unit tests
  - [ ] Verify display

- [ ] **#12** Consolidate file size formatting (1 hr)
  - [ ] Create FileUtility class
  - [ ] Update C# usages
  - [ ] Keep JavaScript separate
  - [ ] Create unit tests

- [ ] **#13** Implement PII redaction in logs (2-3 hrs)
  - [ ] Use EmailUtility.MaskEmail in logs
  - [ ] Review all logging statements
  - [ ] Update logs with masked emails
  - [ ] Document PII policy
  - [ ] Test logging

- [ ] **#14** Add composite index for OTP (30 min)
  - [ ] Create EF migration
  - [ ] Apply to databases
  - [ ] Verify query performance
  - [ ] Document index

- [ ] **#15** Update documentation versions (15 min)
  - [ ] Choose .NET version (8 or 9)
  - [ ] Update design docs
  - [ ] Update README
  - [ ] Verify package compatibility

- [ ] **#16** Multi-file upload support (8-12 hrs) ⚠️ **MAJOR FEATURE**
  - [ ] Design multi-file UI
  - [ ] Update upload.js for arrays
  - [ ] Add UploadBatchID to schema
  - [ ] Implement queue logic
  - [ ] Add bulk admin download
  - [ ] Update email notifications
  - [ ] Extensive testing
  - **Note:** Consider as separate project

---

## 🔵 LOW PRIORITY

### Sprint 3: Features

- [ ] **#17** Admin audit logging (4-6 hrs)
  - [ ] Create AdminAuditLog table
  - [ ] Create audit service
  - [ ] Log admin actions
  - [ ] Create admin audit log page
  - [ ] Add retention policy

- [ ] **#18** File content validation (3-4 hrs)
  - [ ] Install MimeDetective
  - [ ] Create IFileValidationService
  - [ ] Implement magic number validation
  - [ ] Update GetPresignedUrl endpoint
  - [ ] Test with mismatched files

- [ ] **#19** Admin session auto-refresh (2 hrs)
  - [ ] Add session renewal middleware
  - [ ] Test admin session behavior
  - [ ] Optional: "Remember Me"
  - [ ] Update documentation

- [ ] **#20** Add public health check endpoint (1-2 hrs)
  - [ ] Create /health or /api/health endpoint
  - [ ] Return JSON with application status
  - [ ] Check database connectivity
  - [ ] Check S3 connectivity
  - [ ] Add endpoint to deployment smoke tests
  - [ ] Document endpoint in API docs

### Sprint 3: UI/UX

- [ ] **#21** Add character counter for notes (30 min)
  - [ ] Update textarea HTML
  - [ ] Add JavaScript counter
  - [ ] Show warning at 90%
  - [ ] Test live updates

- [ ] **#22** Customize error and privacy pages (2 hrs)
  - [ ] Design error page with branding
  - [ ] Add support contact info
  - [ ] Write privacy policy
  - [ ] Link from footer
  - [ ] Test pages

- [ ] **#23** Add robots.txt (15 min)
  - [ ] Create robots.txt file
  - [ ] Disallow /Admin and /Api
  - [ ] Add sitemap reference
  - [ ] Test file access

### Sprint 4: Polish

- [ ] **#24** Track upload success metrics (3-4 hrs)
  - [ ] Choose metrics platform
  - [ ] Install packages if needed
  - [ ] Configure telemetry
  - [ ] Add custom events
  - [ ] Create dashboard
  - [ ] Set up alerts

- [ ] **#25** Update AWS SDK (30 min)
  - [ ] Check latest version
  - [ ] Update package
  - [ ] Review changelog
  - [ ] Test S3 operations
  - [ ] Update documentation

- [ ] **#26** Fix database password docs (15 min)
  - [ ] Update DATABASE_SETUP.md
  - [ ] Update schema.sql
  - [ ] Update README
  - [ ] Add env var setup guide

---

## ✅ COMPLETED

- [x] **#1** Direct-to-S3 upload architecture ✅ (Sessions 1-2)
- [x] **#2** Fix rate limiting bug ✅ (Session 1)
- [x] **#3** Create unit test project ✅ (Session 3 - partial)
- [x] **#4** GitHub workflow for IIS deployment ✅ (Session 3)
- [x] **#5** Health check endpoint ✅ (Session 4)
- [x] **#6** Remove unused SourceCode directory ✅ (Session 4)
- [x] **#7** Configure deployment paths and runner labels ✅ (Session 5)
- [x] **#8** Fix PowerShell compatibility for IIS modules ✅ (Session 5)
- [x] **#9** Update all documentation with D:\Websites paths ✅ (Session 5)
- [x] **#10** Remove dangerous file extensions ✅ (2026-02-26)
- [x] **#11** White-label client management system ✅ (2026-02-26)
  - Per-domain branding overrides (company name, logo, portal name, support email)
  - Per-domain operational settings (allowed extensions, max file size, notification email, rate limit)
  - Per-domain IsActive gate — inactive domains blocked at upload
  - Admin UI: create, edit, clone, deactivate clients (Admin → Domains)
  - Subdomain routing — `upload.client.com` auto-applies branding
  - 7 white-label clients pre-seeded
- [x] **#12** Admin user management UI ✅ (2026-02-26)
  - Add, activate/deactivate, remove admin accounts (Admin → Admins)
  - Self-removal and self-deactivation guards
- [x] **#13** Delete upload from admin ✅ (2026-02-26)
  - Trash button removes DB record + S3 object
- [x] **#14** Admin file download ✅ (2026-02-26)
  - Filename links + download button generate presigned S3 URLs
- [x] **#15** Per-domain rate limit ✅ (2026-02-26)
  - `MaxUploadsPerHour` on `ClientDomains`; falls back to global when null
- [x] **#16** Email template redesigns ✅ (2026-02-26)
  - Professional HTML templates for upload confirmation, sales notification, admin OTP
  - Per-client From display name in sent emails
- [x] **#17** Client stats portal ✅ (2026-02-26)
  - OTP login for any email from an active ClientDomain (`/Client/Login`)
  - Domain-scoped upload history with search and pagination (`/Client/Dashboard`)
  - Summary stats: total files, total size, first/last upload
  - Per-domain file download with IDOR protection (`/Client/DownloadFile`)
  - Logout (`/Client/Logout`)

---

## 📋 Deployment Setup TODO

### GitHub Configuration
- [x] ✅ Configure organization-level self-hosted runner (wte_apps3)
- [x] ✅ Set runner labels: `[wte_apps3]`
- [x] ✅ Update workflow to use Windows PowerShell 5.1 (`shell: powershell`)
- [ ] Add GitHub Secrets (4 required for email notifications)
  - [ ] `NOTIFICATION_EMAIL_USERNAME` (SocketLabs Server ID)
  - [ ] `NOTIFICATION_EMAIL_PASSWORD` (SMTP password)
  - [ ] `NOTIFICATION_EMAIL_FROM` (Sender email address)
  - [ ] `NOTIFICATION_EMAIL_RECIPIENTS` (Recipient emails)

### Self-Hosted Runner Setup
- [x] ✅ Install GitHub Actions runner on WTE Apps Server 3
- [x] ✅ Configure runner as Windows service
- [x] ✅ Install .NET 9.0 SDK on runner
- [x] ✅ Add labels: `wte_apps3`
- [x] ✅ Verify WebAdministration and IISAdministration modules installed
- [x] ✅ Install Web-Scripting-Tools feature

### IIS Server Configuration
- [x] ✅ Configure deployment paths: `D:\Websites\WTE_File_Uploader`
- [x] ✅ Configure backup location: `D:\Websites\Backups`
- [ ] Create IIS website: `WTE_File_Uploader`
- [ ] Create IIS application pool: `WTE_File_Uploader`
- [ ] Configure app pool (.NET CLR: No Managed Code, Pipeline: Integrated)
- [ ] Set app pool permissions on website directory
- [ ] Place production `appsettings.Production.json` with secrets
- [ ] Configure SSL certificate for https://fileuploader.wte.net

### Testing
- [ ] Test workflow manually (workflow_dispatch)
- [ ] Verify IIS modules load correctly in workflow
- [ ] Verify directory auto-creation works
- [ ] Test backup creation and retention (keeps last 5)
- [ ] Test deployment preserves appsettings.Production.json
- [ ] Test smoke tests after deployment
- [ ] Test email notifications (success/failure)

### Future Improvements
- [ ] Additional improvements on notification system
  - [ ] Add deployment duration to notification
  - [ ] Include commit message in notification
  - [ ] Add deployment history tracking
  - [ ] Configure notification formatting (HTML emails)
- [ ] Additional improvements on smoke tests
  - [ ] Add health check endpoint tests
  - [ ] Add database connectivity tests
  - [ ] Add S3 connectivity tests
  - [ ] Add more comprehensive endpoint coverage
  - [ ] Configure smoke test timeout settings

### Optional: Branch Protection
- [ ] Protect `main` branch
- [ ] Protect `stage` branch
- [ ] Configure environment approvers for production environment

---

## 📊 Summary Statistics

**Total Items:** 32 (plus 8 new items added Feb 2026)
**Completed:** 20 (63%)
**Remaining:** ~12 (37%)

**By Priority:**
- 🔴 Critical: 1 item remaining (credential security — user decision pending)
- 🟡 High: 4 items (email retry, session cookie, CSP, startup validation)
- 🟢 Medium: 5 items (code quality, DB resilience, OTP index, notes validation)
- 🔵 Low: 2 items (audit logging, file content validation)

**Recommended Focus:** Production deployment, then credential security decision

---

**Quick Links:**
- **Detailed Plans:** MASTER_PROJECT_PLAN.md
- **Deployment Setup:** .github/workflows/SETUP_GUIDE.md
- **Archived Plans:** docs/archive/

**Last Review:** 2026-01-03
**Next Review:** After deployment testing completion

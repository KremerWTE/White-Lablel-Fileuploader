# WTE File Upload Portal - Implementation Plan

**Created:** 2025-11-11
**Last Updated:** 2025-11-11
**Status:** Ready for execution
**Total Remaining Work:** ~46-66 hours (6-8 developer days)
**Completed:** 6 of 31 items (19%)
**Remaining:** 25 items (81%)

---

## 📋 Table of Contents

1. [Executive Summary](#executive-summary)
2. [Sprint Plan Overview](#sprint-plan-overview)
3. [Sprint 1: Quick Wins & High-Impact](#sprint-1-quick-wins--high-impact)
4. [Sprint 2: Code Quality & Performance](#sprint-2-code-quality--performance)
5. [Sprint 3: Features & Enhancements](#sprint-3-features--enhancements)
6. [Sprint 4: Polish & Future Improvements](#sprint-4-polish--future-improvements)
7. [Dependencies & Prerequisites](#dependencies--prerequisites)
8. [Risk Analysis](#risk-analysis)
9. [Testing Strategy](#testing-strategy)
10. [Success Metrics](#success-metrics)

---

## Executive Summary

This implementation plan outlines the remaining 25 TODO items for the WTE File Upload Portal, organized into 4 sprints over 2-3 weeks. The work is prioritized by business impact, risk reduction, and technical dependencies.

### Key Highlights

**✅ Already Completed (19%):**
- Direct-to-S3 upload architecture
- Rate limiting fix
- Unit test framework (S3Service tests)
- GitHub Actions CI/CD pipelines
- Health check endpoint
- Repository cleanup

**🎯 Immediate Focus (Sprint 1):**
- Critical security improvements (2.5-3.5 hours)
- High-impact reliability fixes (8.5-11.5 hours)
- **Total Sprint 1:** ~11-15 hours (1.5-2 days)

**📊 Effort Distribution:**
- Critical Priority: 2.5-3.5 hours (2 items)
- High Priority: 8.5-11.5 hours (5 items)
- Medium Priority: 14-19 hours (11 items)
- Low Priority: 21-32 hours (7 items)

---

## Sprint Plan Overview

| Sprint | Duration | Focus Area | Items | Effort | Priority |
|--------|----------|------------|-------|--------|----------|
| **Sprint 1** | 1.5-2 days | Quick Wins & High-Impact | 7 items | 11-15 hours | Critical/High |
| **Sprint 2** | 2-3 days | Code Quality & Performance | 8 items | 11-16 hours | High/Medium |
| **Sprint 3** | 2-3 days | Features & Enhancements | 6 items | 14-20 hours | Medium/Low |
| **Sprint 4** | 1-2 days | Polish & Future | 4 items | 10-15 hours | Low |
| **Total** | 6-10 days | Full implementation | 25 items | 46-66 hours | All |

---

## Sprint 1: Quick Wins & High-Impact

**Duration:** 1.5-2 days (11-15 hours)
**Goal:** Address critical security issues and high-impact reliability problems
**Priority:** CRITICAL & HIGH

### Items Included

#### 🔴 Critical Priority

##### 1. Remove Hardcoded Credentials from Source Control
**Item #1** | **Effort:** 2-3 hours | **Risk:** HIGH

**Tasks:**
- [ ] Add `appsettings.json` and `appsettings.*.json` to `.gitignore`
- [ ] Create `appsettings.template.json` with placeholders
- [ ] Update `Program.cs` to read from environment variables:
  ```csharp
  var config = builder.Configuration;
  config["ConnectionStrings:DefaultConnection"] =
      Environment.GetEnvironmentVariable("DB_CONNECTION_STRING")
      ?? config["ConnectionStrings:DefaultConnection"];
  config["AWS:AccessKey"] =
      Environment.GetEnvironmentVariable("AWS_ACCESS_KEY")
      ?? config["AWS:AccessKey"];
  // etc...
  ```
- [ ] Update deployment workflows to inject environment variables
- [ ] Update documentation (SETUP_GUIDE.md, README.md)
- [ ] Test locally with environment variables
- [ ] **CRITICAL:** Rotate all exposed credentials:
  - [ ] Database password (update SQL Server)
  - [ ] AWS credentials (create new IAM user)
  - [ ] SMTP password (regenerate app password)
- [ ] Use BFG Repo-Cleaner to remove credentials from git history

**Dependencies:** None
**Risk Level:** HIGH - credentials already exposed in repository
**Testing:** Verify app starts with environment variables only

---

##### 2. Remove Dangerous File Extensions
**Item #3** | **Effort:** 30 minutes | **Risk:** MEDIUM

**Tasks:**
- [ ] Review current allowed extensions in `appsettings.json`
- [ ] Remove dangerous extensions:
  - `.env`, `.key`, `.pem`, `.pfx`
  - `.sql`, `.ini`, `.toml`
  - `.exe`, `.dll`, `.bat`, `.ps1`, `.sh`
- [ ] Keep only business-required extensions:
  ```json
  "AllowedExtensions": [
    ".pdf", ".docx", ".xlsx", ".xls", ".pptx", ".ppt",
    ".jpg", ".jpeg", ".png", ".gif", ".webp", ".bmp",
    ".zip", ".7z", ".tar.gz", ".rar",
    ".txt", ".csv", ".json", ".xml",
    ".mp4", ".avi", ".mov", ".wmv"
  ]
  ```
- [ ] Update documentation with allowed extensions
- [ ] Test file upload with removed extension (should fail)

**Dependencies:** None
**Risk Level:** MEDIUM - security exposure
**Testing:** Attempt to upload .env file (should be rejected)

---

#### 🟡 High Priority

##### 3. Fix Email Send Failures (Silent Failures)
**Item #6** | **Effort:** 4-6 hours | **Risk:** HIGH

**Approach:** Implement background job queue with retry logic (Hangfire recommended)

**Tasks:**
- [ ] Install Hangfire NuGet packages:
  ```bash
  dotnet add package Hangfire.Core
  dotnet add package Hangfire.SqlServer
  dotnet add package Hangfire.AspNetCore
  ```
- [ ] Configure Hangfire in `Program.cs`:
  ```csharp
  builder.Services.AddHangfire(config => config
      .UseSqlServerStorage(builder.Configuration.GetConnectionString("DefaultConnection")));
  builder.Services.AddHangfireServer();

  app.UseHangfireDashboard("/admin/jobs"); // Admin-only dashboard
  ```
- [ ] Create `IBackgroundJobService` interface and implementation
- [ ] Update `CompleteUpload.cshtml.cs` to queue emails instead of fire-and-forget:
  ```csharp
  BackgroundJob.Enqueue<IEmailService>(x =>
      x.SendUploadConfirmationAsync(email, fileName, ...));
  BackgroundJob.Enqueue<IEmailService>(x =>
      x.SendSalesNotificationAsync(domain, email, ...));
  ```
- [ ] Configure retry policy (3 attempts, exponential backoff)
- [ ] Add admin dashboard link to view failed jobs
- [ ] Test email failure scenario (invalid SMTP credentials)
- [ ] Verify retries work correctly
- [ ] Update documentation

**Dependencies:** None
**Risk Level:** HIGH - business-critical functionality
**Testing:**
- Test successful email send
- Test failed email send (verify retry)
- Check Hangfire dashboard for job status

---

##### 4. Fix Session Cookie Security
**Item #7** | **Effort:** 1 hour | **Risk:** HIGH

**Tasks:**
- [ ] Update `Program.cs` session configuration:
  ```csharp
  options.Cookie.SecurePolicy = app.Environment.IsDevelopment()
      ? CookieSecurePolicy.SameAsRequest
      : CookieSecurePolicy.Always;
  ```
- [ ] Add HSTS enforcement in production:
  ```csharp
  if (!app.Environment.IsDevelopment())
  {
      app.UseHsts();
  }
  ```
- [ ] Ensure HTTPS redirection is active
- [ ] Test in development (HTTP should work)
- [ ] Test in production (HTTPS required)
- [ ] Update deployment documentation

**Dependencies:** None
**Risk Level:** HIGH - session hijacking vulnerability
**Testing:**
- Dev: Access via HTTP (should work)
- Prod: Access via HTTP (should redirect to HTTPS)
- Verify cookies have Secure flag in production

---

##### 5. Add Content Security Policy Headers
**Item #8** | **Effort:** 2 hours | **Risk:** MEDIUM

**Tasks:**
- [ ] Add CSP header to security middleware in `Program.cs`:
  ```csharp
  context.Response.Headers["Content-Security-Policy"] =
      "default-src 'self'; " +
      "script-src 'self' 'unsafe-inline'; " +
      "style-src 'self' 'unsafe-inline'; " +
      "img-src 'self' https://www.wte.net https://ncvets.s3.amazonaws.com; " +
      "connect-src 'self' https://ncvets.s3.amazonaws.com; " +
      "frame-ancestors 'none'; " +
      "base-uri 'self'; " +
      "form-action 'self';";
  ```
- [ ] Test application in browser developer tools
- [ ] Check for CSP violations in console
- [ ] Adjust policy if needed
- [ ] Document CSP configuration
- [ ] Add CSP reporting endpoint (optional)

**Dependencies:** None
**Risk Level:** MEDIUM - XSS protection
**Testing:**
- Open browser dev tools
- Navigate through all pages
- Verify no CSP violations
- Attempt XSS injection (should be blocked)

---

##### 6. Add Startup Configuration Validation
**Item #9** | **Effort:** 1.5 hours | **Risk:** MEDIUM

**Tasks:**
- [ ] Create validation method in `Program.cs`:
  ```csharp
  void ValidateConfiguration(IConfiguration config)
  {
      var required = new Dictionary<string, string>
      {
          ["ConnectionStrings:DefaultConnection"] = "Database connection",
          ["AWS:AccessKey"] = "AWS access key",
          ["AWS:SecretKey"] = "AWS secret key",
          ["AWS:S3:BucketName"] = "S3 bucket name",
          ["AWS:S3:Region"] = "S3 region",
          ["Email:SmtpHost"] = "SMTP host",
          ["Email:SmtpUser"] = "SMTP username",
          ["Email:SmtpPassword"] = "SMTP password",
          ["Email:FromEmail"] = "From email address",
          ["Email:SalesEmail"] = "Sales notification email"
      };

      var missing = new List<string>();
      foreach (var kvp in required)
      {
          if (string.IsNullOrEmpty(config[kvp.Key]))
          {
              missing.Add($"{kvp.Key} ({kvp.Value})");
          }
      }

      if (missing.Any())
      {
          throw new InvalidOperationException(
              $"Required configuration missing:\n- {string.Join("\n- ", missing)}");
      }

      Log.Information("Configuration validation passed");
  }
  ```
- [ ] Call validation after `app` is built
- [ ] Test with missing configuration
- [ ] Verify app fails fast with clear error
- [ ] Update documentation

**Dependencies:** Item #1 (environment variables)
**Risk Level:** MEDIUM - operational reliability
**Testing:**
- Remove one required setting
- Start app (should fail with clear message)
- Restore setting and verify app starts

---

##### 7. Optimize Token Cleanup Query
**Item #11** | **Effort:** 30 minutes | **Risk:** LOW

**Tasks:**
- [ ] Update `TokenCleanupService.cs` to use `ExecuteDeleteAsync`:
  ```csharp
  await context.AdminLoginTokens
      .Where(t => t.ExpiresAt < cutoff)
      .ExecuteDeleteAsync();
  ```
- [ ] Add logging for number of tokens deleted
- [ ] Remove the `.ToList()` and `.RemoveRange()` pattern
- [ ] Test token cleanup service
- [ ] Verify performance improvement (optional)

**Dependencies:** None
**Risk Level:** LOW - performance optimization
**Testing:**
- Create expired tokens in database
- Trigger cleanup service
- Verify tokens are deleted
- Check logs for delete count

---

### Sprint 1 Summary

**Total Effort:** 11-15 hours
**Items:** 7 (2 critical, 5 high)
**Outcome:** Critical security fixes and reliability improvements deployed

**Success Criteria:**
- ✅ No hardcoded credentials in source control
- ✅ Dangerous file extensions removed
- ✅ Email reliability improved with retry logic
- ✅ Session cookies secured for HTTPS
- ✅ CSP headers active, no violations
- ✅ Configuration validation prevents bad deployments
- ✅ Token cleanup optimized

---

## Sprint 2: Code Quality & Performance

**Duration:** 2-3 days (11-16 hours)
**Goal:** Improve code maintainability, add validation, enhance performance
**Priority:** HIGH & MEDIUM

### Items Included

#### 🟡 High Priority

##### 8. Add Server-Side Notes Length Validation
**Item #12** | **Effort:** 1 hour | **Risk:** LOW

**Tasks:**
- [ ] Add validation in `CompleteUpload.cshtml.cs`:
  ```csharp
  if (!string.IsNullOrEmpty(notes) && notes.Length > 2000)
  {
      return StatusCode(400, new {
          error = "Notes cannot exceed 2000 characters"
      });
  }
  ```
- [ ] Add same validation to `UploadFile.cshtml.cs`
- [ ] Update database schema (optional):
  ```sql
  ALTER TABLE Uploads ALTER COLUMN Notes NVARCHAR(2000);
  ```
- [ ] Add client-side character counter (UI enhancement)
- [ ] Test with >2000 character notes
- [ ] Update API documentation

**Dependencies:** None
**Risk Level:** LOW - data integrity
**Testing:** Submit notes with 2001 characters (should fail)

---

##### 9. Add Database Connection Resilience
**Item #13** | **Effort:** 1 hour | **Risk:** MEDIUM

**Tasks:**
- [ ] Update `Program.cs` DbContext configuration:
  ```csharp
  builder.Services.AddDbContext<ApplicationDbContext>(options =>
      options.UseSqlServer(
          builder.Configuration.GetConnectionString("DefaultConnection"),
          sqlOptions => {
              sqlOptions.EnableRetryOnFailure(
                  maxRetryCount: 3,
                  maxRetryDelay: TimeSpan.FromSeconds(5),
                  errorNumbersToAdd: null);
              sqlOptions.CommandTimeout(30);
          }));
  ```
- [ ] Add logging for retry attempts
- [ ] Test with database connectivity issues (optional)
- [ ] Update documentation

**Dependencies:** None
**Risk Level:** MEDIUM - availability improvement
**Testing:** Verify app handles transient database failures

---

#### 🟢 Medium Priority

##### 10. Remove Duplicate Upload Processing Logic
**Item #14** | **Effort:** 3-4 hours | **Risk:** MEDIUM

**Tasks:**
- [ ] Create `Services/IUploadProcessingService.cs`:
  ```csharp
  public interface IUploadProcessingService
  {
      Task<Upload> ProcessUploadAsync(
          string email,
          string fileName,
          string s3Path,
          long fileSize,
          string? notes,
          string ipAddress);
  }
  ```
- [ ] Create `Services/UploadProcessingService.cs`:
  - Extract domain creation logic
  - Extract upload record creation
  - Extract email queuing logic
- [ ] Register service in `Program.cs`
- [ ] Update `CompleteUpload.cshtml.cs` to use shared service
- [ ] Update `UploadFile.cshtml.cs` to use shared service
- [ ] Create unit tests for `UploadProcessingService`
- [ ] Verify both endpoints still work correctly

**Dependencies:** Item #6 (Hangfire for email queuing)
**Risk Level:** MEDIUM - refactoring existing code
**Testing:**
- Test direct-to-S3 upload flow
- Test server upload flow (deprecated endpoint)
- Verify emails are sent
- Run all unit tests

---

##### 11. Consolidate Email Masking Logic
**Item #15** | **Effort:** 1 hour | **Risk:** LOW

**Tasks:**
- [ ] Create `Utils/EmailUtility.cs`:
  ```csharp
  public static class EmailUtility
  {
      public static string MaskEmail(string email, int visibleChars = 3)
      {
          var parts = email.Split('@');
          if (parts.Length != 2) return email;

          var username = parts[0];
          var domain = parts[1];

          if (username.Length <= visibleChars)
              return $"{username[0]}***@{domain}";

          return $"{username.Substring(0, visibleChars)}***@{domain}";
      }
  }
  ```
- [ ] Update all usages:
  - `Upload.cshtml.cs:51`
  - `Dashboard.cshtml.cs:102-116`
- [ ] Create unit tests
- [ ] Verify masked emails display correctly

**Dependencies:** None
**Risk Level:** LOW - code consolidation
**Testing:** Unit tests + manual verification

---

##### 12. Consolidate File Size Formatting
**Item #16** | **Effort:** 1 hour | **Risk:** LOW

**Tasks:**
- [ ] Create `Utils/FileUtility.cs`:
  ```csharp
  public static class FileUtility
  {
      public static string FormatFileSize(long bytes)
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
- [ ] Update all C# usages:
  - `EmailService.cs:138-149`
  - `Dashboard.cshtml.cs:89-100`
- [ ] Keep JavaScript version separate (can't share)
- [ ] Create unit tests
- [ ] Verify consistent formatting

**Dependencies:** None
**Risk Level:** LOW - code consolidation
**Testing:** Unit tests for various file sizes

---

##### 13. Implement PII Redaction in Logs
**Item #18** | **Effort:** 2-3 hours | **Risk:** MEDIUM

**Tasks:**
- [ ] Option 1: Create Serilog enricher for PII redaction
- [ ] Option 2 (Recommended): Use structured logging with masked values
- [ ] Update all logging statements that log email addresses:
  ```csharp
  // Before: _logger.LogInformation("Upload completed for {Email}", email);
  // After: _logger.LogInformation("Upload completed for {UserEmail}",
  //            EmailUtility.MaskEmail(email));
  ```
- [ ] Review all logging statements in:
  - `IndexModel.cs`
  - `AdminAuthService.cs`
  - `CompleteUpload.cshtml.cs`
  - All other files
- [ ] Document PII redaction policy
- [ ] Test logging with real email addresses
- [ ] Verify logs show masked emails

**Dependencies:** Item #11 (EmailUtility.MaskEmail)
**Risk Level:** MEDIUM - compliance requirement
**Testing:** Review logs, verify no plain-text emails

---

##### 14. Add Composite Index for OTP Validation
**Item #19** | **Effort:** 30 minutes | **Risk:** LOW

**Tasks:**
- [ ] Create EF Core migration:
  ```csharp
  migrationBuilder.CreateIndex(
      name: "IX_AdminLoginTokens_AdminEmail_ExpiresAt_IsUsed",
      table: "AdminLoginTokens",
      columns: new[] { "AdminEmail", "ExpiresAt", "IsUsed" },
      filter: "[IsUsed] = 0 AND [ExpiresAt] > GETUTCDATE()");
  ```
- [ ] Apply migration to development database
- [ ] Apply migration to production database
- [ ] Verify query plan improvement (optional)
- [ ] Document index in schema

**Dependencies:** None
**Risk Level:** LOW - performance optimization
**Testing:** Verify admin OTP validation still works

---

##### 15. Update Documentation Version Numbers
**Item #20** | **Effort:** 15 minutes | **Risk:** NONE

**Tasks:**
- [ ] Choose: Stay on .NET 9.0 or downgrade to .NET 8.0 LTS
- [ ] If staying on .NET 9.0:
  - Update `docs/plans/2025-01-04-wte-file-upload-portal-design.md:27`
  - Update `README.md:30`
  - Verify all packages compatible
- [ ] If downgrading to .NET 8.0:
  - Update `WTEFileUploader.csproj`
  - Test build and run
  - Update deployment workflows
- [ ] Update deployment documentation

**Dependencies:** None
**Risk Level:** NONE - documentation only
**Testing:** Verify documentation consistency

---

### Sprint 2 Summary

**Total Effort:** 11-16 hours
**Items:** 8 (2 high, 6 medium)
**Outcome:** Cleaner codebase, better performance, improved maintainability

**Success Criteria:**
- ✅ Notes validation enforced
- ✅ Database resilience configured
- ✅ Duplicate upload logic consolidated
- ✅ Email masking and file size formatting utilities created
- ✅ PII redacted from logs
- ✅ Database indexes optimized
- ✅ Documentation up to date

---

## Sprint 3: Features & Enhancements

**Duration:** 2-3 days (14-20 hours)
**Goal:** Add new features and user experience improvements
**Priority:** MEDIUM & LOW

### Items Included

#### 🔵 Low Priority Features

##### 16. Admin Audit Logging
**Item #22** | **Effort:** 4-6 hours | **Risk:** LOW

**Tasks:**
- [ ] Create `AdminAuditLog` table:
  ```sql
  CREATE TABLE AdminAuditLog (
      LogID UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
      AdminEmail NVARCHAR(255) NOT NULL,
      Action NVARCHAR(100) NOT NULL,
      UploadID UNIQUEIDENTIFIER NULL,
      IPAddress NVARCHAR(45) NOT NULL,
      UserAgent NVARCHAR(500) NULL,
      Timestamp DATETIME NOT NULL DEFAULT GETUTCDATE(),
      FOREIGN KEY (UploadID) REFERENCES Uploads(UploadID)
  );
  CREATE INDEX IX_AdminAuditLog_AdminEmail_Timestamp
      ON AdminAuditLog(AdminEmail, Timestamp DESC);
  CREATE INDEX IX_AdminAuditLog_UploadID
      ON AdminAuditLog(UploadID);
  ```
- [ ] Create `Models/AdminAuditLog.cs`
- [ ] Update `ApplicationDbContext.cs`
- [ ] Create `Services/IAuditService.cs` and implementation
- [ ] Add audit logging to:
  - Admin login success/failure
  - File downloads
  - Search queries (optional)
- [ ] Create admin page to view audit logs
- [ ] Add retention policy (90 days)
- [ ] Test audit logging

**Dependencies:** None
**Risk Level:** LOW - new feature
**Testing:**
- Login as admin
- Download file
- Verify audit log entries created

---

##### 17. File Content Validation (Magic Numbers)
**Item #23** | **Effort:** 3-4 hours | **Risk:** LOW

**Tasks:**
- [ ] Install MimeDetective package:
  ```bash
  dotnet add package MimeDetective
  ```
- [ ] Create `Services/IFileValidationService.cs`:
  ```csharp
  public interface IFileValidationService
  {
      Task<bool> ValidateFileContentAsync(Stream fileStream, string expectedExtension);
  }
  ```
- [ ] Implement service with magic number validation
- [ ] Update `GetPresignedUrl.cshtml.cs` to validate extension
- [ ] Add validation before generating pre-signed URL
- [ ] Document supported file types with magic numbers
- [ ] Test with mismatched file content

**Dependencies:** None
**Risk Level:** LOW - security enhancement
**Testing:**
- Rename .txt file to .jpg (should fail validation)
- Upload legitimate .jpg file (should succeed)

---

##### 18. Admin Session Timeout Refresh
**Item #24** | **Effort:** 2 hours | **Risk:** LOW

**Tasks:**
- [ ] Add session renewal middleware in `Program.cs`:
  ```csharp
  app.Use(async (context, next) => {
      if (context.Request.Path.StartsWithSegments("/Admin")
          && context.Session.GetString("IsAdmin") == "true")
      {
          // Refresh session on each admin request
          context.Session.SetString("LastActivity",
              DateTime.UtcNow.ToString("O"));
      }
      await next();
  });
  ```
- [ ] Or implement "Remember Me" functionality
- [ ] Add JavaScript to warn before session expires (optional)
- [ ] Test admin session behavior
- [ ] Update documentation

**Dependencies:** None
**Risk Level:** LOW - UX improvement
**Testing:**
- Login as admin
- Wait 15 minutes while active
- Verify session doesn't expire

---

#### 🟢 UI/UX Enhancements

##### 19. Add Character Counter for Notes Field
**Item #25** | **Effort:** 30 minutes | **Risk:** NONE

**Tasks:**
- [ ] Update `Upload.cshtml` textarea:
  ```html
  <textarea id="notes" name="notes" maxlength="2000"
            class="form-control" rows="4"></textarea>
  <small id="charCount" class="form-text text-muted">
      0 / 2000 characters
  </small>
  ```
- [ ] Add JavaScript in `upload.js`:
  ```javascript
  document.getElementById('notes')?.addEventListener('input', (e) => {
      const count = e.target.value.length;
      const counter = document.getElementById('charCount');
      counter.textContent = `${count} / 2000 characters`;
      if (count > 1900) {
          counter.classList.add('text-danger');
      } else {
          counter.classList.remove('text-danger');
      }
  });
  ```
- [ ] Test character counter updates live

**Dependencies:** None
**Risk Level:** NONE - UI enhancement
**Testing:** Type in notes field, verify counter updates

---

##### 20. Customize Error and Privacy Pages
**Item #26** | **Effort:** 2 hours | **Risk:** NONE

**Tasks:**
- [ ] Design custom error page with WTE branding
- [ ] Update `Pages/Error.cshtml` with:
  - Company logo
  - Helpful error message
  - Support contact information
  - Link back to homepage
- [ ] Write privacy policy (consult legal team if needed)
- [ ] Update `Pages/Privacy.cshtml`
- [ ] Add terms of service page (optional)
- [ ] Link privacy policy from footer
- [ ] Test error page by navigating to /Error

**Dependencies:** None
**Risk Level:** NONE - branding/legal
**Testing:** Navigate to /Error and /Privacy pages

---

##### 21. Add robots.txt
**Item #27** | **Effort:** 15 minutes | **Risk:** NONE

**Tasks:**
- [ ] Create `wwwroot/robots.txt`:
  ```
  User-agent: *
  Disallow: /Admin/
  Disallow: /Api/
  Allow: /

  Sitemap: https://fileuploader.wte.net/sitemap.xml
  ```
- [ ] Test by navigating to `/robots.txt`
- [ ] Verify Google Search Console (optional)
- [ ] Document SEO configuration

**Dependencies:** None
**Risk Level:** NONE - SEO
**Testing:** Navigate to https://fileuploader.wte.net/robots.txt

---

### Sprint 3 Summary

**Total Effort:** 14-20 hours
**Items:** 6 (3 features, 3 UI/UX)
**Outcome:** Enhanced features, better UX, improved security

**Success Criteria:**
- ✅ Admin audit logging implemented
- ✅ File content validation active
- ✅ Admin sessions auto-refresh
- ✅ Notes character counter working
- ✅ Branded error/privacy pages
- ✅ robots.txt deployed

---

## Sprint 4: Polish & Future Improvements

**Duration:** 1-2 days (10-15 hours)
**Goal:** Final polish, metrics, and future-ready enhancements
**Priority:** LOW

### Items Included

##### 22. Track Upload Success Metrics
**Item #28** | **Effort:** 3-4 hours | **Risk:** LOW

**Tasks:**
- [ ] Choose metrics platform:
  - Option 1: Application Insights (if Azure)
  - Option 2: Custom metrics with database
- [ ] If using Application Insights:
  ```bash
  dotnet add package Microsoft.ApplicationInsights.AspNetCore
  ```
- [ ] Configure telemetry in `Program.cs`
- [ ] Add custom events for:
  - File uploaded
  - File downloaded
  - Admin login
  - Email sent
  - Upload failed
- [ ] Create dashboard (Power BI or App Insights)
- [ ] Set up alerts for anomalies
- [ ] Document metrics

**Dependencies:** None
**Risk Level:** LOW - observability
**Testing:** Generate events, verify metrics collected

---

##### 23. Update AWS SDK to Latest Version
**Item #29** | **Effort:** 30 minutes | **Risk:** LOW

**Tasks:**
- [ ] Check current version: `AWSSDK.S3 3.7.0`
- [ ] Check latest version on NuGet
- [ ] Update package:
  ```bash
  dotnet add package AWSSDK.S3 --version 3.7.400
  ```
- [ ] Review changelog for breaking changes
- [ ] Test S3 operations:
  - Pre-signed URL generation
  - File download
- [ ] Update documentation

**Dependencies:** None
**Risk Level:** LOW - maintenance
**Testing:** Full S3 functionality test

---

##### 24. Fix Database Password Documentation Mismatch
**Item #30** | **Effort:** 15 minutes | **Risk:** NONE

**Tasks:**
- [ ] After Item #1 (environment variables), update all documentation:
  - `DATABASE_SETUP.md`
  - `schema.sql`
  - `README.md`
- [ ] Replace password examples with:
  ```
  Password: <use environment variable DB_PASSWORD>
  ```
- [ ] Remove all hardcoded passwords from docs
- [ ] Add environment variable setup guide

**Dependencies:** Item #1 (environment variables)
**Risk Level:** NONE - documentation
**Testing:** Review all docs for password references

---

##### 25. Multi-File Upload Support (Future)
**Item #31** | **Effort:** 8-12 hours | **Risk:** HIGH

**Note:** This is a major feature, consider as separate project

**Tasks:**
- [ ] Design UI for multiple file selection
- [ ] Update `Upload.cshtml` with multi-file input
- [ ] Modify `upload.js` to handle array of files:
  - Queue files for sequential upload
  - Show progress for each file
  - Handle partial failures
- [ ] Update database schema:
  - Add `UploadBatchID` to group files
  - Track individual file status
- [ ] Update S3 upload logic for multiple files
- [ ] Add bulk download for admins (zip generation)
- [ ] Update email notifications
- [ ] Extensive testing

**Dependencies:** None (but significant work)
**Risk Level:** HIGH - major feature change
**Recommendation:** Save for future release/separate sprint

**Testing:**
- Upload multiple files
- Verify all files uploaded
- Test partial failure scenario
- Bulk download functionality

---

### Sprint 4 Summary

**Total Effort:** 10-15 hours (excluding multi-file upload)
**Items:** 4 (3 polish, 1 major future feature)
**Outcome:** Production-ready, monitored, future-proof application

**Success Criteria:**
- ✅ Metrics tracking active
- ✅ AWS SDK updated
- ✅ Documentation consistent
- ✅ (Optional) Multi-file upload planned/implemented

---

## Dependencies & Prerequisites

### Technical Prerequisites

1. **Development Environment:**
   - .NET 9.0 SDK
   - SQL Server (local or Azure)
   - AWS S3 access
   - SMTP credentials
   - Git repository access

2. **NuGet Packages to Install:**
   - `Hangfire.Core`, `Hangfire.SqlServer`, `Hangfire.AspNetCore` (Sprint 1)
   - `MimeDetective` (Sprint 3)
   - `Microsoft.ApplicationInsights.AspNetCore` (Sprint 4, optional)

3. **External Services:**
   - AWS IAM user creation (for credential rotation)
   - SMTP app password regeneration
   - GitHub Actions access

### Task Dependencies

**Critical Path:**
1. Item #1 (Credentials) → Item #9 (Startup Validation) → Item #24 (Docs)
2. Item #6 (Email Reliability) → Item #10 (Upload Processing Refactor)
3. Item #11 (Email Utility) → Item #13 (PII Redaction)

**No Dependencies:**
- Items #3, #7, #8, #11, #12, #13, #14, #15, #16, #19, #20, #22, #23, #25, #26, #27, #29, #31

---

## Risk Analysis

### High-Risk Items

| Item | Risk | Mitigation Strategy |
|------|------|---------------------|
| #1 - Remove Credentials | Data breach if delayed | **Execute immediately**. Rotate credentials ASAP. |
| #6 - Email Reliability | Complex Hangfire setup | Follow official docs. Test thoroughly. |
| #31 - Multi-File Upload | Large scope, many changes | Break into smaller tasks. Extensive testing. |

### Medium-Risk Items

| Item | Risk | Mitigation Strategy |
|------|------|---------------------|
| #7 - Session Security | May break dev environment | Test both dev and prod environments. |
| #10 - Refactor Upload Logic | Breaking existing functionality | Comprehensive regression testing. |
| #13 - Database Resilience | May mask real issues | Add detailed logging for retries. |

### Low-Risk Items

All other items have minimal risk with proper testing.

---

## Testing Strategy

### Unit Tests Required

- [ ] EmailUtility.MaskEmail (Item #11)
- [ ] FileUtility.FormatFileSize (Item #12)
- [ ] UploadProcessingService (Item #10)
- [ ] FileValidationService (Item #23)

**Target Coverage:** 80% for new services

### Integration Tests Required

- [ ] Hangfire email queue (Item #6)
- [ ] Configuration validation (Item #9)
- [ ] Database retry logic (Item #13)
- [ ] Multi-file upload (Item #31)

### Manual Testing Checklist

**After Each Sprint:**
- [ ] User upload flow (direct-to-S3)
- [ ] Admin login and dashboard
- [ ] File download
- [ ] Email notifications sent
- [ ] Session handling
- [ ] Error pages
- [ ] CSP violations check

### Regression Testing

**Critical Paths to Test:**
1. Complete upload workflow
2. Admin authentication
3. File download
4. Email delivery
5. Rate limiting

---

## Success Metrics

### Sprint 1 Success Criteria

- [ ] Zero hardcoded credentials in repository
- [ ] Zero dangerous file extensions allowed
- [ ] Email retry rate: 95%+ success rate
- [ ] Zero session hijacking vulnerabilities
- [ ] Zero CSP violations in production
- [ ] Zero production failures due to missing config
- [ ] Token cleanup: 90%+ faster

### Sprint 2 Success Criteria

- [ ] Code duplication reduced by 80+ lines
- [ ] Database resilience: Handle 3 transient failures
- [ ] PII redaction: 100% of email logs masked
- [ ] Query performance: 50%+ faster OTP validation

### Sprint 3 Success Criteria

- [ ] Audit log: 100% of admin actions tracked
- [ ] File validation: Reject 100% of mismatched content
- [ ] Admin session: No timeouts during active use
- [ ] UI enhancements: Positive user feedback

### Sprint 4 Success Criteria

- [ ] Metrics dashboard operational
- [ ] AWS SDK up to date
- [ ] Documentation 100% consistent
- [ ] (Optional) Multi-file upload working

### Overall Project Success

**Quantitative Metrics:**
- **Code Quality:** 80%+ test coverage
- **Security:** Zero critical vulnerabilities
- **Performance:** 50%+ improvement in database queries
- **Reliability:** 99%+ email delivery rate
- **Maintainability:** 100 lines of duplicate code removed

**Qualitative Metrics:**
- **User Experience:** Improved error messages and feedback
- **Developer Experience:** Cleaner, more maintainable code
- **Operations:** Better monitoring and debugging capabilities
- **Compliance:** PII properly handled in logs

---

## Appendix

### Related Documentation

- **TODO.md** - Complete TODO list with all items
- **WORKFLOW_IMPROVEMENTS.md** - CI/CD pipeline roadmap
- **SESSION_MEMORY_*.md** - Session notes and implementation details
- **IMPLEMENTATION_NOTES.md** - Technical implementation notes

### Version History

| Version | Date | Changes |
|---------|------|---------|
| 1.0 | 2025-11-11 | Initial implementation plan created |

### Contact & Support

For questions about this implementation plan:
- Review TODO.md for detailed item descriptions
- Check WORKFLOW_IMPROVEMENTS.md for CI/CD items
- Consult session memory files for historical context

---

**Document Status:** ✅ Ready for Execution
**Next Action:** Begin Sprint 1, Item #1 (Remove hardcoded credentials)
**Estimated Completion:** 2-3 weeks (6-10 developer days)


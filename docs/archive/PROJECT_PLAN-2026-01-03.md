# WTE File Upload Portal - Project Plan

**Last Updated:** 2025-11-11
**Status:** Production-Ready with Improvements Planned
**Version:** 1.1
**Completion:** 6 of 31 items (19%) | 25 items remaining (~46-66 hours)

---

## 📋 Executive Summary

The WTE File Upload Portal is a production-ready application with direct-to-S3 upload architecture, comprehensive logging, and CI/CD deployment pipelines. This plan outlines remaining improvements organized into 4 focused sprints.

### ✅ Completed Major Features
- Direct-to-S3 upload with pre-signed URLs (3x faster uploads)
- Rate limiting fix (proper slot consumption)
- Unit test framework with 16 passing tests
- GitHub Actions CI/CD for stage and production
- Health check endpoint and monitoring
- Database + file-based logging with admin viewer
- Client-side upload performance tracking
- Repository cleanup

### 🎯 Remaining Work Overview

| Priority | Items | Effort | Focus |
|----------|-------|--------|-------|
| 🔴 Critical | 2 | 2.5-3.5 hrs | Security fixes |
| 🟡 High | 5 | 8.5-11.5 hrs | Reliability improvements |
| 🟢 Medium | 11 | 14-19 hrs | Code quality & performance |
| 🔵 Low | 7 | 21-32 hrs | Features & enhancements |

**Total Remaining:** 25 items (~46-66 hours / 6-8 developer days)

---

## 🚀 Sprint Plan

### Sprint 1: Security & Reliability (1.5-2 days)
**Priority:** CRITICAL + HIGH
**Effort:** 11-15 hours
**Goal:** Fix critical security issues and improve reliability

#### Critical Items
1. **Remove Hardcoded Credentials** (2-3 hrs) 🔴
   - Move to environment variables
   - Rotate all exposed credentials (DB, AWS, SMTP)
   - Remove from git history with BFG
   - Update deployment docs

2. **Remove Dangerous File Extensions** (30 min) 🔴
   - Remove: `.env`, `.key`, `.pem`, `.pfx`, `.sql`, `.ini`
   - Keep only business-required extensions
   - Update documentation

#### High Priority Items
3. **Email Send Reliability** (4-6 hrs) 🟡
   - Implement Hangfire background jobs
   - Add retry logic (3 attempts, exponential backoff)
   - Add admin dashboard for failed jobs
   - Replace fire-and-forget pattern

4. **Session Cookie Security** (1 hr) 🟡
   - HTTPS-only cookies in production
   - Enable HSTS
   - Environment-specific configuration

5. **Content Security Policy** (2 hrs) 🟡
   - Add CSP headers
   - Test for violations
   - Document configuration

6. **Startup Configuration Validation** (1.5 hrs) 🟡
   - Validate required settings on startup
   - Fail fast with clear error messages
   - Prevent bad deployments

7. **Optimize Token Cleanup** (30 min) 🟡
   - Use `ExecuteDeleteAsync` for efficiency
   - Add logging for cleanup operations

**Success Criteria:**
- ✅ Zero hardcoded credentials in repository
- ✅ Only safe file extensions allowed
- ✅ Email delivery with 95%+ success rate
- ✅ Session cookies secured for production
- ✅ CSP active with no violations
- ✅ Config validation prevents deployment errors

---

### Sprint 2: Code Quality & Performance (2-3 days)
**Priority:** HIGH + MEDIUM
**Effort:** 11-16 hours
**Goal:** Improve maintainability and performance

#### High Priority
8. **Notes Length Validation** (1 hr) 🟡
   - Server-side validation (2000 char limit)
   - Update database schema
   - Client-side character counter

9. **Database Connection Resilience** (1 hr) 🟡
   - Enable retry on failure (3 attempts)
   - Add retry logging
   - Configure timeouts

#### Medium Priority
10. **Consolidate Upload Processing** (3-4 hrs) 🟢
    - Create `IUploadProcessingService`
    - Extract shared logic from duplicate endpoints
    - Remove ~80 lines of duplicated code
    - Add unit tests

11. **Email Masking Utility** (1 hr) 🟢
    - Create `EmailUtility.MaskEmail()`
    - Standardize masking across application
    - Add unit tests

12. **File Size Formatting Utility** (1 hr) 🟢
    - Create `FileUtility.FormatFileSize()`
    - Consolidate duplicate implementations
    - Add unit tests

13. **PII Redaction in Logs** (2-3 hrs) 🟢
    - Use masked emails in all logs
    - Review all logging statements
    - Document PII policy

14. **Composite Index for OTP** (30 min) 🟢
    - Add multi-column index for OTP queries
    - Apply migration
    - Verify performance improvement

15. **Update Documentation Versions** (15 min) 🟢
    - Decide: .NET 8.0 LTS or .NET 9.0
    - Update all documentation
    - Verify package compatibility

**Success Criteria:**
- ✅ 80+ lines of duplicate code removed
- ✅ Database handles transient failures
- ✅ 100% of email logs masked
- ✅ 50%+ faster OTP queries
- ✅ Documentation consistent

---

### Sprint 3: Features & Enhancements (2-3 days)
**Priority:** MEDIUM + LOW
**Effort:** 14-20 hours
**Goal:** Add features and improve UX

#### Features
16. **Admin Audit Logging** (4-6 hrs) 🔵
    - Create `AdminAuditLog` table
    - Track login, download, search actions
    - Admin page to view logs
    - 90-day retention policy

17. **File Content Validation** (3-4 hrs) 🔵
    - Install MimeDetective package
    - Validate magic numbers vs extension
    - Prevent file type spoofing

18. **Admin Session Auto-Refresh** (2 hrs) 🔵
    - Refresh session on activity
    - Prevent timeout during active use
    - Optional "Remember Me"

#### UI/UX
19. **Notes Character Counter** (30 min) 🔵
    - Live character count display
    - Warning at 90% capacity
    - Enforce 2000 char limit

20. **Custom Error Pages** (2 hrs) 🔵
    - Branded error page with WTE logo
    - Privacy policy page
    - Support contact information

21. **robots.txt for SEO** (15 min) 🔵
    - Disallow crawling of /Admin and /Api
    - Add sitemap reference
    - Test with Google Search Console

**Success Criteria:**
- ✅ All admin actions audited
- ✅ File type spoofing prevented
- ✅ Admins can work without timeout
- ✅ Professional error/privacy pages
- ✅ Search engines respect robots.txt

---

### Sprint 4: Polish & Future (1-2 days)
**Priority:** LOW
**Effort:** 10-15 hours
**Goal:** Final polish and future-ready improvements

22. **Upload Success Metrics** (3-4 hrs) 🔵
    - Choose platform (Application Insights or custom)
    - Track upload/download/login events
    - Create dashboard
    - Set up alerts

23. **Update AWS SDK** (30 min) 🔵
    - Upgrade from 3.7.0 to latest
    - Review changelog
    - Test S3 operations

24. **Fix Password Documentation** (15 min) 🔵
    - Remove hardcoded passwords from all docs
    - Reference environment variables
    - Add setup guide

25. **Multi-File Upload** (8-12 hrs) 🔵⚠️
    - **OPTIONAL** - Major feature
    - Queue multiple files
    - Track individual progress
    - Bulk admin download
    - **Recommendation:** Separate project

**Success Criteria:**
- ✅ Metrics dashboard operational
- ✅ AWS SDK up to date
- ✅ Documentation clean
- ✅ (Optional) Multi-file upload working

---

## 📊 Deployment Setup Status

### ✅ Completed
- GitHub workflows created (stage + production)
- Self-hosted runner instructions documented
- Unit tests integrated in CI/CD
- Manual approval gates configured
- Comprehensive setup documentation

### ❌ Requires Setup (User Action)

**1. GitHub Secrets** (5 min)
- `IIS_SERVER_HOST` - IIS server hostname/IP
- `IIS_DEPLOY_USERNAME` - Deployment user
- `IIS_DEPLOY_PASSWORD` - Deployment password
- `IIS_SITE_NAME` - IIS website name

**2. Self-Hosted Runner** (30-60 min)
- Install runner on IIS server
- Configure as Windows service
- Install .NET 9.0 SDK
- Add labels: `self-hosted`, `windows`, `production`

**3. IIS Server Configuration** (30-45 min)
- Install Web Deploy (MSDeploy)
- Enable Web Management Service
- Create IIS website
- Configure deployment user permissions
- Open firewall port 8172

**4. Branch Protection** (10 min) - Optional
- Protect `main` branch (require reviews + tests)
- Protect `stage` branch
- Configure environment approvers

**Total Setup Time:** ~1.5-2.5 hours

**Documentation:** See `.github/workflows/SETUP_GUIDE.md`

---

## 🎯 Implementation Priority Recommendations

### Immediate (This Week)
1. **Item #1: Remove Hardcoded Credentials** ⚠️ URGENT
   - Security risk - credentials already exposed
   - Rotate all credentials immediately
   - 2-3 hours effort

2. **Item #3: Remove Dangerous Extensions** ⚠️ HIGH RISK
   - Security exposure
   - 30 minutes effort

### This Sprint (Next 2 Weeks)
- Complete Sprint 1 (Security & Reliability)
- Start Sprint 2 (Code Quality)

### Next Sprint (Weeks 3-4)
- Complete Sprint 2
- Sprint 3 (Features & Enhancements)

### Backlog (Future)
- Sprint 4 items
- Multi-file upload (if needed)
- Additional features based on user feedback

---

## 📦 Dependencies & Prerequisites

### External Services Required
- AWS IAM user creation (credential rotation)
- SMTP app password regeneration
- GitHub Actions access
- SQL Server access

### NuGet Packages to Install
- **Sprint 1:**
  - `Hangfire.Core` (email reliability)
  - `Hangfire.SqlServer`
  - `Hangfire.AspNetCore`

- **Sprint 3:**
  - `MimeDetective` (file validation)

- **Sprint 4:**
  - `Microsoft.ApplicationInsights.AspNetCore` (optional)

### Task Dependencies
1. Item #1 → Item #9 → Item #24 (credentials → validation → docs)
2. Item #6 → Item #10 (email → upload refactor)
3. Item #11 → Item #13 (utility → PII redaction)

---

## ⚠️ Risk Analysis

### High-Risk Items
| Item | Risk | Mitigation |
|------|------|------------|
| #1 - Credentials | Data breach | **Execute immediately**, rotate all credentials |
| #6 - Email Reliability | Complex setup | Follow Hangfire docs, test thoroughly |
| #25 - Multi-File Upload | Large scope | Break into phases, extensive testing |

### Medium-Risk Items
| Item | Risk | Mitigation |
|------|------|------------|
| #7 - Session Security | Break dev environment | Test both dev and prod |
| #10 - Upload Refactor | Breaking changes | Regression testing |
| #13 - DB Resilience | May mask real issues | Detailed retry logging |

---

## ✅ Testing Strategy

### Unit Tests Required (Target: 80% coverage)
- [x] S3Service (16 tests) - **COMPLETED**
- [ ] EmailUtility.MaskEmail
- [ ] FileUtility.FormatFileSize
- [ ] UploadProcessingService
- [ ] FileValidationService

### Integration Tests
- [ ] Hangfire email queue with retries
- [ ] Configuration validation
- [ ] Database retry logic
- [ ] Multi-file upload workflow

### Manual Test Checklist (Run after each sprint)
- [ ] User upload flow (direct-to-S3)
- [ ] Admin login and dashboard
- [ ] File download
- [ ] Email notifications
- [ ] Session handling
- [ ] Error pages
- [ ] CSP violations check

---

## 📈 Success Metrics

### Quantitative Goals
- **Security:** Zero critical vulnerabilities
- **Code Quality:** 80%+ test coverage
- **Performance:** 50%+ faster database queries
- **Reliability:** 99%+ email delivery rate
- **Maintainability:** 100+ lines of duplicate code removed

### Qualitative Goals
- **User Experience:** Clear error messages and feedback
- **Developer Experience:** Clean, maintainable codebase
- **Operations:** Better monitoring and debugging
- **Compliance:** Proper PII handling in logs

---

## 📚 Related Documentation

- **TODO.md** - Simple checklist of all remaining items
- **.github/workflows/SETUP_GUIDE.md** - Complete deployment setup
- **.github/workflows/QUICK_REFERENCE.md** - Daily operations
- **docs/archive/** - Historical planning documents

---

## 🎁 Recent Achievements (2025-11-11)

### Session 4 Highlights
- ✅ Comprehensive log viewer with database + file support
- ✅ Intelligent log categorization (Upload, S3, Email, etc.)
- ✅ Structured property parsing and display
- ✅ Client-side upload timing metrics
- ✅ Admin /Admin landing page redirect
- ✅ Repository cleanup (removed 9.7 MB unused files)

### Architecture Transformation
- **Before:** Client → Server (processes 5GB) → S3
- **After:** Client → Server (metadata only) → S3 (direct upload)
- **Impact:** 3x faster uploads, zero server bandwidth usage

---

**Document Version:** 1.1
**Last Updated:** 2025-11-11
**Next Review:** After Sprint 1 completion
**Status:** ✅ Ready for Execution

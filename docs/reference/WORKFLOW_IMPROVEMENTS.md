# GitHub Workflows - Improvement Roadmap

**Created:** 2025-11-11
**Status:** Planning Phase
**Current Workflows:** Stage Build/Test + Production Deployment
**Total Items:** 28 improvements identified

---

## 📊 Summary Statistics

**Total Items:** 28
**Completed:** 3 ✅
**Remaining:** 25

**By Priority:**
- 🔴 High Priority (Quick Wins): 6 items (8 original, 2 completed: #2, #3)
- 🟡 Medium Priority (Quality): 10 items
- 🟢 Low Priority (Nice to Have): 9 items (10 original, 1 completed: #20)

**By Category:**
- Performance: 4 items
- Testing: 6 items
- Security: 4 items
- Deployment: 6 items
- Notifications: 3 items
- Documentation: 3 items
- CI/CD Best Practices: 2 items

**Estimated Total Effort:** 3-4 weeks (1 developer)

---

## 🔴 HIGH PRIORITY - Quick Wins (Sprint 1)

### 1. **Add NuGet Package Caching**
**Severity:** HIGH
**Effort:** 30 minutes
**Location:** Both workflow files
**Sprint:** Sprint 1 - Week 1

**Issue:**
Every build downloads all NuGet packages from scratch, wasting 30-60 seconds per build.

**Implementation:**
```yaml
- name: Setup .NET
  uses: actions/setup-dotnet@v4
  with:
    dotnet-version: '9.0.x'
    cache: true  # Enable built-in caching

# OR for more control:
- name: Cache NuGet packages
  uses: actions/cache@v4
  with:
    path: ~/.nuget/packages
    key: ${{ runner.os }}-nuget-${{ hashFiles('**/*.csproj') }}
    restore-keys: |
      ${{ runner.os }}-nuget-
```

**Benefits:**
- 30-50% faster builds
- Reduced GitHub Actions minutes consumption
- Faster feedback for developers

**Files to Modify:**
- `.github/workflows/stage-build-test.yml` (line 26-28)
- `.github/workflows/deploy-to-iis.yml` (line 24-27)

---

### 2. ~~**Improve Smoke Tests with Multiple Endpoints**~~ ✅ COMPLETED
**Severity:** HIGH
**Status:** ✅ **COMPLETED** (2025-11-11)
**Effort:** 2 hours (actual: 1.5 hours)
**Location:** `.github/workflows/deploy-to-iis.yml`
**Sprint:** Sprint 1 - Week 1 → **Completed in Session 4**

**Issue (Original):**
Currently only tests homepage. Doesn't verify critical functionality like:
- Upload page accessibility
- API endpoints working
- Admin login page
- Database connectivity

**Implementation Completed:**
```yaml
- name: Comprehensive smoke tests
  continue-on-error: false  # Fail deployment if smoke tests fail
  run: |
    $baseUrl = "https://fileuploader.wte.net"
    $tests = @(
      @{ Name = "Homepage"; Url = "$baseUrl/"; ExpectedStatus = 200 }
      @{ Name = "Upload Page"; Url = "$baseUrl/Upload"; ExpectedStatus = 200 }
      @{ Name = "Admin Login"; Url = "$baseUrl/Admin/Login"; ExpectedStatus = 200 }
      @{ Name = "API Health"; Url = "$baseUrl/Api/Health"; ExpectedStatus = 200 }
    )

    $failed = 0
    foreach ($test in $tests) {
      try {
        $response = Invoke-WebRequest -Uri $test.Url -UseBasicParsing -TimeoutSec 10
        if ($response.StatusCode -eq $test.ExpectedStatus) {
          echo "✅ $($test.Name): PASSED"
        } else {
          echo "❌ $($test.Name): FAILED (Status: $($response.StatusCode))"
          $failed++
        }
      } catch {
        echo "❌ $($test.Name): FAILED (Error: $_)"
        $failed++
      }
    }

    if ($failed -gt 0) {
      echo "::error::$failed smoke test(s) failed"
      exit 1
    }
```

**Benefits:**
- Catch deployment issues immediately
- Verify critical functionality
- Prevent broken deployments

**Smoke Tests Now Include:**
✅ Homepage (`/`) - Verifies site is accessible
✅ Upload Page (`/Upload`) - Verifies main functionality page works
✅ Admin Login Page (`/Admin/Login`) - Verifies admin portal accessible
✅ Health Endpoint (`/health`) - Verifies database, S3, and SMTP config

**Features Implemented:**
- Comprehensive 4-endpoint smoke test suite
- Detailed pass/fail reporting in GitHub Step Summary
- Individual test results with error messages
- Deployment fails if any smoke test fails (prevents broken deployments)
- Clear success/failure notifications
- Test results logged to workflow output

**Files Modified:**
- `.github/workflows/deploy-to-iis.yml` (post-deployment verification)

---

### 3. ~~**Add Health Check Endpoint**~~ ✅ COMPLETED
**Severity:** HIGH
**Status:** ✅ **COMPLETED** (2025-11-11)
**Effort:** 1.5 hours (actual: 1 hour)
**Location:** Application code + workflow
**Sprint:** Sprint 1 - Week 1 → **Completed in Session 4**

**Issue (Original):**
No `/health` endpoint for monitoring. Smoke tests use homepage which may load even if app is broken.

**Implementation:**

**Step 1: Create health check endpoint**
```csharp
// Program.cs - Add health checks
builder.Services.AddHealthChecks()
    .AddDbContextCheck<ApplicationDbContext>("database")
    .AddCheck("s3-connectivity", () => {
        // Quick S3 check
        return HealthCheckResult.Healthy("S3 accessible");
    });

app.MapHealthChecks("/health");
```

**Step 2: Update workflow**
```yaml
- name: Health check
  run: |
    $response = Invoke-WebRequest -Uri "https://fileuploader.wte.net/health" -UseBasicParsing
    $health = $response.Content | ConvertFrom-Json

    if ($health.status -eq "Healthy") {
      echo "✅ Health check passed"
    } else {
      echo "::error::Health check failed: $($health.status)"
      exit 1
    }
```

**Benefits:**
- Proper application health monitoring
- Verifies database connectivity
- Verifies S3 connectivity
- Standard monitoring endpoint

**Implementation Completed:**

**Added to Program.cs:**
```csharp
// Add health checks service
builder.Services.AddHealthChecks()
    .AddDbContextCheck<ApplicationDbContext>("database")
    .AddCheck("s3-connectivity", () => {
        // Verify S3 configuration present
        var awsAccessKey = builder.Configuration["AWS:AccessKey"];
        var awsSecretKey = builder.Configuration["AWS:SecretKey"];
        var bucketName = builder.Configuration["AWS:S3:BucketName"];

        if (string.IsNullOrEmpty(awsAccessKey) || ...) {
            return HealthCheckResult.Degraded("S3 configuration incomplete");
        }
        return HealthCheckResult.Healthy("S3 configuration present");
    })
    .AddCheck("smtp-configuration", () => {
        // Verify SMTP configuration present
        ...
    });

// Map health check endpoint
app.MapHealthChecks("/health");
```

**Health Checks Included:**
✅ **Database** - Verifies EF Core DbContext can connect to SQL Server
✅ **S3 Configuration** - Verifies AWS credentials and bucket name configured
✅ **SMTP Configuration** - Verifies email settings configured

**Endpoint Response:**
- URL: `https://fileuploader.wte.net/health`
- Returns: JSON with status: `Healthy`, `Degraded`, or `Unhealthy`
- Status Code: 200 (Healthy), 503 (Unhealthy/Degraded)

**NuGet Package Added:**
- `Microsoft.Extensions.Diagnostics.HealthChecks.EntityFrameworkCore` v9.0.0

**Files Modified:**
- `WTEFileUploader/Program.cs` (added health checks)
- `WTEFileUploader/WTEFileUploader.csproj` (added package reference)
- `.github/workflows/deploy-to-iis.yml` (smoke tests now use health endpoint)

**Benefits Achieved:**
✅ Professional monitoring endpoint
✅ Early detection of infrastructure issues
✅ Standard endpoint for monitoring tools
✅ More reliable deployment verification
✅ Can be used by external monitoring services

**References:**
- Related to TODO.md Item #17: Add Health Check Endpoint
- Integrated into improved smoke tests (Item #2)

---

### 4. **Add Build Logs as Artifacts**
**Severity:** MEDIUM
**Effort:** 30 minutes
**Location:** Both workflow files
**Sprint:** Sprint 1 - Week 1

**Issue:**
Build logs disappear after 90 days. Hard to debug historical issues.

**Implementation:**
```yaml
- name: Build solution
  run: dotnet build --configuration Release --no-restore > build.log 2>&1
  continue-on-error: true

- name: Upload build logs
  if: always()
  uses: actions/upload-artifact@v4
  with:
    name: build-logs
    path: build.log
    retention-days: 30
```

**Benefits:**
- Easier debugging of build failures
- Historical build analysis
- Compliance/audit trail

**Files to Modify:**
- `.github/workflows/stage-build-test.yml`
- `.github/workflows/deploy-to-iis.yml`

---

### 5. **Add Deployment Summary with Metrics**
**Severity:** MEDIUM
**Effort:** 1 hour
**Location:** `.github/workflows/deploy-to-iis.yml`
**Sprint:** Sprint 1 - Week 1

**Issue:**
Current summaries lack important metrics like build time, test count, deployment duration.

**Implementation:**
```yaml
- name: Enhanced deployment summary
  if: always()
  run: |
    $duration = (Get-Date) - $startTime  # Track start time earlier

    echo "## 📊 Deployment Summary" >> $GITHUB_STEP_SUMMARY
    echo "" >> $GITHUB_STEP_SUMMARY
    echo "### Metrics" >> $GITHUB_STEP_SUMMARY
    echo "- **Total Duration:** $($duration.Minutes)m $($duration.Seconds)s" >> $GITHUB_STEP_SUMMARY
    echo "- **Build Time:** [Build duration]" >> $GITHUB_STEP_SUMMARY
    echo "- **Tests Executed:** 16 tests" >> $GITHUB_STEP_SUMMARY
    echo "- **Tests Passed:** 16 / 16" >> $GITHUB_STEP_SUMMARY
    echo "- **Deployment Status:** ✅ Success" >> $GITHUB_STEP_SUMMARY
    echo "" >> $GITHUB_STEP_SUMMARY
    echo "### Deployment Details" >> $GITHUB_STEP_SUMMARY
    echo "- **Commit:** [${{ github.sha }}](${{ github.server_url }}/${{ github.repository }}/commit/${{ github.sha }})" >> $GITHUB_STEP_SUMMARY
    echo "- **Deployed By:** @${{ github.actor }}" >> $GITHUB_STEP_SUMMARY
    echo "- **Environment:** Production" >> $GITHUB_STEP_SUMMARY
    echo "- **Timestamp:** $(Get-Date -Format 'yyyy-MM-dd HH:mm:ss UTC')" >> $GITHUB_STEP_SUMMARY
```

**Benefits:**
- Better visibility into deployment performance
- Easier tracking of deployment trends
- Professional deployment reports

**Files to Modify:**
- `.github/workflows/deploy-to-iis.yml` (lines 148-154)

---

### 6. **Environment Variables for Configuration**
**Severity:** HIGH
**Effort:** 45 minutes
**Location:** `.github/workflows/deploy-to-iis.yml`
**Sprint:** Sprint 1 - Week 1

**Issue:**
Hardcoded URLs (`https://fileuploader.wte.net`) make workflow less reusable.

**Implementation:**
```yaml
env:
  PRODUCTION_URL: https://fileuploader.wte.net
  HEALTH_CHECK_TIMEOUT: 30
  SMOKE_TEST_TIMEOUT: 10
  APP_STARTUP_DELAY: 30

jobs:
  deploy-to-iis:
    environment: production
    env:
      DEPLOYMENT_ENV: production
```

**Benefits:**
- Easier to update URLs
- Reusable across environments
- Better configuration management

**Files to Modify:**
- `.github/workflows/deploy-to-iis.yml` (add env section, update references)

---

### 7. **Add Notification on Success**
**Severity:** MEDIUM
**Effort:** 30 minutes
**Location:** `.github/workflows/deploy-to-iis.yml`
**Sprint:** Sprint 1 - Week 1

**Issue:**
Only notifies on failure. Success notifications help track deployments.

**Implementation:**
```yaml
- name: Deployment success notification
  if: success()
  run: |
    echo "::notice::🚀 Production deployment completed successfully!"
    echo "::notice::Deployed commit: ${{ github.sha }}"
    echo "::notice::Deployed by: ${{ github.actor }}"
    echo "::notice::URL: https://fileuploader.wte.net"
```

**Benefits:**
- Visibility for successful deployments
- Easier tracking in GitHub notifications
- Team awareness

**Files to Modify:**
- `.github/workflows/deploy-to-iis.yml` (enhance lines 91-97)

---

### 8. **Add Test Coverage Threshold Check**
**Severity:** MEDIUM
**Effort:** 1 hour
**Location:** Both workflow files
**Sprint:** Sprint 1 - Week 2

**Issue:**
No visibility into test coverage. Code coverage could decrease without notice.

**Implementation:**
```yaml
- name: Run tests with coverage
  run: dotnet test --configuration Release --no-build --collect:"XPlat Code Coverage" --logger "trx;LogFileName=test-results.trx"

- name: Check coverage threshold
  run: |
    dotnet tool install -g dotnet-reportgenerator-globaltool
    reportgenerator -reports:**/coverage.cobertura.xml -targetdir:./coverage -reporttypes:TextSummary

    $coverage = Get-Content ./coverage/Summary.txt | Select-String "Line coverage:"
    $percentage = [regex]::Match($coverage, "\d+\.\d+").Value

    echo "Current coverage: $percentage%"

    if ([double]$percentage -lt 50.0) {
      echo "::error::Coverage ($percentage%) is below threshold (50%)"
      exit 1
    }
```

**Benefits:**
- Ensure code quality
- Prevent coverage regression
- Visibility in PR reviews

**Files to Modify:**
- `.github/workflows/stage-build-test.yml`
- `.github/workflows/deploy-to-iis.yml`

---

## 🟡 MEDIUM PRIORITY - Quality Improvements (Sprint 2)

### 9. **Add Code Coverage Reporting**
**Severity:** MEDIUM
**Effort:** 2 hours
**Location:** Both workflow files
**Sprint:** Sprint 2 - Week 2

**Issue:**
No code coverage metrics visible in PRs or builds.

**Implementation:**
```yaml
- name: Generate coverage report
  run: |
    dotnet test --collect:"XPlat Code Coverage" --results-directory ./coverage
    dotnet tool install -g dotnet-reportgenerator-globaltool
    reportgenerator -reports:./coverage/**/coverage.cobertura.xml -targetdir:./coverage-report -reporttypes:'Html;MarkdownSummary'

- name: Upload coverage report
  uses: actions/upload-artifact@v4
  with:
    name: coverage-report
    path: ./coverage-report

- name: Comment coverage on PR
  if: github.event_name == 'pull_request'
  uses: marocchino/sticky-pull-request-comment@v2
  with:
    path: ./coverage-report/Summary.md
```

**Benefits:**
- Visual coverage reports in PRs
- Track coverage trends over time
- Identify untested code

**Estimated Coverage Impact:**
- Current: ~15% (16 S3Service tests only)
- Target: 70%+ overall

---

### 10. **Add .NET Code Analysis**
**Severity:** MEDIUM
**Effort:** 1.5 hours
**Location:** Both workflow files
**Sprint:** Sprint 2 - Week 2

**Issue:**
No static code analysis for security, performance, best practices.

**Implementation:**
```yaml
- name: Enable .NET analyzers
  run: |
    # Add to .csproj or Directory.Build.props
    # <EnableNETAnalyzers>true</EnableNETAnalyzers>
    # <AnalysisMode>All</AnalysisMode>
    # <EnforceCodeStyleInBuild>true</EnforceCodeStyleInBuild>

- name: Run code analysis
  run: dotnet build --configuration Release /p:TreatWarningsAsErrors=true

- name: Upload SARIF results
  uses: github/codeql-action/upload-sarif@v3
  with:
    sarif_file: results.sarif
```

**Benefits:**
- Catch security issues (SQL injection, XSS, etc.)
- Performance improvements
- Code style consistency
- Best practices enforcement

**Files to Modify:**
- `WTEFileUploader/WTEFileUploader.csproj` (enable analyzers)
- `.github/workflows/stage-build-test.yml`

---

### 11. **Add Dependency Vulnerability Scanning**
**Severity:** MEDIUM
**Effort:** 1 hour
**Location:** New workflow file
**Sprint:** Sprint 2 - Week 2

**Issue:**
No scanning for vulnerable NuGet packages.

**Implementation:**
```yaml
name: Dependency Scanning

on:
  schedule:
    - cron: '0 0 * * 1'  # Weekly on Monday
  workflow_dispatch:

jobs:
  scan:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v4

      - name: Run dependency check
        uses: dependency-check/Dependency-Check_Action@main
        with:
          project: 'WTEFileUploader'
          path: '.'
          format: 'HTML'

      - name: Upload results
        uses: actions/upload-artifact@v4
        with:
          name: dependency-check-report
          path: reports
```

**Benefits:**
- Identify vulnerable dependencies
- Automated security monitoring
- Compliance requirements

**Files to Create:**
- `.github/workflows/dependency-scan.yml`

**Alternative:** Use GitHub Dependabot (easier setup)

---

### 12. **Add Integration Tests to Pipeline**
**Severity:** MEDIUM
**Effort:** 3 hours (assumes integration tests exist)
**Location:** Both workflow files
**Sprint:** Sprint 2 - Week 3

**Issue:**
Only unit tests run. Integration tests (if they exist) not automated.

**Implementation:**
```yaml
- name: Run integration tests
  run: dotnet test --filter "Category=Integration" --configuration Release --logger "trx;LogFileName=integration-results.trx"
  env:
    ConnectionStrings__DefaultConnection: ${{ secrets.TEST_DB_CONNECTION }}
    AWS__AccessKey: ${{ secrets.TEST_AWS_KEY }}
    AWS__SecretKey: ${{ secrets.TEST_AWS_SECRET }}

- name: Publish integration test results
  uses: dorny/test-reporter@v1
  if: success() || failure()
  with:
    name: Integration Test Results
    path: '**/integration-results.trx'
    reporter: dotnet-trx
```

**Benefits:**
- Test full application flow
- Database integration validation
- S3 integration validation

**Prerequisites:**
- Create integration test project
- Set up test database
- Configure test AWS credentials

---

### 13. **Add Database Migration Verification**
**Severity:** MEDIUM
**Effort:** 2 hours
**Location:** `.github/workflows/deploy-to-iis.yml`
**Sprint:** Sprint 2 - Week 3

**Issue:**
No verification that database migrations will succeed before deployment.

**Implementation:**
```yaml
- name: Generate migration script
  run: |
    dotnet tool install -g dotnet-ef
    dotnet ef migrations script --idempotent --output migration.sql --project WTEFileUploader

- name: Validate migration script
  run: |
    # Check script size, syntax, etc.
    if (!(Test-Path migration.sql)) {
      echo "::error::Migration script not generated"
      exit 1
    }

    $size = (Get-Item migration.sql).Length
    echo "Migration script size: $size bytes"

- name: Upload migration script
  uses: actions/upload-artifact@v4
  with:
    name: database-migration
    path: migration.sql
```

**Benefits:**
- Catch migration errors before production
- Review migration changes
- Rollback capability

**Files to Modify:**
- `.github/workflows/deploy-to-iis.yml` (add before deployment)

---

### 14. **Add API Endpoint Tests**
**Severity:** MEDIUM
**Effort:** 2.5 hours
**Location:** Post-deployment verification
**Sprint:** Sprint 2 - Week 3

**Issue:**
No automated testing of API endpoints after deployment.

**Implementation:**
```yaml
- name: API endpoint tests
  run: |
    $baseUrl = "https://fileuploader.wte.net"

    # Test GetPresignedUrl API
    $body = @{
      fileName = "test.pdf"
      contentType = "application/pdf"
    } | ConvertTo-Json

    $response = Invoke-RestMethod -Uri "$baseUrl/Api/GetPresignedUrl" `
      -Method POST `
      -Body $body `
      -ContentType "application/json" `
      -SessionVariable session

    if ($response.uploadUrl) {
      echo "✅ GetPresignedUrl API: PASSED"
    } else {
      echo "::error::GetPresignedUrl API: FAILED"
      exit 1
    }

    # Add more API tests...
```

**Benefits:**
- Verify API functionality
- Catch breaking changes
- Integration validation

**Files to Modify:**
- `.github/workflows/deploy-to-iis.yml` (post-deployment)

---

### 15. **Add Rollback Capability**
**Severity:** HIGH
**Effort:** 3 hours
**Location:** New workflow file
**Sprint:** Sprint 2 - Week 3

**Issue:**
No automated rollback if deployment fails smoke tests.

**Implementation:**
```yaml
- name: Save current deployment
  run: |
    # Backup current deployment before new deployment
    # Option 1: Use Web Deploy backup feature
    # Option 2: Copy files to backup location
    # Option 3: Use IIS deployment slots

- name: Rollback on failure
  if: failure()
  run: |
    echo "::error::Deployment failed, initiating rollback..."
    # Restore previous deployment
    # Restart application pool
    echo "::notice::Rollback completed"
```

**Alternative Implementation: Blue/Green Deployment**
```yaml
- name: Deploy to green slot
  run: |
    # Deploy to inactive slot

- name: Smoke test green slot
  run: |
    # Test green slot

- name: Swap slots
  if: success()
  run: |
    # Swap blue and green slots
```

**Benefits:**
- Zero-downtime deployments
- Automatic rollback on failure
- Safer production deployments

**Files to Create:**
- `.github/workflows/rollback.yml` (manual trigger)
- Enhance `.github/workflows/deploy-to-iis.yml`

---

### 16. **Add Database Backup Before Deployment**
**Severity:** HIGH
**Effort:** 2 hours
**Location:** `.github/workflows/deploy-to-iis.yml`
**Sprint:** Sprint 2 - Week 3

**Issue:**
No database backup before deployment. Data loss risk if migration fails.

**Implementation:**
```yaml
- name: Backup database
  run: |
    $timestamp = Get-Date -Format "yyyyMMdd-HHmmss"
    $backupFile = "backup-$timestamp.bak"

    # Using SQL Server backup
    sqlcmd -S ${{ secrets.DB_SERVER }} `
      -U ${{ secrets.DB_USER }} `
      -P ${{ secrets.DB_PASSWORD }} `
      -Q "BACKUP DATABASE [FileUploader] TO DISK='$backupFile' WITH INIT"

    echo "Database backed up to: $backupFile"
    echo "BACKUP_FILE=$backupFile" >> $GITHUB_ENV

- name: Upload backup artifact
  uses: actions/upload-artifact@v4
  with:
    name: database-backup
    path: ${{ env.BACKUP_FILE }}
    retention-days: 30
```

**Benefits:**
- Data protection
- Quick recovery from failed migrations
- Compliance requirements

**Files to Modify:**
- `.github/workflows/deploy-to-iis.yml` (before deployment)

**Security Note:** Ensure backup artifacts are encrypted/protected

---

### 17. **Add Configuration Validation**
**Severity:** MEDIUM
**Effort:** 1.5 hours
**Location:** `.github/workflows/deploy-to-iis.yml`
**Sprint:** Sprint 2 - Week 4

**Issue:**
No validation that required configuration exists before deployment.

**Implementation:**
```yaml
- name: Validate configuration
  run: |
    # Check appsettings.json exists in publish folder
    if (!(Test-Path "./publish/appsettings.json")) {
      echo "::error::appsettings.json not found"
      exit 1
    }

    # Validate required settings (without exposing secrets)
    $config = Get-Content "./publish/appsettings.json" | ConvertFrom-Json

    $required = @(
      "ConnectionStrings.DefaultConnection",
      "AWS.AccessKey",
      "AWS.SecretKey",
      "Email.SmtpHost"
    )

    foreach ($key in $required) {
      # Check if key path exists (don't print value)
      if (!$config.$key) {
        echo "::error::Required configuration missing: $key"
        exit 1
      }
    }

    echo "✅ Configuration validation passed"
```

**Benefits:**
- Catch configuration errors before deployment
- Prevent runtime failures
- Better error messages

**Files to Modify:**
- `.github/workflows/deploy-to-iis.yml` (before deployment)

---

### 18. **Add Performance Benchmarks**
**Severity:** LOW
**Effort:** 3 hours
**Location:** New workflow
**Sprint:** Sprint 2 - Week 4

**Issue:**
No performance regression detection. Changes could slow down application.

**Implementation:**
```yaml
- name: Run benchmarks
  run: |
    dotnet run --project WTEFileUploader.Benchmarks -c Release

- name: Compare with baseline
  run: |
    # Compare current results with baseline
    # Fail if performance regressed > 10%
```

**Benefits:**
- Detect performance regressions
- Track performance over time
- Optimize hot paths

**Prerequisites:**
- Create benchmark project using BenchmarkDotNet
- Establish baseline performance

---

## 🟢 LOW PRIORITY - Nice to Have (Sprint 3+)

### 19. **Add Slack/Teams Notifications**
**Severity:** LOW
**Effort:** 1 hour
**Location:** Both workflow files
**Sprint:** Sprint 3 - Week 5

**Issue:**
Team not notified of deployments outside GitHub.

**Implementation:**
```yaml
- name: Notify Slack
  if: always()
  uses: slackapi/slack-github-action@v1
  with:
    webhook-url: ${{ secrets.SLACK_WEBHOOK_URL }}
    payload: |
      {
        "text": "Deployment to production",
        "blocks": [
          {
            "type": "section",
            "text": {
              "type": "mrkdwn",
              "text": "*Deployment Status:* ${{ job.status }}\n*Deployed by:* ${{ github.actor }}\n*Commit:* <${{ github.server_url }}/${{ github.repository }}/commit/${{ github.sha }}|${{ github.sha }}>"
            }
          }
        ]
      }
```

**Benefits:**
- Team awareness
- Centralized notifications
- Integration with existing tools

**Files to Modify:**
- `.github/workflows/deploy-to-iis.yml`
- Add secret: `SLACK_WEBHOOK_URL`

---

### 20. ~~**Add Email Notifications**~~ ✅ COMPLETED
**Severity:** LOW
**Status:** ✅ **COMPLETED** (2025-11-11)
**Effort:** 45 minutes (actual: 1.5 hours with documentation)
**Location:** Both workflow files
**Sprint:** Sprint 3 - Week 5 → **Completed Early in Session 4**

**Implementation Completed:**

**Files Modified:**
- `.github/workflows/stage-build-test.yml` - Added email notification job
- `.github/workflows/deploy-to-iis.yml` - Added email notification job

**Files Created:**
- `.github/workflows/EMAIL_NOTIFICATION_SETUP.md` - Complete setup guide

**Features Implemented:**
✅ Success email notifications for stage builds
✅ Failure email notifications for stage builds
✅ Success email notifications for production deployments
✅ Failure email notifications for production deployments
✅ High priority flag for failure emails
✅ Detailed email content with links to logs
✅ Support for multiple recipients
✅ Configuration for multiple SMTP providers (Gmail, M365, SendGrid, SES)

**Email Notification Jobs:**
```yaml
email-notification:
  name: Email Notification
  needs: [build-and-test, deploy-to-iis]  # Production
  # or: needs: build-and-test              # Stage
  runs-on: ubuntu-latest
  if: always()

  steps:
    - name: Send success email
      if: needs.deploy-to-iis.result == 'success'
      uses: dawidd6/action-send-mail@v3
      with:
        server_address: smtp.example.com
        server_port: 587
        username: ${{ secrets.NOTIFICATION_EMAIL_USERNAME }}
        password: ${{ secrets.NOTIFICATION_EMAIL_PASSWORD }}
        subject: "✅ Production Deployment Successful"
        to: ${{ secrets.NOTIFICATION_EMAIL_RECIPIENTS }}
        from: WTE File Uploader CI/CD
        body: |
          Production deployment completed successfully!
          [Details with commit info, test results, links]

    - name: Send failure email
      if: needs.build-and-test.result == 'failure' || needs.deploy-to-iis.result == 'failure'
      uses: dawidd6/action-send-mail@v3
      with:
        server_address: smtp.example.com
        server_port: 587
        username: ${{ secrets.NOTIFICATION_EMAIL_USERNAME }}
        password: ${{ secrets.NOTIFICATION_EMAIL_PASSWORD }}
        subject: "❌ Production Deployment Failed"
        to: ${{ secrets.NOTIFICATION_EMAIL_RECIPIENTS }}
        from: WTE File Uploader CI/CD
        priority: high
        body: |
          ⚠️ PRODUCTION DEPLOYMENT FAILED ⚠️
          [Detailed failure information and action items]
```

**Required GitHub Secrets:**
1. `NOTIFICATION_EMAIL_USERNAME` - SMTP username (email address)
2. `NOTIFICATION_EMAIL_PASSWORD` - SMTP password or app password
3. `NOTIFICATION_EMAIL_RECIPIENTS` - Comma-separated recipient emails

**Setup Instructions:**
See `.github/workflows/EMAIL_NOTIFICATION_SETUP.md` for:
- Complete setup guide for Gmail, M365, SendGrid, AWS SES
- Step-by-step secret configuration
- Email content examples
- Troubleshooting guide
- Security best practices
- Testing procedures

**Benefits:**
✅ Email alerts for both failures and successes
✅ Reach team members not on Slack/Teams
✅ Audit trail of deployments
✅ High-priority marking for failures
✅ Detailed actionable information in emails
✅ Support for multiple recipients and email providers

---

### 21. **Add Branch Protection Enforcement**
**Severity:** LOW
**Effort:** 30 minutes
**Location:** Repository settings + documentation
**Sprint:** Sprint 3 - Week 5

**Issue:**
Branch protection rules not enforced in workflow.

**Implementation:**
Document required branch protection rules:
- Require PR reviews before merge
- Require status checks to pass
- Require branches to be up to date
- Enforce for administrators

Add workflow to validate:
```yaml
- name: Validate branch protection
  run: |
    # Check if PR comes from protected branch workflow
    if ("${{ github.event_name }}" -eq "push" -and "${{ github.ref }}" -eq "refs/heads/main") {
      echo "::error::Direct push to main detected. Use pull requests."
      exit 1
    }
```

---

### 22. **Add Commit Message Linting**
**Severity:** LOW
**Effort:** 1 hour
**Location:** New workflow
**Sprint:** Sprint 3 - Week 5

**Implementation:**
```yaml
name: Commit Message Lint

on: [pull_request]

jobs:
  lint:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v4
        with:
          fetch-depth: 0

      - name: Lint commit messages
        uses: wagoid/commitlint-github-action@v5
        with:
          configFile: .commitlintrc.json
```

**Benefits:**
- Consistent commit history
- Better changelog generation
- Professional git history

---

### 23. **Add Changelog Generation**
**Severity:** LOW
**Effort:** 1.5 hours
**Location:** `.github/workflows/deploy-to-iis.yml`
**Sprint:** Sprint 3 - Week 6

**Implementation:**
```yaml
- name: Generate changelog
  run: |
    git log --pretty=format:"- %s (%h)" $(git describe --tags --abbrev=0)..HEAD > CHANGELOG.md

- name: Upload changelog
  uses: actions/upload-artifact@v4
  with:
    name: changelog
    path: CHANGELOG.md
```

**Benefits:**
- Automatic release notes
- Track changes per deployment
- Stakeholder communication

---

### 24. **Add Version Tagging**
**Severity:** LOW
**Effort:** 1 hour
**Location:** `.github/workflows/deploy-to-iis.yml`
**Sprint:** Sprint 3 - Week 6

**Implementation:**
```yaml
- name: Create version tag
  if: success()
  run: |
    $version = "v$(Get-Date -Format 'yyyy.MM.dd')-${{ github.run_number }}"
    git tag $version
    git push origin $version
    echo "Created tag: $version"
```

**Benefits:**
- Track deployed versions
- Easy rollback to specific version
- Version history

---

### 25. **Add Deployment Manifest**
**Severity:** LOW
**Effort:** 1 hour
**Location:** `.github/workflows/deploy-to-iis.yml`
**Sprint:** Sprint 3 - Week 6

**Implementation:**
```yaml
- name: Generate deployment manifest
  run: |
    @{
      Version = "1.0.${{ github.run_number }}"
      Commit = "${{ github.sha }}"
      Branch = "${{ github.ref_name }}"
      DeployedBy = "${{ github.actor }}"
      DeployedAt = "$(Get-Date -Format 'yyyy-MM-dd HH:mm:ss UTC')"
      Environment = "production"
      BuildNumber = "${{ github.run_number }}"
      TestsPassed = 16
    } | ConvertTo-Json | Out-File -FilePath ./publish/deployment-manifest.json

- name: Upload manifest
  uses: actions/upload-artifact@v4
  with:
    name: deployment-manifest
    path: ./publish/deployment-manifest.json
```

**Benefits:**
- Track what was deployed
- Deployment audit trail
- Debugging aid

---

### 26. **Add Configuration Comparison**
**Severity:** LOW
**Effort:** 2 hours
**Location:** `.github/workflows/deploy-to-iis.yml`
**Sprint:** Sprint 3 - Week 6

**Implementation:**
```yaml
- name: Compare configuration
  run: |
    # Download current production config
    # Compare with new config
    # Show differences (without exposing secrets)
```

**Benefits:**
- Review configuration changes
- Catch unintended changes
- Security validation

---

### 27. **Parallel Job Execution**
**Severity:** LOW
**Effort:** 1.5 hours
**Location:** `.github/workflows/deploy-to-iis.yml`
**Sprint:** Sprint 3 - Week 7

**Issue:**
Build and publish run sequentially. Could be parallelized.

**Implementation:**
```yaml
jobs:
  build:
    runs-on: windows-latest
    # Build job

  test:
    runs-on: windows-latest
    needs: build
    # Test job

  security-scan:
    runs-on: ubuntu-latest
    # Can run in parallel with build

  deploy:
    needs: [build, test, security-scan]
    # Deploy only after all pass
```

**Benefits:**
- Faster pipeline (5-10 minutes saved)
- Better resource utilization

---

### 28. **Add Workflow Metrics Dashboard**
**Severity:** LOW
**Effort:** 3 hours
**Location:** New documentation + scripts
**Sprint:** Sprint 3 - Week 7

**Implementation:**
Create PowerBI/Grafana dashboard showing:
- Average build time
- Test success rate
- Deployment frequency
- Mean time to recovery
- Failed deployment rate

**Benefits:**
- DORA metrics tracking
- Process improvement insights
- Executive reporting

---

## 📅 Suggested Sprint Plan

### Sprint 1 - Quick Wins (Week 1-2) - 1 week
**Goal:** Immediate improvements, faster builds, better testing

**Items:**
- ⬜ #1: Add NuGet caching (30 min)
- ✅ #2: Improve smoke tests (2 hrs) - **COMPLETED** ✅
- ✅ #3: Add health check endpoint (1.5 hrs) - **COMPLETED** ✅
- ⬜ #4: Build logs as artifacts (30 min)
- ⬜ #5: Enhanced deployment summary (1 hr)
- ⬜ #6: Environment variables (45 min)
- ⬜ #7: Success notifications (30 min)
- ⬜ #8: Coverage threshold (1 hr)

**Total Effort:** 7.75 hours (~1 week at 25% allocation)
**Completed:** 3.5 hours (45% complete)
**Remaining:** 4.25 hours
**Expected Impact:**
- 30-50% faster builds
- Better test coverage
- Improved notifications

---

### Sprint 2 - Quality & Security (Week 2-4) - 2 weeks
**Goal:** Code quality, security, deployment safety

**Items:**
- ✅ #9: Code coverage reporting (2 hrs)
- ✅ #10: .NET code analysis (1.5 hrs)
- ✅ #11: Dependency scanning (1 hr)
- ✅ #12: Integration tests (3 hrs)
- ✅ #13: Migration verification (2 hrs)
- ✅ #14: API endpoint tests (2.5 hrs)
- ✅ #15: Rollback capability (3 hrs)
- ✅ #16: Database backup (2 hrs)
- ✅ #17: Configuration validation (1.5 hrs)
- ✅ #18: Performance benchmarks (3 hrs)

**Total Effort:** 21.5 hours (~2-3 weeks at 25% allocation)
**Expected Impact:**
- 70%+ code coverage
- Security vulnerability detection
- Safe deployments with rollback

---

### Sprint 3 - Polish & Automation (Week 5-7) - 2 weeks
**Goal:** Team communication, process automation, metrics

**Items:**
- ✅ #19: Slack notifications (1 hr)
- ✅ #20: Email notifications (45 min)
- ✅ #21: Branch protection (30 min)
- ✅ #22: Commit linting (1 hr)
- ✅ #23: Changelog generation (1.5 hrs)
- ✅ #24: Version tagging (1 hr)
- ✅ #25: Deployment manifest (1 hr)
- ✅ #26: Config comparison (2 hrs)
- ✅ #27: Parallel execution (1.5 hrs)
- ✅ #28: Metrics dashboard (3 hrs)

**Total Effort:** 13.25 hours (~1-2 weeks at 25% allocation)
**Expected Impact:**
- Better team communication
- Process automation
- Deployment metrics

---

## 📊 Effort Summary by Sprint

| Sprint | Duration | Items | Hours | Priority Items |
|--------|----------|-------|-------|----------------|
| Sprint 1 | 1 week | 8 | 7.75 | All High |
| Sprint 2 | 2-3 weeks | 10 | 21.5 | High + Medium |
| Sprint 3 | 1-2 weeks | 10 | 13.25 | Low |
| **Total** | **4-6 weeks** | **28** | **42.5** | Mixed |

**At 25% allocation (10 hrs/week):** ~4-5 weeks
**At 50% allocation (20 hrs/week):** ~2-3 weeks
**At 100% allocation (40 hrs/week):** ~1 week

---

## 🎯 Recommended Approach

### Option 1: Gradual Rollout (Recommended)
- Sprint 1: Quick wins (immediate value)
- Sprint 2: Quality improvements (medium-term value)
- Sprint 3: Polish and automation (long-term value)

### Option 2: MVP Approach
Focus only on highest-impact items:
- #1: NuGet caching
- #2: Better smoke tests
- #3: Health endpoint
- #9: Code coverage
- #15: Rollback capability
- #16: Database backup

**Total:** 13.5 hours (~1 week)

### Option 3: Security-First Approach
Focus on security and reliability:
- #10: Code analysis
- #11: Dependency scanning
- #15: Rollback capability
- #16: Database backup
- #17: Configuration validation

**Total:** 10 hours (~1 week)

---

## 📝 Notes

- Time estimates are for implementation only (not including testing/review)
- Assumes familiarity with GitHub Actions and .NET
- Some items depend on application code changes
- Database backup requires SQL Server access from GitHub Actions
- Integration tests require test infrastructure setup

**Next Steps:**
1. Review this roadmap
2. Select sprint approach
3. Prioritize items based on business needs
4. Begin Sprint 1 implementation

---

**Created:** 2025-11-11
**Last Updated:** 2025-11-11
**Status:** Ready for review and implementation

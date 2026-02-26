# .NET 10 Upgrade Test Plan

**Current State:** Application is on .NET 9.0
**Target State:** Upgrade to .NET 10
**Reason:** Latest features, performance improvements, and updated runtime
**Last Updated:** 2025-11-12

---

## Executive Summary

This document outlines the plan for upgrading the WTE File Upload Portal from .NET 9.0 to .NET 10 and thoroughly testing the upgrade. .NET 10 is expected to be released in November 2025 and will bring new features, performance improvements, and the latest runtime enhancements.

**Migration Complexity:** Low to Medium
**Estimated Time:** 5-8 hours
**Risk Level:** Medium (new features may introduce breaking changes)

---

## Pre-Migration Assessment

### Current Environment
- **Framework:** .NET 9.0
- **Runtime:** ASP.NET Core 9.0
- **Target OS:** Windows Server (IIS)
- **Database:** SQL Server
- **Cloud:** AWS S3
- **Email:** SocketLabs SMTP

### Why Upgrade to .NET 10?

| Aspect | .NET 10 | .NET 9 |
|--------|---------|--------|
| **Release Date** | November 2025 | November 2024 |
| **Support Type** | Standard Term Support (18 months) | Standard Term Support (18 months) |
| **Support End** | May 2027 | May 2026 |
| **Features** | Latest C# 14, newest runtime | C# 13, current runtime |
| **Performance** | Expected improvements | Current baseline |

**Recommendation:** Upgrade to .NET 10 after initial release and stabilization period (wait 1-2 months after GA).

---

## Important Timing Considerations

### .NET 10 Release Schedule

**Expected Timeline:**
- **Preview Releases:** Starting February 2025
- **Release Candidate (RC):** September-October 2025
- **General Availability (GA):** November 2025

**Recommended Upgrade Window:**
- **Earliest:** December 2025 (1 month after GA)
- **Optimal:** January 2026 (2 months after GA, first patch releases available)
- **Latest:** February 2026 (before .NET 11 previews begin)

**Why Wait 1-2 Months After GA?**
- Allow initial bugs to be discovered and patched
- Community adoption and feedback
- NuGet package ecosystem updates
- Production stability proven

---

## Phase 1: Pre-Migration Preparation

### 1.1 .NET 10 Availability Check
**Owner:** Human
**Estimated Time:** 30 minutes

**Human must verify:**
- [ ] .NET 10 has been officially released (GA)
- [ ] At least 1 patch release available (e.g., 10.0.1 or later)
- [ ] Major NuGet packages compatible with .NET 10
- [ ] No critical known issues in .NET 10 release notes

**Resources:**
- .NET Release Schedule: https://github.com/dotnet/core/blob/main/releases.md
- .NET 10 Announcement: https://devblogs.microsoft.com/dotnet/
- Breaking Changes: https://learn.microsoft.com/en-us/dotnet/core/compatibility/10.0

### 1.2 Documentation Review
**Owner:** Human
**Estimated Time:** 1 hour

**Human must do:**
- [ ] Review .NET 10 release notes: https://learn.microsoft.com/en-us/dotnet/core/whats-new/dotnet-10
- [ ] Review .NET 10 breaking changes: https://learn.microsoft.com/en-us/dotnet/core/compatibility/10.0
- [ ] Review ASP.NET Core 10 changes: https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-10.0
- [ ] Review C# 14 new features (if applicable)
- [ ] Document current package versions
- [ ] Identify potential compatibility issues

**Action Items:**
```bash
# Document current configuration
dotnet --version
dotnet --list-runtimes
dotnet --list-sdks

# List all current package versions
dotnet list package
```

### 1.3 Backup Current State
**Owner:** Claude + Human
**Estimated Time:** 15 minutes

**Claude can do:**
- [ ] Create feature branch: `upgrade/dotnet10`
- [ ] Commit all current changes

**Human must do:**
- [ ] Verify clean git status
- [ ] Tag current state: `git tag pre-dotnet10-upgrade`
- [ ] Push tags to remote
- [ ] Create backup of production database (if applicable)

### 1.4 Environment Preparation
**Owner:** Human
**Estimated Time:** 1 hour

**Human must do:**
- [ ] Install .NET 10 SDK on development machine
- [ ] Verify .NET 10 Runtime available for IIS server
- [ ] Install .NET 10 SDK on GitHub Actions runner (self-hosted)
- [ ] Document installed versions
- [ ] Test .NET 10 with simple "Hello World" app

**Installation Commands:**
```powershell
# Download and install .NET 10 SDK
winget install Microsoft.DotNet.SDK.10

# Verify installation
dotnet --version
# Expected: 10.0.x

dotnet --list-sdks
# Expected: 10.0.xxx

# Download .NET 10 Hosting Bundle for IIS (do NOT install yet on production)
# Wait until after testing
Invoke-WebRequest -Uri https://dotnet.microsoft.com/download/dotnet/10.0 -OutFile dotnet-10-hosting-bundle.exe
```

---

## Phase 2: Code Migration

### 2.1 Update Project Files
**Owner:** Claude
**Estimated Time:** 15 minutes

**Claude will do:**
- [ ] Update `WTEFileUploader.csproj`: Change `<TargetFramework>net9.0</TargetFramework>` to `net10.0`
- [ ] Update `WTEFileUploader.Tests.csproj`: Change target framework to `net10.0`
- [ ] Update global.json if exists to specify .NET 10 SDK
- [ ] Review and update any version-specific configurations

**Files to modify:**
- `WTEFileUploader/WTEFileUploader.csproj`
- `WTEFileUploader.Tests/WTEFileUploader.Tests.csproj`
- `global.json` (if exists)

### 2.2 Update NuGet Packages
**Owner:** Claude
**Estimated Time:** 30-45 minutes

**Claude will do:**
- [ ] Update Microsoft.AspNetCore.* packages to 10.0.x
- [ ] Update AWS SDK packages to latest .NET 10 compatible versions
- [ ] Update Serilog packages to latest versions
- [ ] Update Entity Framework Core packages to 10.0.x
- [ ] Update test framework packages (xUnit, Moq, etc.)
- [ ] Document all package version changes

**Commands to run:**
```bash
# Check for outdated packages
dotnet list package --outdated

# Update packages (Claude will do this carefully, one category at a time)
dotnet add package AWSSDK.S3 --version <latest>
dotnet add package Serilog.AspNetCore --version <latest>
dotnet add package Microsoft.EntityFrameworkCore.SqlServer --version 10.0.x

# Restore all packages
dotnet restore
```

**Important Notes:**
- Some packages may not have .NET 10 versions immediately
- May need to wait for package maintainers to update
- Test thoroughly after each package update

### 2.3 Update GitHub Actions Workflows
**Owner:** Claude
**Estimated Time:** 15 minutes

**Claude will do:**
- [ ] Update `stage-build-test.yml`: Change `dotnet-version: '9.0.x'` to `'10.0.x'`
- [ ] Update `deploy-to-iis.yml`: Change `dotnet-version: '9.0.x'` to `'10.0.x'`
- [ ] Update workflow documentation references
- [ ] Update any version-specific workflow steps

**Files to modify:**
- `.github/workflows/stage-build-test.yml`
- `.github/workflows/deploy-to-iis.yml`

### 2.4 Code Review for Breaking Changes
**Owner:** Claude
**Estimated Time:** 1-2 hours

**Claude will do:**
- [ ] Search for deprecated APIs being used
- [ ] Review breaking changes list and check codebase
- [ ] Review LINQ usage (potential new methods/changes)
- [ ] Review async/await patterns
- [ ] Check for obsolete attribute warnings
- [ ] Review serialization code (JSON.NET, System.Text.Json)
- [ ] Check ASP.NET Core middleware configuration
- [ ] Review dependency injection patterns

**Common areas to check:**
- Configuration system changes
- Authentication/Authorization changes
- Minimal APIs (if used)
- New nullable reference type improvements
- Performance-related API changes
- Logging infrastructure changes

### 2.5 Adopt New .NET 10 Features (Optional)
**Owner:** Claude + Human
**Estimated Time:** 1-3 hours (optional)

**Potential improvements to consider:**
- [ ] Review new C# 14 features that could improve code
- [ ] Evaluate new ASP.NET Core features
- [ ] Consider new LINQ methods for better performance
- [ ] Review new performance features
- [ ] Update to new recommended patterns

**Note:** This is optional and can be done after successful upgrade

---

## Phase 3: Local Build and Testing

### 3.1 Clean Build
**Owner:** Claude
**Estimated Time:** 20 minutes

**Claude will do:**
```bash
# Clean all previous builds
dotnet clean
rm -rf bin/ obj/

# Clear NuGet cache (if needed)
dotnet nuget locals all --clear

# Restore packages
dotnet restore

# Build in Debug mode
dotnet build --configuration Debug

# Build in Release mode
dotnet build --configuration Release
```

**Success Criteria:**
- [ ] Zero build errors
- [ ] Address all build warnings (or document as acceptable)
- [ ] All projects build successfully
- [ ] NuGet restore completes without errors

**Common Issues to Watch:**
- API deprecation warnings
- Nullable reference type warnings
- Package compatibility warnings

### 3.2 Run Unit Tests
**Owner:** Claude
**Estimated Time:** 20 minutes

**Claude will do:**
```bash
# Run all unit tests
dotnet test --configuration Release --verbosity normal --logger "console;verbosity=detailed"

# Generate test coverage report (if configured)
dotnet test --collect:"XPlat Code Coverage"

# Run tests with additional diagnostics
dotnet test --diag:test-results.log
```

**Success Criteria:**
- [ ] All 16+ existing unit tests pass
- [ ] No test failures
- [ ] No test performance degradation (within 10% of baseline)
- [ ] Test output shows .NET 10 runtime

**Human must verify:**
- [ ] Review test results output
- [ ] Check for any test warnings
- [ ] Compare test execution times with .NET 9 baseline

### 3.3 Local Runtime Testing
**Owner:** Human
**Estimated Time:** 2-3 hours

**Human must do comprehensive testing:**

**Basic Functionality:**
- [ ] Run application locally with .NET 10 runtime
- [ ] Verify application starts without errors
- [ ] Check startup logs for warnings
- [ ] Verify homepage loads correctly
- [ ] Check all static assets load (CSS, JS, images)

**Upload Workflow (Critical Path):**
- [ ] Navigate to Upload page
- [ ] Generate presigned URL for file upload
- [ ] Upload small file (< 1MB) to S3
- [ ] Upload medium file (10-50MB) to S3
- [ ] Upload large file (100MB+) to S3
- [ ] Verify file appears in S3 bucket
- [ ] Complete upload process
- [ ] Verify database record created
- [ ] Check upload token cleanup

**Email Notifications:**
- [ ] Test email notification sends
- [ ] Verify email content correct
- [ ] Check email formatting

**Admin Functionality:**
- [ ] Test admin login
- [ ] Access admin dashboard
- [ ] View upload logs
- [ ] View application logs (log viewer)
- [ ] Access health check page
- [ ] Test admin session timeout
- [ ] Test admin logout

**Integration Testing:**
- [ ] Verify S3 integration works correctly
- [ ] Verify database connectivity stable
- [ ] Verify email service integration
- [ ] Check all external API calls

**Error Handling:**
- [ ] Test invalid file upload
- [ ] Test expired upload token
- [ ] Test database connection failure (simulate)
- [ ] Verify error pages display correctly
- [ ] Check error logging works

**Performance Testing:**
- [ ] Measure page load times
- [ ] Measure upload performance
- [ ] Compare with .NET 9 baseline
- [ ] Check memory usage
- [ ] Monitor CPU usage

**Logging and Monitoring:**
- [ ] Check application logs for errors
- [ ] Verify structured logging works
- [ ] Check log file rotation
- [ ] Verify database logging

**Local Testing Commands:**
```bash
# Run locally with detailed logging
dotnet run --project WTEFileUploader --configuration Release

# Test URLs:
# - http://localhost:5000/
# - http://localhost:5000/Upload
# - http://localhost:5000/Admin/Login
# - http://localhost:5000/Admin/Dashboard
# - http://localhost:5000/Admin/HealthCheck
# - http://localhost:5000/Admin/Logs
```

---

## Phase 4: Staging Environment Testing

### 4.1 Deploy to Stage Branch
**Owner:** Claude + Human
**Estimated Time:** 30 minutes

**Claude will do:**
- [ ] Commit all upgrade changes with detailed messages
- [ ] Create pull request to `stage` branch
- [ ] Update PR description with:
  - All changes made
  - Test results summary
  - Breaking changes identified
  - Package version updates

**Human must do:**
- [ ] Review PR diff carefully
- [ ] Check all file changes make sense
- [ ] Verify documentation updated
- [ ] Approve PR
- [ ] Merge to `stage` branch
- [ ] Monitor GitHub Actions stage workflow

### 4.2 Stage Build Verification
**Owner:** Human
**Estimated Time:** 20 minutes

**Human must verify:**
- [ ] GitHub Actions workflow starts
- [ ] Workflow uses .NET 10.0.x SDK
- [ ] Build step completes successfully
- [ ] All tests pass in CI environment
- [ ] Build artifacts generated correctly
- [ ] No warnings in build output
- [ ] Check workflow run time (compare with .NET 9 baseline)

### 4.3 Stage Environment Testing (if available)
**Owner:** Human
**Estimated Time:** 2-3 hours

**If you have a staging environment:**

**Deploy to Staging:**
- [ ] Deploy .NET 10 build to staging server
- [ ] Install .NET 10 Hosting Bundle on staging server
- [ ] Restart IIS after installation
- [ ] Deploy application
- [ ] Verify deployment successful

**Run Full Regression Test Suite:**
- [ ] All user workflows (as in Phase 3.3)
- [ ] All admin workflows
- [ ] Integration testing
- [ ] Performance testing (baseline vs .NET 10)
- [ ] Load testing (if applicable)
- [ ] Security testing
- [ ] Browser compatibility testing

**Staging Testing Checklist:**
```
Functional Tests:
- [ ] File upload (all sizes)
- [ ] Email notifications
- [ ] Admin login
- [ ] Admin dashboard
- [ ] Log viewer
- [ ] Health check
- [ ] Database operations
- [ ] S3 operations

Non-Functional Tests:
- [ ] Performance (response times)
- [ ] Load testing (concurrent users)
- [ ] Memory usage
- [ ] Error handling
- [ ] Logging accuracy
- [ ] Session management
```

**Document All Issues:**
- Create list of any bugs found
- Note any performance differences
- Document any behavioral changes
- Track resolution of issues

---

## Phase 5: Documentation Updates

### 5.1 Update Project Documentation
**Owner:** Claude
**Estimated Time:** 45 minutes

**Claude will do:**
- [ ] Update README.md with .NET 10 requirement
- [ ] Update START_HERE.md if it exists
- [ ] Update all installation guides
- [ ] Update system requirements
- [ ] Update compatibility matrix
- [ ] Update troubleshooting guides

**Files to update:**
- `README.md`
- `START_HERE.md`
- `docs/` folder files

**Changes to make:**
- All references to .NET 9 → .NET 10
- SDK version requirements
- Runtime version requirements
- Installation instructions
- Version compatibility notes

### 5.2 Update Deployment Documentation
**Owner:** Claude
**Estimated Time:** 30 minutes

**Claude will do:**
- [ ] Update `.github/workflows/SETUP_GUIDE.md` with .NET 10 instructions
- [ ] Update `.github/workflows/IIS_DEPLOYMENT_GUIDE.md`
- [ ] Update `.github/workflows/SELF_HOSTED_RUNNER_SETUP.md`
- [ ] Update `.github/workflows/README.md`
- [ ] Update any other workflow documentation

**Key updates:**
- .NET 10 Hosting Bundle download links
- .NET 10 SDK installation steps
- Version verification commands
- Troubleshooting for .NET 10

### 5.3 Update TODO and Project Plans
**Owner:** Claude
**Estimated Time:** 15 minutes

**Claude will do:**
- [ ] Update TODO.md (mark item #15 complete if this task is there)
- [ ] Update PROJECT_PLAN.md if it exists
- [ ] Add any new items discovered during upgrade
- [ ] Document any known issues or limitations

---

## Phase 6: Production Deployment

### 6.1 IIS Server Preparation
**Owner:** Human
**Estimated Time:** 45 minutes

**Human must do:**

**Install .NET 10 Hosting Bundle:**
```powershell
# Download .NET 10 Hosting Bundle
Invoke-WebRequest -Uri https://dotnet.microsoft.com/download/dotnet/thank-you/runtime-aspnetcore-10.0.0-windows-hosting-bundle-installer -OutFile dotnet-10-hosting-bundle.exe

# Install (this will take a few minutes)
.\dotnet-10-hosting-bundle.exe /install /quiet /norestart

# IMPORTANT: Must restart IIS after installation
Write-Host "Restarting IIS..."
iisreset

# Wait a moment for IIS to restart
Start-Sleep -Seconds 10

# Verify .NET 10 runtime installed
dotnet --list-runtimes
# Expected to see: Microsoft.AspNetCore.App 10.0.x

# Verify .NET 10 is available to IIS
# The hosting bundle should show up
Get-ChildItem "C:\Program Files\dotnet\shared\Microsoft.AspNetCore.App" | Sort-Object Name
```

**Test .NET 10 Installation:**
```powershell
# Create simple test app
mkdir C:\temp\dotnet10test
cd C:\temp\dotnet10test

# Create test app
dotnet new web -n TestApp

# Edit Program.cs to verify .NET 10
# Run test app
cd TestApp
dotnet run

# Should see: "Now listening on: http://localhost:5000"
# Verify in browser, then stop (Ctrl+C)
```

**Verification Checklist:**
- [ ] .NET 10 Hosting Bundle installed
- [ ] IIS restarted successfully
- [ ] .NET 10 runtime visible in `dotnet --list-runtimes`
- [ ] Test app runs successfully
- [ ] No errors in Windows Event Log

### 6.2 Pre-Deployment Checklist
**Owner:** Human
**Estimated Time:** 30 minutes

**Human must verify:**
- [ ] All staging tests passed
- [ ] All documentation updated
- [ ] Team notified of deployment
- [ ] Deployment window scheduled
- [ ] Rollback plan reviewed
- [ ] Backup of current production exists
- [ ] Database backup completed (if needed)
- [ ] Users notified of maintenance window

### 6.3 Create Deployment PR
**Owner:** Claude + Human
**Estimated Time:** 30 minutes

**Claude will do:**
- [ ] Create PR from `stage` to `main`
- [ ] Document all changes in PR description:
  - Version upgrade (9.0 → 10.0)
  - All package updates
  - Breaking changes addressed
  - Testing completed
  - Known issues (if any)

**Human must do:**
- [ ] Review PR thoroughly
- [ ] Verify all tests passed
- [ ] Get team/stakeholder approval
- [ ] Confirm deployment window
- [ ] Final approval to merge

### 6.4 Production Deployment
**Owner:** Human
**Estimated Time:** 45 minutes

**Deployment Steps:**

1. **Notify Users:**
   - [ ] Send deployment notification email
   - [ ] Update status page (if available)
   - [ ] Set maintenance mode (if available)

2. **Merge and Deploy:**
   - [ ] Merge PR to `main` branch
   - [ ] Monitor GitHub Actions deployment workflow
   - [ ] Watch for any build errors
   - [ ] Monitor deployment logs

3. **Deployment Workflow Will:**
   - Build with .NET 10.0.x SDK
   - Run all unit tests (must pass)
   - Deploy to `D:\Websites\WTE_File_Uploader`
   - Update IIS website physical path if needed
   - Stop application pool
   - Create backup
   - Copy files
   - Start application pool
   - Run smoke tests

4. **Monitor Deployment:**
```powershell
# On IIS server, watch application pool
Get-WebAppPoolState -Name "WTE_File_Uploader"

# Watch for application start
Get-EventLog -LogName Application -Source "ASP.NET Core*" -Newest 10

# Check deployment directory
Get-ChildItem "D:\Websites\WTE_File_Uploader" -Name

# Verify .NET 10 DLLs deployed
Get-ChildItem "D:\Websites\WTE_File_Uploader" -Filter "*.dll" | Select-Object Name, LastWriteTime | Sort-Object LastWriteTime -Descending | Select-Object -First 10
```

### 6.5 Post-Deployment Verification
**Owner:** Human
**Estimated Time:** 1-2 hours

**Immediate Verification (First 15 minutes):**
- [ ] Application pool started successfully
- [ ] Homepage accessible: https://fileuploader.wte.net/
- [ ] No errors in IIS logs
- [ ] No errors in Application Event Log
- [ ] Application logs show .NET 10 runtime

**Functional Verification (First hour):**
- [ ] Upload page loads: https://fileuploader.wte.net/Upload
- [ ] Test small file upload (end-to-end)
- [ ] Verify file in S3
- [ ] Verify database record created
- [ ] Test email notification
- [ ] Admin login works: https://fileuploader.wte.net/Admin/Login
- [ ] Admin dashboard accessible
- [ ] Health check page works: https://fileuploader.wte.net/Admin/HealthCheck
- [ ] Log viewer accessible: https://fileuploader.wte.net/Admin/Logs

**Integration Verification:**
- [ ] S3 integration working
- [ ] Database connectivity stable
- [ ] Email service working
- [ ] Session management working
- [ ] Rate limiting working
- [ ] Token cleanup working

**Performance Verification:**
- [ ] Homepage load time acceptable
- [ ] Upload performance acceptable
- [ ] Admin pages responsive
- [ ] Database queries performing well
- [ ] Memory usage normal
- [ ] CPU usage normal

**Log Review:**
```powershell
# Check application logs
Get-EventLog -LogName Application -Source "ASP.NET Core*" -Newest 50 | Where-Object {$_.EntryType -eq "Error"} | Format-List

# Check IIS logs
Get-Content "C:\inetpub\logs\LogFiles\W3SVC*\*.log" -Tail 100

# Check application-specific logs (if file logging enabled)
Get-Content "D:\Websites\WTE_File_Uploader\logs\*.log" -Tail 100
```

**Success Criteria:**
- ✅ Application running on .NET 10
- ✅ All core functionality working
- ✅ No critical errors in logs
- ✅ Performance within acceptable range
- ✅ No user-reported issues

### 6.6 Monitoring Period
**Owner:** Human
**Estimated Time:** 24-72 hours

**First 24 Hours (Critical):**
- [ ] Monitor application availability every hour
- [ ] Check error logs every 2-4 hours
- [ ] Monitor performance metrics
- [ ] Track upload success rate
- [ ] Monitor email delivery rate
- [ ] Watch for user-reported issues

**24-72 Hours (Important):**
- [ ] Continue monitoring daily
- [ ] Review aggregated logs
- [ ] Check for memory leaks
- [ ] Monitor database performance
- [ ] Track any degradation patterns
- [ ] Collect user feedback

**Monitoring Commands:**
```powershell
# Create monitoring script: Monitor-Application.ps1
$appPool = "WTE_File_Uploader"
$site = "WTE_File_Uploader"
$url = "https://fileuploader.wte.net/"

Write-Host "=== Application Health Check ===" -ForegroundColor Cyan
Write-Host ""

# App Pool Status
$poolState = (Get-WebAppPoolState -Name $appPool).Value
Write-Host "App Pool Status: $poolState" -ForegroundColor $(if($poolState -eq "Started"){"Green"}else{"Red"})

# Website Status
$siteState = (Get-Website -Name $site).State
Write-Host "Website Status: $siteState" -ForegroundColor $(if($siteState -eq "Started"){"Green"}else{"Red"})

# HTTP Response
try {
    $response = Invoke-WebRequest -Uri $url -UseBasicParsing -TimeoutSec 10
    Write-Host "HTTP Status: $($response.StatusCode)" -ForegroundColor Green
} catch {
    Write-Host "HTTP Status: FAILED - $($_.Exception.Message)" -ForegroundColor Red
}

# Recent Errors
$errors = Get-EventLog -LogName Application -EntryType Error -Source "ASP.NET Core*" -Newest 10 -ErrorAction SilentlyContinue
Write-Host "Recent Errors (last 10): $($errors.Count)" -ForegroundColor $(if($errors.Count -eq 0){"Green"}else{"Yellow"})

# Memory Usage
$process = Get-Process -Name "w3wp" -ErrorAction SilentlyContinue | Where-Object {$_.Path -like "*$appPool*"}
if ($process) {
    $memoryMB = [math]::Round($process.WorkingSet64 / 1MB, 2)
    Write-Host "Memory Usage: $memoryMB MB" -ForegroundColor Cyan
}

Write-Host ""
Write-Host "=== Check Complete ===" -ForegroundColor Cyan
```

**Monitoring Checklist:**
```
✓ Application Uptime: ___%
✓ Average Response Time: ___ ms
✓ Upload Success Rate: ___%
✓ Email Delivery Rate: ___%
✓ Error Count (24hrs): ___
✓ Memory Usage: ___ MB
✓ CPU Usage: ___%
✓ User Issues Reported: ___
```

---

## Phase 7: Rollback Plan

### 7.1 Rollback Decision Criteria

**ROLLBACK IMMEDIATELY if:**
- ❌ Application fails to start after deployment
- ❌ Critical functionality broken (uploads completely fail)
- ❌ Database connectivity completely lost
- ❌ S3 integration completely broken
- ❌ Application pool crashes repeatedly (rapid-fail protection triggers)
- ❌ Widespread user errors (>50% of attempts failing)
- ❌ Security vulnerability discovered

**CONSIDER ROLLBACK if:**
- ⚠️ Performance degradation >30% and sustained
- ⚠️ Intermittent errors affecting >20% of users
- ⚠️ Email notifications failing consistently
- ⚠️ Memory leaks detected
- ⚠️ Specific functionality broken affecting critical users
- ⚠️ Data integrity issues discovered

**MONITOR CLOSELY but don't rollback if:**
- ℹ️ Minor performance degradation (10-20%)
- ℹ️ Occasional errors (<5% of requests)
- ℹ️ Non-critical functionality affected
- ℹ️ Cosmetic issues
- ℹ️ Logging issues

### 7.2 Rollback Procedures

#### Option 1: IIS Backup Restore (Fastest - 5-10 minutes)

**Use when:** Application deployed but not working, need immediate restore

```powershell
# 1. Stop the application pool
Stop-WebAppPool -Name "WTE_File_Uploader"
Start-Sleep -Seconds 5

# 2. List available backups
Get-ChildItem "D:\Websites\Backups" | Sort-Object CreationTime -Descending | Select-Object -First 5 | Format-Table Name, CreationTime

# 3. Identify the backup to restore (should be the most recent .NET 9 deployment)
$backupPath = "D:\Websites\Backups\WTE_File_Uploader_YYYYMMDD_HHMMSS"

# 4. Remove current deployment
Remove-Item -Path "D:\Websites\WTE_File_Uploader\*" -Recurse -Force

# 5. Restore from backup
Copy-Item -Path "$backupPath\*" -Destination "D:\Websites\WTE_File_Uploader" -Recurse -Force

# 6. Verify files restored
Get-ChildItem "D:\Websites\WTE_File_Uploader" -Name

# 7. Start application pool
Start-WebAppPool -Name "WTE_File_Uploader"

# 8. Wait for startup
Start-Sleep -Seconds 10

# 9. Verify application started
Get-WebAppPoolState -Name "WTE_File_Uploader"

# 10. Test application
Invoke-WebRequest -Uri "https://fileuploader.wte.net/" -UseBasicParsing
```

**Post-Rollback Verification:**
- [ ] Application pool started
- [ ] Website accessible
- [ ] Upload test successful
- [ ] Admin access working
- [ ] No errors in logs

#### Option 2: Git Revert and Redeploy (Medium - 15-30 minutes)

**Use when:** Need to revert code changes and redeploy clean .NET 9 version

```bash
# On development machine or via GitHub UI

# 1. Identify the commit to revert (the .NET 10 upgrade merge commit)
git log --oneline -10

# 2. Create revert commit
git revert <net10-upgrade-commit-sha> -m 1
# -m 1 means keep the first parent (main branch)

# 3. Push to main branch
git push origin main

# 4. GitHub Actions will automatically:
#    - Build with .NET 9 (workflow still has 10.0.x, but code reverted)
#    - Wait, this won't work if workflow file also changed!

# Better approach: Revert the merge commit
git checkout main
git pull
git revert -m 1 <merge-commit-sha>
git push origin main
```

**Important:** If workflow files were changed, this revert will still try to use .NET 10. See Option 3.

#### Option 3: Reset to Pre-Upgrade Tag (Full Rollback - 20-40 minutes)

**Use when:** Need complete rollback including workflows and all changes

```bash
# 1. Check out the pre-upgrade tag
git checkout pre-dotnet10-upgrade

# 2. Create new branch from this tag
git checkout -b rollback/dotnet10-upgrade

# 3. Force push to stage first (for testing)
git push origin rollback/dotnet10-upgrade

# 4. Create PR: rollback/dotnet10-upgrade → stage
# Test deployment to stage

# 5. If stage deployment successful, create PR: rollback/dotnet10-upgrade → main
# Deploy to production

# 6. After successful rollback, you can delete the failed upgrade branch
git branch -D upgrade/dotnet10
```

**This ensures:**
- ✅ Complete rollback to known good state
- ✅ All files reverted (code + workflows)
- ✅ CI/CD pipeline works correctly
- ✅ Can be tested on stage first

#### Option 4: Manual .NET 9 Runtime Downgrade (Emergency - 10-15 minutes)

**Use when:** .NET 10 runtime causing issues, but code is fine

```powershell
# On IIS Server

# 1. Uninstall .NET 10 Hosting Bundle (if it's causing issues)
# Go to Control Panel > Programs > Uninstall a Program
# Find "Microsoft .NET 10.0.x - Windows Server Hosting"
# Uninstall

# 2. Restart IIS
iisreset

# 3. Verify .NET 9 still installed
dotnet --list-runtimes
# Should see: Microsoft.AspNetCore.App 9.0.x

# 4. Application should now run on .NET 9 runtime
# (This only works if the application wasn't recompiled for .NET 10-specific features)
```

**Warning:** This option only works if:
- Application was built as .NET 9 compatible
- No .NET 10-specific runtime features used
- Not recommended - use Options 1-3 instead

### 7.3 Post-Rollback Actions

**Immediate Actions:**
- [ ] Verify application working correctly
- [ ] Notify users rollback completed
- [ ] Update status page
- [ ] Monitor for stability (4-6 hours)

**Investigation:**
- [ ] Document reason for rollback
- [ ] Collect all error logs
- [ ] Identify root cause
- [ ] Create GitHub issue with findings
- [ ] Determine if retry is possible

**Communication:**
- [ ] Notify team of rollback
- [ ] Explain reason to stakeholders
- [ ] Document lessons learned
- [ ] Update upgrade plan with findings

**Next Steps:**
- [ ] Fix identified issues
- [ ] Test fixes in local environment
- [ ] Re-test in staging environment
- [ ] Plan retry deployment (if appropriate)
- [ ] Update risk assessment

---

## Task Summary

### Tasks Claude Can Do (Automated)
**Total: ~13 tasks | Estimated Time: 4-5 hours**

1. ✅ Create upgrade branch
2. ✅ Update project files (.csproj) from net9.0 to net10.0
3. ✅ Update NuGet packages to .NET 10 compatible versions
4. ✅ Update GitHub Actions workflows (9.0.x → 10.0.x)
5. ✅ Review code for .NET 9 deprecated features
6. ✅ Check for .NET 10 breaking changes in code
7. ✅ Run clean builds
8. ✅ Run unit tests
9. ✅ Update all documentation (.NET 9 → .NET 10)
10. ✅ Create detailed PRs
11. ✅ Commit all changes
12. ✅ Generate test reports
13. ✅ Document all package changes

### Tasks Requiring Human Interaction
**Total: ~18 tasks | Estimated Time: 8-12 hours**

1. 👤 Wait for .NET 10 GA release + 1-2 months
2. 👤 Review .NET 10 release notes and breaking changes
3. 👤 Install .NET 10 SDK on development machine
4. 👤 Install .NET 10 SDK on GitHub runner
5. 👤 Verify git tags and backups
6. 👤 Run comprehensive local testing (2-3 hours)
7. 👤 Review and approve PRs
8. 👤 Monitor GitHub Actions workflows
9. 👤 Deploy to staging environment (if available)
10. 👤 Run full regression tests on staging
11. 👤 Install .NET 10 Hosting Bundle on IIS server
12. 👤 Verify IIS configuration
13. 👤 Schedule and coordinate production deployment
14. 👤 Execute production deployment
15. 👤 Post-deployment verification (1-2 hours)
16. 👤 Monitor application 24-72 hours
17. 👤 Coordinate with team/users
18. 👤 Execute rollback if needed

---

## Success Criteria

### Upgrade Successful If:
- ✅ Application builds without errors on .NET 10
- ✅ All 16+ unit tests pass
- ✅ All integration points working (S3, Database, Email)
- ✅ Performance equal or better than .NET 9 baseline
- ✅ No new errors in logs
- ✅ All user workflows functioning correctly
- ✅ All admin workflows functioning correctly
- ✅ Deployment automation working
- ✅ Documentation updated
- ✅ No critical bugs in first 72 hours
- ✅ User acceptance positive

### Upgrade Failed If:
- ❌ Build errors cannot be resolved
- ❌ Tests fail and cannot be fixed
- ❌ Critical functionality broken
- ❌ Performance unacceptable (>30% degradation)
- ❌ Cannot deploy to production
- ❌ Stability issues in production
- ❌ Rollback required

---

## Risk Assessment

| Risk | Probability | Impact | Mitigation |
|------|-------------|--------|------------|
| .NET 10 breaking changes | Medium | High | Thorough code review, extensive testing |
| Package compatibility issues | Medium | Medium | Update packages carefully, test each update |
| Runtime environment issues | Low | High | Pre-install .NET 10, test with simple app first |
| Performance regression | Low | Medium | Performance baseline testing before/after |
| New bugs in .NET 10 | Medium | Medium | Wait 1-2 months after GA, monitor release notes |
| Deployment failures | Low | High | Automated backups, tested rollback procedures |
| User downtime | Medium | Medium | Deploy during maintenance window, clear communication |
| Package ecosystem not ready | High | Medium | Wait for ecosystem to update (1-2 months after GA) |
| Undiscovered .NET 10 bugs | Medium | High | Extensive testing, monitoring period, quick rollback |

**Overall Risk:** Medium
- .NET 10 is new and may have undiscovered issues
- Package ecosystem needs time to catch up
- Recommend waiting 1-2 months after GA
- Thorough testing and rollback plan mitigates most risks

---

## Timeline

### Recommended Schedule:

**Timing Assumptions:**
- .NET 10 GA: November 2025
- Start Upgrade: January 2026 (2 months after GA)

**Pre-Upgrade (Before .NET 10 GA):**
- Monitor .NET 10 preview releases
- Review breaking changes as announced
- Identify potential issues early
- Plan upgrade window

**Week 1: Preparation & Development (January 2026)**
- Day 1: Verify .NET 10 is ready (GA + patches)
- Day 2: Review release notes and breaking changes (Human)
- Day 3: Install .NET 10 on dev environments (Human + Claude)
- Day 4-5: Code migration and local testing (Claude + Human)

**Week 2: Testing & Documentation**
- Day 1-2: Comprehensive local testing (Human)
- Day 3: Staging deployment and testing (Human)
- Day 4: Documentation updates (Claude)
- Day 5: Final prep for production

**Week 3: Production Deployment**
- Day 1: IIS server preparation (Human)
- Day 2: Production deployment (Human)
- Day 3-5: Intensive monitoring (Human)

**Week 4+: Stabilization**
- Continued monitoring
- Address any issues
- Collect feedback
- Document lessons learned

**Total Calendar Time:** 3-4 weeks
**Total Effort:** 12-17 hours (Claude: 4-5 hrs, Human: 8-12 hrs)

---

## Pre-Flight Checklist

**Before Starting Upgrade:**
- [ ] .NET 10 has been GA for at least 1 month
- [ ] At least one patch release available (10.0.1+)
- [ ] No critical known issues in .NET 10
- [ ] Major NuGet packages support .NET 10
- [ ] Team is ready and available
- [ ] Maintenance window scheduled
- [ ] Users notified of upcoming upgrade
- [ ] Backups verified
- [ ] Rollback plan reviewed and understood

**Environment Ready:**
- [ ] .NET 10 SDK installed on dev machine
- [ ] .NET 10 SDK available for GitHub runner
- [ ] .NET 10 Hosting Bundle downloaded (not installed yet)
- [ ] Test IIS environment available
- [ ] Monitoring tools ready

**Documentation Ready:**
- [ ] Release notes reviewed
- [ ] Breaking changes documented
- [ ] Upgrade plan reviewed by team
- [ ] Communication plan ready

---

## Post-Upgrade Checklist

**Immediate (First Hour):**
- [ ] Application running successfully
- [ ] All smoke tests passed
- [ ] No critical errors in logs
- [ ] Core functionality verified

**First 24 Hours:**
- [ ] Application stable
- [ ] Performance acceptable
- [ ] No major issues reported
- [ ] Monitoring shows healthy metrics

**First Week:**
- [ ] No critical bugs discovered
- [ ] User feedback positive
- [ ] Performance stable
- [ ] Logs clean

**Completion:**
- [ ] Monitoring period complete (72+ hours)
- [ ] No rollback required
- [ ] Team satisfied with upgrade
- [ ] Users satisfied with performance
- [ ] Documentation complete and accurate
- [ ] Lessons learned documented
- [ ] Close upgrade tasks in TODO

---

## Notes and Recommendations

### When to Upgrade

**DO upgrade to .NET 10 if:**
- ✅ .NET 10 has been GA for 1-2 months
- ✅ Your NuGet packages support .NET 10
- ✅ You want latest features and performance
- ✅ You have time for thorough testing
- ✅ You can afford a rollback if needed

**DON'T upgrade to .NET 10 if:**
- ❌ .NET 10 just released (wait for stability)
- ❌ Critical production period (high traffic season)
- ❌ Limited testing resources
- ❌ Can't afford downtime
- ❌ .NET 9 is working perfectly fine

**Consider staying on .NET 9 until .NET 12 (LTS) if:**
- You prefer LTS versions only
- Production stability is critical
- Upgrade cycles are expensive
- .NET 9 meets all your needs

### Best Practices

1. **Wait for Stability:** Don't upgrade on GA day. Wait 1-2 months for patches.
2. **Test Thoroughly:** Spend more time testing than upgrading.
3. **Stage First:** Always deploy to staging before production.
4. **Monitor Closely:** Watch the first 72 hours carefully.
5. **Have Rollback Ready:** Test rollback procedure before upgrade.
6. **Communicate Clearly:** Keep users and team informed.
7. **Document Everything:** Record what worked and what didn't.

### Common Pitfalls to Avoid

- ❌ Upgrading too soon after .NET 10 release
- ❌ Not testing thoroughly in staging
- ❌ Skipping package updates
- ❌ Not reading breaking changes
- ❌ Upgrading during peak usage times
- ❌ Not having a rollback plan
- ❌ Not monitoring after deployment
- ❌ Assuming backward compatibility

---

## References

- .NET 10 Documentation: https://learn.microsoft.com/en-us/dotnet/core/whats-new/dotnet-10
- .NET 10 Breaking Changes: https://learn.microsoft.com/en-us/dotnet/core/compatibility/10.0
- .NET Support Policy: https://dotnet.microsoft.com/platform/support/policy
- ASP.NET Core 10.0: https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-10.0
- Migration Guide: https://learn.microsoft.com/en-us/aspnet/core/migration/90-to-100
- .NET Release Schedule: https://github.com/dotnet/core/blob/main/releases.md
- C# 14 Features: https://learn.microsoft.com/en-us/dotnet/csharp/whats-new/csharp-14

---

**Document Owner:** WTE Development Team
**Created:** 2025-11-12
**Status:** Draft - Ready for Review
**Next Review:** After .NET 10 GA Release

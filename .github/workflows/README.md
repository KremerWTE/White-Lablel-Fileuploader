# GitHub Workflows Documentation

> 📋 **New here?** Start with the [INDEX.md](INDEX.md) to find the right documentation for your needs.

## Documentation Quick Links

- 📋 [INDEX.md](INDEX.md) - **Start here** - Documentation navigator
- 🎯 [SETUP_GUIDE.md](SETUP_GUIDE.md) - Complete setup guide (first-time setup)
- ⚡ [QUICK_REFERENCE.md](QUICK_REFERENCE.md) - Quick commands for daily use
- 📖 [README.md](README.md) - This file (workflow overview and reference)

---

## Overview

This directory contains GitHub Actions workflows for CI/CD automation:

1. **`stage-build-test.yml`** - Build and test pipeline for the `stage` branch (QA environment)
2. **`deploy-to-iis.yml`** - Full CI/CD pipeline for the `main` branch (Production deployment)

---

## Workflow 1: Stage Build and Test

**Trigger:** Push to `stage` branch or PR targeting `stage`
**Purpose:** Quality assurance - build and test code before merging to main

### What it does:
1. ✅ Checks out code from `stage` branch
2. ✅ Installs .NET 9.0 SDK
3. ✅ Restores NuGet packages
4. ✅ Builds solution in Release mode
5. ✅ Runs all unit tests
6. ✅ Publishes test results
7. ✅ Provides build summary

### When to use:
- Push changes to `stage` branch for testing
- Create PR from feature branch to `stage` for QA review
- Manual trigger via GitHub Actions UI

---

## Workflow 2: Deploy to IIS Production

**Trigger:** Push to `main` branch or manual trigger
**Purpose:** Full deployment pipeline - build, test, and deploy to production IIS server

### What it does:

#### Job 1: Build and Test
1. ✅ Checks out code from `main` branch
2. ✅ Installs .NET 9.0 SDK
3. ✅ Restores NuGet packages
4. ✅ Builds solution in Release mode
5. ✅ **Runs all unit tests** (deployment blocked if tests fail)
6. ✅ Publishes test results
7. ✅ Publishes application files
8. ✅ Uploads artifacts for deployment job

#### Job 2: Deploy to IIS (runs only after tests pass)
1. ✅ Downloads published artifacts
2. ✅ Stops IIS Application Pool (WTE_File_Uploader)
3. ✅ Creates backup of current deployment
4. ✅ Deploys files to D:\Websites\WTE_File_Uploader
5. ✅ Starts IIS Application Pool
6. ✅ Notifies on success/failure
7. ✅ Requires manual approval (production environment)

#### Job 3: Post-Deployment Verification (runs after deployment)
1. ✅ Waits for application to initialize
2. ✅ Runs smoke test (checks homepage accessibility)
3. ✅ Provides deployment summary

### When to use:
- Merge PR from `stage` to `main` after QA approval
- Manual deployment via GitHub Actions UI
- Hotfix deployments (with caution)

---

## 🖥️ Runner Configuration

### Production Workflow (deploy-to-iis.yml)

**Uses:** Organization-level self-hosted Windows runner

**Runner Configuration:**
- **Runner Name:** `wte_apps3`
- **Organization:** https://github.com/wtesolutions
- **Labels:** `wte_apps3`, `webapi`, `api`
- **Server:** WTE Apps Server 3 (Windows Server)
- **Scope:** Organization-wide (shared across all repositories)

**Why self-hosted?**
- ✅ Direct access to IIS server (no remote deployment needed)
- ✅ Faster deployments (local network)
- ✅ No GitHub Actions minutes consumed
- ✅ Access to local resources and configurations
- ✅ One runner serves all organization repositories

**Jobs on self-hosted runner (wte_apps3):**
- Build and Test
- Deploy to IIS
- Post-Deployment Verification

**Jobs on GitHub-hosted runner:**
- Email Notification (uses `ubuntu-latest`)

### Stage Workflow (stage-build-test.yml)

**Uses:** GitHub-hosted runner (`windows-latest`)

**Why GitHub-hosted?**
- ✅ Consistent environment for testing
- ✅ No maintenance required
- ✅ Isolated from production
- ✅ Stage testing doesn't require IIS access

---

## 🚀 First Time Setup

**New to GitHub Actions?** See the complete setup guides:

📖 **[SETUP_GUIDE.md](SETUP_GUIDE.md)** - Comprehensive step-by-step guide covering:
- GitHub repository setup
- GitHub Actions runners (hosted vs self-hosted)
- GitHub Secrets configuration
- Branch protection rules
- Testing and troubleshooting

🖥️ **[SELF_HOSTED_RUNNER_SETUP.md](SELF_HOSTED_RUNNER_SETUP.md)** - Self-hosted runner setup:
- Runner installation and configuration
- Service account setup
- IIS permissions
- Runner labels configuration
- Security hardening
- Monitoring and maintenance
- Troubleshooting guide

🌐 **[IIS_DEPLOYMENT_GUIDE.md](IIS_DEPLOYMENT_GUIDE.md)** - IIS deployment configuration:
- IIS site and app pool setup
- Directory structure and permissions
- Automated deployment process
- Manual deployment operations
- Rollback procedures
- Troubleshooting and monitoring

---

## IIS Production Configuration

The deployment workflow deploys directly to IIS using PowerShell on the self-hosted runner:

| Configuration | Value |
|--------------|-------|
| **Physical Path** | `D:\Websites\WTE_File_Uploader` |
| **IIS Site Name** | `WTE_File_Uploader` |
| **App Pool Name** | `WTE_File_Uploader` |
| **Backup Location** | `D:\Websites\Backups\WTE_File_Uploader_YYYYMMDD_HHMMSS` |
| **Backups Retained** | Last 5 deployments |

### Deployment Process:
1. Stop Application Pool
2. Create timestamped backup of current deployment
3. Deploy new files (preserves appsettings.Production.json)
4. Start Application Pool
5. Run smoke tests

## Required GitHub Secrets

Configure these secrets in your GitHub repository for email notifications:
**Settings → Secrets and variables → Actions → New repository secret**

| Secret Name | Description | Example Value |
|-------------|-------------|---------------|
| `NOTIFICATION_EMAIL_USERNAME` | SMTP username (SocketLabs Server ID) | `server12345` |
| `NOTIFICATION_EMAIL_PASSWORD` | SMTP password | `your-smtp-password` |
| `NOTIFICATION_EMAIL_FROM` | Sender email address | `notifications@wte.net` |
| `NOTIFICATION_EMAIL_RECIPIENTS` | Recipient email addresses (comma-separated) | `dev@wte.net,ops@wte.net` |

### How to add secrets:
1. Go to your GitHub repository
2. Click **Settings** → **Secrets and variables** → **Actions**
3. Click **New repository secret**
4. Add each secret listed above
5. Click **Add secret**

**Email setup instructions:** See [EMAIL_NOTIFICATION_SETUP.md](EMAIL_NOTIFICATION_SETUP.md)
**Detailed instructions:** See [SETUP_GUIDE.md - Part 4](SETUP_GUIDE.md#part-4-github-secrets-configuration)

---

## Workflow Execution Flow

```
┌─────────────────────────────────────────────────────────┐
│ Developer pushes code to 'stage' branch                 │
└────────────────────┬────────────────────────────────────┘
                     │
                     ▼
┌─────────────────────────────────────────────────────────┐
│ Stage Workflow: Build + Test                           │
│ ✅ Build succeeds                                       │
│ ✅ All 16 unit tests pass                              │
└────────────────────┬────────────────────────────────────┘
                     │
                     ▼
┌─────────────────────────────────────────────────────────┐
│ QA reviews and approves                                 │
│ PR from 'stage' → 'main' created                       │
└────────────────────┬────────────────────────────────────┘
                     │
                     ▼
┌─────────────────────────────────────────────────────────┐
│ PR merged to 'main' branch                             │
└────────────────────┬────────────────────────────────────┘
                     │
                     ▼
┌─────────────────────────────────────────────────────────┐
│ Deployment Workflow Triggered                           │
│                                                          │
│ Job 1: Build and Test                                  │
│ ✅ Build succeeds                                       │
│ ✅ All unit tests pass                                 │
│ ✅ Artifacts created                                   │
└────────────────────┬────────────────────────────────────┘
                     │
                     ▼
┌─────────────────────────────────────────────────────────┐
│ Job 2: Deploy to IIS                                   │
│ ⏸️  Waits for manual approval (production environment) │
│ ✅ Approval granted                                     │
│ ✅ Stop Application Pool (WTE_File_Uploader)           │
│ ✅ Create backup to D:\Websites\Backups               │
│ ✅ Deploy files to D:\Websites\WTE_File_Uploader      │
│ ✅ Start Application Pool                              │
│ ✅ Deployment succeeds                                 │
└────────────────────┬────────────────────────────────────┘
                     │
                     ▼
┌─────────────────────────────────────────────────────────┐
│ Job 3: Post-Deployment Verification                    │
│ ✅ Wait 30 seconds for app initialization             │
│ ✅ Smoke test: Homepage accessible                     │
│ ✅ Deployment summary generated                        │
└─────────────────────────────────────────────────────────┘
```

---

## Branch Strategy

### Recommended Git Flow:

1. **Feature Development**
   - Create feature branch from `stage`: `feature/my-new-feature`
   - Develop and test locally
   - Push to remote feature branch

2. **Quality Assurance (Stage)**
   - Create PR: `feature/my-new-feature` → `stage`
   - Stage workflow runs automatically
   - Review build and test results
   - Merge after approval

3. **Production Deployment (Main)**
   - Create PR: `stage` → `main`
   - Deployment workflow runs automatically
   - Tests must pass before deployment
   - Manual approval required
   - Merge and deploy

### Branch Protection Rules (Recommended):

**For `stage` branch:**
- ✅ Require pull request reviews (1 approval)
- ✅ Require status checks to pass (Stage workflow)
- ✅ Require branches to be up to date

**For `main` branch:**
- ✅ Require pull request reviews (2 approvals)
- ✅ Require status checks to pass (Build + Test job)
- ✅ Require branches to be up to date
- ✅ Include administrators

---

## Manual Workflow Triggers

Both workflows support manual triggering:

1. Go to **Actions** tab in GitHub
2. Select the workflow you want to run
3. Click **Run workflow** button
4. Select the branch
5. Click **Run workflow**

### Use cases:
- Re-deploy after IIS server maintenance
- Deploy hotfix to production
- Re-run tests after transient failure

---

## Troubleshooting

### Tests fail on GitHub but pass locally
- Check .NET version mismatch
- Ensure all test dependencies are restored
- Review test output in GitHub Actions logs

### Deployment fails with authentication error
- Verify `IIS_DEPLOY_USERNAME` has IIS Manager permissions
- Check `IIS_DEPLOY_PASSWORD` is correct
- Ensure Web Deploy is installed on IIS server

### Deployment fails with "site not found"
- Verify `IIS_SITE_NAME` matches exact IIS website name
- Check IIS website exists and is running
- Review IIS Manager permissions

### Smoke test fails after deployment
- Check if application pool started successfully
- Review IIS application logs
- Verify firewall allows access to IIS server
- Ensure SSL certificate is valid

---

## Testing the Workflows

### Test Stage Workflow:
```bash
# Create test branch
git checkout -b feature/test-workflow

# Make a small change
echo "# Test" >> README.md

# Commit and push to stage
git checkout stage
git merge feature/test-workflow
git push origin stage

# Check GitHub Actions tab for workflow run
```

### Test Deployment Workflow:
```bash
# After stage tests pass, merge to main
git checkout main
git merge stage
git push origin main

# Check GitHub Actions tab
# Approve deployment when prompted
```

---

## Current Test Coverage

**Unit Tests:** 16 tests (all passing)

### S3ServiceTests:
- ✅ GeneratePreSignedUploadUrlAsync - Valid input
- ✅ GeneratePreSignedUploadUrlAsync - Preserves file extension
- ✅ GeneratePreSignedUploadUrlAsync - S3 path includes date structure
- ✅ GeneratePreSignedUploadUrlAsync - Empty filename validation
- ✅ GeneratePreSignedUploadUrlAsync - Empty content type validation
- ✅ GeneratePreSignedUploadUrlAsync - Path traversal sanitization
- ✅ GeneratePreSignedDownloadUrl - Valid input
- ✅ GeneratePreSignedDownloadUrl - Empty S3 path validation
- ✅ Constructor - Missing AWS access key validation
- ✅ Constructor - Valid configuration creates service
- ✅ Additional edge case tests

### Next Steps:
- Add tests for RateLimitService (TODO #4)
- Add tests for EmailService (TODO #4)
- Add tests for AdminAuthService (TODO #4)
- Add integration tests for full upload workflow

---

## Deployment Checklist

Before first production deployment:

- [ ] Configure all GitHub Secrets
- [ ] Install Web Deploy on IIS server
- [ ] Create IIS website (`IIS_SITE_NAME`)
- [ ] Configure deployment user permissions
- [ ] Test deployment to staging environment first
- [ ] Set up branch protection rules
- [ ] Configure environment approvers for production
- [ ] Update `appsettings.json` with environment variables
- [ ] Test smoke test URL (https://fileuploader.wte.net)

---

## Maintenance

### Weekly:
- Review GitHub Actions usage (free tier: 2000 minutes/month)
- Check for failed workflow runs
- Update dependencies if security alerts

### Monthly:
- Review and update .NET SDK version
- Check for GitHub Actions version updates
- Audit deployment logs

### Quarterly:
- Review and update branch protection rules
- Rotate deployment credentials
- Review test coverage and add new tests

---

## Support

For issues with workflows:
1. Check GitHub Actions logs
2. Review workflow YAML syntax
3. Verify GitHub Secrets are configured correctly
4. Test deployment user permissions manually
5. Check IIS server logs

For application issues:
1. Review application logs (Serilog)
2. Check IIS application pool status
3. Verify database connectivity
4. Review S3 permissions and CORS

---

**Last Updated:** 2025-11-10
**Workflows Version:** 1.0
**Maintained by:** WTE Development Team

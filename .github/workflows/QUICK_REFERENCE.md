# GitHub Workflows - Quick Reference Guide

**Quick commands and procedures for daily operations**

---

## Common Tasks

### 1. Deploy to Production

```bash
# Step 1: Ensure stage branch is up to date
git checkout stage
git pull origin stage

# Step 2: Create PR to main
# Go to GitHub → Pull Requests → New PR
# Base: main ← Compare: stage

# Step 3: Get approvals and merge

# Step 4: Workflow starts automatically
# Go to Actions tab → Monitor deployment

# Step 5: When prompted, approve deployment
# Click "Review deployments" → Approve
```

**Time:** ~5-10 minutes

---

### 2. Rollback a Deployment

If a deployment breaks production:

**Option A: Quick Rollback (Redeploy Previous Version)**

```bash
# Find the last working commit
git log --oneline main

# Example: Last working commit was abc1234
git checkout main
git revert HEAD --no-commit  # Revert the breaking commit
git commit -m "Rollback: Revert breaking changes"
git push origin main

# Workflow will automatically deploy previous version
```

**Option B: Force Rollback via GitHub**

1. Go to **Actions** tab
2. Find the last successful deployment workflow
3. Click **Re-run all jobs**
4. Approve when prompted

**Time:** ~3-5 minutes

---

### 3. Run Tests Manually

```bash
# Local testing
dotnet test --verbosity detailed

# Trigger stage workflow without code changes
# Go to Actions → Stage - Build and Test → Run workflow
# Select branch: stage
# Click "Run workflow"
```

---

### 4. Check Deployment Status

**Via GitHub:**
1. Go to **Actions** tab
2. Click on the latest workflow run
3. Check each job status (green = success, red = failed)

**Via IIS Server:**

```powershell
# Check if website is running
Get-Website -Name "WTEFileUploader"

# Check application pool status
Get-WebAppPoolState -Name "DefaultAppPool"

# Check recent logs
Get-Content C:\inetpub\WTEFileUploader\logs\stdout_*.log -Tail 50
```

---

### 5. Update GitHub Secrets

If credentials change (e.g., password rotation):

1. Go to **Settings** → **Secrets and variables** → **Actions**
2. Find the secret to update (e.g., `IIS_DEPLOY_PASSWORD`)
3. Click the secret name
4. Click **Update secret**
5. Enter new value
6. Click **Update secret**

**No code changes needed - next deployment will use new secrets.**

---

### 6. Temporarily Disable Deployments

If you need to prevent deployments (e.g., during maintenance):

**Method 1: Pause Workflow (Quick)**

1. Go to **Actions** tab
2. Click **Disable workflow** button on deploy-to-iis.yml
3. Re-enable when ready

**Method 2: Lock Branch (More Secure)**

1. Go to **Settings** → **Branches**
2. Edit `main` branch protection rule
3. ✅ Enable **Lock branch** (read-only)
4. Save changes
5. Unlock when ready

---

### 7. View Failed Deployment Logs

```bash
# GitHub Actions logs
# Go to Actions → Failed workflow → Click on failed job → View logs

# IIS Server logs
# Connect to server via RDP

# Application logs
Get-Content C:\inetpub\WTEFileUploader\logs\stdout_*.log -Tail 100

# IIS logs
Get-Content C:\inetpub\logs\LogFiles\W3SVC1\*.log -Tail 100

# Windows Event Viewer
eventvwr.msc
# Navigate to: Windows Logs → Application
# Filter by: Source = "IIS AspNetCore Module V2"
```

---

### 8. Re-run Failed Deployment

1. Go to **Actions** tab
2. Click on the failed workflow
3. Click **Re-run failed jobs**
4. Or click **Re-run all jobs** to start fresh

---

### 9. Skip Tests (Emergency Only)

**⚠️ Not recommended! Only for critical hotfixes.**

Temporarily modify workflow:

```yaml
# Edit: .github/workflows/deploy-to-iis.yml

- name: Run unit tests
  continue-on-error: true  # Add this line
  run: dotnet test --configuration Release --no-build --verbosity normal
```

Commit and push:
```bash
git add .github/workflows/deploy-to-iis.yml
git commit -m "HOTFIX: Temporarily skip tests"
git push origin main
```

**⚠️ IMPORTANT: Revert this change immediately after hotfix!**

---

### 10. Monitor Workflow Costs (GitHub-Hosted Runners)

```bash
# Check usage
# Go to Settings → Billing and plans → Plans and usage
# Scroll to "Actions" section

# Free tier: 2000 minutes/month
# After that: $0.008/minute

# Calculation example:
# Average workflow: 5 minutes
# 10 deployments/month = 50 minutes
# Well within free tier!
```

---

### 11. Restart Self-Hosted Runner

If using self-hosted runner and it's offline:

```powershell
# Connect to runner machine via RDP

# Check service status
Get-Service actions.runner.*

# Restart service
Restart-Service actions.runner.*

# Verify it's running
Get-Service actions.runner.*
# Status should be: Running

# Check in GitHub
# Go to Settings → Actions → Runners
# Runner should show green dot (online)
```

---

### 12. Update Workflow Files

```bash
# Edit workflows locally
code .github/workflows/deploy-to-iis.yml

# Test syntax
# Use: https://www.yamllint.com/

# Commit and push
git add .github/workflows/
git commit -m "Update deployment workflow"
git push origin main

# Workflow changes apply immediately (no approval needed)
```

---

### 13. Add New Environment Variable

If application needs new configuration:

**Step 1: Add to appsettings.json**
```json
{
  "NewFeature": {
    "ApiKey": "placeholder"
  }
}
```

**Step 2: Configure on IIS Server**

```powershell
# Set environment variable for app pool
$appPoolPath = "IIS:\AppPools\DefaultAppPool"
Set-ItemProperty $appPoolPath -Name processModel.environmentVariables `
  -Value @{"NewFeature__ApiKey"="actual-api-key"}

# Restart app pool
Restart-WebAppPool -Name "DefaultAppPool"
```

**Step 3: Deploy normally** - environment variable persists across deployments

---

### 14. Test Deployment Without Merging

Use workflow_dispatch (manual trigger):

```bash
# Push your branch to GitHub
git push origin feature/my-changes

# Go to Actions → Deploy to IIS Production → Run workflow
# Select branch: feature/my-changes
# Click "Run workflow"

# ⚠️ Only works if you update workflow trigger:
```

Add to `deploy-to-iis.yml`:
```yaml
on:
  push:
    branches: [ main ]
  workflow_dispatch:  # Already exists - allows manual trigger on any branch
    inputs:
      branch:
        description: 'Branch to deploy'
        required: false
        default: 'main'
```

---

### 15. Emergency: Stop Deployment Mid-Flight

If deployment is running but you need to stop it:

1. Go to **Actions** tab
2. Click on the running workflow
3. Click **Cancel workflow** button (top right)
4. Confirm cancellation

**Note:** This stops the workflow but doesn't rollback changes already made!

---

## Useful Commands

### Git Operations

```bash
# Check current branch
git branch

# Switch branches
git checkout stage
git checkout main

# Create feature branch
git checkout -b feature/my-feature stage

# View recent commits
git log --oneline -10

# Compare branches
git diff main..stage
```

### IIS Management

```powershell
# List all websites
Get-Website

# List all app pools
Get-IISAppPool

# Restart website
Restart-Website -Name "WTEFileUploader"

# Restart app pool
Restart-WebAppPool -Name "DefaultAppPool"

# Check site bindings
Get-WebBinding -Name "WTEFileUploader"

# View site physical path
(Get-Website -Name "WTEFileUploader").physicalPath
```

### Web Deploy Testing

```powershell
# Test connection from local machine
cd "C:\Program Files\IIS\Microsoft Web Deploy V3"

$server = "fileuploader.wte.net"
$user = "GitHubDeployer"
$pass = "YourPassword"

.\msdeploy.exe -verb:dump `
  -source:contentPath="C:\inetpub\WTEFileUploader",computerName="https://${server}:8172/msdeploy.axd",username=$user,password=$pass,authType="Basic" `
  -allowUntrusted
```

### Logs and Diagnostics

```powershell
# View recent ASP.NET Core logs
Get-Content C:\inetpub\WTEFileUploader\logs\stdout_*.log -Tail 50 -Wait

# View IIS access logs
Get-Content C:\inetpub\logs\LogFiles\W3SVC1\*.log -Tail 50

# Check application pool events
Get-EventLog -LogName Application -Source "IIS*" -Newest 50

# Test web deploy connection
Test-NetConnection -ComputerName fileuploader.wte.net -Port 8172

# Test HTTPS endpoint
Invoke-WebRequest -Uri "https://fileuploader.wte.net" -UseBasicParsing
```

---

## Workflow Status Indicators

### Build Status

| Status | Meaning | Action Needed |
|--------|---------|---------------|
| ✅ Success | Build and tests passed | None - proceed |
| ❌ Failed | Build or tests failed | Check logs, fix code |
| ⏸️ Waiting | Awaiting approval | Review and approve |
| 🔄 In Progress | Currently running | Wait for completion |
| ⊘ Cancelled | User cancelled workflow | Re-run if needed |
| ⊗ Skipped | Job was skipped | Check dependencies |

### Deployment Status

| Job Status | Meaning | Next Step |
|------------|---------|-----------|
| **Job 1: Build and Test** | Running | Wait for completion |
| **Job 1: ✅ Success** | Tests passed | Job 2 will start |
| **Job 1: ❌ Failed** | Tests failed | Fix tests, redeploy |
| **Job 2: ⏸️ Waiting for approval** | Manual approval needed | Approve deployment |
| **Job 2: 🔄 Deploying** | Pushing to IIS | Wait for completion |
| **Job 2: ✅ Deployed** | Files on server | Job 3 will run |
| **Job 3: Running smoke tests** | Testing site | Wait for verification |
| **Job 3: ✅ Success** | Site is live | Deployment complete! |

---

## Contact Information

**For workflow issues:**
- Check: [SETUP_GUIDE.md](SETUP_GUIDE.md) - Troubleshooting section
- Check: [README.md](README.md) - Workflow documentation

**For application issues:**
- Check application logs on IIS server
- Check Event Viewer for .NET errors
- Review `docs/` folder for application documentation

**For infrastructure issues:**
- Contact your system administrator
- Check IIS server status
- Verify network connectivity

---

## Quick Troubleshooting

### Deployment fails with "Authentication Failed"
→ Check GitHub Secrets are correct (Settings → Secrets)

### Tests fail but pass locally
→ Check .NET version matches (local vs workflow)

### Site shows 500 error after deployment
→ Check .NET 9.0 runtime is installed on IIS server

### Workflow doesn't start
→ Check you pushed to correct branch (`stage` or `main`)

### Runner shows offline
→ Restart runner service: `Restart-Service actions.runner.*`

### Can't approve deployment
→ Check you're added as "Required reviewer" in Environment settings

---

**Last Updated:** 2025-11-10
**For detailed setup:** See [SETUP_GUIDE.md](SETUP_GUIDE.md)
**For workflow overview:** See [README.md](README.md)

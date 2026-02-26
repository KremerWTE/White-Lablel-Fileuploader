# Self-Hosted GitHub Actions Runner Setup Guide

**Purpose:** Configure a self-hosted Windows runner for production deployments
**Last Updated:** 2025-11-12
**Target:** Windows Server with IIS (WTE Apps Server 3)
**Organization:** https://github.com/wtesolutions

---

## Overview

The production deployment workflow (`deploy-to-iis.yml`) uses a **organization-level self-hosted runner** to:
- Build and test the application locally
- Deploy directly to IIS on the same server
- Run post-deployment verification
- Avoid data transfer costs and improve performance
- Serve all repositories in the wtesolutions organization

**Runner Configuration:**
- **Runner Name:** `wte_apps3`
- **Server:** WTE Apps Server 3 (Windows Server with IIS)
- **Scope:** Organization-level (shared across all repositories)
- **Organization:** https://github.com/wtesolutions
- **Labels:** `wte_apps3`, `webapi`, `api`

---

## Prerequisites

### Server Requirements

**Operating System:**
- Windows Server 2019 or later
- Windows 10/11 Pro (for testing)

**Software Required:**
- .NET 9.0 SDK
- IIS (Internet Information Services)
- Git
- PowerShell 5.1 or later
- Web Deploy (MSDeploy)

**Hardware Recommendations:**
- CPU: 4+ cores
- RAM: 8+ GB
- Disk: 50+ GB free space
- Network: Stable internet connection

**Permissions Required:**
- Local Administrator rights (for runner installation)
- IIS Manager access
- Ability to run services

---

## Step 1: Install Prerequisites

### 1.1 Install .NET 9.0 SDK

```powershell
# Download .NET 9.0 SDK
$url = "https://dotnet.microsoft.com/download/dotnet/9.0"
Start-Process $url

# Or use winget
winget install Microsoft.DotNet.SDK.9

# Verify installation
dotnet --version
# Should output: 9.0.x
```

### 1.2 Install Git

```powershell
# Download Git for Windows
winget install Git.Git

# Verify installation
git --version
# Should output: git version 2.x.x
```

### 1.3 Install IIS (if not already installed)

```powershell
# Install IIS and management tools
Install-WindowsFeature -Name Web-Server -IncludeManagementTools

# Install ASP.NET Core Hosting Bundle
$url = "https://dotnet.microsoft.com/download/dotnet/9.0"
# Download and install .NET 9.0 Hosting Bundle
# This enables IIS to host .NET 9.0 applications

# Restart IIS after installation
iisreset
```

### 1.4 Install Web Deploy

```powershell
# Download Web Deploy 3.6
$url = "https://www.iis.net/downloads/microsoft/web-deploy"
Start-Process $url

# Or download directly
Invoke-WebRequest -Uri "https://download.microsoft.com/download/0/1/D/01DC28EA-638C-4A22-A57B-4CEF97755C6C/WebDeploy_amd64_en-US.msi" -OutFile "WebDeploy.msi"

# Install Web Deploy
Start-Process msiexec.exe -ArgumentList "/i WebDeploy.msi /quiet /norestart" -Wait

# Verify installation
Get-Service -Name "Web Management Service" -ErrorAction SilentlyContinue
```

---

## Step 2: Prepare the Runner User Account

### 2.1 Create Dedicated Service Account (Recommended)

```powershell
# Create a dedicated user for the runner
$username = "GitHubRunner"
$password = ConvertTo-SecureString "YourSecurePassword123!" -AsPlainText -Force

New-LocalUser -Name $username -Password $password -Description "GitHub Actions Runner Service Account" -PasswordNeverExpires

# Add to required groups
Add-LocalGroupMember -Group "Administrators" -Member $username
# Note: Administrator rights required for IIS management
```

### 2.2 Grant IIS Permissions

```powershell
# Grant permissions to IIS directories
$sitePath = "C:\inetpub\wwwroot\FileUploader"
$acl = Get-Acl $sitePath

$accessRule = New-Object System.Security.AccessControl.FileSystemAccessRule(
    $username,
    "FullControl",
    "ContainerInherit,ObjectInherit",
    "None",
    "Allow"
)

$acl.SetAccessRule($accessRule)
Set-Acl $sitePath $acl
```

---

## Step 3: Download and Configure Runner

### 3.1 Get Runner Registration Token

**IMPORTANT:** This runner is configured at the **organization level**, not repository level.

1. **Navigate to Organization Settings:**
   - Go to https://github.com/wtesolutions
   - Click **Settings** (in the organization menu)
   - Click **Actions** → **Runners**
   - Click **New runner** → **New self-hosted runner**
   - Select **Windows** as the operating system

2. **Copy the Registration Token:**
   - GitHub will display download and configuration commands
   - Save the registration token (you'll need it in Step 3.3)
   - **Note:** You need organization owner/admin permissions to access this page

**Organization vs Repository Runners:**
- ✅ Organization runners are shared across all repositories in the organization
- ✅ More efficient - one runner serves multiple projects
- ✅ Centralized management and monitoring
- ✅ Consistent environment across all organization repositories

### 3.2 Download Runner Software

```powershell
# Create runner directory
New-Item -Path "C:\actions-runner" -ItemType Directory -Force
cd C:\actions-runner

# Download the latest runner package (check GitHub for current version)
$runnerVersion = "2.311.0"  # Update to latest version
Invoke-WebRequest -Uri "https://github.com/actions/runner/releases/download/v$runnerVersion/actions-runner-win-x64-$runnerVersion.zip" -OutFile "actions-runner.zip"

# Extract the runner
Add-Type -AssemblyName System.IO.Compression.FileSystem
[System.IO.Compression.ZipFile]::ExtractToDirectory("$PWD\actions-runner.zip", "$PWD")

# Verify extraction
dir
# Should see: config.cmd, run.cmd, and other runner files
```

### 3.3 Configure the Runner

```powershell
# Run configuration script
.\config.cmd

# You will be prompted for:
# 1. GitHub URL: https://github.com/wtesolutions
#    IMPORTANT: Use the organization URL, not repository URL
# 2. Registration token: [paste token from Step 3.1]
# 3. Runner name: wte_apps3
#    IMPORTANT: Use exactly "wte_apps3" as the name
# 4. Runner labels: wte_apps3,webapi,api
#    IMPORTANT: Use exactly these three labels (no spaces)
# 5. Work folder: [press Enter for default _work]
```

**Example Configuration:**

```
# URL of the runner:
https://github.com/wtesolutions

# Registration token:
[paste your token here]

# Name of the runner:
wte_apps3

# This runner will replace any existing runner with the same name. (Y/N):
N

# Labels for this runner (comma separated):
wte_apps3,webapi,api

# Work folder (press Enter to use _work):
[press Enter]

# Run as service? (Y/N):
Y
```

**Important Notes:**
- The URL must be the **organization URL** (`https://github.com/wtesolutions`), not a repository URL
- The runner name must be **exactly** `wte_apps3`
- The labels must be **exactly** `wte_apps3,webapi,api` (comma-separated, no spaces)
- The runner will be available to **all repositories** in the wtesolutions organization
- Workflows can target this runner using the labels: `[wte_apps3, webapi, api]`

### 3.4 Install Runner as Windows Service

```powershell
# Install as service (requires Administrator PowerShell)
.\svc.cmd install

# Start the service
.\svc.cmd start

# Verify service is running
Get-Service actions.runner.*
# Should show: Running

# Check runner status
.\run.cmd --check
```

---

## Step 4: Configure Runner Labels

The workflow expects these specific labels:
- `self-hosted` - Automatically added
- `windows` - Indicates Windows OS
- `production` - Indicates production environment

**Verify Labels:**

1. Go to GitHub repository → Settings → Actions → Runners
2. Click on your runner name
3. Verify labels show: `self-hosted`, `windows`, `production`

**To modify labels after installation:**

```powershell
# Stop the service
.\svc.cmd stop

# Uninstall service
.\svc.cmd uninstall

# Remove runner configuration
.\config.cmd remove

# Reconfigure with new labels
.\config.cmd
# Enter labels: self-hosted,windows,production

# Reinstall service
.\svc.cmd install
.\svc.cmd start
```

---

## Step 5: Configure Firewall Rules

### 5.1 Allow Outbound HTTPS

```powershell
# GitHub Actions requires outbound HTTPS (port 443)
New-NetFirewallRule -DisplayName "GitHub Actions Runner" `
    -Direction Outbound `
    -Action Allow `
    -Protocol TCP `
    -RemotePort 443 `
    -Description "Allow GitHub Actions runner to communicate with GitHub"
```

### 5.2 Required Domains

Ensure these domains are accessible:
- `github.com`
- `api.github.com`
- `*.actions.githubusercontent.com`
- `*.blob.core.windows.net` (for artifacts)
- `*.github.io`

**Test Connectivity:**

```powershell
# Test GitHub connectivity
Test-NetConnection github.com -Port 443

# Test Actions API
Invoke-WebRequest -Uri "https://api.github.com" -UseBasicParsing
```

---

## Step 6: Configure Runner Environment

### 6.1 Set Environment Variables

```powershell
# Set as System environment variables (requires Administrator)
[System.Environment]::SetEnvironmentVariable(
    "DOTNET_ROOT",
    "C:\Program Files\dotnet",
    [System.EnvironmentVariableTarget]::Machine
)

[System.Environment]::SetEnvironmentVariable(
    "PATH",
    "$env:PATH;C:\Program Files\dotnet;C:\Program Files\Git\cmd",
    [System.EnvironmentVariableTarget]::Machine
)

# Restart runner service to apply changes
Restart-Service actions.runner.*
```

### 6.2 Configure Git

```powershell
# Configure Git for the runner service account
git config --global user.name "GitHub Actions Runner"
git config --global user.email "runner@wte.net"
git config --global core.autocrlf true
git config --global core.longpaths true
```

---

## Step 7: Test the Runner

### 7.1 Verify Runner is Online

1. Go to GitHub repository → Settings → Actions → Runners
2. Your runner should show status: **Idle** (green dot)
3. If offline (gray dot), check:
   - Service is running: `Get-Service actions.runner.*`
   - Network connectivity
   - Firewall rules

### 7.2 Trigger a Test Workflow

**Option 1: Manual Workflow Dispatch**

1. Go to Actions → Deploy to IIS Production
2. Click **Run workflow**
3. Select `main` branch
4. Click **Run workflow**
5. Watch the workflow run on your self-hosted runner

**Option 2: Push to Main Branch**

```powershell
# Make a small test change
git checkout main
echo "# Test runner" >> TEST.md
git add TEST.md
git commit -m "Test self-hosted runner"
git push origin main

# Watch the workflow in GitHub Actions tab
```

### 7.3 Verify Runner Execution

In the workflow run:
- Build and Test job should show: **Runs on: production-runner-01**
- Deploy to IIS job should show: **Runs on: production-runner-01**
- Email notification should show: **Runs on: GitHub Actions** (GitHub-hosted)

---

## Step 8: Security Hardening

### 8.1 Limit Runner Access

```powershell
# Restrict runner service account permissions
# Grant only required permissions:
# - Read/Write to C:\actions-runner
# - Read/Write to IIS site directory
# - Execute permissions for .NET SDK, Git, PowerShell

# Remove unnecessary group memberships if possible
# Note: Administrator is required for IIS management
```

### 8.2 Enable Audit Logging

```powershell
# Enable security auditing for runner directory
auditpol /set /subcategory:"File System" /success:enable /failure:enable

# Monitor runner logs
Get-Content "C:\actions-runner\_diag\Runner_*.log" -Tail 50 -Wait
```

### 8.3 Regular Updates

```powershell
# Check for runner updates (run monthly)
cd C:\actions-runner
.\run.cmd --check

# Update runner if new version available
.\svc.cmd stop
.\svc.cmd uninstall

# Download new version and extract
# Then reconfigure and reinstall service
.\config.cmd
.\svc.cmd install
.\svc.cmd start
```

---

## Step 9: Monitoring and Maintenance

### 9.1 Monitor Runner Health

```powershell
# Check service status
Get-Service actions.runner.* | Format-Table -AutoSize

# View recent logs
Get-Content "C:\actions-runner\_diag\Runner_*.log" -Tail 100

# Check disk space (runner uses _work folder)
Get-PSDrive C | Select-Object Used,Free
```

### 9.2 Clean Up Old Workflow Runs

```powershell
# The _work folder can grow over time
# Clean up old build artifacts (optional)

cd C:\actions-runner\_work

# List directories older than 30 days
Get-ChildItem -Directory | Where-Object { $_.LastWriteTime -lt (Get-Date).AddDays(-30) }

# Remove old directories (careful!)
# Get-ChildItem -Directory | Where-Object { $_.LastWriteTime -lt (Get-Date).AddDays(-30) } | Remove-Item -Recurse -Force
```

### 9.3 Review Runner Logs

**Log Locations:**
- Runner logs: `C:\actions-runner\_diag\`
- Worker logs: `C:\actions-runner\_diag\Worker_*.log`
- Service logs: Windows Event Viewer → Applications and Services Logs

**Common Issues in Logs:**
- Network connectivity problems
- Permission errors
- .NET SDK not found
- Git authentication failures

---

## Troubleshooting

### Problem: Runner Shows Offline

**Solutions:**

1. **Check service status:**
   ```powershell
   Get-Service actions.runner.*
   # If stopped, start it:
   Start-Service actions.runner.*
   ```

2. **Check network connectivity:**
   ```powershell
   Test-NetConnection github.com -Port 443
   ```

3. **Review runner logs:**
   ```powershell
   Get-Content "C:\actions-runner\_diag\Runner_*.log" -Tail 50
   ```

4. **Restart runner service:**
   ```powershell
   Restart-Service actions.runner.*
   ```

---

### Problem: Build Fails with "dotnet not found"

**Solutions:**

1. **Verify .NET SDK installed:**
   ```powershell
   dotnet --version
   ```

2. **Check PATH environment variable:**
   ```powershell
   $env:PATH -split ';' | Select-String dotnet
   ```

3. **Restart runner service:**
   ```powershell
   Restart-Service actions.runner.*
   ```

---

### Problem: Deployment Fails with Permission Error

**Solutions:**

1. **Verify IIS permissions:**
   ```powershell
   $sitePath = "C:\inetpub\wwwroot\FileUploader"
   $acl = Get-Acl $sitePath
   $acl.Access | Where-Object { $_.IdentityReference -like "*GitHubRunner*" }
   ```

2. **Grant required permissions:**
   ```powershell
   $username = "GitHubRunner"
   $accessRule = New-Object System.Security.AccessControl.FileSystemAccessRule(
       $username, "FullControl", "ContainerInherit,ObjectInherit", "None", "Allow"
   )
   $acl.SetAccessRule($accessRule)
   Set-Acl $sitePath $acl
   ```

3. **Verify Web Deploy installed:**
   ```powershell
   Get-Service -Name "Web Management Service"
   ```

---

### Problem: Workflow Uses Wrong Runner

**Issue:** Workflow runs on GitHub-hosted instead of self-hosted

**Solutions:**

1. **Verify runner labels:**
   - Go to Settings → Actions → Runners
   - Check labels include: `self-hosted`, `windows`, `production`

2. **Check workflow configuration:**
   - Verify `runs-on: [self-hosted, windows, production]` in workflow file

3. **Ensure runner is online:**
   - Runner should show green "Idle" status in GitHub

---

### Problem: High Disk Usage

**Solutions:**

1. **Clean up old artifacts:**
   ```powershell
   cd C:\actions-runner\_work
   # Review large directories
   Get-ChildItem -Directory | Sort-Object -Property { (Get-ChildItem $_ -Recurse | Measure-Object -Property Length -Sum).Sum } -Descending | Select-Object Name, @{Name="Size(GB)";Expression={"{0:N2}" -f ((Get-ChildItem $_ -Recurse | Measure-Object -Property Length -Sum).Sum / 1GB)}}
   ```

2. **Configure artifact retention:**
   - Reduce retention days in workflow (currently 7 days)

3. **Add cleanup job to workflow:**
   ```yaml
   - name: Cleanup old artifacts
     run: |
       Get-ChildItem "$env:GITHUB_WORKSPACE\.." -Directory |
       Where-Object { $_.LastWriteTime -lt (Get-Date).AddDays(-7) } |
       Remove-Item -Recurse -Force
   ```

---

## Runner Maintenance Schedule

### Weekly

- [ ] Check runner status (online/offline)
- [ ] Review error logs
- [ ] Verify disk space > 10 GB free

### Monthly

- [ ] Check for runner software updates
- [ ] Review and clean old workflow artifacts
- [ ] Test workflow execution
- [ ] Verify .NET SDK is current version

### Quarterly

- [ ] Update runner software to latest version
- [ ] Review security settings
- [ ] Audit runner permissions
- [ ] Test disaster recovery (reinstall runner)

---

## Comparison: Self-Hosted vs GitHub-Hosted

| Feature | Self-Hosted | GitHub-Hosted |
|---------|-------------|---------------|
| **Cost** | No GitHub Actions minutes used | Consumes minutes |
| **Performance** | Depends on hardware | Consistent |
| **Local Access** | Direct IIS access | Requires remote deployment |
| **Maintenance** | Requires updates/monitoring | Managed by GitHub |
| **Security** | Your responsibility | Managed by GitHub |
| **Customization** | Full control | Limited |
| **Network** | On your network | GitHub's network |

**When to Use Self-Hosted:**
- ✅ Deploying to on-premises IIS
- ✅ Need access to local resources
- ✅ High deployment frequency
- ✅ Large repository/artifacts
- ✅ Want to reduce costs

**When to Use GitHub-Hosted:**
- ✅ Simple cloud deployments
- ✅ Don't want maintenance overhead
- ✅ Need consistent environment
- ✅ Low deployment frequency

---

## Additional Resources

**GitHub Documentation:**
- [About self-hosted runners](https://docs.github.com/en/actions/hosting-your-own-runners/about-self-hosted-runners)
- [Adding self-hosted runners](https://docs.github.com/en/actions/hosting-your-own-runners/adding-self-hosted-runners)
- [Using self-hosted runners in a workflow](https://docs.github.com/en/actions/hosting-your-own-runners/using-self-hosted-runners-in-a-workflow)

**Related Documentation:**
- `.github/workflows/README.md` - Workflow overview
- `.github/workflows/SETUP_GUIDE.md` - Complete workflow setup
- `.github/workflows/QUICK_REFERENCE.md` - Daily operations

---

## Summary Checklist

Before workflows can use the self-hosted runner:

- [ ] Windows Server with IIS configured
- [ ] .NET 9.0 SDK installed
- [ ] Git installed
- [ ] Web Deploy installed
- [ ] Runner downloaded and extracted to `C:\actions-runner`
- [ ] Runner configured with labels: `self-hosted`, `windows`, `production`
- [ ] Runner installed as Windows service
- [ ] Service is running and shows "Idle" in GitHub
- [ ] Firewall allows outbound HTTPS (port 443)
- [ ] GitHub Secrets configured (IIS_SERVER_HOST, etc.)
- [ ] Test workflow executed successfully

---

**Last Updated:** 2025-11-11
**Created By:** Claude Code
**Status:** Ready for implementation

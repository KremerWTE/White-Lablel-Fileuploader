# Complete GitHub Workflows Setup Guide

**Last Updated:** 2025-11-10
**For:** WTE File Upload Portal
**Target Audience:** Developers and DevOps engineers with no prior GitHub Actions experience

---

## Table of Contents

1. [Overview](#overview)
2. [Prerequisites](#prerequisites)
3. [Part 1: GitHub Repository Setup](#part-1-github-repository-setup)
4. [Part 2: GitHub Actions Runners](#part-2-github-actions-runners)
5. [Part 3: IIS Server Configuration](#part-3-iis-server-configuration)
6. [Part 4: GitHub Secrets Configuration](#part-4-github-secrets-configuration)
7. [Part 5: Branch Protection Rules](#part-5-branch-protection-rules)
8. [Part 6: Testing the Workflows](#part-6-testing-the-workflows)
9. [Part 7: Troubleshooting](#part-7-troubleshooting)
10. [Part 8: Maintenance](#part-8-maintenance)

---

## Overview

### What Are GitHub Workflows?

GitHub workflows are automated processes that run when specific events occur (like pushing code or creating a pull request). This project has two workflows:

1. **Stage Workflow** - Builds and tests code on the `stage` branch (QA environment)
2. **Deployment Workflow** - Deploys code to production IIS server when code is merged to `main` branch

### How Do They Work?

```
┌─────────────────────────────────────────────────────────────┐
│ Developer pushes code to GitHub                              │
└────────────────────┬────────────────────────────────────────┘
                     │
                     ▼
┌─────────────────────────────────────────────────────────────┐
│ GitHub Actions Runner (virtual machine) starts               │
│ - Can be GitHub-hosted (in the cloud)                        │
│ - Or self-hosted (on your own server)                        │
└────────────────────┬────────────────────────────────────────┘
                     │
                     ▼
┌─────────────────────────────────────────────────────────────┐
│ Runner follows workflow instructions:                        │
│ 1. Download code                                             │
│ 2. Install .NET 9.0                                          │
│ 3. Build solution                                            │
│ 4. Run tests                                                 │
│ 5. (Production only) Deploy to IIS server                    │
└─────────────────────────────────────────────────────────────┘
```

---

## Prerequisites

Before starting, you'll need:

### Required Access & Accounts

- [ ] GitHub account with admin access to the repository
- [ ] Windows Server with IIS installed (for production deployments)
- [ ] RDP or SSH access to the IIS server
- [ ] Administrator rights on the IIS server

### Required Knowledge

- Basic command line usage (PowerShell or CMD)
- Basic understanding of IIS (Internet Information Services)
- Basic Git knowledge (commit, push, branch)

### Required Software (to be installed later)

- Windows Server 2016 or later (for IIS server)
- IIS 10.0 or later
- .NET 9.0 Runtime (on IIS server)
- Web Deploy 3.6 or later (on IIS server)

---

## Part 1: GitHub Repository Setup

### Option A: Using This Repository As-Is

If you already have access to this repository, skip to [Part 2](#part-2-github-actions-runners).

### Option B: Transferring to a New GitHub Account

If you need to move this repository to a different GitHub account or organization:

#### Step 1.1: Create New GitHub Repository

1. Log in to GitHub with the target account
2. Click the **+** icon in the top right → **New repository**
3. Fill in repository details:
   - **Repository name**: `FileUploader` (or your preferred name)
   - **Description**: WTE File Upload Portal with Direct-to-S3 uploads
   - **Visibility**:
     - ✅ **Private** (recommended for production applications)
     - ⬜ Public (only if you want to open-source)
4. **Do NOT initialize with README, .gitignore, or license** (we'll push existing code)
5. Click **Create repository**

#### Step 1.2: Push Existing Code to New Repository

Open PowerShell or Command Prompt in your local repository folder:

```powershell
# Navigate to repository (adjust path as needed)
cd D:\Git\wtesolutions\FileUploader

# Check current remote
git remote -v

# Remove old remote (if exists)
git remote remove origin

# Add new remote (replace with your new repository URL)
git remote add origin https://github.com/YOUR-USERNAME/FileUploader.git

# Verify new remote
git remote -v

# Push all branches to new repository
git push -u origin --all

# Push all tags
git push -u origin --tags
```

**Replace `YOUR-USERNAME/FileUploader.git`** with your actual GitHub repository URL (found on the repository page after creation).

#### Step 1.3: Verify Upload

1. Go to your new GitHub repository in your browser
2. Verify all files are present
3. Check that branches exist: `main`, `stage`, `pateep_dev_branch`
4. Verify workflows exist: Go to **Actions** tab → You should see workflow files listed

---

## Part 2: GitHub Actions Runners

### What is a Runner?

A **runner** is a virtual machine (computer) that executes your workflow. You have two options:

| Option | Pros | Cons | Cost |
|--------|------|------|------|
| **GitHub-Hosted Runners** | Easy setup, no maintenance, always available | Limited to 2000 minutes/month (free tier), slower for large builds | Free tier: 2000 min/month<br>Paid: $0.008/minute |
| **Self-Hosted Runners** | Unlimited minutes, faster (closer to IIS server), more control | Requires server setup and maintenance | Free (you provide hardware) |

### Recommendation

- **For small teams or testing**: Use GitHub-hosted runners (already configured in workflows)
- **For production or frequent deployments**: Use self-hosted runners

---

### Option A: Using GitHub-Hosted Runners (Default)

**Good news:** Your workflows are already configured to use GitHub-hosted runners! No additional setup required.

The workflows use `runs-on: windows-latest` which means GitHub provides the virtual machine.

**Free Tier Limits:**
- 2000 minutes per month for private repositories
- Unlimited for public repositories

**To check your usage:**
1. Go to your GitHub repository
2. Click **Settings** → **Billing and plans** → **Plans and usage**
3. Scroll to **Actions** section to see minutes used

**Skip to [Part 3](#part-3-iis-server-configuration)** if using GitHub-hosted runners.

---

### Option B: Setting Up Self-Hosted Runners

If you want unlimited workflow minutes and faster builds, set up a self-hosted runner.

#### Step 2.1: Choose Runner Location

You can install the runner on:
- **Option 1:** The same Windows Server that hosts IIS (easiest, but uses server resources)
- **Option 2:** A separate Windows machine/VM (recommended for production)
- **Option 3:** Your local development machine (only for testing)

**Recommendation:** Option 1 for small setups, Option 2 for production.

#### Step 2.2: Install Self-Hosted Runner

**On the runner machine** (Windows Server or VM):

1. **Go to GitHub Repository Settings:**
   - Open your repository on GitHub
   - Click **Settings** → **Actions** → **Runners**
   - Click **New self-hosted runner** button
   - Select **Windows** as the operating system

2. **Download Runner:**

   GitHub will show you custom commands. Follow those, or use these generic steps:

   ```powershell
   # Open PowerShell as Administrator

   # Create a folder for the runner
   mkdir C:\actions-runner
   cd C:\actions-runner

   # Download the latest runner package (check GitHub for latest version)
   Invoke-WebRequest -Uri https://github.com/actions/runner/releases/download/v2.311.0/actions-runner-win-x64-2.311.0.zip -OutFile actions-runner-win-x64-2.311.0.zip

   # Extract the installer
   Add-Type -AssemblyName System.IO.Compression.FileSystem
   [System.IO.Compression.ZipFile]::ExtractToDirectory("$PWD\actions-runner-win-x64-2.311.0.zip", "$PWD")
   ```

3. **Configure Runner:**

   GitHub will provide a configuration command with a unique token. It looks like:

   ```powershell
   # Configure the runner (use the EXACT command from GitHub, this is an example)
   .\config.cmd --url https://github.com/YOUR-USERNAME/FileUploader --token YOUR_UNIQUE_TOKEN
   ```

   You'll be asked several questions:

   ```
   Enter the name of the runner: [press Enter for default]
   > fileuploader-runner

   Enter any additional labels (ex. label-1,label-2): [press Enter to skip]
   > production,windows

   Enter name of work folder: [press Enter for _work]
   > [press Enter]
   ```

4. **Install as Windows Service (Recommended):**

   This ensures the runner starts automatically with Windows:

   ```powershell
   # Install as service (run as Administrator)
   .\svc.cmd install

   # Start the service
   .\svc.cmd start

   # Check status
   .\svc.cmd status
   ```

   **Alternative (for testing only):** Run interactively:
   ```powershell
   .\run.cmd
   ```
   ⚠️ This stops when you close PowerShell.

5. **Grant Permissions:**

   The runner service needs permissions to:
   - Read/write to the work folder
   - Execute .NET commands
   - Access the network (to reach IIS server)

   ```powershell
   # Check which user runs the service
   Get-Service actions.runner.* | Select-Object Name, StartName

   # Default is usually: NT AUTHORITY\NETWORK SERVICE
   # Or: A specific service account

   # Grant permissions to work folder
   $acl = Get-Acl "C:\actions-runner\_work"
   $permission = "NT AUTHORITY\NETWORK SERVICE","FullControl","ContainerInherit,ObjectInherit","None","Allow"
   $accessRule = New-Object System.Security.AccessControl.FileSystemAccessRule $permission
   $acl.SetAccessRule($accessRule)
   Set-Acl "C:\actions-runner\_work" $acl
   ```

6. **Verify Runner is Connected:**
   - Go to GitHub: **Settings** → **Actions** → **Runners**
   - You should see your runner listed with a green dot (online)

#### Step 2.3: Update Workflows to Use Self-Hosted Runner

Edit your workflow files to use the self-hosted runner:

**File:** `.github/workflows/stage-build-test.yml`

```yaml
jobs:
  build-and-test:
    name: Build and Test (QA)
    # Change this line:
    # runs-on: windows-latest
    # To this:
    runs-on: self-hosted
```

**File:** `.github/workflows/deploy-to-iis.yml`

```yaml
jobs:
  build-and-test:
    name: Build and Test
    # Change this line:
    runs-on: self-hosted

  deploy-to-iis:
    name: Deploy to IIS Server
    runs-on: self-hosted

  post-deployment-verification:
    name: Post-Deployment Verification
    runs-on: self-hosted
```

**Commit and push these changes.**

#### Step 2.4: Install Prerequisites on Runner Machine

The runner needs .NET 9.0 SDK to build the application:

```powershell
# Download .NET 9.0 SDK
Invoke-WebRequest -Uri https://dotnet.microsoft.com/download/dotnet/9.0 -OutFile dotnet-sdk-9.0-installer.exe

# Install (run as Administrator)
.\dotnet-sdk-9.0-installer.exe /install /quiet /norestart

# Verify installation
dotnet --version
# Should show: 9.0.x
```

---

## Part 3: IIS Server Configuration

This section configures your Windows Server to accept deployments from GitHub Actions.

### Step 3.1: Verify IIS is Installed

1. **Check if IIS is installed:**

   ```powershell
   # Open PowerShell as Administrator
   Get-WindowsFeature Web-Server
   ```

   If **Install State** shows "Installed", you're good. Otherwise:

2. **Install IIS:**

   ```powershell
   # Install IIS with management tools
   Install-WindowsFeature -Name Web-Server -IncludeManagementTools

   # Install ASP.NET Core hosting module
   Install-WindowsFeature -Name Web-Asp-Net45
   ```

3. **Verify IIS is running:**

   ```powershell
   # Check IIS service
   Get-Service W3SVC

   # Should show: Status = Running
   ```

### Step 3.2: Install .NET 9.0 Runtime (NOT SDK)

The IIS server needs the .NET runtime to run the application (NOT the SDK):

```powershell
# Download .NET 9.0 Hosting Bundle (includes runtime + ASP.NET Core module)
Invoke-WebRequest -Uri https://dotnet.microsoft.com/download/dotnet/thank-you/runtime-aspnetcore-9.0.0-windows-hosting-bundle-installer -OutFile dotnet-hosting-bundle.exe

# Install
.\dotnet-hosting-bundle.exe /install /quiet /norestart

# Restart IIS to load new module
net stop was /y
net start w3svc
```

**Verify installation:**

```powershell
dotnet --list-runtimes
# Should show: Microsoft.AspNetCore.App 9.0.x
```

### Step 3.3: Install Web Deploy

Web Deploy (MSDeploy) is the tool that allows GitHub Actions to deploy files to IIS.

1. **Download Web Deploy 3.6:**

   Go to: https://www.iis.net/downloads/microsoft/web-deploy

   Or direct download:
   ```powershell
   Invoke-WebRequest -Uri https://download.microsoft.com/download/0/1/D/01DC28EA-638C-4A22-A57B-4CEF97755C6C/WebDeploy_amd64_en-US.msi -OutFile WebDeploy_amd64_en-US.msi
   ```

2. **Install Web Deploy:**

   ```powershell
   # Install with all features
   msiexec /i WebDeploy_amd64_en-US.msi /qn ADDLOCAL=ALL
   ```

3. **Verify installation:**

   ```powershell
   # Check if MSDeploy is installed
   Test-Path "C:\Program Files\IIS\Microsoft Web Deploy V3\msdeploy.exe"
   # Should return: True
   ```

4. **Enable Web Management Service:**

   ```powershell
   # Install Web Management Service
   Install-WindowsFeature -Name Web-Mgmt-Service

   # Configure service to start automatically
   Set-Service -Name WMSVC -StartupType Automatic

   # Start the service
   Start-Service WMSVC

   # Verify it's running
   Get-Service WMSVC
   ```

5. **Configure Web Management Service:**

   ```powershell
   # Enable remote connections
   Set-ItemProperty -Path HKLM:\SOFTWARE\Microsoft\WebManagement\Server -Name EnableRemoteManagement -Value 1

   # Restart service
   Restart-Service WMSVC
   ```

### Step 3.4: Create IIS Website

1. **Create application folder:**

   ```powershell
   # Create folder for application files
   New-Item -ItemType Directory -Path "C:\inetpub\WTEFileUploader" -Force
   ```

2. **Create IIS website using IIS Manager GUI:**

   a. Press **Windows + R**, type `inetmgr`, press Enter

   b. In left panel, expand server node → right-click **Sites** → **Add Website**

   c. Fill in website details:
   - **Site name:** `WTEFileUploader` (⚠️ **Remember this name - you'll need it later**)
   - **Physical path:** `C:\inetpub\WTEFileUploader`
   - **Binding:**
     - Type: `http` (for testing) or `https` (for production)
     - IP address: `All Unassigned` or your server IP
     - Port: `80` (http) or `443` (https)
     - Host name: `fileuploader.wte.net` (or your domain)

   d. Click **OK**

   **Or create via PowerShell:**

   ```powershell
   # Import IIS module
   Import-Module WebAdministration

   # Create new IIS website
   New-Website -Name "WTEFileUploader" `
               -PhysicalPath "C:\inetpub\WTEFileUploader" `
               -Port 80 `
               -HostHeader "fileuploader.wte.net" `
               -ApplicationPool "DefaultAppPool"

   # Start the website
   Start-Website -Name "WTEFileUploader"
   ```

3. **Configure Application Pool for .NET 9.0:**

   ```powershell
   # Set application pool to "No Managed Code" (required for .NET Core/9.0)
   Set-ItemProperty "IIS:\AppPools\DefaultAppPool" -Name managedRuntimeVersion -Value ""

   # Set identity to ApplicationPoolIdentity
   Set-ItemProperty "IIS:\AppPools\DefaultAppPool" -Name processModel.identityType -Value "ApplicationPoolIdentity"

   # Restart app pool
   Restart-WebAppPool -Name "DefaultAppPool"
   ```

4. **Grant Permissions to Application Folder:**

   ```powershell
   # Grant IIS_IUSRS read/execute permissions
   $acl = Get-Acl "C:\inetpub\WTEFileUploader"
   $permission = "IIS_IUSRS","ReadAndExecute","ContainerInherit,ObjectInherit","None","Allow"
   $accessRule = New-Object System.Security.AccessControl.FileSystemAccessRule $permission
   $acl.SetAccessRule($accessRule)
   Set-Acl "C:\inetpub\WTEFileUploader" $acl

   # Grant application pool identity write permissions (for logs, temp files)
   $appPoolIdentity = "IIS AppPool\DefaultAppPool"
   $permission = $appPoolIdentity,"Modify","ContainerInherit,ObjectInherit","None","Allow"
   $accessRule = New-Object System.Security.AccessControl.FileSystemAccessRule $permission
   $acl.SetAccessRule($accessRule)
   Set-Acl "C:\inetpub\WTEFileUploader" $acl
   ```

### Step 3.5: Create Deployment User

Create a Windows user account specifically for deployments (security best practice):

```powershell
# Create deployment user
$password = ConvertTo-SecureString "YourStrongPassword123!" -AsPlainText -Force
New-LocalUser -Name "GitHubDeployer" `
              -Password $password `
              -Description "User for GitHub Actions deployments" `
              -PasswordNeverExpires

# Add to Administrators group (required for Web Deploy)
Add-LocalGroupMember -Group "Administrators" -Member "GitHubDeployer"

# ALTERNATIVE: Use less privileged approach (more secure but complex)
# Add to IIS_IUSRS group instead
# Add-LocalGroupMember -Group "IIS_IUSRS" -Member "GitHubDeployer"
# Then grant Web Deploy specific permissions (see below)
```

⚠️ **Security Note:** Adding to Administrators is easiest but gives full server access. For production, consider using least-privilege approach:

**Least-Privilege Alternative (Advanced):**

```powershell
# Don't add to Administrators, instead:

# 1. Grant Web Deploy permissions
cd "C:\Program Files\IIS\Microsoft Web Deploy V3"
.\msdeploy.exe -verb:setAcl `
  -computername:localhost `
  -username:GitHubDeployer `
  -password:YourStrongPassword123! `
  -path:contentPath="C:\inetpub\WTEFileUploader"

# 2. Grant IIS Manager permissions
$configPath = "IIS:\Sites\WTEFileUploader"
Set-WebConfigurationProperty -Filter '/system.webServer/management/authorization/add' `
  -PSPath $configPath `
  -Name users `
  -Value "GitHubDeployer"
```

### Step 3.6: Configure Firewall

Allow Web Deploy connections from GitHub Actions:

```powershell
# Open firewall for Web Management Service (port 8172)
New-NetFirewallRule -Name "WebDeploy" `
                    -DisplayName "Web Deploy (WMSVC)" `
                    -Direction Inbound `
                    -Action Allow `
                    -Protocol TCP `
                    -LocalPort 8172

# Verify rule
Get-NetFirewallRule -Name "WebDeploy"
```

### Step 3.7: Test Web Deploy Connection

From your local machine (not the server), test the connection:

```powershell
# Replace with your server details
$serverHost = "fileuploader.wte.net"  # Or IP address
$username = "GitHubDeployer"
$password = "YourStrongPassword123!"

# Test connection
cd "C:\Program Files\IIS\Microsoft Web Deploy V3"
.\msdeploy.exe -verb:dump `
  -source:contentPath="C:\inetpub\WTEFileUploader",computerName="https://${serverHost}:8172/msdeploy.axd",username=$username,password=$password,authType="Basic" `
  -allowUntrusted
```

**Expected output:** List of files in the directory (even if empty).

**If you see an error:** See [Troubleshooting](#part-7-troubleshooting).

---

## Part 4: GitHub Secrets Configuration

GitHub Secrets are encrypted variables that store sensitive information like passwords.

### Step 4.1: Navigate to Secrets

1. Go to your GitHub repository
2. Click **Settings** tab
3. In left sidebar, click **Secrets and variables** → **Actions**
4. Click **New repository secret**

### Step 4.2: Add Required Secrets

Add these four secrets (click "New repository secret" for each):

#### Secret 1: `IIS_SERVER_HOST`

- **Name:** `IIS_SERVER_HOST`
- **Value:** Your IIS server hostname or IP address
  - Examples:
    - `fileuploader.wte.net` (if you have a domain)
    - `192.168.1.100` (if using IP address)
    - `wte-iis-server.westus.cloudapp.azure.com` (if Azure VM)

**Click "Add secret"**

#### Secret 2: `IIS_DEPLOY_USERNAME`

- **Name:** `IIS_DEPLOY_USERNAME`
- **Value:** Deployment username you created
  - Format depends on server type:
    - Local account: `GitHubDeployer`
    - Domain account: `DOMAIN\GitHubDeployer`
    - Azure VM: `serverName\GitHubDeployer`

**Click "Add secret"**

#### Secret 3: `IIS_DEPLOY_PASSWORD`

- **Name:** `IIS_DEPLOY_PASSWORD`
- **Value:** Password for deployment user
  - Example: `YourStrongPassword123!`
  - ⚠️ **Never share this password or commit it to code**

**Click "Add secret"**

#### Secret 4: `IIS_SITE_NAME`

- **Name:** `IIS_SITE_NAME`
- **Value:** IIS website name (must match exactly)
  - Example: `WTEFileUploader`
  - ⚠️ **Must match the "Site name" from IIS Manager exactly (case-sensitive)**

**Click "Add secret"**

### Step 4.3: Verify Secrets

After adding all secrets:

1. Go to **Settings** → **Secrets and variables** → **Actions**
2. You should see all 4 secrets listed:
   - `IIS_SERVER_HOST`
   - `IIS_DEPLOY_USERNAME`
   - `IIS_DEPLOY_PASSWORD`
   - `IIS_SITE_NAME`

⚠️ **Security Note:** Once created, you can't view secret values (only update them).

---

## Part 5: Branch Protection Rules

Branch protection prevents direct pushes to important branches and enforces code review.

### Step 5.1: Protect the `main` Branch

1. Go to repository **Settings** → **Branches**
2. Click **Add branch protection rule**
3. Fill in settings:

   - **Branch name pattern:** `main`

   - ✅ **Require a pull request before merging**
     - ✅ Require approvals: `2` (recommended for production)
     - ✅ Dismiss stale pull request approvals when new commits are pushed

   - ✅ **Require status checks to pass before merging**
     - ✅ Require branches to be up to date before merging
     - Search and select: `Build and Test` (from deploy-to-iis.yml)

   - ✅ **Require conversation resolution before merging**

   - ✅ **Include administrators** (applies rules to admins too)

   - ⬜ Allow force pushes (keep disabled)

   - ⬜ Allow deletions (keep disabled)

4. Click **Create** or **Save changes**

### Step 5.2: Protect the `stage` Branch

Repeat for the `stage` branch with slightly relaxed rules:

1. Click **Add branch protection rule**
2. Settings:

   - **Branch name pattern:** `stage`

   - ✅ **Require a pull request before merging**
     - ✅ Require approvals: `1` (less strict for QA)

   - ✅ **Require status checks to pass before merging**
     - Search and select: `Build and Test (QA)` (from stage-build-test.yml)

   - ✅ **Include administrators**

3. Click **Create**

### Step 5.3: Configure Production Environment Protection

Add manual approval requirement for production deployments:

1. Go to **Settings** → **Environments**
2. Click **New environment**
3. Name: `production`
4. Click **Configure environment**
5. Enable **Required reviewers**
   - Add yourself and/or team members who can approve deployments
   - Recommendation: Require 1-2 approvers
6. Enable **Wait timer** (optional)
   - Example: 5 minutes (gives time to cancel if needed)
7. Click **Save protection rules**

**What this does:** When a deployment to `main` triggers, it will pause and wait for manual approval before deploying to IIS.

---

## Part 6: Testing the Workflows

Now let's test that everything works!

### Step 6.1: Test Stage Workflow (Build and Test)

1. **Create a test branch:**

   ```bash
   git checkout stage
   git pull origin stage
   git checkout -b test-workflow-setup
   ```

2. **Make a small change:**

   ```bash
   # Add a line to README
   echo "Testing GitHub workflow setup" >> README.md
   git add README.md
   git commit -m "Test: Verify stage workflow runs"
   ```

3. **Push to stage:**

   ```bash
   git push origin test-workflow-setup
   ```

4. **Create Pull Request to stage:**
   - Go to GitHub repository
   - Click **Pull requests** → **New pull request**
   - Base: `stage` ← Compare: `test-workflow-setup`
   - Click **Create pull request**

5. **Watch the workflow:**
   - Click **Actions** tab
   - You should see "Stage - Build and Test" workflow running
   - Click on the workflow run to see details
   - Wait for it to complete (usually 2-5 minutes)

6. **Verify results:**
   - ✅ Build should succeed
   - ✅ All 16 tests should pass
   - ✅ Pull request should show green checkmark

7. **Merge the PR:**
   - Go back to the Pull Request
   - Click **Merge pull request**
   - Delete the test branch

### Step 6.2: Test Deployment Workflow (Stage to Main)

⚠️ **WARNING:** This will deploy to your production IIS server!

1. **Create PR from stage to main:**

   ```bash
   git checkout stage
   git pull origin stage
   ```

   - Go to GitHub → **Pull requests** → **New pull request**
   - Base: `main` ← Compare: `stage`
   - Title: "Test: Verify production deployment workflow"
   - Click **Create pull request**

2. **Get approvals:**
   - If branch protection requires approvals, request reviews
   - Wait for required approvals

3. **Merge the PR:**
   - Click **Merge pull request**
   - Click **Confirm merge**

4. **Watch deployment workflow:**
   - Click **Actions** tab
   - You should see "Deploy to IIS Production" workflow starting
   - Click on the workflow run

5. **Workflow stages:**

   **Stage 1: Build and Test** (runs automatically)
   - ✅ Should complete in 2-5 minutes
   - If tests fail, deployment stops here ❌

   **Stage 2: Deploy to IIS** (waits for approval)
   - ⏸️ Workflow pauses and shows "Waiting for approval"
   - You'll receive an email notification
   - Go to the workflow run page
   - Click **Review deployments**
   - Select `production` environment
   - Click **Approve and deploy**
   - Deployment starts (takes 1-3 minutes)

   **Stage 3: Post-Deployment Verification** (runs automatically)
   - ✅ Waits 30 seconds for app to start
   - ✅ Runs smoke test (checks if homepage loads)
   - ✅ Shows deployment summary

6. **Verify deployment:**
   - Open browser: `https://fileuploader.wte.net` (your domain)
   - You should see the WTE File Upload Portal
   - Try uploading a test file
   - Check admin dashboard

**🎉 If everything works, your CI/CD pipeline is fully operational!**

---

## Part 7: Troubleshooting

### Issue 1: Workflow Doesn't Start

**Symptom:** Pushed code but no workflow appears in Actions tab.

**Causes & Solutions:**

1. **Workflow files not in correct location:**
   ```bash
   # Verify files exist
   ls .github/workflows/
   # Should show: deploy-to-iis.yml, stage-build-test.yml
   ```

2. **YAML syntax error:**
   - Go to **Actions** tab → Look for error message
   - Use YAML validator: https://www.yamllint.com/
   - Check indentation (use spaces, not tabs)

3. **Pushed to wrong branch:**
   - Stage workflow only triggers on `stage` branch
   - Deploy workflow only triggers on `main` branch

### Issue 2: Build Fails - "SDK Not Found"

**Symptom:**
```
Error: The specified SDK version could not be found
```

**Solution:** Update workflow to match available .NET version:

```yaml
- name: Setup .NET
  uses: actions/setup-dotnet@v4
  with:
    dotnet-version: '9.0.x'  # Try '9.0.100' if '9.0.x' fails
```

### Issue 3: Tests Fail

**Symptom:** Build succeeds but tests fail.

**Solution:**

```bash
# Run tests locally first
dotnet test --verbosity detailed

# Check test output for specific failure
# Common issues:
# - Missing configuration
# - Database connection string errors
# - Missing test dependencies
```

### Issue 4: Deployment Fails - "Authentication Failed"

**Symptom:**
```
Error: Unable to connect to remote server. Authentication failed.
```

**Solutions:**

1. **Verify GitHub Secrets:**
   - Go to **Settings** → **Secrets** → Check all 4 secrets exist
   - Re-create secrets (you can't view existing values)

2. **Test credentials manually:**
   ```powershell
   # On your local machine
   msdeploy -verb:dump `
     -source:contentPath='C:\inetpub\WTEFileUploader',computerName='https://YOUR-SERVER:8172/msdeploy.axd',username='GitHubDeployer',password='YOUR-PASSWORD',authType='Basic' `
     -allowUntrusted
   ```

3. **Check Web Management Service is running:**
   ```powershell
   # On IIS server
   Get-Service WMSVC
   # Should show: Status = Running
   ```

4. **Verify firewall rule:**
   ```powershell
   # On IIS server
   Get-NetFirewallRule -Name "WebDeploy"
   ```

### Issue 5: Deployment Succeeds But Site Shows 500 Error

**Symptom:** Deployment completes but website shows "HTTP Error 500.0"

**Solutions:**

1. **Check .NET runtime is installed:**
   ```powershell
   # On IIS server
   dotnet --list-runtimes
   # Should show: Microsoft.AspNetCore.App 9.0.x
   ```

2. **Check application pool is running:**
   ```powershell
   Get-WebAppPoolState -Name "DefaultAppPool"
   # Should show: Value = Started
   ```

3. **Enable detailed errors (temporarily):**

   Edit `web.config` on IIS server:
   ```xml
   <aspNetCore processPath="dotnet" stdoutLogEnabled="true" stdoutLogFile=".\logs\stdout" />
   ```

   Create logs folder:
   ```powershell
   mkdir C:\inetpub\WTEFileUploader\logs
   ```

   Check logs in `C:\inetpub\WTEFileUploader\logs\`

4. **Check Event Viewer:**
   - Press Windows + R → `eventvwr`
   - Go to **Windows Logs** → **Application**
   - Look for ASP.NET Core errors

### Issue 6: Smoke Test Fails After Deployment

**Symptom:** Deployment succeeds but smoke test fails.

**Solutions:**

1. **Increase wait time:**

   Edit `.github/workflows/deploy-to-iis.yml`:
   ```yaml
   - name: Wait for application to start
     run: |
       echo "Waiting 60 seconds for application to initialize..."
       Start-Sleep -Seconds 60  # Increased from 30
   ```

2. **Check SSL certificate:**
   ```powershell
   # If using HTTPS, verify certificate is valid
   Invoke-WebRequest -Uri "https://fileuploader.wte.net" -UseBasicParsing
   ```

3. **Temporarily disable smoke test:**

   Change `continue-on-error` in workflow:
   ```yaml
   - name: Smoke test - Check homepage
     continue-on-error: true  # Don't fail workflow if smoke test fails
   ```

### Issue 7: Self-Hosted Runner Not Connecting

**Symptom:** Runner shows "Offline" in GitHub.

**Solutions:**

1. **Check runner service:**
   ```powershell
   Get-Service actions.runner.*
   # Should show: Status = Running
   ```

2. **Check runner logs:**
   ```powershell
   Get-Content C:\actions-runner\_diag\Runner_*.log -Tail 50
   ```

3. **Restart runner service:**
   ```powershell
   Restart-Service actions.runner.*
   ```

4. **Re-configure runner:**
   ```powershell
   cd C:\actions-runner
   .\config.cmd remove
   # Then re-run configuration from GitHub Settings
   ```

---

## Part 8: Maintenance

### Weekly Tasks

- [ ] **Monitor workflow runs:**
  - Check **Actions** tab for failed workflows
  - Review logs for warnings

- [ ] **Check runner status:**
  - Verify runners are online (if self-hosted)

- [ ] **Review deployment logs:**
  - Check IIS logs for errors: `C:\inetpub\logs\LogFiles\`

### Monthly Tasks

- [ ] **Update .NET version:**
  ```bash
  # Check for .NET updates
  dotnet --list-sdks

  # Update SDK on runner machine
  # Update runtime on IIS server
  ```

- [ ] **Review GitHub Actions usage:**
  - **Settings** → **Billing** → Check minutes used

- [ ] **Rotate deployment credentials:**
  ```powershell
  # Change GitHubDeployer password
  $newPassword = ConvertTo-SecureString "NewStrongPassword456!" -AsPlainText -Force
  Set-LocalUser -Name "GitHubDeployer" -Password $newPassword

  # Update GitHub Secret: IIS_DEPLOY_PASSWORD
  ```

- [ ] **Check for security updates:**
  - GitHub Actions: `.github/workflows/*.yml` - check for action version updates
  - Web Deploy: https://www.iis.net/downloads/microsoft/web-deploy
  - IIS: Windows Update

### Quarterly Tasks

- [ ] **Review branch protection rules:**
  - Adjust approval requirements based on team size

- [ ] **Audit runner machines:**
  - Clean up old build artifacts: `C:\actions-runner\_work\`
  - Check disk space

- [ ] **Test disaster recovery:**
  - Practice restoring from backup
  - Verify deployment from scratch

### Backup Strategy

**What to backup:**

1. **GitHub repository:** Already backed up by GitHub (plus local clones)

2. **IIS server configuration:**
   ```powershell
   # Export IIS configuration
   cd C:\Windows\System32\inetsrv
   .\appcmd.exe list site /xml > C:\Backups\IIS-Sites-Backup.xml
   .\appcmd.exe list apppool /xml > C:\Backups\IIS-AppPools-Backup.xml
   ```

3. **Application files:**
   ```powershell
   # Backup application folder
   Compress-Archive -Path "C:\inetpub\WTEFileUploader" `
                    -DestinationPath "C:\Backups\WTEFileUploader-$(Get-Date -Format 'yyyy-MM-dd').zip"
   ```

4. **Database:**
   ```sql
   -- SQL Server backup
   BACKUP DATABASE [WTEFileUploader]
   TO DISK = 'C:\Backups\WTEFileUploader.bak'
   WITH FORMAT, INIT, NAME = 'Full Backup';
   ```

5. **GitHub Secrets:** Document values in a secure password manager (NOT in code!)

---

## Summary Checklist

Use this checklist when setting up on a new server:

### GitHub Setup

- [ ] Repository created or cloned
- [ ] `.github/workflows/` files present
- [ ] GitHub Secrets configured (4 secrets)
- [ ] Branch protection rules enabled
- [ ] Production environment protection configured
- [ ] (Optional) Self-hosted runner installed

### IIS Server Setup

- [ ] Windows Server with IIS installed
- [ ] .NET 9.0 Hosting Bundle installed
- [ ] Web Deploy installed
- [ ] Web Management Service enabled and started
- [ ] Firewall rule for port 8172 created
- [ ] IIS website created (name matches `IIS_SITE_NAME` secret)
- [ ] Application pool configured for .NET Core
- [ ] Deployment user created with appropriate permissions
- [ ] Test deployment successful

### Testing

- [ ] Stage workflow tested (builds and tests pass)
- [ ] Deployment workflow tested (deploys successfully)
- [ ] Website accessible after deployment
- [ ] Smoke tests pass
- [ ] Application functions correctly (can upload files)

---

## Additional Resources

### Official Documentation

- **GitHub Actions:** https://docs.github.com/en/actions
- **IIS:** https://docs.microsoft.com/en-us/iis/
- **Web Deploy:** https://www.iis.net/downloads/microsoft/web-deploy
- **.NET 9.0:** https://docs.microsoft.com/en-us/dotnet/core/whats-new/dotnet-9

### Workflow Files

- **Stage workflow:** `.github/workflows/stage-build-test.yml`
- **Deploy workflow:** `.github/workflows/deploy-to-iis.yml`
- **Workflow documentation:** `.github/workflows/README.md`

### Support

For issues specific to this application:
1. Check **Actions** tab for workflow logs
2. Check IIS Event Viewer for application errors
3. Review `docs/` folder for additional documentation
4. Contact your DevOps team or system administrator

---

**Last Updated:** 2025-11-10
**Version:** 1.0
**Maintained by:** WTE Development Team

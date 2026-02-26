# IIS Deployment Configuration Guide

**Purpose:** Configure IIS for automated deployment via GitHub Actions
**Last Updated:** 2025-11-12
**Organization:** https://github.com/wtesolutions

---

## Overview

The deployment workflow uses PowerShell on an **organization-level self-hosted Windows runner** to deploy directly to IIS. This guide covers the IIS configuration required for automated deployments.

**Runner Configuration:**
- **Runner Name:** `wte_apps3`
- **Server:** WTE Apps Server 3 (Windows Server with IIS)
- **Organization:** https://github.com/wtesolutions
- **Labels:** `wte_apps3`, `webapi`, `api`
- **Scope:** Organization-wide (serves all wtesolutions repositories)

---

## IIS Production Configuration

### Deployment Settings

| Setting | Value |
|---------|-------|
| **Physical Path** | `D:\Websites\WTE_File_Uploader` |
| **IIS Site Name** | `WTE_File_Uploader` |
| **App Pool Name** | `WTE_File_Uploader` |
| **Backup Location** | `D:\Websites\Backups` |
| **URL** | `https://fileuploader.wte.net` |

### App Pool Configuration

| Setting | Value |
|---------|-------|
| **.NET CLR Version** | No Managed Code |
| **Managed Pipeline Mode** | Integrated |
| **Identity** | ApplicationPoolIdentity or Custom Service Account |
| **Start Mode** | AlwaysRunning (recommended) |
| **Idle Timeout** | 20 minutes |

---

## IIS Setup Steps

### Step 1: Create Directory Structure

```powershell
# Create website directory
New-Item -ItemType Directory -Path "D:\Websites\WTE_File_Uploader" -Force

# Create backup directory
New-Item -ItemType Directory -Path "D:\Websites\Backups" -Force

# Set permissions (if using ApplicationPoolIdentity)
$acl = Get-Acl "D:\Websites\WTE_File_Uploader"
$identity = "IIS AppPool\WTE_File_Uploader"
$fileSystemRights = [System.Security.AccessControl.FileSystemRights]::Modify
$inheritanceFlags = [System.Security.AccessControl.InheritanceFlags]"ContainerInherit,ObjectInherit"
$propagationFlags = [System.Security.AccessControl.PropagationFlags]::None
$type = [System.Security.AccessControl.AccessControlType]::Allow

$rule = New-Object System.Security.AccessControl.FileSystemAccessRule($identity, $fileSystemRights, $inheritanceFlags, $propagationFlags, $type)
$acl.AddAccessRule($rule)
Set-Acl "D:\Websites\WTE_File_Uploader" $acl
```

### Step 2: Create Application Pool

```powershell
Import-Module WebAdministration

# Create app pool
New-WebAppPool -Name "WTE_File_Uploader"

# Configure app pool
Set-ItemProperty "IIS:\AppPools\WTE_File_Uploader" -Name "managedRuntimeVersion" -Value ""
Set-ItemProperty "IIS:\AppPools\WTE_File_Uploader" -Name "managedPipelineMode" -Value "Integrated"
Set-ItemProperty "IIS:\AppPools\WTE_File_Uploader" -Name "startMode" -Value "AlwaysRunning"
Set-ItemProperty "IIS:\AppPools\WTE_File_Uploader" -Name "processModel.idleTimeout" -Value "00:20:00"

# Start app pool
Start-WebAppPool -Name "WTE_File_Uploader"
```

### Step 3: Create IIS Website

```powershell
# Create website
New-Website -Name "WTE_File_Uploader" `
            -PhysicalPath "D:\Websites\WTE_File_Uploader" `
            -ApplicationPool "WTE_File_Uploader" `
            -Port 443 `
            -Protocol https `
            -HostHeader "fileuploader.wte.net" `
            -Ssl

# Or if using HTTP first:
New-Website -Name "WTE_File_Uploader" `
            -PhysicalPath "D:\Websites\WTE_File_Uploader" `
            -ApplicationPool "WTE_File_Uploader" `
            -Port 80 `
            -HostHeader "fileuploader.wte.net"

# Start website
Start-Website -Name "WTE_File_Uploader"
```

### Step 4: Configure SSL Certificate (HTTPS)

```powershell
# List available certificates
Get-ChildItem Cert:\LocalMachine\My

# Bind certificate to site (replace thumbprint with your certificate)
$cert = Get-ChildItem -Path Cert:\LocalMachine\My | Where-Object {$_.Thumbprint -eq "YOUR_CERT_THUMBPRINT"}

New-WebBinding -Name "WTE_File_Uploader" -Protocol https -Port 443 -IPAddress "*" -HostHeader "fileuploader.wte.net"

$binding = Get-WebBinding -Name "WTE_File_Uploader" -Protocol https
$binding.AddSslCertificate($cert.Thumbprint, "my")
```

### Step 5: Verify Configuration

```powershell
# Check app pool status
Get-WebAppPoolState -Name "WTE_File_Uploader"
# Should show: Started

# Or use IISAdministration module
Import-Module IISAdministration
Get-IISAppPool -Name "WTE_File_Uploader"

# Check website status
Get-Website -Name "WTE_File_Uploader" | Select-Object Name, State, PhysicalPath
# Should show: Name=WTE_File_Uploader, State=Started

# Check bindings
Get-WebBinding -Name "WTE_File_Uploader"

# Test website locally
Invoke-WebRequest -Uri "http://localhost" -Headers @{Host="fileuploader.wte.net"}
```

---

## Deployment Process

### How Automated Deployment Works

The GitHub Actions workflow performs these steps on every deployment:

1. **Stop Application Pool**
   - Gracefully stops `WTE_File_Uploader` app pool
   - Waits up to 30 seconds for app pool to stop

2. **Create Backup**
   - Creates timestamped backup: `D:\Websites\Backups\WTE_File_Uploader_YYYYMMDD_HHMMSS`
   - Automatically keeps only the last 5 backups
   - Older backups are automatically deleted

3. **Deploy Files**
   - Copies all files from build artifacts to `D:\Websites\WTE_File_Uploader`
   - **Preserves** `appsettings.Production.json` (doesn't overwrite)
   - Overwrites all other files with new versions

4. **Start Application Pool**
   - Starts `WTE_File_Uploader` app pool
   - Waits up to 30 seconds for app pool to start
   - Fails deployment if app pool doesn't start

5. **Verify Deployment**
   - Waits 30 seconds for application initialization
   - Runs smoke tests on key endpoints
   - Reports success or failure

### Preserved Files During Deployment

The following files are **NOT overwritten** during deployment:
- `appsettings.Production.json` - Production configuration (secrets, connection strings)

All other files are replaced with the new version.

---

## Manual Deployment Operations

### Deploy Manually (PowerShell)

```powershell
# Stop app pool
Stop-WebAppPool -Name "WTE_File_Uploader"

# Create backup
$backupPath = "D:\Websites\Backups\WTE_File_Uploader_$(Get-Date -Format 'yyyyMMdd_HHmmss')"
Copy-Item -Path "D:\Websites\WTE_File_Uploader" -Destination $backupPath -Recurse

# Deploy new files (from your publish folder)
Copy-Item -Path "path\to\publish\*" -Destination "D:\Websites\WTE_File_Uploader" -Recurse -Force

# Start app pool
Start-WebAppPool -Name "WTE_File_Uploader"

# Check status
Get-WebAppPoolState -Name "WTE_File_Uploader"
```

### Rollback to Previous Backup

```powershell
# List available backups
Get-ChildItem "D:\Websites\Backups" | Sort-Object CreationTime -Descending

# Stop app pool
Stop-WebAppPool -Name "WTE_File_Uploader"

# Rollback (replace with your backup folder name)
$backupPath = "D:\Websites\Backups\WTE_File_Uploader_20251112_143022"
Remove-Item -Path "D:\Websites\WTE_File_Uploader\*" -Recurse -Force
Copy-Item -Path "$backupPath\*" -Destination "D:\Websites\WTE_File_Uploader" -Recurse -Force

# Start app pool
Start-WebAppPool -Name "WTE_File_Uploader"

# Verify
Get-WebAppPoolState -Name "WTE_File_Uploader"
```

### Restart Application

```powershell
# Quick restart
Restart-WebAppPool -Name "WTE_File_Uploader"

# Or stop and start
Stop-WebAppPool -Name "WTE_File_Uploader"
Start-Sleep -Seconds 2
Start-WebAppPool -Name "WTE_File_Uploader"

# Check status
Get-WebAppPoolState -Name "WTE_File_Uploader"
```

### View Application Logs

```powershell
# View Windows Event Log
Get-EventLog -LogName Application -Source "ASP.NET Core *" -Newest 20

# View IIS logs
Get-Content "C:\inetpub\logs\LogFiles\W3SVC*\*.log" -Tail 50

# View application logs (if configured)
Get-Content "D:\Websites\WTE_File_Uploader\logs\*.log" -Tail 50
```

---

## Troubleshooting

### App Pool Won't Start

**Problem:** App pool fails to start after deployment

**Solutions:**
1. Check Event Viewer for errors:
   ```powershell
   Get-EventLog -LogName Application -Source "ASP.NET Core*" -Newest 5
   ```

2. Check .NET runtime is installed:
   ```powershell
   dotnet --list-runtimes
   # Should show: Microsoft.AspNetCore.App 9.0.x
   ```

3. Check file permissions:
   ```powershell
   # App pool identity needs read access
   $identity = "IIS AppPool\WTE_File_Uploader"
   $path = "D:\Websites\WTE_File_Uploader"
   (Get-Acl $path).Access | Where-Object {$_.IdentityReference -like "*$identity*"}
   ```

4. Check web.config exists:
   ```powershell
   Test-Path "D:\Websites\WTE_File_Uploader\web.config"
   ```

### Deployment Fails

**Problem:** GitHub Actions deployment job fails

**Check:**
1. Self-hosted runner is online and running
2. Runner service account has admin privileges
3. WebAdministration PowerShell module is available
4. Directories exist: `D:\Websites\WTE_File_Uploader` and `D:\Websites\Backups`

**Test manually:**
```powershell
# Test as runner service account
Import-Module WebAdministration
Get-WebAppPool -Name "WTE_File_Uploader"
Stop-WebAppPool -Name "WTE_File_Uploader"
Start-WebAppPool -Name "WTE_File_Uploader"
```

### Website Returns 503 Error

**Problem:** Website shows "503 Service Unavailable"

**Cause:** App pool is stopped or crashed

**Solution:**
```powershell
# Check app pool state
Get-WebAppPoolState -Name "WTE_File_Uploader"

# If stopped, start it
Start-WebAppPool -Name "WTE_File_Uploader"

# Check for rapid-fail protection
Get-ItemProperty "IIS:\AppPools\WTE_File_Uploader" -Name "failure.rapidFailProtection"

# Disable temporarily to diagnose
Set-ItemProperty "IIS:\AppPools\WTE_File_Uploader" -Name "failure.rapidFailProtection" -Value $false

# Check Event Viewer for crash details
Get-EventLog -LogName Application -Source "ASP.NET Core*" -Newest 10 | Format-List
```

### Smoke Tests Fail

**Problem:** Post-deployment smoke tests fail

**Check:**
1. Application is fully started (may take >30 seconds)
2. Database connection is working
3. SSL certificate is valid
4. DNS is resolving correctly

```powershell
# Test locally
Invoke-WebRequest -Uri "https://fileuploader.wte.net" -UseBasicParsing

# Test specific endpoints
Invoke-WebRequest -Uri "https://fileuploader.wte.net/health" -UseBasicParsing
Invoke-WebRequest -Uri "https://fileuploader.wte.net/Upload" -UseBasicParsing
```

---

## Security Considerations

### File System Permissions

- App pool identity needs **Read & Execute** on application files
- App pool identity needs **Modify** on `logs` folder (if logging to file)
- Self-hosted runner service account needs **Full Control** for deployments
- Backup folder should have restricted access (only admins and runner)

### IIS Security

```powershell
# Remove unnecessary IIS modules
Remove-WebConfigurationProperty -PSPath "MACHINE/WEBROOT/APPHOST" `
    -Filter "system.webServer/modules" `
    -Name "." `
    -AtElement @{name='WebDAVModule'}

# Disable directory browsing (should already be disabled)
Set-WebConfigurationProperty -Filter "system.webServer/directoryBrowse" `
    -Name "enabled" -Value $false -PSPath "IIS:\Sites\WTE_File_Uploader"

# Hide server header
Set-WebConfigurationProperty -Filter "system.webServer/security/requestFiltering" `
    -Name "removeServerHeader" -Value $true -PSPath "IIS:\Sites\WTE_File_Uploader"
```

### Production Configuration

**IMPORTANT:** Never commit production secrets to Git!

Production configuration (`appsettings.Production.json`) should contain:
- Database connection strings
- AWS S3 credentials
- Email service credentials
- API keys

This file is **preserved during deployment** and must be manually placed on the server initially.

---

## Monitoring and Maintenance

### Regular Checks

**Weekly:**
- Review backup folder size
- Check old backups are being cleaned up
- Review application logs for errors

**Monthly:**
- Verify SSL certificate expiration
- Review app pool recycling logs
- Check disk space on C: drive

**As Needed:**
- Update .NET runtime when new versions released
- Review and apply Windows Updates
- Test rollback procedure

### Health Monitoring

```powershell
# Create monitoring script (save as Check-WebsiteHealth.ps1)
$appPool = "WTE_File_Uploader"
$site = "WTE_File_Uploader"
$url = "https://fileuploader.wte.net/health"

# Check app pool
$poolState = (Get-WebAppPoolState -Name $appPool).Value
Write-Host "App Pool: $poolState"

# Check website
$siteState = (Get-Website -Name $site).State
Write-Host "Website: $siteState"

# Check HTTP response
try {
    $response = Invoke-WebRequest -Uri $url -UseBasicParsing -TimeoutSec 10
    Write-Host "Health Check: $($response.StatusCode)"
} catch {
    Write-Host "Health Check: FAILED - $($_.Exception.Message)"
}

# Check recent errors
$errors = Get-EventLog -LogName Application -EntryType Error -Source "ASP.NET Core*" -Newest 5 -ErrorAction SilentlyContinue
Write-Host "Recent Errors: $($errors.Count)"
```

---

## Reference

### PowerShell Commands

```powershell
# Import IIS modules
Import-Module WebAdministration
Import-Module IISAdministration

# App Pool commands
Get-IISAppPool                                    # List all app pools
Get-IISAppPool -Name "WTE_File_Uploader"          # Get specific app pool
Get-WebAppPoolState -Name "WTE_File_Uploader"     # Get app pool state
Start-WebAppPool -Name "WTE_File_Uploader"        # Start app pool
Stop-WebAppPool -Name "WTE_File_Uploader"         # Stop app pool
Restart-WebAppPool -Name "WTE_File_Uploader"      # Restart app pool

# Website commands
Get-Website
Get-Website -Name "WTE_File_Uploader"
Start-Website -Name "WTE_File_Uploader"
Stop-Website -Name "WTE_File_Uploader"

# Configuration
Get-WebConfiguration
Get-WebBinding -Name "WTE_File_Uploader"
Get-ItemProperty "IIS:\AppPools\WTE_File_Uploader"
Get-ItemProperty "IIS:\Sites\WTE_File_Uploader"
```

### Important Paths

| Path | Purpose |
|------|---------|
| `D:\Websites\WTE_File_Uploader` | Application files |
| `D:\Websites\Backups` | Deployment backups |
| `C:\inetpub\logs\LogFiles` | IIS access logs |
| Event Viewer → Application | ASP.NET Core logs |

---

## Support

**For deployment issues:**
- Check GitHub Actions workflow logs
- Review [README.md](README.md) for workflow overview
- See [SELF_HOSTED_RUNNER_SETUP.md](SELF_HOSTED_RUNNER_SETUP.md) for runner issues

**For IIS issues:**
- Microsoft IIS Documentation: https://learn.microsoft.com/en-us/iis/
- ASP.NET Core hosting: https://learn.microsoft.com/en-us/aspnet/core/host-and-deploy/iis/

---

**Last Updated:** 2025-11-12
**Created By:** Claude Code
**Status:** Production Ready

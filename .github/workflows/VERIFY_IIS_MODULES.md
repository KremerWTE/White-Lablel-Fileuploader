# How to Verify IIS Modules are Installed

**Purpose:** Check if WebAdministration and IISAdministration modules are properly installed
**Last Updated:** 2025-11-12
**Server:** WTE Apps Server 3

**Note:** This project requires both `WebAdministration` and `IISAdministration` modules:
- **WebAdministration**: Provides cmdlets like `Get-WebSite`, `Start-WebAppPool`, `Get-WebAppPoolState`
- **IISAdministration**: Provides cmdlets like `Get-IISAppPool` (for listing app pools)

---

## Quick Verification

Run these commands in PowerShell (as Administrator) on **WTE Apps Server 3**:

```powershell
# Check if WebAdministration module is available
Get-Module -ListAvailable -Name WebAdministration

# Check if IISAdministration module is available
Get-Module -ListAvailable -Name IISAdministration

# Try to import them
# NOTE: Do NOT use -SkipEditionCheck on Windows PowerShell 5.1
Import-Module WebAdministration -ErrorAction Stop
Import-Module IISAdministration -ErrorAction Stop

# Verify they loaded
Get-Module -Name WebAdministration
Get-Module -Name IISAdministration

# Test IIS cmdlets work
Get-WebSite

# List application pools (use IISAdministration module)
Get-IISAppPool
```

**IMPORTANT:**
- On **Windows PowerShell 5.1** (Windows Server): Use `Import-Module WebAdministration`
- The `-SkipEditionCheck` parameter only exists in PowerShell Core 6.0+
- **GitHub Actions Workflow:** Uses Windows PowerShell 5.1 (via `shell: powershell`) - no `-SkipEditionCheck` needed

---

## Detailed Verification Steps

### Step 1: Check Module Availability

```powershell
# Open PowerShell as Administrator
# Check if module exists on the system
Get-Module -ListAvailable -Name WebAdministration
```

**Expected Output:**
```
    Directory: C:\Windows\system32\WindowsPowerShell\v1.0\Modules

ModuleType Version    Name                                ExportedCommands
---------- -------    ----                                ----------------
Manifest   1.0.0.0    WebAdministration                   {Add-WebConfigurationLock, Add-WebConfigu...
```

**If you see output:** ✅ Module is installed

**If you see nothing:** ❌ Module is NOT installed (see installation steps below)

### Step 2: Try to Import the Module

```powershell
# Try importing with verbose output
Import-Module WebAdministration -Verbose

# Check if it loaded successfully
Get-Module -Name WebAdministration
```

**Expected Output:**
```
ModuleType Version    Name                                ExportedCommands
---------- -------    ----                                ----------------
Manifest   1.0.0.0    WebAdministration                   {Add-WebConfigurationLock, Add-WebConfigu...
```

### Step 3: Test IIS Commands

```powershell
# List all IIS websites
Get-WebSite

# List all application pools (requires IISAdministration module)
Import-Module IISAdministration
Get-IISAppPool

# Check specific app pool for this project
Get-IISAppPool -Name "WTE_File_Uploader"

# Check specific website
Get-Website -Name "WTE_File_Uploader"
```

**If commands work:** ✅ Module is functioning correctly

**If you get errors:** ❌ Module or IIS not properly configured

### Step 4: Check IIS Installation

```powershell
# Check if IIS is installed
Get-WindowsFeature -Name Web-Server

# Check IIS Management Tools
Get-WindowsFeature -Name Web-Mgmt-Tools

# Check IIS Management Console
Get-WindowsFeature -Name Web-Mgmt-Console

# Check all Web features
Get-WindowsFeature -Name Web-* | Where-Object {$_.Installed -eq $true}
```

**Expected Output for Web-Server:**
```
Display Name                                            Name                       Install State
------------                                            ----                       -------------
[X] Web Server (IIS)                                    Web-Server                     Installed
```

---

## Installation Steps (If Module Not Found)

### Option 1: Install IIS (Includes WebAdministration)

```powershell
# Open PowerShell as Administrator

# Install IIS with management tools
Install-WindowsFeature -Name Web-Server -IncludeManagementTools

# Install IIS Management Console
Install-WindowsFeature -Name Web-Mgmt-Console

# Install IIS Management Scripts and Tools
Install-WindowsFeature -Name Web-Scripting-Tools

# Verify installation
Get-WindowsFeature -Name Web-Server
Get-Module -ListAvailable -Name WebAdministration
```

### Option 2: Install Just Management Tools (If IIS Already Installed)

```powershell
# Install IIS management tools
Install-WindowsFeature -Name Web-Mgmt-Tools

# Install PowerShell management
Install-WindowsFeature -Name Web-Scripting-Tools

# Verify
Get-Module -ListAvailable -Name WebAdministration
```

### Option 3: Enable via Server Manager GUI

1. Open **Server Manager**
2. Click **Manage** → **Add Roles and Features**
3. Click **Next** until you reach **Server Roles**
4. Check **Web Server (IIS)**
5. Expand **Web Server (IIS)** → **Management Tools**
6. Ensure these are checked:
   - IIS Management Console
   - IIS Management Scripts and Tools
   - IIS Management Service
7. Click **Next** and **Install**
8. Restart PowerShell after installation

---

## Testing on GitHub Runner

To test if the runner can access the module, create a test workflow:

**Create:** `.github/workflows/test-iis-module.yml`

```yaml
name: Test IIS Module

on:
  workflow_dispatch:

jobs:
  test-module:
    name: Test WebAdministration Module
    runs-on: [wte_apps3, webapi, api]

    steps:
    - name: Test WebAdministration module
      run: |
        Write-Host "=== Testing WebAdministration Module ==="
        Write-Host ""

        # Check if module is available
        Write-Host "1. Checking if module is available..."
        $module = Get-Module -ListAvailable -Name WebAdministration
        if ($module) {
          Write-Host "✅ Module found: $($module.Name) v$($module.Version)"
        } else {
          Write-Host "❌ Module not found!"
          exit 1
        }

        Write-Host ""
        Write-Host "2. Importing module..."
        try {
          Import-Module WebAdministration -ErrorAction Stop
          Write-Host "✅ Module imported successfully"
        } catch {
          Write-Host "❌ Failed to import module: $_"
          exit 1
        }

        Write-Host ""
        Write-Host "3. Checking loaded module..."
        $loaded = Get-Module -Name WebAdministration
        if ($loaded) {
          Write-Host "✅ Module loaded: $($loaded.Name)"
          Write-Host "   Exported Commands: $($loaded.ExportedCommands.Count)"
        } else {
          Write-Host "❌ Module not loaded!"
          exit 1
        }

        Write-Host ""
        Write-Host "4. Testing IIS cmdlets..."
        try {
          $sites = Get-WebSite
          Write-Host "✅ Get-WebSite works - Found $($sites.Count) site(s)"

          Import-Module IISAdministration -ErrorAction Stop
          $pools = Get-IISAppPool
          Write-Host "✅ Get-IISAppPool works - Found $($pools.Count) pool(s)"
        } catch {
          Write-Host "❌ IIS cmdlets failed: $_"
          exit 1
        }

        Write-Host ""
        Write-Host "5. Checking specific app pool..."
        try {
          $appPool = Get-IISAppPool -Name "WTE_File_Uploader" -ErrorAction Stop
          if ($appPool) {
            Write-Host "✅ Found app pool: WTE_File_Uploader"
            Write-Host "   State: $($appPool.State)"
          }
        } catch {
          Write-Host "⚠️ App pool 'WTE_File_Uploader' not found (may not be created yet)"
        }

        Write-Host ""
        Write-Host "6. Checking specific website..."
        try {
          $website = Get-Website -Name "WTE_File_Uploader" -ErrorAction Stop
          if ($website) {
            Write-Host "✅ Found website: WTE_File_Uploader"
            Write-Host "   State: $($website.State)"
            Write-Host "   Path: $($website.PhysicalPath)"
          }
        } catch {
          Write-Host "⚠️ Website 'WTE_File_Uploader' not found (may not be created yet)"
        }

        Write-Host ""
        Write-Host "=== All Tests Passed ==="

    - name: Test results summary
      if: always()
      run: |
        Write-Host "Test completed. Check the output above for results."
```

**To run this test:**
1. Commit the file to your repository
2. Go to GitHub Actions
3. Select "Test IIS Module" workflow
4. Click "Run workflow"
5. Check the output

---

## Common Issues and Solutions

### Issue 1: Module Not Found

**Error:** `Get-Module -ListAvailable -Name WebAdministration` returns nothing

**Solution:**
```powershell
# Install IIS management tools
Install-WindowsFeature -Name Web-Scripting-Tools
Install-WindowsFeature -Name Web-Mgmt-Tools

# Restart PowerShell
exit
# Open new PowerShell as Administrator

# Try again
Get-Module -ListAvailable -Name WebAdministration
```

### Issue 2: Module Won't Import

**Error:** `Import-Module : The specified module 'WebAdministration' was not loaded`

**Solution:**
```powershell
# Check IIS is installed
Get-WindowsFeature -Name Web-Server

# If not installed, install IIS
Install-WindowsFeature -Name Web-Server -IncludeManagementTools

# Try importing again
Import-Module WebAdministration
```

### Issue 3: Get-WebAppPool Cmdlet Not Found

**Error:** `Get-WebAppPool : The term 'Get-WebAppPool' is not recognized as the name of a cmdlet`

**Explanation:** The `Get-WebAppPool` cmdlet **does not exist** in the WebAdministration module. This is a common confusion.

**Solution:**
```powershell
# Instead of Get-WebAppPool, use Get-IISAppPool from IISAdministration module
Import-Module IISAdministration
Get-IISAppPool

# Or use WebAdministration with IIS drive
Get-ChildItem IIS:\AppPools

# For app pool state, use Get-WebAppPoolState (this DOES exist)
Get-WebAppPoolState -Name "WTE_File_Uploader"
```

**Available App Pool Cmdlets:**
- ✅ `Get-IISAppPool` (IISAdministration module) - Lists all app pools
- ✅ `Get-WebAppPoolState` (WebAdministration module) - Gets state of app pool
- ✅ `Start-WebAppPool`, `Stop-WebAppPool`, `Restart-WebAppPool` (WebAdministration)
- ❌ `Get-WebAppPool` - **Does NOT exist!**

### Issue 4: Commands Return Nothing

**Error:** `Get-WebSite` and `Get-IISAppPool` return no results

**Possible Causes:**
- IIS is not running
- No websites or app pools created yet
- Permission issues

**Solution:**
```powershell
# Check IIS service
Get-Service -Name W3SVC

# Start IIS if stopped
Start-Service W3SVC

# Check if IIS World Wide Web Publishing Service is running
Get-Service -Name W3SVC | Select-Object Name, Status, StartType

# List all IIS features
Get-WindowsFeature -Name Web-* | Where-Object {$_.Installed}
```

### Issue 5: Access Denied

**Error:** `Access to the path is denied`

**Solution:**
- Ensure you're running PowerShell as Administrator
- Check that the runner service account has admin privileges
- Verify the service account is in the Administrators group

```powershell
# Check current user
whoami

# Check if running as admin
([Security.Principal.WindowsPrincipal] [Security.Principal.WindowsIdentity]::GetCurrent()).IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)

# List members of Administrators group
Get-LocalGroupMember -Group "Administrators"
```

---

## Quick Reference Commands

```powershell
# Module availability
Get-Module -ListAvailable -Name WebAdministration

# Import module (Windows PowerShell 5.1)
Import-Module WebAdministration

# Check if loaded
Get-Module -Name WebAdministration

# List all IIS cmdlets
Get-Command -Module WebAdministration

# Test IIS access
Get-WebSite

# List app pools (requires IISAdministration module)
Import-Module IISAdministration
Get-IISAppPool

# Check IIS service
Get-Service W3SVC

# Check IIS features
Get-WindowsFeature -Name Web-*

# Install IIS
Install-WindowsFeature -Name Web-Server -IncludeManagementTools
```

---

## Verification Checklist

Before running deployment workflow, verify:

- [ ] WebAdministration module is available: `Get-Module -ListAvailable -Name WebAdministration`
- [ ] IISAdministration module is available: `Get-Module -ListAvailable -Name IISAdministration`
- [ ] Modules import successfully: `Import-Module WebAdministration`, `Import-Module IISAdministration`
- [ ] IIS cmdlets work: `Get-WebSite`, `Get-IISAppPool`
- [ ] IIS service is running: `Get-Service W3SVC`
- [ ] Runner service account has admin privileges
- [ ] App pool exists: `Get-IISAppPool -Name "WTE_File_Uploader"`
- [ ] Website exists: `Get-Website -Name "WTE_File_Uploader"`
- [ ] GitHub Actions uses Windows PowerShell 5.1: All workflow steps have `shell: powershell`

---

**Support:**
- IIS Documentation: https://learn.microsoft.com/en-us/iis/
- WebAdministration Module: https://learn.microsoft.com/en-us/powershell/module/webadministration/

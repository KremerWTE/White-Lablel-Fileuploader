# How to Update Runner Labels

**Purpose:** Update labels on an existing GitHub Actions self-hosted runner
**Last Updated:** 2025-11-12

---

## Quick Steps

To update labels on the `wte_apps3` runner, you need to **reconfigure** it.

### Option 1: Reconfigure Runner (Recommended)

This method keeps the same runner but updates its configuration.

**On WTE Apps Server 3 (as Administrator):**

```powershell
# Navigate to runner directory
cd C:\actions-runner

# Stop the runner service
.\svc.cmd stop

# Remove the current configuration (does NOT delete the runner from GitHub)
.\config.cmd remove

# Reconfigure with new labels
.\config.cmd

# You'll be prompted for:
# 1. GitHub URL: https://github.com/wtesolutions
# 2. Registration token: [Get new token from GitHub - see below]
# 3. Runner name: wte_apps3
# 4. Runner labels: wte_apps3,webapi,api
# 5. Work folder: [press Enter for default _work]

# Reinstall and start the service
.\svc.cmd install
.\svc.cmd start

# Verify service is running
.\svc.cmd status
```

### Option 2: Edit Configuration File (Quick but not recommended)

**Note:** This method may not work reliably. Use Option 1 instead.

```powershell
# Stop the service
cd C:\actions-runner
.\svc.cmd stop

# Edit the .runner file
notepad .\.runner
# Find the "labels" section and update it

# Restart the service
.\svc.cmd start
```

---

## Step-by-Step: Reconfigure Runner

### Step 1: Get a New Registration Token

Since you're reconfiguring an existing runner, you need a fresh token.

1. **Go to Organization Settings:**
   - Navigate to: https://github.com/wtesolutions
   - Click **Settings** (in the organization menu)
   - Click **Actions** → **Runners**

2. **Get Token:**
   - Click **New runner** → **New self-hosted runner**
   - Select **Windows**
   - Copy the registration token from the displayed commands
   - **Don't run the download/extraction commands** - your runner is already installed

### Step 2: Stop the Runner Service

```powershell
# Open PowerShell as Administrator
cd C:\actions-runner

# Stop the service
.\svc.cmd stop

# Verify it stopped
.\svc.cmd status
# Should show: Stopped
```

### Step 3: Remove Current Configuration

```powershell
# This removes the configuration but keeps the runner software
.\config.cmd remove

# You'll be asked for the token again
# Use the same token you got in Step 1
```

**What this does:**
- Removes the runner from GitHub (you'll see it disappear from the Runners list)
- Clears local configuration
- Does NOT delete the runner software
- Does NOT delete the _work directory

### Step 4: Reconfigure with New Labels

```powershell
# Run configuration
.\config.cmd
```

**Enter these values when prompted:**

```
# Enter the URL of the GitHub instance:
https://github.com/wtesolutions

# Enter the personal access token:
[Paste the token from Step 1]

# Enter the name of the runner:
wte_apps3

# This runner will replace any existing runner with the same name. (Y/N):
N

# Enter any additional labels (ex. label-1,label-2):
wte_apps3,webapi,api

# Enter name of work folder: [press Enter for _work]
[Press Enter]

# Would you like to run the runner as service? (Y/N):
Y

# User account to use for the service:
[Press Enter to use default - NETWORK SERVICE]
```

**Important:**
- Labels must be exactly: `wte_apps3,webapi,api`
- No spaces between labels
- Comma-separated only

### Step 5: Install and Start Service

```powershell
# Install the service
.\svc.cmd install

# Start the service
.\svc.cmd start

# Verify it's running
.\svc.cmd status
# Should show: Running

# Check Windows Services
Get-Service -Name "actions.runner.*"
```

### Step 6: Verify in GitHub

1. Go to: https://github.com/wtesolutions
2. Click **Settings** → **Actions** → **Runners**
3. You should see `wte_apps3` with status: **Idle** (green)
4. Click on the runner name to view details
5. Verify labels show: `wte_apps3`, `webapi`, `api`

---

## Troubleshooting

### Problem: "Runner already exists"

If you see this error during reconfiguration:

```powershell
# Force remove the old configuration
.\config.cmd remove --token YOUR_TOKEN

# Then reconfigure
.\config.cmd
```

### Problem: Service won't start

```powershell
# Check service status
Get-Service -Name "actions.runner.*"

# Check logs
Get-Content "C:\actions-runner\_diag\Runner_*.log" -Tail 50

# Try manual start to see errors
.\run.cmd
# Press Ctrl+C to stop, then install as service again
```

### Problem: Can't get registration token

**You need organization owner/admin permissions** to access runner settings.

If you don't have access:
1. Contact your organization administrator
2. They can get the token from: https://github.com/wtesolutions → Settings → Actions → Runners

### Problem: Runner shows "Offline" after reconfiguration

```powershell
# Check if service is running
.\svc.cmd status

# If stopped, start it
.\svc.cmd start

# Check for errors in logs
Get-Content "C:\actions-runner\_diag\Runner_*.log" -Tail 50

# Verify network connectivity
Test-NetConnection github.com -Port 443
```

---

## Verification Checklist

After updating labels, verify:

- [ ] Runner service is running: `.\svc.cmd status`
- [ ] Runner shows as "Idle" in GitHub UI
- [ ] Labels show as: `wte_apps3`, `webapi`, `api`
- [ ] Windows Service is running: `Get-Service -Name "actions.runner.*"`
- [ ] No errors in logs: `Get-Content "C:\actions-runner\_diag\Runner_*.log" -Tail 20`

---

## Quick Reference

### Key Paths
```
Runner Directory: C:\actions-runner
Configuration File: C:\actions-runner\.runner
Logs Directory: C:\actions-runner\_diag
Work Directory: C:\actions-runner\_work
```

### Key Commands
```powershell
# Service management
.\svc.cmd status   # Check status
.\svc.cmd stop     # Stop service
.\svc.cmd start    # Start service
.\svc.cmd install  # Install service
.\svc.cmd uninstall # Remove service

# Configuration
.\config.cmd        # Configure runner
.\config.cmd remove # Remove configuration

# Manual testing
.\run.cmd          # Run interactively (for testing)
```

### Runner Configuration
```
Name: wte_apps3
Organization: https://github.com/wtesolutions
Labels: wte_apps3,webapi,api
```

---

## Notes

- The runner must be stopped before reconfiguration
- Reconfiguration requires a new registration token each time
- The token expires after 1 hour
- Your workflows will target the runner using: `runs-on: [wte_apps3, webapi, api]`
- The _work directory is preserved during reconfiguration
- Any running jobs will be cancelled when you stop the service

---

**Support:**
- GitHub Runner Documentation: https://docs.github.com/en/actions/hosting-your-own-runners
- Organization Runners: https://github.com/wtesolutions → Settings → Actions → Runners

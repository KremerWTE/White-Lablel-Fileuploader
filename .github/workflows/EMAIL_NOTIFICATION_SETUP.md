# Email Notification Setup Guide

**Purpose:** Configure email notifications for GitHub Actions workflows
**Last Updated:** 2025-11-11

---

## Overview

The workflows now send email notifications for:
- ✅ **Successful** stage builds and production deployments
- ❌ **Failed** builds, tests, or deployments

**Workflows with Email Notifications:**
- `stage-build-test.yml` - Stage branch builds
- `deploy-to-iis.yml` - Production deployments

---

## Required GitHub Secrets

You need to configure 4 secrets in your GitHub repository:

| Secret Name | Description | Example |
|------------|-------------|---------|
| `NOTIFICATION_EMAIL_USERNAME` | SMTP authentication username | `server123456` |
| `NOTIFICATION_EMAIL_PASSWORD` | SMTP authentication password | `your-smtp-password` |
| `NOTIFICATION_EMAIL_FROM` | Sender email address (FROM field) | `notifications@wte.net` |
| `NOTIFICATION_EMAIL_RECIPIENTS` | Email addresses to receive notifications | `devteam@wte.net` or `dev1@wte.net,dev2@wte.net` |

**Important Notes:**
- `USERNAME`: SMTP authentication credential (SocketLabs Server ID) - also used as the FROM field
- `PASSWORD`: SMTP authentication credential (SocketLabs password)
- `FROM`: The sender email address used for SMTP envelope (Return-Path for bounces)
- For SocketLabs configuration:
  - `from` field uses `USERNAME` (Server ID)
  - `envelope_from` field uses `FROM` (verified email address)

---

## Setup Instructions

### Step 1: Choose Email Provider

The workflows are configured for Gmail SMTP by default, but you can use any SMTP provider.

#### Option A: Gmail (Recommended)

**Requirements:**
- Gmail account (can be organizational Google Workspace account)
- App Password enabled (2FA required)

**SMTP Settings:**
- Server: `smtp.gmail.com`
- Port: `587`
- Security: STARTTLS

#### Option B: Microsoft 365 / Outlook

**SMTP Settings:**
- Server: `smtp.office365.com`
- Port: `587`
- Security: STARTTLS

#### Option C: Custom SMTP Server

**Requirements:**
- SMTP server hostname
- SMTP port (usually 587 or 465)
- Valid credentials

---

### Step 2: Create App Password (Gmail)

If using Gmail, you need to create an App Password:

1. **Enable 2-Factor Authentication:**
   - Go to Google Account settings
   - Security → 2-Step Verification
   - Follow the setup process

2. **Generate App Password:**
   - Go to [Google Account App Passwords](https://myaccount.google.com/apppasswords)
   - Or: Google Account → Security → 2-Step Verification → App passwords
   - Select app: **Mail**
   - Select device: **Other (Custom name)**
   - Enter name: **GitHub Actions - WTE FileUploader**
   - Click **Generate**
   - **Copy the 16-character password** (you won't see it again!)

3. **Save the Password:**
   - This will be your `NOTIFICATION_EMAIL_PASSWORD` secret
   - Format: `xxxx xxxx xxxx xxxx` (remove spaces when adding to GitHub)

---

### Step 3: Configure GitHub Secrets

1. **Navigate to Repository Settings:**
   ```
   GitHub Repository → Settings → Secrets and variables → Actions
   ```

2. **Add Each Secret:**

   **Secret 1: NOTIFICATION_EMAIL_USERNAME**
   - Click **New repository secret**
   - Name: `NOTIFICATION_EMAIL_USERNAME`
   - Value: Your SMTP authentication username (e.g., `server123456`)
   - Click **Add secret**

   **Secret 2: NOTIFICATION_EMAIL_PASSWORD**
   - Click **New repository secret**
   - Name: `NOTIFICATION_EMAIL_PASSWORD`
   - Value: Your SMTP authentication password
   - Click **Add secret**

   **Secret 3: NOTIFICATION_EMAIL_FROM**
   - Click **New repository secret**
   - Name: `NOTIFICATION_EMAIL_FROM`
   - Value: Your sender email address (e.g., `notifications@wte.net`)
   - Click **Add secret**

   **Secret 4: NOTIFICATION_EMAIL_RECIPIENTS**
   - Click **New repository secret**
   - Name: `NOTIFICATION_EMAIL_RECIPIENTS`
   - Value: Email address(es) to receive notifications
     - Single: `devteam@wte.net`
     - Multiple: `dev1@wte.net,dev2@wte.net,manager@wte.net`
   - Click **Add secret**

3. **Verify Secrets:**
   - You should see 4 secrets in the Actions secrets list
   - Secret values are hidden (this is correct)

---

## Email Provider Configuration Examples

### SocketLabs Configuration (Current Setup)

```yaml
server_address: smtp.example.com
server_port: 587
username: ${{ secrets.NOTIFICATION_EMAIL_USERNAME }}  # SocketLabs Server ID
password: ${{ secrets.NOTIFICATION_EMAIL_PASSWORD }}  # SocketLabs Password
from: ${{ secrets.NOTIFICATION_EMAIL_USERNAME }}  # Must be USERNAME for SocketLabs
envelope_from: ${{ secrets.NOTIFICATION_EMAIL_FROM }}  # Verified sender email address
```

**Notes:**
- Username is your SocketLabs Server ID (not an email address)
- `from` field MUST use the USERNAME (Server ID) for SocketLabs
- `envelope_from` uses the verified email address from your SocketLabs account
- FROM address must be verified in your SocketLabs account
- Port 587 with STARTTLS is recommended

---

### Gmail Configuration

```yaml
server_address: smtp.gmail.com
server_port: 587
username: notifications@wte.net
password: abcdabcdabcdabcd  # App password (16 chars, no spaces)
```

**Notes:**
- Must use App Password (not regular password)
- 2FA must be enabled
- Works with personal Gmail or Google Workspace

---

### Microsoft 365 / Outlook Configuration

If using Outlook/Microsoft 365, update the workflows:

```yaml
server_address: smtp.office365.com
server_port: 587
username: ${{ secrets.NOTIFICATION_EMAIL_USERNAME }}
password: ${{ secrets.NOTIFICATION_EMAIL_PASSWORD }}
```

**Notes:**
- Use full email address as username
- Use account password (App Passwords not required for M365)
- May require "Allow less secure apps" setting

---

### SendGrid Configuration

If using SendGrid:

```yaml
server_address: smtp.sendgrid.net
server_port: 587
username: apikey  # Literally "apikey"
password: ${{ secrets.SENDGRID_API_KEY }}  # Your SendGrid API key
```

---

### AWS SES Configuration

If using AWS Simple Email Service:

```yaml
server_address: email-smtp.us-east-1.amazonaws.com  # Your region
server_port: 587
username: ${{ secrets.AWS_SES_SMTP_USERNAME }}
password: ${{ secrets.AWS_SES_SMTP_PASSWORD }}
```

**Notes:**
- Generate SMTP credentials in AWS SES console
- Verify sender email address in SES
- May need to request production access (SES starts in sandbox)

---

## Testing Email Notifications

### Test Stage Workflow

1. **Create a test commit on stage branch:**
   ```bash
   git checkout stage
   echo "# Test" >> test.md
   git add test.md
   git commit -m "Test email notifications"
   git push origin stage
   ```

2. **Check workflow runs:**
   - Go to Actions tab in GitHub
   - Watch the "Stage - Build and Test" workflow
   - Wait for completion (~3-5 minutes)

3. **Verify email received:**
   - Check inbox for `NOTIFICATION_EMAIL_RECIPIENTS`
   - Subject: "✅ Stage Build Successful" or "❌ Stage Build Failed"

---

### Test Production Workflow

**⚠️ Warning:** This will trigger a production deployment!

1. **Manually trigger workflow (safer):**
   - Go to Actions → Deploy to IIS Production
   - Click "Run workflow"
   - Select `main` branch
   - Click "Run workflow"

2. **Or push to main branch:**
   ```bash
   git checkout main
   git merge stage
   git push origin main
   ```

3. **Verify emails received:**
   - Success email: "✅ Production Deployment Successful"
   - Failure email: "❌ Production Deployment Failed"

---

## Email Notification Content

### Success Email (Stage)

```
Subject: ✅ Stage Build Successful - wtesolutions/FileUploader

Stage build and tests completed successfully!

Repository: wtesolutions/FileUploader
Branch: stage
Commit: abc1234...
Triggered by: john.doe
Event: push

Details: https://github.com/wtesolutions/FileUploader/actions/runs/123456

Summary:
- Build: ✅ Passed
- Tests: ✅ 16/16 passed

This branch is ready for merge to main.
```

---

### Success Email (Production)

```
Subject: ✅ Production Deployment Successful - wtesolutions/FileUploader

Production deployment completed successfully!

Repository: wtesolutions/FileUploader
Commit: abc1234...
Deployed by: john.doe
Timestamp: 2025-11-11T10:30:00Z

Details: https://github.com/wtesolutions/FileUploader/actions/runs/123456
Application: https://fileuploader.wte.net

Summary:
- Build: ✅ Passed
- Tests: ✅ 16/16 passed
- Deployment: ✅ Successful
- Smoke Tests: ✅ Passed
```

---

### Failure Email (Stage)

```
Subject: ❌ Stage Build Failed - wtesolutions/FileUploader

⚠️ STAGE BUILD OR TESTS FAILED ⚠️

Repository: wtesolutions/FileUploader
Branch: stage
Commit: abc1234...
Triggered by: john.doe
Event: push

Action Required:
1. Review the logs: https://github.com/wtesolutions/FileUploader/actions/runs/123456
2. Fix the failing build or tests
3. Push fixes to the stage branch

This branch cannot be merged to main until tests pass.
```

---

### Failure Email (Production)

```
Subject: ❌ Production Deployment Failed - wtesolutions/FileUploader

⚠️ PRODUCTION DEPLOYMENT FAILED ⚠️

Repository: wtesolutions/FileUploader
Commit: abc1234...
Triggered by: john.doe
Timestamp: 2025-11-11T10:30:00Z

Failed Stage:
- Build & Test: success
- Deployment: failure

Action Required:
1. Review the logs: https://github.com/wtesolutions/FileUploader/actions/runs/123456
2. Check for errors in the failed stage
3. Fix issues and retry deployment

The production environment may require immediate attention.
```

---

## Customization

### Change Email Recipients

Update the `NOTIFICATION_EMAIL_RECIPIENTS` secret:
- Single recipient: `devteam@wte.net`
- Multiple recipients: `dev@wte.net,qa@wte.net,manager@wte.net`

### Change Email Subject

Edit the workflow files:

```yaml
subject: "Custom Subject - ${{ github.repository }}"
```

### Add CC or BCC

Add to the email step:

```yaml
cc: manager@wte.net
bcc: archive@wte.net
```

### Change Email Priority

Failure emails are marked as high priority:

```yaml
priority: high  # low, normal, high
```

### Add HTML Formatting

```yaml
html_body: |
  <h2>Production Deployment Successful</h2>
  <p><strong>Repository:</strong> ${{ github.repository }}</p>
  <p><strong>Status:</strong> <span style="color:green">✅ Success</span></p>
content_type: text/html
```

---

## Troubleshooting

### Problem: No Emails Received

**Possible Causes:**

1. **Secrets not configured:**
   - Verify all 3 secrets exist in GitHub Settings → Secrets
   - Secret names must match exactly (case-sensitive)

2. **Wrong SMTP credentials:**
   - Gmail: Must use App Password (not regular password)
   - Verify username is correct email address
   - Check password has no spaces

3. **SMTP server blocking:**
   - Gmail: Verify 2FA enabled and App Password generated
   - Check "Less secure apps" setting if applicable

4. **Email in spam folder:**
   - Check spam/junk folder
   - Add sender to whitelist
   - Check email filters

5. **Workflow not running email job:**
   - Check Actions → Workflow run
   - Look for "Email Notification" job
   - If missing, workflow may have syntax error

---

### Problem: Authentication Errors

**Error:** `535 Authentication failed`

**Solutions:**
- Gmail: Create new App Password
- Outlook: Enable SMTP AUTH in admin settings
- Verify username is full email address
- Check password secret has correct value (no extra spaces)

---

### Problem: Connection Timeout

**Error:** `Connection timeout`

**Solutions:**
- Verify SMTP server address is correct
- Check port number (587 for STARTTLS, 465 for SSL)
- Ensure GitHub Actions can reach SMTP server (no firewall blocking)

---

### Problem: Invalid Recipient

**Error:** `Invalid recipient address`

**Solutions:**
- Verify `NOTIFICATION_EMAIL_RECIPIENTS` format
- Multiple recipients: use commas, no spaces: `email1@domain.com,email2@domain.com`
- Ensure email addresses are valid

---

## Security Best Practices

### 1. Use Dedicated Email Account

Create a dedicated email account for CI/CD notifications:
- Example: `cicd-notifications@wte.net`
- Don't use personal email accounts
- Easier to manage and rotate credentials

### 2. Use App Passwords

Never use main account passwords:
- Gmail: Always use App Passwords
- Rotate App Passwords every 6 months
- Revoke unused App Passwords

### 3. Limit Secret Access

GitHub secrets are only available to workflows:
- Secrets are not visible in logs
- Secrets are not accessible to forked repositories
- Only repository admins can view/edit secrets

### 4. Monitor Email Account

- Regular check for unusual activity
- Enable login alerts
- Review sent emails periodically

### 5. Use Least Privilege

Email account should only have permission to send emails:
- No access to sensitive company data
- Limited mailbox storage if possible
- Separate from operational email accounts

---

## Email Provider Comparison

| Provider | Setup Difficulty | Cost | Reliability | Notes |
|----------|-----------------|------|-------------|-------|
| Gmail | Easy | Free | High | Requires App Password, 2FA |
| Google Workspace | Easy | Paid | High | Better for organizations |
| Microsoft 365 | Easy | Paid | High | Good for enterprise |
| SendGrid | Medium | Free tier available | High | 100 emails/day free |
| AWS SES | Medium | Pay per use | High | Requires verification |
| Mailgun | Medium | Free tier available | High | Good API |
| Custom SMTP | Varies | Varies | Varies | Depends on provider |

**Recommendation:** Gmail with App Password for small teams, Google Workspace or M365 for organizations.

---

## Alternative: Using GitHub Actions Marketplace

If you prefer not to set up SMTP, consider these alternatives:

1. **Slack Notifications:**
   ```yaml
   - uses: slackapi/slack-github-action@v1
   ```

2. **Microsoft Teams:**
   ```yaml
   - uses: skitionek/notify-microsoft-teams@master
   ```

3. **Discord:**
   ```yaml
   - uses: sarisia/actions-status-discord@v1
   ```

---

## Summary Checklist

Before workflows can send emails:

- [ ] Choose email provider (SocketLabs configured)
- [ ] Obtain SMTP credentials from provider
- [ ] Add `NOTIFICATION_EMAIL_USERNAME` secret (SMTP auth username)
- [ ] Add `NOTIFICATION_EMAIL_PASSWORD` secret (SMTP auth password)
- [ ] Add `NOTIFICATION_EMAIL_FROM` secret (sender email address)
- [ ] Add `NOTIFICATION_EMAIL_RECIPIENTS` secret (recipient email addresses)
- [ ] Test stage workflow
- [ ] Test production workflow (optional)
- [ ] Verify emails received
- [ ] Add sender to email whitelist (avoid spam)

---

## Support

**For Gmail Issues:**
- [Google App Passwords Help](https://support.google.com/accounts/answer/185833)
- [Gmail SMTP Settings](https://support.google.com/mail/answer/7126229)

**For Workflow Issues:**
- Check GitHub Actions logs
- Review workflow syntax
- Verify secret names match exactly

**For Other Issues:**
- Consult `.github/workflows/QUICK_REFERENCE.md`
- Review GitHub Actions documentation
- Check email provider's SMTP documentation

---

**Last Updated:** 2025-11-11
**Created By:** Claude Code
**Status:** Ready for configuration

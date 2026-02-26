# Direct-to-S3 Upload Testing Plan

**Date:** 2025-11-07
**Build Status:** ✅ Compiled Successfully
**Testing Status:** 🔄 In Progress

---

## Pre-Testing Checklist

### 1. S3 CORS Configuration ⚠️ CRITICAL

Before testing, verify your S3 bucket has CORS configured to allow browser uploads.

**To Check/Configure:**

```bash
# Using AWS CLI (if installed)
aws s3api get-bucket-cors --bucket ncvets

# Expected output should include:
{
    "CORSRules": [{
        "AllowedHeaders": ["*"],
        "AllowedMethods": ["PUT", "GET"],
        "AllowedOrigins": ["https://localhost:5001", "http://localhost:5000"],
        "ExposeHeaders": ["ETag"],
        "MaxAgeSeconds": 3000
    }]
}
```

**To Set CORS (if not configured):**

1. **Option A: Using AWS Console**
   - Go to https://console.aws.amazon.com/s3/
   - Select bucket: `ncvets`
   - Click "Permissions" tab
   - Scroll to "Cross-origin resource sharing (CORS)"
   - Click "Edit"
   - Paste this configuration:

```json
[
    {
        "AllowedHeaders": ["*"],
        "AllowedMethods": ["PUT", "GET"],
        "AllowedOrigins": [
            "https://localhost:5001",
            "http://localhost:5000"
        ],
        "ExposeHeaders": ["ETag"],
        "MaxAgeSeconds": 3000
    }
]
```

2. **Option B: Using AWS CLI**

```bash
# Create cors.json file with above configuration
aws s3api put-bucket-cors --bucket ncvets --cors-configuration file://cors.json
```

**⚠️ Without CORS, direct S3 uploads will fail with browser security errors!**

---

### 2. Database Connection

Verify database connection string in `appsettings.json`:

```json
"ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=FileUploader;User=root;Password=YOUR_DB_PASSWORD;"
}
```

**Test database connectivity:**

```bash
# Using sqlcmd
sqlcmd -S 10.100.1.87 -U WteFileApp -P "YOUR_DB_PASSWORD" -d WTEFileMgr -Q "SELECT COUNT(*) FROM Uploads"
```

---

### 3. Test Files

Create test files of various sizes:

**Small File (1MB):**
```bash
# Windows PowerShell
fsutil file createnew test-1mb.pdf 1048576

# Windows CMD (alternative)
echo. > test-1mb.pdf
```

**Medium File (100MB):**
```bash
fsutil file createnew test-100mb.pdf 104857600
```

**Large File (500MB):**
```bash
fsutil file createnew test-500mb.pdf 524288000
```

**Very Large File (1GB) - Optional:**
```bash
fsutil file createnew test-1gb.pdf 1073741824
```

Place these files in a test folder you can easily access.

---

## Test Execution

### Test 1: Basic Upload Flow (Small File)

**Objective:** Verify the complete 3-step upload flow works

**Steps:**
1. Start the application (see commands below)
2. Open browser to https://localhost:5001
3. Enter email: `test@example.com`
4. Click "Continue"
5. On upload page, select `test-1mb.pdf`
6. Add notes: "Test upload - small file"
7. Open browser Developer Tools (F12)
8. Click "Console" tab
9. Click "Upload File" button

**Expected Results:**

✅ **Browser Console Logs:**
```
Pre-signed URL received for: test-1mb-[guid].pdf
Uploading file directly to S3 - File: test-1mb.pdf, Size: 1048576
S3 Response Status: 200
File uploaded to S3 successfully
```

✅ **Progress Bar:**
- Shows: "Preparing upload..." (0%)
- Shows: "Getting upload URL..." (5%)
- Shows: "Uploading to S3..." (10%)
- Shows: "Uploading... X%" (10-95%)
- Shows: "Finalizing upload..." (95%)
- Shows: "Upload complete!" (100%)

✅ **Success Modal:**
- "Thank you! Your file has been securely received." message appears

✅ **Server Logs** (check console where app is running):
```
[Information] GetPresignedUrl API called for file: test-1mb.pdf
[Information] Generated pre-signed upload URL for test-1mb.pdf at assets/2025/11/07/test-1mb-[guid].pdf
[Information] CompleteUpload API called for file: test-1mb-[guid].pdf, size: 1048576
[Information] Completing upload for test-1mb-[guid].pdf from test@example.com
[Information] Upload recorded: [uploadID] from test@example.com
```

✅ **Database Verification:**
```sql
-- Check upload was recorded
SELECT TOP 1
    Email, OriginalFileName, FileName, FileSize, S3Path, UploadDate
FROM Uploads
ORDER BY UploadDate DESC;

-- Expected:
-- Email: test@example.com
-- OriginalFileName: test-1mb.pdf
-- FileName: test-1mb-[guid].pdf
-- FileSize: 1048576
-- S3Path: assets/2025/11/07/test-1mb-[guid].pdf
```

✅ **Email Verification:**
- Check `test@example.com` inbox for confirmation email
- Check `sales@wte.net` inbox for notification email

✅ **S3 Verification:**
- File exists at: `s3://ncvets/assets/2025/11/07/test-1mb-[guid].pdf`
- File size: 1048576 bytes

**❌ If Failed:**
- Check browser console for errors
- Check browser Network tab for failed requests
- Check server logs for exceptions
- Verify S3 CORS configuration
- Verify database connection

---

### Test 2: Rate Limiting Fix

**Objective:** Verify rate limiting only consumes 1 slot per upload

**Steps:**
1. Complete Test 1 (first upload)
2. Refresh page and upload another file (second upload)
3. Refresh page and upload another file (third upload)

**Expected Results:**

✅ **All 3 uploads succeed**

✅ **Check rate limit (in server logs or application memory)**
- IP should show 3 uploads, not 6-9
- Rate limit counter: 3/10 used

**Verification Query:**
```sql
-- Count uploads from same IP in last hour
SELECT IPAddress, COUNT(*) as UploadCount
FROM Uploads
WHERE UploadDate > DATEADD(HOUR, -1, GETUTCDATE())
GROUP BY IPAddress;

-- Expected: Count = 3 for your test IP
```

---

### Test 3: Large File Upload (500MB)

**Objective:** Verify large files upload without server bottleneck

**Steps:**
1. Repeat Test 1 steps with `test-500mb.pdf`
2. Monitor server resource usage during upload

**Expected Results:**

✅ **Upload completes successfully**

✅ **Server Resource Usage:**
- CPU: < 10% during upload
- Memory: No significant increase during upload
- Network: Minimal bandwidth usage (only metadata, not file)

✅ **Upload duration:**
- Should complete in 1-3 minutes (depending on internet speed)
- Progress tracking works smoothly throughout

✅ **S3 File:**
- Verify file in S3 has correct size: 524288000 bytes

**📊 Performance Comparison:**
- Old flow: Server would consume ~500MB memory + high CPU
- New flow: Server uses minimal resources

---

### Test 4: Error Handling - Invalid File Type

**Objective:** Verify file type validation

**Steps:**
1. Create test file: `test.exe` (any content)
2. Try to upload it

**Expected Results:**

✅ **Upload rejected before pre-signed URL requested**

✅ **Error message:**
```
File type not allowed. Allowed types: .pdf, .docx, .xlsx, .jpg, .jpeg, .png, .zip, ...
```

✅ **No server logs** for GetPresignedUrl (validation happens client-side first)

---

### Test 5: Error Handling - File Too Large

**Objective:** Verify file size validation

**Steps:**
1. Create 6GB file (if possible):
   ```bash
   fsutil file createnew test-6gb.pdf 6442450944
   ```
2. Try to upload it

**Expected Results:**

✅ **Upload rejected immediately**

✅ **Error message:**
```
File exceeds 5GB maximum size
```

✅ **No network requests** (validation happens client-side)

---

### Test 6: Error Handling - Session Expiration

**Objective:** Verify session timeout handling

**Steps:**
1. Enter email and reach upload page
2. Wait 21 minutes (session timeout is 20 minutes)
3. Try to upload file

**Expected Results:**

✅ **Error returned from server:**
```json
{
    "error": "Session expired. Please start over."
}
```

✅ **User sees error message:**
```
Session expired. Please start over.
```

**Alternative (Faster Test):**
1. Clear browser cookies/session storage
2. Try to upload directly to /Upload page
3. Should redirect to landing page or show session error

---

### Test 7: Network Interruption Recovery

**Objective:** Verify error handling for network issues

**Steps:**
1. Start uploading large file (500MB)
2. During upload (when progress is ~50%), disconnect network
   - Disable WiFi, or
   - Unplug ethernet cable
3. Wait for error
4. Reconnect network
5. Try to upload again

**Expected Results:**

✅ **Step 3: Error displayed:**
```
Network error during upload to S3
```

✅ **Step 5: New upload succeeds**
- File uploaded successfully
- New GUID assigned to filename
- Progress tracking works

---

### Test 8: Concurrent Uploads

**Objective:** Verify multiple users can upload simultaneously

**Steps:**
1. Open 2 browser windows (or use incognito for second)
2. In Window 1: Start uploading 500MB file as `user1@example.com`
3. In Window 2: Start uploading 500MB file as `user2@example.com` (before Window 1 completes)

**Expected Results:**

✅ **Both uploads complete successfully**

✅ **Different GUIDs assigned** to each file

✅ **Server performance remains good:**
- No significant CPU/memory increase
- Both uploads progress smoothly

✅ **Database verification:**
```sql
-- Both uploads recorded with different IDs
SELECT Email, FileName, UploadDate
FROM Uploads
ORDER BY UploadDate DESC;

-- Expected: 2 records with different emails and GUIDs
```

---

### Test 9: Progress Tracking Accuracy

**Objective:** Verify progress bar reflects actual upload progress

**Steps:**
1. Upload 100MB file
2. Watch progress bar during upload
3. Note progress percentages

**Expected Results:**

✅ **Progress stages:**
- 0%: "Preparing upload..."
- 5%: "Getting upload URL..."
- 10-95%: "Uploading... X%" (smooth progression)
- 95%: "Finalizing upload..."
- 100%: "Upload complete!"

✅ **Progress is smooth:**
- No jumping from 0% to 100%
- No getting stuck at specific percentages
- Reflects actual S3 upload progress

✅ **Timing is reasonable:**
- Doesn't stay at 100% for long before showing success modal

---

### Test 10: Browser Compatibility

**Objective:** Verify upload works in different browsers

**Browsers to Test:**
- [ ] Chrome/Edge (Chromium)
- [ ] Firefox
- [ ] Safari (if available)

**For each browser:**
1. Repeat Test 1 (basic upload)
2. Verify console logs show expected output
3. Verify progress tracking works
4. Verify success modal appears

**Expected Results:**

✅ **All browsers successfully upload files**

✅ **Console logs identical** across browsers

✅ **UI/UX consistent** across browsers

---

## Test Results Summary

| Test # | Description | Status | Notes |
|--------|-------------|--------|-------|
| 1 | Basic Upload Flow | ⬜ | Small file (1MB) |
| 2 | Rate Limiting Fix | ⬜ | 3 uploads = 3 slots |
| 3 | Large File Upload | ⬜ | 500MB file |
| 4 | Invalid File Type | ⬜ | .exe rejected |
| 5 | File Too Large | ⬜ | 6GB rejected |
| 6 | Session Expiration | ⬜ | After 20 minutes |
| 7 | Network Interruption | ⬜ | Recovery test |
| 8 | Concurrent Uploads | ⬜ | Multi-user |
| 9 | Progress Tracking | ⬜ | Accuracy test |
| 10 | Browser Compatibility | ⬜ | Chrome/Firefox/Safari |

**Legend:**
- ⬜ Not started
- 🔄 In progress
- ✅ Passed
- ❌ Failed

---

## Troubleshooting Guide

### Issue: "Network error during upload to S3"

**Possible Causes:**
1. **CORS not configured** on S3 bucket
   - Solution: Configure CORS (see Pre-Testing Checklist)

2. **Pre-signed URL expired**
   - Check: Are you waiting > 15 minutes to upload?
   - Solution: Upload within 15 minutes of getting URL

3. **Network connectivity issue**
   - Solution: Check internet connection

**Debugging:**
1. Open browser Network tab (F12 → Network)
2. Look for PUT request to `s3.amazonaws.com`
3. Check response status:
   - 403: CORS issue or expired URL
   - 500: S3 service error
   - 0: Network/CORS issue

---

### Issue: "Session expired. Please start over."

**Possible Causes:**
1. **Session actually expired** (20 minute timeout)
   - Solution: Complete upload within 20 minutes

2. **Cookies disabled** in browser
   - Solution: Enable cookies

3. **Session storage cleared**
   - Solution: Don't clear browser data during upload

---

### Issue: Upload stuck at specific percentage

**Possible Causes:**
1. **Slow network** for large file
   - Solution: Be patient, check actual upload progress in Network tab

2. **JavaScript error**
   - Check browser console for errors

3. **Server error during CompleteUpload**
   - Check server logs

---

### Issue: No emails received

**Possible Causes:**
1. **SMTP configuration incorrect**
   - Check appsettings.json SMTP settings
   - Test SMTP connectivity: `telnet smtp.example.com 587`

2. **Emails in spam folder**
   - Check spam/junk folder

3. **Email send failed** (fire-and-forget pattern)
   - Check server logs for email errors
   - See TODO item #6 for permanent fix

---

## Running the Application

### Option 1: Visual Studio
1. Open `WTEFileUploader.sln` in Visual Studio
2. Press F5 or click "Run"
3. Browser opens automatically

### Option 2: Command Line
```bash
cd D:\Git\wtesolutions\FileUploader\WTEFileUploader
dotnet run
```

Then open browser to: https://localhost:5001

### Option 3: Watch Mode (auto-reload on changes)
```bash
cd D:\Git\wtesolutions\FileUploader\WTEFileUploader
dotnet watch run
```

---

## Post-Testing Cleanup

### Clean Up Test Data

**Database:**
```sql
-- Delete test uploads
DELETE FROM Uploads WHERE Email LIKE 'test%@example.com';

-- Delete test domains
DELETE FROM ClientDomains WHERE DomainName = 'example.com';
```

**S3:**
```bash
# List test files
aws s3 ls s3://ncvets/assets/2025/11/07/ --recursive | grep test-

# Delete test files
aws s3 rm s3://ncvets/assets/2025/11/07/test-1mb-[guid].pdf
aws s3 rm s3://ncvets/assets/2025/11/07/test-100mb-[guid].pdf
# etc.
```

**Local Test Files:**
```bash
# Delete local test files
del test-*.pdf
```

---

## Success Criteria

Implementation is considered **READY FOR PRODUCTION** when:

- [ ] All 10 tests pass ✅
- [ ] No console errors during uploads
- [ ] Server resource usage remains low during large uploads
- [ ] Database records created correctly
- [ ] S3 files uploaded successfully
- [ ] Emails sent (or logged error if SMTP not configured)
- [ ] Rate limiting works correctly (1 slot per upload)
- [ ] Error handling graceful for all failure scenarios
- [ ] Progress tracking accurate
- [ ] Works in Chrome, Firefox, and Safari

---

**Testing Started:** _______________
**Testing Completed:** _______________
**Tested By:** _______________
**Result:** ⬜ PASS / ⬜ FAIL
**Notes:** _______________________________________________


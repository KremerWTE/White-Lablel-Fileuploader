# Quick Start Testing Guide

**Status:** Ready to test! ✅ Build passed, ✅ Test files created

---

## ⚠️ CRITICAL: S3 CORS Configuration (Do This First!)

**Without CORS, uploads will fail with browser security errors!**

### Configure CORS Now:

1. **Go to AWS Console:** https://console.aws.amazon.com/s3/
2. **Click on bucket:** `ncvets`
3. **Click:** Permissions tab
4. **Scroll to:** Cross-origin resource sharing (CORS)
5. **Click:** Edit
6. **Paste this** (from `cors.json` file):

```json
[
    {
        "AllowedHeaders": ["*"],
        "AllowedMethods": ["PUT", "GET", "HEAD"],
        "AllowedOrigins": [
            "https://localhost:5001",
            "http://localhost:5000",
            "https://localhost:7001"
        ],
        "ExposeHeaders": ["ETag", "x-amz-server-side-encryption", "x-amz-request-id", "x-amz-id-2"],
        "MaxAgeSeconds": 3000
    }
]
```

7. **Click:** Save changes
8. **Verify:** You see "Successfully edited CORS configuration"

---

## Step 1: Run the Application

Open PowerShell in this directory and run:

```powershell
cd WTEFileUploader
dotnet run
```

**Expected output:**
```
Building...
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: https://localhost:5001
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5000
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shutdown.
```

✅ **Application is running!**

---

## Step 2: Open Browser

Open your browser to: **https://localhost:5001**

You should see the landing page with:
- WTE logo
- Email input field
- "Continue" button

---

## Step 3: Test Basic Upload (TEST 1)

### 3.1 Enter Email
1. Enter: `test@example.com`
2. Click "Continue"

### 3.2 Upload Page
You should now see the upload page with:
- Your masked email at top
- Drag & drop zone
- Notes textarea
- Upload button

### 3.3 Prepare Browser Console
1. Press **F12** to open Developer Tools
2. Click **Console** tab
3. Leave it open to see logs during upload

### 3.4 Select File
1. Click the drop zone OR drag file
2. Select: `TestFiles\test-1mb.pdf`
3. You should see file info appear (name and size)

### 3.5 Add Notes
Type in notes field: "Test upload - verifying direct S3 upload"

### 3.6 Upload!
Click "Upload File" button

### 3.7 Watch For Success

**✅ Browser Console should show:**
```javascript
Pre-signed URL received for: test-1mb-[some-guid].pdf
Uploading file directly to S3 - File: test-1mb.pdf, Size: 1048576
S3 Response Status: 200
File uploaded to S3 successfully
```

**✅ Progress bar should show:**
- "Preparing upload..." (0%)
- "Getting upload URL..." (5%)
- "Uploading to S3..." (10%)
- "Uploading... 50%" (progressing smoothly)
- "Uploading... 100%"
- "Finalizing upload..." (95%)
- "Upload complete!" (100%)

**✅ Success modal should appear:**
"Thank you! Your file has been securely received."

### 3.8 Check Server Logs

Look at the PowerShell window where app is running.

**✅ Should see:**
```
[Information] GetPresignedUrl API called for file: test-1mb.pdf
[Information] Generated pre-signed upload URL for test-1mb.pdf at assets/2025/01/07/test-1mb-[guid].pdf
[Information] CompleteUpload API called for file: test-1mb-[guid].pdf, size: 1048576
[Information] Completing upload for test-1mb-[guid].pdf from test@example.com
[Information] Upload recorded: [some-guid] from test@example.com
```

**✅ NO errors or warnings** (except the deprecation warning for UploadFile - that's expected)

---

## Step 4: Verify Upload Success

### 4.1 Check Database

Open SQL Server Management Studio or run:

```sql
USE WTEFileMgr;

SELECT TOP 5
    Email,
    OriginalFileName,
    FileName,
    FileSize,
    S3Path,
    UploadDate,
    Notes
FROM Uploads
ORDER BY UploadDate DESC;
```

**✅ Should see your upload:**
- Email: test@example.com
- OriginalFileName: test-1mb.pdf
- FileName: test-1mb-[guid].pdf
- FileSize: 1048576
- S3Path: assets/2025/01/07/test-1mb-[guid].pdf
- Notes: "Test upload - verifying direct S3 upload"

### 4.2 Check S3 (Optional)

If you have AWS access:
1. Go to S3 Console: https://s3.console.aws.amazon.com/s3/buckets/ncvets
2. Navigate to: `assets/2025/01/07/`
3. Find file: `test-1mb-[guid].pdf`
4. Verify size: 1 MB

### 4.3 Check Emails (If SMTP Configured)

Check these inboxes:
- `test@example.com` - Should have upload confirmation
- `sales@wte.net` - Should have sales notification

**Note:** If SMTP not configured, emails will fail silently. Check server logs for email errors.

---

## 🎉 SUCCESS! If all above passed, your implementation is working!

---

## Quick Tests 2-5

### Test 2: Verify Rate Limiting Fix

1. Refresh page
2. Upload another file: `TestFiles\test-10mb.pdf`
3. Refresh page again
4. Upload third file: `TestFiles\test-10mb.pdf`

**✅ All 3 uploads should succeed**

Check database:
```sql
SELECT COUNT(*) as UploadCount
FROM Uploads
WHERE UploadDate > DATEADD(HOUR, -1, GETUTCDATE())
  AND Email = 'test@example.com';
```

**Expected:** Count = 3 (not 0 due to rate limiting bug)

---

### Test 3: Large File Upload

1. Start fresh session (close and reopen browser)
2. Enter email: `largefiletest@example.com`
3. Select file: `TestFiles\test-100mb.pdf`
4. Click Upload
5. **Watch server resource usage** in Task Manager
   - CPU should stay LOW (< 10%)
   - Memory should NOT spike by 100MB

**✅ Upload completes successfully**
**✅ Server resources stay low** (proving direct S3 upload works!)

---

### Test 4: Invalid File Type

1. Try to upload: `TestFiles\test-invalid.exe`

**✅ Should show error BEFORE getting pre-signed URL:**
```
File type not allowed. Allowed types: .pdf, .docx, .xlsx, ...
```

**✅ NO server logs** for GetPresignedUrl (rejected client-side)

---

### Test 5: Progress Tracking

1. Upload: `TestFiles\test-100mb.pdf`
2. Watch progress bar

**✅ Progress should:**
- Start at 0%
- Move to 5% (getting URL)
- Progress smoothly from 10% to 95%
- Finish at 100%
- NOT jump from 0% to 100%

---

## Common Issues & Solutions

### ❌ "Access to XMLHttpRequest... blocked by CORS policy"

**Cause:** CORS not configured on S3 bucket

**Solution:**
1. Go to AWS Console S3
2. Configure CORS as shown above
3. Wait 30 seconds for changes to propagate
4. Try upload again

---

### ❌ "Session expired. Please start over."

**Cause:** No session found

**Solution:**
1. Start from landing page (enter email)
2. Don't refresh upload page
3. Complete upload within 20 minutes

---

### ❌ Upload stuck at specific %

**Cause:** Slow network or large file

**Solution:**
1. Check Network tab in browser dev tools
2. Look for PUT request to s3.amazonaws.com
3. Watch uploaded size increasing
4. Be patient for large files

---

### ❌ Server shows errors

**Cause:** Various (check specific error)

**Common fixes:**
1. Restart application
2. Check database connection
3. Check S3 credentials in appsettings.json
4. Check SMTP settings if email errors

---

## Test Results Checklist

- [ ] ✅ Application builds successfully
- [ ] ✅ Test files created
- [ ] ✅ S3 CORS configured
- [ ] ✅ Application runs without errors
- [ ] ✅ Landing page loads
- [ ] ✅ Can enter email and proceed
- [ ] ✅ Upload page shows correctly
- [ ] ✅ Can select file
- [ ] ✅ Upload completes successfully
- [ ] ✅ Browser console shows pre-signed URL logs
- [ ] ✅ Server console shows all 3 API calls
- [ ] ✅ Database record created
- [ ] ✅ S3 file uploaded
- [ ] ✅ Progress bar works smoothly
- [ ] ✅ Rate limiting works (3 uploads = 3 slots)
- [ ] ✅ Large file uploads efficiently
- [ ] ✅ Invalid file types rejected
- [ ] ✅ Server resources stay low during upload

---

## Next Steps After Successful Testing

1. Review full TEST_PLAN.md for comprehensive testing
2. Test in different browsers (Chrome, Firefox, Edge)
3. Test concurrent uploads
4. Test network interruption recovery
5. Clean up test data (see TEST_PLAN.md cleanup section)
6. Deploy to staging environment
7. Update TODO.md to mark items #2 and #5 as completed

---

## Stop Application

When done testing, press **Ctrl+C** in the PowerShell window where app is running.

---

**Happy Testing! 🚀**

If you encounter issues not covered here, check:
- Full TEST_PLAN.md
- IMPLEMENTATION_NOTES.md
- Server logs for detailed errors

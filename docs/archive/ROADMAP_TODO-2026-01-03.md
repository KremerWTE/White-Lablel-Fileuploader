# WTE File Upload Portal - Roadmap TODO

**Last Updated:** 2025-11-12
**Based On:** PROJECT_STATUS_AND_ROADMAP.md
**Organization:** By automation capability (Claude-first)
**Total Effort:** 65-86 hours over 16 weeks

---

## 📖 How to Use This Document

This TODO list is organized by **who can start the work first**, not by traditional priority levels. This allows Claude to work independently on tasks while human tasks are being prepared.

**Organization:**
1. 🤖 **Claude Can Do Independently** - No human intervention needed
2. 🤖👤 **Claude Starts, Human Finishes** - Claude does bulk work, human reviews/tests
3. 👤🤖 **Human Starts, Claude Finishes** - Human sets up, Claude implements
4. 👤 **Human Required Throughout** - Human must do the work

**Status Indicators:**
- [ ] Not started
- [🔄] In progress
- [✅] Complete
- [⏸️] Blocked (waiting on dependency)
- [❌] Cancelled/Deferred

---

## 🤖 Section 1: Claude Can Do Independently
**Total: ~15 hours | No human intervention required**

These tasks can be completed by Claude without any human input. Claude can start immediately and complete fully.

### Sprint 0: Documentation (30 min)

- [ ] **Update README with production URL** (5 min)
  - Update homepage URL references
  - Add production environment section
  - Update status badges

- [ ] **Mark deployment tasks complete in TODO.md** (5 min)
  - Update completion checkboxes
  - Update progress percentage
  - Update last updated date

- [ ] **Create deployment summary document** (20 min)
  - Document deployment process
  - List configurations applied
  - Note any issues encountered

### Sprint 1: Code Updates (2h 20m)

- [⏸️] **Update allowed file extensions list** (20 min)
  - Remove: `.env`, `.key`, `.pem`, `.pfx`, `.sql`, `.ini`, `.toml`
  - Update FileUploadValidator.cs
  - Update documentation
  - **Dependency:** None
  - **After:** Task can be done immediately

- [⏸️] **Add appsettings files to .gitignore** (10 min)
  - Add `appsettings.*.json` to .gitignore
  - Add `*.Production.json` pattern
  - Commit changes
  - **Dependency:** None

- [⏸️] **Configure environment variables for credentials** (30 min)
  - Update appsettings.json to use env vars
  - Document environment variable names
  - Update configuration loading code
  - **Dependency:** Previous task complete

- [⏸️] **Remove credentials from git history (BFG)** (45 min)
  - Install BFG Repo-Cleaner
  - Create passwords.txt with all secrets
  - Run BFG to remove secrets
  - Force push cleaned history
  - **Dependency:** Human rotated credentials
  - **Warning:** Requires human verification before force push

- [⏸️] **Update deployment docs for env vars** (20 min)
  - Update IIS_DEPLOYMENT_GUIDE.md
  - Update SETUP_GUIDE.md
  - Add environment variable setup section
  - **Dependency:** Env var task complete

### Sprint 2: Code Quality (9h 35m)

- [ ] **Optimize token cleanup query** (25 min)
  - Replace LINQ with ExecuteDeleteAsync
  - Add delete count logging
  - Update TokenCleanupService.cs
  - **Dependency:** None

- [ ] **Create EmailUtility class** (1h 10m)
  - Create Utilities/EmailUtility.cs
  - Implement MaskEmail static method
  - Update all email masking usages
  - Create unit tests
  - **Dependency:** None

- [ ] **Create FileUtility class** (1h 20m)
  - Create Utilities/FileUtility.cs
  - Implement FormatFileSize static method
  - Update C# usages (keep JS separate)
  - Create unit tests
  - **Dependency:** None

- [ ] **Create IUploadProcessingService interface** (30 min)
  - Define service contract
  - Document all methods
  - Add to Services folder
  - **Dependency:** None

- [ ] **Implement UploadProcessingService** (1h 30m)
  - Extract shared logic from endpoints
  - Implement all interface methods
  - Add logging
  - **Dependency:** Interface created

- [ ] **Update GetPresignedUrl endpoint** (30 min)
  - Inject IUploadProcessingService
  - Replace inline logic with service calls
  - Test endpoint
  - **Dependency:** Service implemented

- [ ] **Update CompleteUpload endpoint** (30 min)
  - Inject IUploadProcessingService
  - Replace inline logic with service calls
  - Test endpoint
  - **Dependency:** Service implemented

- [ ] **Create unit tests for UploadProcessingService** (1h)
  - Test presigned URL generation
  - Test upload completion
  - Test error scenarios
  - **Dependency:** Service implemented

- [ ] **Review all logging for PII** (1h)
  - Search for email logging
  - Search for IP address logging
  - Identify other PII fields
  - Document findings
  - **Dependency:** None

- [ ] **Update logs to use EmailUtility.MaskEmail** (1h)
  - Replace all email logging
  - Test log output
  - Verify masking works
  - **Dependency:** EmailUtility created, PII review done

- [ ] **Document PII redaction policy** (30 min)
  - Create docs/PII_REDACTION_POLICY.md
  - List all PII fields
  - Document masking rules
  - **Dependency:** PII review complete

- [ ] **Create composite index migration** (20 min)
  - Create EF migration for OTP table
  - Add composite index (Email, Code, CreatedAt)
  - Document index purpose
  - **Dependency:** None

- [ ] **Document composite index** (10 min)
  - Update database documentation
  - Note performance improvement
  - **Dependency:** Migration created

- [ ] **Update documentation to .NET 9** (15 min)
  - Confirm .NET 9 references in all docs
  - Update any outdated version numbers
  - **Dependency:** None

### Sprint 3: .NET 10 Upgrade (4h 35m) - Start January 2026

- [⏸️] **Create upgrade branch** (2 min)
  - `git checkout -b upgrade/dotnet10`
  - **Dependency:** .NET 10 GA + 2 months (January 2026)

- [⏸️] **Commit all current changes** (5 min)
  - Ensure clean working tree
  - Commit any pending work
  - **Dependency:** Branch created

- [⏸️] **Update WTEFileUploader.csproj** (5 min)
  - Change `<TargetFramework>net9.0</TargetFramework>` to `net10.0`
  - Save file
  - **Dependency:** Branch created

- [⏸️] **Update WTEFileUploader.Tests.csproj** (5 min)
  - Change target framework to net10.0
  - Save file
  - **Dependency:** Branch created

- [⏸️] **Update global.json if exists** (5 min)
  - Update SDK version to 10.0.x
  - Save file
  - **Dependency:** Project files updated

- [⏸️] **Update NuGet packages** (45 min)
  - Update Microsoft.AspNetCore.* to 10.0.x
  - Update Entity Framework Core to 10.0.x
  - Update AWS SDK (check compatibility)
  - Update Serilog packages
  - Update test packages
  - **Dependency:** Project files updated

- [⏸️] **Document package changes** (15 min)
  - Create package update log
  - Note any breaking changes
  - **Dependency:** Packages updated

- [⏸️] **Update stage-build-test.yml** (10 min)
  - Change `dotnet-version: '9.0.x'` to `'10.0.x'`
  - Save and commit
  - **Dependency:** Code changes committed

- [⏸️] **Update deploy-to-iis.yml** (10 min)
  - Change `dotnet-version: '9.0.x'` to `'10.0.x'`
  - Save and commit
  - **Dependency:** Code changes committed

- [⏸️] **Review code for .NET 10 breaking changes** (1h)
  - Check breaking changes list
  - Search for deprecated APIs
  - Search for removed features
  - Document issues found
  - **Dependency:** .NET 10 docs available

- [⏸️] **Review code for deprecated APIs** (30 min)
  - Check obsolete attributes
  - Review warning messages
  - Plan replacements
  - **Dependency:** Breaking changes review

- [⏸️] **Search for .NET 9-specific features** (30 min)
  - Check for C# 13 syntax
  - Check for .NET 9-only APIs
  - Verify .NET 10 compatibility
  - **Dependency:** Code review complete

- [⏸️] **Clean all builds** (5 min)
  - Run `dotnet clean`
  - Delete bin/obj folders
  - **Dependency:** Code ready

- [⏸️] **Clear NuGet cache** (5 min)
  - Run `dotnet nuget locals all --clear`
  - **Dependency:** Builds cleaned

- [⏸️] **Restore packages** (5 min)
  - Run `dotnet restore`
  - Verify no errors
  - **Dependency:** Cache cleared

- [⏸️] **Build in Debug mode** (5 min)
  - Run `dotnet build --configuration Debug`
  - Check for errors
  - **Dependency:** Packages restored

- [⏸️] **Build in Release mode** (5 min)
  - Run `dotnet build --configuration Release`
  - Check for errors
  - **Dependency:** Debug build successful

- [⏸️] **Run all unit tests** (10 min)
  - Run `dotnet test --configuration Release`
  - Verify all tests pass
  - **Dependency:** Release build successful

- [⏸️] **Generate test coverage report** (10 min)
  - Run with code coverage
  - Generate report
  - **Dependency:** Tests passing

- [⏸️] **Commit upgrade changes** (15 min)
  - Stage all changes
  - Write detailed commit message
  - Push to remote
  - **Dependency:** Tests passing

- [⏸️] **Create PR to stage branch** (15 min)
  - Create pull request
  - Write detailed description
  - List all changes
  - Document testing done
  - **Dependency:** Changes committed

- [⏸️] **Update README.md for .NET 10** (15 min)
  - Update prerequisites
  - Update installation instructions
  - Update version numbers
  - **Dependency:** Upgrade tested

- [⏸️] **Update SETUP_GUIDE.md** (20 min)
  - Update .NET 10 SDK instructions
  - Update download links
  - **Dependency:** Upgrade tested

- [⏸️] **Update IIS_DEPLOYMENT_GUIDE.md** (15 min)
  - Update Hosting Bundle version
  - Update installation steps
  - **Dependency:** Upgrade tested

- [⏸️] **Update SELF_HOSTED_RUNNER_SETUP.md** (15 min)
  - Update SDK installation
  - Update runtime requirements
  - **Dependency:** Upgrade tested

- [⏸️] **Update workflow documentation** (15 min)
  - Update README.md in .github/workflows
  - Update QUICK_REFERENCE.md
  - **Dependency:** Upgrade tested

- [⏸️] **Update TODO.md** (10 min)
  - Mark task #15 complete
  - Add .NET 10 notes
  - Update statistics
  - **Dependency:** Upgrade complete

### Sprint 4: Advanced Features (12h 40m)

- [ ] **Design multi-file UI mockup** (1h)
  - Sketch upload page changes
  - Design batch display
  - Plan user flow
  - **Dependency:** None

- [ ] **Update upload.js for file arrays** (2h)
  - Support multiple file selection
  - Handle file queue
  - Update progress tracking
  - **Dependency:** UI design complete

- [ ] **Create UploadBatch table migration** (30 min)
  - Design table schema
  - Create EF migration
  - Add UploadBatchID to Uploads table
  - **Dependency:** None

- [ ] **Implement upload queue logic** (2h)
  - Create batch processing
  - Handle sequential uploads
  - Update endpoints
  - **Dependency:** Migration created, JS updated

- [ ] **Update admin dashboard for batches** (1h)
  - Show batch grouping
  - Display batch status
  - Add batch filters
  - **Dependency:** Queue logic implemented

- [ ] **Add bulk download functionality** (1h)
  - Create ZIP download endpoint
  - Handle multiple S3 files
  - Update UI
  - **Dependency:** Batch display working

- [ ] **Update email notifications for batches** (1h)
  - Modify email templates
  - Include batch information
  - Test email format
  - **Dependency:** Batch logic complete

- [ ] **Document multi-file upload** (1h)
  - Update user documentation
  - Add admin guide
  - Document API changes
  - **Dependency:** Feature complete

- [ ] **Create AdminAuditLog table** (30 min)
  - Design schema
  - Create EF migration
  - Add indexes
  - **Dependency:** None

- [ ] **Create IAuditService interface** (20 min)
  - Define audit methods
  - Document usage
  - **Dependency:** Table created

- [ ] **Implement AuditService** (1h)
  - Implement interface
  - Add logging
  - Add retention logic
  - **Dependency:** Interface defined

- [ ] **Add logging to admin actions** (1h 30m)
  - Login/logout
  - File downloads
  - View access
  - Settings changes
  - **Dependency:** Service implemented

- [ ] **Create admin audit log viewer** (1h)
  - New Razor page
  - Display audit entries
  - Add filtering
  - **Dependency:** Audit logging active

- [ ] **Install MimeDetective package** (10 min)
  - Add NuGet package
  - Verify installation
  - **Dependency:** None

- [ ] **Create IFileValidationService** (30 min)
  - Define validation interface
  - Document methods
  - **Dependency:** MimeDetective installed

- [ ] **Implement magic number validation** (1h 30m)
  - Implement validation logic
  - Check file headers
  - Verify against extensions
  - **Dependency:** Interface created

- [ ] **Update GetPresignedUrl for validation** (30 min)
  - Add validation call
  - Handle validation failures
  - Return error messages
  - **Dependency:** Validation service ready

- [ ] **Add session renewal middleware** (1h)
  - Create middleware
  - Configure renewal logic
  - Add to pipeline
  - **Dependency:** None

- [ ] **Add "Remember Me" option** (30 min)
  - Update login page
  - Extend session duration
  - Add checkbox
  - **Dependency:** Middleware created

- [ ] **Document session renewal** (15 min)
  - Update admin guide
  - Document behavior
  - **Dependency:** Feature complete

- [ ] **Create /health endpoint** (30 min)
  - Create new endpoint
  - Return JSON status
  - Add to routing
  - **Dependency:** None

- [ ] **Add database connectivity check** (20 min)
  - Test DB connection
  - Include in health response
  - **Dependency:** Endpoint created

- [ ] **Add S3 connectivity check** (20 min)
  - Test S3 access
  - Include in health response
  - **Dependency:** Endpoint created

- [ ] **Update smoke tests for health endpoint** (20 min)
  - Add health check to deploy workflow
  - Verify response format
  - **Dependency:** Health endpoint working

- [ ] **Document health endpoint** (15 min)
  - Add API documentation
  - Document response format
  - **Dependency:** Feature complete

### Sprint 5: UI/UX Polish (2h 40m)

- [ ] **Update textarea HTML for notes** (10 min)
  - Add character counter element
  - Add data attributes
  - **Dependency:** None

- [ ] **Add JavaScript character counter** (15 min)
  - Implement counter logic
  - Update on input
  - **Dependency:** HTML updated

- [ ] **Show warning at 90% capacity** (10 min)
  - Add CSS for warning
  - Trigger at 1800 chars
  - **Dependency:** Counter implemented

- [ ] **Design error page** (45 min)
  - Create error.cshtml
  - Add WTE branding
  - Style page
  - **Dependency:** None

- [ ] **Add support contact info** (15 min)
  - Add email/phone
  - Add support hours
  - **Dependency:** Error page created

- [ ] **Create privacy page** (30 min)
  - Create privacy.cshtml
  - Add basic structure
  - Style page
  - **Dependency:** None

- [ ] **Link privacy from footer** (10 min)
  - Update _Layout.cshtml
  - Add footer link
  - **Dependency:** Privacy page created

- [ ] **Create robots.txt** (10 min)
  - Create wwwroot/robots.txt
  - Disallow /Admin and /Api
  - **Dependency:** None

- [ ] **Add sitemap reference** (5 min)
  - Add sitemap URL to robots.txt
  - **Dependency:** robots.txt created

- [ ] **Check latest AWS SDK version** (10 min)
  - Check NuGet for updates
  - Review changelog
  - **Dependency:** None

- [ ] **Update AWS SDK package** (10 min)
  - Update package reference
  - Restore packages
  - **Dependency:** Version checked

- [ ] **Update AWS SDK documentation** (10 min)
  - Note version in docs
  - Document any changes
  - **Dependency:** Package updated

- [ ] **Update DATABASE_SETUP.md** (10 min)
  - Remove password examples
  - Add env var guidance
  - **Dependency:** None

- [ ] **Update schema.sql comments** (5 min)
  - Remove password references
  - Add security notes
  - **Dependency:** None

- [ ] **Update README env var section** (10 min)
  - Add environment variable guide
  - Document all required vars
  - **Dependency:** None

---

## 🤖👤 Section 2: Claude Starts, Human Finishes
**Total: ~30 hours | Claude: ~20h, Human: ~10h**

These tasks can be started by Claude (bulk code work), but require human review, testing, or decision-making to complete.

### Sprint 1: Security & Reliability (12h 25m total: Claude 8h 50m, Human 3h 35m)

- [⏸️] **Install Hangfire packages** 🤖 (10 min) → 👤 Verify (5 min)
  - 🤖 Add Hangfire.AspNetCore NuGet
  - 🤖 Add Hangfire.SqlServer NuGet
  - 👤 Review package versions
  - 👤 Approve package additions
  - **Dependency:** None

- [⏸️] **Configure Hangfire in Program.cs** 🤖 (30 min) → 👤 Review (10 min)
  - 🤖 Add Hangfire services
  - 🤖 Configure SQL Server storage
  - 🤖 Add Hangfire dashboard
  - 👤 Review configuration
  - 👤 Verify connection string
  - **Dependency:** Packages installed

- [⏸️] **Create IBackgroundJobService** 🤖 (20 min)
  - 🤖 Define service interface
  - 🤖 Add email queue methods
  - 🤖 Document interface
  - **Dependency:** Hangfire configured

- [⏸️] **Implement BackgroundJobService** 🤖 (45 min) → 👤 Review (15 min)
  - 🤖 Implement interface
  - 🤖 Add email queueing logic
  - 🤖 Add error handling
  - 👤 Review error handling
  - **Dependency:** Interface created

- [⏸️] **Update CompleteUpload to queue emails** 🤖 (30 min) → 👤 Test (15 min)
  - 🤖 Inject IBackgroundJobService
  - 🤖 Replace direct email calls
  - 🤖 Queue emails instead
  - 👤 Test email queueing
  - **Dependency:** Service implemented

- [⏸️] **Configure retry policy** 🤖 (20 min) → 👤 Review (5 min)
  - 🤖 Set 3 retry attempts
  - 🤖 Configure exponential backoff
  - 🤖 Add retry logging
  - 👤 Verify retry settings
  - **Dependency:** Email queueing working

- [⏸️] **Add Hangfire dashboard link** 🤖 (15 min) → 👤 Test (5 min)
  - 🤖 Add link to admin menu
  - 🤖 Configure dashboard route
  - 👤 Test dashboard access
  - **Dependency:** Hangfire configured

- [ ] **Update cookie config for HTTPS** 🤖 (20 min) → 👤 Review (10 min)
  - 🤖 Add production cookie settings
  - 🤖 Set Secure flag for HTTPS
  - 🤖 Update cookie options
  - 👤 Review configuration
  - **Dependency:** None

- [ ] **Add HSTS enforcement middleware** 🤖 (15 min) → 👤 Review (5 min)
  - 🤖 Add HSTS middleware
  - 🤖 Configure HSTS options
  - 👤 Review HSTS settings
  - **Dependency:** Cookie config done

- [ ] **Update cookie documentation** 🤖 (15 min)
  - 🤖 Document HTTPS requirements
  - 🤖 Document HSTS configuration
  - 👤 Review documentation
  - **Dependency:** Feature complete

- [ ] **Research CSP headers for Razor** 🤖 (30 min)
  - 🤖 Research best practices
  - 🤖 Review Razor CSP requirements
  - 🤖 Document findings
  - **Dependency:** None

- [ ] **Add CSP middleware** 🤖 (30 min) → 👤 Review (10 min)
  - 🤖 Create CSP middleware
  - 🤖 Add to pipeline
  - 👤 Review middleware
  - **Dependency:** Research complete

- [ ] **Configure CSP policy** 🤖 (45 min) → 👤 Adjust (30 min)
  - 🤖 Configure script-src
  - 🤖 Configure style-src
  - 🤖 Configure default-src
  - 👤 Test application
  - 👤 Adjust policy for violations
  - **Dependency:** Middleware added

- [ ] **Document CSP configuration** 🤖 (15 min)
  - 🤖 Document policy settings
  - 🤖 Document why each directive
  - **Dependency:** Policy finalized

- [ ] **Create ConfigurationValidator** 🤖 (30 min)
  - 🤖 Create validator class
  - 🤖 Add to Services folder
  - **Dependency:** None

- [ ] **Add validation for all settings** 🤖 (45 min) → 👤 Review (10 min)
  - 🤖 Validate database connection
  - 🤖 Validate AWS settings
  - 🤖 Validate email settings
  - 🤖 Validate all required config
  - 👤 Review validation logic
  - **Dependency:** Validator created

- [ ] **Add clear error messages** 🤖 (20 min) → 👤 Review (5 min)
  - 🤖 Create descriptive messages
  - 🤖 Include fix suggestions
  - 👤 Review message clarity
  - **Dependency:** Validation added

- [ ] **Update config documentation** 🤖 (15 min)
  - 🤖 Document all required settings
  - 🤖 Document validation behavior
  - **Dependency:** Feature complete

- [ ] **Add server-side notes validation** 🤖 (20 min) → 👤 Test (10 min)
  - 🤖 Add MaxLength attribute (2000)
  - 🤖 Add validation logic
  - 👤 Test validation
  - **Dependency:** None

- [ ] **Update database schema for notes** 🤖 (10 min) → 👤 Review (5 min)
  - 🤖 Check current schema
  - 🤖 Create migration if needed
  - 👤 Review migration
  - **Dependency:** Validation added

- [ ] **Configure DB retry on failure** 🤖 (30 min) → 👤 Review (10 min)
  - 🤖 Add EnableRetryOnFailure to DbContext
  - 🤖 Configure max retry count
  - 🤖 Configure retry delay
  - 👤 Review configuration
  - **Dependency:** None

- [ ] **Add retry logging** 🤖 (20 min)
  - 🤖 Log retry attempts
  - 🤖 Log final failure
  - **Dependency:** Retry configured

- [ ] **Set command timeouts** 🤖 (15 min) → 👤 Review (5 min)
  - 🤖 Set appropriate timeouts
  - 🤖 Configure by operation type
  - 👤 Review timeout values
  - **Dependency:** Retry configured

- [ ] **Update DB resilience docs** 🤖 (15 min)
  - 🤖 Document retry behavior
  - 🤖 Document timeout settings
  - **Dependency:** Feature complete

### Sprint 3: .NET 10 Testing (1h 25m total: Claude 0h, Human 1h 25m)

- [⏸️] **Review .NET 10 build output** 👤 (15 min)
  - 👤 Check for warnings
  - 👤 Review deprecation notices
  - 👤 Note any issues
  - **Dependency:** Builds complete

- [⏸️] **Review .NET 10 test results** 👤 (10 min)
  - 👤 Verify all tests pass
  - 👤 Check test execution time
  - 👤 Compare with .NET 9 baseline
  - **Dependency:** Tests complete

- [⏸️] **Review .NET 10 PR diff** 👤 (30 min)
  - 👤 Review all file changes
  - 👤 Verify version updates
  - 👤 Check for unexpected changes
  - **Dependency:** PR created

- [⏸️] **Approve .NET 10 PR** 👤 (10 min)
  - 👤 Approve pull request
  - 👤 Add approval comments
  - **Dependency:** PR reviewed

- [⏸️] **Merge .NET 10 to stage** 👤 (10 min)
  - 👤 Merge PR
  - 👤 Verify merge successful
  - **Dependency:** PR approved

- [⏸️] **Monitor .NET 10 workflow** 👤 (20 min)
  - 👤 Watch GitHub Actions
  - 👤 Verify build uses .NET 10
  - 👤 Check for errors
  - **Dependency:** Merged to stage

### Sprint 4: Feature Testing (5h 5m total: Claude 0h, Human 5h 5m)

- [ ] **Test multi-file upload** 👤 (3h)
  - 👤 Test 2-5 files upload
  - 👤 Test 10+ files upload
  - 👤 Test different file sizes
  - 👤 Test error scenarios
  - 👤 Test batch display
  - 👤 Test bulk download
  - 👤 Verify email notifications
  - **Dependency:** Multi-file feature complete

- [ ] **Test admin audit logging** 👤 (30 min)
  - 👤 Perform admin actions
  - 👤 Verify audit log entries
  - 👤 Test log viewer
  - 👤 Test filtering
  - **Dependency:** Audit logging complete

- [ ] **Test file content validation** 👤 (1h)
  - 👤 Create fake files (wrong extensions)
  - 👤 Test .exe renamed to .pdf
  - 👤 Test .js renamed to .txt
  - 👤 Verify rejection messages
  - 👤 Test valid files still work
  - **Dependency:** Validation implemented

- [ ] **Test admin session renewal** 👤 (30 min)
  - 👤 Login to admin
  - 👤 Keep session active >120 min
  - 👤 Verify auto-renewal
  - 👤 Test "Remember Me"
  - **Dependency:** Session renewal complete

- [ ] **Test health endpoint** 👤 (15 min)
  - 👤 Call /health endpoint
  - 👤 Verify JSON response
  - 👤 Check DB status
  - 👤 Check S3 status
  - **Dependency:** Health endpoint complete

### Sprint 5: Content & Review (3h 5m total: Claude 0h, Human 3h 5m)

- [ ] **Write privacy policy content** 👤 (30 min)
  - 👤 Draft privacy policy
  - 👤 Include data collection
  - 👤 Include data usage
  - 👤 Include retention policy
  - **Dependency:** Privacy page structure created

- [ ] **Legal review of privacy policy** 👤 (30 min)
  - 👤 Review for compliance
  - 👤 Get legal approval
  - 👤 Make any required changes
  - **Dependency:** Privacy policy written

- [ ] **Test character counter** 👤 (10 min)
  - 👤 Type in notes field
  - 👤 Verify counter updates
  - 👤 Test 90% warning
  - 👤 Test 100% limit
  - **Dependency:** Counter implemented

- [ ] **Test error pages** 👤 (15 min)
  - 👤 Trigger 404 error
  - 👤 Trigger 500 error
  - 👤 Verify branding displays
  - 👤 Test contact info visible
  - **Dependency:** Error pages created

- [ ] **Test robots.txt** 👤 (5 min)
  - 👤 Access /robots.txt
  - 👤 Verify content correct
  - 👤 Verify /Admin disallowed
  - **Dependency:** robots.txt created

- [ ] **Choose metrics platform** 👤 (30 min)
  - 👤 Evaluate options (AppInsights, Datadog, etc)
  - 👤 Consider cost
  - 👤 Make decision
  - 👤 Sign up if needed
  - **Dependency:** None

- [ ] **Create metrics dashboard** 👤 (1h)
  - 👤 Configure dashboard
  - 👤 Add upload metrics
  - 👤 Add performance charts
  - 👤 Configure views
  - **Dependency:** Telemetry configured

- [ ] **Set up metrics alerts** 👤 (30 min)
  - 👤 Configure alert rules
  - 👤 Set thresholds (upload failure >10%)
  - 👤 Configure notifications
  - 👤 Test alerts
  - **Dependency:** Dashboard created

- [ ] **Test AWS SDK update** 👤 (20 min)
  - 👤 Test file upload to S3
  - 👤 Test file download from S3
  - 👤 Test presigned URLs
  - 👤 Verify no errors
  - **Dependency:** AWS SDK updated

---

## 👤🤖 Section 3: Human Starts, Claude Finishes
**Total: ~8 hours | Human: ~5h, Claude: ~3h**

These tasks require human setup or decision-making first, then Claude can complete the implementation.

### Sprint 1: Credential Management (2h 10m total: Human 1h 15m, Claude 55m)

- [⏸️] **Rotate database password** 👤 (15 min) → 🤖 Update (10 min)
  - 👤 Generate new password
  - 👤 Update password in SQL Server
  - 👤 Test new password works
  - 🤖 Update appsettings.json
  - 🤖 Update environment variable docs
  - **Dependency:** None

- [⏸️] **Rotate AWS credentials** 👤 (15 min) → 🤖 Update (10 min)
  - 👤 Generate new AWS access key
  - 👤 Deactivate old access key
  - 👤 Test new credentials
  - 🤖 Update appsettings.json
  - 🤖 Update environment variable docs
  - **Dependency:** None

- [⏸️] **Rotate SMTP password** 👤 (15 min) → 🤖 Update (10 min)
  - 👤 Reset SMTP password in SocketLabs
  - 👤 Test new credentials
  - 🤖 Update appsettings.json
  - 🤖 Update environment variable docs
  - **Dependency:** None

- [⏸️] **Verify BFG changes before force push** 👤 (30 min)
  - 👤 Review git history
  - 👤 Verify secrets removed
  - 👤 Check no data loss
  - 👤 Approve force push
  - **Dependency:** BFG complete, credentials rotated

### Sprint 2: Database Changes (2h 15m total: Human 50m, Claude 1h 25m)

- [ ] **Apply composite index migration to dev** 👤 (10 min) → 🤖 Verify (5 min)
  - 👤 Run migration on dev database
  - 👤 Verify migration successful
  - 🤖 Test OTP lookup queries
  - 🤖 Verify performance improvement
  - **Dependency:** Migration created

- [ ] **Apply composite index migration to prod** 👤 (10 min) → 🤖 Monitor (5 min)
  - 👤 Schedule maintenance window
  - 👤 Run migration on production
  - 👤 Verify migration successful
  - 🤖 Monitor database logs
  - 🤖 Verify query performance
  - **Dependency:** Dev migration successful

- [ ] **Apply UploadBatch migration to dev** 👤 (10 min) → 🤖 Verify (10 min)
  - 👤 Run migration
  - 👤 Verify tables created
  - 🤖 Test batch creation
  - 🤖 Verify foreign keys
  - **Dependency:** Migration created

- [ ] **Apply UploadBatch migration to prod** 👤 (10 min) → 🤖 Monitor (10 min)
  - 👤 Run migration on production
  - 👤 Verify successful
  - 🤖 Monitor for issues
  - 🤖 Verify application works
  - **Dependency:** Dev migration successful

- [ ] **Apply AdminAuditLog migration to dev** 👤 (10 min) → 🤖 Verify (5 min)
  - 👤 Run migration
  - 👤 Verify table created
  - 🤖 Test audit logging
  - **Dependency:** Migration created

- [ ] **Apply AdminAuditLog migration to prod** 👤 (10 min) → 🤖 Monitor (5 min)
  - 👤 Run migration
  - 🤖 Monitor for issues
  - 🤖 Verify audit logging works
  - **Dependency:** Dev migration successful

### Sprint 2: Code Review (1h 15m total: Human 1h 15m, Claude 0h)

- [ ] **Review PII redaction in logs** 👤 (30 min)
  - 👤 Review log output
  - 👤 Check for any remaining PII
  - 👤 Verify masking works correctly
  - 👤 Approve changes
  - **Dependency:** Logs updated

- [ ] **Verify token cleanup performance** 👤 (20 min)
  - 👤 Check cleanup execution time
  - 👤 Review delete count logs
  - 👤 Compare with previous performance
  - **Dependency:** Optimization implemented

- [ ] **Test upload processing consolidation** 👤 (30 min)
  - 👤 Test presigned URL generation
  - 👤 Test upload completion
  - 👤 Verify both flows work
  - 👤 Check error handling
  - **Dependency:** Service implemented, endpoints updated

### Sprint 5: Telemetry Setup (1h 45m total: Human 1h 30m, Claude 15m)

- [ ] **Install telemetry packages** 👤 Approve (5 min) → 🤖 Install (15 min)
  - 🤖 Add Application Insights / Datadog SDK
  - 🤖 Restore packages
  - 👤 Approve package addition
  - **Dependency:** Platform chosen

- [ ] **Configure telemetry** 👤 (30 min) → 🤖 Implement (30 min)
  - 👤 Get instrumentation key
  - 👤 Add to configuration
  - 🤖 Configure in Program.cs
  - 🤖 Add telemetry initialization
  - **Dependency:** Packages installed

- [ ] **Add custom events** 👤 Review (15 min) → 🤖 Implement (1h)
  - 🤖 Track upload success
  - 🤖 Track upload failure
  - 🤖 Track upload duration
  - 🤖 Track file size distribution
  - 👤 Review tracked events
  - **Dependency:** Telemetry configured

---

## 👤 Section 4: Human Required Throughout
**Total: ~23 hours | Human only**

These tasks require human involvement throughout and cannot be automated.

### Sprint 0: Production Deployment (3.5-4.5 hours)

- [ ] **Create IIS website** 👤 (20 min)
  - 👤 Open IIS Manager
  - 👤 Create new website: WTE_File_Uploader
  - 👤 Set physical path: D:\Websites\WTE_File_Uploader
  - 👤 Configure bindings
  - **Dependency:** None
  - **Priority:** IMMEDIATE - Required for deployment

- [ ] **Create IIS application pool** 👤 (15 min)
  - 👤 Create pool: WTE_File_Uploader
  - 👤 Assign to website
  - **Dependency:** Website created
  - **Priority:** IMMEDIATE

- [ ] **Configure application pool** 👤 (10 min)
  - 👤 Set .NET CLR: No Managed Code
  - 👤 Set Pipeline: Integrated
  - 👤 Set Start Mode: AlwaysRunning
  - **Dependency:** Pool created
  - **Priority:** IMMEDIATE

- [ ] **Set app pool permissions** 👤 (15 min)
  - 👤 Grant pool identity permissions
  - 👤 Set folder permissions
  - 👤 Test permissions
  - **Dependency:** Pool configured
  - **Priority:** IMMEDIATE

- [ ] **Configure SSL certificate** 👤 (30 min)
  - 👤 Install/verify certificate
  - 👤 Bind to website
  - 👤 Configure HTTPS binding
  - 👤 Test HTTPS access
  - **Dependency:** Website created
  - **Priority:** IMMEDIATE

- [ ] **Place production appsettings** 👤 (15 min)
  - 👤 Create appsettings.Production.json
  - 👤 Add all production secrets
  - 👤 Place in D:\Websites\WTE_File_Uploader
  - 👤 Set file permissions
  - **Dependency:** IIS setup complete
  - **Priority:** IMMEDIATE

- [ ] **Add NOTIFICATION_EMAIL_USERNAME secret** 👤 (5 min)
  - 👤 Go to GitHub Settings → Secrets
  - 👤 Add secret with SocketLabs Server ID
  - **Dependency:** None
  - **Priority:** IMMEDIATE

- [ ] **Add NOTIFICATION_EMAIL_PASSWORD secret** 👤 (5 min)
  - 👤 Add secret with SMTP password
  - **Dependency:** None
  - **Priority:** IMMEDIATE

- [ ] **Add NOTIFICATION_EMAIL_FROM secret** 👤 (5 min)
  - 👤 Add secret with sender email
  - **Dependency:** None
  - **Priority:** IMMEDIATE

- [ ] **Add NOTIFICATION_EMAIL_RECIPIENTS secret** 👤 (5 min)
  - 👤 Add secret with recipient emails
  - **Dependency:** None
  - **Priority:** IMMEDIATE

- [ ] **Test workflow manually** 👤 (30 min)
  - 👤 Go to Actions → Deploy to IIS
  - 👤 Click Run workflow
  - 👤 Monitor execution
  - 👤 Verify all steps pass
  - **Dependency:** IIS setup, secrets added
  - **Priority:** IMMEDIATE

- [ ] **Verify IIS modules load** 👤 (15 min)
  - 👤 Check workflow logs
  - 👤 Verify WebAdministration loaded
  - 👤 Verify IISAdministration loaded
  - **Dependency:** Workflow run
  - **Priority:** IMMEDIATE

- [ ] **Verify directory auto-creation** 👤 (10 min)
  - 👤 Check workflow created directories
  - 👤 Verify permissions correct
  - **Dependency:** Workflow run
  - **Priority:** IMMEDIATE

- [ ] **Test backup creation** 👤 (15 min)
  - 👤 Verify backup folder created
  - 👤 Check backup contains files
  - 👤 Verify retention (keeps 5)
  - **Dependency:** Workflow run
  - **Priority:** IMMEDIATE

- [ ] **Test appsettings preservation** 👤 (10 min)
  - 👤 Verify production config not overwritten
  - 👤 Check secrets still present
  - **Dependency:** Workflow run
  - **Priority:** IMMEDIATE

- [ ] **Test smoke tests** 👤 (15 min)
  - 👤 Verify smoke tests ran
  - 👤 Check all tests passed
  - 👤 Review test output
  - **Dependency:** Deployment complete
  - **Priority:** IMMEDIATE

- [ ] **Test email notifications** 👤 (20 min)
  - 👤 Check deployment success email
  - 👤 Trigger failure scenario
  - 👤 Verify failure email
  - **Dependency:** Workflow run
  - **Priority:** IMMEDIATE

- [ ] **Notify users of deployment** 👤 (10 min)
  - 👤 Send deployment notification
  - 👤 Announce maintenance window if needed
  - **Dependency:** Ready to deploy
  - **Priority:** Before deployment

- [ ] **Merge to main and deploy** 👤 (30 min)
  - 👤 Create/review PR
  - 👤 Merge to main
  - 👤 Monitor deployment
  - **Dependency:** All testing complete
  - **Priority:** Final deployment step

- [ ] **Monitor deployment** 👤 (20 min)
  - 👤 Watch GitHub Actions
  - 👤 Watch for errors
  - 👤 Verify completion
  - **Dependency:** Deployment triggered
  - **Priority:** During deployment

- [ ] **Post-deployment verification** 👤 (30 min)
  - 👤 Test homepage
  - 👤 Test upload flow
  - 👤 Test admin login
  - 👤 Test email notifications
  - 👤 Check logs for errors
  - **Dependency:** Deployment complete
  - **Priority:** Immediately after deployment

- [ ] **Monitor for 24 hours** 👤 (ongoing)
  - 👤 Check application hourly
  - 👤 Review error logs
  - 👤 Monitor performance
  - 👤 Track user issues
  - **Dependency:** Deployment verified
  - **Priority:** Post-deployment

### Sprint 1: Testing (4h 25m)

- [⏸️] **Test email retry scenarios** 👤 (45 min)
  - 👤 Disconnect SMTP server
  - 👤 Trigger email send
  - 👤 Verify retry attempts
  - 👤 Verify eventual success
  - 👤 Test failure notification
  - **Dependency:** Hangfire implemented

- [ ] **Test dev environment cookies** 👤 (15 min)
  - 👤 Test HTTP in development
  - 👤 Verify cookies work
  - 👤 Check no HTTPS warnings
  - **Dependency:** Cookie config updated

- [ ] **Test production environment cookies** 👤 (15 min)
  - 👤 Test HTTPS in production
  - 👤 Verify Secure flag set
  - 👤 Verify HSTS headers
  - **Dependency:** Deployed to production

- [ ] **Test CSP violations** 👤 (30 min)
  - 👤 Open browser console
  - 👤 Navigate all pages
  - 👤 Check for CSP errors
  - 👤 Test inline scripts
  - 👤 Test external resources
  - **Dependency:** CSP configured

- [ ] **Test missing configuration** 👤 (20 min)
  - 👤 Remove required setting
  - 👤 Start application
  - 👤 Verify clear error message
  - 👤 Verify app doesn't start
  - **Dependency:** Validation implemented

- [ ] **Test notes validation** 👤 (15 min)
  - 👤 Enter <2000 chars (should work)
  - 👤 Enter >2000 chars (should fail)
  - 👤 Verify error message
  - 👤 Test character counter
  - **Dependency:** Validation implemented

- [ ] **Test database connection failure** 👤 (20 min)
  - 👤 Simulate DB disconnect
  - 👤 Verify retry attempts
  - 👤 Check retry logs
  - 👤 Verify eventual reconnection
  - **Dependency:** Resilience configured

### Sprint 3: .NET 10 Upgrade (10-11 hours) - January 2026

- [⏸️] **Verify .NET 10 available** 👤 (15 min)
  - 👤 Check .NET 10 GA date
  - 👤 Verify 2+ months passed
  - 👤 Check patch releases available
  - 👤 Approve upgrade start
  - **Dependency:** November 2025 + 2 months

- [⏸️] **Review .NET 10 release notes** 👤 (1h)
  - 👤 Read official release notes
  - 👤 Note new features
  - 👤 Note deprecated features
  - 👤 Document concerns
  - **Dependency:** .NET 10 available

- [⏸️] **Review .NET 10 breaking changes** 👤 (1h)
  - 👤 Read breaking changes list
  - 👤 Identify affected code
  - 👤 Plan fixes
  - **Dependency:** .NET 10 available

- [⏸️] **Review ASP.NET Core 10 changes** 👤 (30 min)
  - 👤 Read ASP.NET Core changes
  - 👤 Check middleware changes
  - 👤 Check Razor changes
  - **Dependency:** .NET 10 available

- [⏸️] **Check package compatibility** 👤 (30 min)
  - 👤 Check AWS SDK
  - 👤 Check Serilog
  - 👤 Check Entity Framework Core
  - 👤 Check test frameworks
  - **Dependency:** .NET 10 available

- [⏸️] **Document current packages** 👤 (15 min)
  - 👤 List all package versions
  - 👤 Save as baseline
  - **Dependency:** Ready to upgrade

- [⏸️] **Tag pre-upgrade state** 👤 (5 min)
  - 👤 Create git tag
  - 👤 Push tag to remote
  - **Dependency:** All changes committed

- [⏸️] **Install .NET 10 SDK on dev machine** 👤 (20 min)
  - 👤 Download .NET 10 SDK
  - 👤 Install SDK
  - 👤 Verify installation
  - 👤 Test with hello world
  - **Dependency:** .NET 10 available

- [⏸️] **Install .NET 10 SDK on GitHub runner** 👤 (20 min)
  - 👤 Remote to runner server
  - 👤 Download .NET 10 SDK
  - 👤 Install SDK
  - 👤 Verify installation
  - **Dependency:** .NET 10 available

- [⏸️] **Test .NET 10 with simple app** 👤 (15 min)
  - 👤 Create test project
  - 👤 Run test project
  - 👤 Verify works
  - **Dependency:** SDK installed

- [⏸️] **Run comprehensive local testing** 👤 (2-3h)
  - 👤 Run application locally
  - 👤 Test all upload workflows
  - 👤 Test all admin functions
  - 👤 Test email notifications
  - 👤 Check performance
  - 👤 Review logs for issues
  - **Dependency:** Build successful

- [⏸️] **Run staging regression tests** 👤 (2h)
  - 👤 Deploy to staging
  - 👤 Full regression test suite
  - 👤 Performance testing
  - 👤 Document issues
  - **Dependency:** Merged to stage

- [⏸️] **Install .NET 10 Hosting Bundle** 👤 (1h)
  - 👤 Download hosting bundle
  - 👤 Install on IIS server
  - 👤 Restart IIS
  - 👤 Verify installation
  - 👤 Test with sample app
  - **Dependency:** Ready for production

- [⏸️] **Get team approval for .NET 10** 👤 (async)
  - 👤 Present test results
  - 👤 Get stakeholder approval
  - **Dependency:** Testing complete

- [⏸️] **Schedule .NET 10 deployment** 👤 (15 min)
  - 👤 Pick deployment window
  - 👤 Notify team
  - 👤 Notify users
  - **Dependency:** Approval received

- [⏸️] **Notify users of .NET 10 upgrade** 👤 (10 min)
  - 👤 Send notification email
  - 👤 Announce maintenance window
  - **Dependency:** Deployment scheduled

- [⏸️] **Merge .NET 10 to main** 👤 (5 min)
  - 👤 Final review
  - 👤 Merge PR
  - **Dependency:** Approval and scheduling

- [⏸️] **Monitor .NET 10 deployment** 👤 (30 min)
  - 👤 Watch GitHub Actions
  - 👤 Watch for errors
  - 👤 Verify deployment completes
  - **Dependency:** Merged to main

- [⏸️] **Post-deployment verification** 👤 (1-2h)
  - 👤 Test all functionality
  - 👤 Check performance
  - 👤 Review logs
  - 👤 Verify .NET 10 runtime
  - **Dependency:** Deployment complete

- [⏸️] **Monitor .NET 10 for 24 hours** 👤 (1h active)
  - 👤 Check hourly for issues
  - 👤 Review error logs every 2-4 hours
  - 👤 Track performance
  - **Dependency:** Deployment verified

- [⏸️] **Monitor .NET 10 for 24-72 hours** 👤 (1h active)
  - 👤 Daily monitoring
  - 👤 Review aggregated logs
  - 👤 Check for patterns
  - **Dependency:** First 24 hours complete

---

## 📊 Summary Statistics

### By Automation Capability

| Category | Total Hours | Claude Hours | Human Hours |
|----------|-------------|--------------|-------------|
| 🤖 Claude Independently | ~15h | 15h | 0h |
| 🤖👤 Claude Starts | ~30h | 20h | 10h |
| 👤🤖 Human Starts | ~8h | 3h | 5h |
| 👤 Human Only | ~23h | 0h | 23h |
| **Total** | **~76h** | **38h** | **38h** |

### By Sprint

| Sprint | Total Hours | Claude Hours | Human Hours | Status |
|--------|-------------|--------------|-------------|--------|
| Sprint 0 | 4h | 0.5h | 3.5h | Ready |
| Sprint 1 | 17h | 9h | 8h | Ready |
| Sprint 2 | 13h | 10h | 3h | Ready |
| Sprint 3 | 17h | 5h | 12h | Wait (Jan 2026) |
| Sprint 4 | 18h | 13h | 5h | Pending |
| Sprint 5 | 7h | 3h | 4h | Pending |
| **Total** | **76h** | **40.5h** | **35.5h** | |

### Priority Tasks (Start First)

**Immediate (Sprint 0):**
1. 👤 Create IIS website and app pool (35 min)
2. 👤 Configure SSL certificate (30 min)
3. 👤 Add GitHub Secrets (20 min)
4. 👤 Test deployment workflow (30 min)
5. 👤 Deploy to production (30 min)

**Next (Sprint 1 - Week 1):**
1. 🤖 Add appsettings to .gitignore (10 min)
2. 👤🤖 Rotate all credentials (1h)
3. 🤖 Remove credentials from git history (45 min)
4. 🤖 Remove dangerous file extensions (20 min)

**Then (Sprint 1 - Week 2-3):**
1. 🤖 Install Hangfire (10 min)
2. 🤖 Configure email retry (3h)
3. 🤖 HTTPS-only cookies (50 min)
4. 🤖 Content Security Policy (2h)

---

## 📅 Execution Timeline

### Week 1 (Sprint 0): Production Deployment
- Day 1-2: IIS setup (Human 2h)
- Day 3: GitHub Secrets (Human 20m)
- Day 4: Testing (Human 2h)
- Day 5: Deploy & Monitor (Human 2h)

### Week 2-3 (Sprint 1): Security
- Week 2: Credentials & Email (Claude 5h, Human 4h)
- Week 3: Cookies & CSP (Claude 4h, Human 4h)

### Week 4-5 (Sprint 2): Quality
- Week 4: Consolidation (Claude 6h, Human 1h)
- Week 5: PII & Database (Claude 4h, Human 2h)

### Week 6-9 (Sprint 3): .NET 10 - January 2026
- Week 6: Preparation (Claude 1h, Human 4h)
- Week 7: Migration (Claude 3h, Human 3h)
- Week 8: Testing (Claude 1h, Human 3h)
- Week 9: Deploy (Claude 0h, Human 2h)

### Week 10-14 (Sprint 4): Features
- Week 10-11: Multi-file (Claude 8h, Human 3h)
- Week 12: Audit logging (Claude 3h, Human 0.5h)
- Week 13: File validation (Claude 2h, Human 1h)
- Week 14: Health check (Claude 2h, Human 0.5h)

### Week 15-16 (Sprint 5): Polish
- Week 15: UI/UX (Claude 2h, Human 1h)
- Week 16: Metrics & Final (Claude 1h, Human 3h)

---

## 🎯 Next Actions

### This Week - Sprint 0
1. 👤 **HUMAN:** Create IIS website and app pool
2. 👤 **HUMAN:** Configure SSL certificate
3. 👤 **HUMAN:** Add GitHub Secrets
4. 👤 **HUMAN:** Test deployment
5. 👤 **HUMAN:** Deploy to production

### Next Week - Sprint 1 Start
1. 🤖 **CLAUDE:** Add appsettings to .gitignore
2. 🤖 **CLAUDE:** Configure environment variables
3. 👤 **HUMAN:** Rotate all credentials
4. 🤖 **CLAUDE:** Clean git history
5. 🤖 **CLAUDE:** Remove dangerous file extensions

---

**Document Status:** ✅ Complete and Ready
**Last Updated:** 2025-11-12
**Organization:** By automation capability (Claude-first)
**Total Tasks:** ~100+ discrete tasks
**Total Effort:** ~76 hours over 16 weeks

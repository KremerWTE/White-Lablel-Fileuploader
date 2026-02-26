# How to Use the Roadmap TODO

**Document:** ROADMAP_TODO.md
**Purpose:** Guide for executing the WTE File Upload Portal development roadmap
**Last Updated:** 2025-11-12

---

## 📖 Quick Start

### What is ROADMAP_TODO.md?

ROADMAP_TODO.md is a comprehensive task list organized by **who can do the work** rather than traditional priority levels. This allows Claude Code to work independently on tasks while human developers handle tasks requiring manual intervention.

**Total Effort:** ~76 hours over 16 weeks
- 🤖 Claude: 38 hours (automated)
- 👤 Human: 38 hours (manual)

---

## 🎯 Document Organization

The roadmap is organized into **4 sections** based on automation capability:

### Section 1: 🤖 Claude Can Do Independently (~15 hours)
**What it means:** Claude can start AND complete these tasks without any human help.

**What's included:**
- Documentation updates
- Code refactoring
- Package installations
- Build automation
- Unit test creation
- Pure implementation tasks

**Example:**
```markdown
- [ ] **Create EmailUtility class** 🤖 (1h 10m)
  - 🤖 Create Utilities/EmailUtility.cs
  - 🤖 Implement MaskEmail static method
  - 🤖 Update all email masking usages
  - 🤖 Create unit tests
  - **Dependency:** None
```

### Section 2: 🤖👤 Claude Starts, Human Finishes (~30 hours)
**What it means:** Claude does the bulk implementation, but humans must review, test, or approve.

**What's included:**
- Feature implementation requiring testing
- Security features needing verification
- Configuration changes needing approval
- Code changes requiring human judgment

**Example:**
```markdown
- [ ] **Configure CSP policy** 🤖 (45 min) → 👤 (30 min)
  - 🤖 Configure script-src
  - 🤖 Configure style-src
  - 🤖 Configure default-src
  - 👤 Test application
  - 👤 Adjust policy for violations
  - **Dependency:** Middleware added
```

### Section 3: 👤🤖 Human Starts, Claude Finishes (~8 hours)
**What it means:** Humans must provide input/setup first, then Claude implements.

**What's included:**
- Credential rotation (human rotates, Claude updates code)
- Platform selection (human chooses, Claude integrates)
- Database migrations (human runs, Claude verifies)

**Example:**
```markdown
- [ ] **Rotate database password** 👤 (15 min) → 🤖 (10 min)
  - 👤 Generate new password
  - 👤 Update password in SQL Server
  - 👤 Test new password works
  - 🤖 Update appsettings.json
  - 🤖 Update environment variable docs
  - **Dependency:** None
```

### Section 4: 👤 Human Required Throughout (~23 hours)
**What it means:** Only humans can do these - no automation possible.

**What's included:**
- IIS server configuration
- SSL certificate setup
- Production deployment
- Comprehensive manual testing
- Monitoring and incident response

**Example:**
```markdown
- [ ] **Create IIS website** 👤 (20 min)
  - 👤 Open IIS Manager
  - 👤 Create new website: WTE_File_Uploader
  - 👤 Set physical path: D:\Websites\WTE_File_Uploader
  - 👤 Configure bindings
  - **Dependency:** None
  - **Priority:** IMMEDIATE - Required for deployment
```

---

## 🔍 Understanding Task Indicators

### Status Indicators

| Symbol | Meaning | What to do |
|--------|---------|------------|
| [ ] | Not started | Can begin anytime if dependencies met |
| [🔄] | In progress | Currently being worked on |
| [✅] | Complete | Done, verified, and working |
| [⏸️] | Blocked | Waiting on dependency - see note |
| [❌] | Cancelled/Deferred | Not doing this task |

### Owner Indicators

| Symbol | Owner | Can Start | Can Complete |
|--------|-------|-----------|--------------|
| 🤖 | Claude | Yes | Yes |
| 👤 | Human | Yes | Yes |
| 🤖 → 👤 | Claude then Human | Claude | Human |
| 👤 → 🤖 | Human then Claude | Human | Claude |

### Task Components

Each task includes:

```markdown
- [ ] **Task Name** 🤖 (time estimate) → 👤 (time estimate)
  - 🤖 What Claude does
  - 🤖 More Claude work
  - 👤 What Human does
  - 👤 More Human work
  - **Dependency:** What must be done first
  - **Priority:** Urgency level (if applicable)
```

---

## 👥 How to Use This Guide

### For Human Developers

#### Step 1: Check What Needs You Right Now

**Look at Section 4 first:**
- These tasks ONLY you can do
- Check for "IMMEDIATE" priority tags
- Start with Sprint 0 tasks (IIS setup)

**Current Sprint 0 Immediate Tasks:**
1. Create IIS website and app pool (35 min)
2. Configure SSL certificate (30 min)
3. Add GitHub Secrets (20 min)
4. Test deployment workflow (30 min)
5. Deploy to production (30 min)

#### Step 2: Monitor Claude's Progress

**Look at Section 2:**
- Claude will start these tasks
- You'll get notified when ready for testing
- Review Claude's implementation
- Test thoroughly
- Provide feedback

**Example workflow:**
```
1. Claude: "I've implemented Hangfire email retry"
2. You: Review code changes
3. You: Test email failure scenarios
4. You: Verify retry attempts work
5. You: Mark task as ✅ or request changes
```

#### Step 3: Provide Inputs When Needed

**Look at Section 3:**
- These need your setup first
- Do your part, then notify Claude
- Claude will complete implementation

**Example:**
```
1. You: Rotate database password in SQL Server
2. You: "Claude, I've rotated the DB password to: [new password]"
3. Claude: Updates appsettings.json
4. Claude: Updates documentation
5. Claude: "Configuration updated and committed"
```

#### Step 4: Weekly Planning

**Every Monday:**
1. Review current sprint tasks
2. Identify your tasks for the week
3. Check dependencies
4. Communicate timeline to Claude

**Example Monday checklist:**
```
Sprint 1, Week 2:
- [ ] Rotate DB password (15 min) - Do Tuesday
- [ ] Rotate AWS credentials (15 min) - Do Tuesday
- [ ] Rotate SMTP password (15 min) - Do Tuesday
- [ ] Test Hangfire email retry (45 min) - Do Thursday after Claude implements
- [ ] Test CSP violations (30 min) - Do Friday
```

### For Claude Code

#### Step 1: Work on Independent Tasks First

**Start with Section 1:**
- These are your independent tasks
- No human approval needed
- Complete end-to-end
- Commit when done

**Current available Section 1 tasks (can start now):**
```
Sprint 1:
- [ ] Update allowed file extensions (20 min)
- [ ] Add appsettings to .gitignore (10 min)
- [ ] Configure environment variables (30 min)
- [ ] Update deployment docs (20 min)

Sprint 2:
- [ ] Optimize token cleanup query (25 min)
- [ ] Create EmailUtility class (1h 10m)
- [ ] Create FileUtility class (1h 20m)
...and more
```

#### Step 2: Start Implementation for Human Testing

**Look at Section 2:**
- Start the implementation
- Complete all 🤖 steps
- Notify human when ready
- Wait for testing feedback
- Address any issues found

**Workflow:**
```
1. Find task in Section 2
2. Complete all 🤖 steps
3. Commit changes
4. Message human: "Task X ready for testing. Please test: [checklist]"
5. Wait for feedback
6. If changes needed, make adjustments
7. Mark ✅ when human approves
```

#### Step 3: Wait for Human Input

**Look at Section 3:**
- Don't start these yet
- Human must provide inputs
- When human provides data, complete task
- Notify human when done

**Workflow:**
```
1. See task blocked on human input
2. Notify human if needed: "Waiting on: [specific input]"
3. When human provides input, start 🤖 steps
4. Complete implementation
5. Commit changes
6. Notify human: "Task X complete, changes committed"
```

#### Step 4: Track Progress

**Update task status:**
- [ ] → [🔄] when starting
- [🔄] → [✅] when done (Section 1)
- [🔄] → "Ready for testing" (Section 2)
- ✅ only after human approves (Section 2)

**Keep human informed:**
- Daily summary of completed tasks
- Blockers or dependencies
- Estimated completion for in-progress work

---

## 📅 Sprint-by-Sprint Workflow

### Sprint 0 (Week 1): Production Deployment
**Focus:** Human-heavy (IIS setup and deployment)

**Human Tasks:**
- Days 1-2: IIS setup (2h)
- Day 3: GitHub Secrets (20m)
- Day 4: Testing (2h)
- Day 5: Deploy & Monitor (2h)

**Claude Tasks:**
- After deployment: Update docs (30m)

### Sprint 1 (Weeks 2-3): Security & Stability
**Focus:** Claude starts, Human tests

**Week 2 Workflow:**
```
Monday:
- 🤖 Claude: Add appsettings to .gitignore (10 min)
- 🤖 Claude: Configure environment variables (30 min)
- 🤖 Claude: Remove dangerous file extensions (20 min)

Tuesday:
- 👤 Human: Rotate all credentials (45 min)
- 🤖 Claude: Remove from git history (45 min, after credentials rotated)
- 🤖 Claude: Update deployment docs (20 min)

Wednesday-Thursday:
- 🤖 Claude: Install Hangfire (10 min)
- 🤖 Claude: Configure Hangfire (30 min)
- 🤖 Claude: Implement email retry (3h)

Friday:
- 👤 Human: Test email retry scenarios (45 min)
- 👤 Human: Review and approve
```

**Week 3 Workflow:**
```
Monday-Tuesday:
- 🤖 Claude: Cookie security (50 min)
- 🤖 Claude: CSP implementation (2h)
- 🤖 Claude: Config validation (1h 50m)

Wednesday:
- 👤 Human: Test cookies in dev/prod (30 min)
- 👤 Human: Test CSP violations (30 min)

Thursday-Friday:
- 🤖 Claude: Notes validation (1h)
- 🤖 Claude: DB resilience (1h 20m)
- 👤 Human: Test all Sprint 1 features (1h)
```

### Sprint 2 (Weeks 4-5): Code Quality
**Focus:** Claude-heavy (code improvements)

**Week 4:**
- 🤖 Claude: Code consolidation (8h)
- 👤 Human: Review changes (30 min)

**Week 5:**
- 🤖 Claude: PII redaction (2h 30m)
- 👤 Human: Review logs (30 min)
- 👤 Human: Apply DB migrations (40 min)

### Sprint 3 (Weeks 6-9): .NET 10 Upgrade
⏸️ **BLOCKED until January 2026** (Wait for .NET 10 GA + 2 months)

**Week 6 (Prep):**
- 👤 Human: Review .NET 10 docs (3h)
- 👤 Human: Install .NET 10 SDKs (40 min)

**Week 7 (Migration):**
- 🤖 Claude: Update project files & packages (1h 15m)
- 🤖 Claude: Review breaking changes (2h 20m)
- 🤖 Claude: Build & test (1h)

**Week 8 (Testing):**
- 👤 Human: Local testing (2-3h)
- 👤 Human: Staging testing (2h)

**Week 9 (Deploy):**
- 👤 Human: Install .NET 10 on IIS (1h)
- 👤 Human: Deploy & monitor (3-4h)

### Sprint 4 (Weeks 10-14): Advanced Features
**Focus:** Claude implements, Human tests

- 🤖 Claude: Multi-file upload (10h)
- 👤 Human: Test multi-file (3h)
- 🤖 Claude: Other features (8h)
- 👤 Human: Test features (2h)

### Sprint 5 (Weeks 15-16): Polish
**Focus:** Mixed work

- 🤖 Claude: UI improvements (3h)
- 👤 Human: Content creation (1h)
- 👤 Human: Metrics setup (2h)

---

## 📊 Progress Tracking

### How to Track Progress

#### Update Task Status
```markdown
# Before starting
- [ ] Task name

# When starting
- [🔄] Task name

# When complete (Section 1)
- [✅] Task name

# When blocked
- [⏸️] Task name - waiting on: [specific dependency]

# When cancelled
- [❌] Task name - reason: [why cancelled]
```

#### Weekly Summary
Create a summary each Friday:

```markdown
## Week of [Date]

### Completed ✅
- Task 1 (🤖 Claude, 2h)
- Task 2 (👤 Human, 1h)
- Task 3 (🤖👤 Both, 3h)

### In Progress 🔄
- Task 4 (🤖 Claude, 50% complete)
- Task 5 (⏸️ Blocked on credentials)

### Next Week
- Task 6 (👤 Human priority)
- Task 7 (🤖 Claude can start)

### Blockers
- Waiting on .NET 10 GA (Sprint 3)
- Need credentials rotated (Sprint 1)
```

### Progress Metrics

**By Sprint:**
```
Sprint 0: [=========>    ] 70% (4h total, 2.8h complete)
Sprint 1: [===>          ] 20% (17h total, 3.4h complete)
Sprint 2: [              ] 0% (13h total, 0h complete)
Sprint 3: [⏸️ Blocked    ] Waiting for .NET 10 (Jan 2026)
Sprint 4: [              ] 0% (18h total, 0h complete)
Sprint 5: [              ] 0% (7h total, 0h complete)
```

**By Owner:**
```
🤖 Claude: [====>         ] 25% (9.5h / 38h complete)
👤 Human:  [=====>        ] 30% (10.5h / 38h complete)
Total:     [=====>        ] 26% (20h / 76h complete)
```

---

## 🚨 Common Scenarios

### Scenario 1: Claude Finishes a Section 1 Task

**What Claude does:**
1. Complete all steps
2. Test if applicable
3. Commit changes with clear message
4. Update task status to ✅
5. Move to next available task
6. Notify human in daily summary

**Example:**
```
Completed:
- ✅ Created EmailUtility class (1h 10m)
  - Created Utilities/EmailUtility.cs
  - Implemented MaskEmail method
  - Updated 8 usages across codebase
  - Created 5 unit tests (all passing)
  - Committed: "Add EmailUtility for consistent email masking"

Next:
- Starting: Create FileUtility class (1h 20m)
```

### Scenario 2: Claude Needs Human Testing

**What Claude does:**
1. Complete all 🤖 steps
2. Commit changes
3. Create clear testing checklist
4. Notify human with specific test steps
5. Wait for feedback

**Example:**
```
✅ Hangfire email retry implementation complete
📋 Ready for testing

Testing Checklist:
1. Disconnect SMTP server
2. Trigger email send from upload completion
3. Verify email queued in Hangfire dashboard
4. Verify retry attempts (should see 3 attempts)
5. Reconnect SMTP server
6. Verify email eventually sends
7. Check Hangfire logs for retry entries

Files changed:
- Program.cs (Hangfire configuration)
- Services/BackgroundJobService.cs (new file)
- CompleteUpload.cshtml.cs (queue emails)

Please test and provide feedback. I'll address any issues found.
```

**What Human does:**
1. Review code changes
2. Follow testing checklist
3. Document any issues
4. Provide feedback
5. Mark ✅ if approved, or request changes

### Scenario 3: Human Provides Input for Section 3 Task

**What Human does:**
1. Complete the setup/input task
2. Provide clear information to Claude
3. Confirm ready for Claude to proceed

**Example:**
```
✅ Database password rotated

New credentials:
- Server: sql.wte.net
- Database: WTEFileMgr
- Username: FileUploadApp
- Password: [provided separately via secure channel]

Status: Tested and working

@Claude: Please update configuration files and documentation
```

**What Claude does:**
1. Acknowledge receipt
2. Complete 🤖 steps
3. Update configuration
4. Update documentation
5. Commit changes
6. Confirm completion

**Example response:**
```
✅ Database configuration updated

Changes:
- Updated appsettings.json (connection string)
- Updated environment variable docs
- Updated DATABASE_SETUP.md
- Committed: "Update database configuration"

Configuration verified in:
- appsettings.Development.json
- appsettings.Production.json (template)
- .github/workflows/SETUP_GUIDE.md

Ready for testing.
```

### Scenario 4: Task is Blocked

**What to do:**
1. Update status to [⏸️]
2. Document the blocker
3. Identify what's needed
4. Notify appropriate person
5. Move to other available tasks

**Example:**
```markdown
- [⏸️] **Remove credentials from git history** 🤖 (45 min)
  - **Blocker:** Waiting for human to rotate all credentials first
  - **Required:** Database password, AWS keys, SMTP password must be rotated
  - **Next:** Human will notify when credentials are rotated
  - **Meanwhile:** Working on other Section 1 tasks
```

### Scenario 5: Sprint 3 (.NET 10) Questions

**Current Status:** ⏸️ Blocked until January 2026

**What to do:**
- Don't start any Sprint 3 tasks
- Wait for .NET 10 GA (November 2025)
- Wait additional 2 months for stability
- Human will verify prerequisites
- Human will give approval to start

**Prerequisites before starting:**
- [ ] .NET 10 officially released (GA)
- [ ] At least 2 months after GA
- [ ] At least one patch release (10.0.1+)
- [ ] Major NuGet packages support .NET 10
- [ ] No critical known issues

**When ready (January 2026):**
1. Human reviews release notes
2. Human installs .NET 10 SDKs
3. Human approves upgrade start
4. Claude begins migration tasks
5. Both work through Sprint 3 checklist

---

## ✅ Best Practices

### For Efficient Collaboration

**Do:**
- ✅ Update task status promptly
- ✅ Communicate blockers immediately
- ✅ Provide clear, specific feedback
- ✅ Document decisions and changes
- ✅ Test thoroughly before marking ✅
- ✅ Keep commit messages clear
- ✅ Reference task numbers in commits

**Don't:**
- ❌ Start tasks with unmet dependencies
- ❌ Mark tasks ✅ without verification
- ❌ Skip documentation updates
- ❌ Work on blocked Sprint 3 tasks
- ❌ Assume - communicate instead
- ❌ Rush human-required testing
- ❌ Skip commit messages

### For Clear Communication

**Claude should communicate:**
- Daily: Summary of completed tasks
- When: Ready for human testing
- When: Blocked on dependencies
- When: Questions about requirements
- Weekly: Progress summary

**Human should communicate:**
- When: Credentials rotated (Section 3)
- When: Testing complete (Section 2)
- When: Approvals granted
- When: Issues found
- Weekly: Upcoming availability

### For Quality Assurance

**Every task should have:**
1. Clear completion criteria
2. Testing performed (if applicable)
3. Documentation updated (if applicable)
4. Commit message referencing task
5. Status updated to ✅

**Before marking ✅:**
- Code compiles without errors
- Tests pass (if applicable)
- Documentation updated
- Changes committed
- Tested in appropriate environment

---

## 📞 Getting Help

### Questions About the Roadmap

**"Which tasks can I start now?"**
- 🤖 Claude: Check Section 1 for your current sprint
- 👤 Human: Check Section 4 for immediate priorities

**"What's blocking this task?"**
- Look for "⏸️" status
- Check "Dependency:" field
- Check "Blocker:" notes

**"How do I know when human testing is needed?"**
- Tasks marked 🤖 → 👤 need human testing
- Claude will notify when ready
- Testing checklist provided

**"When can we start Sprint 3 (.NET 10)?"**
- Not before January 2026
- Requires .NET 10 GA + 2 months
- Human must approve start

### Reference Documents

- **ROADMAP_TODO.md** - The complete task list
- **PROJECT_STATUS_AND_ROADMAP.md** - Full project analysis and planning
- **NET10_UPGRADE_TEST_PLAN.md** - Detailed .NET 10 upgrade guide
- **TODO.md** - Original priority-based TODO

---

## 🎯 Quick Reference

### Task Symbols
| Symbol | Meaning |
|--------|---------|
| 🤖 | Claude |
| 👤 | Human |
| [ ] | Not started |
| [🔄] | In progress |
| [✅] | Complete |
| [⏸️] | Blocked |
| [❌] | Cancelled |

### Section Guide
| Section | Who Starts | Who Finishes | Human Involvement |
|---------|-----------|--------------|-------------------|
| 1 | Claude | Claude | None |
| 2 | Claude | Human | Testing/Review |
| 3 | Human | Claude | Setup/Input |
| 4 | Human | Human | Complete |

### Current Priorities
1. **Sprint 0:** Human IIS setup (3.5h)
2. **Sprint 1:** Claude security fixes (9h) + Human testing (8h)
3. **Sprint 2:** Claude code quality (10h) + Human DB work (3h)
4. **Sprint 3:** ⏸️ Wait until January 2026

---

**Document Version:** 1.0
**Last Updated:** 2025-11-12
**Maintained By:** WTE Development Team
**Status:** Ready for Use

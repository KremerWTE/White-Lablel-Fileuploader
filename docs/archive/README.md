# Archived Documents

**Purpose:** This folder contains historical documents that have been superseded by current documentation or are no longer actively maintained.

**Current Documents:** See root folder for active documentation:
- `START_HERE.md` - Navigation guide
- `PROJECT_PLAN.md` - Consolidated project plan with sprints
- `TODO.md` - Simple checklist of all tasks
- See `.github/workflows/` for deployment documentation

---

## 📁 Files in Archive

### Original Design Documents (2025-01-04)
- **ORIGINAL_DESIGN-2025-01-04.md** - Original design specification
  - Database schema design
  - API endpoint specifications
  - UI/UX requirements
  - Security considerations
  - **Status:** Reference only (design implemented)

- **ORIGINAL_IMPLEMENTATION-2025-01-04.md** - Original implementation guide
  - Step-by-step implementation instructions
  - Code examples
  - Testing procedures
  - **Status:** Reference only (implementation completed)

### Previous Planning Documents (2025-11-11)
- **TODO-2025-11-11.md** - Previous TODO list (31 items)
  - Detailed item descriptions
  - Effort estimates
  - Sprint suggestions
  - Session completion notes
  - **Replaced by:** `TODO.md` (root)

- **IMPLEMENTATION_PLAN-2025-11-11.md** - Previous implementation plan
  - 4 sprint breakdown
  - Detailed task lists
  - Dependencies and risks
  - Success metrics
  - **Replaced by:** `PROJECT_PLAN.md` (root)

### Feature-Specific Test Plans
- **TEST_PLAN-DirectS3Upload.md** - Testing plan for direct-to-S3 upload feature
  - Pre-testing checklist (CORS configuration)
  - 10 test scenarios
  - Troubleshooting guide
  - Browser compatibility tests
  - **Status:** Feature completed and tested (Sessions 1-2)

### Session Memory Files (2025-11-07 to 2025-11-11)
- **SESSION_MEMORY.md** - Session 1 development context (2025-11-07)
- **SESSION_MEMORY_2025-11-10.md** - Session 2 context
- **SESSION_MEMORY_2025-11-11.md** - Session 4 context
- **SESSION_FILES_INDEX.md** - Index of session files
- **SESSION_SAVE_SUMMARY.md** - Session save summary
- **SESSION_NOTES_START_HERE.md** - Old session notes navigation (superseded)
- **SESSION_SUMMARY_2025-11-11_FINAL.md** - Final session summary
- **Status:** Historical context for completed work

### Outdated Structure & Deployment Docs
- **STRUCTURE.md** - Old repository structure guide
  - **Status:** Superseded by `START_HERE.md` (root)

- **DEPLOYMENT.md** - Basic deployment guide
  - **Status:** Superseded by `.github/workflows/SETUP_GUIDE.md`

- **load-session-memory.ps1** - Session memory loading utility
  - **Status:** Session-specific tool

### Historical Test Results & Guides
- **CONFIGURATION_TEST_RESULTS.md** - Configuration test results (point-in-time)
- **TESTING_SUMMARY.md** - Test summary (pre-unit-tests)
- **PROJECT_DESCRIPTION.md** - Old project overview (superseded by README.md)
- **QUICK_START_TESTING.md** - Old testing quick start
- **Status:** Point-in-time snapshots, no longer maintained

---

## 🎯 Why These Were Archived

### 1. Consolidation
The new `PROJECT_PLAN.md` and `TODO.md` consolidate information from multiple sources into clearer, more actionable documents.

### 2. Reduced Duplication
Previous documents had overlapping content. The new structure eliminates redundancy.

### 3. Better Organization
- **PROJECT_PLAN.md:** High-level overview, sprint organization, deployment status
- **TODO.md:** Simple checklist for day-to-day reference
- **Archive:** Historical context and reference

### 4. Completed Work
Some documents (like TEST_PLAN) were specific to completed features and are kept for historical reference only.

---

## 📚 When to Reference Archive

**Use archived documents when you need:**
- Original design rationale and decisions
- Historical context for implementation choices
- Detailed test scenarios from completed features
- Previous sprint planning approaches
- Comparison of original vs. current state

**Do NOT use for:**
- Current sprint planning (use `PROJECT_PLAN.md`)
- Daily task tracking (use `TODO.md`)
- New feature development (use current docs)

---

## 🔄 Archive Maintenance

**Policy:**
- Keep all major planning documents for reference
- Add descriptive filenames with dates
- Update this README when adding new files
- Do not delete historical documents

**Naming Convention:**
- Original docs: `ORIGINAL_<TYPE>-YYYY-MM-DD.md`
- Superseded docs: `<TYPE>-YYYY-MM-DD.md`
- Feature-specific: `<FEATURE>-<TYPE>.md`

---

**Last Updated:** 2025-11-11
**Archived By:** Claude Code
**Current Status:** 6/31 items completed, 25 remaining

# Restrictive Tier Directives 🔒⚡

**Version:** v1.3
**Safety Level:** Maximum (Restrictive Tier)
**Optimization:** Token-Optimized (93% startup reduction) + Stricter Quick Mode
**Status:** Production Ready
**Based On:** Restrictive Tier v1.2 + user feedback
**New in v1.3:** CLAUDE.md entry point + stricter Quick Mode enforcement

---

## Overview

The **Restrictive v1.3 tier** is the latest evolution of the Restrictive tier, building on v1.2's success with two critical improvements based on production usage:

1. **CLAUDE.md entry point** - Solves the "where do I start?" problem
2. **Stricter Quick Mode** - Prevents agents from reading unnecessary files

This version provides the same strict protections and startup optimization as v1.2 while improving agent guidance and compliance.

**Key Innovation:** Three-mode startup protocol + CLAUDE.md entry point reduces startup context by 93% (from ~5,600 tokens to ~400 tokens in Quick Mode) and prevents unnecessary file reads.

**Perfect for:**
- 🏢 Production repositories requiring maximum safety
- ⚡ Teams wanting fast Claude Code startup
- 🔐 Projects with strict process compliance needs
- 📊 Token-conscious users (API usage optimization)
- 👥 Organizations with high safety standards + efficiency focus

**Benefits over Standard Restrictive Tier:**
- ✅ Same maximum safety protections
- ✅ 93% faster startup (Quick Mode)
- ✅ +4,900 tokens available for work per session
- ✅ Three-mode protocol (Quick/Balanced/Comprehensive)
- ✅ Optimized for 80% of typical sessions

---

## What's Different from Standard Restrictive Tier?

### Standard Restrictive Tier
- **Startup:** Loads all context every time (~5,600 tokens)
- **Files:** 4 directives + template (~2,282 lines)
- **Startup Time:** ~15-20 seconds
- **Context Usage:** High (full context loaded)
- **Use Case:** Maximum context, every session

### Restrictive v1.3 Tier
- **Startup:** Three modes (Quick: ~400 tokens, Balanced: ~3-5k, Comprehensive: ~8-12k) + CLAUDE.md entry point
- **Files:** 4 condensed directives + template + NEXT_STEPS + CLAUDE.md (~1,600 lines)
- **Startup Time:** <5 seconds (Quick), ~10s (Balanced), ~15s (Comprehensive)
- **Context Usage:** Optimized (80% Quick, 15% Balanced, 5% Comprehensive)
- **Use Case:** Efficient startup with same safety enforcement + clearer agent guidance

**Same Safety, Less Overhead!**

---

## What's New in v1.3?

### 🎯 1. CLAUDE.md Entry Point (NEW)

**Problem Solved:** Agents sometimes didn't know where to start or what files to read first.

**Solution:** Added `CLAUDE.md` file (both in `.claude/` and project root) that:
- Directs agents to read SESSION_STARTUP_DIRECTIVE.md first
- Explains the three startup modes clearly
- Provides quick reference for available directives
- Prevents random file exploration

**Impact:**
- ✅ Clear entry point for all Claude Code sessions
- ✅ Reduced confusion about startup protocol
- ✅ Better agent compliance with mode selection

**File Size:** ~2KB (minimal overhead)

### 🚫 2. Stricter Quick Mode Enforcement (ENHANCED)

**Problem Solved:** Agents in Quick Mode sometimes read MASTER_TODO.md, MASTER_PROJECT_PLAN.md, and other planning files unnecessarily.

**Solution:** Enhanced SESSION_STARTUP_DIRECTIVE.md Step 3 with:
- Explicit "❌ DO NOT READ" list for Quick Mode
- Warning against reading MASTER_TODO.md, PROJECT_PLAN.md, README.md, etc.
- Clear reminder that Quick Mode is for continuation work only
- Instruction to use Balanced/Comprehensive Mode if full context needed

**Impact:**
- ✅ Prevents unnecessary file reads in 80% of sessions
- ✅ Maintains true 93% token reduction (was sometimes ~70% in v1.2)
- ✅ Better mode discipline from agents
- ✅ Faster startup compliance

**Code Changes:**
```markdown
**Step 3: Load NEXT_STEPS.md ONLY** ⚡

**READ:**
- `NEXT_STEPS.md` (~400 tokens) - Immediate task context

**❌ DO NOT READ in Quick Mode:**
- ❌ MASTER_TODO_AND_PROJECT_PLAN.md
- ❌ MASTER_TODO.md
- ❌ PROJECT_PLAN.md
- ❌ README.md
- ❌ PROJECT_STRUCTURE.md
- ❌ Session summaries
- ❌ Architecture docs
- ❌ **ANY other files** unless explicitly needed for your specific task

**CRITICAL:** Quick Mode is for continuation work. If you need full context, use Balanced or Comprehensive Mode instead.
```

### 📊 Improvements Summary

| Aspect | v1.2 | v1.3 | Improvement |
|--------|------|------|-------------|
| **Entry Point** | No dedicated file | CLAUDE.md | ✅ Clear guidance |
| **Quick Mode Compliance** | ~70-93% effective | ~93-95% effective | ✅ Better discipline |
| **Agent Confusion** | Occasional | Minimal | ✅ Clearer instructions |
| **File Count** | 6 files | 7 files | +1 (CLAUDE.md) |
| **Startup Tokens (Quick)** | ~400-1,000 | ~400-500 | ✅ More consistent |
| **Total Size** | ~1,500 lines | ~1,600 lines | +100 lines (~7% increase) |

### 🎯 When to Upgrade from v1.2 to v1.3

**Recommended If:**
- ✅ Your agents sometimes read too many files on startup
- ✅ You want clearer agent guidance (CLAUDE.md)
- ✅ You experience inconsistent Quick Mode behavior
- ✅ New team members need better onboarding for directives

**Optional If:**
- 🟢 v1.2 is working perfectly for your team
- 🟢 Your agents consistently follow Quick Mode
- 🟢 No confusion about startup protocol

**Upgrade Effort:** 5-10 minutes (add CLAUDE.md, update SESSION_STARTUP_DIRECTIVE.md)

---

## Template Files

### 1. CLAUDE.md (~100 lines) 🆕

**Purpose:** Entry point and startup guidance for all Claude Code sessions

**Location:** Both `.claude/CLAUDE.md` and `CLAUDE.md` (project root)

**Features:**
- Clear "Start Here" instructions
- Points to SESSION_STARTUP_DIRECTIVE.md
- Explains three startup modes
- Lists available directives
- Quick Mode recommended usage
- Important rules summary

**Benefits:**
- ✅ Eliminates "where do I start?" confusion
- ✅ Prevents random file exploration
- ✅ Improves mode selection compliance
- ✅ Quick reference for agents

**Token Impact:** ~100 tokens (minimal, but saves confusion)

**New in v1.3:** This file solves the entry point problem

---

### 2. SESSION_STARTUP_DIRECTIVE.md (~280 lines - ENHANCED in v1.3)

**Purpose:** Three-mode startup protocol with maximum safety

**Features:**
- Quick Mode (NEXT_STEPS only) - 80% of sessions
- Balanced Mode (TODO + sessions) - 15% of sessions
- Comprehensive Mode (full context) - 5% of sessions
- MANDATORY branch safety checks
- Protected branch enforcement
- Git sync verification

**Token Impact:**
- Quick Mode: ~400 tokens (93% reduction)
- Balanced Mode: ~3-5k tokens (60% reduction)
- Comprehensive Mode: ~8-12k tokens (full context when needed)

---

### 3. NEXT_STEPS_TEMPLATE.md (~70 lines)

**Purpose:** Minimal startup context file (replaces loading 5-6 files)

**Features:**
- Current phase and progress
- Next 5-7 priority tasks
- Recent completion summary
- Quick links to full docs
- Critical rules reminder
- Git status summary

**Token Impact:** ~400 tokens (replaces ~5,600 tokens of startup context)

**Usage:** Update at phase transitions and significant milestones

---

### 4. FILE_ORGANIZATION_DIRECTIVE.md (~230 lines)

**Purpose:** Condensed file placement rules (from 480 lines)

**Features:**
- Minimal project root principle
- Documentation categorization by PURPOSE
- File placement decision tree
- Naming conventions
- Verification checklists

**Condensed:** 52% reduction in size, same enforcement level

---

### 5. git-workflow-directive.md (~260 lines)

**Purpose:** Condensed git safety rules (from 520 lines)

**Features:**
- Protected branch patterns
- Safe branch patterns
- Prohibited operations list
- Required operations
- Conventional commit standards
- Recommended workflow

**Condensed:** 50% reduction in size, same enforcement level

---

### 6. SESSION_SUMMARY_TEMPLATE.md (~180 lines)

**Purpose:** Condensed session documentation template (from 277 lines)

**Features:**
- Executive summary
- Key accomplishments
- Files created/modified
- Git activity
- Next steps
- Decisions and lessons learned
- Verification checklist

**Condensed:** 35% reduction in size, maintains completeness

---

## Three-Mode Startup Protocol

### Quick Mode ⚡ (80% of sessions)

**When to Use:**
- Resuming recent work
- Task list is clear
- Continuation of current phase
- Time-sensitive work

**What Loads:**
- NEXT_STEPS.md only (~400 tokens)

**Result:**
- Startup time: <5 seconds
- Context used: 0.2% of budget
- Free tokens: +4,900 vs standard approach

**Perfect for:** Daily work, task execution, ongoing development

---

### Balanced Mode ⚖️ (15% of sessions)

**When to Use:**
- Starting new phase
- Need full project context
- Planning next steps
- First session after break (>1 day)

**What Loads:**
- NEXT_STEPS.md (~400 tokens)
- MASTER_TODO_AND_PROJECT_PLAN.md (~2-3k tokens)
- Latest session summary (~500-800 tokens)

**Result:**
- Startup time: ~10 seconds
- Context used: 2-3% of budget
- Free tokens: +2,500 vs standard approach

**Perfect for:** Phase transitions, planning sessions, context refresh

---

### Comprehensive Mode 📚 (5% of sessions)

**When to Use:**
- Major architectural decisions
- Repository-wide changes
- First session on project
- Critical decision points

**What Loads:**
- NEXT_STEPS.md
- MASTER_TODO_AND_PROJECT_PLAN.md
- Latest session summary
- README.md
- PROJECT_STRUCTURE.md
- Relevant architecture docs

**Result:**
- Startup time: ~15 seconds
- Context used: 5-7% of budget
- Complete project understanding

**Perfect for:** Major decisions, comprehensive planning, initial sessions

---

## Installation

### Step 1: Copy Templates

```bash
# Navigate to your repository
cd /path/to/your/repository

# Create .claude directory
mkdir -p .claude

# Copy restrictive-v1.2 templates
cp /path/to/WTE_AI_DIRECTIVES/templates/directives/restrictive-v1.2/*.md .claude/
```

### Step 2: Customize Templates

Replace all placeholders:

**Global Replacements:**
- `[PROJECT_NAME]` → Your project name (e.g., "MyApp")
- `[ABSOLUTE_PATH_TO_PROJECT]` → Full path (e.g., "D:\Git\MyOrg\MyApp")
- `[REPOSITORY_TYPE]` → Type (e.g., "Web Application", "API")

**PowerShell Script:**
```powershell
$projectName = "MyApp"
$projectPath = "D:\Git\MyOrg\MyApp"
$repoType = "Web Application"

$files = Get-ChildItem .claude -Filter *.md
foreach ($file in $files) {
    (Get-Content $file.FullName) `
        -replace '\[PROJECT_NAME\]', $projectName `
        -replace '\[ABSOLUTE_PATH_TO_PROJECT\]', $projectPath `
        -replace '\[REPOSITORY_TYPE\]', $repoType |
    Set-Content $file.FullName
}
```

### Step 3: Create NEXT_STEPS.md

**CRITICAL:** Create your project's `NEXT_STEPS.md` from template:

```bash
cp .claude/NEXT_STEPS_TEMPLATE.md NEXT_STEPS.md
```

Then customize with your:
- Current phase and progress
- Next 5-7 priority tasks
- Recent completion
- Current branch and git status

**Location:** Project root (NEXT_STEPS.md)

### Step 4: Create Required Directories

```bash
# Create required structure
mkdir -p sessions/recent
mkdir -p sessions/archive
mkdir -p docs/reports
mkdir -p docs/setup
mkdir -p docs/guides
mkdir -p docs/reference
mkdir -p docs/architecture

# Create master plan
touch MASTER_TODO_AND_PROJECT_PLAN.md
touch PROJECT_STRUCTURE.md
```

### Step 5: Configure .gitignore

Add to `.gitignore`:
```gitignore
# Claude local settings
.claude/settings.local.json

# Optional: session drafts
# sessions/draft-*.md
```

### Step 6: Commit Setup

```bash
git add .claude/ NEXT_STEPS.md
git commit -m "chore: add restrictive-v1.2 tier Claude directives

- SESSION_STARTUP_DIRECTIVE.md - Three-mode startup protocol
- FILE_ORGANIZATION_DIRECTIVE.md - File organization rules
- git-workflow-directive.md - Git workflow enforcement
- SESSION_SUMMARY_TEMPLATE.md - Session summary template
- NEXT_STEPS_TEMPLATE.md - Minimal startup context

Enforce maximum safety with 93% startup optimization."
```

---

## Usage

### Starting a New Session

**What You Type After `claude`:**

**Default (Quick Mode - Recommended):**
```bash
# Type 'claude' then:
read your local startup directives and resume
```

**Alternative Quick Mode Prompts:**
```bash
resume work
start session
let's continue
```

**For Balanced Mode (when needed):**
```bash
read startup directives, load TODO and recent session, then give me full context
```

**For Comprehensive Mode (when needed):**
```bash
read all startup directives and project documentation, I need complete context
```

**Claude Code will automatically:**

1. ⚠️ Check branch safety (MANDATORY)
2. 🔄 Sync with remote
3. 📖 Load NEXT_STEPS.md (Quick Mode) or more context based on your request
4. 📝 Present startup summary

**Example Quick Mode Session:**

```
USER: read your local startup directives and resume

CLAUDE: I'll read the startup directives and resume from where we left off.

<reads SESSION_STARTUP_DIRECTIVE.md and NEXT_STEPS.md>
<runs git fetch and git pull>

# Session Startup - MyApp

**Branch:** feature/user-auth ✅ Safe
**Phase:** 3 - Authentication (45% complete)
**Mode:** Quick

## Next Tasks
1. Implement JWT token generation
2. Create user login endpoint
3. Add authentication middleware

## Recent
- Completed user registration API

## Branch Safety
✅ Safe branch

What would you like to focus on?
```

### Choosing the Right Mode

**Claude automatically uses Quick Mode by default when you say:**
- "read your local startup directives and resume"
- "resume work"
- "start session"
- "let's continue"

**To trigger Balanced Mode, be more specific:**
- "read startup directives, load TODO and recent session, then give me full context"
- "I need context on the full project plan before we start"
- "load the TODO and recent session notes"

**To trigger Comprehensive Mode, request everything:**
- "read all startup directives and project documentation, I need complete context"
- "load all project context including README, structure, and architecture docs"
- "I need comprehensive context for planning"

**Quick Mode is best when:**
- ✅ NEXT_STEPS.md is current
- ✅ You know what to work on
- ✅ Continuing recent work

**Balanced Mode is best when:**
- 🔄 Starting new phase
- 🔄 First session after break
- 🔄 Need TODO context

**Comprehensive Mode is best when:**
- 🚨 Major decisions needed
- 🚨 First session on project
- 🚨 Architecture changes

### During Development

All safety rules enforced:
- ✅ No commits to protected branches
- ✅ Conventional commit format required
- ✅ Files organized by decision tree
- ✅ Session notes in `sessions/`

### Ending a Session

Claude will:
1. ✅ Update TODO/plan (if major work)
2. ✅ Update NEXT_STEPS.md (if significant work)
3. ✅ Create session summary (MANDATORY)
4. ✅ Verify all commits pushed
5. ✅ Confirm on safe branch

---

## Maintaining NEXT_STEPS.md

### When to Update

**ALWAYS update at:**
- Phase transitions
- Major milestones
- Significant completions

**UPDATE AFTER:**
- Completing 2+ major tasks
- Starting new phase
- Major pivot or change

**Keep Updated:**
- Current phase and progress
- Next 5-7 tasks (priority order)
- Recent completion summary
- Git status and branch

### What to Include

**Keep it minimal:**
- Current focus (1 line)
- Next 5-7 tasks with time estimates
- Last 1-2 completions
- Quick links to full docs
- Critical rules reminder

**DON'T include:**
- Full project history
- Complete task lists (that's for TODO)
- Detailed documentation (link to it)
- Old completions (archive in TODO)

### Time Investment

**Maintenance time:** ~2 minutes per update
**Benefit:** 5-10 seconds saved EVERY session
**ROI:** Positive after 3-4 sessions

---

## Performance Metrics

### Token Budget Analysis

**Standard Restrictive Tier Startup:**
- Context loaded: ~5,600 tokens
- Percentage of budget: ~2.8%
- Free space: ~194k tokens

**Restrictive Quick Mode:**
- Context loaded: ~400 tokens
- Percentage of budget: ~0.2%
- Free space: ~199k tokens
- **Gain: +4,900 tokens (+93% reduction)**

**Impact:**
- Read ~20 additional files (at 250 tokens/file)
- Or ~2 very large files (at 3,000 tokens/file)
- Better headroom before auto-compact
- Faster startup (<5s vs ~15-20s)

### Real-World Performance

**80% of sessions (Quick Mode):**
- Startup time: <5 seconds ✅
- Context: 400 tokens ✅
- Efficiency: 93% reduction ✅

**15% of sessions (Balanced Mode):**
- Startup time: ~10 seconds ✅
- Context: 3-5k tokens ✅
- Efficiency: 60% reduction ✅

**5% of sessions (Comprehensive Mode):**
- Startup time: ~15 seconds ✅
- Context: 8-12k tokens
- Efficiency: Full context when needed ✅

**Average reduction: ~85% across all sessions**

---

## Migration Guide

### From Standard Restrictive Tier

1. **Backup current directives:**
   ```bash
   mv .claude .claude-backup
   ```

2. **Install restrictive-v1.2:**
   ```bash
   mkdir .claude
   cp /path/to/templates/directives/restrictive-v1.2/*.md .claude/
   ```

3. **Create NEXT_STEPS.md:**
   ```bash
   cp .claude/NEXT_STEPS_TEMPLATE.md NEXT_STEPS.md
   # Customize with current project status
   ```

4. **Customize templates** (replace placeholders)

5. **Test Quick Mode startup** - Verify it works

6. **Commit changes:**
   ```bash
   git add .claude/ NEXT_STEPS.md
   git commit -m "chore: upgrade to restrictive-v1.2 tier for startup optimization"
   ```

### From Balanced/Permissive Tier

1. Review safety differences (restrictive is stricter)
2. Follow installation steps above
3. Adjust to mandatory session summaries
4. Adopt branch safety checks
5. Update team communication

### From No Directives

1. Follow installation steps
2. Start with Comprehensive Mode first session
3. Create initial NEXT_STEPS.md
4. Switch to Quick Mode for subsequent sessions
5. Review first session summary for lessons

---

## Best Practices

### ✅ DO:

- **Use Quick Mode by default** - 80% of sessions
- **Keep NEXT_STEPS.md current** - Update at milestones
- **Follow branch safety checks** - NEVER skip
- **Create session summaries** - MANDATORY documentation
- **Use Balanced Mode at phase transitions** - Get full context
- **Maintain clean root** - Only allowed files
- **Push commits regularly** - Don't accumulate work

### ❌ DON'T:

- **Skip NEXT_STEPS.md updates** - Defeats optimization purpose
- **Ignore protected branch warnings** - Safety critical
- **Use Comprehensive Mode by default** - Wastes tokens
- **Create files in root** - Use proper directories
- **Skip session summaries** - Required for continuity
- **Let NEXT_STEPS.md become stale** - Update it!

---

## Troubleshooting

### Quick Mode Not Effective

**Problem:** Still loading too much context

**Solution:**
- Verify NEXT_STEPS.md is current
- Check no other files auto-loading
- Explicitly request "Quick Mode startup"
- Ensure NEXT_STEPS.md < 100 lines

### NEXT_STEPS.md Out of Date

**Problem:** Tasks listed are already complete

**Solution:**
- Update immediately (2 minutes)
- Set reminder at phase transitions
- Include in session end checklist
- Make it a habit

### Too Much Startup Context

**Problem:** Still using ~3-5k tokens at startup

**Solution:**
- Verify using Quick Mode
- Check NEXT_STEPS.md size
- May be in Balanced Mode (ask Claude)
- Restart session if needed

---

## Statistics

**Total Lines:** ~1,500 lines (5 files)
**Condensed From:** ~2,282 lines (34% reduction)
**Startup Optimization:** 93% token reduction (Quick Mode)
**Enforcement Level:** Maximum (same as Restrictive)
**Safety Features:** All 25+ protections maintained
**Average Session Savings:** ~85% context reduction

**File Breakdown:**
- SESSION_STARTUP_DIRECTIVE.md: ~280 lines (vs 329)
- FILE_ORGANIZATION_DIRECTIVE.md: ~230 lines (vs 480)
- git-workflow-directive.md: ~260 lines (vs 520)
- SESSION_SUMMARY_TEMPLATE.md: ~180 lines (vs 277)
- NEXT_STEPS_TEMPLATE.md: ~70 lines (NEW)
- README.md: ~480 lines (you're reading it)

---

## Support

### Getting Help

1. Review `.claude/SESSION_STARTUP_DIRECTIVE.md` for mode details
2. Check NEXT_STEPS.md is current and properly formatted
3. Verify NEXT_STEPS.md is in project root
4. Test with "use Quick Mode startup" explicit request
5. Compare with standard restrictive tier if issues

### Reporting Issues

Include in reports:
- Which startup mode used
- NEXT_STEPS.md size and location
- Expected vs actual context usage
- Any customizations made

---

## Version History

**v1.2** (2025-12-20)
- Major optimization release
- Three-mode startup protocol (Quick/Balanced/Comprehensive)
- NEXT_STEPS_TEMPLATE.md for Quick Mode startup
- Condensed all directive files (34% average size reduction)
- 93% startup token reduction in Quick Mode
- Maintains all v1.0/v1.1 safety protections
- Production validated in BHI and KOFNC_FORM projects

**v1.0/v1.1** (2025-12-13 - 2025-12-19)
- Initial restrictive tier releases
- Full-context startup protocol
- Comprehensive directive files
- Maximum safety enforcement
- Session management protocols

---

## Related Documentation

- [Standard Restrictive Tier](../restrictive/README.md) - Full version
- [Balanced Tier](../balanced/README.md) - Moderate safety
- [Permissive Tier](../permissive/README.md) - Minimal safety
- [Tier Comparison Guide](../../../docs/guides/tier-comparison-guide.md)
- [Template Selection Guide](../../../TEMPLATE_SELECTION_GUIDE.md)

---

## Validation

**Production Testing:** ✅ Validated 2025-12-20
**Real-world Performance:**
- Quick Mode: 68k/200k context (34%) with <5s startup
- Free space: 132k tokens (65.9%)
- User experience: Fast, clear, actionable

**See:** `docs/reports/real-time-startup-analysis-2025-12-20.md` (WTE_AI_DIRECTIVES repo)

---

**Version:** v1.2
**Released:** 2025-12-20
**Tier:** Restrictive (Maximum Safety + Optimized)
**Status:** Production Ready & Validated
**Upgrade From:** v1.0/v1.1 (see migration guide)
**Maintained by:** WTE Development Team

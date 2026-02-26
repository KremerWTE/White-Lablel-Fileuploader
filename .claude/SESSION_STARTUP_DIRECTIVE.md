# Session Startup Directive - Condensed (Restrictive Tier)

**Purpose:** Optimized startup protocol for [PROJECT_NAME]
**Version:** v1.3 (restrictive tier - token optimized + stricter Quick Mode)
**Full Version:** Available in `templates/directives/restrictive/SESSION_STARTUP_DIRECTIVE.md`
**Safety Level:** Maximum

---

## 🚀 Startup Protocol

### Startup Modes (Choose Based on Session Type)

**Quick Mode (NEXT_STEPS only)** - 80% of sessions
- Use when: Resuming recent work, current tasks clear
- Load: `NEXT_STEPS.md` only (~400 tokens)
- Time: <5 seconds
- Best for: Continuation work, straightforward tasks

**Balanced Mode (Context + TODO)** - 15% of sessions
- Use when: Starting new phase, need full task context
- Load: TODO + latest session + NEXT_STEPS (~3-5k tokens)
- Time: ~10 seconds
- Best for: Phase transitions, planning sessions

**Comprehensive Mode (Full Context)** - 5% of sessions
- Use when: Major planning, architecture decisions, complex analysis
- Load: All context (TODO + plan + README + structure + session) (~8-12k tokens)
- Time: ~15 seconds
- Best for: Major planning, critical decisions

---

## 🚀 Startup Steps by Mode

### Quick Mode Steps (4 Steps) ⚡ FASTEST

**Step 1: Branch Safety** ⚠️ CRITICAL - MANDATORY

```bash
# Check current branch
git branch --show-current
```

**Protected Branches (NO direct commits):**
- **Exact Match:** `main`, `master`, `dev`
- **Contains Pattern:** `beta`, `stage`, `staging`, `production`, `prod`, `deploy`

**Safe Branches:** `feature/*`, `*dev*` (except `dev` alone), `username_*`, `fix/*`, `bugfix/*`, `hotfix/*`

**If Protected → MANDATORY Action:**
```bash
# CREATE new working branch IMMEDIATELY
git checkout -b feature/[FEATURE_NAME]
# OR
git checkout -b [USERNAME]_dev_branch
```

**Step 2: Sync with Remote** (REQUIRED)

```bash
git fetch origin && git pull origin $(git branch --show-current)
```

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

**Step 4: Present Summary**

Show: Branch status, current phase, next 3-5 tasks, recent completion.

---

### Balanced Mode Steps (5 Steps)

**Step 1-2:** Same as Quick Mode (branch safety + sync) - MANDATORY

**Step 3: Load Context Files**

**Required:**
1. **NEXT_STEPS.md** - Immediate tasks
2. **MASTER_TODO_AND_PROJECT_PLAN.md** - Full project context
3. **Latest Session** - `sessions/recent/[LATEST].md`

**Optional:**
4. **PROJECT_STRUCTURE.md** - If structure questions exist

**Step 4-5:** Analysis and summary

---

### Comprehensive Mode Steps (6 Steps)

**Step 1-2:** Same as Quick Mode (branch safety + sync) - MANDATORY

**Step 3: Load Full Context**

**Load All:**
1. NEXT_STEPS.md
2. MASTER_TODO_AND_PROJECT_PLAN.md
3. Latest session summary
4. README.md
5. PROJECT_STRUCTURE.md
6. Relevant architecture docs

**Step 4-6:** Deep analysis, decision documentation, summary

---

## 📋 Startup Summary Format (All Modes)

```markdown
# Session Startup - [PROJECT_NAME]

**Branch:** [BRANCH] | **Status:** [✅ Safe / ⚠️ Protected]
**Phase:** [CURRENT_PHASE] ([PERCENT]% complete)
**Mode:** [Quick/Balanced/Comprehensive]

## Next Tasks
1. [TASK_1]
2. [TASK_2]
3. [TASK_3]

## Recent
- [LAST_SESSION_COMPLETION]

## Branch Safety
[✅ Safe branch / ⚠️ PROTECTED - Action required]

What would you like to focus on?
```

---

## ⚠️ Critical Rules - STRICTLY ENFORCED

### Git Prohibitions (MANDATORY)

**NEVER without EXPLICIT user confirmation:**
- ❌ Commit to protected branches (main, master, dev, *beta*, *stage*, *prod*, *deploy*)
- ❌ Force push to any branch (`--force`, `-f`)
- ❌ Delete remote branches
- ❌ Amend pushed commits (`--amend` after `git push`)
- ❌ Add "Co-Authored-By: Claude" or AI attribution
- ❌ Squash merges (use merge commits)

### Git Requirements (MANDATORY)

**ALWAYS required:**
- ✅ Branch safety check at EVERY startup
- ✅ Sync with remote BEFORE starting work
- ✅ Conventional commit format: `type(scope): description`
  - Types: feat, fix, docs, test, chore, ci, refactor, perf, style
  - Minimum 10 characters
- ✅ Descriptive commit messages (explain WHY, not just WHAT)

### File Organization (MANDATORY)

**ALWAYS required:**
- ✅ Follow FILE_ORGANIZATION_DIRECTIVE for ALL file operations
- ✅ Session notes in `sessions/` directory ONLY
- ✅ Pattern: `sessions/YYYY-MM-DD_description.md`
- ✅ Documentation categorized by PURPOSE
- ✅ NO files in project root unless on allowed list

**Allowed Root Files ONLY:**
- README.md
- MASTER_TODO_AND_PROJECT_PLAN.md
- PROJECT_STRUCTURE.md
- .gitignore, .gitattributes
- LICENSE, CHANGELOG.md
- package.json, pom.xml, etc. (build files)

---

## 📂 Key Paths

**Planning:**
- Master TODO: `MASTER_TODO.md`
- Master Plan: `MASTER_PROJECT_PLAN.md`
- Next Steps: `NEXT_STEPS.md`
- README: `README.md`

**Sessions:**
- Recent: `sessions/recent/` (last 10)
- Archive: `sessions/archive/YYYY-MM/`

**Documentation:**
- Reports: `docs/reports/`
- Setup: `docs/setup/`
- Guides: `docs/guides/`
- Reference: `docs/reference/`
- Architecture: `docs/architecture/`

**Directives:**
- Active: `.claude/` directory
- Startup: `.claude/SESSION_STARTUP_DIRECTIVE.md`
- File Org: `.claude/FILE_ORGANIZATION_DIRECTIVE.md`
- Git: `.claude/git-workflow-directive.md`
- Session Template: `.claude/SESSION_SUMMARY_TEMPLATE.md`

---

## 🔄 Session End Protocol - MANDATORY

**Required at EVERY session end (NO EXCEPTIONS):**

1. **Update TODO if major work** (phase completion, significant deliverables)
2. **Update NEXT_STEPS.md if significant work** (phase change, task completion)
3. **Create session summary** (MANDATORY - use SESSION_SUMMARY_TEMPLATE.md)
   - Save to: `sessions/recent/YYYY-MM-DD_description.md`
   - Use condensed template if available
   - **CRITICAL:** Session notes MUST be created after ANY of the following:
     - Bug fixes
     - Feature implementations
     - Updates or modifications
     - Configuration changes
     - Any code or documentation work
4. **Verify checklist:**
   - [ ] NEXT_STEPS.md accurate
   - [ ] TODO updated (if needed)
   - [ ] Session summary created
   - [ ] All commits pushed
   - [ ] On safe branch
5. **Push all commits** (REQUIRED)

**NEXT_STEPS.md Maintenance (CRITICAL):**
- Update: Date, phase, next tasks, recent completion, git status
- Keep: 5-7 next tasks only (immediate focus)
- Time: ~2 minutes
- **Update ALWAYS at:** Phase transitions, major milestones, significant completions

---

## 🎯 Mode Selection Guidance

### Use Quick Mode When:
- ✅ Resuming work from previous session
- ✅ Task list is clear and up-to-date
- ✅ No major context needed
- ✅ Continuation of current phase
- ✅ Time-sensitive tasks

### Use Balanced Mode When:
- 🔄 Starting new phase
- 🔄 Need project-wide context
- 🔄 Planning next steps
- 🔄 First session after break (>1 day)
- 🔄 Task dependencies unclear

### Use Comprehensive Mode When:
- 🚨 Major architectural decisions
- 🚨 Cross-phase planning
- 🚨 Repository-wide changes
- 🚨 First session on project
- 🚨 Critical decision points

---

## 📊 Token Budget Optimization

**Quick Mode:** ~400 tokens (NEXT_STEPS only)
- 93% reduction vs full context
- +4,900 tokens for work
- Fastest startup (<5s)

**Balanced Mode:** ~3-5k tokens (TODO + session + NEXT_STEPS)
- 60-70% reduction vs full context
- Good balance of context and efficiency
- Moderate startup (~10s)

**Comprehensive Mode:** ~8-12k tokens (all context)
- Full project understanding
- Use sparingly (5% of sessions)
- Slower startup (~15s)

**Target:** 80% Quick, 15% Balanced, 5% Comprehensive

---

## ⚡ Quick Reference

**Every Session Start:**
1. ⚠️ Check branch (MANDATORY)
2. 🔄 Sync with remote (REQUIRED)
3. 📖 Load NEXT_STEPS.md (or more if needed)
4. 📝 Present summary

**Every Session End:**
1. 📋 Update TODO (if major work)
2. 📋 Update NEXT_STEPS (if significant)
3. ✍️ Create session summary (MANDATORY)
4. ✅ Verify checklist
5. ⬆️ Push commits (REQUIRED)

**Protected Branches (NO COMMITS):**
- main, master, dev, *beta*, *stage*, *prod*, *deploy*

**Safe Branches:**
- feature/*, fix/*, bugfix/*, hotfix/*, username_*, *dev* (not "dev" alone)

---

**Condensed Version** | **Full Protocol:** `templates/directives/restrictive/SESSION_STARTUP_DIRECTIVE.md`
**Tier:** Restrictive (Maximum Safety) | **Version:** v1.2

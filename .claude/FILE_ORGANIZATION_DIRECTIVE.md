# File Organization Directive - Condensed (Restrictive Tier)

**Purpose:** Ensure clean project structure and proper file placement
**Version:** v1.2 (restrictive tier - token optimized)
**Full Version:** `templates/directives/restrictive/FILE_ORGANIZATION_DIRECTIVE.md`
**Enforcement:** MANDATORY

---

## 🎯 Core Principle

**Minimal Project Root** - Keep root directory clean and organized.

**Rule:** NEVER create files in project root without checking allowed list first.

---

## ✅ Allowed in Project Root

**Configuration & Build:**
- `package.json`, `package-lock.json`, `pom.xml`, `build.gradle`, etc.
- `.gitignore`, `.gitattributes`, `.editorconfig`
- Docker files: `Dockerfile`, `docker-compose.yml`
- CI/CD: `.github/`, `.gitlab-ci.yml`, `azure-pipelines.yml`

**Documentation (Root Level Only):**
- `README.md` - Project overview
- `CLAUDE.md` - Claude Code directives entry point
- `MASTER_TODO.md` - Comprehensive task list
- `MASTER_PROJECT_PLAN.md` - High-level project strategy
- `NEXT_STEPS.md` - Current focus and immediate next tasks
- `PROJECT_STRUCTURE.md` - Repository structure
- `LICENSE`, `CHANGELOG.md`, `CONTRIBUTING.md`

**Everything Else → Subdirectories** (see below)

---

## 📁 Required Directory Structure

### 1. Documentation - `docs/`

**Categorize by PURPOSE (MANDATORY):**

| Purpose | Directory | Examples |
|---------|-----------|----------|
| Reports | `docs/reports/` | Analysis, metrics, decisions |
| Setup | `docs/setup/` | Installation, configuration |
| Guides | `docs/guides/` | How-tos, tutorials |
| Reference | `docs/reference/` | API docs, specs |
| Architecture | `docs/architecture/` | Design docs, ADRs |

**Examples:**
- `docs/reports/performance-analysis-2025-01-15.md`
- `docs/setup/database-setup-guide.md`
- `docs/guides/api-usage-guide.md`
- `docs/reference/api-endpoints.md`
- `docs/architecture/system-design.md`

### 2. Session Notes - `sessions/`

**Pattern:** `sessions/YYYY-MM-DD_description.md` (STRICTLY ENFORCED)

**Organization:**
- `sessions/recent/` - Last 10 sessions
- `sessions/archive/YYYY-MM/` - Older sessions

**Examples:**
- `sessions/recent/2025-01-15_api-refactoring.md` ✅
- `sessions/archive/2025-01/2025-01-05_database-migration.md` ✅
- `sessions/session-notes.md` ❌ (wrong pattern)
- `session-2025-01-15.md` ❌ (wrong location)

### 3. Source Code - Project-Specific

Follow your project conventions:
- `src/`, `lib/`, `app/`, `components/`, etc.
- `test/`, `tests/`, `spec/`
- `scripts/`, `tools/`, `utils/`

### 4. Configuration - `.claude/`

**Active Directives:**
- `.claude/SESSION_STARTUP_DIRECTIVE.md`
- `.claude/FILE_ORGANIZATION_DIRECTIVE.md`
- `.claude/git-workflow-directive.md`
- `.claude/SESSION_SUMMARY_TEMPLATE.md`
- `.claude/NEXT_STEPS.md` (if using Quick Mode startup)

**Never Commit:**
- `.claude/settings.local.json` (add to `.gitignore`)

---

## 🔄 File Placement Decision Tree

**For EVERY new file, follow this process:**

```
1. Is it configuration or build file?
   YES → Project root (if on allowed list)
   NO → Continue to 2

2. Is it documentation?
   YES → Determine PURPOSE:
      - Report/analysis → docs/reports/
      - Setup/installation → docs/setup/
      - How-to/tutorial → docs/guides/
      - API/spec → docs/reference/
      - Design/architecture → docs/architecture/
   NO → Continue to 3

3. Is it a session note/summary?
   YES → sessions/YYYY-MM-DD_description.md
   NO → Continue to 4

4. Is it source code or test?
   YES → src/, test/, or project-specific directory
   NO → Continue to 5

5. Is it a script or tool?
   YES → scripts/, tools/, or project-specific directory
   NO → Continue to 6

6. Is it a Claude directive?
   YES → .claude/
   NO → Continue to 7

7. None of the above?
   → STOP and ask: "Where should this file go?"
   → Review project structure
   → Update PROJECT_STRUCTURE.md if needed
```

---

## 📝 Naming Conventions (ENFORCED)

### Session Notes (MANDATORY)

**Pattern:** `YYYY-MM-DD_description.md`

**Examples:**
- ✅ `2025-01-15_api-refactoring.md`
- ✅ `2025-01-15_database-migration-phase-1.md`
- ❌ `session-notes.md` (too vague)
- ❌ `01-15-2025-work.md` (wrong date format)
- ❌ `api_refactoring.md` (missing date)

### Documentation (RECOMMENDED)

**Use descriptive, kebab-case names:**
- ✅ `performance-analysis-2025-01-15.md`
- ✅ `api-usage-guide.md`
- ✅ `database-setup-postgresql.md`
- ❌ `doc1.md` (not descriptive)
- ❌ `Performance Analysis.md` (use kebab-case)

### Directories (RECOMMENDED)

**Use lowercase, kebab-case:**
- ✅ `docs/reports/`
- ✅ `docs/api-reference/`
- ❌ `docs/API_Reference/` (avoid uppercase)
- ❌ `docs/api reference/` (avoid spaces)

---

## ⚠️ Common Mistakes to Avoid

**❌ DON'T:**
1. Create files in project root without checking allowed list
2. Put session notes anywhere except `sessions/`
3. Use wrong date format (use YYYY-MM-DD)
4. Mix documentation types in same directory
5. Create files with vague names ("notes.md", "temp.md")
6. Commit `.claude/settings.local.json`

**✅ DO:**
1. Check allowed list before creating root files
2. Session notes in `sessions/YYYY-MM-DD_description.md`
3. Categorize documentation by PURPOSE
4. Use descriptive, specific file names
5. Follow project naming conventions
6. Keep root directory clean

---

## 🔍 Verification Checklist

**Before creating ANY file:**
- [ ] Determined correct directory using decision tree
- [ ] Verified file name follows naming conventions
- [ ] Checked if file belongs in project root (allowed list)
- [ ] Categorized documentation by PURPOSE (not type)
- [ ] Session notes use YYYY-MM-DD pattern
- [ ] Updated PROJECT_STRUCTURE.md if new directory created

**Session End Verification:**
- [ ] All session notes in `sessions/` directory
- [ ] Session notes follow YYYY-MM-DD pattern
- [ ] No unauthorized files in project root
- [ ] Documentation properly categorized
- [ ] `.claude/settings.local.json` NOT committed

---

## 📊 Quick Reference

**Root Files (Allowed ONLY):**
- README.md, CLAUDE.md
- MASTER_TODO.md, MASTER_PROJECT_PLAN.md, NEXT_STEPS.md
- PROJECT_STRUCTURE.md
- Build files (package.json, pom.xml, etc.)
- Config files (.gitignore, .editorconfig, etc.)
- LICENSE, CHANGELOG.md, CONTRIBUTING.md

**Documentation (Categorize by PURPOSE):**
- Reports → `docs/reports/`
- Setup → `docs/setup/`
- Guides → `docs/guides/`
- Reference → `docs/reference/`
- Architecture → `docs/architecture/`

**Session Notes (MANDATORY pattern):**
- `sessions/YYYY-MM-DD_description.md`
- Recent: `sessions/recent/`
- Archive: `sessions/archive/YYYY-MM/`

**Directives:**
- `.claude/*.md`
- NEVER commit: `.claude/settings.local.json`

---

**Condensed Version** | **Full Details:** `templates/directives/restrictive/FILE_ORGANIZATION_DIRECTIVE.md`
**Tier:** Restrictive (Maximum Safety) | **Version:** v1.2

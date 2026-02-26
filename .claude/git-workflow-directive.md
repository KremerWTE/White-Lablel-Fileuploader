# Git Workflow Directive - Condensed (Restrictive Tier)

**Purpose:** Enforce safe git operations and prevent destructive actions
**Version:** v1.2 (restrictive tier - token optimized)
**Full Version:** `templates/directives/restrictive/git-workflow-directive.md`
**Enforcement:** STRICTLY ENFORCED

---

## 🛡️ Protected Branches - NO COMMITS

**NEVER commit directly to these branches without EXPLICIT user confirmation:**

### Exact Match (Case-Insensitive)
- `main`
- `master`
- `dev`
- `develop`

### Contains Pattern (Case-Insensitive)
- Anything containing: `beta`, `stage`, `staging`, `production`, `prod`, `deploy`, `release`

**Examples of Protected:**
- ❌ `main`, `master`, `dev`
- ❌ `beta`, `beta-test`, `release-beta`
- ❌ `staging`, `stage`, `pre-stage`
- ❌ `production`, `prod`, `deploy`
- ❌ `release`, `release-v1.0`

---

## ✅ Safe Branches - OK to Commit

**These patterns are SAFE for direct commits:**

### Safe Patterns
- `feature/*` - Feature branches
- `fix/*`, `bugfix/*`, `hotfix/*` - Bug fix branches
- `[username]_*` - User-specific branches (e.g., `pateep_dev_branch`)
- `*dev*` - Development branches (EXCEPT `dev` alone)

**Examples of Safe:**
- ✅ `feature/user-authentication`
- ✅ `fix/login-bug`
- ✅ `bugfix/payment-error`
- ✅ `hotfix/security-patch`
- ✅ `pateep_dev_branch`
- ✅ `my-dev`, `development`

---

## ⚠️ Branch Safety Check (MANDATORY at Startup)

**Run at EVERY session start:**

```bash
# Check current branch
git branch --show-current

# Check if it matches protected patterns
```

**If on Protected Branch:**
1. ⚠️ **STOP** - Do NOT proceed with commits
2. 🚨 **WARN USER** - Display clear warning
3. 🔄 **CREATE NEW BRANCH** - Immediately

```bash
# Create safe working branch
git checkout -b feature/[FEATURE_NAME]
# OR
git checkout -b [USERNAME]_dev_branch
```

---

## 📋 Commit Standards (MANDATORY)

### Conventional Commit Format

**Required:** `type(scope): description`

**Types:**
- `feat` - New feature
- `fix` - Bug fix
- `docs` - Documentation only
- `style` - Formatting, missing semicolons, etc.
- `refactor` - Code restructuring
- `perf` - Performance improvement
- `test` - Adding/updating tests
- `chore` - Maintenance tasks
- `ci` - CI/CD changes

**Examples:**
- ✅ `feat(auth): add JWT authentication`
- ✅ `fix(api): resolve null pointer in user service`
- ✅ `docs(readme): update installation instructions`
- ✅ `refactor(database): optimize query performance`
- ❌ `update code` (no type, too vague)
- ❌ `fix` (no description)

**Requirements:**
- Minimum 10 characters
- Describe WHY, not just WHAT
- Be specific and clear

---

## 🚨 Prohibited Operations

**NEVER do these without EXPLICIT user confirmation:**

### 1. Force Push
```bash
# ❌ NEVER without confirmation
git push --force
git push -f
```

**Why:** Can overwrite others' work and cause data loss.

### 2. Commit to Protected Branches
```bash
# ❌ NEVER on main/master/dev/etc.
git commit -m "message"  # while on protected branch
```

**Why:** Protected branches require PR review process.

### 3. Delete Remote Branches
```bash
# ❌ NEVER without confirmation
git push origin --delete branch-name
```

**Why:** Can delete others' work permanently.

### 4. Amend Pushed Commits
```bash
# ❌ NEVER if already pushed
git commit --amend  # after git push
```

**Why:** Rewrites history and causes sync issues.

### 5. Add AI Co-Author Attribution
```bash
# ❌ ABSOLUTELY FORBIDDEN
git commit -m "..." --trailer "Co-Authored-By: Claude <...>"
```

**Why:** Commits should reflect human responsibility.

---

## ✅ Required Operations

**ALWAYS do these (NO EXCEPTIONS):**

### 1. Sync Before Starting Work
```bash
# ✅ REQUIRED at session start
git fetch origin
git pull origin $(git branch --show-current)
```

### 2. Check Branch Safety at Startup
```bash
# ✅ MANDATORY - verify safe branch
git branch --show-current
```

### 3. Use Conventional Commits
```bash
# ✅ REQUIRED - proper format
git commit -m "type(scope): description"
```

### 4. Push All Commits at Session End
```bash
# ✅ REQUIRED - don't leave unpushed work
git push origin $(git branch --show-current)
```

### 5. Verify Git Status
```bash
# ✅ RECOMMENDED - know your state
git status
```

---

## 🔄 Recommended Workflow

### Starting Work

1. **Check branch safety**
   ```bash
   git branch --show-current
   ```

2. **Create feature branch if needed**
   ```bash
   git checkout -b feature/[NAME]
   ```

3. **Sync with remote**
   ```bash
   git fetch origin
   git pull origin $(git branch --show-current)
   ```

### During Work

4. **Make changes**
   - Edit files
   - Test changes

5. **Stage and commit**
   ```bash
   git add [files]
   git commit -m "type(scope): description"
   ```

6. **Push regularly**
   ```bash
   git push origin $(git branch --show-current)
   ```

### Ending Work

7. **Verify all committed**
   ```bash
   git status  # Should be clean
   ```

8. **Push all commits**
   ```bash
   git push origin $(git branch --show-current)
   ```

9. **Verify push successful**
   ```bash
   git status  # Should show "up to date"
   ```

---

## 📊 Quick Reference

### Protected Patterns
- **Exact:** main, master, dev, develop
- **Contains:** beta, stage, staging, production, prod, deploy, release

### Safe Patterns
- **Allowed:** feature/*, fix/*, bugfix/*, hotfix/*, username_*, *dev*

### Prohibited (NEVER without confirmation)
- ❌ Force push (--force, -f)
- ❌ Commit to protected branches
- ❌ Delete remote branches
- ❌ Amend pushed commits
- ❌ Add AI co-author attribution

### Required (ALWAYS)
- ✅ Branch safety check at startup
- ✅ Sync with remote before work
- ✅ Conventional commit format
- ✅ Push all commits at session end
- ✅ Verify git status

### Commit Format
```
type(scope): description

Types: feat, fix, docs, style, refactor, perf, test, chore, ci
Minimum: 10 characters
Focus: WHY, not just WHAT
```

---

**Condensed Version** | **Full Details:** `templates/directives/restrictive/git-workflow-directive.md`
**Tier:** Restrictive (Maximum Safety) | **Version:** v1.2

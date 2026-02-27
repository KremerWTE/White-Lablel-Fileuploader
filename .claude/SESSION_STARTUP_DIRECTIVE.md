# Session Startup Directive — FileUploader-WL

**Project:** WTE File Upload Portal (White-Label)
**Repo:** https://github.com/KremerWTE/White-Lablel-Fileuploader
**Stack:** ASP.NET Core 9 · Razor Pages · EF Core · MySQL · AWS S3 · IIS
**Version:** v1.4 (project-specific — restrictive tier)
**Safety Level:** Maximum

---

## 🚀 Startup Protocol

### Startup Modes (Choose Based on Session Type)

**Quick Mode (NEXT_STEPS only)** — 80% of sessions
- Use when: Resuming recent work, current tasks clear
- Load: `NEXT_STEPS.md` only (~400 tokens)
- Best for: Continuation work, bug fixes, minor features

**Balanced Mode (Context + TODO)** — 15% of sessions
- Use when: Starting new phase, need full task context
- Load: `NEXT_STEPS.md` + `MASTER_TODO.md` + latest session (~3–5k tokens)
- Best for: Phase transitions, planning, first session after a break (>1 day)

**Comprehensive Mode (Full Context)** — 5% of sessions
- Use when: Major planning, architecture decisions, complex analysis
- Load: All context (TODO + plan + README + structure + session) (~8–12k tokens)
- Best for: Major planning, critical decisions, new contributor onboarding

---

## 🚀 Startup Steps by Mode

### Quick Mode Steps (4 Steps) ⚡ FASTEST

**Step 1: Branch Safety** ⚠️ CRITICAL — MANDATORY

```bash
git branch --show-current
```

**Protected Branches (NO direct commits):**
- **Exact Match:** `main`, `master`, `dev`
- **Contains Pattern:** `beta`, `stage`, `staging`, `production`, `prod`, `deploy`

**Safe Branches:**
- `kremer-dev` ✅ (primary working branch for this project)
- `feature/*`, `fix/*`, `bugfix/*`, `hotfix/*`, `*dev*` (not `dev` alone)

**If on Protected Branch → MANDATORY Action:**
```bash
git checkout kremer-dev
# or create a feature branch:
git checkout -b feature/[FEATURE_NAME]
```

**Step 2: Sync with Remote** (REQUIRED)

```bash
git fetch origin && git pull origin $(git branch --show-current)
```

**Step 3: Load NEXT_STEPS.md ONLY** ⚡

**READ:**
- `NEXT_STEPS.md` (~400 tokens) — Immediate task context

**❌ DO NOT READ in Quick Mode:**
- ❌ MASTER_TODO.md
- ❌ MASTER_PROJECT_PLAN.md
- ❌ README.md
- ❌ Session summaries
- ❌ Architecture docs
- ❌ **ANY other files** unless explicitly needed for your specific task

**Step 4: Present Summary**

Show: Branch status, current phase, next 3–5 tasks, recent completion.

---

### Balanced Mode Steps (5 Steps)

**Step 1–2:** Same as Quick Mode (branch safety + sync) — MANDATORY

**Step 3: Load Context Files**

**Required:**
1. `NEXT_STEPS.md` — Immediate tasks
2. `MASTER_TODO.md` — Full task list (prioritized, 32 items)
3. `sessions/recent/[LATEST].md` — Latest session summary

**Optional:**
4. `MASTER_PROJECT_PLAN.md` — If architecture/strategy questions exist

---

### Comprehensive Mode Steps (6 Steps)

**Step 1–2:** Same as Quick Mode (branch safety + sync) — MANDATORY

**Step 3: Load Full Context**

**Load All:**
1. `NEXT_STEPS.md`
2. `MASTER_TODO.md`
3. `MASTER_PROJECT_PLAN.md`
4. Latest session summary
5. `README.md`
6. Relevant docs from `docs/reference/` or `docs/architecture/`

---

## 📋 Startup Summary Format (All Modes)

```markdown
# Session Startup — FileUploader-WL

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
[✅ Safe branch / ⚠️ PROTECTED — Action required]

What would you like to focus on?
```

---

## ⚠️ Critical Rules — STRICTLY ENFORCED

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
  - Types: `feat`, `fix`, `docs`, `test`, `chore`, `ci`, `refactor`, `perf`, `style`
  - Minimum 10 characters
- ✅ Descriptive commit messages (explain WHY, not just WHAT)
- ✅ Work on `kremer-dev` branch (or a named feature branch)

### Security Rules (MANDATORY — project-specific)

**NEVER commit:**
- ❌ `appsettings.Production.json` (contains secrets — already in .gitignore)
- ❌ AWS credentials, DB passwords, SMTP passwords
- ❌ `.env` files with secrets
- ❌ Any file containing connection strings with real passwords

**ALWAYS:**
- ✅ Use `appsettings.json` for dev/placeholder values only
- ✅ Use `appsettings.Production.json` (not tracked) on the server for real secrets
- ✅ Rotate credentials before pushing if accidentally committed

### File Organization (MANDATORY)

**ALWAYS required:**
- ✅ Follow FILE_ORGANIZATION_DIRECTIVE for ALL file operations
- ✅ Session notes in `sessions/` directory ONLY
- ✅ Pattern: `sessions/recent/YYYY-MM-DD_description.md`
- ✅ Documentation categorized by PURPOSE
- ✅ NO files in project root unless on allowed list

**Allowed Root Files ONLY:**
- `README.md`, `CLAUDE.md`
- `MASTER_TODO.md`, `MASTER_PROJECT_PLAN.md`, `NEXT_STEPS.md`
- `.gitignore`, `.gitattributes`, `.editorconfig`
- `WTEFileUploader.sln`
- `LICENSE`, `CHANGELOG.md`

---

## 📂 Key Paths — FileUploader-WL

### Planning & Tasks
| File | Purpose |
|------|---------|
| `NEXT_STEPS.md` | Immediate tasks and blocking issues |
| `MASTER_TODO.md` | Full prioritized task list (32 items, 63% complete) |
| `MASTER_PROJECT_PLAN.md` | High-level project strategy and phases |
| `README.md` | Project overview and setup instructions |

### Source Code
| Path | Purpose |
|------|---------|
| `WTEFileUploader/` | Main ASP.NET Core 9 Razor Pages application |
| `WTEFileUploader/appsettings.json` | All config (DB, AWS, email, branding) |
| `WTEFileUploader/Program.cs` | App startup, DI registration, seeder |
| `WTEFileUploader/Config/BrandingResolver.cs` | Per-domain branding + subdomain routing |
| `WTEFileUploader/Data/ClientDomainSeeder.cs` | Idempotent 7-client white-label seeder |
| `WTEFileUploader/Pages/Admin/` | Admin dashboard (Domains, Admins, Logs) |
| `WTEFileUploader/Pages/Client/` | Client stats portal (Login, Dashboard, Download) |
| `WTEFileUploader/Migrations/` | EF Core migration history |
| `WTEFileUploader.Tests/` | xUnit test project |

### Deployment & CI/CD
| Path | Purpose |
|------|---------|
| `.github/workflows/deploy-to-iis.yml` | Main IIS deployment workflow |
| `.github/workflows/stage-build-test.yml` | Build and test workflow |
| `.github/workflows/SETUP_GUIDE.md` | Step-by-step production deployment guide |
| `.github/workflows/IIS_DEPLOYMENT_GUIDE.md` | IIS configuration reference |

### Data & Seeds
| Path | Purpose |
|------|---------|
| `data/seeds/` | SQL and PowerShell seed scripts |
| `data/migrations/` | Standalone migration scripts |
| `docs/setup/seed-clients.ps1` | PowerShell fallback seeder |
| `docs/setup/seed-white-label-clients.sql` | SQL-direct seed for 7 clients |

### Sessions & Directives
| Path | Purpose |
|------|---------|
| `sessions/recent/` | Last 10 session summaries |
| `sessions/archive/YYYY-MM/` | Older session summaries |
| `.claude/SESSION_STARTUP_DIRECTIVE.md` | This file |
| `.claude/FILE_ORGANIZATION_DIRECTIVE.md` | File placement rules |
| `.claude/git-workflow-directive.md` | Git safety rules and commit standards |
| `.claude/SESSION_SUMMARY_TEMPLATE.md` | End-of-session documentation template |

---

## 🔄 Session End Protocol — MANDATORY

**Required at EVERY session end (NO EXCEPTIONS):**

1. **Update `MASTER_TODO.md`** if tasks were completed or added
2. **Update `NEXT_STEPS.md`** if current phase changed or tasks shifted
3. **Create session summary** (MANDATORY — use `SESSION_SUMMARY_TEMPLATE.md`)
   - Save to: `sessions/recent/YYYY-MM-DD_description.md`
   - **REQUIRED after:** bug fixes, features, config changes, any code work
4. **Verify checklist:**
   - [ ] `NEXT_STEPS.md` accurate and up-to-date
   - [ ] `MASTER_TODO.md` updated (checkboxes, new items)
   - [ ] Session summary created in `sessions/recent/`
   - [ ] All commits pushed to `origin/kremer-dev`
   - [ ] On safe branch (`kremer-dev` or `feature/*`)
   - [ ] No secrets in committed files
5. **Push all commits** to `origin/kremer-dev` (REQUIRED)

---

## 🎯 Project Context — FileUploader-WL

### Current State (as of 2026-02-26)
- **Phase:** Feature-complete v1 — awaiting production deployment
- **Progress:** 20/32 tasks complete (63%)
- **Branch:** `kremer-dev` (working branch) → `main` (production)
- **Remote:** https://github.com/KremerWTE/White-Lablel-Fileuploader

### Blocking Issues
1. **No remote configured yet** — push to `origin/kremer-dev` first
2. **IIS server not configured** — see `.github/workflows/SETUP_GUIDE.md`
3. **No logo URLs for white-label clients** — Admin → Domains → Edit each
4. **Credential security decision pending** — `appsettings.json` has secrets in git

### White-Label Clients (7 seeded)
HIPAADocs, HiredTechs, DashboardasaService, Prop-Trax, Moblz, LegacySafe, RBC

### Tech Stack
- **Runtime:** .NET 9 ASP.NET Core Razor Pages
- **Database:** MySQL (EF Core)
- **Storage:** AWS S3 (presigned URLs, chunked upload up to 5 GB)
- **Email:** SocketLabs SMTP
- **Auth:** OTP (magic code) for admin and client portal
- **Deployment:** GitHub Actions → IIS on Windows Server (wte_apps3 runner)

---

## 📊 Token Budget Optimization

| Mode | Tokens | Reduction | Best For |
|------|--------|-----------|----------|
| Quick | ~400 | 93% | Continuation work (80% of sessions) |
| Balanced | ~3–5k | 60–70% | Phase transitions (15% of sessions) |
| Comprehensive | ~8–12k | 0% baseline | Major planning (5% of sessions) |

**Target:** 80% Quick, 15% Balanced, 5% Comprehensive

---

## ⚡ Quick Reference Card

**Every Session Start:**
1. ⚠️ Check branch — must be `kremer-dev` or `feature/*`
2. 🔄 Sync: `git fetch origin && git pull origin kremer-dev`
3. 📖 Load `NEXT_STEPS.md` (or more if needed)
4. 📝 Present startup summary

**Every Session End:**
1. 📋 Update `MASTER_TODO.md` (mark completed, add new)
2. 📋 Update `NEXT_STEPS.md` (reflect current state)
3. ✍️ Create `sessions/recent/YYYY-MM-DD_description.md`
4. ✅ Verify checklist
5. ⬆️ Push to `origin/kremer-dev`

**Protected Branches (NO DIRECT COMMITS):**
`main`, `master`, `dev`, `*beta*`, `*stage*`, `*prod*`, `*deploy*`

**Working Branch:** `kremer-dev`

---

**Project:** FileUploader-WL | **Tier:** Restrictive (Maximum Safety) | **Version:** v1.4

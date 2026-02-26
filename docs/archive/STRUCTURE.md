# Repository Structure Guide

**Last Updated:** 2025-11-10

This document explains the organization of files and folders in this repository.

---

## 📁 Directory Structure

```
FileUploader/
├── .github/
│   └── workflows/              # CI/CD workflows and documentation
│       ├── INDEX.md            # Workflow documentation navigator
│       ├── README.md           # Workflow overview
│       ├── SETUP_GUIDE.md      # Complete setup guide (2,100+ lines)
│       ├── QUICK_REFERENCE.md  # Daily operations reference
│       ├── stage-build-test.yml           # QA workflow
│       └── deploy-to-iis.yml              # Production deployment workflow
│
├── config/                     # Configuration files
│   └── cors.json              # S3 CORS configuration
│
├── docs/                       # Documentation
│   ├── session-notes/         # Development session notes
│   │   ├── START_HERE.md      # Quick start guide
│   │   ├── SESSION_MEMORY.md  # Session 1 context
│   │   ├── SESSION_MEMORY_2025-11-10.md  # Session 2 context
│   │   ├── SESSION_FILES_INDEX.md        # File index
│   │   └── SESSION_SAVE_SUMMARY.md       # Session summary
│   │
│   ├── guides/                # User guides
│   │   ├── PROJECT_DESCRIPTION.md     # Project overview
│   │   ├── QUICK_START_TESTING.md     # Testing quick start
│   │   ├── TEST_PLAN.md               # Comprehensive test plan
│   │   └── PDF_AUTO_OPEN_FAQ.md       # Download behavior FAQ
│   │
│   └── reference/             # Technical reference
│       ├── TODO.md            # Task list (31 items)
│       ├── IMPLEMENTATION_NOTES.md    # Technical details
│       ├── TESTING_SUMMARY.md         # Test results
│       └── CONFIGURATION_TEST_RESULTS.md  # Configuration status
│
├── scripts/                    # PowerShell scripts
│   ├── testing/               # Test-related scripts
│   │   ├── create-test-files.ps1      # Create test files (1MB-500MB)
│   │   └── test-database.ps1          # Test database connectivity
│   │
│   └── configuration/         # Configuration scripts
│       ├── check-s3-cors.ps1          # Verify S3 CORS config
│       └── test-configuration.ps1     # Test all configurations
│
├── TestFiles/                  # Test data files
│   ├── test-1mb.pdf
│   ├── test-10mb.pdf
│   ├── test-100mb.pdf
│   ├── test-500mb.pdf
│   └── test-invalid.exe
│
├── WTEFileUploader/           # Main application project
│   ├── Pages/                 # Razor Pages
│   ├── Services/              # Business logic services
│   ├── Models/                # Data models
│   ├── wwwroot/               # Static files (CSS, JS, images)
│   └── WTEFileUploader.csproj
│
├── WTEFileUploader.Tests/     # Unit test project
│   ├── Services/              # Service tests
│   │   └── S3ServiceTests.cs  # 16 S3Service tests
│   └── WTEFileUploader.Tests.csproj
│
├── README.md                   # Main project README
├── STRUCTURE.md               # This file
├── DATABASE_SETUP.md          # Database setup instructions
├── DEPLOYMENT.md              # Deployment guide
└── WTEFileUploader.sln        # Visual Studio solution file
```

---

## 🎯 Quick Navigation

### I want to...

| Task | Location | File |
|------|----------|------|
| **Get started** | `docs/session-notes/` | `START_HERE.md` |
| **Understand the project** | `docs/guides/` | `PROJECT_DESCRIPTION.md` |
| **See what needs to be done** | `docs/reference/` | `TODO.md` |
| **Set up GitHub workflows** | `.github/workflows/` | `SETUP_GUIDE.md` |
| **Deploy code** | `.github/workflows/` | `QUICK_REFERENCE.md` |
| **Test the application** | `docs/guides/` | `QUICK_START_TESTING.md` |
| **Configure S3 CORS** | `config/` | `cors.json` |
| **Create test files** | `scripts/testing/` | `create-test-files.ps1` |
| **Test database** | `scripts/testing/` | `test-database.ps1` |
| **Check S3 CORS** | `scripts/configuration/` | `check-s3-cors.ps1` |
| **View implementation details** | `docs/reference/` | `IMPLEMENTATION_NOTES.md` |
| **See test results** | `docs/reference/` | `TESTING_SUMMARY.md` |

---

## 📚 Documentation Categories

### Session Notes (`docs/session-notes/`)
Development session notes and context for continuing work.

**Start here if:**
- You're a new developer joining the project
- You need context on what's been done
- You want to understand the development history

**Key files:**
- `START_HERE.md` - Quick orientation (3-minute read)
- `SESSION_MEMORY.md` - Complete Session 1 context (15 minutes)
- `SESSION_FILES_INDEX.md` - Index of all session files

---

### Guides (`docs/guides/`)
User-friendly guides for common tasks.

**Start here if:**
- You want a project overview
- You need to test the application
- You have questions about download behavior

**Key files:**
- `PROJECT_DESCRIPTION.md` - Complete project overview (15 pages)
- `QUICK_START_TESTING.md` - First test in 5 steps
- `TEST_PLAN.md` - Comprehensive 10-test plan

---

### Reference (`docs/reference/`)
Technical reference documentation for developers.

**Start here if:**
- You need the task/TODO list
- You want implementation details
- You need configuration status

**Key files:**
- `TODO.md` - 31 prioritized tasks (20 pages)
- `IMPLEMENTATION_NOTES.md` - Technical implementation (25 pages)
- `TESTING_SUMMARY.md` - Test results and coverage

---

### Workflows (`.github/workflows/`)
CI/CD workflow documentation and configuration.

**Start here if:**
- Setting up GitHub Actions for first time
- Need to deploy to production
- Troubleshooting workflow issues

**Key files:**
- `INDEX.md` - Documentation navigator (start here!)
- `SETUP_GUIDE.md` - Complete setup (2,100+ lines)
- `QUICK_REFERENCE.md` - Quick commands (700+ lines)
- `README.md` - Workflow overview and reference

---

## 🔧 Scripts Usage

### Testing Scripts

```powershell
# Create test files (1MB, 10MB, 100MB, 500MB)
.\scripts\testing\create-test-files.ps1

# Test database connectivity
.\scripts\testing\test-database.ps1
```

### Configuration Scripts

```powershell
# Check S3 CORS configuration
.\scripts\configuration\check-s3-cors.ps1

# Test all configurations (database, S3, email)
.\scripts\configuration\test-configuration.ps1
```

**Note:** Run scripts from repository root with `powershell -ExecutionPolicy Bypass -File <script-path>`

---

## 🏗️ Solution Structure (Visual Studio)

When you open `WTEFileUploader.sln` in Visual Studio, you'll see:

```
Solution 'WTEFileUploader'
├── 📁 WTEFileUploader              # Main application
├── 📁 WTEFileUploader.Tests        # Unit tests
├── 📁 Solution Items               # Root-level files
│   ├── .gitattributes
│   ├── .gitignore
│   ├── README.md
│   ├── DATABASE_SETUP.md
│   └── DEPLOYMENT.md
├── 📁 docs
│   ├── 📁 session-notes           # 5 session note files
│   ├── 📁 guides                  # 4 guide files
│   └── 📁 reference               # 4 reference files
├── 📁 scripts
│   ├── 📁 testing                 # 2 test scripts
│   └── 📁 configuration           # 2 config scripts
├── 📁 config
│   └── cors.json
└── 📁 workflows
    └── 6 workflow files
```

All documentation and scripts are accessible directly from Visual Studio's Solution Explorer!

---

## 📊 File Statistics

| Category | Files | Total Lines |
|----------|-------|-------------|
| **Documentation** | 17 files | ~7,000 lines |
| **PowerShell Scripts** | 6 scripts | ~500 lines |
| **Workflow Files** | 6 files | ~3,700 lines |
| **Test Files** | 5 files | 611 MB |
| **Code Projects** | 2 projects | ~5,000 lines |
| **Configuration** | 1 file | ~50 lines |

---

## 🔍 Finding Information

### "Where is the documentation about...?"

| Topic | Location |
|-------|----------|
| GitHub Actions setup | `.github/workflows/SETUP_GUIDE.md` |
| Daily deployments | `.github/workflows/QUICK_REFERENCE.md` |
| Project overview | `docs/guides/PROJECT_DESCRIPTION.md` |
| TODO list | `docs/reference/TODO.md` |
| Testing guide | `docs/guides/QUICK_START_TESTING.md` |
| Implementation details | `docs/reference/IMPLEMENTATION_NOTES.md` |
| Session context | `docs/session-notes/SESSION_MEMORY.md` |
| File index | `docs/session-notes/SESSION_FILES_INDEX.md` |

---

## 🆕 What Changed?

**Before (Disorganized):**
- 20+ files scattered in root directory
- Hard to find specific documentation
- No logical grouping
- Files not in solution explorer

**After (Organized):**
- Logical folder structure (`docs/`, `scripts/`, `config/`)
- Clear categorization (session-notes, guides, reference)
- All files accessible in Visual Studio
- Easy navigation with multiple README files

---

## 🎓 Recommended Reading Order

### For New Developers

1. `STRUCTURE.md` (this file) - 5 minutes
2. `README.md` - Project introduction - 5 minutes
3. `docs/session-notes/START_HERE.md` - Quick start - 3 minutes
4. `docs/guides/PROJECT_DESCRIPTION.md` - Full overview - 15 minutes
5. `docs/reference/TODO.md` - See what's planned - 10 minutes

**Total:** ~40 minutes to full understanding

---

### For DevOps Engineers

1. `.github/workflows/INDEX.md` - Workflow navigator - 5 minutes
2. `.github/workflows/SETUP_GUIDE.md` - Complete setup - 2 hours
3. `.github/workflows/QUICK_REFERENCE.md` - Bookmark for daily use

---

### For QA Testers

1. `docs/guides/QUICK_START_TESTING.md` - First test - 10 minutes
2. `docs/guides/TEST_PLAN.md` - Full test plan - 20 minutes
3. Run scripts in `scripts/testing/` - Create test files

---

## 💡 Tips

### Visual Studio Users

- All documentation appears in Solution Explorer
- Right-click files → Open to view in VS
- Use Solution Explorer search to find files quickly

### Command Line Users

- All paths are relative to repository root
- Use tab completion for quick navigation
- Documentation uses standard Markdown format

### Git Users

- Files are organized but still tracked by Git
- Use `git status` to see changed files
- Folder structure doesn't affect Git history

---

## 📞 Support

**For documentation issues:**
- Check the appropriate folder based on category
- Use this file (`STRUCTURE.md`) to find the right document

**For application issues:**
- See `docs/reference/TODO.md` for known issues
- Check `docs/reference/IMPLEMENTATION_NOTES.md` for technical details

**For deployment issues:**
- See `.github/workflows/QUICK_REFERENCE.md` for troubleshooting
- Review `.github/workflows/SETUP_GUIDE.md` Part 7 (Troubleshooting)

---

## 🔄 Keeping This Updated

When adding new files:

1. **Add to appropriate folder:**
   - Documentation → `docs/`
   - Scripts → `scripts/`
   - Configs → `config/`

2. **Update solution file** if needed:
   - Add to appropriate solution folder
   - Keep organization consistent

3. **Update this file** (`STRUCTURE.md`):
   - Add to directory tree
   - Add to quick navigation table
   - Update file statistics

---

**Created:** 2025-11-10
**Maintained by:** Development Team
**Purpose:** Help developers navigate the repository efficiently

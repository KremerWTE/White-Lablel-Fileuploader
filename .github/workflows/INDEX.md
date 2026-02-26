# GitHub Workflows Documentation Index

**Complete documentation for WTE File Upload Portal CI/CD pipeline**

---

## 📚 Documentation Files

### For First-Time Setup

#### 🎯 [SETUP_GUIDE.md](SETUP_GUIDE.md) - **START HERE**
**Complete step-by-step setup guide for beginners**

- ✅ No prior GitHub Actions experience required
- ✅ Covers everything from scratch to working deployment
- ✅ Includes troubleshooting for common issues

**Covers:**
1. GitHub repository setup (including migrating to new account)
2. GitHub Actions runners (hosted vs self-hosted)
3. IIS server configuration
4. Web Deploy installation and configuration
5. GitHub Secrets setup
6. Branch protection rules
7. Testing workflows
8. Troubleshooting

**Time to complete:** 2-4 hours (first time)

**Who should read this:**
- Setting up workflows for the first time
- Migrating to a new GitHub repository
- Setting up on a new IIS server
- New team members learning the deployment process

---

### For Daily Operations

#### ⚡ [QUICK_REFERENCE.md](QUICK_REFERENCE.md) - **DAILY USE**
**Quick commands and procedures for common tasks**

**Covers:**
- Deploy to production
- Rollback a deployment
- Run tests manually
- Check deployment status
- Update GitHub Secrets
- View failed deployment logs
- Restart services
- Emergency procedures

**Who should read this:**
- Developers deploying code
- DevOps managing deployments
- Anyone troubleshooting deployment issues

---

### For Understanding Workflows

#### 📖 [README.md](README.md) - **REFERENCE**
**Detailed workflow documentation and architecture**

**Covers:**
- Workflow overview and architecture
- What each workflow does
- Branch strategy (feature → stage → main)
- Test coverage details
- Deployment flow diagrams
- Current test results
- Maintenance schedule

**Who should read this:**
- Understanding how workflows work
- Planning workflow modifications
- Reviewing deployment architecture
- Onboarding new team members

---

## 🚀 Quick Start Paths

### Path 1: "I'm setting up GitHub workflows for the first time"

1. Read: [SETUP_GUIDE.md](SETUP_GUIDE.md) - Complete guide (2-4 hours)
2. Follow: Part 1 → Part 6 in order
3. Test: Part 6 - Testing the Workflows
4. Bookmark: [QUICK_REFERENCE.md](QUICK_REFERENCE.md) for daily use

---

### Path 2: "Workflows are already set up, I need to deploy"

1. Read: [QUICK_REFERENCE.md](QUICK_REFERENCE.md) - Section 1: Deploy to Production
2. Follow the steps
3. Monitor in GitHub Actions tab
4. If issues: Check [QUICK_REFERENCE.md - Troubleshooting](QUICK_REFERENCE.md#quick-troubleshooting)

---

### Path 3: "Something broke, I need to fix it"

1. Check: [QUICK_REFERENCE.md - Quick Troubleshooting](QUICK_REFERENCE.md#quick-troubleshooting)
2. If not resolved: [SETUP_GUIDE.md - Part 7: Troubleshooting](SETUP_GUIDE.md#part-7-troubleshooting)
3. Still stuck: Check workflow logs in GitHub Actions tab
4. Review: [README.md - Troubleshooting](README.md#troubleshooting)

---

### Path 4: "I want to understand how this works"

1. Read: [README.md](README.md) - Overview and workflow execution flow
2. Review: Workflow files:
   - `.github/workflows/stage-build-test.yml`
   - `.github/workflows/deploy-to-iis.yml`
3. Understand: [README.md - Branch Strategy](README.md#branch-strategy)
4. Deep dive: [SETUP_GUIDE.md](SETUP_GUIDE.md) for detailed explanations

---

### Path 5: "I'm migrating this to a new GitHub account/server"

1. Follow: [SETUP_GUIDE.md - Part 1](SETUP_GUIDE.md#part-1-github-repository-setup)
2. If new server: Follow Parts 2-6
3. If same server, different GitHub: Follow Parts 1, 4, 5
4. Test thoroughly: [SETUP_GUIDE.md - Part 6](SETUP_GUIDE.md#part-6-testing-the-workflows)

---

## 📋 Pre-Deployment Checklist

Before your first deployment, ensure:

### GitHub Configuration
- [ ] Repository created/migrated
- [ ] Workflow files present in `.github/workflows/`
- [ ] 4 GitHub Secrets configured
- [ ] Branch protection rules enabled
- [ ] Production environment with required reviewers configured

### IIS Server Configuration
- [ ] Windows Server with IIS installed
- [ ] .NET 9.0 Hosting Bundle installed
- [ ] Web Deploy installed and running
- [ ] Firewall allows port 8172
- [ ] IIS website created (name matches `IIS_SITE_NAME`)
- [ ] Deployment user created with correct permissions

### Testing
- [ ] Stage workflow tested (tests pass)
- [ ] Manual Web Deploy connection tested
- [ ] Test deployment completed successfully
- [ ] Website accessible after test deployment

**Full checklist:** See [SETUP_GUIDE.md - Summary Checklist](SETUP_GUIDE.md#summary-checklist)

---

## 🔍 Finding Information

### "How do I...?"

| Task | Document | Section |
|------|----------|---------|
| Set up workflows from scratch | SETUP_GUIDE.md | Complete guide |
| Deploy to production | QUICK_REFERENCE.md | Section 1 |
| Rollback a deployment | QUICK_REFERENCE.md | Section 2 |
| Add GitHub Secrets | SETUP_GUIDE.md | Part 4 |
| Install Web Deploy | SETUP_GUIDE.md | Part 3, Step 3.3 |
| Configure IIS | SETUP_GUIDE.md | Part 3 |
| Set up branch protection | SETUP_GUIDE.md | Part 5 |
| Troubleshoot deployment | SETUP_GUIDE.md | Part 7 |
| Check deployment status | QUICK_REFERENCE.md | Section 4 |
| Update credentials | QUICK_REFERENCE.md | Section 5 |
| Restart services | QUICK_REFERENCE.md | Section 11 |
| View logs | QUICK_REFERENCE.md | Section 7 |
| Understand workflow flow | README.md | Workflow Execution Flow |

---

## 🔧 Workflow Files

Located in `.github/workflows/`:

### `stage-build-test.yml`
**Purpose:** QA testing on `stage` branch
**Triggers:** Push or PR to `stage` branch
**Jobs:**
1. Build and Test (runs unit tests)

**Documentation:** [README.md - Workflow 1](README.md#workflow-1-stage-build-and-test)

---

### `deploy-to-iis.yml`
**Purpose:** Production deployment on `main` branch
**Triggers:** Push to `main` branch
**Jobs:**
1. Build and Test (must pass to proceed)
2. Deploy to IIS (requires manual approval)
3. Post-Deployment Verification (smoke tests)

**Documentation:** [README.md - Workflow 2](README.md#workflow-2-deploy-to-iis-production)

---

## 🎓 Learning Resources

### For Beginners

1. **What is CI/CD?**
   - https://docs.github.com/en/actions/learn-github-actions/understanding-github-actions
   - 10-minute read

2. **GitHub Actions Basics**
   - https://docs.github.com/en/actions/quickstart
   - 20-minute tutorial

3. **IIS Fundamentals**
   - https://docs.microsoft.com/en-us/iis/get-started/introduction-to-iis/
   - 30-minute read

### For Advanced Users

1. **Customizing Workflows**
   - https://docs.github.com/en/actions/using-workflows
   - Learn to modify workflows

2. **Self-Hosted Runners**
   - https://docs.github.com/en/actions/hosting-your-own-runners
   - Set up custom runners

3. **Web Deploy Documentation**
   - https://docs.microsoft.com/en-us/iis/publish/using-web-deploy
   - Advanced deployment scenarios

---

## 📞 Support

### Documentation Issues

If documentation is unclear or incorrect:
1. Check if your question is answered in another section
2. Review the troubleshooting sections
3. Contact your team's DevOps lead

### Workflow Issues

If workflows fail:
1. Check: [QUICK_REFERENCE.md - Quick Troubleshooting](QUICK_REFERENCE.md#quick-troubleshooting)
2. Review: GitHub Actions logs (Actions tab → Failed workflow)
3. Check: [SETUP_GUIDE.md - Part 7: Troubleshooting](SETUP_GUIDE.md#part-7-troubleshooting)

### Application Issues

If application has bugs (not deployment issues):
1. Review application logs on IIS server
2. Check `docs/` folder in repository root
3. Contact development team

---

## 📊 Workflow Statistics

**Current Status:**
- ✅ Unit Tests: 16 tests (all passing)
- ✅ Test Coverage: ~15% (S3Service complete)
- ✅ Average Build Time: 2-5 minutes
- ✅ Average Deployment Time: 5-10 minutes
- ✅ Free Tier Usage: ~50 minutes/month (well within 2000 limit)

**Last Updated:** 2025-11-10

---

## 🗂️ Complete File Structure

```
.github/
└── workflows/
    ├── INDEX.md                  ← You are here
    ├── README.md                 ← Workflow overview and reference
    ├── SETUP_GUIDE.md            ← Complete setup guide (for first-time)
    ├── QUICK_REFERENCE.md        ← Quick commands (for daily use)
    ├── stage-build-test.yml      ← Stage workflow (QA)
    └── deploy-to-iis.yml         ← Production workflow (deployment)
```

---

## 🔄 Document Versions

| Document | Version | Last Updated | Status |
|----------|---------|--------------|--------|
| INDEX.md | 1.0 | 2025-11-10 | Current |
| SETUP_GUIDE.md | 1.0 | 2025-11-10 | Current |
| QUICK_REFERENCE.md | 1.0 | 2025-11-10 | Current |
| README.md | 1.0 | 2025-11-10 | Current |
| stage-build-test.yml | 1.0 | 2025-11-10 | Active |
| deploy-to-iis.yml | 1.0 | 2025-11-10 | Active |

---

## ✅ Next Steps

**After reading this index:**

1. **New user?** → Start with [SETUP_GUIDE.md](SETUP_GUIDE.md)
2. **Deploying?** → Use [QUICK_REFERENCE.md](QUICK_REFERENCE.md)
3. **Learning?** → Read [README.md](README.md)
4. **Troubleshooting?** → Check troubleshooting sections in all guides

---

**Welcome to the WTE File Upload Portal CI/CD pipeline!** 🚀

These workflows will help you deploy with confidence, knowing that every deployment is tested, approved, and verified.

**Questions?** Check the documentation sections above or contact your DevOps team.

---

**Last Updated:** 2025-11-10
**Maintained by:** WTE Development Team

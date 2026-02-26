# Next Steps - WTE File Upload Portal

**Last Updated:** 2026-02-26
**Current Branch:** main
**Overall Progress:** Feature-complete for v1 (including client portal) — awaiting production deployment

---

## ✅ Completed (as of 2026-02-26)

### Core Upload Portal
- [x] Multi-file upload with S3 presigned URLs (chunked, up to 5 GB)
- [x] Email-domain-based session flow
- [x] Rate limiting (global `MaxUploadsPerHour`)
- [x] Allowed file extension enforcement
- [x] Max file size enforcement
- [x] Upload notification emails (sales team)
- [x] Admin OTP login (magic code via email)
- [x] Admin dashboard with search, domain filter, pagination
- [x] Admin logs viewer
- [x] Health check page

### White-Label Client Management
- [x] Per-domain branding overrides (company name, logo, portal name, support email)
- [x] Per-domain operational settings (allowed extensions, max file size, notification email)
- [x] Per-domain IsActive gate — inactive domains receive 403 on upload
- [x] Admin UI: create, edit, clone, deactivate clients (Admin → Domains)
- [x] Subdomain routing — `upload.client.com` auto-applies client branding before login
- [x] 7 white-label clients pre-seeded: HIPAADocs, HiredTechs, DashboardasaService,
      Prop-Trax, Moblz, LegacySafe, RBC

### Admin Tools
- [x] Admin user management UI (Admin → Admins): add, activate/deactivate, remove admins
- [x] Upload counts in Domains list link to Dashboard filtered by domain
- [x] Dangerous file extensions removed from global allow-list
      (`.env`, `.key`, `.pem`, `.sql`, `.ini`, etc.)
- [x] Delete upload from admin dashboard (removes DB record + S3 object)
- [x] Download link in admin dashboard (presigned S3 URL)

### Client Stats Portal
- [x] OTP login for any email from an active ClientDomain (`/Client/Login`)
- [x] Per-domain upload history with search and pagination (`/Client/Dashboard`)
- [x] Summary stats: total files, total size, first/last upload date
- [x] Per-domain file download with IDOR protection (`/Client/DownloadFile`)
- [x] Logout (`/Client/Logout`)

---

## 🔴 Blocking — Production Go-Live

### 1. Push to GitHub Remote
**Status:** Local repo only — no remote configured
**Action:** Provide the GitHub remote URL, then:
```
git remote add origin https://github.com/YOUR-ORG/YOUR-REPO.git
git push -u origin main
```

### 2. Production Deployment
**Status:** Pending IIS server setup
**Action (user):** See `.github/workflows/SETUP_GUIDE.md`
- [ ] Create IIS website `WTE_File_Uploader`
- [ ] Create IIS app pool `WTE_File_Uploader`
- [ ] Configure SSL certificate for https://fileuploader.wte.net
- [ ] Add GitHub Secrets (AWS keys, SMTP credentials)
- [ ] Place production `appsettings.Production.json` on server
- [ ] Run deployment workflow and smoke test

### 3. Logo URLs for White-Label Clients
**Status:** Clients seeded with company/portal names but no logos
**Action (user):** Admin → Domains → Edit each client → paste Logo URL:
- HIPAADocs
- HiredTechs
- Dashboard as a Service
- Prop-Trax
- Moblz
- LegacySafe
- RBC

### 4. Credential Security Decision
**Status:** DB password, AWS keys, and SMTP password are in `appsettings.json`
which is tracked in git
**Options:**
- **Option A (recommended):** Add `appsettings.json` to `.gitignore`, rotate all
  credentials, use `appsettings.Production.json` (not tracked) on the server
- **Option B:** Keep as-is (current — accepts the risk)

---

## 🟡 Optional Improvements (post-launch)

| # | Feature | Status | Notes |
|---|---------|--------|-------|
| 5 | **Subdomain DNS setup** | User action | Point `upload.hipaadocs.com` etc. to the portal server and add host bindings in IIS |

---

## 📁 Key File Locations

| File | Purpose |
|------|---------|
| `WTEFileUploader/appsettings.json` | All configuration (DB, AWS, email, branding) |
| `WTEFileUploader/Program.cs` | App startup, service registration, seeder |
| `WTEFileUploader/Data/ClientDomainSeeder.cs` | Idempotent seed for 7 white-label clients |
| `WTEFileUploader/Config/BrandingResolver.cs` | Per-domain branding + subdomain routing |
| `WTEFileUploader/Pages/Admin/Domains.cshtml` | Client management UI |
| `WTEFileUploader/Pages/Admin/Admins.cshtml` | Admin user management UI |
| `WTEFileUploader/Pages/Client/` | Client stats portal (Login, Dashboard, Download, Logout) |
| `WTEFileUploader/Migrations/` | EF Core migration history |
| `.github/workflows/SETUP_GUIDE.md` | Production deployment instructions |
| `docs/setup/seed-clients.ps1` | PowerShell fallback seeder for DB |

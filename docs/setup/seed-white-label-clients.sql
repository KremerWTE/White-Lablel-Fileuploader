-- =============================================================================
-- White-Label Client Domain Seed Script
-- =============================================================================
-- Purpose : Pre-populate ClientDomains for known white-label partners.
-- Safe    : Uses WHERE NOT EXISTS — re-runnable, will not create duplicates.
-- Applies : Run AFTER the AddOperationalSettingsToClientDomains migration.
--           dotnet ef database update --project WTEFileUploader
-- =============================================================================

-- ── HIPAADocs ─────────────────────────────────────────────────────────────────
INSERT INTO [dbo].[ClientDomains]
    ([DomainID],[DomainName],[FirstSeenDate],[TotalUploads],
     [IsActive],[BrandingCompanyName],[BrandingPortalName],[BrandingLogoAlt],
     [BrandingSupportEmail],[NotificationEmail],[AllowedExtensions],[MaxFileSizeMb],[Notes])
SELECT
    NEWID(), 'hipaadocs.com', GETUTCDATE(), 0,
    1, 'HIPAADocs', 'HIPAADocs Secure Document Portal', 'HIPAADocs',
    'support@hipaadocs.com', 'uploads@hipaadocs.com',
    '.pdf,.docx,.doc,.jpg,.jpeg,.png,.tiff', NULL,
    'HIPAA-compliant medical document submission platform. Strict extension list enforced.'
WHERE NOT EXISTS (SELECT 1 FROM [dbo].[ClientDomains] WHERE [DomainName] = 'hipaadocs.com');

-- ── HiredTechs ────────────────────────────────────────────────────────────────
INSERT INTO [dbo].[ClientDomains]
    ([DomainID],[DomainName],[FirstSeenDate],[TotalUploads],
     [IsActive],[BrandingCompanyName],[BrandingPortalName],[BrandingLogoAlt],
     [BrandingSupportEmail],[NotificationEmail],[AllowedExtensions],[MaxFileSizeMb],[Notes])
SELECT
    NEWID(), 'hiredtechs.com', GETUTCDATE(), 0,
    1, 'HiredTechs', 'HiredTechs Candidate Portal', 'HiredTechs',
    'support@hiredtechs.com', 'recruiting@hiredtechs.com',
    '.pdf,.docx,.doc,.xlsx,.zip', 50,
    'Tech staffing firm — resumes, contracts, onboarding docs, coding assessments.'
WHERE NOT EXISTS (SELECT 1 FROM [dbo].[ClientDomains] WHERE [DomainName] = 'hiredtechs.com');

-- ── Dashboard as a Service ────────────────────────────────────────────────────
INSERT INTO [dbo].[ClientDomains]
    ([DomainID],[DomainName],[FirstSeenDate],[TotalUploads],
     [IsActive],[BrandingCompanyName],[BrandingPortalName],[BrandingLogoAlt],
     [BrandingSupportEmail],[NotificationEmail],[AllowedExtensions],[MaxFileSizeMb],[Notes])
SELECT
    NEWID(), 'dashboardasaservice.com', GETUTCDATE(), 0,
    1, 'Dashboard as a Service', 'DaaS File Upload Portal', 'Dashboard as a Service',
    'support@dashboardasaservice.com', 'data@dashboardasaservice.com',
    '.csv,.xlsx,.xls,.pdf,.json,.zip', 500,
    'SaaS analytics platform — clients upload raw data exports (CSV, XLSX) for dashboard ingestion.'
WHERE NOT EXISTS (SELECT 1 FROM [dbo].[ClientDomains] WHERE [DomainName] = 'dashboardasaservice.com');

-- ── Prop-Trax ─────────────────────────────────────────────────────────────────
INSERT INTO [dbo].[ClientDomains]
    ([DomainID],[DomainName],[FirstSeenDate],[TotalUploads],
     [IsActive],[BrandingCompanyName],[BrandingPortalName],[BrandingLogoAlt],
     [BrandingSupportEmail],[NotificationEmail],[AllowedExtensions],[MaxFileSizeMb],[Notes])
SELECT
    NEWID(), 'prop-trax.com', GETUTCDATE(), 0,
    1, 'Prop-Trax', 'Prop-Trax Document Submission', 'Prop-Trax',
    'support@prop-trax.com', 'documents@prop-trax.com',
    '.pdf,.docx,.doc,.xlsx,.jpg,.jpeg,.png,.zip', 200,
    'Property management and tracking platform — deeds, lease agreements, inspection photos.'
WHERE NOT EXISTS (SELECT 1 FROM [dbo].[ClientDomains] WHERE [DomainName] = 'prop-trax.com');

-- ── Moblz ─────────────────────────────────────────────────────────────────────
INSERT INTO [dbo].[ClientDomains]
    ([DomainID],[DomainName],[FirstSeenDate],[TotalUploads],
     [IsActive],[BrandingCompanyName],[BrandingPortalName],[BrandingLogoAlt],
     [BrandingSupportEmail],[NotificationEmail],[AllowedExtensions],[MaxFileSizeMb],[Notes])
SELECT
    NEWID(), 'moblz.com', GETUTCDATE(), 0,
    1, 'Moblz', 'Moblz Upload Portal', 'Moblz',
    'support@moblz.com', 'files@moblz.com',
    NULL, NULL,
    'Mobile technology company. Using global extension and size defaults.'
WHERE NOT EXISTS (SELECT 1 FROM [dbo].[ClientDomains] WHERE [DomainName] = 'moblz.com');

-- ── LegacySafe ────────────────────────────────────────────────────────────────
INSERT INTO [dbo].[ClientDomains]
    ([DomainID],[DomainName],[FirstSeenDate],[TotalUploads],
     [IsActive],[BrandingCompanyName],[BrandingPortalName],[BrandingLogoAlt],
     [BrandingSupportEmail],[NotificationEmail],[AllowedExtensions],[MaxFileSizeMb],[Notes])
SELECT
    NEWID(), 'legacysafe.com', GETUTCDATE(), 0,
    1, 'LegacySafe', 'LegacySafe Secure Document Vault', 'LegacySafe',
    'support@legacysafe.com', 'vault@legacysafe.com',
    '.pdf,.docx,.doc,.jpg,.jpeg,.png,.mp4,.mov,.zip', 2048,
    'Digital legacy and estate planning — wills, trusts, personal messages, photo/video memories. Large file support.'
WHERE NOT EXISTS (SELECT 1 FROM [dbo].[ClientDomains] WHERE [DomainName] = 'legacysafe.com');

-- ── RBC ───────────────────────────────────────────────────────────────────────
INSERT INTO [dbo].[ClientDomains]
    ([DomainID],[DomainName],[FirstSeenDate],[TotalUploads],
     [IsActive],[BrandingCompanyName],[BrandingPortalName],[BrandingLogoAlt],
     [BrandingSupportEmail],[NotificationEmail],[AllowedExtensions],[MaxFileSizeMb],[Notes])
SELECT
    NEWID(), 'rbc.com', GETUTCDATE(), 0,
    1, 'RBC', 'RBC Secure Document Upload', 'RBC',
    'support@rbc.com', 'docreview@rbc.com',
    '.pdf,.docx,.doc,.xlsx,.jpg,.jpeg,.png', 100,
    'Financial institution client. Regulatory document submissions.'
WHERE NOT EXISTS (SELECT 1 FROM [dbo].[ClientDomains] WHERE [DomainName] = 'rbc.com');

-- =============================================================================
-- Verify results
-- =============================================================================
SELECT
    [DomainName],
    [BrandingCompanyName]   AS [Company],
    [BrandingPortalName]    AS [Portal],
    [AllowedExtensions],
    [MaxFileSizeMb],
    [NotificationEmail],
    [IsActive],
    [TotalUploads]
FROM [dbo].[ClientDomains]
ORDER BY [DomainName];

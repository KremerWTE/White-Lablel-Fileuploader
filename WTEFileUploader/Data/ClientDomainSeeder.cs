using WTEFileUploader.Data.Models;

namespace WTEFileUploader.Data;

/// <summary>
/// Seeds pre-configured white-label client domains.
/// Safe to run multiple times — skips any domain that already exists.
/// </summary>
public static class ClientDomainSeeder
{
    private static readonly ClientDomainSeed[] Clients =
    [
        new(
            DomainName:           "hipaadocs.com",
            CompanyName:          "HIPAADocs",
            PortalName:           "HIPAADocs Secure Document Portal",
            LogoAlt:              "HIPAADocs",
            SupportEmail:         "support@hipaadocs.com",
            NotificationEmail:    "uploads@hipaadocs.com",
            AllowedExtensions:    ".pdf,.docx,.doc,.jpg,.jpeg,.png,.tiff",
            MaxFileSizeMb:        null,
            Notes:                "HIPAA-compliant medical document submission platform. Strict extension list enforced."
        ),

        new(
            DomainName:           "hiredtechs.com",
            CompanyName:          "HiredTechs",
            PortalName:           "HiredTechs Candidate Portal",
            LogoAlt:              "HiredTechs",
            SupportEmail:         "support@hiredtechs.com",
            NotificationEmail:    "recruiting@hiredtechs.com",
            AllowedExtensions:    ".pdf,.docx,.doc,.xlsx,.zip",
            MaxFileSizeMb:        50,
            Notes:                "Tech staffing firm — resumes, contracts, onboarding docs, coding assessments."
        ),

        new(
            DomainName:           "dashboardasaservice.com",
            CompanyName:          "Dashboard as a Service",
            PortalName:           "DaaS File Upload Portal",
            LogoAlt:              "Dashboard as a Service",
            SupportEmail:         "support@dashboardasaservice.com",
            NotificationEmail:    "data@dashboardasaservice.com",
            AllowedExtensions:    ".csv,.xlsx,.xls,.pdf,.json,.zip",
            MaxFileSizeMb:        500,
            Notes:                "SaaS analytics platform — clients upload raw data exports (CSV, XLSX) for dashboard ingestion."
        ),

        new(
            DomainName:           "prop-trax.com",
            CompanyName:          "Prop-Trax",
            PortalName:           "Prop-Trax Document Submission",
            LogoAlt:              "Prop-Trax",
            SupportEmail:         "support@prop-trax.com",
            NotificationEmail:    "documents@prop-trax.com",
            AllowedExtensions:    ".pdf,.docx,.doc,.xlsx,.jpg,.jpeg,.png,.zip",
            MaxFileSizeMb:        200,
            Notes:                "Property management and tracking platform — deeds, lease agreements, inspection photos."
        ),

        new(
            DomainName:           "moblz.com",
            CompanyName:          "Moblz",
            PortalName:           "Moblz Upload Portal",
            LogoAlt:              "Moblz",
            SupportEmail:         "support@moblz.com",
            NotificationEmail:    "files@moblz.com",
            AllowedExtensions:    null,    // uses global allowed list
            MaxFileSizeMb:        null,
            Notes:                "Mobile technology company. Using global extension and size defaults."
        ),

        new(
            DomainName:           "legacysafe.com",
            CompanyName:          "LegacySafe",
            PortalName:           "LegacySafe Secure Document Vault",
            LogoAlt:              "LegacySafe",
            SupportEmail:         "support@legacysafe.com",
            NotificationEmail:    "vault@legacysafe.com",
            AllowedExtensions:    ".pdf,.docx,.doc,.jpg,.jpeg,.png,.mp4,.mov,.zip",
            MaxFileSizeMb:        2048,
            Notes:                "Digital legacy and estate planning — wills, trusts, personal messages, photo/video memories. Large file support."
        ),

        new(
            DomainName:           "rbc.com",
            CompanyName:          "RBC",
            PortalName:           "RBC Secure Document Upload",
            LogoAlt:              "RBC",
            SupportEmail:         "support@rbc.com",
            NotificationEmail:    "docreview@rbc.com",
            AllowedExtensions:    ".pdf,.docx,.doc,.xlsx,.jpg,.jpeg,.png",
            MaxFileSizeMb:        100,
            Notes:                "Financial institution client. Regulatory document submissions."
        ),
    ];

    public static async Task SeedAsync(ApplicationDbContext context, ILogger? logger = null)
    {
        var seeded = 0;
        var skipped = 0;

        foreach (var seed in Clients)
        {
            var exists = context.ClientDomains.Any(d => d.DomainName == seed.DomainName);
            if (exists)
            {
                skipped++;
                continue;
            }

            var domain = new ClientDomain
            {
                DomainName           = seed.DomainName,
                FirstSeenDate        = DateTime.UtcNow,
                TotalUploads         = 0,
                IsActive             = true,
                BrandingCompanyName  = seed.CompanyName,
                BrandingPortalName   = seed.PortalName,
                BrandingLogoAlt      = seed.LogoAlt,
                BrandingSupportEmail = seed.SupportEmail,
                NotificationEmail    = seed.NotificationEmail,
                AllowedExtensions    = seed.AllowedExtensions,
                MaxFileSizeMb        = seed.MaxFileSizeMb,
                Notes                = seed.Notes,
            };

            context.ClientDomains.Add(domain);
            seeded++;
        }

        if (seeded > 0)
        {
            await context.SaveChangesAsync();
            logger?.LogInformation("ClientDomainSeeder: seeded {Count} new client domains, skipped {Skipped} existing",
                seeded, skipped);
        }
        else
        {
            logger?.LogDebug("ClientDomainSeeder: all {Count} client domains already exist — no changes made", skipped);
        }
    }

    private record ClientDomainSeed(
        string  DomainName,
        string? CompanyName,
        string? PortalName,
        string? LogoAlt,
        string? SupportEmail,
        string? NotificationEmail,
        string? AllowedExtensions,
        int?    MaxFileSizeMb,
        string? Notes
    );
}

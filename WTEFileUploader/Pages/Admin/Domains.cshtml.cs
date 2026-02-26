using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using WTEFileUploader.Config;
using WTEFileUploader.Data;
using WTEFileUploader.Data.Models;

namespace WTEFileUploader.Pages.Admin;

public class DomainsModel : PageModel
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<DomainsModel> _logger;
    private readonly BrandingSettings _globalBranding;
    private readonly IConfiguration _configuration;

    public List<ClientDomain> Domains { get; set; } = new();
    public BrandingSettings GlobalBranding => _globalBranding;
    public string GlobalSalesEmail => _configuration["Email:SalesEmail"] ?? "";
    public string GlobalAllowedExtensions => string.Join(",",
        _configuration.GetSection("Upload:AllowedExtensions").Get<string[]>()
        ?? new[] { ".pdf", ".docx", ".xlsx", ".jpg", ".jpeg", ".png", ".zip" });
    public long GlobalMaxFileSizeBytes => _configuration.GetValue<long>("Upload:MaxFileSizeBytes", 5368709120);

    // Query params (SupportsGet)
    [BindProperty(SupportsGet = true)] public Guid? Edit { get; set; }
    [BindProperty(SupportsGet = true)] public Guid? Clone { get; set; }
    [BindProperty(SupportsGet = true)] public bool New { get; set; }

    // Form fields
    [BindProperty] public Guid EditDomainId { get; set; }
    [BindProperty] public string? NewDomainName { get; set; }
    [BindProperty] public bool IsActive { get; set; } = true;
    [BindProperty] public string? Notes { get; set; }

    // Branding
    [BindProperty] public string? BrandingCompanyName { get; set; }
    [BindProperty] public string? BrandingLogoUrl { get; set; }
    [BindProperty] public string? BrandingLogoAlt { get; set; }
    [BindProperty] public string? BrandingSupportEmail { get; set; }
    [BindProperty] public string? BrandingPortalName { get; set; }

    // Operational
    [BindProperty] public string? NotificationEmail { get; set; }
    [BindProperty] public string? AllowedExtensions { get; set; }
    [BindProperty] public int? MaxFileSizeMb { get; set; }
    [BindProperty] public int? MaxUploadsPerHour { get; set; }

    public int GlobalMaxUploadsPerHour => _configuration.GetValue<int>("RateLimit:MaxUploadsPerHour", 10);

    public DomainsModel(
        ApplicationDbContext context,
        ILogger<DomainsModel> logger,
        Microsoft.Extensions.Options.IOptions<BrandingSettings> globalBranding,
        IConfiguration configuration)
    {
        _context = context;
        _logger = logger;
        _globalBranding = globalBranding.Value;
        _configuration = configuration;
    }

    public async Task<IActionResult> OnGetAsync()
    {
        if (HttpContext.Session.GetString("AdminEmail") is not { Length: > 0 })
            return RedirectToPage("/Admin/Login");

        Domains = await _context.ClientDomains
            .OrderBy(d => d.DomainName)
            .ToListAsync();

        if (Edit.HasValue)
        {
            var d = Domains.FirstOrDefault(x => x.DomainID == Edit.Value);
            if (d != null)
            {
                EditDomainId         = d.DomainID;
                IsActive             = d.IsActive;
                Notes                = d.Notes;
                BrandingCompanyName  = d.BrandingCompanyName;
                BrandingLogoUrl      = d.BrandingLogoUrl;
                BrandingLogoAlt      = d.BrandingLogoAlt;
                BrandingSupportEmail = d.BrandingSupportEmail;
                BrandingPortalName   = d.BrandingPortalName;
                NotificationEmail    = d.NotificationEmail;
                AllowedExtensions    = d.AllowedExtensions;
                MaxFileSizeMb        = d.MaxFileSizeMb;
                MaxUploadsPerHour    = d.MaxUploadsPerHour;
            }
        }
        else if (Clone.HasValue)
        {
            var src = Domains.FirstOrDefault(x => x.DomainID == Clone.Value);
            if (src != null)
            {
                // Pre-fill all settings from source; EditDomainId stays empty (new domain)
                IsActive             = src.IsActive;
                Notes                = src.Notes;
                BrandingCompanyName  = src.BrandingCompanyName;
                BrandingLogoUrl      = src.BrandingLogoUrl;
                BrandingLogoAlt      = src.BrandingLogoAlt;
                BrandingSupportEmail = src.BrandingSupportEmail;
                BrandingPortalName   = src.BrandingPortalName;
                NotificationEmail    = src.NotificationEmail;
                AllowedExtensions    = src.AllowedExtensions;
                MaxFileSizeMb        = src.MaxFileSizeMb;
                MaxUploadsPerHour    = src.MaxUploadsPerHour;
            }
        }

        return Page();
    }

    public async Task<IActionResult> OnPostSaveAsync()
    {
        if (HttpContext.Session.GetString("AdminEmail") is not { Length: > 0 })
            return RedirectToPage("/Admin/Login");

        var domain = await _context.ClientDomains.FindAsync(EditDomainId);
        if (domain == null)
            return RedirectToPage();

        MapFormToDomain(domain);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Admin updated settings for domain {DomainName}", domain.DomainName);

        return RedirectToPage(new { edit = EditDomainId });
    }

    public async Task<IActionResult> OnPostCreateAsync()
    {
        if (HttpContext.Session.GetString("AdminEmail") is not { Length: > 0 })
            return RedirectToPage("/Admin/Login");

        if (string.IsNullOrWhiteSpace(NewDomainName))
        {
            ModelState.AddModelError(nameof(NewDomainName), "Domain name is required.");
            Domains = await _context.ClientDomains.OrderBy(d => d.DomainName).ToListAsync();
            return Page();
        }

        var normalizedName = NewDomainName.Trim().ToLowerInvariant();
        if (await _context.ClientDomains.AnyAsync(d => d.DomainName == normalizedName))
        {
            ModelState.AddModelError(nameof(NewDomainName), $"Domain '{normalizedName}' already exists.");
            Domains = await _context.ClientDomains.OrderBy(d => d.DomainName).ToListAsync();
            New = true;
            return Page();
        }

        var newDomain = new ClientDomain
        {
            DomainName    = normalizedName,
            FirstSeenDate = DateTime.UtcNow,
            TotalUploads  = 0
        };
        MapFormToDomain(newDomain);
        _context.ClientDomains.Add(newDomain);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Admin pre-created domain {DomainName}", normalizedName);

        return RedirectToPage(new { edit = newDomain.DomainID });
    }

    public async Task<IActionResult> OnPostCloneAsync()
    {
        if (HttpContext.Session.GetString("AdminEmail") is not { Length: > 0 })
            return RedirectToPage("/Admin/Login");

        if (string.IsNullOrWhiteSpace(NewDomainName))
        {
            return RedirectToPage(new { edit = EditDomainId });
        }

        var source = await _context.ClientDomains.FindAsync(EditDomainId);
        if (source == null)
            return RedirectToPage();

        var normalizedName = NewDomainName.Trim().ToLowerInvariant();
        if (await _context.ClientDomains.AnyAsync(d => d.DomainName == normalizedName))
        {
            // Redirect back with error (kept simple — no inline validation on this secondary form)
            return RedirectToPage(new { edit = EditDomainId });
        }

        var clone = new ClientDomain
        {
            DomainName           = normalizedName,
            FirstSeenDate        = DateTime.UtcNow,
            TotalUploads         = 0,
            IsActive             = source.IsActive,
            Notes                = source.Notes,
            BrandingCompanyName  = source.BrandingCompanyName,
            BrandingLogoUrl      = source.BrandingLogoUrl,
            BrandingLogoAlt      = source.BrandingLogoAlt,
            BrandingSupportEmail = source.BrandingSupportEmail,
            BrandingPortalName   = source.BrandingPortalName,
            NotificationEmail    = source.NotificationEmail,
            AllowedExtensions    = source.AllowedExtensions,
            MaxFileSizeMb        = source.MaxFileSizeMb,
            MaxUploadsPerHour    = source.MaxUploadsPerHour,
        };

        _context.ClientDomains.Add(clone);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Admin cloned domain {Source} → {Target}", source.DomainName, normalizedName);

        return RedirectToPage(new { edit = clone.DomainID });
    }

    public async Task<IActionResult> OnPostClearAsync()
    {
        if (HttpContext.Session.GetString("AdminEmail") is not { Length: > 0 })
            return RedirectToPage("/Admin/Login");

        var domain = await _context.ClientDomains.FindAsync(EditDomainId);
        if (domain == null)
            return RedirectToPage();

        domain.Notes                = null;
        domain.BrandingCompanyName  = null;
        domain.BrandingLogoUrl      = null;
        domain.BrandingLogoAlt      = null;
        domain.BrandingSupportEmail = null;
        domain.BrandingPortalName   = null;
        domain.NotificationEmail    = null;
        domain.AllowedExtensions    = null;
        domain.MaxFileSizeMb        = null;
        domain.MaxUploadsPerHour    = null;
        // IsActive intentionally kept

        await _context.SaveChangesAsync();

        _logger.LogInformation("Admin cleared all settings for domain {DomainName}", domain.DomainName);

        return RedirectToPage(new { edit = EditDomainId });
    }

    public bool HasBranding(ClientDomain d) =>
        d.BrandingCompanyName  != null ||
        d.BrandingLogoUrl      != null ||
        d.BrandingLogoAlt      != null ||
        d.BrandingSupportEmail != null ||
        d.BrandingPortalName   != null;

    public bool HasSettings(ClientDomain d) =>
        d.NotificationEmail  != null ||
        d.AllowedExtensions  != null ||
        d.MaxFileSizeMb.HasValue     ||
        d.MaxUploadsPerHour.HasValue;

    private void MapFormToDomain(ClientDomain d)
    {
        d.IsActive             = IsActive;
        d.Notes                = Nullify(Notes);
        d.BrandingCompanyName  = Nullify(BrandingCompanyName);
        d.BrandingLogoUrl      = Nullify(BrandingLogoUrl);
        d.BrandingLogoAlt      = Nullify(BrandingLogoAlt);
        d.BrandingSupportEmail = Nullify(BrandingSupportEmail);
        d.BrandingPortalName   = Nullify(BrandingPortalName);
        d.NotificationEmail    = Nullify(NotificationEmail);
        d.AllowedExtensions    = Nullify(AllowedExtensions);
        d.MaxFileSizeMb        = MaxFileSizeMb;
        d.MaxUploadsPerHour    = MaxUploadsPerHour;
    }

    private static string? Nullify(string? s) =>
        string.IsNullOrWhiteSpace(s) ? null : s.Trim();
}

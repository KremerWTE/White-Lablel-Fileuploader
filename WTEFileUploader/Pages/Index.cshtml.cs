using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using WTEFileUploader.Data;
using WTEFileUploader.Services;

namespace WTEFileUploader.Pages;

public class IndexModel : PageModel
{
    private readonly IRateLimitService _rateLimitService;
    private readonly ApplicationDbContext _context;
    private readonly ILogger<IndexModel> _logger;

    [BindProperty]
    [Required(ErrorMessage = "Email address is required")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address")]
    public string Email { get; set; } = string.Empty;

    public string? ErrorMessage { get; set; }

    public IndexModel(IRateLimitService rateLimitService, ApplicationDbContext context, ILogger<IndexModel> logger)
    {
        _rateLimitService = rateLimitService;
        _context = context;
        _logger = logger;
    }

    public void OnGet()
    {
        // Clear any existing session
        HttpContext.Session.Clear();
    }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid)
            return Page();

        var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown";

        // Look up per-domain rate limit (null = use global default)
        int? perDomainLimit = null;
        if (Email.Contains('@'))
        {
            var domain = Email.Split('@')[1].ToLowerInvariant();
            perDomainLimit = _context.ClientDomains
                .Where(d => d.DomainName == domain)
                .Select(d => d.MaxUploadsPerHour)
                .FirstOrDefault();
        }

        if (!_rateLimitService.IsAllowed(ipAddress, perDomainLimit))
        {
            ErrorMessage = "Upload limit reached. Please try again later.";
            _logger.LogWarning("Rate limit exceeded for IP {IPAddress}", ipAddress);
            return Page();
        }

        HttpContext.Session.SetString("UserEmail", Email);
        HttpContext.Session.SetString("UserIP", ipAddress);

        _logger.LogInformation("Email validated for {Email} from IP {IPAddress}", Email, ipAddress);

        return RedirectToPage("/Upload");
    }
}

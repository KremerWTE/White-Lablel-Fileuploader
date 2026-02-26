using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using WTEFileUploader.Services;

namespace WTEFileUploader.Pages;

public class IndexModel : PageModel
{
    private readonly IRateLimitService _rateLimitService;
    private readonly ILogger<IndexModel> _logger;

    [BindProperty]
    [Required(ErrorMessage = "Email address is required")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address")]
    public string Email { get; set; } = string.Empty;

    public string? ErrorMessage { get; set; }

    public IndexModel(IRateLimitService rateLimitService, ILogger<IndexModel> logger)
    {
        _rateLimitService = rateLimitService;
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
        {
            return Page();
        }

        // Get client IP
        var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown";

        // Check rate limit
        if (!_rateLimitService.IsAllowed(ipAddress))
        {
            var remaining = _rateLimitService.GetRemainingAttempts(ipAddress);
            ErrorMessage = "Upload limit reached. Please try again later.";
            _logger.LogWarning("Rate limit exceeded for IP {IPAddress}", ipAddress);
            return Page();
        }

        // Store email in session
        HttpContext.Session.SetString("UserEmail", Email);
        HttpContext.Session.SetString("UserIP", ipAddress);

        _logger.LogInformation("Email validated for {Email} from IP {IPAddress}", Email, ipAddress);

        // Redirect to upload page
        return RedirectToPage("/Upload");
    }
}
